package com.kochava.base;

import android.support.annotation.AnyThread;
import android.support.annotation.NonNull;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class s extends i {
    @AnyThread
    s(@NonNull h hVar) {
        super(hVar, false);
    }

    static boolean a(@NonNull i iVar, boolean z) {
        JSONObject jSONObject = new JSONObject();
        JSONObject jSONObject2 = new JSONObject();
        if (z) {
            iVar.a(4, jSONObject, jSONObject2);
        }
        boolean zA = d.a(iVar.a.d.c("send_updates"), true);
        boolean z2 = d.a(iVar.a.d.c("initial_data")) != null;
        boolean zA2 = d.a(iVar.a.d.c("initial_needs_sent"), true);
        Tracker.a(5, "TUP", "performUpdate", "sendUpdates: " + zA, "gathered: " + z2, "needsSent: " + zA2);
        if (zA && (z2 || !zA2)) {
            if (!z) {
                iVar.a(4, jSONObject, jSONObject2);
            }
            if (jSONObject2.length() > 2) {
                iVar.a.d.c(jSONObject);
                return true;
            }
        }
        return false;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Tracker.a(4, "TUP", "run", new Object[0]);
        a((i) this, true);
        d();
        k();
        Tracker.a(4, "TUP", "run", "Complete");
    }
}
