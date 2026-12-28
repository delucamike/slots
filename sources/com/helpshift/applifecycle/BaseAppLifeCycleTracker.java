package com.helpshift.applifecycle;

import android.content.Context;
import android.support.annotation.NonNull;

/* JADX INFO: loaded from: classes.dex */
public abstract class BaseAppLifeCycleTracker {
    private Context context;
    private HSAppLifeCycleListener lifeCycleListener;

    public abstract boolean isAppInForeground();

    public abstract void onManualAppBackgroundAPI();

    public abstract void onManualAppForegroundAPI();

    BaseAppLifeCycleTracker(Context context) {
        this.context = context;
    }

    void registerAppLifeCycleListener(@NonNull HSAppLifeCycleListener hSAppLifeCycleListener) {
        this.lifeCycleListener = hSAppLifeCycleListener;
    }

    void unregisterAppLifeCycleListener() {
        this.lifeCycleListener = null;
    }

    void notifyAppForeground() {
        if (this.lifeCycleListener == null) {
            return;
        }
        this.lifeCycleListener.onAppForeground(this.context);
    }

    void notifyAppBackground() {
        if (this.lifeCycleListener == null) {
            return;
        }
        this.lifeCycleListener.onAppBackground(this.context);
    }
}
