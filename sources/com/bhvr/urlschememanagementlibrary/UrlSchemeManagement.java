package com.bhvr.urlschememanagementlibrary;

import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.net.Uri;
import com.unity3d.player.UnityPlayer;
import com.unity3d.player.UnityPlayerActivity;

/* JADX INFO: loaded from: classes.dex */
public class UrlSchemeManagement extends UnityPlayerActivity {
    private static Intent resumeIntent;
    private Intent lastForwardedIntent = null;

    @Override // com.unity3d.player.UnityPlayerActivity, android.app.Activity
    protected void onNewIntent(Intent intent) {
        super.onNewIntent(intent);
        setIntent(intent);
        resumeIntent = intent;
    }

    @Override // com.unity3d.player.UnityPlayerActivity, android.app.Activity
    protected void onResume() {
        Context applicationContext;
        String string;
        super.onResume();
        Intent intent = getIntent();
        if (intent == null || UnityPlayer.currentActivity == null || this.lastForwardedIntent == intent || (applicationContext = UnityPlayer.currentActivity.getApplicationContext()) == null) {
            return;
        }
        SharedPreferences sharedPreferences = applicationContext.getSharedPreferences(applicationContext.getPackageName() + ".v2.playerprefs", 0);
        if (sharedPreferences == null || intent.getData() == null || (string = intent.getData().toString()) == null || string.isEmpty()) {
            return;
        }
        sharedPreferences.edit().putString("url", string).commit();
        this.lastForwardedIntent = intent;
    }

    public static String GetLaunchingUrl() {
        Uri data;
        if (resumeIntent == null) {
            data = UnityPlayer.currentActivity.getIntent().getData();
        } else {
            data = resumeIntent.getData();
        }
        return data == null ? "" : data.toString();
    }
}
