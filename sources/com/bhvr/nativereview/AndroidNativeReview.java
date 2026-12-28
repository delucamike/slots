package com.bhvr.nativereview;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.view.ContextThemeWrapper;
import android.view.KeyEvent;
import com.unity3d.player.UnityPlayer;

/* JADX INFO: loaded from: classes.dex */
public class AndroidNativeReview {
    private static DialogInterface.OnKeyListener KeyListener = new DialogInterface.OnKeyListener() { // from class: com.bhvr.nativereview.AndroidNativeReview.4
        @Override // android.content.DialogInterface.OnKeyListener
        public boolean onKey(DialogInterface dialogInterface, int i, KeyEvent keyEvent) {
            if (i != 4) {
                return false;
            }
            UnityPlayer.UnitySendMessage("AndroidRatePopup", "OnRateCallBack", AndroidNativeReview._kRemind);
            AndroidNativeReview._kCallback.onCallback(AndroidNativeReview._kRemind);
            dialogInterface.dismiss();
            return false;
        }
    };
    private static ICallback _kCallback = null;
    private static String _kDecline = "Decline";
    private static String _kOutsideRate = "OutsideRate";
    private static String _kRemind = "Remind";
    private static String _kUrlMarket = "market://details?id=";

    public static void ShowRatePopup(String str, String str2, String str3, String str4, String str5, final ICallback iCallback) {
        _kCallback = iCallback;
        AlertDialog.Builder builder = new AlertDialog.Builder(new ContextThemeWrapper(UnityPlayer.currentActivity, GetTheme()));
        builder.setTitle(str);
        builder.setMessage(str2);
        builder.setPositiveButton(str3, new DialogInterface.OnClickListener() { // from class: com.bhvr.nativereview.AndroidNativeReview.1
            @Override // android.content.DialogInterface.OnClickListener
            public void onClick(DialogInterface dialogInterface, int i) {
                UnityPlayer.UnitySendMessage("AndroidRatePopup", "OnRateCallBack", AndroidNativeReview._kOutsideRate);
                iCallback.onCallback(AndroidNativeReview._kOutsideRate);
            }
        });
        builder.setNegativeButton(str5, new DialogInterface.OnClickListener() { // from class: com.bhvr.nativereview.AndroidNativeReview.2
            @Override // android.content.DialogInterface.OnClickListener
            public void onClick(DialogInterface dialogInterface, int i) {
                UnityPlayer.UnitySendMessage("AndroidRatePopup", "OnRateCallBack", AndroidNativeReview._kDecline);
                iCallback.onCallback(AndroidNativeReview._kDecline);
            }
        });
        builder.setNeutralButton(str4, new DialogInterface.OnClickListener() { // from class: com.bhvr.nativereview.AndroidNativeReview.3
            @Override // android.content.DialogInterface.OnClickListener
            public void onClick(DialogInterface dialogInterface, int i) {
                UnityPlayer.UnitySendMessage("AndroidRatePopup", "OnRateCallBack", AndroidNativeReview._kRemind);
                iCallback.onCallback(AndroidNativeReview._kRemind);
            }
        });
        builder.setOnKeyListener(KeyListener);
        builder.setCancelable(false);
        builder.show();
    }

    public static void GoToRatingPage(String str) {
        UnityPlayer.currentActivity.startActivity(new Intent("android.intent.action.VIEW", Uri.parse(_kUrlMarket + str)));
    }

    private static int GetTheme() {
        return Build.VERSION.SDK_INT >= 21 ? android.R.style.Theme.Material.Light.Dialog : android.R.style.Theme.Holo.Dialog;
    }
}
