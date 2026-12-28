###### Class com.deltadna.android.sdk.notifications.NotificationListenerService (com.deltadna.android.sdk.notifications.NotificationListenerService)
.class public Lcom/deltadna/android/sdk/notifications/NotificationListenerService;
.super Lcom/google/firebase/messaging/FirebaseMessagingService;
.source "NotificationListenerService.java"


# static fields
.field protected static final NOTIFICATION_TAG:Ljava/lang/String; = "com.deltadna.android.sdk.notifications"

.field protected static final RECEIVER_FILTER:Landroid/content/IntentFilter;

.field private static final TAG:Ljava/lang/String;


# instance fields
.field protected factory:Lcom/deltadna/android/sdk/notifications/NotificationFactory;

.field protected manager:Landroid/app/NotificationManager;

.field protected metaData:Landroid/os/Bundle;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 64
    new-instance v0, Landroid/content/IntentFilter;

    invoke-direct {v0}, Landroid/content/IntentFilter;-><init>()V

    sput-object v0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->RECEIVER_FILTER:Landroid/content/IntentFilter;

    .line 66
    sget-object v0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->RECEIVER_FILTER:Landroid/content/IntentFilter;

    const-string v1, "com.deltadna.android.sdk.notifications.NOTIFICATION_OPENED"

    invoke-virtual {v0, v1}, Landroid/content/IntentFilter;->addAction(Ljava/lang/String;)V

    .line 67
    sget-object v0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->RECEIVER_FILTER:Landroid/content/IntentFilter;

    const-string v1, "com.deltadna.android.sdk.notifications.NOTIFICATION_DISMISSED"

    invoke-virtual {v0, v1}, Landroid/content/IntentFilter;->addAction(Ljava/lang/String;)V

    .line 70
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;

    .line 72
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 60
    invoke-direct {p0}, Lcom/google/firebase/messaging/FirebaseMessagingService;-><init>()V

    return-void
.end method


# virtual methods
.method protected createFactory(Landroid/content/Context;)Lcom/deltadna/android/sdk/notifications/NotificationFactory;
    .registers 3

    .line 144
    new-instance v0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;

    invoke-direct {v0, p1}, Lcom/deltadna/android/sdk/notifications/NotificationFactory;-><init>(Landroid/content/Context;)V

    return-object v0
.end method

.method protected notify(JLandroid/app/Notification;)V
    .registers 6

    .line 154
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->manager:Landroid/app/NotificationManager;

    const-string v1, "com.deltadna.android.sdk.notifications"

    long-to-int p1, p1

    invoke-virtual {v0, v1, p1, p3}, Landroid/app/NotificationManager;->notify(Ljava/lang/String;ILandroid/app/Notification;)V

    return-void
.end method

.method public onCreate()V
    .registers 2

    .line 80
    invoke-super {p0}, Lcom/google/firebase/messaging/FirebaseMessagingService;->onCreate()V

    .line 82
    invoke-static {p0}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v0

    iput-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->metaData:Landroid/os/Bundle;

    const-string v0, "notification"

    .line 83
    invoke-virtual {p0, v0}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/app/NotificationManager;

    iput-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->manager:Landroid/app/NotificationManager;

    .line 85
    invoke-virtual {p0, p0}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->createFactory(Landroid/content/Context;)Lcom/deltadna/android/sdk/notifications/NotificationFactory;

    move-result-object v0

    iput-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->factory:Lcom/deltadna/android/sdk/notifications/NotificationFactory;

    return-void
.end method

