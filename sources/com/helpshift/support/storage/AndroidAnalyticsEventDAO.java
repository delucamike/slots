package com.helpshift.support.storage;

import com.helpshift.analytics.AnalyticsEventDAO;
import com.helpshift.common.StringUtils;
import com.helpshift.common.platform.KVStore;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class AndroidAnalyticsEventDAO implements AnalyticsEventDAO {
    private static final String KEY_UNSENT_ANALYTICS_EVENTS = "unsent_analytics_events";
    private KVStore kvStore;

    public AndroidAnalyticsEventDAO(KVStore kVStore) {
        this.kvStore = kVStore;
    }

    @Override // com.helpshift.analytics.AnalyticsEventDAO
    public void saveUnsentAnalyticsData(String str, HashMap<String, String> map) {
        HashMap<String, HashMap<String, String>> unSentAnalyticFromDB = getUnSentAnalyticFromDB();
        unSentAnalyticFromDB.put(str, map);
        this.kvStore.setSerializable(KEY_UNSENT_ANALYTICS_EVENTS, unSentAnalyticFromDB);
    }

    @Override // com.helpshift.analytics.AnalyticsEventDAO
    public void removeAnalyticsData(String str) {
        if (StringUtils.isEmpty(str)) {
            return;
        }
        HashMap<String, HashMap<String, String>> unSentAnalyticFromDB = getUnSentAnalyticFromDB();
        unSentAnalyticFromDB.remove(str);
        if (unSentAnalyticFromDB.size() == 0) {
            this.kvStore.setSerializable(KEY_UNSENT_ANALYTICS_EVENTS, null);
        } else {
            this.kvStore.setSerializable(KEY_UNSENT_ANALYTICS_EVENTS, unSentAnalyticFromDB);
        }
    }

    @Override // com.helpshift.analytics.AnalyticsEventDAO
    public Map<String, HashMap<String, String>> getUnsentAnalytics() {
        return getUnSentAnalyticFromDB();
    }

    private HashMap<String, HashMap<String, String>> getUnSentAnalyticFromDB() {
        Object serializable = this.kvStore.getSerializable(KEY_UNSENT_ANALYTICS_EVENTS);
        if (serializable == null) {
            return new HashMap<>();
        }
        return (HashMap) serializable;
    }
}
