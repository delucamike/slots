package com.helpshift.util;

import android.os.SystemClock;
import com.helpshift.analytics.AnalyticsEventKey;
import com.helpshift.model.InfoModelFactory;
import java.text.DecimalFormat;

/* JADX INFO: loaded from: classes.dex */
public class TimeUtil {
    @Deprecated
    public static String getAdjustedTimestamp(Float f) {
        DecimalFormat decimalFormat = HSFormat.tsSecFormatter;
        double dCurrentTimeMillis = System.currentTimeMillis();
        Double.isNaN(dCurrentTimeMillis);
        String str = decimalFormat.format(dCurrentTimeMillis / 1000.0d);
        if (f == null || f.floatValue() == 0.0f) {
            return str;
        }
        double dCurrentTimeMillis2 = System.currentTimeMillis();
        Double.isNaN(dCurrentTimeMillis2);
        Double dValueOf = Double.valueOf(dCurrentTimeMillis2 / 1000.0d);
        DecimalFormat decimalFormat2 = HSFormat.tsSecFormatter;
        double dDoubleValue = dValueOf.doubleValue();
        double dFloatValue = f.floatValue();
        Double.isNaN(dFloatValue);
        return decimalFormat2.format(dDoubleValue + dFloatValue);
    }

    public static long getAdjustedTimeInMillis(Float f) {
        long jCurrentTimeMillis = System.currentTimeMillis();
        return (f == null || f.floatValue() == 0.0f) ? jCurrentTimeMillis : (long) (jCurrentTimeMillis + (f.floatValue() * 1000.0f));
    }

    public static long getCurrentTimeInMillis() {
        return getAdjustedTimeInMillis(InfoModelFactory.getInstance().sdkInfoModel.getServerTimeDelta());
    }

    public static String getCurrentTimestamp() {
        return getAdjustedTimestamp(InfoModelFactory.getInstance().sdkInfoModel.getServerTimeDelta());
    }

    public static String getSinceText(long j) {
        long jCurrentTimeMillis = (System.currentTimeMillis() / 1000) - j;
        if (jCurrentTimeMillis < 60) {
            return jCurrentTimeMillis + AnalyticsEventKey.SEARCH_QUERY;
        }
        if (jCurrentTimeMillis < 3600) {
            return (jCurrentTimeMillis / 60) + "m";
        }
        if (jCurrentTimeMillis < 86400) {
            return (jCurrentTimeMillis / 3600) + "h";
        }
        return (jCurrentTimeMillis / 86400) + "d";
    }

    public long elapsedTimeMillis() {
        return SystemClock.elapsedRealtime();
    }
}
