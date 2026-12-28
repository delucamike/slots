###### Class com.deltadna.android.sdk.notifications.RegistrationTokenFetcher (com.deltadna.android.sdk.notifications.RegistrationTokenFetcher)
.class final Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;
.super Ljava/lang/Object;
.source "RegistrationTokenFetcher.java"


# static fields
.field private static final HANDLER:Landroid/os/Handler;

.field private static final TAG:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 35
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;

    .line 37
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->TAG:Ljava/lang/String;

    .line 38
    new-instance v0, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-direct {v0, v1}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    sput-object v0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->HANDLER:Landroid/os/Handler;

    return-void
.end method

.method private constructor <init>()V
    .registers 1

    .line 117
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method static synthetic access$000(Landroid/content/Context;Ljava/lang/Throwable;)V
    .registers 2

    .line 33
    invoke-static {p0, p1}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->notifyFailure(Landroid/content/Context;Ljava/lang/Throwable;)V

    return-void
.end method

.method static synthetic access$100(Landroid/content/Context;Ljava/lang/String;)V
    .registers 2

    .line 33
    invoke-static {p0, p1}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->notifySuccess(Landroid/content/Context;Ljava/lang/String;)V

    return-void
.end method

.method static fetch(Landroid/content/Context;)V
    .registers 7

    .line 41
    sget-object v0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->TAG:Ljava/lang/String;

    const-string v1, "Fetching registration token"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 46
    :try_start_7
    invoke-static {p0}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v0

    const-string v1, "ddna_sender_id"

    invoke-virtual {v0, v1}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result v0

    .line 45
    invoke-virtual {p0, v0}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object v0
    :try_end_15
    .catch Landroid/content/res/Resources$NotFoundException; {:try_start_7 .. :try_end_15} :catch_53

    .line 59
    :try_start_15
    invoke-static {}, Lcom/google/firebase/iid/FirebaseInstanceId;->getInstance()Lcom/google/firebase/iid/FirebaseInstanceId;

    move-result-object v1

    const-string v2, "FCM"

    invoke-virtual {v1, v0, v2}, Lcom/google/firebase/iid/FirebaseInstanceId;->getToken(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0
    :try_end_1f
    .catch Ljava/io/IOException; {:try_start_15 .. :try_end_1f} :catch_40

    .line 75
    sget-object v1, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->TAG:Ljava/lang/String;

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Registration token has been retrieved: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 77
    sget-object v1, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->HANDLER:Landroid/os/Handler;

    new-instance v2, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$2;

    invoke-direct {v2, p0, v0}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$2;-><init>(Landroid/content/Context;Ljava/lang/String;)V

    invoke-virtual {v1, v2}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void

    :catch_40
    move-exception v0

    .line 63
    sget-object v1, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->TAG:Ljava/lang/String;

    const-string v2, "Failed to fetch registration token"

    invoke-static {v1, v2, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 65
    sget-object v1, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->HANDLER:Landroid/os/Handler;

    new-instance v2, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$1;

    invoke-direct {v2, p0, v0}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$1;-><init>(Landroid/content/Context;Ljava/io/IOException;)V

    invoke-virtual {v1, v2}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void

    :catch_53
    move-exception p0

    .line 48
    sget-object v0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->TAG:Ljava/lang/String;

    sget-object v1, Ljava/util/Locale;->US:Ljava/util/Locale;

    const-string v2, "Failed to find %s, has it been defined in the manifest?"

    const/4 v3, 0x1

    new-array v3, v3, [Ljava/lang/Object;

    const/4 v4, 0x0

    const-string v5, "ddna_sender_id"

    aput-object v5, v3, v4

    .line 49
    invoke-static {v1, v2, v3}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    .line 48
    invoke-static {v0, v1, p0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    return-void
.end method

.method private static notifyFailure(Landroid/content/Context;Ljava/lang/Throwable;)V
    .registers 4

    .line 103
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->isPresent()Z

    move-result v0

    if-eqz v0, :cond_16

    .line 104
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->getInstance()Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    move-result-object p0

    const-string v0, "DeltaDNA.AndroidNotifications"

    const-string v1, "DidFailToRegisterForPushNotifications"

    .line 107
    invoke-virtual {p1}, Ljava/lang/Throwable;->getMessage()Ljava/lang/String;

    move-result-object p1

    .line 104
    invoke-virtual {p0, v0, v1, p1}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->forward(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_32

    .line 109
    :cond_16
    new-instance v0, Landroid/content/Intent;

    const-string v1, "com.deltadna.android.sdk.notifications.REGISTRATION_FAILED"

    invoke-direct {v0, v1}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    .line 112
    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v0

    const-string v1, "registration_failure_reason"

    .line 113
    invoke-virtual {v0, v1, p1}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/io/Serializable;)Landroid/content/Intent;

    move-result-object p1

    .line 109
    invoke-static {p0, p1}, Lcom/deltadna/android/sdk/notifications/Utils;->wrapWithReceiver(Landroid/content/Context;Landroid/content/Intent;)Landroid/content/Intent;

    move-result-object p1

    invoke-virtual {p0, p1}, Landroid/content/Context;->sendBroadcast(Landroid/content/Intent;)V

    :goto_32
    return-void
.end method

.method private static notifySuccess(Landroid/content/Context;Ljava/lang/String;)V
    .registers 4

    .line 86
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->isPresent()Z

    move-result v0

    if-eqz v0, :cond_12

    .line 87
    invoke-static {}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->getInstance()Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    move-result-object p0

    const-string v0, "DeltaDNA.AndroidNotifications"

    const-string v1, "DidRegisterForPushNotifications"

    invoke-virtual {p0, v0, v1, p1}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->forward(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_35

    .line 92
    :cond_12
    invoke-static {}, Lcom/deltadna/android/sdk/DDNA;->instance()Lcom/deltadna/android/sdk/DDNA;

    move-result-object v0

    invoke-virtual {v0, p1}, Lcom/deltadna/android/sdk/DDNA;->setRegistrationId(Ljava/lang/String;)Lcom/deltadna/android/sdk/DDNA;

    .line 94
    new-instance v0, Landroid/content/Intent;

    const-string v1, "com.deltadna.android.sdk.notifications.REGISTERED"

    invoke-direct {v0, v1}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    .line 97
    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    move-result-object v0

    const-string v1, "registration_token"

    .line 98
    invoke-virtual {v0, v1, p1}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/lang/String;)Landroid/content/Intent;

    move-result-object p1

    .line 94
    invoke-static {p0, p1}, Lcom/deltadna/android/sdk/notifications/Utils;->wrapWithReceiver(Landroid/content/Context;Landroid/content/Intent;)Landroid/content/Intent;

    move-result-object p1

    invoke-virtual {p0, p1}, Landroid/content/Context;->sendBroadcast(Landroid/content/Intent;)V

    :goto_35
    return-void
.end method

###### Class com.deltadna.android.sdk.notifications.RegistrationTokenFetcher.AnonymousClass1 (com.deltadna.android.sdk.notifications.RegistrationTokenFetcher$1)
.class final Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$1;
.super Ljava/lang/Object;
.source "RegistrationTokenFetcher.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->fetch(Landroid/content/Context;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$context:Landroid/content/Context;

.field final synthetic val$e:Ljava/io/IOException;


# direct methods
.method constructor <init>(Landroid/content/Context;Ljava/io/IOException;)V
    .registers 3

    .line 65
    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$1;->val$context:Landroid/content/Context;

    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$1;->val$e:Ljava/io/IOException;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 68
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$1;->val$context:Landroid/content/Context;

    iget-object v1, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$1;->val$e:Ljava/io/IOException;

    invoke-static {v0, v1}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->access$000(Landroid/content/Context;Ljava/lang/Throwable;)V

    return-void
.end method

###### Class com.deltadna.android.sdk.notifications.RegistrationTokenFetcher.AnonymousClass2 (com.deltadna.android.sdk.notifications.RegistrationTokenFetcher$2)
.class final Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$2;
.super Ljava/lang/Object;
.source "RegistrationTokenFetcher.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->fetch(Landroid/content/Context;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$context:Landroid/content/Context;

.field final synthetic val$token:Ljava/lang/String;


# direct methods
.method constructor <init>(Landroid/content/Context;Ljava/lang/String;)V
    .registers 3

    .line 77
    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$2;->val$context:Landroid/content/Context;

    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$2;->val$token:Ljava/lang/String;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 80
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$2;->val$context:Landroid/content/Context;

    iget-object v1, p0, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher$2;->val$token:Ljava/lang/String;

    invoke-static {v0, v1}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->access$100(Landroid/content/Context;Ljava/lang/String;)V

    return-void
.end method
