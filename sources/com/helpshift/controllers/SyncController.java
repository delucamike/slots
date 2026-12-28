package com.helpshift.controllers;

import android.os.Handler;
import android.os.HandlerThread;
import com.helpshift.app.CampaignAppLifeCycleListener;
import com.helpshift.app.LifecycleListener;
import com.helpshift.common.poller.Delay;
import com.helpshift.common.poller.HttpBackoff;
import com.helpshift.listeners.SyncListener;
import com.helpshift.model.InfoModelFactory;
import com.helpshift.network.errors.NetworkError;
import com.helpshift.specifications.DecayingIntervalSyncSpecification;
import com.helpshift.specifications.SyncSpecification;
import com.helpshift.storage.KeyValueStorage;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;
import com.helpshift.util.TimeUtil;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.LinkedBlockingQueue;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: loaded from: classes.dex */
public class SyncController implements LifecycleListener, DataSyncCompletionListener {
    static final String COUNT = "count";
    static final String FULL_SYNC_TIME = "full_sync_time";
    static final long FULL_SYNC_TIME_THRESHOLD = 86400000;
    private static final int MAX_RETRY_ATTEMPTS = 10;
    private static final long REALTIME_SYNC_BATCHER_DELAY_MS = 60000;
    static final String SYNC_TIME = "sync_time";
    private static final String TAG = "Helpshift_SyncControl";
    private Runnable batcherJob;
    Set<String> dataTypesWithChangedData;
    private Handler handler;
    private final KeyValueStorage keyValueStorage;
    private HttpBackoff retryBackoff;
    private final TimeUtil timeUtil;
    private final LinkedBlockingQueue<SyncListener> syncListeners = new LinkedBlockingQueue<>();
    private final Map<String, SyncSpecification> syncSpecificationMap = new HashMap();
    private AtomicBoolean isBatcherScheduled = new AtomicBoolean(false);

    public static class DataTypes {
        public static final String ANALYTICS_EVENT = "data_type_analytics_event";
        public static final String DEVICE = "data_type_device";
        public static final String SESSION = "data_type_session";
        public static final String SWITCH_USER = "data_type_switch_user";
        public static final String USER = "data_type_user";
    }

    public SyncController(KeyValueStorage keyValueStorage, TimeUtil timeUtil, SyncSpecification... syncSpecificationArr) {
        this.keyValueStorage = keyValueStorage;
        this.timeUtil = timeUtil;
        CampaignAppLifeCycleListener campaignAppLifeCycleListener = HelpshiftContext.getCampaignAppLifeCycleListener();
        if (campaignAppLifeCycleListener != null) {
            campaignAppLifeCycleListener.addLifecycleListener(this);
        }
        for (SyncSpecification syncSpecification : syncSpecificationArr) {
            this.syncSpecificationMap.put(syncSpecification.getDataType(), syncSpecification);
        }
    }

    private Runnable getBatcherJob() {
        if (this.batcherJob == null) {
            this.batcherJob = new Runnable() { // from class: com.helpshift.controllers.SyncController.1
                @Override // java.lang.Runnable
                public void run() {
                    if (SyncController.this.dataTypesWithChangedData != null) {
                        SyncController.this.triggerSync(false, (String[]) SyncController.this.dataTypesWithChangedData.toArray(new String[SyncController.this.dataTypesWithChangedData.size()]));
                    }
                    SyncController.this.cleanUpBatcherJob();
                }
            };
        }
        return this.batcherJob;
    }

    public void addSpecification(SyncSpecification syncSpecification) {
        this.syncSpecificationMap.put(syncSpecification.getDataType(), syncSpecification);
    }

    public void addSyncListeners(SyncListener... syncListenerArr) {
        for (SyncListener syncListener : syncListenerArr) {
            if (this.syncSpecificationMap.containsKey(syncListener.getDataType())) {
                this.syncListeners.add(syncListener);
            }
        }
    }

    void triggerSync(boolean z, String... strArr) {
        for (String str : strArr) {
            HSLogger.d(TAG, "Triggering sync for  type : " + str);
            if (isFullSyncSatisfied(str)) {
                dispatchSync(str, true);
            } else if (z) {
                SyncSpecification syncSpecification = this.syncSpecificationMap.get(str);
                if (syncSpecification != null && syncSpecification.isSatisfied(getDataChangeCount(str), getElapsedTimeSinceLastSync(str))) {
                    dispatchSync(str, false);
                }
            } else {
                dispatchSync(str, false);
            }
        }
    }