.method public onMessageReceived(Lcom/google/firebase/messaging/RemoteMessage;)V
    .registers 9

    .line 90
    invoke-virtual {p1}, Lcom/google/firebase/messaging/RemoteMessage;->getFrom()Ljava/lang/String;

    move-result-object v0

    .line 91
    invoke-virtual {p1}, Lcom/google/firebase/messaging/RemoteMessage;->getData()Ljava/util/Map;

    move-result-object v1

    .line 93
    sget-object v2, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->TAG:Ljava/lang/String;

    sget-object v3, Ljava/util/Locale;->US:Ljava/util/Locale;

    const-string v4, "Received message %s from %s"

    const/4 v5, 0x2

    new-array v5, v5, [Ljava/lang/Object;

    const/4 v6, 0x0

    aput-object v1, v5, v6

    const/4 v6, 0x1

    aput-object v0, v5, v6

    invoke-static {v3, v4, v5}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    if-nez v0, :cond_29

    .line 100
    sget-object p1, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->TAG:Ljava/lang/String;

    const-string v0, "Message sender is unknown"

    invoke-static {p1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto/16 :goto_b8

    .line 101
    :cond_29
    iget-object v2, p0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->metaData:Landroid/os/Bundle;

    const-string v3, "ddna_sender_id"

    invoke-virtual {v2, v3}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result v2

    invoke-virtual {p0, v2}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->getString(I)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v2}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_43

    .line 102
    sget-object p1, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->TAG:Ljava/lang/String;

    const-string v0, "Not handling message due to sender ID mismatch"

    invoke-static {p1, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_b8

    :cond_43
    if-eqz v1, :cond_b1

    .line 103
    invoke-interface {v1}, Ljava/util/Map;->isEmpty()Z

    move-result v0

    if-eqz v0, :cond_4c

    goto :goto_b1

    .line 106
    :cond_4c
    new-instance v0, Lcom/deltadna/android/sdk/notifications/PushMessage;

    .line 108
    invoke-virtual {p1}, Lcom/google/firebase/messaging/RemoteMessage;->getFrom()Ljava/lang/String;

    move-result-object v1

    .line 109
    invoke-virtual {p1}, Lcom/google/firebase/messaging/RemoteMessage;->getData()Ljava/util/Map;

    move-result-object p1

    invoke-direct {v0, p0, v1, p1}, Lcom/deltadna/android/sdk/notifications/PushMessage;-><init>(Landroid/content/Context;Ljava/lang/String;Ljava/util/Map;)V

    .line 110
    new-instance p1, Landroid/content/Intent;

    const-string v1, "com.deltadna.android.sdk.notifications.MESSAGE_RECEIVED"

    invoke-direct {p1, v1}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    .line 113
    invoke-virtual {p0}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->getPackageName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p1, v1}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object p1

    const-string v1, "push_message"

    .line 114
    invoke-virtual {p1, v1, v0}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/io/Serializable;)Landroid/content/Intent;

    move-result-object p1

    .line 110
    invoke-static {p0, p1}, Lcom/deltadna/android/sdk/notifications/Utils;->wrapWithReceiver(Landroid/content/Context;Landroid/content/Intent;)Landroid/content/Intent;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->sendBroadcast(Landroid/content/Intent;)V

    .line 116
    iget-wide v1, v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->id:J

    long-to-int p1, v1

    .line 117
    new-instance v1, Lcom/deltadna/android/sdk/notifications/NotificationInfo;

    invoke-direct {v1, p1, v0}, Lcom/deltadna/android/sdk/notifications/NotificationInfo;-><init>(ILcom/deltadna/android/sdk/notifications/PushMessage;)V

    .line 119
    iget-object v2, p0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->factory:Lcom/deltadna/android/sdk/notifications/NotificationFactory;

    iget-object v3, p0, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->factory:Lcom/deltadna/android/sdk/notifications/NotificationFactory;

    new-instance v4, Landroid/support/v4/app/NotificationCompat$Builder;

    invoke-direct {v4, p0}, Landroid/support/v4/app/NotificationCompat$Builder;-><init>(Landroid/content/Context;)V

    .line 120
    invoke-virtual {v3, v4, v0}, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->configure(Landroid/support/v4/app/NotificationCompat$Builder;Lcom/deltadna/android/sdk/notifications/PushMessage;)Landroid/support/v4/app/NotificationCompat$Builder;

    move-result-object v0

    .line 119
    invoke-virtual {v2, v0, v1}, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->create(Landroid/support/v4/app/NotificationCompat$Builder;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)Landroid/app/Notification;

    move-result-object v0

    if-eqz v0, :cond_b8

    int-to-long v2, p1

    .line 125
    invoke-virtual {p0, v2, v3, v0}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->notify(JLandroid/app/Notification;)V

    .line 126
    new-instance p1, Landroid/content/Intent;

    const-string v0, "com.deltadna.android.sdk.notifications.NOTIFICATION_POSTED"

    invoke-direct {p1, v0}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    .line 129
    invoke-virtual {p0}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->getPackageName()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v0}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object p1

    const-string v0, "notification_info"

    .line 130
    invoke-virtual {p1, v0, v1}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/io/Serializable;)Landroid/content/Intent;

    move-result-object p1

    .line 126
    invoke-static {p0, p1}, Lcom/deltadna/android/sdk/notifications/Utils;->wrapWithReceiver(Landroid/content/Context;Landroid/content/Intent;)Landroid/content/Intent;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->sendBroadcast(Landroid/content/Intent;)V

    goto :goto_b8

    .line 104
    :cond_b1
    :goto_b1
    sget-object p1, Lcom/deltadna/android/sdk/notifications/NotificationListenerService;->TAG:Ljava/lang/String;

    const-string v0, "Message data is null or empty"

    invoke-static {p1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    :cond_b8
    :goto_b8
    return-void
.end method
