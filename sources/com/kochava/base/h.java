package com.kochava.base;

import android.content.Context;
import android.os.Handler;
import android.os.HandlerThread;
import android.os.SystemClock;
import android.support.annotation.AnyThread;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.UUID;
import org.jetbrains.annotations.Contract;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
@AnyThread
final class h {

    @NonNull
    final Context a;

    @NonNull
    final JSONObject c;

    @NonNull
    final d d;

    @Nullable
    final AttributionListener e;

    @Nullable
    final AttributionUpdateListener f;

    @Nullable
    final ConsentStatusChangeListener g;

    @NonNull
    final Runnable h;

    @NonNull
    final b i;

    @NonNull
    final Handler j;

    @NonNull
    final Handler k;
    final boolean o;
    final boolean q;

    @NonNull
    final List<String> b = Collections.synchronizedList(new ArrayList());

    @NonNull
    final HandlerThread l = new HandlerThread("EventThread");

    @NonNull
    final HandlerThread m = new HandlerThread("ControllerThread");
    final String n = UUID.randomUUID().toString().substring(0, 5);
    final long p = d.a();
    volatile int r = 0;
    volatile long s = d.a();

    @Nullable
    private Object t = null;

    h(@NonNull Context context, @NonNull Runnable runnable, @NonNull b bVar, @NonNull JSONObject jSONObject, @Nullable AttributionListener attributionListener, @Nullable AttributionUpdateListener attributionUpdateListener, @Nullable ConsentStatusChangeListener consentStatusChangeListener, boolean z) {
        boolean z2 = false;
        this.a = context;
        this.h = runnable;
        this.i = bVar;
        this.c = jSONObject;
        this.e = attributionListener;
        this.f = attributionUpdateListener;
        this.g = consentStatusChangeListener;
        this.o = z;
        this.d = new d(context, z);
        Thread.UncaughtExceptionHandler uncaughtExceptionHandler = new Thread.UncaughtExceptionHandler() { // from class: com.kochava.base.h.1
            @Override // java.lang.Thread.UncaughtExceptionHandler
            public final void uncaughtException(@NonNull Thread thread, @NonNull Throwable th) {
                Tracker.a(1, "STT", "uncaughtExcep", "Critical Error: Shutting Down", th);
                Tracker.unConfigure();
            }
        };
        this.l.setUncaughtExceptionHandler(uncaughtExceptionHandler);
        this.m.setUncaughtExceptionHandler(uncaughtExceptionHandler);
        this.l.start();
        this.m.start();
        this.j = new Handler(this.l.getLooper());
        this.k = new Handler(this.m.getLooper());
        if (this.d.c("kochava_device_id") == null && this.d.c("kvinit_wait") == null) {
            z2 = true;
        }
        this.q = z2;
    }

    final void a(@NonNull Runnable runnable) {
        this.j.post(runnable);
    }

    final void a(@NonNull Runnable runnable, long j) {
        this.k.postDelayed(runnable, j);
    }

    final void a(@NonNull Runnable runnable, boolean z) {
        if (z) {
            this.k.postAtFrontOfQueue(runnable);
        } else {
            this.k.post(runnable);
        }
    }

    @Contract(pure = true)
    final boolean a() {
        return this.t != null;
    }

    final void b() {
        if (this.t != null) {
            this.k.removeCallbacksAndMessages(this.t);
            this.t = null;
        }
    }

    final void b(@NonNull Runnable runnable, long j) {
        this.t = new Object();
        this.k.postAtTime(runnable, this.t, SystemClock.uptimeMillis() + j);
    }
}
