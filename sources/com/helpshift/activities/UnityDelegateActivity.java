package com.helpshift.activities;

import android.app.Activity;
import android.app.PendingIntent;
import android.os.Bundle;
import android.util.Log;
import com.helpshift.util.HelpshiftUtil;
import com.helpshift.util.concurrent.ApiExecutorFactory;

/* JADX INFO: loaded from: classes.dex */
public class UnityDelegateActivity extends Activity {
    private static final String TAG = "UnityDelegateActivity";

    @Override // android.app.Activity
    protected void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        try {
            if (!HelpshiftUtil.installWithCachedCreds(getApplicationContext())) {
                finish();
                finish();
                return;
            }
            ApiExecutorFactory.getHandlerExecutor().awaitForSyncExecution();
            PendingIntent pendingIntent = (PendingIntent) getIntent().getParcelableExtra("delegateIntent");
            if (pendingIntent != null) {
                try {
                    pendingIntent.send();
                } catch (PendingIntent.CanceledException e) {
                    Log.e(TAG, "Error in sending pending intent : " + e.getMessage());
                }
            }
            finish();
        } catch (Throwable th) {
            finish();
            throw th;
        }
    }
}
