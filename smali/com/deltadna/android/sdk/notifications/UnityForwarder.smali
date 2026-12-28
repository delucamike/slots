###### Class com.deltadna.android.sdk.notifications.UnityForwarder (com.deltadna.android.sdk.notifications.UnityForwarder)
.class final Lcom/deltadna/android/sdk/notifications/UnityForwarder;
.super Ljava/lang/Object;
.source "UnityForwarder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;
    }
.end annotation


# static fields
.field private static final PLAYER:Ljava/lang/Class;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/Class<",
            "*>;"
        }
    .end annotation
.end field

.field private static final PLAYER_ACTIVITY:Ljava/lang/Class;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/Class<",
            "*>;"
        }
    .end annotation
.end field

.field private static final TAG:Ljava/lang/String;

.field private static instance:Lcom/deltadna/android/sdk/notifications/UnityForwarder;


# instance fields
.field private final deferred:Ljava/util/Queue;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Queue<",
            "Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;",
            ">;"
        }
    .end annotation
.end field

.field private loaded:Z


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 27
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    .line 29
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->TAG:Ljava/lang/String;

    const/4 v0, 0x0

    :try_start_1a
    const-string v1, "com.unity3d.player.UnityPlayerActivity"

    .line 35
    invoke-static {v1}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v1
    :try_end_20
    .catch Ljava/lang/ClassNotFoundException; {:try_start_1a .. :try_end_20} :catch_21

    goto :goto_22

    :catch_21
    move-object v1, v0

    .line 41
    :goto_22
    sput-object v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->PLAYER_ACTIVITY:Ljava/lang/Class;

    :try_start_24
    const-string v1, "com.unity3d.player.UnityPlayer"

    .line 48
    invoke-static {v1}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v1
    :try_end_2a
    .catch Ljava/lang/ClassNotFoundException; {:try_start_24 .. :try_end_2a} :catch_2b

    move-object v0, v1

    .line 53
    :catch_2b
    sput-object v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->PLAYER:Ljava/lang/Class;

    return-void
.end method

.method private constructor <init>()V
    .registers 2

    .line 73
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 70
    new-instance v0, Ljava/util/LinkedList;

    invoke-direct {v0}, Ljava/util/LinkedList;-><init>()V

    iput-object v0, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->deferred:Ljava/util/Queue;

    return-void
.end method

.method static declared-synchronized getInstance()Lcom/deltadna/android/sdk/notifications/UnityForwarder;
    .registers 2

    const-class v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    monitor-enter v0

    .line 63
    :try_start_3
    sget-object v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->instance:Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    if-nez v1, :cond_e

    .line 64
    new-instance v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    invoke-direct {v1}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;-><init>()V

    sput-object v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->instance:Lcom/deltadna/android/sdk/notifications/UnityForwarder;

    .line 67
    :cond_e
    sget-object v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->instance:Lcom/deltadna/android/sdk/notifications/UnityForwarder;
    :try_end_10
    .catchall {:try_start_3 .. :try_end_10} :catchall_12

    monitor-exit v0

    return-object v1

    :catchall_12
    move-exception v1

    .line 62
    monitor-exit v0

    throw v1
.end method

.method static isPresent()Z
    .registers 1

    .line 59
    sget-object v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->PLAYER_ACTIVITY:Ljava/lang/Class;

    if-eqz v0, :cond_6

    const/4 v0, 0x1

    goto :goto_7

    :cond_6
    const/4 v0, 0x0

    :goto_7
    return v0
.end method

