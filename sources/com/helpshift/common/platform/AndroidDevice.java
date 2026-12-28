package com.helpshift.common.platform;

import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.content.res.Configuration;
import android.content.res.Resources;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;
import android.os.Build;
import android.os.Environment;
import android.os.StatFs;
import android.provider.Settings;
import android.telephony.TelephonyManager;
import android.text.format.DateFormat;
import android.util.DisplayMetrics;
import com.facebook.internal.AnalyticsEvents;
import com.helpshift.common.StringUtils;
import com.helpshift.common.dao.BackupDAO;
import com.helpshift.common.domain.network.NetworkConstants;
import com.helpshift.common.util.HSDateFormatSpec;
import com.helpshift.meta.dto.DeviceDiskSpaceDTO;
import com.helpshift.support.util.PermissionUtil;
import com.helpshift.util.ApplicationUtil;
import com.helpshift.util.HSLogger;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.GregorianCalendar;
import java.util.Locale;
import java.util.TimeZone;
import java.util.UUID;

/* JADX INFO: loaded from: classes.dex */
public class AndroidDevice implements Device {
    public static final String KEY_DEVICE_ID = "key_support_device_id";
    private static final String KEY_PUSH_TOKEN = "key_push_token";
    private BackupDAO backupDAO;
    private String cacheDeviceId;
    private String cachedPushToken;
    private final Context context;
    private KVStore kvStore;

    @Override // com.helpshift.common.platform.Device
    public String getApiVersion() {
        return NetworkConstants.apiVersion;
    }

    @Override // com.helpshift.common.platform.Device
    public String getPlatformName() {
        return "Android";
    }

    @Override // com.helpshift.common.platform.Device
    public String getSDKVersion() {
        return "7.6.3";
    }

    AndroidDevice(Context context, KVStore kVStore, BackupDAO backupDAO) {
        this.context = context;
        this.kvStore = kVStore;
        this.backupDAO = backupDAO;
    }

    @Override // com.helpshift.common.platform.Device
    public String getOSVersion() {
        return Build.VERSION.RELEASE;
    }

    @Override // com.helpshift.common.platform.Device
    public int getOSVersionNumber() {
        return Build.VERSION.SDK_INT;
    }

    @Override // com.helpshift.common.platform.Device
    public String getAppVersion() {
        return ApplicationUtil.getApplicationVersion(this.context);
    }

    @Override // com.helpshift.common.platform.Device
    public String getAppName() {
        return ApplicationUtil.getApplicationName(this.context);
    }

    @Override // com.helpshift.common.platform.Device
    public String getAppIdentifier() {
        return this.context.getPackageName();
    }

    @Override // com.helpshift.common.platform.Device
    public String getLanguage() {
        return Locale.getDefault().toString();
    }

    @Override // com.helpshift.common.platform.Device
    public String getDeviceModel() {
        return Build.MODEL;
    }

    @Override // com.helpshift.common.platform.Device
    public String getRom() {
        return System.getProperty("os.version") + ":" + Build.FINGERPRINT;
    }

    @Override // com.helpshift.common.platform.Device
    public String getSimCountryIso() {
        TelephonyManager telephonyManager = (TelephonyManager) this.context.getSystemService("phone");
        return telephonyManager == null ? "" : telephonyManager.getSimCountryIso();
    }

    @Override // com.helpshift.common.platform.Device
    public String getTimeStamp() {
        return new SimpleDateFormat(HSDateFormatSpec.STORAGE_TIME_PATTERN, Locale.ENGLISH).format(new Date());
    }

    @Override // com.helpshift.common.platform.Device
    public String getCarrierName() {
        TelephonyManager telephonyManager = (TelephonyManager) this.context.getSystemService("phone");
        return telephonyManager == null ? "" : telephonyManager.getNetworkOperatorName();
    }

