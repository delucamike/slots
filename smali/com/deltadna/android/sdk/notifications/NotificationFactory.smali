###### Class com.deltadna.android.sdk.notifications.NotificationFactory (com.deltadna.android.sdk.notifications.NotificationFactory)
.class public Lcom/deltadna/android/sdk/notifications/NotificationFactory;
.super Ljava/lang/Object;
.source "NotificationFactory.java"


# static fields
.field public static final DEFAULT_CHANNEL:Ljava/lang/String; = "com.deltadna.default"

.field private static final TAG:Ljava/lang/String;


# instance fields
.field protected final context:Landroid/content/Context;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 57
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/NotificationFactory;

    .line 59
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 61
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 62
    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    return-void
.end method


# virtual methods
.method public configure(Landroid/support/v4/app/NotificationCompat$Builder;Lcom/deltadna/android/sdk/notifications/PushMessage;)Landroid/support/v4/app/NotificationCompat$Builder;
    .registers 5

    .line 78
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x1a

    if-lt v0, v1, :cond_11

    .line 79
    invoke-virtual {p0}, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->getChannel()Landroid/app/NotificationChannel;

    move-result-object v0

    invoke-virtual {v0}, Landroid/app/NotificationChannel;->getId()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v0}, Landroid/support/v4/app/NotificationCompat$Builder;->setChannelId(Ljava/lang/String;)Landroid/support/v4/app/NotificationCompat$Builder;

    .line 82
    :cond_11
    iget v0, p2, Lcom/deltadna/android/sdk/notifications/PushMessage;->icon:I

    .line 83
    invoke-virtual {p1, v0}, Landroid/support/v4/app/NotificationCompat$Builder;->setSmallIcon(I)Landroid/support/v4/app/NotificationCompat$Builder;

    move-result-object p1

    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    .line 84
    invoke-virtual {v0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    iget v1, p2, Lcom/deltadna/android/sdk/notifications/PushMessage;->largeIcon:I

    invoke-static {v0, v1}, Landroid/graphics/BitmapFactory;->decodeResource(Landroid/content/res/Resources;I)Landroid/graphics/Bitmap;

    move-result-object v0

    invoke-virtual {p1, v0}, Landroid/support/v4/app/NotificationCompat$Builder;->setLargeIcon(Landroid/graphics/Bitmap;)Landroid/support/v4/app/NotificationCompat$Builder;

    move-result-object p1

    iget-object v0, p2, Lcom/deltadna/android/sdk/notifications/PushMessage;->title:Ljava/lang/String;

    .line 85
    invoke-virtual {p1, v0}, Landroid/support/v4/app/NotificationCompat$Builder;->setContentTitle(Ljava/lang/CharSequence;)Landroid/support/v4/app/NotificationCompat$Builder;

    move-result-object p1

    iget-object p2, p2, Lcom/deltadna/android/sdk/notifications/PushMessage;->message:Ljava/lang/String;

    .line 86
    invoke-virtual {p1, p2}, Landroid/support/v4/app/NotificationCompat$Builder;->setContentText(Ljava/lang/CharSequence;)Landroid/support/v4/app/NotificationCompat$Builder;

    move-result-object p1

    const/4 p2, 0x1

    .line 87
    invoke-virtual {p1, p2}, Landroid/support/v4/app/NotificationCompat$Builder;->setAutoCancel(Z)Landroid/support/v4/app/NotificationCompat$Builder;

    move-result-object p1

    return-object p1
.end method

.method public create(Landroid/support/v4/app/NotificationCompat$Builder;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)Landroid/app/Notification;
    .registers 9
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .line 117
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    new-instance v1, Landroid/content/Intent;

    const-string v2, "com.deltadna.android.sdk.notifications.internal.NOTIFICATION_OPENED"

    invoke-direct {v1, v2}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    iget-object v2, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    .line 121
    invoke-virtual {v2}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v1

    iget-object v2, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    const-class v3, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;

    .line 122
    invoke-virtual {v1, v2, v3}, Landroid/content/Intent;->setClass(Landroid/content/Context;Ljava/lang/Class;)Landroid/content/Intent;

    move-result-object v1

    const-string v2, "notification_info"

    .line 123
    invoke-virtual {v1, v2, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/io/Serializable;)Landroid/content/Intent;

    move-result-object v1

    const/high16 v2, 0x8000000

    const/4 v3, 0x0

    .line 117
    invoke-static {v0, v3, v1, v2}, Landroid/app/PendingIntent;->getBroadcast(Landroid/content/Context;ILandroid/content/Intent;I)Landroid/app/PendingIntent;

    move-result-object v0

    invoke-virtual {p1, v0}, Landroid/support/v4/app/NotificationCompat$Builder;->setContentIntent(Landroid/app/PendingIntent;)Landroid/support/v4/app/NotificationCompat$Builder;

    .line 125
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    new-instance v1, Landroid/content/Intent;

    const-string v4, "com.deltadna.android.sdk.notifications.internal.NOTIFICATION_DISMISSED"

    invoke-direct {v1, v4}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    iget-object v4, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    .line 129
    invoke-virtual {v4}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v1, v4}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v1

    iget-object v4, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    const-class v5, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;

    .line 130
    invoke-virtual {v1, v4, v5}, Landroid/content/Intent;->setClass(Landroid/content/Context;Ljava/lang/Class;)Landroid/content/Intent;

    move-result-object v1

    const-string v4, "notification_info"

    .line 131
    invoke-virtual {v1, v4, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/io/Serializable;)Landroid/content/Intent;

    move-result-object p2

    .line 125
    invoke-static {v0, v3, p2, v2}, Landroid/app/PendingIntent;->getBroadcast(Landroid/content/Context;ILandroid/content/Intent;I)Landroid/app/PendingIntent;

    move-result-object p2

    invoke-virtual {p1, p2}, Landroid/support/v4/app/NotificationCompat$Builder;->setDeleteIntent(Landroid/app/PendingIntent;)Landroid/support/v4/app/NotificationCompat$Builder;

    .line 134
    invoke-virtual {p1}, Landroid/support/v4/app/NotificationCompat$Builder;->build()Landroid/app/Notification;

    move-result-object p1

    return-object p1
.end method

.method protected getChannel()Landroid/app/NotificationChannel;
    .registers 5
    .annotation build Landroid/annotation/TargetApi;
        value = 0x1a
    .end annotation

    .line 147
    new-instance v0, Landroid/app/NotificationChannel;

    const-string v1, "com.deltadna.default"

    iget-object v2, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    sget v3, Lcom/deltadna/android/sdk/notifications/R$string;->ddna_notification_channel_name:I

    .line 149
    invoke-virtual {v2, v3}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object v2

    const/4 v3, 0x3

    invoke-direct {v0, v1, v2, v3}, Landroid/app/NotificationChannel;-><init>(Ljava/lang/String;Ljava/lang/CharSequence;I)V

    .line 152
    iget-object v1, p0, Lcom/deltadna/android/sdk/notifications/NotificationFactory;->context:Landroid/content/Context;

    const-string v2, "notification"

    invoke-virtual {v1, v2}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/app/NotificationManager;

    .line 154
    invoke-virtual {v1, v0}, Landroid/app/NotificationManager;->createNotificationChannel(Landroid/app/NotificationChannel;)V

    return-object v0
.end method
