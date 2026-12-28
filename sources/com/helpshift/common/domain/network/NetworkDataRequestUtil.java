package com.helpshift.common.domain.network;

import android.support.v4.app.NotificationCompat;
import com.helpshift.account.domainmodel.ClearedUserDM;
import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.account.domainmodel.UserManagerDM;
import com.helpshift.common.StringUtils;
import com.helpshift.common.platform.network.NetworkRequestDAO;
import com.helpshift.support.res.values.HSConsts;
import java.text.DecimalFormat;
import java.text.DecimalFormatSymbols;
import java.util.HashMap;
import java.util.Locale;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class NetworkDataRequestUtil {
    public static HashMap<String, String> getUserRequestData(UserManagerDM userManagerDM) {
        return getUserRequestData(userManagerDM != null ? userManagerDM.getActiveUser() : null);
    }

    public static HashMap<String, String> getUserRequestData(UserDM userDM) {
        HashMap<String, String> map = new HashMap<>();
        if (userDM != null) {
            if (!StringUtils.isEmpty(userDM.getDeviceId())) {
                map.put("did", userDM.getDeviceId());
            }
            if (!StringUtils.isEmpty(userDM.getIdentifier())) {
                map.put("uid", userDM.getIdentifier());
            }
            if (!StringUtils.isEmpty(userDM.getEmail())) {
                map.put(NotificationCompat.CATEGORY_EMAIL, userDM.getEmail());
            }
            if (!StringUtils.isEmpty(userDM.getAuthToken())) {
                map.put("user_auth_token", userDM.getAuthToken());
            }
        }
        return map;
    }

    public static HashMap<String, String> getUserRequestData(ClearedUserDM clearedUserDM) {
        HashMap<String, String> map = new HashMap<>();
        if (clearedUserDM != null) {
            if (!StringUtils.isEmpty(clearedUserDM.deviceId)) {
                map.put("did", clearedUserDM.deviceId);
            }
            if (!StringUtils.isEmpty(clearedUserDM.identifier)) {
                map.put("uid", clearedUserDM.identifier);
            }
            if (!StringUtils.isEmpty(clearedUserDM.email)) {
                map.put(NotificationCompat.CATEGORY_EMAIL, clearedUserDM.email);
            }
            if (!StringUtils.isEmpty(clearedUserDM.authToken)) {
                map.put("user_auth_token", clearedUserDM.authToken);
            }
        }
        return map;
    }

    public static Map<String, String> cleanData(Map<String, String> map) {
        String str;
        HashMap map2 = new HashMap();
        for (String str2 : map.keySet()) {
            if (str2 != null && (str = map.get(str2)) != null) {
                map2.put(str2, str);
            }
        }
        return map2;
    }

    public static Map<String, Object> getSdkMeta() {
        HashMap map = new HashMap();
        map.put(HSConsts.ISSUE_ARCHIVAL_KEY, true);
        map.put(HSConsts.READ_STATUS_KEY, true);
        map.put(HSConsts.CORRECT_LANGUAGE_CODE_KEY, true);
        map.put(HSConsts.AGENT_TYPING_INDICATOR_KEY, true);
        map.put(HSConsts.ENABLE_FULL_PRIVACY_KEY, true);
        map.put("cb", true);
        return map;
    }

    public static String getAdjustedTimestamp(NetworkRequestDAO networkRequestDAO) {
        float serverTimeDelta = networkRequestDAO.getServerTimeDelta();
        DecimalFormat decimalFormat = new DecimalFormat("0.000", new DecimalFormatSymbols(Locale.US));
        double dCurrentTimeMillis = System.currentTimeMillis();
        Double.isNaN(dCurrentTimeMillis);
        double d = serverTimeDelta;
        Double.isNaN(d);
        return decimalFormat.format((dCurrentTimeMillis / 1000.0d) + d);
    }
}
