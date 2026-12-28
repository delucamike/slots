package com.kochava.base;

import android.support.annotation.AnyThread;
import android.support.annotation.NonNull;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class o extends i {
    @AnyThread
    o(@NonNull h hVar) {
        super(hVar, false);
    }

    @Override // java.lang.Runnable
    public final void run() {
        Tracker.a(4, "TIL", "run", new Object[0]);
        if (!d.a(this.a.d.c("initial_needs_sent"), true)) {
            Tracker.a(4, "TIL", "run", "Skip");
            d();
            k();
            return;
        }
        if (!i()) {
            h();
            a(d.b(this.a.d.c("initial_wait"), 0));
            return;
        }
        JSONObject jSONObjectF = d.f(this.a.d.c("initial_data"));
        if (jSONObjectF == null) {
            Tracker.a(5, "TIL", "run", "Gather");
            jSONObjectF = new JSONObject();
            a(1, jSONObjectF, new JSONObject());
            this.a.d.a("initial_data", (Object) jSONObjectF);
        }
        JSONObject jSONObjectA = a(1, (Object) jSONObjectF);
        if (a(jSONObjectA, true)) {
            return;
        }
        Tracker.a(5, "TIL", "run", jSONObjectA);
        if (!d.a(this.a.d.c("initial_ever_sent"), false)) {
            this.a.d.a("session_resume_time", (Object) Integer.valueOf((int) (d.a() / 1000)));
            this.a.d.a("session_state_active_count", (Object) 1);
        }
        this.a.d.b("initial_data");
        this.a.d.a("initial_ever_sent", (Object) true);
        this.a.d.a("initial_needs_sent", (Object) false);
        d();
        Tracker.a(3, "TIL", "initial", "Complete");
        Tracker.a(4, "TIL", "run", "Complete");
        k();
    }
}