.method private static sendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 11

    .line 104
    :try_start_0
    sget-object v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->PLAYER:Ljava/lang/Class;

    const-string v1, "UnitySendMessage"

    const/4 v2, 0x3

    new-array v3, v2, [Ljava/lang/Class;

    const-class v4, Ljava/lang/String;

    const/4 v5, 0x0

    aput-object v4, v3, v5

    const-class v4, Ljava/lang/String;

    const/4 v6, 0x1

    aput-object v4, v3, v6

    const-class v4, Ljava/lang/String;

    const/4 v7, 0x2

    aput-object v4, v3, v7

    invoke-virtual {v0, v1, v3}, Ljava/lang/Class;->getDeclaredMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v0

    sget-object v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->PLAYER:Ljava/lang/Class;

    new-array v2, v2, [Ljava/lang/Object;

    aput-object p0, v2, v5

    aput-object p1, v2, v6

    aput-object p2, v2, v7

    .line 109
    invoke-virtual {v0, v1, v2}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_27
    .catch Ljava/lang/NoSuchMethodException; {:try_start_0 .. :try_end_27} :catch_3a
    .catch Ljava/lang/reflect/InvocationTargetException; {:try_start_0 .. :try_end_27} :catch_31
    .catch Ljava/lang/IllegalAccessException; {:try_start_0 .. :try_end_27} :catch_28

    goto :goto_42

    :catch_28
    move-exception p0

    .line 118
    sget-object p1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->TAG:Ljava/lang/String;

    const-string p2, "Failed sending message to Unity"

    invoke-static {p1, p2, p0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    goto :goto_42

    :catch_31
    move-exception p0

    .line 116
    sget-object p1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->TAG:Ljava/lang/String;

    const-string p2, "Failed sending message to Unity"

    invoke-static {p1, p2, p0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    goto :goto_42

    :catch_3a
    move-exception p0

    .line 114
    sget-object p1, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->TAG:Ljava/lang/String;

    const-string p2, "Failed sending message to Unity"

    invoke-static {p1, p2, p0}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    :goto_42
    return-void
.end method


# virtual methods
.method forward(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 6

    .line 90
    iget-boolean v0, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->loaded:Z

    if-eqz v0, :cond_8

    .line 91
    invoke-static {p1, p2, p3}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->sendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_19

    .line 93
    :cond_8
    sget-object v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->TAG:Ljava/lang/String;

    const-string v1, "Deferring message due to not loaded"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    .line 94
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->deferred:Ljava/util/Queue;

    new-instance v1, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;

    invoke-direct {v1, p1, p2, p3}, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    invoke-interface {v0, v1}, Ljava/util/Queue;->add(Ljava/lang/Object;)Z

    :goto_19
    return-void
.end method

.method markLoaded()V
    .registers 4

    .line 76
    sget-object v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->TAG:Ljava/lang/String;

    const-string v1, "Marked as loaded"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    const/4 v0, 0x1

    .line 78
    iput-boolean v0, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->loaded:Z

    .line 80
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->deferred:Ljava/util/Queue;

    invoke-interface {v0}, Ljava/util/Queue;->isEmpty()Z

    move-result v0

    if-nez v0, :cond_23

    .line 81
    iget-object v0, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->deferred:Ljava/util/Queue;

    invoke-interface {v0}, Ljava/util/Queue;->remove()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;

    .line 82
    iget-object v1, v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;->gameObject:Ljava/lang/String;

    iget-object v2, v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;->methodName:Ljava/lang/String;

    iget-object v0, v0, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;->message:Ljava/lang/String;

    invoke-static {v1, v2, v0}, Lcom/deltadna/android/sdk/notifications/UnityForwarder;->sendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    :cond_23
    return-void
.end method

###### Class com.deltadna.android.sdk.notifications.UnityForwarder.Message (com.deltadna.android.sdk.notifications.UnityForwarder$Message)
.class final Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;
.super Ljava/lang/Object;
.source "UnityForwarder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/deltadna/android/sdk/notifications/UnityForwarder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1a
    name = "Message"
.end annotation


# instance fields
.field final gameObject:Ljava/lang/String;

.field final message:Ljava/lang/String;

.field final methodName:Ljava/lang/String;


# direct methods
.method constructor <init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 4

    .line 128
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 129
    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;->gameObject:Ljava/lang/String;

    .line 130
    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;->methodName:Ljava/lang/String;

    .line 131
    iput-object p3, p0, Lcom/deltadna/android/sdk/notifications/UnityForwarder$Message;->message:Ljava/lang/String;

    return-void
.end method