    private void dispatchSync(String str, boolean z) {
        HSLogger.d(TAG, "Dispatching sync for type :" + str + ", isFullSync : " + z);
        SyncListener syncListener = getSyncListener(str);
        if (syncListener != null) {
            if (z) {
                syncListener.fullSync();
            } else {
                syncListener.sync();
            }
        }
    }

    private SyncListener getSyncListener(String str) {
        for (SyncListener syncListener : this.syncListeners) {
            if (syncListener.getDataType().equals(str)) {
                return syncListener;
            }
        }
        return null;
    }

    public void scheduleSync(String str, long j) {
        HSLogger.d(TAG, "Scheduling sync : " + str + ", Delay : " + j);
        if (isDataTypeAllowedForImmediateSync(str)) {
            if (this.isBatcherScheduled.compareAndSet(false, true)) {
                startBatcherThread();
                this.handler.postDelayed(getBatcherJob(), j);
            }
            addDataTypeWithChangedData(str);
        }
    }

    private void onDataChanged(String str) {
        scheduleSync(str, REALTIME_SYNC_BATCHER_DELAY_MS);
    }

    public void incrementDataChangeCount(String str, int i) {
        if (i <= 0) {
            return;
        }
        HashMap<String, String> syncInformation = getSyncInformation(str);
        syncInformation.put(COUNT, Integer.toString(Integer.valueOf(syncInformation.get(COUNT)).intValue() + i));
        this.keyValueStorage.set(str, syncInformation);
        onDataChanged(str);
    }

    public void setDataChangeCount(String str, int i) {
        HashMap<String, String> syncInformation = getSyncInformation(str);
        int iIntValue = Integer.valueOf(syncInformation.get(COUNT)).intValue();
        syncInformation.put(COUNT, Integer.toString(i));
        this.keyValueStorage.set(str, syncInformation);
        if (iIntValue == i || i <= 0) {
            return;
        }
        onDataChanged(str);
    }

    public void dataSynced(String str, boolean z) {
        HSLogger.d(TAG, "Data sync complete : " + str + ", Full sync : " + z);
        String string = Long.toString(this.timeUtil.elapsedTimeMillis());
        HashMap<String, String> syncInformation = getSyncInformation(str);
        syncInformation.put(COUNT, Integer.toString(0));
        syncInformation.put(SYNC_TIME, string);
        if (z) {
            syncInformation.put(FULL_SYNC_TIME, string);
        }
        this.keyValueStorage.set(str, syncInformation);
        if (this.retryBackoff != null) {
            this.retryBackoff.reset();
        }
    }

    public void dataSyncFailed(String str, NetworkError networkError) {
        HSLogger.w(TAG, "Data sync failed : " + str + ", Error : " + networkError.getMessage());
        SyncSpecification syncSpecification = this.syncSpecificationMap.get(str);
        if (syncSpecification != null) {
            switch (str) {
                case "data_type_switch_user":
                case "data_type_analytics_event":
                    if (syncSpecification instanceof DecayingIntervalSyncSpecification) {
                        ((DecayingIntervalSyncSpecification) syncSpecification).decayElapsedTimeThreshold();
                        break;
                    }
                    break;
            }
        }
        if (this.retryBackoff == null) {
            this.retryBackoff = new HttpBackoff.Builder().setBaseInterval(Delay.of(5L, TimeUnit.SECONDS)).setMaxAttempts(10).setRetryPolicy(HttpBackoff.RetryPolicy.FAILURE).build();
        }
        Integer reason = networkError.getReason();
        long jNextIntervalMillis = reason != null ? this.retryBackoff.nextIntervalMillis(reason.intValue()) : -100L;
        if (jNextIntervalMillis != -100) {
            scheduleSync(str, jNextIntervalMillis);
        }
    }

    private int getDataChangeCount(String str) {
        return Integer.valueOf(getSyncInformation(str).get(COUNT)).intValue();
    }

    private long getElapsedTimeSinceLastSync(String str) {
        return this.timeUtil.elapsedTimeMillis() - Long.valueOf(getSyncInformation(str).get(SYNC_TIME)).longValue();
    }

    private long getElapsedTimeSinceFullSync(String str) {
        return this.timeUtil.elapsedTimeMillis() - Long.valueOf(getSyncInformation(str).get(FULL_SYNC_TIME)).longValue();
    }

