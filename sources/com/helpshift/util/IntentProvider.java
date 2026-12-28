package com.helpshift.util;

import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import com.helpshift.activities.UnityDelegateActivity;
import java.util.Random;

/* JADX INFO: loaded from: classes.dex */
public class IntentProvider {
    public static PendingIntent wrapPendingIntentWithUnityDelegateActivity(Context context, PendingIntent pendingIntent) {
        Intent intent = new Intent();
        intent.setClass(context, UnityDelegateActivity.class);
        intent.putExtra("delegateIntent", pendingIntent);
        return PendingIntent.getActivity(context, new Random().nextInt(), intent, 268435456);
    }
}