    @Override // com.helpshift.common.platform.Device
    public String getNetworkType() {
        NetworkInfo activeNetworkInfo;
        String typeName = null;
        try {
            ConnectivityManager connectivityManager = (ConnectivityManager) this.context.getSystemService("connectivity");
            if (connectivityManager != null && (activeNetworkInfo = connectivityManager.getActiveNetworkInfo()) != null) {
                typeName = activeNetworkInfo.getTypeName();
            }
        } catch (SecurityException unused) {
        }
        return typeName == null ? AnalyticsEvents.PARAMETER_DIALOG_OUTCOME_VALUE_UNKNOWN : typeName;
    }

    @Override // com.helpshift.common.platform.Device
    public String getBatteryStatus() {
        Intent intentRegisterReceiver = this.context.registerReceiver(null, new IntentFilter("android.intent.action.BATTERY_CHANGED"));
        if (intentRegisterReceiver == null) {
            return "Not charging";
        }
        int intExtra = intentRegisterReceiver.getIntExtra("status", -1);
        return intExtra == 2 || intExtra == 5 ? "Charging" : "Not charging";
    }

    @Override // com.helpshift.common.platform.Device
    public String getBatteryLevel() {
        Intent intentRegisterReceiver = this.context.registerReceiver(null, new IntentFilter("android.intent.action.BATTERY_CHANGED"));
        if (intentRegisterReceiver == null) {
            return "";
        }
        return ((int) ((intentRegisterReceiver.getIntExtra("level", -1) / intentRegisterReceiver.getIntExtra("scale", -1)) * 100.0f)) + "%";
    }

    @Override // com.helpshift.common.platform.Device
    public DeviceDiskSpaceDTO getDiskSpace() {
        double d;
        double d2;
        StatFs statFs = new StatFs(Environment.getDataDirectory().getPath());
        if (Build.VERSION.SDK_INT >= 18) {
            double availableBlocksLong = statFs.getAvailableBlocksLong();
            double blockSizeLong = statFs.getBlockSizeLong();
            Double.isNaN(availableBlocksLong);
            Double.isNaN(blockSizeLong);
            double dRound = Math.round(((availableBlocksLong * blockSizeLong) / 1.073741824E9d) * 100.0d);
            Double.isNaN(dRound);
            d = dRound / 100.0d;
            double blockCountLong = statFs.getBlockCountLong();
            double blockSizeLong2 = statFs.getBlockSizeLong();
            Double.isNaN(blockCountLong);
            Double.isNaN(blockSizeLong2);
            double dRound2 = Math.round(((blockCountLong * blockSizeLong2) / 1.073741824E9d) * 100.0d);
            Double.isNaN(dRound2);
            d2 = dRound2 / 100.0d;
        } else {
            double availableBlocks = statFs.getAvailableBlocks();
            double blockSize = statFs.getBlockSize();
            Double.isNaN(availableBlocks);
            Double.isNaN(blockSize);
            double dRound3 = Math.round(((availableBlocks * blockSize) / 1.073741824E9d) * 100.0d);
            Double.isNaN(dRound3);
            d = dRound3 / 100.0d;
            double blockCount = statFs.getBlockCount();
            double blockSize2 = statFs.getBlockSize();
            Double.isNaN(blockCount);
            Double.isNaN(blockSize2);
            double dRound4 = Math.round(((blockCount * blockSize2) / 1.073741824E9d) * 100.0d);
            Double.isNaN(dRound4);
            d2 = dRound4 / 100.0d;
        }
        return new DeviceDiskSpaceDTO(d2 + " GB", d + " GB", null, null);
    }

    @Override // com.helpshift.common.platform.Device
    public Device.PermissionState checkPermission(Device.PermissionType permissionType) {
        switch (permissionType) {
            case READ_STORAGE:
                return checkStoragePermissions("android.permission.READ_EXTERNAL_STORAGE");
            case WRITE_STORAGE:
                return checkStoragePermissions("android.permission.WRITE_EXTERNAL_STORAGE");
            default:
                return null;
        }
    }

