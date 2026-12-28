package com.kochava.base;

import android.net.Uri;
import android.os.Handler;
import android.os.Looper;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.v7.widget.helper.ItemTouchHelper;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
final class e implements Runnable {
    private final int a;

    @NonNull
    private final h b;

    @NonNull
    private final Handler c = new Handler(Looper.getMainLooper());
    private final long d = d.a();

    @Nullable
    private DeepLinkListener e;

    @Nullable
    private Map<String, String> f;

    e(@Nullable Uri uri, int i, @NonNull h hVar, @NonNull DeepLinkListener deepLinkListener) {
        this.f = null;
        this.a = d.a(i, ItemTouchHelper.Callback.DEFAULT_SWIPE_ANIMATION_DURATION, 10000);
        this.e = deepLinkListener;
        this.b = hVar;
        if (uri != null) {
            this.f = d.a(uri.getQuery());
        }
        boolean zA = d.a(hVar.d.c("deeplink_ran"), false);
        hVar.d.a("deeplink_ran", (Object) true, true);
        if (this.f == null && hVar.q && !zA) {
            run();
        } else {
            b();
        }
    }

    private void b() {
        synchronized (this) {
            try {
                if (this.e != null) {
                    this.e.onDeepLink(this.f != null ? this.f : new HashMap<>());
                }
                a();
            } catch (Throwable th) {
                Tracker.a(2, "DLT", "sendDeepLink", "Exception in Host App", th);
            }
        }
    }

    @Nullable
    private Map<String, String> c() {
        synchronized (this) {
            InstallReferrer installReferrerA = c.a.a(d.b(this.b.d.c("install_referrer"), true), false, d.a(this.b.d.c("referrer")));
            if (!installReferrerA.isValid()) {
                return null;
            }
            return d.a(installReferrerA.referrer);
        }
    }

    public final void a() {
        synchronized (this) {
            this.c.removeCallbacks(this);
            this.e = null;
            this.f = null;
        }
    }

    @Override // java.lang.Runnable
    public final void run() {
        synchronized (this) {
            this.f = c();
            if (this.f == null && d.a() - this.d < this.a) {
                this.c.postDelayed(this, 250L);
                return;
            }
            b();
        }
    }
}
