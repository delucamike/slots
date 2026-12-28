package com.kochava.base;

import android.annotation.SuppressLint;
import android.app.ActivityManager;
import android.content.ComponentName;
import android.content.ContentValues;
import android.content.Context;
import android.content.SharedPreferences;
import android.database.Cursor;
import android.database.DatabaseUtils;
import android.database.sqlite.SQLiteDatabase;
import android.database.sqlite.SQLiteOpenHelper;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;
import android.os.Build;
import android.os.Bundle;
import android.support.annotation.AnyThread;
import android.support.annotation.CheckResult;
import android.support.annotation.IntRange;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.VisibleForTesting;
import android.support.annotation.WorkerThread;
import android.support.v4.media.MediaDescriptionCompat;
import com.facebook.internal.ServerProtocol;
import com.facebook.share.internal.ShareConstants;
import com.helpshift.common.domain.network.NetworkConstants;
import com.helpshift.common.util.HSDateFormatSpec;
import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.lang.reflect.Array;
import java.net.HttpURLConnection;
import java.net.URL;
import java.net.URLDecoder;
import java.text.SimpleDateFormat;
import java.util.Arrays;
import java.util.Collection;
import java.util.Date;
import java.util.HashMap;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Locale;
import java.util.Map;
import java.util.TimeZone;
import org.jetbrains.annotations.Contract;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class d extends SQLiteOpenHelper {

    @NonNull
    private static final Object c = new Object();

    @NonNull
    private static final Object d = new Object();

    @VisibleForTesting
    @NonNull
    final Map<String, Object> a;

    @Nullable
    SQLiteDatabase b;

    @NonNull
    private final List<String> e;

    @NonNull
    private final SharedPreferences f;
    private int g;
    private int h;
    private boolean i;

    @AnyThread
    d(@NonNull Context context, boolean z) {
        super(context, "kodb", (SQLiteDatabase.CursorFactory) null, 5);
        this.a = new HashMap();
        this.e = Arrays.asList("consent", "init_last_sent", "kvinit_staleness", "kvinit_wait", "consent_last_prompt", "deeplink_ran");
        this.b = null;
        this.g = -1;
        this.h = -1;
        this.i = false;
        Tracker.a(5, "DAB", "Database", new Object[0]);
        this.f = context.getSharedPreferences("kosp", 0);
        a(context, z);
    }

    @Contract(pure = true)
    @CheckResult
    @AnyThread
    static double a(double d2, double d3, double d4) {
        if (d2 < d3) {
            return d3;
        }
        return d2 > d4 ? d4 : d2;
    }

    @Contract(pure = true)
    @CheckResult
    @AnyThread
    static double a(@Nullable Object obj, double d2) {
        Double dE = e(obj);
        return dE != null ? dE.doubleValue() : d2;
    }

    @Contract(pure = true)
    @CheckResult
    @AnyThread
    static int a(int i, int i2, int i3) {
        if (i < i2) {
            return i2;
        }
        return i > i3 ? i3 : i;
    }

    @Contract(pure = true)
    @AnyThread
    static int a(@Nullable Object obj, int i) {
        if (obj instanceof Integer) {
            int iIntValue = ((Integer) obj).intValue();
            if (iIntValue >= 0 && iIntValue <= 5) {
                return iIntValue;
            }
        } else if (obj instanceof String) {
            String str = (String) obj;
            if ("NONE".equalsIgnoreCase(str)) {
                return 0;
            }
            if ("ERROR".equalsIgnoreCase(str)) {
                return 1;
            }
            if ("WARN".equalsIgnoreCase(str)) {
                return 2;
            }
            if ("INFO".equalsIgnoreCase(str)) {
                return 3;
            }
            if ("DEBUG".equalsIgnoreCase(str)) {
                return 4;
            }
            if ("TRACE".equalsIgnoreCase(str)) {
                return 5;
            }
        }
        return i;
    }

    static long a() {
        return System.currentTimeMillis();
    }

    @Contract(pure = true)
    @CheckResult
    @AnyThread
    public static long a(@Nullable Object obj, long j) {
        Long lD = d(obj);
        return lD != null ? lD.longValue() : j;
    }

    @Contract(pure = true, value = "null -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static String a(@Nullable Object obj) {
        if (obj instanceof String) {
            return (String) obj;
        }
        if ((obj instanceof JSONObject) || (obj instanceof JSONArray)) {
            return obj.toString();
        }
        return null;
    }

    @Contract(pure = true)
    @NonNull
    @CheckResult
    @AnyThread
    static String a(@Nullable Object obj, @NonNull String str) {
        String strA = a(obj);
        return strA != null ? strA : str;
    }

    @WorkerThread
    @NonNull
    static String a(@NonNull String str, @NonNull String str2) throws IOException {
        String property;
        BufferedReader bufferedReader;
        StringBuilder sb;
        HttpURLConnection httpURLConnection = (HttpURLConnection) new URL(str).openConnection();
        try {
            property = System.getProperty("http.agent");
            while (true) {
                String line = bufferedReader.readLine();
                if (line == null) {
                    bufferedReader.close();
                    String string = sb.toString();
                    Tracker.a(4, "DAB", "post", "RECEIVE>", property, str, string, "<RECEIVE");
                    httpURLConnection.disconnect();
                    return string;
                }
                sb.append(line);
            }
        } catch (Exception e) {
            Tracker.a(4, "DAB", "post", e);
            property = null;
        }
        if (property != null && !property.trim().isEmpty()) {
            httpURLConnection.setRequestProperty("User-Agent", property);
        }
        Object[] objArr = new Object[5];
        objArr[0] = "SEND>";
        objArr[1] = property != null ? property : "Unable to gather UserAgent";
        objArr[2] = str;
        objArr[3] = str2;
        objArr[4] = "<SEND";
        Tracker.a(4, "DAB", "post", objArr);
        httpURLConnection.setRequestProperty("Content-Type", "application/json; charset=UTF-8");
        httpURLConnection.setRequestMethod("POST");
        httpURLConnection.setConnectTimeout(NetworkConstants.UPLOAD_CONNECT_TIMEOUT);
        httpURLConnection.setReadTimeout(NetworkConstants.UPLOAD_CONNECT_TIMEOUT);
        httpURLConnection.setDoInput(true);
        httpURLConnection.setDoOutput(true);
        httpURLConnection.connect();
        OutputStreamWriter outputStreamWriter = new OutputStreamWriter(httpURLConnection.getOutputStream(), "UTF-8");
        outputStreamWriter.write(str2);
        outputStreamWriter.close();
        bufferedReader = new BufferedReader(new InputStreamReader(httpURLConnection.getInputStream(), "UTF-8"));
        sb = new StringBuilder();
    }

    @NonNull
    @AnyThread
    static String a(@NonNull JSONArray jSONArray) {
        String string;
        try {
            string = jSONArray.toString();
        } catch (Throwable th) {
            Tracker.a(2, "DAB", "jsonArrayToSt", th);
            string = null;
        }
        return string == null ? "[]" : string;
    }

    @NonNull
    @AnyThread
    static String a(@NonNull JSONObject jSONObject) {
        String string;
        try {
            string = jSONObject.toString();
        } catch (Throwable th) {
            Tracker.a(2, "DAB", "jsonObjectToS", th);
            string = null;
        }
        return string == null ? "{}" : string;
    }

    static Map<String, String> a(@Nullable String str) {
        int i;
        LinkedHashMap linkedHashMap = new LinkedHashMap();
        if (str == null || str.isEmpty()) {
            return linkedHashMap;
        }
        try {
            for (String str2 : str.split("&")) {
                int iIndexOf = str2.indexOf("=");
                String strDecode = iIndexOf > 0 ? URLDecoder.decode(str2.substring(0, iIndexOf), "UTF-8") : str2;
                if (!linkedHashMap.containsKey(strDecode)) {
                    linkedHashMap.put(strDecode, (iIndexOf <= 0 || str2.length() <= (i = iIndexOf + 1)) ? null : URLDecoder.decode(str2.substring(i), "UTF-8"));
                }
            }
            return linkedHashMap;
        } catch (Throwable unused) {
            return null;
        }
    }

    @AnyThread
    private void a(@NonNull Context context, boolean z) {
        if (a(c("has_upgraded"), false)) {
            Tracker.a(4, "DAB", "upgradeSdk", "Skip");
            return;
        }
        a("has_upgraded", (Object) true);
        try {
            if (context.getPackageManager().getReceiverInfo(new ComponentName(context, "com.kochava.android.tracker.ReferralCapture"), 0) != null) {
                Tracker.a(1, "DAB", "upgradeSdk", "Legacy Broadcast Receiver found. Remove the following from your manifest!", "<receiver android:name=\"com.kochava.android.tracker.ReferralCapture\"\n    android:exported=\"true\">\n    <intent-filter>\n        <action android:name=\"com.android.vending.INSTALL_REFERRER\" />\n    </intent-filter>\n</receiver>");
            }
        } catch (Throwable unused) {
            Tracker.a(5, "DAB", "upgradeSdk", "Legacy broadcast receiver correctly removed");
        }
        try {
            SharedPreferences sharedPreferences = context.getSharedPreferences("ko.tr", 0);
            SharedPreferences sharedPreferences2 = context.getSharedPreferences("ko.dt.pt", 0);
            boolean z2 = sharedPreferences.getBoolean("initial_sent", false) && !sharedPreferences.contains("initial");
            String string = sharedPreferences.getString("attribution_data", null);
            String string2 = sharedPreferences2.getString("kochava_device_id", null);
            if (string2 != null) {
                Tracker.a(4, "DAB", "upgradeSdk", "2017");
                a(z2, string2.replace("STR::", ""), string);
                if (z) {
                    sharedPreferences.edit().clear().apply();
                    sharedPreferences2.edit().clear().apply();
                    context.deleteDatabase("ko.db");
                    return;
                }
                return;
            }
        } catch (Exception e) {
            Tracker.a(2, "DAB", "upgradeSdk", "2017", e);
        }
        try {
            SharedPreferences sharedPreferences3 = context.getSharedPreferences("initPrefs", 0);
            SharedPreferences sharedPreferences4 = context.getSharedPreferences("attributionPref", 0);
            boolean zEqualsIgnoreCase = ServerProtocol.DIALOG_RETURN_SCOPES_TRUE.equalsIgnoreCase(sharedPreferences3.getString("initBool", ""));
            String string3 = sharedPreferences4.getString("attributionData", null);
            String string4 = sharedPreferences3.getString("kochava_app_id_generated", null);
            if (string4 != null) {
                Tracker.a(4, "DAB", "upgradeSdk", "2016");
                a(zEqualsIgnoreCase, string4, string3);
                if (z) {
                    sharedPreferences3.edit().clear().apply();
                    sharedPreferences4.edit().clear().apply();
                    context.deleteDatabase("KochavaFeatureTracker");
                    return;
                }
                return;
            }
        } catch (Exception e2) {
            Tracker.a(2, "DAB", "upgradeSdk", "2016", e2);
        }
        try {
            SharedPreferences sharedPreferences5 = context.getSharedPreferences(context.getPackageName(), 0);
            boolean zContains = sharedPreferences5.contains("watchlistProperties");
            String string5 = sharedPreferences5.getString("kochava_queue_storage", null);
            boolean z3 = zContains && (string5 == null || !string5.contains("initial"));
            String string6 = sharedPreferences5.getString("attribution", null);
            String string7 = sharedPreferences5.getString("kochava_device_id", null);
            if (string7 != null) {
                Tracker.a(4, "DAB", "upgradeSdk", "unityV1_1");
                a(z3, string7, string6);
                if (z) {
                    sharedPreferences5.edit().clear().apply();
                    return;
                }
                return;
            }
        } catch (Exception e3) {
            Tracker.a(2, "DAB", "upgradeSdk", "unityV1_1", e3);
        }
        try {
            SharedPreferences sharedPreferences6 = context.getSharedPreferences(context.getPackageName() + ".v2.playerprefs", 0);
            boolean zContains2 = sharedPreferences6.contains("watchlistProperties");
            String string8 = sharedPreferences6.getString("kochava_queue_storage", null);
            boolean z4 = zContains2 && (string8 == null || !string8.contains("initial"));
            String string9 = sharedPreferences6.getString("attribution", null);
            String string10 = sharedPreferences6.getString("kochava_device_id", null);
            if (string10 != null) {
                Tracker.a(4, "DAB", "upgradeSdk", "unityV1_2");
                a(z4, string10, string9);
                if (z) {
                    sharedPreferences6.edit().clear().apply();
                }
            }
        } catch (Exception e4) {
            Tracker.a(2, "DAB", "upgradeSdk", "unityV1_2", e4);
        }
    }

    @AnyThread
    static void a(@Nullable Object obj, @NonNull JSONArray jSONArray, boolean z) {
        if (obj == null) {
            return;
        }
        if (!z) {
            for (int i = 0; i < jSONArray.length(); i++) {
                try {
                    if (obj.equals(jSONArray.opt(i))) {
                        return;
                    }
                } catch (Throwable th) {
                    Tracker.a(4, "DAB", "putJsonObject", obj, th);
                    return;
                }
            }
        }
        jSONArray.put(obj);
    }

    @AnyThread
    static void a(@Nullable String str, @Nullable Object obj, @NonNull JSONObject jSONObject) {
        a(str, obj, jSONObject, 2);
    }

    @AnyThread
    static void a(@Nullable String str, @Nullable Object obj, @NonNull JSONObject jSONObject, int i) {
        Object objF;
        if (str == null || obj == null || str.trim().isEmpty()) {
            Tracker.a(i, "DAB", "putJsonObject", "Invalid: " + str + " " + obj);
            return;
        }
        try {
            if (!(obj instanceof Boolean) && !(obj instanceof Number) && !(obj instanceof JSONObject) && !(obj instanceof JSONArray) && !(obj instanceof String)) {
                if (obj instanceof Date) {
                    SimpleDateFormat simpleDateFormat = new SimpleDateFormat(HSDateFormatSpec.STORAGE_TIME_PATTERN, Locale.US);
                    simpleDateFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
                    objF = simpleDateFormat.format((Date) obj);
                } else if ((obj instanceof Bundle) || (obj instanceof Map)) {
                    objF = f(obj);
                } else {
                    objF = ((obj instanceof Collection) || obj.getClass().isArray()) ? g(obj) : obj.toString();
                }
                jSONObject.put(str, objF);
                return;
            }
            jSONObject.put(str, obj);
        } catch (Throwable th) {
            Tracker.a(i, "DAB", "putJsonObject", str + " " + obj, th);
        }
    }

    @AnyThread
    static void a(@NonNull JSONArray jSONArray, @NonNull JSONArray jSONArray2) {
        for (int i = 0; i < jSONArray2.length(); i++) {
            try {
                jSONArray.put(jSONArray2.opt(i));
            } catch (Throwable th) {
                Tracker.a(5, "DAB", "mergeJsonArra", th);
            }
        }
    }

    @AnyThread
    static void a(@NonNull JSONObject jSONObject, boolean z) {
        int iA = (int) (a() / 1000);
        a(Tracker.ConsentPartner.KEY_GRANTED, Boolean.valueOf(z), jSONObject);
        a(Tracker.ConsentPartner.KEY_RESPONSE_TIME, Integer.valueOf(iA), jSONObject);
        JSONArray jSONArrayC = c(jSONObject.opt(Tracker.ConsentPartner.KEY_PARTNERS), true);
        for (int i = 0; i < jSONArrayC.length(); i++) {
            JSONObject jSONObjectB = b(jSONArrayC.opt(i), true);
            if (!z || !a(jSONObjectB.opt(Tracker.ConsentPartner.KEY_GRANTED), false)) {
                a(Tracker.ConsentPartner.KEY_GRANTED, Boolean.valueOf(z), jSONObjectB);
                a(Tracker.ConsentPartner.KEY_RESPONSE_TIME, Integer.valueOf(iA), jSONObjectB);
            }
        }
    }

    @AnyThread
    private void a(boolean z, @NonNull String str, @Nullable String str2) {
        Tracker.a(4, "DAB", "applySdkUpgra", Boolean.valueOf(z), str, str2);
        if (z) {
            a("initial_ever_sent", (Object) true);
            a("initial_needs_sent", (Object) false);
        }
        a("kochava_device_id", (Object) str);
        if (str2 != null) {
            a("attribution", (Object) l.a(str2));
        }
    }

    static boolean a(@NonNull Context context) {
        List<ActivityManager.RunningAppProcessInfo> runningAppProcesses;
        String packageName = context.getPackageName();
        ActivityManager activityManager = (ActivityManager) context.getSystemService("activity");
        if (activityManager == null || packageName == null || (runningAppProcesses = activityManager.getRunningAppProcesses()) == null || runningAppProcesses.size() == 0) {
            return true;
        }
        Iterator<ActivityManager.RunningAppProcessInfo> it = runningAppProcesses.iterator();
        while (true) {
            if (!it.hasNext()) {
                return false;
            }
            ActivityManager.RunningAppProcessInfo next = it.next();
            if (next != null && next.importance == 100) {
                for (String str : next.pkgList) {
                    if (packageName.equals(str)) {
                        return true;
                    }
                }
            }
        }
    }

    @Contract(pure = true)
    @AnyThread
    static boolean a(@NonNull Context context, @NonNull String str) {
        if (b(context, str)) {
            return Build.VERSION.SDK_INT < 23 || context.checkSelfPermission(str) == 0;
        }
        return false;
    }

    @Contract(pure = true, value = "null, _ -> false; _ , null -> false")
    @CheckResult
    @AnyThread
    static boolean a(@Nullable Object obj, @Nullable Object obj2) {
        if ((obj instanceof Boolean) && (obj2 instanceof Boolean)) {
            return obj.equals(obj2);
        }
        if ((obj instanceof Integer) && (obj2 instanceof Integer)) {
            return obj.equals(obj2);
        }
        if ((obj instanceof Long) && (obj2 instanceof Long)) {
            return obj.equals(obj2);
        }
        if ((obj instanceof Float) && (obj2 instanceof Float)) {
            return obj.equals(obj2);
        }
        if ((obj instanceof Double) && (obj2 instanceof Double)) {
            return Double.compare(((Double) obj).doubleValue(), ((Double) obj2).doubleValue()) == 0;
        }
        if ((obj instanceof String) && (obj2 instanceof String)) {
            return obj.equals(obj2);
        }
        if ((obj instanceof JSONObject) && (obj2 instanceof JSONObject)) {
            return c((JSONObject) obj, (JSONObject) obj2);
        }
        if ((obj instanceof JSONArray) && (obj2 instanceof JSONArray)) {
            return b((JSONArray) obj, (JSONArray) obj2);
        }
        return false;
    }

    @Contract(pure = true)
    @CheckResult
    @AnyThread
    static boolean a(@Nullable Object obj, boolean z) {
        Boolean boolB = b(obj);
        return boolB != null ? boolB.booleanValue() : z;
    }

    @Contract(pure = true, value = "null, _ -> false; _ , null -> false")
    @CheckResult
    @AnyThread
    static boolean a(@Nullable JSONArray jSONArray, @Nullable String str) {
        if (jSONArray != null && str != null) {
            for (int i = 0; i < jSONArray.length(); i++) {
                if (str.equalsIgnoreCase(a(jSONArray.opt(i)))) {
                    return true;
                }
            }
        }
        return false;
    }

    @AnyThread
    static boolean a(@NonNull JSONObject jSONObject, @NonNull JSONObject jSONObject2) {
        Iterator<String> itKeys = jSONObject2.keys();
        while (itKeys.hasNext()) {
            String next = itKeys.next();
            if (!a(jSONObject2.opt(next), jSONObject.opt(next))) {
                return false;
            }
        }
        return true;
    }

    @Contract(pure = true)
    @CheckResult
    @AnyThread
    static int b(@Nullable Object obj, int i) {
        Integer numC = c(obj);
        return numC != null ? numC.intValue() : i;
    }

    @Contract(pure = true, value = "null -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static Boolean b(@Nullable Object obj) {
        if (obj instanceof Boolean) {
            return (Boolean) obj;
        }
        if (obj instanceof String) {
            String str = (String) obj;
            if (Boolean.toString(true).equalsIgnoreCase(str) || Integer.toString(1).equalsIgnoreCase(str)) {
                return true;
            }
            if (Boolean.toString(false).equalsIgnoreCase(str) || Integer.toString(0).equalsIgnoreCase(str)) {
                return false;
            }
        }
        if (!(obj instanceof Integer)) {
            return null;
        }
        Integer num = (Integer) obj;
        if (1 == num.intValue()) {
            return true;
        }
        return num.intValue() == 0 ? false : null;
    }

    @Contract(pure = true, value = "_,true -> !null; null,false -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static JSONObject b(@Nullable Object obj, boolean z) {
        JSONObject jSONObjectF = f(obj);
        return (jSONObjectF == null && z) ? new JSONObject() : jSONObjectF;
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    static JSONObject b(@NonNull JSONArray jSONArray, @NonNull String str) {
        for (int i = 0; i < jSONArray.length(); i++) {
            JSONObject jSONObjectB = b(jSONArray.opt(i), true);
            if (str.equals(a(jSONObjectB.opt(Tracker.ConsentPartner.KEY_NAME)))) {
                return jSONObjectB;
            }
        }
        return null;
    }

    @AnyThread
    static void b(@NonNull JSONObject jSONObject, @NonNull JSONObject jSONObject2) {
        Iterator<String> itKeys = jSONObject2.keys();
        while (itKeys.hasNext()) {
            String next = itKeys.next();
            Object objOpt = jSONObject2.opt(next);
            if (objOpt != null) {
                try {
                    jSONObject.put(next, objOpt);
                } catch (Throwable th) {
                    Tracker.a(5, "DAB", "mergeJsonObje", th);
                }
            }
        }
    }

    @AnyThread
    static boolean b(@NonNull Context context) {
        NetworkInfo activeNetworkInfo;
        if (!b(context, "android.permission.ACCESS_NETWORK_STATE")) {
            return true;
        }
        try {
            ConnectivityManager connectivityManager = (ConnectivityManager) context.getSystemService("connectivity");
            return (connectivityManager == null || (activeNetworkInfo = connectivityManager.getActiveNetworkInfo()) == null || !activeNetworkInfo.isConnectedOrConnecting()) ? false : true;
        } catch (Throwable th) {
            Tracker.a(4, "DAB", "hasNetworkCon", th);
            return true;
        }
    }

    @Contract(pure = true)
    @AnyThread
    static boolean b(@NonNull Context context, @NonNull String str) {
        return context.getPackageManager().checkPermission(str, context.getPackageName()) == 0;
    }

    @Contract(pure = true, value = "null, _ -> false; _ , null -> false")
    @CheckResult
    @AnyThread
    static boolean b(@Nullable JSONArray jSONArray, @Nullable JSONArray jSONArray2) {
        boolean z;
        if (jSONArray == null || jSONArray2 == null || jSONArray.length() != jSONArray2.length()) {
            return false;
        }
        if (jSONArray.length() == 0) {
            return true;
        }
        boolean[] zArr = new boolean[jSONArray.length()];
        for (int i = 0; i < jSONArray.length(); i++) {
            Object objOpt = jSONArray.opt(i);
            int i2 = 0;
            while (true) {
                if (i2 >= jSONArray2.length()) {
                    z = false;
                    break;
                }
                if (!zArr[i2] && a(objOpt, jSONArray2.opt(i2))) {
                    zArr[i2] = true;
                    z = true;
                    break;
                }
                i2++;
            }
            if (!z) {
                return false;
            }
        }
        return true;
    }

    static int c(@NonNull JSONArray jSONArray, @NonNull JSONArray jSONArray2) {
        boolean z = false;
        for (int i = 0; i < jSONArray2.length(); i++) {
            JSONObject jSONObjectB = b(jSONArray2.opt(i), true);
            JSONObject jSONObjectB2 = b(jSONArray, a(jSONObjectB.opt(Tracker.ConsentPartner.KEY_NAME), ""));
            if (jSONObjectB2 == null) {
                a(Tracker.ConsentPartner.KEY_GRANTED, (Object) false, jSONObjectB);
                a(Tracker.ConsentPartner.KEY_RESPONSE_TIME, (Object) 0L, jSONObjectB);
                z = true;
            } else {
                a(Tracker.ConsentPartner.KEY_GRANTED, Boolean.valueOf(a(jSONObjectB2.opt(Tracker.ConsentPartner.KEY_GRANTED), false)), jSONObjectB);
                a(Tracker.ConsentPartner.KEY_RESPONSE_TIME, Long.valueOf(a(jSONObjectB2.opt(Tracker.ConsentPartner.KEY_RESPONSE_TIME), 0L)), jSONObjectB);
            }
        }
        if (z) {
            return 2;
        }
        return jSONArray.length() != jSONArray2.length() ? 1 : 0;
    }

    @Contract(pure = true, value = "null -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static Integer c(@Nullable Object obj) {
        if (obj instanceof Number) {
            return Integer.valueOf(((Number) obj).intValue());
        }
        if (!(obj instanceof String)) {
            return null;
        }
        try {
            return Integer.valueOf(Integer.parseInt((String) obj));
        } catch (Throwable unused) {
            return null;
        }
    }

    @Contract(pure = true, value = "_,true -> !null; null,false -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static JSONArray c(@Nullable Object obj, boolean z) {
        JSONArray jSONArrayG = g(obj);
        return (jSONArrayG == null && z) ? new JSONArray() : jSONArrayG;
    }

    @Contract(pure = true, value = "null, _ -> false; _ , null -> false")
    @CheckResult
    @AnyThread
    static boolean c(@Nullable JSONObject jSONObject, @Nullable JSONObject jSONObject2) {
        if (jSONObject == null || jSONObject2 == null || jSONObject.length() != jSONObject2.length()) {
            return false;
        }
        if (jSONObject.length() == 0) {
            return true;
        }
        Iterator<String> itKeys = jSONObject.keys();
        while (itKeys.hasNext()) {
            String next = itKeys.next();
            if (!a(jSONObject.opt(next), jSONObject2.opt(next))) {
                return false;
            }
        }
        return true;
    }

    @Contract(pure = true, value = "null -> null")
    @Nullable
    @CheckResult
    @AnyThread
    public static Long d(@Nullable Object obj) {
        if (obj instanceof Number) {
            return Long.valueOf(((Number) obj).longValue());
        }
        if (!(obj instanceof String)) {
            return null;
        }
        try {
            return Long.valueOf(Long.parseLong((String) obj));
        } catch (Throwable unused) {
            return null;
        }
    }

    @Contract(pure = true, value = "null -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static Double e(@Nullable Object obj) {
        if (obj instanceof Number) {
            return Double.valueOf(((Number) obj).doubleValue());
        }
        if (!(obj instanceof String)) {
            return null;
        }
        try {
            return Double.valueOf(Double.parseDouble((String) obj));
        } catch (Throwable unused) {
            return null;
        }
    }

    @Contract(pure = true, value = "null -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static JSONObject f(@Nullable Object obj) {
        if (obj instanceof JSONObject) {
            return (JSONObject) obj;
        }
        if (!(obj instanceof Bundle)) {
            try {
                if (obj instanceof String) {
                    return new JSONObject((String) obj);
                }
                if (obj instanceof Map) {
                    return new JSONObject((Map) obj);
                }
                return null;
            } catch (Throwable unused) {
                return null;
            }
        }
        Bundle bundle = (Bundle) obj;
        JSONObject jSONObject = new JSONObject();
        for (String str : bundle.keySet()) {
            a(str, bundle.get(str), jSONObject);
        }
        return jSONObject;
    }

    @Contract(pure = true, value = "null -> null")
    @Nullable
    @CheckResult
    @AnyThread
    static JSONArray g(@Nullable Object obj) {
        if (obj == null) {
            return null;
        }
        if (obj instanceof JSONArray) {
            return (JSONArray) obj;
        }
        if (obj instanceof Collection) {
            return new JSONArray((Collection) obj);
        }
        try {
            if (obj instanceof String) {
                return new JSONArray((String) obj);
            }
            if (obj.getClass().isArray()) {
                JSONArray jSONArray = new JSONArray();
                int length = Array.getLength(obj);
                for (int i = 0; i < length; i++) {
                    jSONArray.put(Array.get(obj, i));
                }
                return jSONArray;
            }
            return null;
        } catch (Throwable unused) {
        }
    }

    @WorkerThread
    @CheckResult
    @NonNull
    private SQLiteDatabase i() {
        if (this.b == null || !this.b.isOpen()) {
            Tracker.a(4, "DAB", "openDb", "Opening");
            this.b = getWritableDatabase();
            if (Build.VERSION.SDK_INT <= 16) {
                this.b.setLockingEnabled(false);
            }
            this.h = (int) DatabaseUtils.queryNumEntries(this.b, "events");
            this.g = (int) DatabaseUtils.queryNumEntries(this.b, "updates");
        } else {
            Tracker.a(5, "DAB", "openDb", "Already Open");
        }
        return this.b;
    }

    @WorkerThread
    final void a(@IntRange(from = 1) int i) {
        synchronized (c) {
            Tracker.a(4, "DAB", "removeEvent", Integer.toString(i));
            if (this.h > 0) {
                try {
                    int iDelete = i().delete("events", "_id IN (SELECT _id FROM events ORDER BY _id ASC LIMIT ?)", new String[]{Integer.toString(a(i, 1, b(c("batch_max_quantity"), 25)))});
                    if (iDelete > 0) {
                        this.h -= iDelete;
                    }
                } catch (Throwable th) {
                    Tracker.a(4, "DAB", "removeEvent", th);
                }
            } else {
                Tracker.a(2, "DAB", "removeEvent", "No events to remove");
            }
        }
    }

    final void a(@NonNull String str, @NonNull Object obj) {
        a(str, obj, this.i);
    }

    @AnyThread
    final void a(@NonNull String str, @NonNull Object obj, boolean z) {
        Map<String, Object> map;
        Object objValueOf;
        SharedPreferences.Editor editorPutString;
        synchronized (d) {
            if (obj instanceof Boolean) {
                if (z) {
                    editorPutString = this.f.edit().putBoolean(str, ((Boolean) obj).booleanValue());
                    editorPutString.apply();
                } else {
                    map = this.a;
                    objValueOf = (Boolean) obj;
                    map.put(str, objValueOf);
                }
            } else if (obj instanceof Integer) {
                if (z) {
                    editorPutString = this.f.edit().putInt(str, ((Integer) obj).intValue());
                    editorPutString.apply();
                } else {
                    map = this.a;
                    objValueOf = (Integer) obj;
                    map.put(str, objValueOf);
                }
            } else if (obj instanceof Float) {
                if (z) {
                    editorPutString = this.f.edit().putFloat(str, ((Float) obj).floatValue());
                    editorPutString.apply();
                } else {
                    map = this.a;
                    objValueOf = (Float) obj;
                    map.put(str, objValueOf);
                }
            } else if (obj instanceof Double) {
                if (z) {
                    editorPutString = this.f.edit().putLong(str, Double.doubleToRawLongBits(((Double) obj).doubleValue()));
                    editorPutString.apply();
                } else {
                    map = this.a;
                    objValueOf = Long.valueOf(Double.doubleToRawLongBits(((Double) obj).doubleValue()));
                    map.put(str, objValueOf);
                }
            } else if (obj instanceof String) {
                if (z) {
                    editorPutString = this.f.edit().putString(str, "STR::" + obj);
                    editorPutString.apply();
                } else {
                    map = this.a;
                    objValueOf = "STR::" + obj;
                    map.put(str, objValueOf);
                }
            } else if (obj instanceof JSONObject) {
                if (z) {
                    editorPutString = this.f.edit().putString(str, "JSO::" + obj.toString());
                    editorPutString.apply();
                } else {
                    map = this.a;
                    objValueOf = "JSO::" + obj.toString();
                    map.put(str, objValueOf);
                }
            } else if (!(obj instanceof JSONArray)) {
                Tracker.a(2, "DAB", "put", str + " Unrecognized Type");
            } else if (z) {
                editorPutString = this.f.edit().putString(str, "JSA::" + obj.toString());
                editorPutString.apply();
            } else {
                map = this.a;
                objValueOf = "JSA::" + obj.toString();
                map.put(str, objValueOf);
            }
        }
    }

    final void a(boolean z) {
        Object[] objArr = new Object[this.e.size()];
        for (int i = 0; i < this.e.size(); i++) {
            objArr[i] = c(this.e.get(i));
        }
        c();
        b(z);
        for (int i2 = 0; i2 < this.e.size(); i2++) {
            a(this.e.get(i2), objArr[i2], true);
        }
    }

    @WorkerThread
    final void b() {
        synchronized (c) {
            try {
                if (this.b == null || !this.b.isOpen()) {
                    Tracker.a(5, "DAB", "closeDb", "Already Closed");
                } else {
                    Tracker.a(4, "DAB", "closeDb", new Object[0]);
                    try {
                        this.b.execSQL("VACUUM");
                    } catch (Throwable th) {
                        Tracker.a(4, "DAB", "closeDb", th);
                    }
                    close();
                    this.b = null;
                }
            } catch (Throwable th2) {
                Tracker.a(5, "DAB", "closeDb", th2);
            }
        }
    }

    @AnyThread
    final void b(@NonNull String str) {
        synchronized (d) {
            this.f.edit().remove(str).apply();
            this.a.remove(str);
        }
    }

    @WorkerThread
    final void b(@NonNull JSONObject jSONObject) {
        synchronized (c) {
            Tracker.a(5, "DAB", "putEvent", jSONObject);
            try {
                ContentValues contentValues = new ContentValues();
                contentValues.put(ShareConstants.WEB_DIALOG_PARAM_DATA, a(jSONObject));
                if (i().insert("events", null, contentValues) != -1) {
                    this.h++;
                }
            } catch (Throwable th) {
                Tracker.a(4, "DAB", "putEvent", th);
            }
        }
    }

    @AnyThread
    final void b(boolean z) {
        synchronized (d) {
            this.f.edit().clear().apply();
            if (!z) {
                this.a.clear();
            }
        }
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    final Object c(@NonNull String str) {
        synchronized (d) {
            Object obj = this.a.get(str);
            if (obj == null) {
                obj = this.f.getAll().get(str);
            }
            if (obj instanceof Boolean) {
                return obj;
            }
            if (obj instanceof Integer) {
                return obj;
            }
            if (obj instanceof Float) {
                return obj;
            }
            if (obj instanceof Long) {
                return Double.valueOf(Double.longBitsToDouble(((Long) obj).longValue()));
            }
            if (obj instanceof String) {
                String str2 = (String) obj;
                if (str2.startsWith("STR::")) {
                    return str2.substring("STR::".length());
                }
                try {
                    if (str2.startsWith("JSO::")) {
                        return new JSONObject(str2.substring("JSO::".length()));
                    }
                    if (str2.startsWith("JSA::")) {
                        return new JSONArray(str2.substring("JSA::".length()));
                    }
                } catch (JSONException e) {
                    Tracker.a(4, "DAB", "get", e);
                }
            }
            if (obj != null) {
                Tracker.a(2, "DAB", "get", str + " Unrecognized Type");
            }
            return null;
        }
    }

    final void c() {
        synchronized (c) {
            while (g().length() != 0) {
                try {
                    f();
                } catch (Throwable th) {
                    Tracker.a(4, "DAB", "deleteDb", th);
                }
            }
            while (d().length() != 0) {
                a(25);
            }
            b();
        }
    }

    @WorkerThread
    final void c(@NonNull JSONObject jSONObject) {
        synchronized (c) {
            Tracker.a(5, "DAB", "putUpdate", jSONObject);
            try {
                ContentValues contentValues = new ContentValues();
                contentValues.put(ShareConstants.WEB_DIALOG_PARAM_DATA, a(jSONObject));
                if (i().insert("updates", null, contentValues) != -1) {
                    this.g++;
                }
            } catch (Throwable th) {
                Tracker.a(4, "DAB", "putUpdate", th);
            }
        }
    }

    @AnyThread
    final void c(boolean z) {
        Object obj;
        synchronized (d) {
            if (this.i == z) {
                return;
            }
            this.i = z;
            if (this.i) {
                SharedPreferences.Editor editorEdit = this.f.edit();
                for (String str : this.a.keySet()) {
                    Object obj2 = this.a.get(str);
                    if (obj2 instanceof Boolean) {
                        editorEdit.putBoolean(str, ((Boolean) obj2).booleanValue());
                    } else if (obj2 instanceof Float) {
                        editorEdit.putFloat(str, ((Float) obj2).floatValue());
                    } else if (obj2 instanceof Integer) {
                        editorEdit.putInt(str, ((Integer) obj2).intValue());
                    } else if (obj2 instanceof Long) {
                        editorEdit.putLong(str, ((Long) obj2).longValue());
                    } else if (obj2 instanceof String) {
                        editorEdit.putString(str, (String) obj2);
                    }
                }
                editorEdit.apply();
                this.a.clear();
            } else {
                Map<String, ?> all = this.f.getAll();
                for (String str2 : all.keySet()) {
                    if (!this.e.contains(str2) && (obj = all.get(str2)) != null) {
                        this.a.put(str2, obj);
                    }
                }
            }
        }
    }

    @WorkerThread
    @Contract(pure = true)
    @NonNull
    @CheckResult
    final JSONArray d() {
        synchronized (c) {
            Tracker.a(5, "DAB", "takeEvent", new Object[0]);
            JSONArray jSONArray = new JSONArray();
            if (this.h == 0) {
                return jSONArray;
            }
            Cursor cursor = null;
            try {
                try {
                    Cursor cursorRawQuery = i().rawQuery("SELECT data FROM events ORDER BY _id ASC LIMIT ?", new String[]{Integer.toString(b(c("batch_max_quantity"), 25))});
                    while (cursorRawQuery.moveToNext()) {
                        try {
                            jSONArray.put(f(cursorRawQuery.getString(0)));
                        } catch (Throwable th) {
                            th = th;
                            cursor = cursorRawQuery;
                            Tracker.a(4, "DAB", "takeEvent", th);
                            if (cursor != null) {
                                cursor.close();
                            }
                        }
                    }
                    if (cursorRawQuery != null) {
                        cursorRawQuery.close();
                    }
                } catch (Throwable th2) {
                    th = th2;
                }
                Tracker.a(5, "DAB", "takeEvent", jSONArray);
                return jSONArray;
            } catch (Throwable th3) {
                th = th3;
            }
        }
    }

    @WorkerThread
    @Contract(pure = true)
    @SuppressLint({"CheckResult"})
    @CheckResult
    final int e() {
        int i;
        synchronized (c) {
            try {
                try {
                    i();
                    Tracker.a(4, "DAB", "getEventCount", Integer.valueOf(this.h));
                    i = this.h;
                } catch (Throwable th) {
                    Tracker.a(4, "DAB", "getEventCount", th);
                    return 0;
                }
            } catch (Throwable th2) {
                throw th2;
            }
        }
        return i;
    }

    @WorkerThread
    final void f() {
        synchronized (c) {
            Tracker.a(4, "DAB", "removeUpdate", new Object[0]);
            if (this.g > 0) {
                try {
                    if (i().delete("updates", "_id IN (SELECT _id FROM updates ORDER BY _id ASC LIMIT 1)", null) > 0) {
                        this.g--;
                    }
                } catch (Throwable th) {
                    Tracker.a(4, "DAB", "removeUpdate", th);
                }
            } else {
                Tracker.a(2, "DAB", "removeUpdate", "No updates to remove");
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:29:0x0058 A[Catch: all -> 0x0066, TryCatch #2 {, blocks: (B:4:0x0003, B:14:0x002f, B:26:0x0049, B:29:0x0058, B:30:0x005b, B:34:0x0064, B:33:0x005f), top: B:40:0x0003 }] */
    /* JADX WARN: Code duplicated, block: B:32:0x005e  */
    /* JADX WARN: Code duplicated, block: B:33:0x005f A[Catch: all -> 0x0066, TryCatch #2 {, blocks: (B:4:0x0003, B:14:0x002f, B:26:0x0049, B:29:0x0058, B:30:0x005b, B:34:0x0064, B:33:0x005f), top: B:40:0x0003 }] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r4v0, types: [java.lang.Object[]] */
    /* JADX WARN: Type inference failed for: r4v2 */
    /* JADX WARN: Type inference failed for: r4v3, types: [android.database.Cursor] */
    @WorkerThread
    @Contract(pure = true)
    @NonNull
    @CheckResult
    final JSONObject g() {
        JSONObject jSONObject;
        Cursor cursorRawQuery;
        synchronized (c) {
            ?? r4 = new Object[0];
            Tracker.a(5, "DAB", "takeUpdate", r4);
            jSONObject = null;
            if (this.g > 0) {
                try {
                    try {
                        cursorRawQuery = i().rawQuery("SELECT data FROM updates ORDER BY _id ASC LIMIT 1", null);
                        try {
                            jSONObject = cursorRawQuery.moveToFirst() ? f(cursorRawQuery.getString(0)) : null;
                            if (cursorRawQuery != null) {
                                cursorRawQuery.close();
                            }
                        } catch (Throwable th) {
                            th = th;
                            Tracker.a(4, "DAB", "takeUpdate", th);
                            if (cursorRawQuery != null) {
                            }
                            Tracker.a(5, "DAB", "takeUpdate", jSONObject);
                            if (jSONObject != null) {
                                jSONObject = new JSONObject();
                            }
                            return jSONObject;
                        }
                    } catch (Throwable th2) {
                        th = th2;
                        if (r4 != 0) {
                            r4.close();
                        }
                        throw th;
                    }
                } catch (Throwable th3) {
                    th = th3;
                    cursorRawQuery = null;
                }
                Tracker.a(5, "DAB", "takeUpdate", jSONObject);
            }
            if (jSONObject != null) {
                jSONObject = new JSONObject();
            }
        }
        return jSONObject;
    }

    @WorkerThread
    @Contract(pure = true)
    @SuppressLint({"CheckResult"})
    @CheckResult
    final int h() {
        int i;
        synchronized (c) {
            try {
                try {
                    i();
                    Tracker.a(4, "DAB", "getUpdateCoun", Integer.valueOf(this.g));
                    i = this.g;
                } catch (Throwable th) {
                    Tracker.a(4, "DAB", "getUpdateCoun", th);
                    return 0;
                }
            } catch (Throwable th2) {
                throw th2;
            }
        }
        return i;
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    @WorkerThread
    public final void onCreate(@NonNull SQLiteDatabase sQLiteDatabase) {
        synchronized (c) {
            Tracker.a(5, "DAB", "onCreate", new Object[0]);
            try {
                sQLiteDatabase.execSQL("CREATE TABLE events (_id INTEGER PRIMARY KEY AUTOINCREMENT, data TEXT NOT NULL);");
                sQLiteDatabase.execSQL("CREATE TABLE updates (_id INTEGER PRIMARY KEY AUTOINCREMENT, data TEXT NOT NULL);");
            } catch (Throwable th) {
                Tracker.a(5, "DAB", "onCreate", th);
            }
        }
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    @WorkerThread
    public final void onUpgrade(@NonNull SQLiteDatabase sQLiteDatabase, @IntRange(from = MediaDescriptionCompat.BT_FOLDER_TYPE_MIXED) int i, @IntRange(from = MediaDescriptionCompat.BT_FOLDER_TYPE_MIXED) int i2) {
        synchronized (c) {
            Tracker.a(5, "DAB", "onUpgrade", Integer.toString(i) + "," + Integer.toString(i2));
            try {
                sQLiteDatabase.execSQL("DROP TABLE IF EXISTS events");
                sQLiteDatabase.execSQL("DROP TABLE IF EXISTS updates");
                onCreate(sQLiteDatabase);
                b();
            } catch (Throwable th) {
                Tracker.a(5, "DAB", "onUpgrade", th);
            }
        }
    }
}