    @Override // com.helpshift.common.platform.Device
    public Locale getLocale() {
        Configuration configuration = this.context.getResources().getConfiguration();
        if (Build.VERSION.SDK_INT >= 24) {
            return configuration.getLocales().get(0);
        }
        return configuration.locale;
    }

    @Override // com.helpshift.common.platform.Device
    public void changeLocale(Locale locale) {
        Resources resources = this.context.getResources();
        DisplayMetrics displayMetrics = resources.getDisplayMetrics();
        Configuration configuration = resources.getConfiguration();
        configuration.locale = locale;
        resources.updateConfiguration(configuration, displayMetrics);
    }

    @Override // com.helpshift.common.platform.Device
    public boolean is24HourFormat() {
        return DateFormat.is24HourFormat(this.context);
    }

    @Override // com.helpshift.common.platform.Device
    public String getTimeZoneId() {
        return TimeZone.getDefault().getID();
    }

    @Override // com.helpshift.common.platform.Device
    public long getTimeZoneOffSet() {
        TimeZone timeZone = new GregorianCalendar().getTimeZone();
        return timeZone.getRawOffset() + timeZone.getDSTSavings();
    }

    @Override // com.helpshift.common.platform.Device
    public String getDeviceId() {
        if (this.cacheDeviceId != null) {
            return this.cacheDeviceId;
        }
        this.cacheDeviceId = this.kvStore.getString(KEY_DEVICE_ID);
        if (StringUtils.isEmpty(this.cacheDeviceId)) {
            this.cacheDeviceId = (String) this.backupDAO.getValue(KEY_DEVICE_ID);
            if (!StringUtils.isEmpty(this.cacheDeviceId)) {
                this.kvStore.setString(KEY_DEVICE_ID, this.cacheDeviceId);
            }
        } else {
            this.backupDAO.storeValue(KEY_DEVICE_ID, this.cacheDeviceId);
        }
        if (StringUtils.isEmpty(this.cacheDeviceId)) {
            this.cacheDeviceId = UUID.randomUUID().toString();
            this.kvStore.setString(KEY_DEVICE_ID, this.cacheDeviceId);
            this.backupDAO.storeValue(KEY_DEVICE_ID, this.cacheDeviceId);
        }
        return this.cacheDeviceId;
    }

    @Override // com.helpshift.common.platform.Device
    public String getPushToken() {
        if (this.cachedPushToken == null) {
            this.cachedPushToken = this.kvStore.getString(KEY_PUSH_TOKEN);
        }
        return this.cachedPushToken;
    }

    @Override // com.helpshift.common.platform.Device
    public void setPushToken(String str) {
        this.kvStore.setString(KEY_PUSH_TOKEN, str);
        this.cachedPushToken = str;
    }

    @Override // com.helpshift.common.platform.Device
    public String getAndroidId() {
        try {
            return Settings.Secure.getString(this.context.getContentResolver(), "android_id");
        } catch (Exception e) {
            HSLogger.e("AndroidDevice", "Exception while getting android_id", e);
            return null;
        }
    }

    void updateDeviceIdInBackupDAO() {
        String string = this.kvStore.getString(KEY_DEVICE_ID);
        if (StringUtils.isEmpty(string)) {
            return;
        }
        this.backupDAO.storeValue(KEY_DEVICE_ID, string);
    }

    private Device.PermissionState checkStoragePermissions(String str) {
        int oSVersionNumber = getOSVersionNumber();
        if (oSVersionNumber < 19) {
            return Device.PermissionState.AVAILABLE;
        }
        if (ApplicationUtil.isPermissionGranted(this.context, str)) {
            return Device.PermissionState.AVAILABLE;
        }
        if (oSVersionNumber < 23) {
            return Device.PermissionState.UNAVAILABLE;
        }
        if (PermissionUtil.hasPermissionInManifest(this.context, str)) {
            return Device.PermissionState.REQUESTABLE;
        }
        return Device.PermissionState.UNAVAILABLE;
    }
}
