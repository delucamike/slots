###### Class com.deltadna.android.sdk.notifications.NotificationInteractionReceiver (com.deltadna.android.sdk.notifications.NotificationInteractionReceiver)
.class public final Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;
.super Landroid/content/BroadcastReceiver;
.source "NotificationInteractionReceiver.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;
    }
.end annotation


# static fields
.field private static final DELAY:S = 0x1388s

.field private static final TAG:Ljava/lang/String;


# instance fields
.field private final notifier:Landroid/os/Handler;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 35
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;

    .line 37
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>()V
    .registers 3

    .line 33
    invoke-direct {p0}, Landroid/content/BroadcastReceiver;-><init>()V

    .line 40
    new-instance v0, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->myLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-direct {v0, v1}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->notifier:Landroid/os/Handler;

    return-void
.end method

.method static synthetic access$000()Ljava/lang/String;
    .registers 1

    .line 33
    sget-object v0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    return-object v0
.end method


# virtual methods
.method public onReceive(Landroid/content/Context;Landroid/content/Intent;)V
    .registers 10

    .line 44
    sget-object v0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Received "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 46
    invoke-virtual {p2}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_e1

    .line 48
    new-instance v1, Landroid/content/Intent;

    invoke-direct {v1}, Landroid/content/Intent;-><init>()V

    const/4 v2, -0x1

    .line 50
    invoke-virtual {v0}, Ljava/lang/String;->hashCode()I

    move-result v3

    const v4, -0x5b7f7435

    const/4 v5, 0x1

    if-eq v3, v4, :cond_3c

    const v4, 0x5c629c67

    if-eq v3, v4, :cond_32

    goto :goto_45

    :cond_32
    const-string v3, "com.deltadna.android.sdk.notifications.internal.NOTIFICATION_OPENED"

    invoke-virtual {v0, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_45

    const/4 v2, 0x0

    goto :goto_45

    :cond_3c
    const-string v3, "com.deltadna.android.sdk.notifications.internal.NOTIFICATION_DISMISSED"

    invoke-virtual {v0, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_45

    const/4 v2, 0x1

    :cond_45
    :goto_45
    packed-switch v2, :pswitch_data_ea

    .line 106
    sget-object p1, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Ignoring "

    invoke-virtual {p2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-static {p1, p2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    return-void

    :pswitch_5f
    const-string p2, "com.deltadna.android.sdk.notifications.NOTIFICATION_DISMISSED"

    .line 101
    invoke-virtual {v1, p2}, Landroid/content/Intent;->setAction(Ljava/lang/String;)Landroid/content/Intent;

    .line 102
    sget-object p2, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    const-string v0, "Notification has been dismissed"

    invoke-static {p2, v0}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_d9

    :pswitch_6c
    const-string v0, "com.deltadna.android.sdk.notifications.NOTIFICATION_OPENED"

    .line 52
    invoke-virtual {v1, v0}, Landroid/content/Intent;->setAction(Ljava/lang/String;)Landroid/content/Intent;

    .line 54
    invoke-static {p1}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v0

    const-string v2, "ddna_start_launch_intent"

    invoke-virtual {v0, v2}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_84

    .line 55
    sget-object v0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    const-string v2, "Use of ddna_start_launch_intent in the manifest has been deprecated"

    invoke-static {v0, v2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 59
    :cond_84
    invoke-static {p1}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v0

    const-string v2, "ddna_start_launch_intent"

    invoke-virtual {v0, v2, v5}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;Z)Z

    move-result v0

    if-eqz v0, :cond_d9

    const-string v0, "notification_info"

    .line 64
    invoke-virtual {p2, v0}, Landroid/content/Intent;->getSerializableExtra(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object p2

    check-cast p2, Lcom/deltadna/android/sdk/notifications/NotificationInfo;

    if-nez p2, :cond_a2

    .line 66
    sget-object v0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    const-string v2, "Failed to find/deserialise notification info"

    invoke-static {v0, v2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_a7

    :cond_a2
    const-string v0, "notification_info"

    .line 69
    invoke-virtual {v1, v0, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/io/Serializable;)Landroid/content/Intent;

    .line 73
    :goto_a7
    invoke-virtual {p1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    .line 74
    invoke-virtual {p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v2}, Landroid/content/pm/PackageManager;->getLaunchIntentForPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v0

    if-eqz p2, :cond_cf

    .line 77
    new-instance v2, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;

    invoke-direct {v2, p0, v0}, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;-><init>(Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;Landroid/content/Intent;)V

    .line 78
    invoke-virtual {p1}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object v3

    check-cast v3, Landroid/app/Application;

    .line 79
    invoke-virtual {v3, v2}, Landroid/app/Application;->registerActivityLifecycleCallbacks(Landroid/app/Application$ActivityLifecycleCallbacks;)V

    .line 81
    iget-object v3, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->notifier:Landroid/os/Handler;

    new-instance v4, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;

    invoke-direct {v4, p0, p2, v2}, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;-><init>(Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;Lcom/deltadna/android/sdk/notifications/NotificationInfo;Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;)V

    const-wide/16 v5, 0x1388

    invoke-virtual {v3, v4, v5, v6}, Landroid/os/Handler;->postDelayed(Ljava/lang/Runnable;J)Z

    .line 95
    :cond_cf
    sget-object p2, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    const-string v2, "Starting activity with launch intent"

    invoke-static {p2, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 96
    invoke-virtual {p1, v0}, Landroid/content/Context;->startActivity(Landroid/content/Intent;)V

    .line 116
    :cond_d9
    :goto_d9
    invoke-static {p1, v1}, Lcom/deltadna/android/sdk/notifications/Utils;->wrapWithReceiver(Landroid/content/Context;Landroid/content/Intent;)Landroid/content/Intent;

    move-result-object p2

    invoke-virtual {p1, p2}, Landroid/content/Context;->sendBroadcast(Landroid/content/Intent;)V

    goto :goto_e8

    .line 118
    :cond_e1
    sget-object p1, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->TAG:Ljava/lang/String;

    const-string p2, "Null action"

    invoke-static {p1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    :goto_e8
    return-void

    nop

    :pswitch_data_ea
    .packed-switch 0x0
        :pswitch_6c
        :pswitch_5f
    .end packed-switch
.end method

###### Class com.deltadna.android.sdk.notifications.NotificationInteractionReceiver.AnonymousClass1 (com.deltadna.android.sdk.notifications.NotificationInteractionReceiver$1)
.class Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;
.super Ljava/lang/Object;
.source "NotificationInteractionReceiver.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->onReceive(Landroid/content/Context;Landroid/content/Intent;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;

.field final synthetic val$checker:Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;

.field final synthetic val$info:Lcom/deltadna/android/sdk/notifications/NotificationInfo;


# direct methods
.method constructor <init>(Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;Lcom/deltadna/android/sdk/notifications/NotificationInfo;Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;)V
    .registers 4

    .line 82
    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;->this$0:Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;

    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;->val$info:Lcom/deltadna/android/sdk/notifications/NotificationInfo;

    iput-object p3, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;->val$checker:Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 85
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "Notifying SDK of notification opening"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 87
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;->val$info:Lcom/deltadna/android/sdk/notifications/NotificationInfo;

    iget-object v0, v0, Lcom/deltadna/android/sdk/notifications/NotificationInfo;->message:Lcom/deltadna/android/sdk/notifications/PushMessage;

    iget-object v0, v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->data:Ljava/util/Map;

    .line 88
    invoke-static {v0}, Lcom/deltadna/android/sdk/notifications/Utils;->convert(Ljava/util/Map;)Landroid/os/Bundle;

    move-result-object v0

    iget-object v1, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$1;->val$checker:Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;

    iget-boolean v1, v1, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->launched:Z

    .line 87
    invoke-static {v0, v1}, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->recordNotificationOpened(Landroid/os/Bundle;Z)V

    return-void
.end method

###### Class com.deltadna.android.sdk.notifications.NotificationInteractionReceiver.Checker (com.deltadna.android.sdk.notifications.NotificationInteractionReceiver$Checker)
.class Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;
.super Ljava/lang/Object;
.source "NotificationInteractionReceiver.java"

# interfaces
.implements Landroid/app/Application$ActivityLifecycleCallbacks;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x2
    name = "Checker"
.end annotation


# instance fields
.field final intent:Landroid/content/Intent;

.field launched:Z

.field final synthetic this$0:Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;


# direct methods
.method constructor <init>(Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;Landroid/content/Intent;)V
    .registers 3

    .line 127
    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->this$0:Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 128
    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->intent:Landroid/content/Intent;

    return-void
.end method

.method private intentMatches(Landroid/app/Activity;)Z
    .registers 4

    .line 132
    invoke-virtual {p1}, Landroid/app/Activity;->getIntent()Landroid/content/Intent;

    move-result-object p1

    if-eqz p1, :cond_34

    .line 134
    invoke-virtual {p1}, Landroid/content/Intent;->getComponent()Landroid/content/ComponentName;

    move-result-object v0

    if-eqz v0, :cond_34

    .line 135
    invoke-virtual {p1}, Landroid/content/Intent;->getComponent()Landroid/content/ComponentName;

    move-result-object v0

    iget-object v1, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->intent:Landroid/content/Intent;

    invoke-virtual {v1}, Landroid/content/Intent;->getComponent()Landroid/content/ComponentName;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/content/ComponentName;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_34

    .line 136
    invoke-virtual {p1}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_34

    .line 137
    invoke-virtual {p1}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object p1

    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->intent:Landroid/content/Intent;

    invoke-virtual {v0}, Landroid/content/Intent;->getAction()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_34

    const/4 p1, 0x1

    goto :goto_35

    :cond_34
    const/4 p1, 0x0

    :goto_35
    return p1
.end method


# virtual methods
.method public onActivityCreated(Landroid/app/Activity;Landroid/os/Bundle;)V
    .registers 3

    .line 142
    invoke-direct {p0, p1}, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->intentMatches(Landroid/app/Activity;)Z

    move-result p1

    if-eqz p1, :cond_9

    const/4 p1, 0x1

    .line 143
    iput-boolean p1, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->launched:Z

    :cond_9
    return-void
.end method

.method public onActivityDestroyed(Landroid/app/Activity;)V
    .registers 2

    return-void
.end method

.method public onActivityPaused(Landroid/app/Activity;)V
    .registers 2

    return-void
.end method

.method public onActivityResumed(Landroid/app/Activity;)V
    .registers 2

    return-void
.end method

.method public onActivitySaveInstanceState(Landroid/app/Activity;Landroid/os/Bundle;)V
    .registers 3

    return-void
.end method

.method public onActivityStarted(Landroid/app/Activity;)V
    .registers 2

    .line 149
    invoke-direct {p0, p1}, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->intentMatches(Landroid/app/Activity;)Z

    move-result p1

    if-eqz p1, :cond_9

    const/4 p1, 0x1

    .line 150
    iput-boolean p1, p0, Lcom/deltadna/android/sdk/notifications/NotificationInteractionReceiver$Checker;->launched:Z

    :cond_9
    return-void
.end method

.method public onActivityStopped(Landroid/app/Activity;)V
    .registers 2

    return-void
.end method
