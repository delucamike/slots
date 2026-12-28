###### Class com.helpshift.common.platform.Device (com.helpshift.common.platform.Device)
.class public interface abstract Lcom/helpshift/common/platform/Device;
.super Ljava/lang/Object;
.source "Device.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/common/platform/Device$PermissionType;,
        Lcom/helpshift/common/platform/Device$PermissionState;
    }
.end annotation


# virtual methods
.method public abstract changeLocale(Ljava/util/Locale;)V
.end method

.method public abstract checkPermission(Lcom/helpshift/common/platform/Device$PermissionType;)Lcom/helpshift/common/platform/Device$PermissionState;
.end method

.method public abstract getAndroidId()Ljava/lang/String;
.end method

.method public abstract getApiVersion()Ljava/lang/String;
.end method

.method public abstract getAppIdentifier()Ljava/lang/String;
.end method

.method public abstract getAppName()Ljava/lang/String;
.end method

.method public abstract getAppVersion()Ljava/lang/String;
.end method

.method public abstract getBatteryLevel()Ljava/lang/String;
.end method

.method public abstract getBatteryStatus()Ljava/lang/String;
.end method

.method public abstract getCarrierName()Ljava/lang/String;
.end method

.method public abstract getDeviceId()Ljava/lang/String;
.end method

.method public abstract getDeviceModel()Ljava/lang/String;
.end method

.method public abstract getDiskSpace()Lcom/helpshift/meta/dto/DeviceDiskSpaceDTO;
.end method

.method public abstract getLanguage()Ljava/lang/String;
.end method

.method public abstract getLocale()Ljava/util/Locale;
.end method

.method public abstract getNetworkType()Ljava/lang/String;
.end method

.method public abstract getOSVersion()Ljava/lang/String;
.end method

.method public abstract getOSVersionNumber()I
.end method

.method public abstract getPlatformName()Ljava/lang/String;
.end method

.method public abstract getPushToken()Ljava/lang/String;
.end method

.method public abstract getRom()Ljava/lang/String;
.end method

.method public abstract getSDKVersion()Ljava/lang/String;
.end method

.method public abstract getSimCountryIso()Ljava/lang/String;
.end method

.method public abstract getTimeStamp()Ljava/lang/String;
.end method

.method public abstract getTimeZoneId()Ljava/lang/String;
.end method

.method public abstract getTimeZoneOffSet()J
.end method

.method public abstract is24HourFormat()Z
.end method

.method public abstract setPushToken(Ljava/lang/String;)V
.end method

###### Class com.helpshift.common.platform.Device.PermissionState (com.helpshift.common.platform.Device$PermissionState)
.class public final enum Lcom/helpshift/common/platform/Device$PermissionState;
.super Ljava/lang/Enum;
.source "Device.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/platform/Device;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "PermissionState"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/helpshift/common/platform/Device$PermissionState;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/helpshift/common/platform/Device$PermissionState;

.field public static final enum AVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

.field public static final enum REQUESTABLE:Lcom/helpshift/common/platform/Device$PermissionState;

.field public static final enum UNAVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;


