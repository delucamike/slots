###### Class com.deltadna.android.sdk.notifications.EventReceiver (com.deltadna.android.sdk.notifications.EventReceiver)
.class public abstract Lcom/deltadna/android/sdk/notifications/EventReceiver;
.super Landroid/content/BroadcastReceiver;
.source "EventReceiver.java"


# static fields
.field private static final TAG:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 55
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/EventReceiver;

    .line 57
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 53
    invoke-direct {p0}, Landroid/content/BroadcastReceiver;-><init>()V

    return-void
.end method


# virtual methods
.method protected onMessageReceived(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/PushMessage;)V
    .registers 3

    return-void
.end method

.method protected onNotificationDismissed(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)V
    .registers 3

    return-void
.end method

.method protected onNotificationOpened(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)V
    .registers 3

    return-void
.end method

.method protected onNotificationPosted(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)V
    .registers 3

    return-void
.end method

.method public final onReceive(Landroid/content/Context;Landroid/content/Intent;)V
    .registers 7

    if-eqz p2, :cond_ee

    .line 61
    invoke-virtual {p2}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_ee

    const-string v0, "notification_info"

    .line 63
    invoke-virtual {p2, v0}, Landroid/content/Intent;->hasExtra(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_17

    const-string v0, "notification_info"

    .line 64
    invoke-virtual {p2, v0}, Landroid/content/Intent;->getSerializableExtra(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object v0

    goto :goto_18

    :cond_17
    const/4 v0, 0x0

    :goto_18
    check-cast v0, Lcom/deltadna/android/sdk/notifications/NotificationInfo;

    .line 67
    invoke-virtual {p2}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object v1

    const/4 v2, -0x1

    invoke-virtual {v1}, Ljava/lang/String;->hashCode()I

    move-result v3

    sparse-switch v3, :sswitch_data_f0

    goto :goto_62

    :sswitch_27
    const-string v3, "com.deltadna.android.sdk.notifications.NOTIFICATION_DISMISSED"

    invoke-virtual {v1, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_62

    const/4 v2, 0x5

    goto :goto_62

    :sswitch_31
    const-string v3, "com.deltadna.android.sdk.notifications.REGISTRATION_FAILED"

    invoke-virtual {v1, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_62

    const/4 v2, 0x1

    goto :goto_62

    :sswitch_3b
    const-string v3, "com.deltadna.android.sdk.notifications.REGISTERED"

    invoke-virtual {v1, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_62

    const/4 v2, 0x0

    goto :goto_62

    :sswitch_45
    const-string v3, "com.deltadna.android.sdk.notifications.MESSAGE_RECEIVED"

    invoke-virtual {v1, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_62

    const/4 v2, 0x2

    goto :goto_62

    :sswitch_4f
    const-string v3, "com.deltadna.android.sdk.notifications.NOTIFICATION_POSTED"

    invoke-virtual {v1, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_62

    const/4 v2, 0x3

    goto :goto_62

    :sswitch_59
    const-string v3, "com.deltadna.android.sdk.notifications.NOTIFICATION_OPENED"

    invoke-virtual {v1, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_62

    const/4 v2, 0x4

    :cond_62
    :goto_62
    packed-switch v2, :pswitch_data_10a

    .line 123
    sget-object p1, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Unknown action: "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto/16 :goto_ee

    :pswitch_81
    if-nez v0, :cond_8b

    .line 116
    sget-object p1, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    const-string p2, "Failed to find or deserialise notification info"

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_ee

    .line 118
    :cond_8b
    invoke-virtual {p0, p1, v0}, Lcom/deltadna/android/sdk/notifications/EventReceiver;->onNotificationDismissed(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)V

    goto :goto_ee

    :pswitch_8f
    if-nez v0, :cond_99

    .line 108
    sget-object p1, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    const-string p2, "Failed to find or deserialise notification info"

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_ee

    .line 110
    :cond_99
    invoke-virtual {p0, p1, v0}, Lcom/deltadna/android/sdk/notifications/EventReceiver;->onNotificationOpened(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)V

    goto :goto_ee

    :pswitch_9d
    if-nez v0, :cond_a7

    .line 100
    sget-object p1, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    const-string p2, "Failed to find or deserialise notification info"

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_ee

    .line 102
    :cond_a7
    invoke-virtual {p0, p1, v0}, Lcom/deltadna/android/sdk/notifications/EventReceiver;->onNotificationPosted(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/NotificationInfo;)V

    goto :goto_ee

    :pswitch_ab
    const-string v0, "push_message"

    .line 90
    invoke-virtual {p2, v0}, Landroid/content/Intent;->getSerializableExtra(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object p2

    check-cast p2, Lcom/deltadna/android/sdk/notifications/PushMessage;

    if-nez p2, :cond_bd

    .line 92
    sget-object p1, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    const-string p2, "Failed to find or deserialise push message"

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_ee

    .line 94
    :cond_bd
    invoke-virtual {p0, p1, p2}, Lcom/deltadna/android/sdk/notifications/EventReceiver;->onMessageReceived(Landroid/content/Context;Lcom/deltadna/android/sdk/notifications/PushMessage;)V

    goto :goto_ee

    :pswitch_c1
    const-string v0, "registration_failure_reason"

    .line 79
    invoke-virtual {p2, v0}, Landroid/content/Intent;->getSerializableExtra(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object p2

    check-cast p2, Ljava/lang/Throwable;

    if-nez p2, :cond_d3

    .line 82
    sget-object p1, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    const-string p2, "Failed to deserialise registration failure reason"

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_ee

    .line 84
    :cond_d3
    invoke-virtual {p0, p1, p2}, Lcom/deltadna/android/sdk/notifications/EventReceiver;->onRegistrationFailed(Landroid/content/Context;Ljava/lang/Throwable;)V

    goto :goto_ee

    :pswitch_d7
    const-string v0, "registration_token"

    .line 69
    invoke-virtual {p2, v0}, Landroid/content/Intent;->getStringExtra(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p2

    .line 71
    invoke-static {p2}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-eqz v0, :cond_eb

    .line 72
    sget-object p1, Lcom/deltadna/android/sdk/notifications/EventReceiver;->TAG:Ljava/lang/String;

    const-string p2, "Registration token is null or empty"

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_ee

    .line 74
    :cond_eb
    invoke-virtual {p0, p1, p2}, Lcom/deltadna/android/sdk/notifications/EventReceiver;->onRegistered(Landroid/content/Context;Ljava/lang/String;)V

    :cond_ee
    :goto_ee
    return-void

    nop

    :sswitch_data_f0
    .sparse-switch
        -0x2e584efe -> :sswitch_59
        -0x2cab1a28 -> :sswitch_4f
        -0x20f2456c -> :sswitch_45
        0x6dc4321d -> :sswitch_3b
        0x702a5948 -> :sswitch_31
        0x76796d50 -> :sswitch_27
    .end sparse-switch

    :pswitch_data_10a
    .packed-switch 0x0
        :pswitch_d7
        :pswitch_c1
        :pswitch_ab
        :pswitch_9d
        :pswitch_8f
        :pswitch_81
    .end packed-switch
.end method

.method protected onRegistered(Landroid/content/Context;Ljava/lang/String;)V
    .registers 3

    return-void
.end method

.method protected onRegistrationFailed(Landroid/content/Context;Ljava/lang/Throwable;)V
    .registers 3

    return-void
.end method
