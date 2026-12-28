package com.helpshift.util;

import android.content.Context;
import android.util.Log;
import com.facebook.internal.ServerProtocol;
import com.facebook.share.internal.ShareConstants;
import com.helpshift.configuration.domainmodel.SDKConfigurationDM;
import com.helpshift.support.Support;
import com.helpshift.support.constants.FaqsColumns;
import com.helpshift.support.util.DynamicFormUtil;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
public class ConfigParserUtil {
    private static final String TAG = "ConfigParserUtil";

    public static Map<String, Object> parseConfigDictionary(Context context, String str) throws JSONException {
        return parseConfigDictionary(context, HSJSONUtils.toMap(new JSONObject(str)));
    }

    public static HashMap parseMetaDataMap(String str) throws JSONException {
        HashMap<String, Object> map = HSJSONUtils.toMap(new JSONObject(str));
        fixMetaData(map);
        return map;
    }

    public static Map<String, Object> parseConfigDictionary(Context context, Map<String, Object> map) {
        if (map == null) {
            return new HashMap();
        }
        Object obj = map.get(SDKConfigurationDM.ENABLE_CONTACT_US);
        if (obj != null) {
            if (obj.equals("yes") || obj.equals("always")) {
                map.put(SDKConfigurationDM.ENABLE_CONTACT_US, Support.EnableContactUs.ALWAYS);
            } else if (obj.equals("no") || obj.equals("never")) {
                map.put(SDKConfigurationDM.ENABLE_CONTACT_US, Support.EnableContactUs.NEVER);
            } else if (obj.equals("after_viewing_faqs")) {
                map.put(SDKConfigurationDM.ENABLE_CONTACT_US, Support.EnableContactUs.AFTER_VIEWING_FAQS);
            } else if (obj.equals("after_marking_answer_unhelpful")) {
                map.put(SDKConfigurationDM.ENABLE_CONTACT_US, Support.EnableContactUs.AFTER_MARKING_ANSWER_UNHELPFUL);
            }
        }
        Object obj2 = map.get("notificationIcon");
        if (obj2 instanceof String) {
            int identifier = context.getResources().getIdentifier((String) obj2, "drawable", context.getPackageName());
            if (identifier != 0) {
                map.put("notificationIcon", Integer.valueOf(identifier));
            } else {
                map.remove("notificationIcon");
            }
        }
        Object obj3 = map.get("largeNotificationIcon");
        if (obj3 instanceof String) {
            int identifier2 = context.getResources().getIdentifier((String) obj3, "drawable", context.getPackageName());
            if (identifier2 != 0) {
                map.put("largeNotificationIcon", Integer.valueOf(identifier2));
            } else {
                map.remove("largeNotificationIcon");
            }
        }
        Object obj4 = map.get("notificationSound");
        if (obj4 instanceof String) {
            int identifier3 = context.getResources().getIdentifier((String) obj4, "raw", context.getPackageName());
            if (identifier3 != 0) {
                map.put("notificationSound", Integer.valueOf(identifier3));
            } else {
                map.remove("notificationSound");
            }
        }
        HashSet hashSet = new HashSet();
        hashSet.add(SDKConfigurationDM.ENABLE_IN_APP_NOTIFICATION);
        hashSet.add(SDKConfigurationDM.REQUIRE_EMAIL);
        hashSet.add(SDKConfigurationDM.HIDE_NAME_AND_EMAIL);
        hashSet.add("enableFullPrivacy");
        hashSet.add(SDKConfigurationDM.SHOW_SEARCH_ON_NEW_CONVERSATION);
        hashSet.add(SDKConfigurationDM.GOTO_CONVERSATION_AFTER_CONTACT_US);
        hashSet.add(SDKConfigurationDM.SHOW_CONVERSATION_RESOLUTION_QUESTION_API);
        hashSet.add("enableDefaultFallbackLanguage");
        hashSet.add("enableChat");
        hashSet.add("enableInboxPolling");
        hashSet.add("enableLogging");
        hashSet.add("disableErrorReporting");
        hashSet.add("disableHelpshiftBranding");
        hashSet.add(SDKConfigurationDM.SHOW_CONVERSATION_INFO_SCREEN);
        hashSet.add(SDKConfigurationDM.DISABLE_APP_LAUNCH_EVENT);
        hashSet.add(SDKConfigurationDM.ENABLE_TYPING_INDICATOR);
        Map<String, Object> mapReplaceWithBoolean = replaceWithBoolean(hashSet, map);
        HashMap map2 = (HashMap) mapReplaceWithBoolean.get("hs-custom-metadata");
        fixMetaData(map2);
        if (map2 != null) {
            mapReplaceWithBoolean.put("hs-custom-metadata", map2);
        }
        HashMap map3 = new HashMap();
        HashMap map4 = (HashMap) mapReplaceWithBoolean.remove(Support.CustomIssueFieldKey);
        if (map4 != null && map4.size() > 0) {
            for (Map.Entry entry : map4.entrySet()) {
                if (entry.getValue() != null) {
                    map3.put(entry.getKey(), ((ArrayList) entry.getValue()).toArray(new String[((ArrayList) entry.getValue()).size()]));
                }
            }
        }
        if (map3.size() > 0) {
            mapReplaceWithBoolean.put(Support.CustomIssueFieldKey, map3);
        }
        HashMap map5 = (HashMap) mapReplaceWithBoolean.get("withTagsMatching");
        if (map5 != null) {
            ArrayList arrayList = (ArrayList) map5.get(FaqsColumns.TAGS);
            if (arrayList != null && arrayList.size() > 0) {
                map5.put(FaqsColumns.TAGS, (String[]) arrayList.toArray(new String[0]));
            }
            mapReplaceWithBoolean.put("withTagsMatching", map5);
        }
        List flowListForKey = parseFlowListForKey(context, mapReplaceWithBoolean, "customContactUsFlows");
        if (flowListForKey != null) {
            mapReplaceWithBoolean.put("customContactUsFlows", flowListForKey);
        }
        return mapReplaceWithBoolean;
    }