# direct methods
.method static constructor <clinit>()V
    .registers 5

    .line 66
    new-instance v0, Lcom/helpshift/common/platform/Device$PermissionState;

    const-string v1, "AVAILABLE"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/helpshift/common/platform/Device$PermissionState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/platform/Device$PermissionState;->AVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    .line 67
    new-instance v0, Lcom/helpshift/common/platform/Device$PermissionState;

    const-string v1, "UNAVAILABLE"

    const/4 v3, 0x1

    invoke-direct {v0, v1, v3}, Lcom/helpshift/common/platform/Device$PermissionState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/platform/Device$PermissionState;->UNAVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    .line 68
    new-instance v0, Lcom/helpshift/common/platform/Device$PermissionState;

    const-string v1, "REQUESTABLE"

    const/4 v4, 0x2

    invoke-direct {v0, v1, v4}, Lcom/helpshift/common/platform/Device$PermissionState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/platform/Device$PermissionState;->REQUESTABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    const/4 v0, 0x3

    .line 65
    new-array v0, v0, [Lcom/helpshift/common/platform/Device$PermissionState;

    sget-object v1, Lcom/helpshift/common/platform/Device$PermissionState;->AVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    aput-object v1, v0, v2

    sget-object v1, Lcom/helpshift/common/platform/Device$PermissionState;->UNAVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    aput-object v1, v0, v3

    sget-object v1, Lcom/helpshift/common/platform/Device$PermissionState;->REQUESTABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    aput-object v1, v0, v4

    sput-object v0, Lcom/helpshift/common/platform/Device$PermissionState;->$VALUES:[Lcom/helpshift/common/platform/Device$PermissionState;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 65
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/helpshift/common/platform/Device$PermissionState;
    .registers 2

    .line 65
    const-class v0, Lcom/helpshift/common/platform/Device$PermissionState;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/helpshift/common/platform/Device$PermissionState;

    return-object p0
.end method

.method public static values()[Lcom/helpshift/common/platform/Device$PermissionState;
    .registers 1

    .line 65
    sget-object v0, Lcom/helpshift/common/platform/Device$PermissionState;->$VALUES:[Lcom/helpshift/common/platform/Device$PermissionState;

    invoke-virtual {v0}, [Lcom/helpshift/common/platform/Device$PermissionState;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/helpshift/common/platform/Device$PermissionState;

    return-object v0
.end method

###### Class com.helpshift.common.platform.Device.PermissionType (com.helpshift.common.platform.Device$PermissionType)
.class public final enum Lcom/helpshift/common/platform/Device$PermissionType;
.super Ljava/lang/Enum;
.source "Device.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/platform/Device;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "PermissionType"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/helpshift/common/platform/Device$PermissionType;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/helpshift/common/platform/Device$PermissionType;

.field public static final enum READ_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;

.field public static final enum WRITE_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;


# direct methods
.method static constructor <clinit>()V
    .registers 4

    .line 72
    new-instance v0, Lcom/helpshift/common/platform/Device$PermissionType;

    const-string v1, "READ_STORAGE"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/helpshift/common/platform/Device$PermissionType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/platform/Device$PermissionType;->READ_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;

    .line 73
    new-instance v0, Lcom/helpshift/common/platform/Device$PermissionType;

    const-string v1, "WRITE_STORAGE"

    const/4 v3, 0x1

    invoke-direct {v0, v1, v3}, Lcom/helpshift/common/platform/Device$PermissionType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/platform/Device$PermissionType;->WRITE_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;

    const/4 v0, 0x2

    .line 71
    new-array v0, v0, [Lcom/helpshift/common/platform/Device$PermissionType;

    sget-object v1, Lcom/helpshift/common/platform/Device$PermissionType;->READ_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;

    aput-object v1, v0, v2

    sget-object v1, Lcom/helpshift/common/platform/Device$PermissionType;->WRITE_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;

    aput-object v1, v0, v3

    sput-object v0, Lcom/helpshift/common/platform/Device$PermissionType;->$VALUES:[Lcom/helpshift/common/platform/Device$PermissionType;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 71
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/helpshift/common/platform/Device$PermissionType;
    .registers 2

    .line 71
    const-class v0, Lcom/helpshift/common/platform/Device$PermissionType;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/helpshift/common/platform/Device$PermissionType;

    return-object p0
.end method

.method public static values()[Lcom/helpshift/common/platform/Device$PermissionType;
    .registers 1

    .line 71
    sget-object v0, Lcom/helpshift/common/platform/Device$PermissionType;->$VALUES:[Lcom/helpshift/common/platform/Device$PermissionType;

    invoke-virtual {v0}, [Lcom/helpshift/common/platform/Device$PermissionType;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/helpshift/common/platform/Device$PermissionType;

    return-object v0
.end method
