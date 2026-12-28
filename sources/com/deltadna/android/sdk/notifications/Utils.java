package com.deltadna.android.sdk.notifications;

import android.content.Context;
import android.content.Intent;
import android.os.Build;
import android.os.Bundle;
import android.util.Log;
import java.util.Map;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
class Utils {
    static Bundle convert(Map<String, String> map) {
        Bundle bundle = new Bundle(map.size());
        for (Map.Entry<String, String> entry : map.entrySet()) {
            bundle.putString(entry.getKey(), entry.getValue());
        }
        return bundle;
    }

    static String convert(Bundle bundle) {
        JSONObject jSONObject = new JSONObject();
        for (String str : bundle.keySet()) {
            try {
                if (Build.VERSION.SDK_INT < 19) {
                    jSONObject.put(str, bundle.get(str));
                } else {
                    jSONObject.put(str, JSONObject.wrap(bundle.get(str)));
                }
            } catch (JSONException e) {
                Log.w(BuildConfig.LOG_TAG, e);
            }
        }
        return jSONObject.toString();
    }

    static Intent wrapWithReceiver(Context context, Intent intent) {
        synchronized (DDNANotifications.class) {
            if (DDNANotifications.receiver != null) {
                intent.setClass(context, DDNANotifications.receiver);
            }
        }
        return intent;
    }

    private Utils() {
    }
}
