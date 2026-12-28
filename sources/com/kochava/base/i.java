package com.kochava.base;

import android.support.annotation.AnyThread;
import android.support.annotation.CheckResult;
import android.support.annotation.IntRange;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.WorkerThread;
import android.support.v4.app.NotificationCompat;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v7.widget.ActivityChooserView;
import com.facebook.GraphResponse;
import com.facebook.internal.NativeProtocol;
import com.facebook.internal.ServerProtocol;
import com.facebook.share.internal.ShareConstants;
import java.io.IOException;
import java.io.UnsupportedEncodingException;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Iterator;
import java.util.Locale;
import java.util.TimeZone;
import java.util.UUID;
import java.util.concurrent.TimeUnit;
import org.jetbrains.annotations.Contract;
import org.json.JSONArray;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
abstract class i implements Runnable {

    @NonNull
    private static final Object b = new Object();

    @NonNull
    final h a;
    private final boolean c;
    private final long d;
    private final boolean e;
    private int g = 0;
    private int h = 0;
    private boolean i = false;
    private boolean j = false;
    private boolean k = false;
    private final long f = d.a();

    @AnyThread
    i(@NonNull h hVar, boolean z) {
        this.a = hVar;
        this.c = z;
        this.e = hVar.i.l();
        this.d = hVar.s;
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:35:0x0087  */
    static int a(@NonNull JSONObject jSONObject) {
        switch (d.a(jSONObject.opt(NativeProtocol.WEB_DIALOG_ACTION), "")) {
            case "init":
                return 0;
            case "initial":
                return 1;
            case "session":
                JSONObject jSONObjectF = d.f(jSONObject.opt(ShareConstants.WEB_DIALOG_PARAM_DATA));
                return (jSONObjectF == null || !"pause".equalsIgnoreCase(d.a(jSONObjectF.opt(ServerProtocol.DIALOG_PARAM_STATE), ""))) ? 2 : 3;
            case "update":
                return 4;
            case "get_attribution":
                return 5;
            case "event":
                return 6;
            case "identityLink":
                return 7;
            case "deeplink":
                return 8;
            case "push_token_add":
                return 9;
            case "push_token_remove":
                return 10;
            default:
                return 6;
        }
    }

    @NonNull
    private String a(@NonNull Object obj) throws IOException {
        if (obj instanceof JSONObject) {
            JSONObject jSONObject = (JSONObject) obj;
            b(jSONObject);
            return d.a(jSONObject);
        }
        if (!(obj instanceof JSONArray)) {
            throw new IOException("Invalid Payload Type");
        }
        JSONArray jSONArray = (JSONArray) obj;
        for (int i = 0; i < jSONArray.length(); i++) {
            b(d.b(jSONArray.opt(i), true));
        }
        return d.a(jSONArray);
    }

    static void a(int i, @NonNull JSONObject jSONObject) {
        String str;
        String str2;
        switch (i) {
            case 0:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "init";
                break;
            case 1:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "initial";
                break;
            case 2:
            case 3:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "session";
                break;
            case 4:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "update";
                break;
            case 5:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "get_attribution";
                break;
            case 6:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = NotificationCompat.CATEGORY_EVENT;
                break;
            case 7:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "identityLink";
                break;
            case 8:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "deeplink";
                break;
            case 9:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "push_token_add";
                break;
            case 10:
                str = NativeProtocol.WEB_DIALOG_ACTION;
                str2 = "push_token_remove";
                break;
            default:
                return;
        }
        d.a(str, str2, jSONObject);
    }

    private static void a(@NonNull d dVar, @NonNull JSONObject jSONObject) {
        String str;
        String strA = d.a(dVar.c("ext_date"));
        StringBuilder sb = new StringBuilder();
        sb.append("2018-05-01T20:19:09Z");
        if (strA != null) {
            str = " (" + strA + ")";
        } else {
            str = "";
        }
        sb.append(str);
        d.a("sdk_build_date", sb.toString(), jSONObject);
    }

    private static void a(@NonNull d dVar, @NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray) {
        JSONObject jSONObjectF;
        if (jSONArray == null || d.a(jSONArray, "identity_link") || (jSONObjectF = d.f(dVar.c("identity_link_all"))) == null) {
            return;
        }
        dVar.b("identity_link");
        d.a("identity_link", jSONObjectF, jSONObject);
    }

    private static void a(@NonNull d dVar, @NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray, @Nullable JSONArray jSONArray2) {
        JSONObject jSONObjectF = d.f(dVar.c("custom"));
        if (jSONObjectF == null || jSONObjectF.length() <= 0) {
            return;
        }
        Iterator<String> itKeys = jSONObjectF.keys();
        while (itKeys.hasNext()) {
            String next = itKeys.next();
            String strA = d.a(jSONObjectF.opt(next));
            if (strA == null || !d.a(jSONArray2, next) || d.a(jSONArray, next)) {
                Tracker.a(4, "TSK", "addCustomItem", "Custom item not in whitelist. Ignoring.", next, strA);
            } else {
                d.a(next, strA, jSONObject);
            }
        }
    }

    private static void a(@NonNull d dVar, @NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray, boolean z) {
        if (jSONArray == null || d.a(jSONArray, "app_limit_tracking")) {
            return;
        }
        if (!z || d.a(dVar.c("app_limit_trackingupd"), false)) {
            dVar.a("app_limit_trackingupd", (Object) false);
            boolean zB = d.b(dVar.c("app_limit_tracking"));
            if (zB == null) {
                if (z) {
                    return;
                } else {
                    zB = false;
                }
            }
            d.a("app_limit_tracking", zB, jSONObject);
        }
    }

    static void a(@NonNull JSONObject jSONObject, @NonNull d dVar) {
        String strA = d.a(dVar.c("kochava_app_id_override"));
        if (strA != null || (strA = d.a(dVar.c("kochava_app_id"))) != null) {
            d.a("kochava_app_id", strA, jSONObject);
        }
        String strA2 = d.a(dVar.c("kochava_device_id"));
        if (strA2 != null) {
            d.a("kochava_device_id", strA2, jSONObject);
        }
    }

    private static void a(@NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray, int i) {
        if (jSONArray == null || d.a(jSONArray, "state_active_count")) {
            return;
        }
        d.a("state_active_count", Integer.valueOf(i), jSONObject);
    }

    private static void a(@NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray, boolean z) {
        if (jSONArray == null || d.a(jSONArray, "state_active")) {
            return;
        }
        d.a("state_active", Boolean.valueOf(z), jSONObject);
    }

    @Contract(pure = true)
    @NonNull
    private String b(int i) {
        switch (i) {
            case 0:
                String strOptString = this.a.c.optString("url_init", null);
                return strOptString == null ? "https://kvinit-prod.api.kochava.com/track/kvinit" : strOptString;
            case 1:
                String strOptString2 = this.a.c.optString("url_initial", null);
                return strOptString2 == null ? "https://control.kochava.com/track/json" : strOptString2;
            case 2:
            case 3:
            case 6:
            case 8:
                String strOptString3 = this.a.c.optString("url_event", null);
                return strOptString3 == null ? "https://control.kochava.com/track/json" : strOptString3;
            case 4:
                String strOptString4 = this.a.c.optString("url_update", null);
                return strOptString4 == null ? "https://control.kochava.com/track/json" : strOptString4;
            case 5:
                String strOptString5 = this.a.c.optString("url_get_attribution", null);
                return strOptString5 == null ? "https://control.kochava.com/track/kvquery" : strOptString5;
            case 7:
                String strOptString6 = this.a.c.optString("url_identity_link", null);
                return strOptString6 == null ? "https://control.kochava.com/track/json" : strOptString6;
            case 9:
                String strOptString7 = this.a.c.optString("url_push_token_add", null);
                return strOptString7 == null ? "https://token.api.kochava.com/token/add" : strOptString7;
            case 10:
                String strOptString8 = this.a.c.optString("url_push_token_remove", null);
                return strOptString8 == null ? "https://token.api.kochava.com/token/remove" : strOptString8;
            default:
                return "https://control.kochava.com/track/json";
        }
    }

    private static void b(@NonNull d dVar, @NonNull JSONObject jSONObject) {
        String strA = d.a(dVar.c("partner_name"));
        if (strA != null) {
            d.a("partner_name", strA, jSONObject);
        }
    }

    @WorkerThread
    private static void b(@NonNull d dVar, @NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray) {
        if (d.a(jSONArray, "conversion_type") || d.a(jSONArray, "conversion_data")) {
            return;
        }
        String strA = d.a(dVar.c("referrer"));
        if (strA == null) {
            String strA2 = d.a(jSONObject.opt("installer_package"), "");
            boolean z = d.f(jSONObject.opt("install_referrer")) != null && "ok".equals(d.a(jSONObject.opt("status"), ""));
            if ("com.android.vending".equalsIgnoreCase(strA2) && !z) {
                try {
                    ReferralReceiver.a.await(10L, TimeUnit.SECONDS);
                } catch (InterruptedException e) {
                    Tracker.a(4, "TSK", "addConversion", e);
                }
            }
            strA = d.a(dVar.c("referrer"));
        }
        String strA3 = d.a(dVar.c("referrer_source"));
        if (strA == null || strA3 == null) {
            return;
        }
        d.a("conversion_type", strA3, jSONObject);
        d.a("conversion_data", strA, jSONObject);
    }

    private void b(@NonNull JSONObject jSONObject) {
        byte[] bytes;
        SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss", Locale.US);
        simpleDateFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
        String str = simpleDateFormat.format(new Date(d.a()));
        StringBuilder sb = new StringBuilder();
        sb.append(d.a(jSONObject.opt("nt_id"), ""));
        sb.append(d.a(jSONObject.opt("kochava_app_id"), ""));
        sb.append(d.a(jSONObject.opt("kochava_device_id"), ""));
        sb.append(d.a(jSONObject.opt("sdk_version"), ""));
        sb.append(str);
        JSONObject jSONObjectB = d.b(jSONObject.opt(ShareConstants.WEB_DIALOG_PARAM_DATA), true);
        for (String str2 : new String[]{"adid", "android_id", "fire_adid", "fb_attribution_id", "custom", "custom_id", "conversion_data"}) {
            sb.append(d.a(jSONObjectB.opt(str2), ""));
        }
        for (String str3 : new String[]{"usertime"}) {
            sb.append(Integer.toString(d.b(jSONObjectB.opt(str3), 0)));
        }
        JSONObject jSONObjectF = d.f(jSONObjectB.opt("ids"));
        if (jSONObjectF != null) {
            sb.append(d.a(jSONObjectF.opt(NotificationCompat.CATEGORY_EMAIL), ""));
        }
        JSONObject jSONObjectF2 = d.f(jSONObjectB.opt("install_referrer"));
        if (jSONObjectF2 != null) {
            sb.append(d.a(jSONObjectF2.opt("referrer"), ""));
            sb.append(d.a(jSONObjectF2.opt("status"), ""));
            Integer numC = d.c(jSONObjectF2.opt("install_begin_time"));
            if (numC != null) {
                sb.append(Integer.toString(numC.intValue()));
            }
            Integer numC2 = d.c(jSONObjectF2.opt("referrer_click_time"));
            if (numC2 != null) {
                sb.append(Integer.toString(numC2.intValue()));
            }
        }
        try {
            bytes = sb.toString().getBytes("UTF-8");
        } catch (UnsupportedEncodingException e) {
            Tracker.a(4, "TSK", "processPayloa", e);
            bytes = new byte[0];
        }
        long j = 0;
        for (byte b2 : bytes) {
            j += (long) (b2 & 255);
        }
        d.a("send_date", str + "." + String.format(Locale.US, "%03d", Long.valueOf(j % 1000)) + "Z", jSONObject);
    }

    private static void c(@NonNull d dVar, @NonNull JSONObject jSONObject) {
        JSONObject jSONObjectF = d.f(dVar.c("identity_link"));
        if (jSONObjectF != null) {
            dVar.b("identity_link");
            d.b(jSONObject, jSONObjectF);
        }
    }

    @Contract(pure = true)
    final long a() {
        return this.c ? this.d : this.a.s;
    }

    @WorkerThread
    @CheckResult
    @Nullable
    final JSONObject a(int i, @NonNull Object obj) {
        JSONObject jSONObject = null;
        try {
            if (d.b(this.a.a)) {
                jSONObject = new JSONObject(d.a(b(i), a(obj)));
            } else {
                Tracker.a(4, "TSK", "post", "Error: No Network Connection");
            }
        } catch (Throwable th) {
            Tracker.a(4, "TSK", "post", th);
        }
        return jSONObject;
    }

    @WorkerThread
    final void a(@IntRange(from = MediaDescriptionCompat.BT_FOLDER_TYPE_MIXED, to = 2147483647L) int i) {
        Tracker.a(4, "TSK", "wakeSelf", Integer.toString(i));
        this.a.a(this, d.a(i, 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED) * 1000);
    }

    @WorkerThread
    final void a(int i, @NonNull JSONObject jSONObject, @NonNull JSONObject jSONObject2) {
        String str;
        Double dValueOf;
        String str2;
        String str3;
        boolean zB;
        JSONObject jSONObjectB = d.b(this.a.d.c("dp_options"), true);
        JSONObject jSONObjectB2 = d.b(this.a.d.c("dp_override"), true);
        JSONArray jSONArrayG = d.g(this.a.d.c("blacklist"));
        JSONArray jSONArrayG2 = d.g(this.a.d.c("whitelist"));
        Tracker.a(5, "TSK", "buildPayload", "Main");
        c.a(this.a.a, this.a.d, jSONObjectB, jSONObjectB2, this.a.b, jSONArrayG, jSONArrayG2, i, jSONObject2);
        synchronized (b) {
            Tracker.a(5, "TSK", "buildPayload", "Extra in lock");
            if (jSONArrayG == null && (i == 6 || i == 8 || i == 2 || i == 3)) {
                d.a("backfilled", (Object) true, jSONObject);
            }
            a(i, jSONObject);
            a(jSONObject, this.a.d);
            d.a("sdk_protocol", Integer.toString(11), jSONObject);
            d.a("sdk_version", d.a(this.a.d.c("sdk_version"), ""), jSONObject);
            d.a("nt_id", this.a.n + "-" + UUID.randomUUID().toString(), jSONObject);
            d.a(ShareConstants.WEB_DIALOG_PARAM_DATA, jSONObject2, jSONObject);
            d.a("usertime", Long.valueOf(c() / 1000), jSONObject2);
            if (b() || i == 3 || i == 2) {
                int iB = i != 2 ? d.b(this.a.d.c("session_window_uptime"), 0) : 0;
                str = "uptime";
                double dC = (c() - a()) * 10;
                Double.isNaN(dC);
                double d = iB;
                Double.isNaN(d);
                dValueOf = Double.valueOf((dC / 10000.0d) + d);
            } else {
                str = "uptime";
                double dC2 = (c() - this.a.p) * 10;
                Double.isNaN(dC2);
                dValueOf = Double.valueOf(dC2 / 10000.0d);
            }
            d.a(str, dValueOf, jSONObject2);
            if (this.a.o) {
                JSONObject jSONObject3 = new JSONObject();
                d.a("required", Boolean.valueOf(this.a.i.d()), jSONObject3);
                if (this.a.i.e()) {
                    d.a("time", Long.valueOf(this.a.i.f()), jSONObject3);
                }
                d.a("consent", jSONObject3, jSONObject);
            }
            switch (i) {
                case 0:
                    a(this.a.d, jSONObject);
                    b(this.a.d, jSONObject2);
                    break;
                case 1:
                    a(jSONObject2, jSONArrayG, b());
                    a(this.a.d, jSONObject2, jSONArrayG, false);
                    a(this.a.d, jSONObject2, jSONArrayG);
                    b(this.a.d, jSONObject2, jSONArrayG);
                    a(this.a.d, jSONObject2, jSONArrayG, jSONArrayG2);
                    break;
                case 2:
                    a(jSONObject2, jSONArrayG, true);
                    str2 = ServerProtocol.DIALOG_PARAM_STATE;
                    str3 = "resume";
                    d.a(str2, str3, jSONObject2);
                    break;
                case 3:
                    a(jSONObject2, jSONArrayG, true);
                    a(jSONObject2, jSONArrayG, d.b(this.a.d.c("session_state_active_count"), 1));
                    str2 = ServerProtocol.DIALOG_PARAM_STATE;
                    str3 = "pause";
                    d.a(str2, str3, jSONObject2);
                    break;
                case 4:
                    a(this.a.d, jSONObject2, jSONArrayG, true);
                    break;
                case 6:
                    zB = b();
                    a(jSONObject2, jSONArrayG, zB);
                    break;
                case 7:
                    c(this.a.d, jSONObject2);
                    break;
                case 8:
                    zB = b();
                    a(jSONObject2, jSONArrayG, zB);
                    break;
            }
        }
        Tracker.a(5, "TSK", "buildPayload", jSONObject);
    }

    @WorkerThread
    final void a(boolean z) {
        if (!this.a.i.k()) {
            Tracker.a(4, "TSK", "wakeControlle", "Controller Busy. Returning.");
        } else if (z) {
            k();
        } else {
            if (this.a.a()) {
                return;
            }
            this.a.b(this.a.h, d.b(this.a.d.c("kvtracker_wait"), 5) * 1000);
        }
    }

    @WorkerThread
    @Contract("null, _ -> true")
    final boolean a(@Nullable JSONObject jSONObject, boolean z) {
        int iB;
        if (jSONObject == null) {
            Tracker.a(4, "TSK", "checkErrorAnd", "Network Error");
            if (z) {
                b(true);
            }
            return true;
        }
        String strA = d.a(jSONObject.opt("error"), "");
        if (!strA.isEmpty()) {
            Tracker.a(2, "TSK", "checkErrorAnd", "Error: " + strA);
        }
        if (!d.a(jSONObject.opt(GraphResponse.SUCCESS_KEY), false)) {
            Tracker.a(4, "TSK", "checkErrorAnd", "Success False");
            if (z) {
                b(false);
            }
            return true;
        }
        JSONObject jSONObjectF = d.f(jSONObject.opt(ShareConstants.WEB_DIALOG_PARAM_DATA));
        if (jSONObjectF != null && (iB = d.b(jSONObjectF.opt("retry"), -1)) != -1) {
            Tracker.a(4, "TSK", "checkErrorAnd", "Retry Time");
            if (z) {
                a(d.a(iB, 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED));
            }
            return true;
        }
        JSONArray jSONArrayG = d.g(jSONObject.opt(NotificationCompat.CATEGORY_MESSAGE));
        if (jSONArrayG != null) {
            for (int i = 0; i < jSONArrayG.length(); i++) {
                if ("resonance_cascade".equalsIgnoreCase(d.a(jSONArrayG.opt(i)))) {
                    if (z) {
                        b(false);
                    }
                    return true;
                }
            }
        }
        return false;
    }

    @WorkerThread
    @NonNull
    final JSONObject b(int i, @NonNull JSONObject jSONObject) {
        JSONObject jSONObject2 = new JSONObject();
        JSONObject jSONObject3 = new JSONObject();
        a(i, jSONObject2, jSONObject3);
        d.b(jSONObject3, jSONObject);
        return jSONObject3;
    }

    /* JADX WARN: Code duplicated, block: B:10:0x0033  */
    /* JADX WARN: Code duplicated, block: B:6:0x0026  */
    @WorkerThread
    final void b(boolean z) {
        int i;
        Tracker.a(4, "TSK", "retry", Boolean.toString(z));
        if (z) {
            this.h = d.a(this.h + 1, 1, 4);
            switch (this.h) {
                case 2:
                    a(60);
                    return;
                case 3:
                    i = 300;
                    break;
                case 4:
                    i = 3600;
                    break;
                default:
                    a(10);
                    return;
            }
            a(i);
        }
        this.g = d.a(this.g + 1, 1, 4);
        switch (this.g) {
            case 2:
                i = 20;
                break;
            case 3:
                i = 30;
                break;
            case 4:
                a(60);
                return;
            default:
                a(10);
                return;
        }
        a(i);
    }

    @Contract(pure = true)
    final boolean b() {
        return this.c ? this.e : this.a.i.l();
    }

    @Contract(pure = true)
    final long c() {
        return this.c ? this.f : d.a();
    }

    @WorkerThread
    final void d() {
        j();
        this.i = true;
    }

    @WorkerThread
    @Contract(pure = true)
    final boolean e() {
        return this.i;
    }

    @WorkerThread
    final void f() {
        this.j = true;
    }

    @WorkerThread
    @Contract(pure = true)
    final boolean g() {
        return this.j;
    }

    @WorkerThread
    final void h() {
        this.k = true;
    }

    @WorkerThread
    @Contract(pure = true)
    final boolean i() {
        return this.k;
    }

    @WorkerThread
    final void j() {
        this.i = false;
        this.j = false;
        this.g = 0;
        this.h = 0;
        this.k = false;
    }

    @WorkerThread
    final void k() {
        this.a.a(this.a.h, false);
    }
}
