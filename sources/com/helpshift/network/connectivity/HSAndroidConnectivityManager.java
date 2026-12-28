package com.helpshift.network.connectivity;

import android.support.annotation.NonNull;

/* JADX INFO: loaded from: classes.dex */
public interface HSAndroidConnectivityManager {
    @NonNull
    HSConnectivityStatus getConnectivityStatus();

    @NonNull
    HSConnectivityType getConnectivityType();

    void startListeningConnectivityChange(HSNetworkConnectivityCallback hSNetworkConnectivityCallback);

    void stopListeningConnectivityChange();
}
