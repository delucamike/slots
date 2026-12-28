###### Class com.deltadna.android.sdk.notifications.MetaData (com.deltadna.android.sdk.notifications.MetaData)
.class Lcom/deltadna/android/sdk/notifications/MetaData;
.super Ljava/lang/Object;
.source "MetaData.java"


# static fields
.field static final APPLICATION_ID:Ljava/lang/String; = "ddna_application_id"

.field static final NOTIFICATION_ICON:Ljava/lang/String; = "ddna_notification_icon"

.field static final NOTIFICATION_LARGE_ICON:Ljava/lang/String; = "ddna_notification_large_icon"

.field static final NOTIFICATION_TITLE:Ljava/lang/String; = "ddna_notification_title"

.field static final SENDER_ID:Ljava/lang/String; = "ddna_sender_id"

.field static final START_LAUNCH_INTENT:Ljava/lang/String; = "ddna_start_launch_intent"
    .annotation runtime Ljava/lang/Deprecated;
    .end annotation
.end field

.field static values:Landroid/os/Bundle;


# direct methods
.method private constructor <init>()V
    .registers 1

    .line 59
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method static declared-synchronized get(Landroid/content/Context;)Landroid/os/Bundle;
    .registers 4

    const-class v0, Lcom/deltadna/android/sdk/notifications/MetaData;

    monitor-enter v0

    .line 38
    :try_start_3
    sget-object v1, Lcom/deltadna/android/sdk/notifications/MetaData;->values:Landroid/os/Bundle;
    :try_end_5
    .catchall {:try_start_3 .. :try_end_5} :catchall_2d

    if-nez v1, :cond_29

    .line 41
    :try_start_7
    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v1

    .line 43
    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    const/16 v2, 0x80

    .line 42
    invoke-virtual {v1, p0, v2}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object p0

    iget-object p0, p0, Landroid/content/pm/ApplicationInfo;->metaData:Landroid/os/Bundle;

    sput-object p0, Lcom/deltadna/android/sdk/notifications/MetaData;->values:Landroid/os/Bundle;

    .line 47
    sget-object p0, Lcom/deltadna/android/sdk/notifications/MetaData;->values:Landroid/os/Bundle;

    if-nez p0, :cond_29

    .line 48
    sget-object p0, Landroid/os/Bundle;->EMPTY:Landroid/os/Bundle;

    sput-object p0, Lcom/deltadna/android/sdk/notifications/MetaData;->values:Landroid/os/Bundle;
    :try_end_21
    .catch Landroid/content/pm/PackageManager$NameNotFoundException; {:try_start_7 .. :try_end_21} :catch_22
    .catchall {:try_start_7 .. :try_end_21} :catchall_2d

    goto :goto_29

    :catch_22
    move-exception p0

    .line 52
    :try_start_23
    new-instance v1, Ljava/lang/RuntimeException;

    invoke-direct {v1, p0}, Ljava/lang/RuntimeException;-><init>(Ljava/lang/Throwable;)V

    throw v1

    .line 56
    :cond_29
    :goto_29
    sget-object p0, Lcom/deltadna/android/sdk/notifications/MetaData;->values:Landroid/os/Bundle;
    :try_end_2b
    .catchall {:try_start_23 .. :try_end_2b} :catchall_2d

    monitor-exit v0

    return-object p0

    :catchall_2d
    move-exception p0

    .line 37
    monitor-exit v0

    throw p0
.end method
