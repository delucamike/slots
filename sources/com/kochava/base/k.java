package com.kochava.base;

import android.support.annotation.CheckResult;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import bolts.MeasurementEvent;
import com.facebook.share.internal.ShareConstants;
import org.json.JSONArray;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class k extends i {
    private final int b;

    @Nullable
    private final String c;

    @Nullable
    private final String d;

    @Nullable
    private final String e;

    @Nullable
    private final String f;

    @Nullable
    private final String g;

    k(@NonNull h hVar, int i, @Nullable String str, @Nullable String str2, @Nullable String str3, @Nullable String str4, @Nullable String str5) {
        super(hVar, true);
        this.b = i;
        this.c = str;
        this.d = str2;
        this.e = str3;
        this.f = str4;
        this.g = str5;
    }

    @CheckResult
    private boolean b(@NonNull JSONObject jSONObject) {
        d dVar;
        String str;
        Object obj;
        if (this.b != 2 && this.b != 3) {
            return true;
        }
        int iB = d.b(this.a.d.c("session_minimum"), 45);
        int iB2 = d.b(this.a.d.c("session_window"), 600);
        if (iB2 != 0 && iB != 0) {
            int iC = (int) (c() / 1000);
            int iB3 = d.b(this.a.d.c("session_resume_time"), 0);
            boolean zA = d.a(this.a.d.c("session_pause_sent_this_window"), false);
            boolean zA2 = d.a(this.a.d.c("session_pause_ever_sent"), false);
            if (this.b == 2) {
                this.a.d.a("session_state_active_count", (Object) Integer.valueOf(d.b(this.a.d.c("session_state_active_count"), 0) + 1));
                if (iC < iB3 + iB2) {
                    return false;
                }
                Tracker.a(4, "TBE", "processSessio", "Resume: Sufficient Time");
                JSONObject jSONObjectF = d.f(this.a.d.c("session_pause"));
                if (jSONObjectF != null) {
                    Tracker.a(4, "TBE", "processSessio", "Resume: Queuing Cached Pause");
                    this.a.d.b(jSONObjectF);
                    this.a.d.b("session_pause");
                    this.a.d.a("session_pause_ever_sent", (Object) true);
                    this.a.d.a("session_state_active_count", (Object) 1);
                }
                this.a.d.a("session_resume_time", (Object) Integer.valueOf(iC));
                this.a.d.a("session_window_uptime", (Object) 0);
                dVar = this.a.d;
                str = "session_pause_sent_this_window";
                obj = false;
            } else {
                int iB4 = (int) (((long) d.b(this.a.d.c("session_window_uptime"), 0)) + ((c() - a()) / 1000));
                this.a.d.a("session_window_uptime", (Object) Integer.valueOf(iB4));
                if (zA2 && (zA || (iB4 < iB && iC < iB3 + iB2))) {
                    if (zA) {
                        Tracker.a(4, "TBE", "processSessio", "Pause: Not Updating");
                    } else {
                        Tracker.a(4, "TBE", "processSessio", "Pause: Updating");
                        this.a.d.a("session_pause", (Object) jSONObject);
                    }
                    return false;
                }
                Tracker.a(4, "TBE", "processSessio", "Pause: Sending");
                this.a.d.b("session_pause");
                this.a.d.a("session_pause_ever_sent", (Object) true);
                this.a.d.a("session_pause_sent_this_window", (Object) true);
                dVar = this.a.d;
                str = "session_state_active_count";
                obj = 0;
            }
            dVar.a(str, obj);
        }
        return true;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Tracker.a(4, "TBE", "run", new Object[0]);
        if (this.a.d.e() >= 1000) {
            Tracker.a(2, "TBE", "run", "Database Full. Dropping: " + this.c);
            return;
        }
        JSONArray jSONArrayG = d.g(this.a.d.c("eventname_blacklist"));
        if (jSONArrayG != null && this.c != null && d.a(jSONArrayG, this.c)) {
            Tracker.a(3, "TBE", "run", this.c + " blacklisted");
            return;
        }
        JSONObject jSONObject = new JSONObject();
        if (this.c != null) {
            d.a(MeasurementEvent.MEASUREMENT_EVENT_NAME_KEY, this.c, jSONObject);
        }
        if (this.d != null) {
            JSONObject jSONObjectF = d.f(this.d);
            if (jSONObjectF != null) {
                if ("Consent Granted".equals(this.c) && this.a.o) {
                    if (jSONObjectF.opt("content_id") == null) {
                        d.a("content_id", this.a.i.g(), jSONObjectF);
                    }
                    if (this.a.i.e() && jSONObjectF.opt("date") == null) {
                        d.a("date", Long.toString(this.a.i.f()), jSONObjectF);
                    }
                }
                d.a("event_data", jSONObjectF, jSONObject);
            } else {
                d.a("event_data", this.d, jSONObject);
            }
        }
        if (this.e != null && this.f != null) {
            JSONObject jSONObject2 = new JSONObject();
            d.a("purchaseData", this.e, jSONObject2);
            d.a("dataSignature", this.f, jSONObject2);
            d.a("receipt", jSONObject2, jSONObject);
        }
        if (this.g != null) {
            d.a(ShareConstants.MEDIA_URI, this.g, jSONObject);
        }
        JSONObject jSONObject3 = new JSONObject();
        a(this.b, jSONObject3, jSONObject);
        boolean zB = b(jSONObject3);
        if (zB) {
            this.a.d.b(jSONObject3);
        } else {
            Tracker.a(4, "TBE", "run", "Not sending deferred/dropped event.");
        }
        if (zB || this.b == 3) {
            a(this.a.d.e() >= d.b(this.a.d.c("batch_max_quantity"), 25) || this.b == 3);
        }
        Tracker.a(4, "TBE", "run", "Complete");
    }
}
