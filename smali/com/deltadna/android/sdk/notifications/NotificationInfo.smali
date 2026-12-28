###### Class com.deltadna.android.sdk.notifications.NotificationInfo (com.deltadna.android.sdk.notifications.NotificationInfo)
.class public Lcom/deltadna/android/sdk/notifications/NotificationInfo;
.super Ljava/lang/Object;
.source "NotificationInfo.java"

# interfaces
.implements Ljava/io/Serializable;


# instance fields
.field public final id:I

.field public final message:Lcom/deltadna/android/sdk/notifications/PushMessage;


# direct methods
.method constructor <init>(ILcom/deltadna/android/sdk/notifications/PushMessage;)V
    .registers 3

    .line 42
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 43
    iput p1, p0, Lcom/deltadna/android/sdk/notifications/NotificationInfo;->id:I

    .line 44
    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/NotificationInfo;->message:Lcom/deltadna/android/sdk/notifications/PushMessage;

    return-void
.end method


# virtual methods
.method public toString()Ljava/lang/String;
    .registers 6

    .line 49
    sget-object v0, Ljava/util/Locale;->US:Ljava/util/Locale;

    const-string v1, "%s{id: %d, message: %s}"

    const/4 v2, 0x3

    new-array v2, v2, [Ljava/lang/Object;

    .line 52
    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    iget v3, p0, Lcom/deltadna/android/sdk/notifications/NotificationInfo;->id:I

    .line 53
    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    const/4 v4, 0x1

    aput-object v3, v2, v4

    iget-object v3, p0, Lcom/deltadna/android/sdk/notifications/NotificationInfo;->message:Lcom/deltadna/android/sdk/notifications/PushMessage;

    const/4 v4, 0x2

    aput-object v3, v2, v4

    .line 49
    invoke-static {v0, v1, v2}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method
