package com.bhvr.appsettings;

import android.content.SharedPreferences;
import com.unity3d.player.UnityPlayer;

/* JADX INFO: loaded from: classes.dex */
public class AppSettings {
    public static void SetString(String str, String str2) {
        SharedPreferences.Editor editorEdit = UnityPlayer.currentActivity.getSharedPreferences(UnityPlayer.currentActivity.getPackageName(), 0).edit();
        editorEdit.putString(str, str2);
        editorEdit.commit();
    }
}
