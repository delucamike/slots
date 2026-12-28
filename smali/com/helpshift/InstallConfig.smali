###### Class com.helpshift.InstallConfig (com.helpshift.InstallConfig)
.class public Lcom/helpshift/InstallConfig;
.super Ljava/lang/Object;
.source "InstallConfig.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/InstallConfig$Builder;
    }
.end annotation


# instance fields
.field private final enableDefaultFallbackLanguage:Z

.field private final enableInAppNotification:Z

.field private final enableInboxPolling:Z

.field private final enableLogging:Z

.field private final extras:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;"
        }
    .end annotation
.end field

.field private final fontPath:Ljava/lang/String;

.field private final largeNotificationIcon:I

.field private final notificationIcon:I

.field private final notificationSound:I

.field private final screenOrientation:I

.field private final supportNotificationChannelId:Ljava/lang/String;


# direct methods
.method constructor <init>(ZIIIZZLjava/lang/String;ZILjava/lang/String;Ljava/util/Map;)V
    .registers 12
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(ZIIIZZ",
            "Ljava/lang/String;",
            "ZI",
            "Ljava/lang/String;",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;)V"
        }
    .end annotation

    .line 38
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 39
    iput-boolean p1, p0, Lcom/helpshift/InstallConfig;->enableInAppNotification:Z

    .line 40
    iput p2, p0, Lcom/helpshift/InstallConfig;->notificationIcon:I

    .line 41
    iput p3, p0, Lcom/helpshift/InstallConfig;->largeNotificationIcon:I

    .line 42
    iput p4, p0, Lcom/helpshift/InstallConfig;->notificationSound:I

    .line 43
    iput-boolean p5, p0, Lcom/helpshift/InstallConfig;->enableDefaultFallbackLanguage:Z

    .line 44
    iput-boolean p6, p0, Lcom/helpshift/InstallConfig;->enableInboxPolling:Z

    .line 45
    iput-object p7, p0, Lcom/helpshift/InstallConfig;->fontPath:Ljava/lang/String;

    .line 46
    iput p9, p0, Lcom/helpshift/InstallConfig;->screenOrientation:I

    .line 47
    iput-object p11, p0, Lcom/helpshift/InstallConfig;->extras:Ljava/util/Map;

    .line 48
    iput-boolean p8, p0, Lcom/helpshift/InstallConfig;->enableLogging:Z

    .line 49
    iput-object p10, p0, Lcom/helpshift/InstallConfig;->supportNotificationChannelId:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public toMap()Ljava/util/Map;
    .registers 5
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;"
        }
    .end annotation

    .line 56
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    const-string v1, "enableInAppNotification"

    .line 57
    iget-boolean v2, p0, Lcom/helpshift/InstallConfig;->enableInAppNotification:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 58
    iget v1, p0, Lcom/helpshift/InstallConfig;->notificationIcon:I

    if-eqz v1, :cond_1f

    const-string v1, "notificationIcon"

    .line 59
    iget v2, p0, Lcom/helpshift/InstallConfig;->notificationIcon:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 61
    :cond_1f
    iget v1, p0, Lcom/helpshift/InstallConfig;->largeNotificationIcon:I

    if-eqz v1, :cond_2e

    const-string v1, "largeNotificationIcon"

    .line 62
    iget v2, p0, Lcom/helpshift/InstallConfig;->largeNotificationIcon:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 64
    :cond_2e
    iget v1, p0, Lcom/helpshift/InstallConfig;->notificationSound:I

    if-eqz v1, :cond_3d

    const-string v1, "notificationSound"

    .line 65
    iget v2, p0, Lcom/helpshift/InstallConfig;->notificationSound:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    :cond_3d
    const-string v1, "enableDefaultFallbackLanguage"

    .line 67
    iget-boolean v2, p0, Lcom/helpshift/InstallConfig;->enableDefaultFallbackLanguage:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "enableInboxPolling"

    .line 68
    iget-boolean v2, p0, Lcom/helpshift/InstallConfig;->enableInboxPolling:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "enableLogging"

    .line 69
    iget-boolean v2, p0, Lcom/helpshift/InstallConfig;->enableLogging:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "font"

    .line 70
    iget-object v2, p0, Lcom/helpshift/InstallConfig;->fontPath:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "screenOrientation"

    .line 71
    iget v2, p0, Lcom/helpshift/InstallConfig;->screenOrientation:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 72
    iget-object v1, p0, Lcom/helpshift/InstallConfig;->extras:Ljava/util/Map;

    if-eqz v1, :cond_ad

    .line 75
    iget-object v1, p0, Lcom/helpshift/InstallConfig;->extras:Ljava/util/Map;

    const-string v2, "disableErrorLogging"

    invoke-interface {v1, v2}, Ljava/util/Map;->remove(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    if-eqz v1, :cond_85

    .line 77
    iget-object v2, p0, Lcom/helpshift/InstallConfig;->extras:Ljava/util/Map;

    const-string v3, "disableErrorReporting"

    invoke-interface {v2, v3, v1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 80
    :cond_85
    iget-object v1, p0, Lcom/helpshift/InstallConfig;->extras:Ljava/util/Map;

    invoke-interface {v1}, Ljava/util/Map;->keySet()Ljava/util/Set;

    move-result-object v1

    invoke-interface {v1}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :cond_8f
    :goto_8f
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_ad

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 81
    iget-object v3, p0, Lcom/helpshift/InstallConfig;->extras:Ljava/util/Map;

    invoke-interface {v3, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v3

    if-eqz v3, :cond_8f

    .line 82
    iget-object v3, p0, Lcom/helpshift/InstallConfig;->extras:Ljava/util/Map;

    invoke-interface {v3, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v3

    invoke-interface {v0, v2, v3}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    goto :goto_8f

    :cond_ad
    const-string v1, "sdkType"

    const-string v2, "android"

    .line 86
    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "supportNotificationChannelId"

    .line 87
    iget-object v2, p0, Lcom/helpshift/InstallConfig;->supportNotificationChannelId:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    return-object v0
.end method

###### Class com.helpshift.InstallConfig.Builder (com.helpshift.InstallConfig$Builder)
.class public Lcom/helpshift/InstallConfig$Builder;
.super Ljava/lang/Object;
.source "InstallConfig.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/InstallConfig;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Builder"
.end annotation


# instance fields
.field private enableDefaultFallbackLanguage:Z

.field private enableInAppNotification:Z

.field private enableInboxPolling:Z

.field private enableLogging:Z

.field private extras:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;"
        }
    .end annotation
.end field

.field private fontPath:Ljava/lang/String;

.field private largeNotificationIcon:I

.field private notificationIcon:I

.field private notificationSound:I

.field private screenOrientation:I

.field private supportNotificationChannelId:Ljava/lang/String;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 95
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x1

    .line 96
    iput-boolean v0, p0, Lcom/helpshift/InstallConfig$Builder;->enableInAppNotification:Z

    .line 100
    iput-boolean v0, p0, Lcom/helpshift/InstallConfig$Builder;->enableInboxPolling:Z

    .line 101
    iput-boolean v0, p0, Lcom/helpshift/InstallConfig$Builder;->enableDefaultFallbackLanguage:Z

    const/4 v0, 0x0

    .line 102
    iput-object v0, p0, Lcom/helpshift/InstallConfig$Builder;->fontPath:Ljava/lang/String;

    const/4 v0, 0x0

    .line 103
    iput-boolean v0, p0, Lcom/helpshift/InstallConfig$Builder;->enableLogging:Z

    const/4 v0, -0x1

    .line 104
    iput v0, p0, Lcom/helpshift/InstallConfig$Builder;->screenOrientation:I

    return-void
.end method


# virtual methods
.method public build()Lcom/helpshift/InstallConfig;
    .registers 14

    .line 260
    new-instance v12, Lcom/helpshift/InstallConfig;

    iget-boolean v1, p0, Lcom/helpshift/InstallConfig$Builder;->enableInAppNotification:Z

    iget v2, p0, Lcom/helpshift/InstallConfig$Builder;->notificationIcon:I

    iget v3, p0, Lcom/helpshift/InstallConfig$Builder;->largeNotificationIcon:I

    iget v4, p0, Lcom/helpshift/InstallConfig$Builder;->notificationSound:I

    iget-boolean v5, p0, Lcom/helpshift/InstallConfig$Builder;->enableDefaultFallbackLanguage:Z

    iget-boolean v6, p0, Lcom/helpshift/InstallConfig$Builder;->enableInboxPolling:Z

    iget-object v7, p0, Lcom/helpshift/InstallConfig$Builder;->fontPath:Ljava/lang/String;

    iget-boolean v8, p0, Lcom/helpshift/InstallConfig$Builder;->enableLogging:Z

    iget v9, p0, Lcom/helpshift/InstallConfig$Builder;->screenOrientation:I

    iget-object v10, p0, Lcom/helpshift/InstallConfig$Builder;->supportNotificationChannelId:Ljava/lang/String;

    iget-object v11, p0, Lcom/helpshift/InstallConfig$Builder;->extras:Ljava/util/Map;

    move-object v0, v12

    invoke-direct/range {v0 .. v11}, Lcom/helpshift/InstallConfig;-><init>(ZIIIZZLjava/lang/String;ZILjava/lang/String;Ljava/util/Map;)V

    return-object v12
.end method

.method public setEnableDefaultFallbackLanguage(Z)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    .line 177
    iput-boolean p1, p0, Lcom/helpshift/InstallConfig$Builder;->enableDefaultFallbackLanguage:Z

    return-object p0
.end method

.method public setEnableInAppNotification(Z)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    .line 120
    iput-boolean p1, p0, Lcom/helpshift/InstallConfig$Builder;->enableInAppNotification:Z

    return-object p0
.end method

.method public setEnableInboxPolling(Z)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    .line 191
    iput-boolean p1, p0, Lcom/helpshift/InstallConfig$Builder;->enableInboxPolling:Z

    return-object p0
.end method

.method public setEnableLogging(Z)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    .line 237
    iput-boolean p1, p0, Lcom/helpshift/InstallConfig$Builder;->enableLogging:Z

    return-object p0
.end method

.method public setExtras(Ljava/util/Map;)Lcom/helpshift/InstallConfig$Builder;
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;)",
            "Lcom/helpshift/InstallConfig$Builder;"
        }
    .end annotation

    .line 226
    iput-object p1, p0, Lcom/helpshift/InstallConfig$Builder;->extras:Ljava/util/Map;

    return-object p0
.end method

.method public setFont(Ljava/lang/String;)Lcom/helpshift/InstallConfig$Builder;
    .registers 2
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 203
    iput-object p1, p0, Lcom/helpshift/InstallConfig$Builder;->fontPath:Ljava/lang/String;

    return-object p0
.end method

.method public setLargeNotificationIcon(I)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    if-eqz p1, :cond_4

    .line 147
    iput p1, p0, Lcom/helpshift/InstallConfig$Builder;->largeNotificationIcon:I

    :cond_4
    return-object p0
.end method

.method public setNotificationIcon(I)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    if-eqz p1, :cond_4

    .line 133
    iput p1, p0, Lcom/helpshift/InstallConfig$Builder;->notificationIcon:I

    :cond_4
    return-object p0
.end method

.method public setNotificationSound(I)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    if-eqz p1, :cond_4

    .line 161
    iput p1, p0, Lcom/helpshift/InstallConfig$Builder;->notificationSound:I

    :cond_4
    return-object p0
.end method

.method public setScreenOrientation(I)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    .line 221
    iput p1, p0, Lcom/helpshift/InstallConfig$Builder;->screenOrientation:I

    return-object p0
.end method

.method public setSupportNotificationChannelId(Ljava/lang/String;)Lcom/helpshift/InstallConfig$Builder;
    .registers 2

    .line 249
    iput-object p1, p0, Lcom/helpshift/InstallConfig$Builder;->supportNotificationChannelId:Ljava/lang/String;

    return-object p0
.end method
