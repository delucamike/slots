package com.deltadna.android.sdk.notifications;

import android.app.Notification;
import android.app.NotificationManager;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.os.Bundle;
import android.support.v4.app.NotificationCompat;
import android.util.Log;
import com.google.firebase.messaging.FirebaseMessagingService;
import com.google.firebase.messaging.RemoteMessage;
import java.util.Locale;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class NotificationListenerService extends FirebaseMessagingService {
    protected static final String NOTIFICATION_TAG = "com.deltadna.android.sdk.notifications";
    protected static final IntentFilter RECEIVER_FILTER = new IntentFilter();
    private static final String TAG;
    protected NotificationFactory factory;
    protected NotificationManager manager;
    protected Bundle metaData;

    static {
        RECEIVER_FILTER.addAction("com.deltadna.android.sdk.notifications.NOTIFICATION_OPENED");
        RECEIVER_FILTER.addAction("com.deltadna.android.sdk.notifications.NOTIFICATION_DISMISSED");
        TAG = "deltaDNA " + NotificationListenerService.class.getSimpleName();
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void onCreate() {
        super.onCreate();
        this.metaData = MetaData.get(this);
        this.manager = (NotificationManager) getSystemService("notification");
        this.factory = createFactory(this);
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void onMessageReceived(RemoteMessage remoteMessage) {
        String from = remoteMessage.getFrom();
        Map data = remoteMessage.getData();
        Log.d(TAG, String.format(Locale.US, "Received message %s from %s", data, from));
        if (from == null) {
            Log.w(TAG, "Message sender is unknown");
            return;
        }
        if (!from.equals(getString(this.metaData.getInt("ddna_sender_id")))) {
            Log.d(TAG, "Not handling message due to sender ID mismatch");
            return;
        }
        if (data == null || data.isEmpty()) {
            Log.w(TAG, "Message data is null or empty");
            return;
        }
        PushMessage pushMessage = new PushMessage(this, remoteMessage.getFrom(), remoteMessage.getData());
        sendBroadcast(Utils.wrapWithReceiver(this, new Intent("com.deltadna.android.sdk.notifications.MESSAGE_RECEIVED").setPackage(getPackageName()).putExtra("push_message", pushMessage)));
        int i = (int) pushMessage.id;
        NotificationInfo notificationInfo = new NotificationInfo(i, pushMessage);
        Notification notificationCreate = this.factory.create(this.factory.configure(new NotificationCompat.Builder(this), pushMessage), notificationInfo);
        if (notificationCreate != null) {
            notify(i, notificationCreate);
            sendBroadcast(Utils.wrapWithReceiver(this, new Intent("com.deltadna.android.sdk.notifications.NOTIFICATION_POSTED").setPackage(getPackageName()).putExtra("notification_info", notificationInfo)));
        }
    }

    protected NotificationFactory createFactory(Context context) {
        return new NotificationFactory(context);
    }

    protected void notify(long j, Notification notification) {
        this.manager.notify("com.deltadna.android.sdk.notifications", (int) j, notification);
    }
}
