package com.kochava.base;

import android.support.annotation.AnyThread;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.v4.app.NotificationCompat;
import bolts.MeasurementEvent;
import com.facebook.internal.NativeProtocol;
import com.facebook.share.internal.ShareConstants;
import org.json.JSONArray;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class q extends i {
    @AnyThread
    q(@NonNull h hVar) {
        super(hVar, false);
    }

    @NonNull
    final JSONArray a(@NonNull JSONArray jSONArray, @Nullable JSONArray jSONArray2, @Nullable JSONArray jSONArray3, boolean z) {
        JSONArray jSONArray4 = new JSONArray();
        for (int i = 0; i < jSONArray.length(); i++) {
            JSONObject jSONObjectB = d.b(jSONArray.opt(i), true);
            if (jSONObjectB.has(NativeProtocol.WEB_DIALOG_ACTION) && jSONObjectB.has("sdk_version")) {
                JSONObject jSONObjectB2 = d.b(jSONObjectB.opt(ShareConstants.WEB_DIALOG_PARAM_DATA), true);
                int iA = a(jSONObjectB);
                String strA = d.a(jSONObjectB2.opt(MeasurementEvent.MEASUREMENT_EVENT_NAME_KEY));
                if ((jSONArray3 == null || strA == null || iA != 6 || !d.a(jSONArray3, strA)) && (z || (iA != 3 && iA != 2))) {
                    a(jSONObjectB, this.a.d);
                    boolean zA = d.a(jSONObjectB.opt("backfilled"), false);
                    jSONObjectB.remove("backfilled");
                    if (zA) {
                        d.a(ShareConstants.WEB_DIALOG_PARAM_DATA, b(iA, jSONObjectB2), jSONObjectB);
                    }
                    b(jSONObjectB, jSONArray2);
                    jSONArray4.put(jSONObjectB);
                }
            }
        }
        return jSONArray4;
    }

    final boolean a(@NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray) {
        if (!jSONObject.has(NativeProtocol.WEB_DIALOG_ACTION) || !jSONObject.has("sdk_version")) {
            return false;
        }
        int iA = a(jSONObject);
        a(jSONObject, this.a.d);
        boolean zA = d.a(this.a.d.c("push"), false);
        if ((iA == 9 || iA == 10) && !zA) {
            return false;
        }
        if (iA != 4) {
            return true;
        }
        b(jSONObject, jSONArray);
        return true;
    }

    final void b(@NonNull JSONObject jSONObject, @Nullable JSONArray jSONArray) {
        if (jSONArray == null) {
            return;
        }
        JSONObject jSONObjectB = d.b(jSONObject.opt(ShareConstants.WEB_DIALOG_PARAM_DATA), true);
        JSONArray jSONArrayC = d.c((Object) jSONObjectB.names(), true);
        for (int i = 0; i < jSONArrayC.length(); i++) {
            String strA = d.a(jSONArrayC.opt(i));
            if (strA != null && d.a(jSONArray, strA)) {
                jSONObjectB.remove(strA);
            }
        }
    }

    @Override // java.lang.Runnable
    public final void run() {
        Tracker.a(4, "TQU", "run", new Object[0]);
        Tracker.a(5, "TQU", "run", "update");
        JSONArray jSONArrayG = d.g(this.a.d.c("blacklist"));
        while (this.a.d.h() > 0) {
            JSONObject jSONObjectG = this.a.d.g();
            if (a(jSONObjectG, jSONArrayG) && a(a(a(jSONObjectG), (Object) jSONObjectG), true)) {
                return;
            } else {
                this.a.d.f();
            }
        }
        Tracker.a(5, "TQU", "run", NotificationCompat.CATEGORY_EVENT);
        JSONArray jSONArrayG2 = d.g(this.a.d.c("eventname_blacklist"));
        boolean zA = d.a(this.a.d.c("session_tracking"), true);
        while (this.a.d.e() > 0) {
            JSONArray jSONArrayD = this.a.d.d();
            JSONArray jSONArrayA = a(jSONArrayD, jSONArrayG, jSONArrayG2, zA);
            if (jSONArrayA.length() > 0 && a(a(6, jSONArrayA), true)) {
                return;
            } else {
                this.a.d.a(jSONArrayD.length());
            }
        }
        this.a.d.b();
        j();
        Tracker.a(4, "TQU", "run", "Complete");
    }
}
