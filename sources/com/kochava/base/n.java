package com.kochava.base;

import android.os.Handler;
import android.os.Looper;
import android.support.annotation.AnyThread;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.VisibleForTesting;
import android.support.v4.app.NotificationCompat;
import android.support.v7.widget.ActivityChooserView;
import com.facebook.appevents.internal.ViewHierarchyConstants;
import org.json.JSONArray;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class n extends i {

    @Nullable
    private JSONObject b;

    @AnyThread
    n(@NonNull h hVar) {
        super(hVar, false);
        this.b = null;
    }

    @VisibleForTesting
    static void a(@NonNull h hVar, @NonNull JSONObject jSONObject) {
        hVar.d.b("blacklist");
        hVar.d.b("whitelist");
        hVar.d.b("eventname_blacklist");
        hVar.d.a("session_tracking", (Object) true);
        hVar.d.a("session_minimum", (Object) 45);
        hVar.d.a("session_window", (Object) 600);
        hVar.d.a("send_updates", (Object) true);
        hVar.d.a("kvinit_wait", (Object) 60, true);
        hVar.d.a("kvinit_staleness", (Object) 86400, true);
        hVar.d.a("initial_wait", (Object) 0);
        hVar.d.a("kvtracker_wait", (Object) 5);
        hVar.d.a("getattribution_wait", (Object) 7);
        hVar.d.a("attribution_staleness", (Object) (-1));
        hVar.d.a("batch_max_quantity", (Object) 25);
        hVar.d.a("push", (Object) false);
        hVar.d.a("dp_options", (Object) new JSONObject());
        c(hVar, new JSONObject());
        JSONArray jSONArrayG = d.g(jSONObject.opt("blacklist"));
        if (jSONArrayG != null) {
            if (d.a(jSONArrayG, NotificationCompat.CATEGORY_EMAIL)) {
                jSONArrayG.put("ids");
            }
            hVar.d.a("blacklist", (Object) jSONArrayG);
        } else {
            hVar.d.a("blacklist", (Object) new JSONArray());
        }
        JSONArray jSONArrayG2 = d.g(jSONObject.opt("whitelist"));
        if (jSONArrayG2 != null) {
            if (d.a(jSONArrayG2, NotificationCompat.CATEGORY_EMAIL)) {
                jSONArrayG2.put("ids");
            }
            hVar.d.a("whitelist", (Object) jSONArrayG2);
        } else {
            hVar.d.a("whitelist", (Object) new JSONArray());
        }
        JSONArray jSONArrayG3 = d.g(jSONObject.opt("eventname_blacklist"));
        if (jSONArrayG3 != null) {
            hVar.d.a("eventname_blacklist", (Object) jSONArrayG3);
        } else {
            hVar.d.a("eventname_blacklist", (Object) new JSONArray());
        }
        JSONObject jSONObjectF = d.f(jSONObject.opt("flags"));
        if (jSONObjectF != null) {
            String strA = d.a(jSONObjectF.opt("kochava_app_id"));
            if (strA != null && !strA.isEmpty()) {
                hVar.d.a("kochava_app_id_override", (Object) strA);
            }
            String strA2 = d.a(jSONObjectF.opt("kochava_device_id"));
            if (strA2 != null && !strA2.isEmpty()) {
                hVar.d.a("kochava_device_id", (Object) strA2);
            }
            if (d.a(jSONObjectF.opt("resend_initial"), false)) {
                hVar.d.a("initial_needs_sent", (Object) true);
            }
            if (d.a(jSONObjectF.opt("resend_push"), false)) {
                hVar.d.a("push_token_sent", (Object) false);
            }
            hVar.d.a("session_tracking", (Object) Boolean.valueOf(d.a(jSONObjectF.opt("session_tracking"), true) && ("NONE".equalsIgnoreCase(d.a(jSONObjectF.opt("session_tracking"))) ^ true)));
            hVar.d.a("push", (Object) Boolean.valueOf(d.a(jSONObjectF.opt("push"), false)));
            hVar.d.a("send_updates", (Object) Boolean.valueOf(d.a(jSONObjectF.opt("send_updates"), true)));
            hVar.d.a("session_minimum", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("session_minimum"), 45), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)));
            hVar.d.a("session_window", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("session_window"), 600), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)));
            int iA = d.a(d.b(jSONObjectF.opt("kvinit_wait"), 60), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED);
            hVar.d.a("kvinit_wait", (Object) Integer.valueOf(iA), true);
            hVar.d.a("kvinit_staleness", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("kvinit_staleness"), 86400), iA, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)), true);
            hVar.d.a("initial_wait", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("initial_wait"), 0), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)));
            hVar.d.a("kvtracker_wait", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("kvtracker_wait"), 5), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)));
            hVar.d.a("getattribution_wait", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("getattribution_wait"), 7), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)));
            hVar.d.a("attribution_staleness", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("attribution_staleness"), -1), -1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)));
            hVar.d.a("batch_max_quantity", (Object) Integer.valueOf(d.a(d.b(jSONObjectF.opt("batch_max_quantity"), 25), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)));
            c(hVar, jSONObjectF);
        }
        b(jSONObject);
    }

    private static void b(@NonNull JSONObject jSONObject) {
        JSONArray jSONArrayG = d.g(jSONObject.opt("log_messages"));
        if (jSONArrayG == null) {
            return;
        }
        for (int i = 0; i < jSONArrayG.length(); i++) {
            JSONObject jSONObjectF = d.f(jSONArrayG.opt(i));
            if (jSONObjectF != null) {
                String strA = d.a(jSONObjectF.opt(ViewHierarchyConstants.TEXT_KEY));
                int iA = d.a((Object) d.a(jSONObjectF.opt("level")), 0);
                if (iA != 0 && strA != null && !strA.isEmpty()) {
                    Tracker.a(iA, "TIN", "decodeLogMess", strA);
                }
            }
        }
    }

    private static boolean b(@NonNull h hVar, @NonNull JSONObject jSONObject) {
        boolean z;
        int iA = (int) (d.a() / 1000);
        int iB = d.b(hVar.d.c("consent_last_prompt"), 0);
        JSONObject jSONObjectB = d.b(hVar.d.c("consent"), true);
        JSONArray jSONArrayC = d.c(jSONObjectB.opt(Tracker.ConsentPartner.KEY_PARTNERS), true);
        boolean zA = d.a(jSONObjectB.opt("required"), true);
        boolean zA2 = d.a(jSONObjectB.opt(Tracker.ConsentPartner.KEY_GRANTED), false);
        long jA = d.a(jSONObjectB.opt(Tracker.ConsentPartner.KEY_RESPONSE_TIME), 0L);
        boolean zA3 = d.a(jSONObjectB.opt("should_prompt"), false);
        String strA = d.a(jSONObjectB.opt("prompt_id"), "");
        boolean z2 = jSONObjectB.length() != 0;
        JSONObject jSONObjectB2 = d.b(jSONObject.opt("consent"), true);
        boolean zA4 = d.a(jSONObjectB2.opt("required"), true);
        JSONArray jSONArrayC2 = d.c(jSONObjectB2.opt(Tracker.ConsentPartner.KEY_PARTNERS), true);
        if (jSONObjectB2.length() == 0) {
            Tracker.a(2, "TIN", "decodeConsent", "Consent information not returned by server. Ensure it is enabled on the Kochava dashboard.");
            return false;
        }
        if (!zA4) {
            d.a("required", (Object) false, jSONObjectB);
            d.a("should_prompt", (Object) false, jSONObjectB);
            hVar.d.a("consent", (Object) jSONObjectB, true);
            hVar.d.c(true);
            return zA4 != zA;
        }
        d.a(Tracker.ConsentPartner.KEY_GRANTED, Boolean.valueOf(zA2), jSONObjectB2);
        d.a(Tracker.ConsentPartner.KEY_RESPONSE_TIME, Long.valueOf(jA), jSONObjectB2);
        d.a("should_prompt", Boolean.valueOf(zA3), jSONObjectB2);
        int iC = d.c(jSONArrayC, jSONArrayC2);
        boolean z3 = !d.a((Object) d.a(jSONObjectB2.opt("prompt_id"), ""), (Object) strA);
        boolean z4 = iC == 2;
        if ((z3 || z4) && zA2) {
            d.a(Tracker.ConsentPartner.KEY_GRANTED, (Object) false, jSONObjectB2);
            d.a(Tracker.ConsentPartner.KEY_RESPONSE_TIME, (Object) 0L, jSONObjectB2);
            hVar.d.c(false);
            hVar.d.a(true);
        }
        boolean z5 = iB != 0 && iA - iB > d.b(jSONObjectB2.opt("prompt_retry_interval"), 2592000);
        boolean zA5 = d.a(jSONObjectB2.opt(Tracker.ConsentPartner.KEY_GRANTED), false);
        boolean z6 = !zA5 && (!z2 || zA2 || z5 || iB == 0);
        d.a("should_prompt", Boolean.valueOf(z6 || (!zA5 && zA3)), jSONObjectB2);
        if (z6) {
            z = true;
            hVar.d.a("consent_last_prompt", (Object) Integer.valueOf(iA), true);
        } else {
            z = true;
        }
        hVar.d.a("consent", jSONObjectB2, z);
        if (((z4 || z3) && zA2) || !zA || z6) {
            return z;
        }
        return false;
    }

    private static void c(@NonNull h hVar, @NonNull JSONObject jSONObject) {
        JSONObject jSONObject2 = new JSONObject();
        JSONObject jSONObject3 = new JSONObject();
        d.a("accuracy", Integer.valueOf(d.a(d.b(jSONObject.opt("location_accuracy"), 50), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)), jSONObject3);
        d.a("timeout", Integer.valueOf(d.a(d.b(jSONObject.opt("location_timeout"), 10), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)), jSONObject3);
        d.a("staleness", Integer.valueOf(d.a(d.b(jSONObject.opt("location_staleness"), 90), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)), jSONObject3);
        d.a("mode", d.a(jSONObject.opt("location_mode"), "auto"), jSONObject3);
        d.a("location", jSONObject3, jSONObject2);
        JSONObject jSONObject4 = new JSONObject();
        d.a("install_referrer_attempts", Integer.valueOf(d.a(d.b(jSONObject.opt("install_referrer_attempts"), 2), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)), jSONObject4);
        d.a("install_referrer_wait", Integer.valueOf(d.a(d.b(jSONObject.opt("install_referrer_wait"), 10), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED)), jSONObject4);
        d.a("install_referrer_retry_wait", Double.valueOf(d.a(d.a(jSONObject.opt("install_referrer_retry_wait"), 1.0d), 0.0d, Double.MAX_VALUE)), jSONObject4);
        d.a("install_referrer", jSONObject4, jSONObject2);
        hVar.d.a("dp_options", (Object) jSONObject2);
    }

    @Override // java.lang.Runnable
    public final void run() {
        Tracker.a(4, "TIN", "run", new Object[0]);
        int iB = d.b(this.a.d.c("init_last_sent"), 0);
        int iB2 = d.b(this.a.d.c("kvinit_wait"), 60);
        Tracker.a(5, "TIN", "run", "LastSent: " + iB, "InitWait: " + iB2);
        if (iB2 + iB >= d.a() / 1000) {
            Tracker.a(4, "TIN", "run", "Skip");
            d();
            k();
            return;
        }
        if (this.b == null) {
            Tracker.a(5, "TIN", "run", "Gather");
            this.b = new JSONObject();
            a(0, this.b, new JSONObject());
        }
        Tracker.a(5, "TIN", "run", "Send");
        JSONObject jSONObjectA = a(0, (Object) this.b);
        if (a(jSONObjectA, iB == 0)) {
            if (iB == 0) {
                Tracker.a(5, "TIN", "run", "Retry");
                return;
            }
            Tracker.a(5, "TIN", "run", "Failed. Skip");
            d();
            k();
            return;
        }
        Tracker.a(5, "TIN", "run", jSONObjectA);
        if (!d.a((Object) d.a(this.b.opt("nt_id")), (Object) d.a(jSONObjectA.opt("nt_id")))) {
            Tracker.a(4, "TIN", "run", "nt_id mismatch");
        }
        a(this.a, jSONObjectA);
        boolean z = this.a.o && b(this.a, jSONObjectA);
        this.a.d.a("init_last_sent", (Object) Integer.valueOf((int) (d.a() / 1000)), true);
        this.b = null;
        d();
        Tracker.a(3, "TIN", "init", "Complete");
        Tracker.a(4, "TIN", "run", "Complete");
        k();
        if (z) {
            new Handler(Looper.getMainLooper()).post(new Runnable() { // from class: com.kochava.base.n.1
                @Override // java.lang.Runnable
                public void run() {
                    try {
                        if (n.this.a.g != null) {
                            n.this.a.g.onConsentStatusChange();
                        }
                    } catch (Throwable th) {
                        Tracker.a(2, "TIN", "run", "Exception in Host App", th);
                    }
                }
            });
        }
    }
}
