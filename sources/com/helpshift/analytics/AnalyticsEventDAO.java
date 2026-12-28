package com.helpshift.analytics;

import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public interface AnalyticsEventDAO {
    Map<String, HashMap<String, String>> getUnsentAnalytics();

    void removeAnalyticsData(String str);

    void saveUnsentAnalyticsData(String str, HashMap<String, String> map);
}
