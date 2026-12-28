package com.kochava.base;

import android.support.annotation.NonNull;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class m extends i {

    @NonNull
    private final JSONObject b;

    m(@NonNull h hVar, @NonNull JSONObject jSONObject) {
        super(hVar, true);
        this.b = jSONObject;
    }

    @Override // java.lang.Runnable
    public final void run() {
        String str;
        String str2;
        Object[] objArr;
        Tracker.a(4, "TIL", "run", new Object[0]);
        JSONObject jSONObjectB = d.b(this.a.d.c("identity_link_all"), true);
        JSONObject jSONObjectB2 = d.b(this.a.d.c("identity_link"), true);
        boolean z = jSONObjectB2.length() != 0;
        d.b(jSONObjectB2, this.b);
        if (z || !d.a(jSONObjectB, jSONObjectB2)) {
            d.b(jSONObjectB, jSONObjectB2);
            if (jSONObjectB.length() > 250) {
                jSONObjectB = new JSONObject();
                Tracker.a(4, "TIL", "run", "Max Size Exceeded. Resetting Saved List.");
            }
            this.a.d.a("identity_link_all", (Object) jSONObjectB);
            this.a.d.a("identity_link", (Object) jSONObjectB2);
            boolean z2 = d.a(this.a.d.c("initial_data")) != null;
            boolean zA = d.a(this.a.d.c("initial_needs_sent"), true);
            if (z2 || !zA) {
                JSONObject jSONObject = new JSONObject();
                a(7, jSONObject, new JSONObject());
                this.a.d.c(jSONObject);
                if (this.a.i.k()) {
                    k();
                }
            }
            d();
            str = "TIL";
            str2 = "run";
            objArr = new Object[]{"Complete"};
        } else {
            this.a.d.b("identity_link");
            str = "TIL";
            str2 = "run";
            objArr = new Object[]{"Skip"};
        }
        Tracker.a(4, str, str2, objArr);
    }
}
