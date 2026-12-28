###### Class com.bhvr.nativenotifications.AndroidNativeNotifications (com.bhvr.nativenotifications.AndroidNativeNotifications)
.class public Lcom/bhvr/nativenotifications/AndroidNativeNotifications;
.super Landroid/content/BroadcastReceiver;
.source "AndroidNativeNotifications.java"


# static fields
.field private static final ICON:I = 0x7f020000

.field private static final TAG:Ljava/lang/String; = "BHVRNotifications"

.field private static _instance:Lcom/bhvr/nativenotifications/AndroidNativeNotifications;


# instance fields
.field private _activity:Landroid/app/Activity;

.field private _context:Landroid/content/Context;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 36
    invoke-direct {p0}, Landroid/content/BroadcastReceiver;-><init>()V

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;Landroid/app/Activity;)V
    .registers 3

    .line 39
    invoke-direct {p0}, Landroid/content/BroadcastReceiver;-><init>()V

    .line 40
    iput-object p1, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    .line 41
    iput-object p2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    return-void
.end method

.method public static GetAndroidNativeNotifications(Landroid/content/Context;Landroid/app/Activity;)Lcom/bhvr/nativenotifications/AndroidNativeNotifications;
    .registers 3

    .line 53
    sget-object v0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_instance:Lcom/bhvr/nativenotifications/AndroidNativeNotifications;

    if-nez v0, :cond_b

    .line 54
    new-instance v0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;

    invoke-direct {v0, p0, p1}, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;-><init>(Landroid/content/Context;Landroid/app/Activity;)V

    sput-object v0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_instance:Lcom/bhvr/nativenotifications/AndroidNativeNotifications;

    .line 56
    :cond_b
    sget-object p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_instance:Lcom/bhvr/nativenotifications/AndroidNativeNotifications;

    return-object p0
.end method

