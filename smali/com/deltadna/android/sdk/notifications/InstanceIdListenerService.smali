###### Class com.deltadna.android.sdk.notifications.InstanceIdListenerService (com.deltadna.android.sdk.notifications.InstanceIdListenerService)
.class public final Lcom/deltadna/android/sdk/notifications/InstanceIdListenerService;
.super Lcom/google/firebase/iid/FirebaseInstanceIdService;
.source "InstanceIdListenerService.java"


# static fields
.field private static final TAG:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 29
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/InstanceIdListenerService;

    .line 31
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/InstanceIdListenerService;->TAG:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 27
    invoke-direct {p0}, Lcom/google/firebase/iid/FirebaseInstanceIdService;-><init>()V

    return-void
.end method


# virtual methods
.method public onTokenRefresh()V
    .registers 3

    .line 35
    sget-object v0, Lcom/deltadna/android/sdk/notifications/InstanceIdListenerService;->TAG:Ljava/lang/String;

    const-string v1, "Registration token has been refreshed"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 36
    invoke-static {p0}, Lcom/deltadna/android/sdk/notifications/RegistrationTokenFetcher;->fetch(Landroid/content/Context;)V

    return-void
.end method
