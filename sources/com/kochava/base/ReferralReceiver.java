package com.kochava.base;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import java.util.concurrent.CountDownLatch;

/* JADX INFO: loaded from: classes.dex */
public final class ReferralReceiver extends BroadcastReceiver {

    @NonNull
    static final CountDownLatch a = new CountDownLatch(1);

    @Override // android.content.BroadcastReceiver
    public final void onReceive(@Nullable Context context, @Nullable Intent intent) {
        if (context != null && intent != null) {
            try {
                if ("com.android.vending.INSTALL_REFERRER".equals(intent.getAction())) {
                    String stringExtra = intent.getStringExtra("referrer");
                    if (stringExtra != null && !stringExtra.trim().isEmpty()) {
                        Tracker.a(3, "RRC", "onReceive", stringExtra);
                        SharedPreferences sharedPreferences = context.getSharedPreferences("kosp", 0);
                        if (sharedPreferences.getString("referrer_source", null) == null) {
                            sharedPreferences.edit().putString("referrer_source", "STR::gplay").putString("referrer", "STR::" + stringExtra).apply();
                        } else {
                            Tracker.a(2, "RRC", "onReceive", "Skip: Previous referrer exists");
                        }
                        a.countDown();
                        return;
                    }
                    Tracker.a(2, "RRC", "onReceive", "Invalid Referrer");
                    return;
                }
            } catch (Throwable th) {
                Tracker.a(1, "RRC", "onReceive", "Unknown error when receiving install referrer", th);
            }
        }
        Tracker.a(2, "RRC", "onReceive", "Invalid Intent/Action");
    }
}