    private static List parseFlowListForKey(Context context, Map<String, Object> map, String str) {
        List list;
        try {
            list = (List) map.get(str);
        } catch (ClassCastException e) {
            Log.i(TAG, "parseFlowListForKey", e);
            list = null;
        }
        if (list != null) {
            return parseFlowList(context, list);
        }
        return null;
    }

    public static List parseFlowList(Context context, List<HashMap<String, Object>> list) {
        for (HashMap<String, Object> map : list) {
            if ("dynamicFormFlow".equals((String) map.get("type"))) {
                parseFlowListForKey(context, map, ShareConstants.WEB_DIALOG_PARAM_DATA);
            } else {
                map.put("config", parseConfigDictionary(context, (HashMap) map.get("config")));
            }
        }
        return DynamicFormUtil.toFlowList(context, list);
    }

    private static Map<String, Object> replaceWithBoolean(HashSet<String> hashSet, Map<String, Object> map) {
        for (String str : hashSet) {
            Object obj = map.get(str);
            if (obj instanceof String) {
                if (obj.equals("yes")) {
                    map.put(str, true);
                } else if (obj.equals("no")) {
                    map.put(str, false);
                }
            }
        }
        return map;
    }

    private static void fixMetaData(HashMap<String, Object> map) {
        if (map == null) {
            return;
        }
        for (String str : map.keySet()) {
            Object obj = map.get(str);
            if (obj instanceof String) {
                String string = obj.toString();
                if (string.equalsIgnoreCase("yes") || string.equalsIgnoreCase("no")) {
                    map.put(str, Boolean.valueOf(string.equalsIgnoreCase("yes") ? ServerProtocol.DIALOG_RETURN_SCOPES_TRUE : "false"));
                }
            }
        }
        ArrayList arrayList = (ArrayList) map.get(Support.TagsKey);
        if (arrayList == null || arrayList.size() <= 0) {
            return;
        }
        map.put(Support.TagsKey, (String[]) arrayList.toArray(new String[0]));
    }
}
