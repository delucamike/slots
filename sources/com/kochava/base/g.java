package com.kochava.base;

import android.app.Activity;
import android.app.Application;
import android.content.ComponentCallbacks2;
import android.content.Context;
import android.content.res.Configuration;
import android.os.Bundle;
import android.os.Handler;
import android.support.annotation.AnyThread;
import android.support.annotation.MainThread;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.WorkerThread;
import java.lang.ref.WeakReference;
import org.jetbrains.annotations.Contract;

/* JADX INFO: loaded from: classes.dex */
final class g implements Application.ActivityLifecycleCallbacks, ComponentCallbacks2 {

    @NonNull
    private final Handler a;

    @NonNull
    private final f b;
    private boolean d;

    @Nullable
    private WeakReference<Activity> c = null;

    @NonNull
    private final Runnable e = new Runnable() { // from class: com.kochava.base.g.1
        @Override // java.lang.Runnable
        @WorkerThread
        public final void run() {
            Tracker.a(4, "SMO", "goInactive", new Object[0]);
            g.this.d = false;
            g.this.b.c(false);
        }
    };

    @AnyThread
    g(@NonNull Context context, @NonNull Handler handler, @NonNull f fVar) {
        this.d = false;
        this.b = fVar;
        this.a = handler;
        Tracker.a(5, "SMO", "SessionMonito", new Object[0]);
        if (context instanceof Application) {
            ((Application) context).registerActivityLifecycleCallbacks(this);
            context.registerComponentCallbacks(this);
        } else {
            Tracker.a(2, "SMO", "SessionMonito", "Invalid Application Context");
        }
        if (d.a(context)) {
            this.d = true;
            fVar.c(true);
        }
    }

    private void b() {
        this.a.removeCallbacks(this.e);
        if (this.d) {
            return;
        }
        Tracker.a(4, "SMO", "goActive", "goActive");
        this.d = true;
        this.b.c(true);
    }

    @Contract(pure = true)
    final boolean a() {
        return this.d;
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    @MainThread
    public final void onActivityCreated(@NonNull Activity activity, @Nullable Bundle bundle) {
        Tracker.a(5, "SMO", "onActivityCre", new Object[0]);
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    @MainThread
    public final void onActivityDestroyed(@NonNull Activity activity) {
        Tracker.a(5, "SMO", "onActivityDes", new Object[0]);
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    @MainThread
    public final void onActivityPaused(@NonNull Activity activity) {
        Tracker.a(5, "SMO", "onActivityPau", new Object[0]);
        if (this.c == null) {
            this.c = new WeakReference<>(activity);
        }
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    @MainThread
    public final void onActivityResumed(@NonNull Activity activity) {
        Tracker.a(5, "SMO", "onActivityRes", new Object[0]);
        if (this.c == null) {
            this.c = new WeakReference<>(activity);
        }
        b();
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    @MainThread
    public final void onActivitySaveInstanceState(@NonNull Activity activity, @NonNull Bundle bundle) {
        Tracker.a(5, "SMO", "onActivitySav", new Object[0]);
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    @MainThread
    public final void onActivityStarted(@NonNull Activity activity) {
        Tracker.a(5, "SMO", "onActivitySta", Boolean.toString(this.d));
        this.c = new WeakReference<>(activity);
        b();
    }

    @Override // android.app.Application.ActivityLifecycleCallbacks
    @MainThread
    public final void onActivityStopped(@NonNull Activity activity) {
        Activity activity2;
        Tracker.a(5, "SMO", "onActivitySto", Boolean.toString(this.d));
        if (this.d && this.c != null && (activity2 = this.c.get()) != null && activity2.equals(activity)) {
            Tracker.a(5, "SMO", "onActivitySto", "?GoInactive?");
            this.a.removeCallbacks(this.e);
            this.a.postDelayed(this.e, 3000L);
        }
        this.c = null;
    }

    @Override // android.content.ComponentCallbacks
    public final void onConfigurationChanged(@NonNull Configuration configuration) {
        Tracker.a(5, "SMO", "onConfigurati", new Object[0]);
    }

    @Override // android.content.ComponentCallbacks
    public final void onLowMemory() {
        Tracker.a(5, "SMO", "onLowMemory", new Object[0]);
    }

    @Override // android.content.ComponentCallbacks2
    public final void onTrimMemory(int i) {
        Tracker.a(5, "SMO", "onTrimMemory", Boolean.toString(this.d));
        if (this.d && i == 20) {
            Tracker.a(5, "SMO", "onTrimMemory", "GoInactive");
            this.a.removeCallbacks(this.e);
            this.d = false;
            this.b.c(false);
        }
    }
}
