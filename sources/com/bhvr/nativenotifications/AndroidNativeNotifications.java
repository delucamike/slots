package com.bhvr.nativenotifications;

import android.app.Activity;
import android.app.AlarmManager;
import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.content.res.Resources;
import android.graphics.BitmapFactory;
import android.os.Build;
import android.support.v4.app.NotificationCompat;
import android.util.Log;
import com.facebook.internal.AnalyticsEvents;
import java.util.HashSet;
import java.util.Set;

/* JADX INFO: loaded from: classes.dex */
public class AndroidNativeNotifications extends BroadcastReceiver {
    private static final int ICON = 2130837504;
    private static final String TAG = "BHVRNotifications";
    private static AndroidNativeNotifications _instance;
    private Activity _activity;
    private Context _context;

    public AndroidNativeNotifications() {
    }

    public AndroidNativeNotifications(Context context, Activity activity) {
        this._context = context;
        this._activity = activity;
    }

    public Context GetContext() {
        return this._context;
    }

    public Activity GetActivity() {
        return this._activity;
    }

    public static AndroidNativeNotifications GetAndroidNativeNotifications(Context context, Activity activity) {
        if (_instance == null) {
            _instance = new AndroidNativeNotifications(context, activity);
        }
        return _instance;
    }

    public void CreateNotificationChannel(String str, String str2, int i, String str3, boolean z, boolean z2, boolean z3) {
        if (Build.VERSION.SDK_INT < 26) {
            Log.v(TAG, "Os older than Oreo, no notification channel ");
            return;
        }
        NotificationChannel notificationChannel = new NotificationChannel(str, str2, 4);
        notificationChannel.setDescription(str3);
        notificationChannel.enableLights(z);
        notificationChannel.enableVibration(z2);
        notificationChannel.setBypassDnd(false);
        notificationChannel.setShowBadge(z3);
        notificationChannel.setLockscreenVisibility(1);
        GetNotificationService(this._context).createNotificationChannel(notificationChannel);
        Log.v(TAG, "Created notification channel " + str);
    }

    public Intent SetNotification(int i, String str, String str2, String str3, String str4) {
        AlarmManager alarmManager;
        Log.v(TAG, "SetNotification " + i + " : " + str3);
        long j = Long.parseLong(str2);
        Intent intent = new Intent(this._activity, (Class<?>) AndroidNativeNotifications.class);
        intent.putExtra("id", i);
        intent.putExtra("channelID", str);
        intent.putExtra("textTitle", str3);
        intent.putExtra("textContent", str4);
        intent.putExtra("autoCancel", true);
        intent.putExtra("redirectIntent", PendingIntent.getActivity(this._context, i, new Intent(this._activity, this._activity.getClass()), 0));
        if (Build.VERSION.SDK_INT >= 23) {
            alarmManager = (AlarmManager) this._activity.getSystemService(AlarmManager.class);
        } else {
            alarmManager = (AlarmManager) this._context.getSystemService(NotificationCompat.CATEGORY_ALARM);
        }
        SharedPreferences sharedPreferences = this._context.getSharedPreferences("com.bhvr.notifications", 0);
        Set<String> stringSet = sharedPreferences.getStringSet("com.bhvr.notifications.ids", new HashSet());
        stringSet.add(Integer.toString(i));
        SharedPreferences.Editor editorEdit = sharedPreferences.edit();
        editorEdit.putStringSet("com.bhvr.notifications.ids", stringSet);
        editorEdit.apply();
        PendingIntent broadcast = PendingIntent.getBroadcast(this._activity, i, intent, 134217728);
        long jCurrentTimeMillis = System.currentTimeMillis() + j;
        if (Build.VERSION.SDK_INT >= 23) {
            alarmManager.setExactAndAllowWhileIdle(0, jCurrentTimeMillis, broadcast);
        } else {
            alarmManager.set(0, jCurrentTimeMillis, broadcast);
        }
        Log.v(TAG, "Notification will be sent in " + j);
        return intent;
    }

    @Override // android.content.BroadcastReceiver
    public void onReceive(Context context, Intent intent) {
        Log.v(TAG, "onReceive notification!");
        SendNotification(context, intent);
    }