.method private GetNotificationService(Landroid/content/Context;)Landroid/app/NotificationManager;
    .registers 3

    const-string v0, "notification"

    .line 247
    invoke-virtual {p1, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/app/NotificationManager;

    return-object p1
.end method


# virtual methods
.method public CancelAllLocalNotifications()V
    .registers 8

    const-string v0, "BHVRNotifications"

    const-string v1, "CancelAllLocalNotifications"

    .line 224
    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 225
    iget-object v0, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    invoke-direct {p0, v0}, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->GetNotificationService(Landroid/content/Context;)Landroid/app/NotificationManager;

    move-result-object v0

    invoke-virtual {v0}, Landroid/app/NotificationManager;->cancelAll()V

    .line 227
    iget-object v0, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    const-string v1, "com.bhvr.notifications"

    const/4 v2, 0x0

    invoke-virtual {v0, v1, v2}, Landroid/content/Context;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v0

    const-string v1, "com.bhvr.notifications.ids"

    .line 228
    new-instance v2, Ljava/util/HashSet;

    invoke-direct {v2}, Ljava/util/HashSet;-><init>()V

    invoke-interface {v0, v1, v2}, Landroid/content/SharedPreferences;->getStringSet(Ljava/lang/String;Ljava/util/Set;)Ljava/util/Set;

    move-result-object v1

    .line 229
    invoke-interface {v1}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v2

    :cond_28
    :goto_28
    invoke-interface {v2}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_4f

    invoke-interface {v2}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Ljava/lang/String;

    .line 231
    new-instance v4, Landroid/content/Intent;

    iget-object v5, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    const-class v6, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;

    invoke-direct {v4, v5, v6}, Landroid/content/Intent;-><init>(Landroid/content/Context;Ljava/lang/Class;)V

    .line 232
    invoke-static {v3}, Ljava/lang/Integer;->parseInt(Ljava/lang/String;)I

    move-result v3

    .line 233
    iget-object v5, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    const/high16 v6, 0x8000000

    invoke-static {v5, v3, v4, v6}, Landroid/app/PendingIntent;->getBroadcast(Landroid/content/Context;ILandroid/content/Intent;I)Landroid/app/PendingIntent;

    move-result-object v3

    if-eqz v3, :cond_28

    .line 236
    invoke-virtual {v3}, Landroid/app/PendingIntent;->cancel()V

    goto :goto_28

    .line 239
    :cond_4f
    invoke-interface {v1}, Ljava/util/Set;->clear()V

    .line 240
    invoke-interface {v0}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v0

    const-string v2, "com.bhvr.notifications.ids"

    .line 241
    invoke-interface {v0, v2, v1}, Landroid/content/SharedPreferences$Editor;->putStringSet(Ljava/lang/String;Ljava/util/Set;)Landroid/content/SharedPreferences$Editor;

    .line 242
    invoke-interface {v0}, Landroid/content/SharedPreferences$Editor;->apply()V

    return-void
.end method

.method public CreateNotificationChannel(Ljava/lang/String;Ljava/lang/String;ILjava/lang/String;ZZZ)V
    .registers 9

    .line 63
    sget p3, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v0, 0x1a

    if-ge p3, v0, :cond_e

    const-string p1, "BHVRNotifications"

    const-string p2, "Os older than Oreo, no notification channel "

    .line 65
    invoke-static {p1, p2}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    return-void

    .line 68
    :cond_e
    new-instance p3, Landroid/app/NotificationChannel;

    const/4 v0, 0x4

    invoke-direct {p3, p1, p2, v0}, Landroid/app/NotificationChannel;-><init>(Ljava/lang/String;Ljava/lang/CharSequence;I)V

    .line 69
    invoke-virtual {p3, p4}, Landroid/app/NotificationChannel;->setDescription(Ljava/lang/String;)V

    .line 70
    invoke-virtual {p3, p5}, Landroid/app/NotificationChannel;->enableLights(Z)V

    .line 71
    invoke-virtual {p3, p6}, Landroid/app/NotificationChannel;->enableVibration(Z)V

    const/4 p2, 0x0

    .line 72
    invoke-virtual {p3, p2}, Landroid/app/NotificationChannel;->setBypassDnd(Z)V

    .line 73
    invoke-virtual {p3, p7}, Landroid/app/NotificationChannel;->setShowBadge(Z)V

    const/4 p2, 0x1

    .line 74
    invoke-virtual {p3, p2}, Landroid/app/NotificationChannel;->setLockscreenVisibility(I)V

    .line 76
    iget-object p2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    invoke-direct {p0, p2}, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->GetNotificationService(Landroid/content/Context;)Landroid/app/NotificationManager;

    move-result-object p2

    invoke-virtual {p2, p3}, Landroid/app/NotificationManager;->createNotificationChannel(Landroid/app/NotificationChannel;)V

    const-string p2, "BHVRNotifications"

    .line 77
    new-instance p3, Ljava/lang/StringBuilder;

    invoke-direct {p3}, Ljava/lang/StringBuilder;-><init>()V

    const-string p4, "Created notification channel "

    invoke-virtual {p3, p4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p2, p1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    return-void
.end method

.method public GetActivity()Landroid/app/Activity;
    .registers 2

    .line 49
    iget-object v0, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    return-object v0
.end method

.method public GetContext()Landroid/content/Context;
    .registers 2

    .line 45
    iget-object v0, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    return-object v0
.end method

.method public SendNotification(Landroid/content/Context;Landroid/content/Intent;)V
    .registers 19

    move-object/from16 v0, p1

    move-object/from16 v1, p2

    const-string v2, "BHVRNotifications"

    const-string v3, "Send the push not!"

    .line 140
    invoke-static {v2, v3}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    const-string v2, "id"

    const/4 v3, -0x1

    .line 141
    invoke-virtual {v1, v2, v3}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v2

    const-string v3, "channelID"

    .line 143
    invoke-virtual {v1, v3}, Landroid/content/Intent;->getStringExtra(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    const-string v4, "textTitle"

    .line 144
    invoke-virtual {v1, v4}, Landroid/content/Intent;->getStringExtra(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v4

    const-string v5, "textContent"

    .line 145
    invoke-virtual {v1, v5}, Landroid/content/Intent;->getStringExtra(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v5

    const-string v6, "fireTime"

    const-wide/16 v7, -0x1

    .line 147
    invoke-virtual {v1, v6, v7, v8}, Landroid/content/Intent;->getLongExtra(Ljava/lang/String;J)J

    move-result-wide v6

    const-string v8, "usesChronometer"

    const/4 v9, 0x0

    .line 148
    invoke-virtual {v1, v8, v9}, Landroid/content/Intent;->getBooleanExtra(Ljava/lang/String;Z)Z

    move-result v8

    const-string v10, "color"

    .line 149
    invoke-virtual {v1, v10, v9}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v10

    const-string v11, "number"

    .line 150
    invoke-virtual {v1, v11, v9}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v11

    const-string v12, "style"

    .line 151
    invoke-virtual {v1, v12, v9}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v12

    const-string v13, "autoCancel"

    const/4 v14, 0x1

    .line 152
    invoke-virtual {v1, v13, v14}, Landroid/content/Intent;->getBooleanExtra(Ljava/lang/String;Z)Z

    move-result v13

    const-string v15, "BHVRNotifications"

    .line 154
    new-instance v9, Ljava/lang/StringBuilder;

    invoke-direct {v9}, Ljava/lang/StringBuilder;-><init>()V

    const-string v14, "Get context "

    invoke-virtual {v9, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    if-eqz v0, :cond_5f

    invoke-virtual/range {p1 .. p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v14

    goto :goto_61

    :cond_5f
    const-string v14, "NULL"

    :goto_61
    invoke-virtual {v9, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    invoke-static {v15, v9}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 155
    invoke-virtual/range {p1 .. p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v9

    const-string v14, "redirectIntent"

    .line 157
    invoke-virtual {v1, v14}, Landroid/content/Intent;->getParcelableExtra(Ljava/lang/String;)Landroid/os/Parcelable;

    move-result-object v1

    check-cast v1, Landroid/app/PendingIntent;

    .line 161
    sget v14, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v15, 0x1a

    if-ge v14, v15, :cond_84

    .line 162
    new-instance v3, Landroid/app/Notification$Builder;

    invoke-direct {v3, v0}, Landroid/app/Notification$Builder;-><init>(Landroid/content/Context;)V

    move-object v14, v3

    goto :goto_89

    .line 164
    :cond_84
    new-instance v14, Landroid/app/Notification$Builder;

    invoke-direct {v14, v0, v3}, Landroid/app/Notification$Builder;-><init>(Landroid/content/Context;Ljava/lang/String;)V

    .line 167
    :goto_89
    invoke-virtual {v14, v1}, Landroid/app/Notification$Builder;->setContentIntent(Landroid/app/PendingIntent;)Landroid/app/Notification$Builder;

    move-result-object v1

    .line 168
    invoke-virtual {v1, v13}, Landroid/app/Notification$Builder;->setAutoCancel(Z)Landroid/app/Notification$Builder;

    move-result-object v1

    .line 169
    invoke-virtual {v1, v4}, Landroid/app/Notification$Builder;->setContentTitle(Ljava/lang/CharSequence;)Landroid/app/Notification$Builder;

    move-result-object v1

    .line 170
    invoke-virtual {v1, v5}, Landroid/app/Notification$Builder;->setContentText(Ljava/lang/CharSequence;)Landroid/app/Notification$Builder;

    move-result-object v1

    const-string v3, "status_bar_icon_small"

    const-string v4, "drawable"

    .line 171
    invoke-virtual/range {p1 .. p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v13

    invoke-virtual {v9, v3, v4, v13}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result v3

    invoke-virtual {v1, v3}, Landroid/app/Notification$Builder;->setSmallIcon(I)Landroid/app/Notification$Builder;

    move-result-object v1

    const-string v3, "app_icon"

    const-string v4, "drawable"

    .line 172
    invoke-virtual/range {p1 .. p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v13

    invoke-virtual {v9, v3, v4, v13}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result v3

    invoke-static {v9, v3}, Landroid/graphics/BitmapFactory;->decodeResource(Landroid/content/res/Resources;I)Landroid/graphics/Bitmap;

    move-result-object v3

    invoke-virtual {v1, v3}, Landroid/app/Notification$Builder;->setLargeIcon(Landroid/graphics/Bitmap;)Landroid/app/Notification$Builder;

    .line 174
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x15

    if-lt v1, v3, :cond_cf

    if-ltz v10, :cond_cf

    .line 177
    invoke-virtual {v14, v10}, Landroid/app/Notification$Builder;->setColor(I)Landroid/app/Notification$Builder;

    .line 178
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    if-lt v1, v15, :cond_cf

    const/4 v1, 0x1

    .line 179
    invoke-virtual {v14, v1}, Landroid/app/Notification$Builder;->setColorized(Z)Landroid/app/Notification$Builder;

    .line 183
    :cond_cf
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v4, 0x16

    if-lt v1, v4, :cond_db

    .line 185
    invoke-virtual {v14, v6, v7}, Landroid/app/Notification$Builder;->setWhen(J)Landroid/app/Notification$Builder;

    .line 186
    invoke-virtual {v14, v8}, Landroid/app/Notification$Builder;->setUsesChronometer(Z)Landroid/app/Notification$Builder;

    :cond_db
    if-ltz v11, :cond_e0

    .line 190
    invoke-virtual {v14, v11}, Landroid/app/Notification$Builder;->setNumber(I)Landroid/app/Notification$Builder;

    :cond_e0
    const/4 v1, 0x2

    if-ne v12, v1, :cond_ef

    .line 193
    new-instance v1, Landroid/app/Notification$BigTextStyle;

    invoke-direct {v1}, Landroid/app/Notification$BigTextStyle;-><init>()V

    invoke-virtual {v1, v5}, Landroid/app/Notification$BigTextStyle;->bigText(Ljava/lang/CharSequence;)Landroid/app/Notification$BigTextStyle;

    move-result-object v1

    invoke-virtual {v14, v1}, Landroid/app/Notification$Builder;->setStyle(Landroid/app/Notification$Style;)Landroid/app/Notification$Builder;

    .line 197
    :cond_ef
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    if-ge v1, v15, :cond_104

    const/4 v1, 0x7

    .line 199
    invoke-virtual {v14, v1}, Landroid/app/Notification$Builder;->setDefaults(I)Landroid/app/Notification$Builder;

    .line 200
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    if-lt v1, v3, :cond_ff

    const/4 v1, 0x1

    .line 201
    invoke-virtual {v14, v1}, Landroid/app/Notification$Builder;->setVisibility(I)Landroid/app/Notification$Builder;

    :cond_ff
    const/4 v1, 0x0

    .line 203
    invoke-virtual {v14, v1}, Landroid/app/Notification$Builder;->setPriority(I)Landroid/app/Notification$Builder;

    goto :goto_105

    :cond_104
    const/4 v1, 0x0

    .line 205
    :goto_105
    invoke-direct/range {p0 .. p1}, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->GetNotificationService(Landroid/content/Context;)Landroid/app/NotificationManager;

    move-result-object v3

    .line 206
    invoke-virtual {v14}, Landroid/app/Notification$Builder;->build()Landroid/app/Notification;

    move-result-object v4

    invoke-virtual {v3, v2, v4}, Landroid/app/NotificationManager;->notify(ILandroid/app/Notification;)V

    const-string v3, "com.bhvr.notifications"

    .line 209
    invoke-virtual {v0, v3, v1}, Landroid/content/Context;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v0

    const-string v1, "com.bhvr.notifications.ids"

    .line 210
    new-instance v3, Ljava/util/HashSet;

    invoke-direct {v3}, Ljava/util/HashSet;-><init>()V

    invoke-interface {v0, v1, v3}, Landroid/content/SharedPreferences;->getStringSet(Ljava/lang/String;Ljava/util/Set;)Ljava/util/Set;

    move-result-object v1

    .line 211
    invoke-static {v2}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object v2

    .line 212
    invoke-interface {v1, v2}, Ljava/util/Set;->contains(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_12e

    .line 213
    invoke-interface {v1, v2}, Ljava/util/Set;->remove(Ljava/lang/Object;)Z

    .line 215
    :cond_12e
    invoke-interface {v0}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v0

    const-string v2, "com.bhvr.notifications.ids"

    .line 216
    invoke-interface {v0, v2, v1}, Landroid/content/SharedPreferences$Editor;->putStringSet(Ljava/lang/String;Ljava/util/Set;)Landroid/content/SharedPreferences$Editor;

    .line 217
    invoke-interface {v0}, Landroid/content/SharedPreferences$Editor;->apply()V

    const-string v0, "BHVRNotifications"

    const-string v1, "Notification was built and sent!"

    .line 219
    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    return-void
.end method

.method public SetNotification(ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/content/Intent;
    .registers 11

    const-string v0, "BHVRNotifications"

    .line 83
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "SetNotification "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v2, " : "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 85
    invoke-static {p3}, Ljava/lang/Long;->parseLong(Ljava/lang/String;)J

    move-result-wide v0

    .line 86
    new-instance p3, Landroid/content/Intent;

    iget-object v2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    const-class v3, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;

    invoke-direct {p3, v2, v3}, Landroid/content/Intent;-><init>(Landroid/content/Context;Ljava/lang/Class;)V

    const-string v2, "id"

    .line 87
    invoke-virtual {p3, v2, p1}, Landroid/content/Intent;->putExtra(Ljava/lang/String;I)Landroid/content/Intent;

    const-string v2, "channelID"

    .line 88
    invoke-virtual {p3, v2, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/lang/String;)Landroid/content/Intent;

    const-string p2, "textTitle"

    .line 89
    invoke-virtual {p3, p2, p4}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/lang/String;)Landroid/content/Intent;

    const-string p2, "textContent"

    .line 90
    invoke-virtual {p3, p2, p5}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/lang/String;)Landroid/content/Intent;

    const-string p2, "autoCancel"

    const/4 p4, 0x1

    .line 91
    invoke-virtual {p3, p2, p4}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Z)Landroid/content/Intent;

    .line 94
    iget-object p2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    new-instance p4, Landroid/content/Intent;

    iget-object p5, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    iget-object v2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v2

    invoke-direct {p4, p5, v2}, Landroid/content/Intent;-><init>(Landroid/content/Context;Ljava/lang/Class;)V

    const/4 p5, 0x0

    invoke-static {p2, p1, p4, p5}, Landroid/app/PendingIntent;->getActivity(Landroid/content/Context;ILandroid/content/Intent;I)Landroid/app/PendingIntent;

    move-result-object p2

    const-string p4, "redirectIntent"

    .line 95
    invoke-virtual {p3, p4, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Landroid/os/Parcelable;)Landroid/content/Intent;

    .line 99
    sget p2, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 p4, 0x17

    if-lt p2, p4, :cond_6f

    .line 101
    iget-object p2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    const-class v2, Landroid/app/AlarmManager;

    invoke-virtual {p2, v2}, Landroid/app/Activity;->getSystemService(Ljava/lang/Class;)Ljava/lang/Object;

    move-result-object p2

    check-cast p2, Landroid/app/AlarmManager;

    goto :goto_79

    .line 105
    :cond_6f
    iget-object p2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    const-string v2, "alarm"

    invoke-virtual {p2, v2}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p2

    check-cast p2, Landroid/app/AlarmManager;

    .line 109
    :goto_79
    iget-object v2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_context:Landroid/content/Context;

    const-string v3, "com.bhvr.notifications"

    invoke-virtual {v2, v3, p5}, Landroid/content/Context;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v2

    const-string v3, "com.bhvr.notifications.ids"

    .line 110
    new-instance v4, Ljava/util/HashSet;

    invoke-direct {v4}, Ljava/util/HashSet;-><init>()V

    invoke-interface {v2, v3, v4}, Landroid/content/SharedPreferences;->getStringSet(Ljava/lang/String;Ljava/util/Set;)Ljava/util/Set;

    move-result-object v3

    .line 111
    invoke-static {p1}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object v4

    invoke-interface {v3, v4}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 112
    invoke-interface {v2}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v2

    const-string v4, "com.bhvr.notifications.ids"

    .line 113
    invoke-interface {v2, v4, v3}, Landroid/content/SharedPreferences$Editor;->putStringSet(Ljava/lang/String;Ljava/util/Set;)Landroid/content/SharedPreferences$Editor;

    .line 114
    invoke-interface {v2}, Landroid/content/SharedPreferences$Editor;->apply()V

    .line 117
    iget-object v2, p0, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->_activity:Landroid/app/Activity;

    const/high16 v3, 0x8000000

    invoke-static {v2, p1, p3, v3}, Landroid/app/PendingIntent;->getBroadcast(Landroid/content/Context;ILandroid/content/Intent;I)Landroid/app/PendingIntent;

    move-result-object p1

    .line 118
    invoke-static {}, Ljava/lang/System;->currentTimeMillis()J

    move-result-wide v2

    add-long/2addr v2, v0

    .line 119
    sget v4, Landroid/os/Build$VERSION;->SDK_INT:I

    if-lt v4, p4, :cond_b4

    .line 121
    invoke-virtual {p2, p5, v2, v3, p1}, Landroid/app/AlarmManager;->setExactAndAllowWhileIdle(IJLandroid/app/PendingIntent;)V

    goto :goto_b7

    .line 125
    :cond_b4
    invoke-virtual {p2, p5, v2, v3, p1}, Landroid/app/AlarmManager;->set(IJLandroid/app/PendingIntent;)V

    :goto_b7
    const-string p1, "BHVRNotifications"

    .line 127
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    const-string p4, "Notification will be sent in "

    invoke-virtual {p2, p4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2, v0, v1}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-static {p1, p2}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    return-object p3
.end method

.method public onReceive(Landroid/content/Context;Landroid/content/Intent;)V
    .registers 5

    const-string v0, "BHVRNotifications"

    const-string v1, "onReceive notification!"

    .line 134
    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 135
    invoke-virtual {p0, p1, p2}, Lcom/bhvr/nativenotifications/AndroidNativeNotifications;->SendNotification(Landroid/content/Context;Landroid/content/Intent;)V

    return-void
.end method
