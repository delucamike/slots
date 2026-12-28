package com.kochava.base;

import android.app.Application;
import android.content.Context;
import android.net.Uri;
import android.os.Bundle;
import android.support.annotation.AnyThread;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.VisibleForTesting;
import android.support.annotation.WorkerThread;
import com.facebook.share.internal.MessengerShareContentUtility;
import com.facebook.share.internal.ShareConstants;
import com.helpshift.support.search.storage.TableSearchToken;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Locale;
import java.util.UUID;
import java.util.concurrent.ArrayBlockingQueue;
import java.util.concurrent.BlockingQueue;
import org.jetbrains.annotations.Contract;
import org.json.JSONArray;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class a implements com.kochava.base.b, f, Runnable {

    @VisibleForTesting
    @NonNull
    final h a;

    @VisibleForTesting
    @NonNull
    final n b;

    @VisibleForTesting
    @NonNull
    final s c;

    @VisibleForTesting
    @NonNull
    final o d;

    @VisibleForTesting
    @NonNull
    final l e;

    @VisibleForTesting
    @NonNull
    final q f;

    @VisibleForTesting
    @NonNull
    final c g;

    @Nullable
    private final g h;

    @NonNull
    private final C0014a i;

    @Nullable
    private e j = null;

    /* JADX INFO: renamed from: com.kochava.base.a$a, reason: collision with other inner class name */
    private static class C0014a {

        @NonNull
        final String a;

        @Nullable
        final String b;

        @Nullable
        final String c;

        @Nullable
        final JSONObject d;

        @Nullable
        final String e;

        C0014a(@NonNull String str, @Nullable String str2, @Nullable String str3, @Nullable JSONObject jSONObject, @Nullable String str4) {
            this.a = str;
            this.b = str2;
            this.c = str3;
            this.d = jSONObject;
            this.e = str4;
        }

        final void a(@NonNull h hVar) {
            hVar.d.a("sdk_version", (Object) this.a);
            if (this.b != null) {
                hVar.d.a("kochava_app_id", (Object) this.b);
            } else {
                hVar.d.b("kochava_app_id");
            }
            if (this.c != null) {
                hVar.d.a("partner_name", (Object) this.c);
            } else {
                hVar.d.b("partner_name");
            }
            if (this.d != null) {
                hVar.d.a("custom", (Object) this.d);
            } else {
                hVar.d.b("custom");
            }
            if (this.e != null) {
                hVar.d.a("ext_date", (Object) this.e);
            } else {
                hVar.d.b("ext_date");
            }
            if (d.a(hVar.d.c("kochava_device_id")) == null) {
                String strReplace = "3.4.0".replace(".", "");
                String str = new SimpleDateFormat("yyyyMMdd", Locale.US).format(new Date(d.a()));
                String strReplaceAll = UUID.randomUUID().toString().replaceAll("-", "");
                hVar.d.a("kochava_device_id", (Object) ("KA" + strReplace + str + strReplaceAll));
            }
        }
    }

    private static class b {
        final String a;
        final Bundle b;

        b(@NonNull String str, @NonNull Bundle bundle) {
            this.a = str;
            this.b = bundle;
        }
    }

    static class c implements Runnable {

        @VisibleForTesting
        @NonNull
        final BlockingQueue<b> a = new ArrayBlockingQueue(100);

        @NonNull
        private final h b;

        @NonNull
        private final com.kochava.base.b c;

        c(@NonNull h hVar, @NonNull com.kochava.base.b bVar) {
            this.b = hVar;
            this.c = bVar;
        }

        final void a() {
            Tracker.a(5, "QUP", "queueProcess", "start");
            this.b.a(this);
        }

        final void a(@NonNull b bVar) {
            Tracker.a(5, "QUP", "queueProcess", "add");
            this.a.offer(bVar);
            a();
        }

        /* JADX WARN: Code duplicated, block: B:42:0x00b6  */
        @Override // java.lang.Runnable
        public final void run() {
            Tracker.a(5, "QUP", "queueProcess", "run");
            while (!this.a.isEmpty()) {
                if (this.b.o && this.c.d() && this.c.f() == 0) {
                    return;
                }
                try {
                    b bVarPoll = this.a.poll();
                    if (bVarPoll != null) {
                        if (!this.b.o || !this.c.d() || this.c.e()) {
                            switch (bVarPoll.a) {
                                case "setPushToken":
                                    new p(this.b, bVarPoll.b.getString(TableSearchToken.COLUMN_TOKEN, ""), bVarPoll.b.getBoolean("enable"), false).run();
                                    break;
                                case "setAppLimitAdTracking":
                                    new j(this.b, bVarPoll.b.getBoolean("appLimitAdTracking")).run();
                                    break;
                                case "setIdentityLink":
                                    new m(this.b, d.b((Object) bVarPoll.b.getString("identityLink"), true)).run();
                                    break;
                                case "sendEvent":
                                    new k(this.b, bVarPoll.b.getInt(MessengerShareContentUtility.ATTACHMENT_PAYLOAD), bVarPoll.b.getString("eventName"), bVarPoll.b.getString("eventData"), bVarPoll.b.getString("receiptJson"), bVarPoll.b.getString("receiptSignature"), bVarPoll.b.getString(ShareConstants.MEDIA_URI)).run();
                                    break;
                            }
                        } else {
                            Tracker.a(3, "QUP", "queueProcess", "Consent denied. Dropping Incoming Action: " + bVarPoll.a);
                        }
                    }
                } catch (Throwable th) {
                    Tracker.a(2, "QUP", "queue", th);
                }
            }
        }
    }

    @AnyThread
    a(@NonNull Context context, @NonNull String str, @Nullable String str2, @Nullable String str3, @Nullable String str4, @Nullable AttributionListener attributionListener, @Nullable AttributionUpdateListener attributionUpdateListener, @Nullable ConsentStatusChangeListener consentStatusChangeListener, @NonNull JSONObject jSONObject, @Nullable JSONObject jSONObject2, boolean z) {
        Object[] objArr = new Object[6];
        objArr[0] = "version: " + str;
        objArr[1] = "extensionDate: " + str2;
        objArr[2] = "appGuid: " + str3;
        objArr[3] = "partnerName: " + str4;
        StringBuilder sb = new StringBuilder();
        sb.append("attributionListener: ");
        sb.append(attributionListener != null);
        objArr[4] = sb.toString();
        objArr[5] = "custom: " + jSONObject2;
        Tracker.a(4, "CTR", "Controller", objArr);
        this.i = new C0014a(str, str3, str4, jSONObject2, str2);
        this.a = new h(context, this, this, jSONObject, attributionListener, attributionUpdateListener, consentStatusChangeListener, z);
        this.g = new c(this.a, this);
        this.b = new n(this.a);
        this.c = new s(this.a);
        this.d = new o(this.a);
        this.e = new l(this.a);
        this.f = new q(this.a);
        this.a.d.a("sdk_version", (Object) str);
        this.i.a(this.a);
        this.h = new g(this.a.a, this.a.j, this);
        if (!this.a.o || !d() || e()) {
            this.a.d.c(true);
        }
        this.a.a(this.a.h, 50L);
    }

    @NonNull
    @AnyThread
    final String a(@NonNull String str) {
        return d.a(this.a.d.c(str), "");
    }

    final void a() {
        if (this.a == null) {
            return;
        }
        if (this.a.j != null) {
            this.a.j.removeCallbacksAndMessages(null);
        }
        if (this.a.k != null) {
            this.a.k.removeCallbacksAndMessages(null);
        }
        if (this.a.l != null) {
            this.a.l.quit();
        }
        if (this.a.m != null) {
            this.a.m.quit();
        }
        if (this.a.d != null) {
            this.a.d.b();
        }
        if (this.h == null || this.a.a == null) {
            return;
        }
        ((Application) this.a.a).unregisterActivityLifecycleCallbacks(this.h);
        this.a.a.unregisterComponentCallbacks(this.h);
    }

    final void a(int i) {
        if (this.a.r == i) {
            Tracker.a(4, "CTR", "setOperatingM", "Rejecting same as current");
            return;
        }
        Tracker.a(3, "CTR", "setOperatingM", Integer.valueOf(this.a.r));
        this.a.r = i;
        if (this.a.r == 0) {
            this.a.a(this.a.h, true);
        }
    }

    @AnyThread
    final void a(int i, @Nullable String str, @Nullable String str2, @Nullable String str3, @Nullable String str4, @Nullable String str5) {
        Tracker.a(5, "CTR", "sendEvent", new Object[0]);
        Bundle bundle = new Bundle();
        bundle.putInt(MessengerShareContentUtility.ATTACHMENT_PAYLOAD, i);
        bundle.putString("eventName", str);
        bundle.putString("eventData", str2);
        bundle.putString("receiptJson", str3);
        bundle.putString("receiptSignature", str4);
        bundle.putString(ShareConstants.MEDIA_URI, str5);
        this.g.a(new b("sendEvent", bundle));
    }

    final void a(@Nullable Uri uri, int i, @NonNull DeepLinkListener deepLinkListener) {
        if (this.j != null) {
            this.j.a();
            this.j = null;
        }
        this.j = new e(uri, i, this.a, deepLinkListener);
    }

    @AnyThread
    final void a(@NonNull Tracker.IdentityLink identityLink) {
        Bundle bundle = new Bundle();
        bundle.putString("identityLink", d.a(identityLink.a));
        this.g.a(new b("setIdentityLink", bundle));
    }

    @AnyThread
    final void a(@NonNull String str, boolean z) {
        Bundle bundle = new Bundle();
        bundle.putString(TableSearchToken.COLUMN_TOKEN, str);
        bundle.putBoolean("enable", z);
        this.g.a(new b("setPushToken", bundle));
    }

    @AnyThread
    final void a(boolean z) {
        Bundle bundle = new Bundle();
        bundle.putBoolean("appLimitAdTracking", z);
        this.g.a(new b("setAppLimitAdTracking", bundle));
    }

    @Contract(pure = true)
    final int b() {
        return this.a.r;
    }

    @NonNull
    @AnyThread
    final JSONObject b(@NonNull String str) {
        return d.b(this.a.d.c(str), true);
    }

    final void b(boolean z) {
        if (!this.a.o) {
            Tracker.a(3, "CTR", "setConsentGra", "Consent system disabled: Ignoring");
            return;
        }
        JSONObject jSONObjectB = b("consent");
        d.a(jSONObjectB, z);
        d.a("should_prompt", (Object) false, jSONObjectB);
        this.a.d.a("consent_last_prompt", (Object) Integer.valueOf((int) (d.a() / 1000)), true);
        this.a.d.a("consent", (Object) jSONObjectB, true);
        if (z) {
            this.a.d.c(true);
            this.d.j();
            this.c.j();
            this.f.j();
            this.e.j();
            if (this.a.d.c("blacklist") == null) {
                this.b.j();
                this.a.d.a("init_last_sent", (Object) 0, true);
            }
            this.i.a(this.a);
            this.a.a(this.a.h, 50L);
        } else {
            this.a.k.removeCallbacks(this);
            this.a.k.removeCallbacks(this.b);
            this.a.k.removeCallbacks(this.d);
            this.a.k.removeCallbacks(this.c);
            this.a.k.removeCallbacks(this.f);
            this.a.k.removeCallbacks(this.e);
            this.a.d.a(false);
            this.a.d.c(false);
        }
        this.g.a();
    }

    @NonNull
    final String c() {
        if (this.a.o) {
            return d.a(b("consent").opt(Tracker.ConsentPartner.KEY_DESCRIPTION), "");
        }
        Tracker.a(3, "CTR", "getConsentDes", "Consent system disabled: Ignoring");
        return "";
    }

    @Override // com.kochava.base.f
    @AnyThread
    public final void c(boolean z) {
        h hVar;
        k kVar;
        boolean zA = d.a(this.a.d.c("session_tracking"), true);
        boolean z2 = d.a(this.a.d.c("initial_data")) != null;
        boolean zA2 = d.a(this.a.d.c("initial_ever_sent"), false);
        if (!zA || (!z2 && !zA2)) {
            if (z) {
                this.a.a(this.a.h, 50L);
                return;
            }
            return;
        }
        if (z) {
            this.a.s = d.a();
            hVar = this.a;
            kVar = new k(this.a, 2, null, null, null, null, null);
        } else {
            hVar = this.a;
            kVar = new k(this.a, 3, null, null, null, null, null);
        }
        hVar.a((Runnable) kVar, false);
    }

    @Override // com.kochava.base.b
    public final boolean d() {
        if (this.a.o) {
            return d.a(b("consent").opt("required"), true);
        }
        Tracker.a(3, "CTR", "isConsentRequ", "Consent system disabled: Ignoring");
        return false;
    }

    @Override // com.kochava.base.b
    public final boolean e() {
        if (this.a.o) {
            return d.a(b("consent").opt(Tracker.ConsentPartner.KEY_GRANTED), false);
        }
        Tracker.a(3, "CTR", "isConsentGran", "Consent system disabled: Ignoring");
        return false;
    }

    @Override // com.kochava.base.b
    public final long f() {
        if (this.a.o) {
            return d.a(b("consent").opt(Tracker.ConsentPartner.KEY_RESPONSE_TIME), 0L);
        }
        Tracker.a(3, "CTR", "getConsentTim", "Consent system disabled: Ignoring");
        return 0L;
    }

    @Override // com.kochava.base.b
    @NonNull
    public final String g() {
        if (this.a.o) {
            return d.a(b("consent").opt("prompt_id"), "");
        }
        Tracker.a(3, "CTR", "getConsentPro", "Consent system disabled: Ignoring");
        return "";
    }

    final boolean h() {
        if (this.a.o) {
            return d.a(b("consent").opt("should_prompt"), false);
        }
        Tracker.a(3, "CTR", "isConsentShou", "Consent system disabled: Ignoring");
        return false;
    }

    final void i() {
        if (!this.a.o) {
            Tracker.a(3, "CTR", "clearConsentS", "Consent system disabled: Ignoring");
            return;
        }
        JSONObject jSONObjectB = b("consent");
        d.a("should_prompt", (Object) false, jSONObjectB);
        this.a.d.a("consent", (Object) jSONObjectB, true);
        this.a.d.a("consent_last_prompt", (Object) Integer.valueOf((int) (d.a() / 1000)), true);
    }

    @NonNull
    final JSONArray j() {
        if (this.a.o) {
            return d.c(b("consent").opt(Tracker.ConsentPartner.KEY_PARTNERS), true);
        }
        Tracker.a(3, "CTR", "getConsentPar", "Consent system disabled: Ignoring");
        return new JSONArray();
    }

    @Override // com.kochava.base.b
    @Contract(pure = true)
    public final boolean k() {
        return this.b.e() && this.c.e() && this.d.e();
    }

    @Override // com.kochava.base.b
    @Contract(pure = true)
    public final boolean l() {
        return this.h == null || this.h.a();
    }

    @Override // java.lang.Runnable
    @WorkerThread
    public final void run() {
        Tracker.a(5, "CTR", "Controller", "WAKE");
        if (this.a.r == 1 || this.a.r == 2) {
            Tracker.a(5, "CTR", "Controller", "SLEEP: SKIP");
            return;
        }
        this.a.b();
        if (this.b.e()) {
            int iB = d.b(this.a.d.c("kvinit_staleness"), 86400);
            int iB2 = d.b(this.a.d.c("init_last_sent"), (int) (d.a() / 1000));
            Tracker.a(5, "CTR", "Controller", "initLastSent: " + iB2, "initStaleness: " + iB, "now: " + ((int) (d.a() / 1000)));
            if (iB2 + iB <= ((int) (d.a() / 1000))) {
                this.a.d.a("init_last_sent", (Object) 0, true);
                this.b.j();
            }
        }
        if (!this.b.e()) {
            Tracker.a(5, "CTR", "Controller", "INIT");
            if (this.b.g()) {
                Tracker.a(5, "CTR", "Controller", "INIT SKIP");
                return;
            } else {
                this.b.f();
                this.a.a((Runnable) this.b, true);
                return;
            }
        }
        if (this.a.o && d() && !e()) {
            return;
        }
        this.g.a();
        if (d.a(this.a.d.c("push"), false)) {
            String strA = d.a(this.a.d.c("push_token"));
            Boolean boolB = d.b(this.a.d.c("push_token_enable"));
            boolean zA = d.a(this.a.d.c("push_token_sent"), false);
            if (strA != null && boolB != null && !zA) {
                this.a.a((Runnable) new p(this.a, strA, boolB.booleanValue(), true), true);
            }
        }
        if (!this.c.e()) {
            Tracker.a(5, "CTR", "Controller", "UPDATE");
            if (this.c.g()) {
                Tracker.a(5, "CTR", "Controller", "UPDATE SKIP");
                return;
            } else {
                this.c.f();
                this.a.a((Runnable) this.c, true);
                return;
            }
        }
        if (!this.d.e()) {
            Tracker.a(5, "CTR", "Controller", "INITIAL");
            if (this.d.g()) {
                Tracker.a(5, "CTR", "Controller", "INITIAL SKIP");
                return;
            } else {
                this.d.f();
                this.a.a((Runnable) this.d, true);
                return;
            }
        }
        if (!this.e.e()) {
            Tracker.a(5, "CTR", "Controller", "GET_ATTRIBUTION");
            if (this.e.g()) {
                Tracker.a(5, "CTR", "Controller", "GET_ATTRIBUTION SKIP");
            } else {
                this.e.f();
                this.a.a((Runnable) this.e, true);
            }
        }
        if (this.f.e()) {
            return;
        }
        Tracker.a(5, "CTR", "Controller", "QUEUE");
        if (this.f.g()) {
            Tracker.a(5, "CTR", "Controller", "QUEUE SKIP");
        } else {
            this.f.f();
            this.a.a((Runnable) this.f, false);
        }
    }
}
