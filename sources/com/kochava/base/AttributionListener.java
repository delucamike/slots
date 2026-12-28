package com.kochava.base;

import android.support.annotation.MainThread;
import android.support.annotation.NonNull;

/* JADX INFO: loaded from: classes.dex */
@Deprecated
public interface AttributionListener {
    @MainThread
    @Deprecated
    void onAttributionReceived(@NonNull String str);
}
