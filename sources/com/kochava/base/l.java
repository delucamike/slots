package com.kochava.base;

import android.os.Handler;
import android.os.Looper;
import android.support.annotation.AnyThread;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.WorkerThread;
import com.facebook.share.internal.ShareConstants;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class l extends i {

    @Nullable
    private JSONObject b;

    @AnyThread
    l(@NonNull h hVar) {
        super(hVar, false);
        this.b = null;
    }

    @NonNull
    static String a(@Nullable String str) {
        JSONObject jSONObjectF;
        String strA = (str == null || "false".equalsIgnoreCase(str) || (jSONObjectF = d.f(str)) == null) ? null : d.a(jSONObjectF);
        return strA == null ? "{\"attribution\":\"false\"}" : strA;
    }

    @Override // java.lang.Runnable
    @WorkerThread
    public final void run() {
        Tracker.a(4, "TGA", "run", "run");
        final String strA = d.a(this.a.d.c("attribution"));
        int iA = (int) (d.a() / 1000);
        int iB = d.b(this.a.d.c("attribution_time"), iA);
        int iB2 = d.b(this.a.d.c("attribution_staleness"), -1);
        Object[] objArr = new Object[1];
        StringBuilder sb = new StringBuilder();
        sb.append("Now: ");
        sb.append(iA);
        sb.append(" Last: ");
        sb.append(iB);
        sb.append(" Staleness: ");
        sb.append(iB2);
        sb.append(" HasCache: ");
        sb.append(strA != null);
        objArr[0] = sb.toString();
        Tracker.a(4, "TGA", "run", objArr);
        if (iB == iA) {
            this.a.d.a("attribution_time", (Object) Integer.valueOf(iA));
        }
        boolean z = iB2 == -1 || iB + iB2 >= iA;
        if ((this.a.e == null && this.a.f == null) || ((strA != null && z) || (strA != null && this.a.f == null))) {
            Tracker.a(4, "TGA", "run", "Skip");
            d();
            k();
            return;
        }
        if (!i() && strA == null) {
            h();
            a(d.b(this.a.d.c("getattribution_wait"), 7));
            return;
        }
        if (this.b == null) {
            Tracker.a(5, "TGA", "run", "Gather");
            this.b = new JSONObject();
            a(5, this.b, new JSONObject());
        }
        JSONObject jSONObjectA = a(5, (Object) this.b);
        if (a(jSONObjectA, true)) {
            return;
        }
        JSONObject jSONObjectF = d.f(jSONObjectA.opt(ShareConstants.WEB_DIALOG_PARAM_DATA));
        final String strA2 = a(jSONObjectF != null ? jSONObjectF.optString("attribution") : null);
        this.a.d.a("attribution", (Object) strA2);
        if (d.a((Object) strA2, (Object) strA)) {
            Tracker.a(4, "TGA", "run", "Attribution Refresh Did Not Change");
        } else {
            new Handler(Looper.getMainLooper()).post(new Runnable() { // from class: com.kochava.base.l.1
                @Override // java.lang.Runnable
                public final void run() {
                    try {
                        if (l.this.a.f != null) {
                            l.this.a.f.onAttributionUpdated(strA2);
                        }
                        if (strA != null || l.this.a.e == null) {
                            return;
                        }
                        l.this.a.e.onAttributionReceived(strA2);
                    } catch (Throwable th) {
                        Tracker.a(2, "TGA", "run", "Exception in Host App", th);
                    }
                }
            });
        }
        this.a.d.a("attribution_time", (Object) Integer.valueOf((int) (d.a() / 1000)));
        d();
        Tracker.a(3, "TGA", "Attribution", "Complete");
        Tracker.a(4, "TGA", "run", "Complete");
    }
}