    /* JADX WARN: Code duplicated, block: B:11:0x0065  */
    /* JADX WARN: Code duplicated, block: B:13:0x0071  */
    private HashMap<String, String> getSyncInformation(String str) {
        HashMap<String, String> map = (HashMap) this.keyValueStorage.get(str);
        boolean z = false;
        if (map == null) {
            map = new HashMap<>();
            map.put(COUNT, Integer.toString(0));
            map.put(SYNC_TIME, Long.toString(0L));
            map.put(FULL_SYNC_TIME, Long.toString(0L));
        } else {
            if (this.timeUtil.elapsedTimeMillis() < Long.valueOf(map.get(SYNC_TIME)).longValue()) {
                map.put(SYNC_TIME, Long.toString(0L));
                map.put(FULL_SYNC_TIME, Long.toString(0L));
            }
            if (!map.containsKey(FULL_SYNC_TIME)) {
                map.put(FULL_SYNC_TIME, Long.toString(0L));
                z = true;
            }
            if (z) {
                this.keyValueStorage.set(str, map);
            }
            return map;
        }
        z = true;
        if (!map.containsKey(FULL_SYNC_TIME)) {
            map.put(FULL_SYNC_TIME, Long.toString(0L));
            z = true;
        }
        if (z) {
            this.keyValueStorage.set(str, map);
        }
        return map;
    }

    public boolean isFullSyncSatisfied(String str) {
        SyncListener syncListener = getSyncListener(str);
        return syncListener != null && syncListener.isFullSyncEnabled() && getElapsedTimeSinceFullSync(str) > 86400000;
    }

    @Override // com.helpshift.controllers.DataSyncCompletionListener
    public void switchUserComplete(String str) {
        retryForDependentDataTypes(getSyncListener(DataTypes.SWITCH_USER));
    }

    @Override // com.helpshift.controllers.DataSyncCompletionListener
    public void firstDeviceSyncComplete() {
        retryForDependentDataTypes(getSyncListener(DataTypes.DEVICE));
    }

    private void retryForDependentDataTypes(SyncListener syncListener) {
        Set<String> dependentChildDataTypes;
        if (syncListener == null || (dependentChildDataTypes = syncListener.getDependentChildDataTypes()) == null) {
            return;
        }
        Iterator<String> it = dependentChildDataTypes.iterator();
        while (it.hasNext()) {
            triggerSync(false, it.next());
        }
    }

    public Set<String> getDataTypesWithChangedData() {
        return this.dataTypesWithChangedData;
    }

    private void addDataTypeWithChangedData(String str) {
        if (this.dataTypesWithChangedData == null) {
            this.dataTypesWithChangedData = new HashSet();
        }
        this.dataTypesWithChangedData.add(str);
    }

    @Override // com.helpshift.app.LifecycleListener
    public void onForeground() {
        triggerSync(true, DataTypes.SWITCH_USER, DataTypes.USER, DataTypes.ANALYTICS_EVENT);
    }

    @Override // com.helpshift.app.LifecycleListener
    public void onBackground() {
        cancelBatcherJob();
        triggerSync(true, DataTypes.SWITCH_USER, DataTypes.DEVICE, DataTypes.USER, DataTypes.SESSION, DataTypes.ANALYTICS_EVENT);
    }

    private void startBatcherThread() {
        if (this.handler == null) {
            HandlerThread handlerThread = new HandlerThread("HS-cm-agg-sync");
            handlerThread.start();
            this.handler = new Handler(handlerThread.getLooper());
        }
    }

    void cleanUpBatcherJob() {
        this.isBatcherScheduled.compareAndSet(true, false);
        if (this.dataTypesWithChangedData != null) {
            this.dataTypesWithChangedData.clear();
        }
    }

    private void cancelBatcherJob() {
        cleanUpBatcherJob();
        if (this.handler == null || this.batcherJob == null) {
            return;
        }
        this.handler.removeCallbacks(getBatcherJob());
    }

    private boolean isDataTypeAllowedForImmediateSync(String str) {
        return str.equals(DataTypes.USER) || str.equals(DataTypes.ANALYTICS_EVENT) || (str.equals(DataTypes.DEVICE) && InfoModelFactory.getInstance().sdkInfoModel.getDevicePropertiesSyncImmediately().booleanValue()) || str.equals(DataTypes.SWITCH_USER);
    }
}
