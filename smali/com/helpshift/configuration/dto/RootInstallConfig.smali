###### Class com.helpshift.configuration.dto.RootInstallConfig (com.helpshift.configuration.dto.RootInstallConfig)
.class public Lcom/helpshift/configuration/dto/RootInstallConfig;
.super Ljava/lang/Object;
.source "RootInstallConfig.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;
    }
.end annotation


# instance fields
.field public final disableAnimations:Ljava/lang/Boolean;

.field public final disableAppLaunchEvent:Ljava/lang/Boolean;

.field public final disableErrorLogging:Ljava/lang/Boolean;

.field public final disableHelpshiftBranding:Ljava/lang/Boolean;

.field public final enableDefaultFallbackLanguage:Ljava/lang/Boolean;

.field public final enableInAppNotification:Ljava/lang/Boolean;

.field public final enableInboxPolling:Ljava/lang/Boolean;

.field public final enableNotificationMute:Ljava/lang/Boolean;

.field public final fontPath:Ljava/lang/String;

.field public final largeNotificationIcon:Ljava/lang/Integer;

.field public final notificationIcon:Ljava/lang/Integer;

.field public final notificationSound:Ljava/lang/Integer;

.field public final pluginVersion:Ljava/lang/String;

.field public final runtimeVersion:Ljava/lang/String;

.field public final sdkType:Ljava/lang/String;

.field public final supportNotificationChannelId:Ljava/lang/String;


# direct methods
.method public constructor <init>(Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Integer;Ljava/lang/Integer;Ljava/lang/Integer;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 19

    move-object v0, p0

    .line 40
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    move-object v1, p1

    .line 41
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->enableInAppNotification:Ljava/lang/Boolean;

    move-object v1, p4

    .line 42
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->enableNotificationMute:Ljava/lang/Boolean;

    move-object v1, p5

    .line 43
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->disableHelpshiftBranding:Ljava/lang/Boolean;

    move-object v1, p6

    .line 44
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->disableAnimations:Ljava/lang/Boolean;

    move-object v1, p7

    .line 45
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->disableErrorLogging:Ljava/lang/Boolean;

    move-object v1, p8

    .line 46
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->disableAppLaunchEvent:Ljava/lang/Boolean;

    move-object v1, p9

    .line 47
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->notificationIcon:Ljava/lang/Integer;

    move-object v1, p10

    .line 48
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->largeNotificationIcon:Ljava/lang/Integer;

    move-object v1, p11

    .line 49
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->notificationSound:Ljava/lang/Integer;

    move-object v1, p2

    .line 50
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->enableDefaultFallbackLanguage:Ljava/lang/Boolean;

    move-object v1, p3

    .line 51
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->enableInboxPolling:Ljava/lang/Boolean;

    move-object v1, p12

    .line 52
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->fontPath:Ljava/lang/String;

    move-object v1, p13

    .line 53
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->sdkType:Ljava/lang/String;

    move-object/from16 v1, p14

    .line 54
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->pluginVersion:Ljava/lang/String;

    move-object/from16 v1, p15

    .line 55
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->runtimeVersion:Ljava/lang/String;

    move-object/from16 v1, p16

    .line 56
    iput-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig;->supportNotificationChannelId:Ljava/lang/String;

    return-void
.end method

###### Class com.helpshift.configuration.dto.RootInstallConfig.RootInstallConfigBuilder (com.helpshift.configuration.dto.RootInstallConfig$RootInstallConfigBuilder)
.class public final Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;
.super Ljava/lang/Object;
.source "RootInstallConfig.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/configuration/dto/RootInstallConfig;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x19
    name = "RootInstallConfigBuilder"
.end annotation


# instance fields
.field private disableAnimations:Ljava/lang/Boolean;

.field private disableAppLaunchEvent:Ljava/lang/Boolean;

.field private disableErrorLogging:Ljava/lang/Boolean;

.field private disableHelpshiftBranding:Ljava/lang/Boolean;

.field private enableDefaultFallbackLanguage:Ljava/lang/Boolean;

.field private enableInAppNotification:Ljava/lang/Boolean;

.field private enableInboxPolling:Ljava/lang/Boolean;

.field private enableNotificationMute:Ljava/lang/Boolean;

.field private fontPath:Ljava/lang/String;

.field private largeNotificationIcon:Ljava/lang/Integer;

.field private notificationIcon:Ljava/lang/Integer;

.field private notificationSound:Ljava/lang/Integer;

.field private pluginVersion:Ljava/lang/String;

.field private runtimeVersion:Ljava/lang/String;

.field private sdkType:Ljava/lang/String;

.field private supportNotificationChannelId:Ljava/lang/String;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 59
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public applyMap(Ljava/util/Map;)Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;
    .registers 5
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;)",
            "Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;"
        }
    .end annotation

    const-string v0, "enableInAppNotification"

    .line 78
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableInAppNotification:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableInAppNotification:Ljava/lang/Boolean;

    const-string v0, "enableDefaultFallbackLanguage"

    .line 80
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableDefaultFallbackLanguage:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableDefaultFallbackLanguage:Ljava/lang/Boolean;

    const-string v0, "enableInboxPolling"

    .line 82
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableInboxPolling:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableInboxPolling:Ljava/lang/Boolean;

    const-string v0, "enableNotificationMute"

    .line 85
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableNotificationMute:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableNotificationMute:Ljava/lang/Boolean;

    const-string v0, "disableHelpshiftBranding"

    .line 88
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableHelpshiftBranding:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableHelpshiftBranding:Ljava/lang/Boolean;

    const-string v0, "disableErrorLogging"

    .line 91
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableErrorLogging:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableErrorLogging:Ljava/lang/Boolean;

    const-string v0, "disableAppLaunchEvent"

    .line 94
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableAppLaunchEvent:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableAppLaunchEvent:Ljava/lang/Boolean;

    const-string v0, "disableAnimations"

    .line 97
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableAnimations:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableAnimations:Ljava/lang/Boolean;

    const-string v0, "notificationIcon"

    .line 100
    const-class v1, Ljava/lang/Integer;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->notificationIcon:Ljava/lang/Integer;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Integer;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->notificationIcon:Ljava/lang/Integer;

    const-string v0, "largeNotificationIcon"

    .line 103
    const-class v1, Ljava/lang/Integer;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->largeNotificationIcon:Ljava/lang/Integer;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Integer;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->largeNotificationIcon:Ljava/lang/Integer;

    const-string v0, "notificationSound"

    .line 106
    const-class v1, Ljava/lang/Integer;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->notificationSound:Ljava/lang/Integer;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Integer;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->notificationSound:Ljava/lang/Integer;

    const-string v0, "font"

    .line 109
    const-class v1, Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->fontPath:Ljava/lang/String;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->fontPath:Ljava/lang/String;

    const-string v0, "sdkType"

    .line 111
    const-class v1, Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->sdkType:Ljava/lang/String;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->sdkType:Ljava/lang/String;

    const-string v0, "pluginVersion"

    .line 113
    const-class v1, Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->pluginVersion:Ljava/lang/String;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->pluginVersion:Ljava/lang/String;

    const-string v0, "runtimeVersion"

    .line 115
    const-class v1, Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->runtimeVersion:Ljava/lang/String;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->runtimeVersion:Ljava/lang/String;

    const-string v0, "supportNotificationChannelId"

    .line 117
    const-class v1, Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->supportNotificationChannelId:Ljava/lang/String;

    .line 118
    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Ljava/lang/String;

    iput-object p1, p0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->supportNotificationChannelId:Ljava/lang/String;

    return-object p0