    public void SendNotification(Context context, Intent intent) {
        Notification.Builder builder;
        int i;
        Log.v(TAG, "Send the push not!");
        int intExtra = intent.getIntExtra("id", -1);
        String stringExtra = intent.getStringExtra("channelID");
        String stringExtra2 = intent.getStringExtra("textTitle");
        String stringExtra3 = intent.getStringExtra("textContent");
        long longExtra = intent.getLongExtra("fireTime", -1L);
        boolean booleanExtra = intent.getBooleanExtra("usesChronometer", false);
        int intExtra2 = intent.getIntExtra("color", 0);
        int intExtra3 = intent.getIntExtra("number", 0);
        int intExtra4 = intent.getIntExtra(AnalyticsEvents.PARAMETER_LIKE_VIEW_STYLE, 0);
        boolean booleanExtra2 = intent.getBooleanExtra("autoCancel", true);
        StringBuilder sb = new StringBuilder();
        sb.append("Get context ");
        sb.append(context != null ? context.getPackageName() : "NULL");
        Log.v(TAG, sb.toString());
        Resources resources = context.getResources();
        PendingIntent pendingIntent = (PendingIntent) intent.getParcelableExtra("redirectIntent");
        if (Build.VERSION.SDK_INT < 26) {
            builder = new Notification.Builder(context);
        } else {
            builder = new Notification.Builder(context, stringExtra);
        }
        builder.setContentIntent(pendingIntent).setAutoCancel(booleanExtra2).setContentTitle(stringExtra2).setContentText(stringExtra3).setSmallIcon(resources.getIdentifier("status_bar_icon_small", "drawable", context.getPackageName())).setLargeIcon(BitmapFactory.decodeResource(resources, resources.getIdentifier("app_icon", "drawable", context.getPackageName())));
        if (Build.VERSION.SDK_INT >= 21 && intExtra2 >= 0) {
            builder.setColor(intExtra2);
            if (Build.VERSION.SDK_INT >= 26) {
                builder.setColorized(true);
            }
        }
        if (Build.VERSION.SDK_INT >= 22) {
            builder.setWhen(longExtra);
            builder.setUsesChronometer(booleanExtra);
        }
        if (intExtra3 >= 0) {
            builder.setNumber(intExtra3);
        }
        if (intExtra4 == 2) {
            builder.setStyle(new Notification.BigTextStyle().bigText(stringExtra3));
        }
        if (Build.VERSION.SDK_INT < 26) {
            builder.setDefaults(7);
            if (Build.VERSION.SDK_INT >= 21) {
                builder.setVisibility(1);
            }
            i = 0;
            builder.setPriority(0);
        } else {
            i = 0;
        }
        GetNotificationService(context).notify(intExtra, builder.build());
        SharedPreferences sharedPreferences = context.getSharedPreferences("com.bhvr.notifications", i);
        Set<String> stringSet = sharedPreferences.getStringSet("com.bhvr.notifications.ids", new HashSet());
        String string = Integer.toString(intExtra);
        if (stringSet.contains(string)) {
            stringSet.remove(string);
        }
        SharedPreferences.Editor editorEdit = sharedPreferences.edit();
        editorEdit.putStringSet("com.bhvr.notifications.ids", stringSet);
        editorEdit.apply();
        Log.v(TAG, "Notification was built and sent!");
    }

    public void CancelAllLocalNotifications() {
        Log.v(TAG, "CancelAllLocalNotifications");
        GetNotificationService(this._context).cancelAll();
        SharedPreferences sharedPreferences = this._context.getSharedPreferences("com.bhvr.notifications", 0);
        Set<String> stringSet = sharedPreferences.getStringSet("com.bhvr.notifications.ids", new HashSet());
        for (String str : stringSet) {
            Intent intent = new Intent(this._activity, (Class<?>) AndroidNativeNotifications.class);
            PendingIntent broadcast = PendingIntent.getBroadcast(this._context, Integer.parseInt(str), intent, 134217728);
            if (broadcast != null) {
                broadcast.cancel();
            }
        }
        stringSet.clear();
        SharedPreferences.Editor editorEdit = sharedPreferences.edit();
        editorEdit.putStringSet("com.bhvr.notifications.ids", stringSet);
        editorEdit.apply();
    }

    private NotificationManager GetNotificationService(Context context) {
        return (NotificationManager) context.getSystemService("notification");
    }
}
