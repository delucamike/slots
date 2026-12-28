package com.deltadna.android.sdk.notifications;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.text.TextUtils;
import android.util.Log;

/* JADX INFO: loaded from: classes.dex */
public abstract class EventReceiver extends BroadcastReceiver {
    private static final String TAG = "deltaDNA " + EventReceiver.class.getSimpleName();

    protected void onMessageReceived(Context context, PushMessage pushMessage) {
    }

    protected void onNotificationDismissed(Context context, NotificationInfo notificationInfo) {
    }

    protected void onNotificationOpened(Context context, NotificationInfo notificationInfo) {
    }

    protected void onNotificationPosted(Context context, NotificationInfo notificationInfo) {
    }

    protected void onRegistered(Context context, String str) {
    }

    protected void onRegistrationFailed(Context context, Throwable th) {
    }

    @Override // android.content.BroadcastReceiver
    public final void onReceive(Context context, Intent intent) {
        if (intent == null || intent.getAction() == null) {
            return;
        }
        NotificationInfo notificationInfo = (NotificationInfo) (intent.hasExtra("notification_info") ? intent.getSerializableExtra("notification_info") : null);
        switch (intent.getAction()) {
            case "com.deltadna.android.sdk.notifications.REGISTERED":
                String stringExtra = intent.getStringExtra("registration_token");
                if (TextUtils.isEmpty(stringExtra)) {
                    Log.w(TAG, "Registration token is null or empty");
                    break;
                } else {
                    onRegistered(context, stringExtra);
                    break;
                }
                break;
            case "com.deltadna.android.sdk.notifications.REGISTRATION_FAILED":
                Throwable th = (Throwable) intent.getSerializableExtra("registration_failure_reason");
                if (th == null) {
                    Log.w(TAG, "Failed to deserialise registration failure reason");
                    break;
                } else {
                    onRegistrationFailed(context, th);
                    break;
                }
                break;
            case "com.deltadna.android.sdk.notifications.MESSAGE_RECEIVED":
                PushMessage pushMessage = (PushMessage) intent.getSerializableExtra("push_message");
                if (pushMessage == null) {
                    Log.w(TAG, "Failed to find or deserialise push message");
                    break;
                } else {
                    onMessageReceived(context, pushMessage);
                    break;
                }
                break;
            case "com.deltadna.android.sdk.notifications.NOTIFICATION_POSTED":
                if (notificationInfo == null) {
                    Log.w(TAG, "Failed to find or deserialise notification info");
                    break;
                } else {
                    onNotificationPosted(context, notificationInfo);
                    break;
                }
                break;
            case "com.deltadna.android.sdk.notifications.NOTIFICATION_OPENED":
                if (notificationInfo == null) {
                    Log.w(TAG, "Failed to find or deserialise notification info");
                    break;
                } else {
                    onNotificationOpened(context, notificationInfo);
                    break;
                }
                break;
            case "com.deltadna.android.sdk.notifications.NOTIFICATION_DISMISSED":
                if (notificationInfo == null) {
                    Log.w(TAG, "Failed to find or deserialise notification info");
                    break;
                } else {
                    onNotificationDismissed(context, notificationInfo);
                    break;
                }
                break;
            default:
                Log.w(TAG, "Unknown action: " + intent.getAction());
                break;
        }
    }
}
