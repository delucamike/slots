###### Class com.deltadna.android.sdk.notifications.DDNANotifications (com.deltadna.android.sdk.notifications.DDNANotifications)
.class public final Lcom/deltadna/android/sdk/notifications/DDNANotifications;
.super Ljava/lang/Object;
.source "DDNANotifications.java"


# static fields
.field private static final EXECUTOR:Ljava/util/concurrent/Executor;

.field private static final NAME:Ljava/lang/String; = "deltadna-sdk-notifications"

.field private static final TAG:Ljava/lang/String;

.field static receiver:Ljava/lang/Class;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/Class<",
            "+",
            "Lcom/deltadna/android/sdk/notifications/EventReceiver;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 40
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/DDNANotifications;

    .line 42
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->TAG:Ljava/lang/String;

    .line 44
    invoke-static {}, Ljava/util/concurrent/Executors;->newSingleThreadExecutor()Ljava/util/concurrent/ExecutorService;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->EXECUTOR:Ljava/util/concurrent/Executor;

    const/4 v0, 0x0

    .line 47
    sput-object v0, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->receiver:Ljava/lang/Class;

    return-void
.end method

.method private constructor <init>()V
    .registers 1

    .line 212
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static markUnityLoaded()V
    .registers 1

    .line 209
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->getInstance()Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    move-result-object v0

    invoke-virtual {v0}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->markLoaded()V

    return-void
.end method

