package com.deltadna.android.sdk.notifications;

import android.content.Context;
import android.content.pm.PackageManager;
import android.content.res.Resources;
import android.os.Bundle;
import android.support.annotation.DrawableRes;
import android.util.Log;
import java.io.Serializable;
import java.util.HashMap;
import java.util.Locale;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class PushMessage implements Serializable {
    protected static final String MESSAGE = "alert";
    private static final String TAG = "deltaDNA " + PushMessage.class.getSimpleName();
    protected static final String TITLE = "title";
    public final Map<String, String> data;
    public final String from;

    @DrawableRes
    public final int icon;
    public final long id;

    @DrawableRes
    public final int largeIcon;
    public final String message;
    public final String title;

    PushMessage(Context context, String str, Map<String, String> map) {
        this.from = str;
        this.data = new HashMap(map);
        this.id = getId(map);
        this.icon = getIcon(context);
        this.largeIcon = getLargeIcon(context);
        this.title = getTitle(context, map);
        this.message = getMessage(map);
    }

    protected long getId(Map<String, String> map) {
        if (!map.containsKey("_ddCampaign")) {
            return -1L;
        }
        try {
            return Long.parseLong(map.get("_ddCampaign"));
        } catch (NumberFormatException e) {
            Log.w(TAG, "Failed parsing _ddCampaign to a long", e);
            return -1L;
        }
    }

    @DrawableRes
    protected int getIcon(Context context) {
        Bundle bundle = MetaData.get(context);
        if (bundle.containsKey("ddna_notification_icon")) {
            try {
                Object obj = bundle.get("ddna_notification_icon");
                int iIntValue = 0;
                if (obj instanceof String) {
                    iIntValue = context.getResources().getIdentifier(bundle.getString("ddna_notification_icon"), "drawable", context.getPackageName());
                } else if (obj instanceof Integer) {
                    iIntValue = ((Integer) obj).intValue();
                } else {
                    Object[] objArr = new Object[1];
                    objArr[0] = obj == null ? "null" : obj.getClass();
                    Log.w(BuildConfig.LOG_TAG, String.format("Unexpected type %s for ddna_notification_icon", objArr));
                }
                if (iIntValue != 0) {
                    return iIntValue;
                }
                Log.w(TAG, "Failed to find drawable resource for ddna_notification_icon");
            } catch (Resources.NotFoundException e) {
                Log.w(TAG, "Failed to find drawable resource for ddna_notification_icon", e);
            }
        }
        try {
            int i = context.getPackageManager().getApplicationInfo(context.getPackageName(), 128).icon;
            if (i != 0) {
                return i;
            }
            Log.w(TAG, "Failed to find application's icon");
        } catch (PackageManager.NameNotFoundException e2) {
            Log.w(TAG, "Failed to find application's icon", e2);
        }
        return R.drawable.ddna_ic_stat_logo;
    }

    protected int getLargeIcon(Context context) {
        Bundle bundle = MetaData.get(context);
        if (bundle.containsKey("ddna_notification_large_icon")) {
            try {
                Object obj = bundle.get("ddna_notification_large_icon");
                int iIntValue = 0;
                if (obj instanceof String) {
                    iIntValue = context.getResources().getIdentifier(bundle.getString("ddna_notification_large_icon"), "drawable", context.getPackageName());
                } else if (obj instanceof Integer) {
                    iIntValue = ((Integer) obj).intValue();
                } else {
                    Object[] objArr = new Object[1];
                    objArr[0] = obj == null ? "null" : obj.getClass();
                    Log.d(BuildConfig.LOG_TAG, String.format("Unexpected type %s for ddna_notification_large_icon", objArr));
                }
                if (iIntValue != 0) {
                    return iIntValue;
                }
                Log.d(TAG, "Failed to find drawable resource for ddna_notification_large_icon");
            } catch (Resources.NotFoundException e) {
                Log.w(TAG, "Failed to find drawable resource for ddna_notification_large_icon", e);
            }
        }
        try {
            int i = context.getPackageManager().getApplicationInfo(context.getPackageName(), 128).icon;
            if (i != 0) {
                return i;
            }
            Log.w(TAG, "Failed to find application's icon");
        } catch (PackageManager.NameNotFoundException e2) {
            Log.w(TAG, "Failed to find application's icon", e2);
        }
        return R.drawable.ddna_ic_stat_logo;
    }

    protected String getTitle(Context context, Map<String, String> map) {
        if (map.containsKey("title")) {
            return map.get("title");
        }
        Bundle bundle = MetaData.get(context);
        if (bundle.containsKey("ddna_notification_title")) {
            Object obj = bundle.get("ddna_notification_title");
            if (obj instanceof String) {
                return (String) obj;
            }
            if (obj instanceof Integer) {
                try {
                    return context.getString(((Integer) obj).intValue());
                } catch (Resources.NotFoundException e) {
                    Log.w(TAG, "Failed to find string resource for ddna_notification_title", e);
                }
            } else {
                Log.w(TAG, String.format(Locale.US, "Found %s for %s, only string literals or string resources allowed", obj, "ddna_notification_title"));
            }
        }
        return String.valueOf(context.getPackageManager().getApplicationLabel(context.getApplicationInfo()));
    }

    protected String getMessage(Map<String, String> map) {
        if (!map.containsKey(MESSAGE)) {
            Log.w(TAG, "Failed to find notification message in playload");
            return "";
        }
        return map.get(MESSAGE);
    }

    public String toString() {
        return String.format(Locale.US, "%s{from: %s, data: %s, id: %d, icon: %s, title: %s, message: %s}", getClass().getSimpleName(), this.from, this.data, Long.valueOf(this.id), Integer.valueOf(this.icon), this.title, this.message);
    }
}