.end method

.method public build()Lcom/helpshift/configuration/dto/RootInstallConfig;
    .registers 21

    move-object/from16 v0, p0

    .line 124
    new-instance v18, Lcom/helpshift/configuration/dto/RootInstallConfig;

    move-object/from16 v1, v18

    iget-object v2, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableInAppNotification:Ljava/lang/Boolean;

    iget-object v3, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableDefaultFallbackLanguage:Ljava/lang/Boolean;

    iget-object v4, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableInboxPolling:Ljava/lang/Boolean;

    iget-object v5, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->enableNotificationMute:Ljava/lang/Boolean;

    iget-object v6, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableHelpshiftBranding:Ljava/lang/Boolean;

    iget-object v7, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableAnimations:Ljava/lang/Boolean;

    iget-object v8, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableErrorLogging:Ljava/lang/Boolean;

    iget-object v9, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->disableAppLaunchEvent:Ljava/lang/Boolean;

    iget-object v10, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->notificationIcon:Ljava/lang/Integer;

    iget-object v11, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->largeNotificationIcon:Ljava/lang/Integer;

    iget-object v12, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->notificationSound:Ljava/lang/Integer;

    iget-object v13, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->fontPath:Ljava/lang/String;

    iget-object v14, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->sdkType:Ljava/lang/String;

    iget-object v15, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->pluginVersion:Ljava/lang/String;

    move-object/from16 v19, v1

    iget-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->runtimeVersion:Ljava/lang/String;

    move-object/from16 v16, v1

    iget-object v1, v0, Lcom/helpshift/configuration/dto/RootInstallConfig$RootInstallConfigBuilder;->supportNotificationChannelId:Ljava/lang/String;

    move-object/from16 v17, v1

    move-object/from16 v1, v19

    invoke-direct/range {v1 .. v17}, Lcom/helpshift/configuration/dto/RootInstallConfig;-><init>(Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Integer;Ljava/lang/Integer;Ljava/lang/Integer;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-object v18
.end method