.method public static recordNotificationOpened(Landroid/os/Bundle;Z)V
    .registers 4

    .line 195
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->isPresent()Z

    move-result v0

    if-eqz v0, :cond_20

    .line 196
    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0, p0}, Landroid/os/Bundle;-><init>(Landroid/os/Bundle;)V

    const-string p0, "_ddLaunch"

    .line 197
    invoke-virtual {v0, p0, p1}, Landroid/os/Bundle;->putBoolean(Ljava/lang/String;Z)V

    .line 199
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->getInstance()Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    move-result-object p0

    const-string p1, "DeltaDNA.AndroidNotifications"

    const-string v1, "DidReceivePushNotification"

    .line 202
    invoke-static {v0}, Lcom/deltadna/android/sdk/notifications/Utils;->convert(Landroid/os/Bundle;)Ljava/lang/String;

    move-result-object v0

    .line 199
    invoke-virtual {p0, p1, v1, v0}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->forward(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_27

    .line 204
    :cond_20
    invoke-static {}, Lcom/deltadna/android/sdk/DDNA;->instance()Lcom/deltadna/android/sdk/DDNA;

    move-result-object v0

    invoke-virtual {v0, p1, p0}, Lcom/deltadna/android/sdk/DDNA;->recordNotificationOpened(ZLandroid/os/Bundle;)Lcom/deltadna/android/sdk/EventAction;

    :goto_27
    return-void
.end method

.method public static register(Landroid/content/Context;)V
    .registers 2

    const/4 v0, 0x0

    .line 68
    invoke-static {p0, v0}, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->register(Landroid/content/Context;Z)V

    return-void
.end method

.method public static register(Landroid/content/Context;Z)V
    .registers 9

    .line 95
    sget-object v0, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->TAG:Ljava/lang/String;

    const-string v1, "Registering for push notifications"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    const/4 v0, 0x1

    const/4 v1, 0x0

    .line 100
    :try_start_9
    invoke-static {p0}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v2

    const-string v3, "ddna_application_id"

    .line 103
    invoke-virtual {v2, v3}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result v3

    .line 102
    invoke-virtual {p0, v3}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object v3

    const-string v4, "ddna_sender_id"

    .line 105
    invoke-virtual {v2, v4}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result v2

    .line 104
    invoke-virtual {p0, v2}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object v2
    :try_end_21
    .catch Landroid/content/res/Resources$NotFoundException; {:try_start_9 .. :try_end_21} :catch_72

    .line 116
    const-class v4, Lcom/deltadna/android/sdk/notifications/DDNANotifications;

    monitor-enter v4

    if-eqz p1, :cond_2b

    :try_start_26
    const-string p1, "deltadna-sdk-notifications"

    goto :goto_2d

    :catchall_29
    move-exception p0

    goto :goto_70

    :cond_2b
    const-string p1, "[DEFAULT]"

    .line 120
    :goto_2d
    invoke-static {p0}, Lcom/google/firebase/FirebaseApp;->getApps(Landroid/content/Context;)Ljava/util/List;

    move-result-object v5

    invoke-interface {v5}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v5

    :cond_35
    :goto_35
    invoke-interface {v5}, Ljava/util/Iterator;->hasNext()Z

    move-result v6

    if-eqz v6, :cond_4d

    invoke-interface {v5}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v6

    check-cast v6, Lcom/google/firebase/FirebaseApp;

    .line 121
    invoke-virtual {v6}, Lcom/google/firebase/FirebaseApp;->getName()Ljava/lang/String;

    move-result-object v6

    invoke-virtual {v6, p1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v6

    if-eqz v6, :cond_35

    const/4 v1, 0x1

    goto :goto_35

    :cond_4d
    if-nez v1, :cond_64

    .line 133
    new-instance v0, Lcom/google/firebase/FirebaseOptions$Builder;

    invoke-direct {v0}, Lcom/google/firebase/FirebaseOptions$Builder;-><init>()V

    .line 136
    invoke-virtual {v0, v3}, Lcom/google/firebase/FirebaseOptions$Builder;->setApplicationId(Ljava/lang/String;)Lcom/google/firebase/FirebaseOptions$Builder;

    move-result-object v0

    .line 137
    invoke-virtual {v0, v2}, Lcom/google/firebase/FirebaseOptions$Builder;->setGcmSenderId(Ljava/lang/String;)Lcom/google/firebase/FirebaseOptions$Builder;

    move-result-object v0

    .line 138
    invoke-virtual {v0}, Lcom/google/firebase/FirebaseOptions$Builder;->build()Lcom/google/firebase/FirebaseOptions;

    move-result-object v0

    .line 133
    invoke-static {p0, v0, p1}, Lcom/google/firebase/FirebaseApp;->initializeApp(Landroid/content/Context;Lcom/google/firebase/FirebaseOptions;Ljava/lang/String;)Lcom/google/firebase/FirebaseApp;

    goto :goto_6e

    .line 141
    :cond_64
    sget-object p1, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->EXECUTOR:Ljava/util/concurrent/Executor;

    new-instance v0, Lcom/deltadna/android/sdk/notifications/DDNANotifications$1;

    invoke-direct {v0, p0}, Lcom/deltadna/android/sdk/notifications/DDNANotifications$1;-><init>(Landroid/content/Context;)V

    invoke-interface {p1, v0}, Ljava/util/concurrent/Executor;->execute(Ljava/lang/Runnable;)V

    .line 148
    :goto_6e
    monitor-exit v4

    return-void

    :goto_70
    monitor-exit v4
    :try_end_71
    .catchall {:try_start_26 .. :try_end_71} :catchall_29

    throw p0

    :catch_72
    move-exception p0

    .line 107
    new-instance p1, Ljava/lang/IllegalStateException;

    sget-object v2, Ljava/util/Locale;->US:Ljava/util/Locale;

    const/4 v3, 0x2

    new-array v3, v3, [Ljava/lang/Object;

    const-string v4, "ddna_application_id"

    aput-object v4, v3, v1

    const-string v1, "ddna_sender_id"

    aput-object v1, v3, v0

    const-string v0, "Failed to find configuration meta-data, have %s and %s been defined in the manifest?"

    .line 108
    invoke-static {v2, v0, v3}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-direct {p1, v0, p0}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;Ljava/lang/Throwable;)V

    throw p1
.end method

.method public static setReceiver(Ljava/lang/Class;)V
    .registers 2
    .param p0    # Ljava/lang/Class;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/Class<",
            "+",
            "Lcom/deltadna/android/sdk/notifications/EventReceiver;",
            ">;)V"
        }
    .end annotation

    .line 180
    const-class v0, Lcom/deltadna/android/sdk/notifications/DDNANotifications;

    monitor-enter v0

    .line 181
    :try_start_3
    sput-object p0, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->receiver:Ljava/lang/Class;

    .line 182
    monitor-exit v0

    return-void

    :catchall_7
    move-exception p0

    monitor-exit v0
    :try_end_9
    .catchall {:try_start_3 .. :try_end_9} :catchall_7

    throw p0
.end method

.method public static unregister()V
    .registers 2

    .line 159
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->isPresent()Z

    move-result v0

    if-nez v0, :cond_15

    .line 164
    sget-object v0, Lcom/deltadna/android/sdk/notifications/DDNANotifications;->TAG:Ljava/lang/String;

    const-string v1, "Unregistering from push notifications"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 166
    invoke-static {}, Lcom/deltadna/android/sdk/DDNA;->instance()Lcom/deltadna/android/sdk/DDNA;

    move-result-object v0

    invoke-virtual {v0}, Lcom/deltadna/android/sdk/DDNA;->clearRegistrationId()Lcom/deltadna/android/sdk/DDNA;

    return-void

    .line 160
    :cond_15
    new-instance v0, Ljava/lang/UnsupportedOperationException;

    const-string v1, "Unity SDK should unregister from its own code"

    invoke-direct {v0, v1}, Ljava/lang/UnsupportedOperationException;-><init>(Ljava/lang/String;)V

    throw v0
.end method

###### Class com.deltadna.android.sdk.notifications.DDNANotifications.AnonymousClass1 (com.deltadna.android.sdk.notifications.DDNANotifications$1)
.class final Lcom/deltadna/android/sdk/notifications/DDNANotifications$1;
.super Ljava/lang/Object;
.source "DDNANotifications.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/deltadna/android/sdk/notifications/DDNANotifications;->register(Landroid/content/Context;Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$context:Landroid/content/Context;


# direct methods
.method constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 141
    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/DDNANotifications$1;->val$context:Landroid/content/Context;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 2

    .line 144
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/DDNANotifications$1;->val$context:Landroid/content/Context;

    invoke-static {v0}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->fetch(Landroid/content/Context;)V

    return-void
.end method
