###### Class com.helpshift.common.platform.AndroidDevice (com.helpshift.common.platform.AndroidDevice)
.class public Lcom/helpshift/common/platform/AndroidDevice;
.super Ljava/lang/Object;
.source "AndroidDevice.java"

# interfaces
.implements Lcom/helpshift/common/platform/Device;


# static fields
.field public static final KEY_DEVICE_ID:Ljava/lang/String; = "key_support_device_id"

.field private static final KEY_PUSH_TOKEN:Ljava/lang/String; = "key_push_token"


# instance fields
.field private backupDAO:Lcom/helpshift/common/dao/BackupDAO;

.field private cacheDeviceId:Ljava/lang/String;

.field private cachedPushToken:Ljava/lang/String;

.field private final context:Landroid/content/Context;

.field private kvStore:Lcom/helpshift/common/platform/KVStore;


# direct methods
.method constructor <init>(Landroid/content/Context;Lcom/helpshift/common/platform/KVStore;Lcom/helpshift/common/dao/BackupDAO;)V
    .registers 4

    .line 46
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 47
    iput-object p1, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    .line 48
    iput-object p2, p0, Lcom/helpshift/common/platform/AndroidDevice;->kvStore:Lcom/helpshift/common/platform/KVStore;

    .line 49
    iput-object p3, p0, Lcom/helpshift/common/platform/AndroidDevice;->backupDAO:Lcom/helpshift/common/dao/BackupDAO;

    return-void
.end method

.method private checkStoragePermissions(Ljava/lang/String;)Lcom/helpshift/common/platform/Device$PermissionState;
    .registers 4

    .line 333
    invoke-virtual {p0}, Lcom/helpshift/common/platform/AndroidDevice;->getOSVersionNumber()I

    move-result v0

    const/16 v1, 0x13

    if-ge v0, v1, :cond_b

    .line 335
    sget-object p1, Lcom/helpshift/common/platform/Device$PermissionState;->AVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    goto :goto_2a

    .line 338
    :cond_b
    iget-object v1, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-static {v1, p1}, Lcom/helpshift/util/ApplicationUtil;->isPermissionGranted(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_16

    .line 339
    sget-object p1, Lcom/helpshift/common/platform/Device$PermissionState;->AVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    goto :goto_2a

    :cond_16
    const/16 v1, 0x17

    if-ge v0, v1, :cond_1d

    .line 343
    sget-object p1, Lcom/helpshift/common/platform/Device$PermissionState;->UNAVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    goto :goto_2a

    .line 346
    :cond_1d
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    .line 347
    invoke-static {v0, p1}, Lcom/helpshift/support/util/PermissionUtil;->hasPermissionInManifest(Landroid/content/Context;Ljava/lang/String;)Z

    move-result p1

    if-eqz p1, :cond_28

    .line 349
    sget-object p1, Lcom/helpshift/common/platform/Device$PermissionState;->REQUESTABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    goto :goto_2a

    .line 352
    :cond_28
    sget-object p1, Lcom/helpshift/common/platform/Device$PermissionState;->UNAVAILABLE:Lcom/helpshift/common/platform/Device$PermissionState;

    :goto_2a
    return-object p1
.end method


# virtual methods
.method public changeLocale(Ljava/util/Locale;)V
    .registers 5

    .line 233
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    .line 234
    invoke-virtual {v0}, Landroid/content/res/Resources;->getDisplayMetrics()Landroid/util/DisplayMetrics;

    move-result-object v1

    .line 235
    invoke-virtual {v0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object v2

    .line 236
    iput-object p1, v2, Landroid/content/res/Configuration;->locale:Ljava/util/Locale;

    .line 237
    invoke-virtual {v0, v2, v1}, Landroid/content/res/Resources;->updateConfiguration(Landroid/content/res/Configuration;Landroid/util/DisplayMetrics;)V

    return-void
.end method

.method public checkPermission(Lcom/helpshift/common/platform/Device$PermissionType;)Lcom/helpshift/common/platform/Device$PermissionState;
    .registers 3

    .line 208
    sget-object v0, Lcom/helpshift/common/platform/AndroidDevice$1;->$SwitchMap$com$helpshift$common$platform$Device$PermissionType:[I

    invoke-virtual {p1}, Lcom/helpshift/common/platform/Device$PermissionType;->ordinal()I

    move-result p1

    aget p1, v0, p1

    packed-switch p1, :pswitch_data_1c

    const/4 p1, 0x0

    goto :goto_1a

    :pswitch_d
    const-string p1, "android.permission.WRITE_EXTERNAL_STORAGE"

    .line 213
    invoke-direct {p0, p1}, Lcom/helpshift/common/platform/AndroidDevice;->checkStoragePermissions(Ljava/lang/String;)Lcom/helpshift/common/platform/Device$PermissionState;

    move-result-object p1

    goto :goto_1a

    :pswitch_14
    const-string p1, "android.permission.READ_EXTERNAL_STORAGE"

    .line 210
    invoke-direct {p0, p1}, Lcom/helpshift/common/platform/AndroidDevice;->checkStoragePermissions(Ljava/lang/String;)Lcom/helpshift/common/platform/Device$PermissionState;

    move-result-object p1

    :goto_1a
    return-object p1

    nop

    :pswitch_data_1c
    .packed-switch 0x1
        :pswitch_14
        :pswitch_d
    .end packed-switch
.end method

.method public getAndroidId()Ljava/lang/String;
    .registers 4

    .line 310
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object v0

    const-string v1, "android_id"

    invoke-static {v0, v1}, Landroid/provider/Settings$Secure;->getString(Landroid/content/ContentResolver;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0
    :try_end_c
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_c} :catch_d

    goto :goto_16

    :catch_d
    move-exception v0

    const-string v1, "AndroidDevice"

    const-string v2, "Exception while getting android_id"

    .line 314
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    const/4 v0, 0x0

    :goto_16
    return-object v0
.end method

.method public getApiVersion()Ljava/lang/String;
    .registers 2

    const-string v0, "3"

    return-object v0
.end method

.method public getAppIdentifier()Ljava/lang/String;
    .registers 2

    .line 84
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getAppName()Ljava/lang/String;
    .registers 2

    .line 79
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-static {v0}, Lcom/helpshift/util/ApplicationUtil;->getApplicationName(Landroid/content/Context;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getAppVersion()Ljava/lang/String;
    .registers 2

    .line 74
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-static {v0}, Lcom/helpshift/util/ApplicationUtil;->getApplicationVersion(Landroid/content/Context;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getBatteryLevel()Ljava/lang/String;
    .registers 5

    .line 159
    new-instance v0, Landroid/content/IntentFilter;

    const-string v1, "android.intent.action.BATTERY_CHANGED"

    invoke-direct {v0, v1}, Landroid/content/IntentFilter;-><init>(Ljava/lang/String;)V

    .line 160
    iget-object v1, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    const/4 v2, 0x0

    invoke-virtual {v1, v2, v0}, Landroid/content/Context;->registerReceiver(Landroid/content/BroadcastReceiver;Landroid/content/IntentFilter;)Landroid/content/Intent;

    move-result-object v0

    if-nez v0, :cond_13

    const-string v0, ""

    return-object v0

    :cond_13
    const-string v1, "level"

    const/4 v2, -0x1

    .line 166
    invoke-virtual {v0, v1, v2}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v1

    const-string v3, "scale"

    .line 167
    invoke-virtual {v0, v3, v2}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v0

    int-to-float v1, v1

    int-to-float v0, v0

    div-float/2addr v1, v0

    const/high16 v0, 0x42c80000    # 100.0f

    mul-float v1, v1, v0

    float-to-int v0, v1

    .line 169
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v0, "%"

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getBatteryStatus()Ljava/lang/String;
    .registers 4

    .line 144
    new-instance v0, Landroid/content/IntentFilter;

    const-string v1, "android.intent.action.BATTERY_CHANGED"

    invoke-direct {v0, v1}, Landroid/content/IntentFilter;-><init>(Ljava/lang/String;)V

    .line 145
    iget-object v1, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    const/4 v2, 0x0

    invoke-virtual {v1, v2, v0}, Landroid/content/Context;->registerReceiver(Landroid/content/BroadcastReceiver;Landroid/content/IntentFilter;)Landroid/content/Intent;

    move-result-object v0

    if-nez v0, :cond_13

    const-string v0, "Not charging"

    return-object v0

    :cond_13
    const-string v1, "status"

    const/4 v2, -0x1

    .line 151
    invoke-virtual {v0, v1, v2}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result v0

    const/4 v1, 0x2

    if-eq v0, v1, :cond_23

    const/4 v1, 0x5

    if-ne v0, v1, :cond_21

    goto :goto_23

    :cond_21
    const/4 v0, 0x0

    goto :goto_24

    :cond_23
    :goto_23
    const/4 v0, 0x1

    :goto_24
    if-eqz v0, :cond_29

    const-string v0, "Charging"

    goto :goto_2b

    :cond_29
    const-string v0, "Not charging"

    :goto_2b
    return-object v0
.end method

.method public getCarrierName()Ljava/lang/String;
    .registers 3

    .line 116
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    const-string v1, "phone"

    invoke-virtual {v0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/telephony/TelephonyManager;

    if-nez v0, :cond_f

    const-string v0, ""

    goto :goto_13

    .line 117
    :cond_f
    invoke-virtual {v0}, Landroid/telephony/TelephonyManager;->getNetworkOperatorName()Ljava/lang/String;

    move-result-object v0

    :goto_13
    return-object v0
.end method

.method public getDeviceId()Ljava/lang/String;
    .registers 4

    .line 263
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    if-eqz v0, :cond_7

    .line 264
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    return-object v0

    .line 268
    :cond_7
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->kvStore:Lcom/helpshift/common/platform/KVStore;

    const-string v1, "key_support_device_id"

    invoke-interface {v0, v1}, Lcom/helpshift/common/platform/KVStore;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    .line 270
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_37

    .line 271
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->backupDAO:Lcom/helpshift/common/dao/BackupDAO;

    const-string v1, "key_support_device_id"

    invoke-interface {v0, v1}, Lcom/helpshift/common/dao/BackupDAO;->getValue(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    iput-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    .line 273
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_40

    .line 274
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->kvStore:Lcom/helpshift/common/platform/KVStore;

    const-string v1, "key_support_device_id"

    iget-object v2, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/common/platform/KVStore;->setString(Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_40

    .line 279
    :cond_37
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->backupDAO:Lcom/helpshift/common/dao/BackupDAO;

    const-string v1, "key_support_device_id"

    iget-object v2, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/common/dao/BackupDAO;->storeValue(Ljava/lang/String;Ljava/io/Serializable;)V

    .line 284
    :cond_40
    :goto_40
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_64

    .line 285
    invoke-static {}, Ljava/util/UUID;->randomUUID()Ljava/util/UUID;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/UUID;->toString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    .line 286
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->kvStore:Lcom/helpshift/common/platform/KVStore;

    const-string v1, "key_support_device_id"

    iget-object v2, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/common/platform/KVStore;->setString(Ljava/lang/String;Ljava/lang/String;)V

    .line 287
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->backupDAO:Lcom/helpshift/common/dao/BackupDAO;

    const-string v1, "key_support_device_id"

    iget-object v2, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/common/dao/BackupDAO;->storeValue(Ljava/lang/String;Ljava/io/Serializable;)V

    .line 289
    :cond_64
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cacheDeviceId:Ljava/lang/String;

    return-object v0
.end method

.method public getDeviceModel()Ljava/lang/String;
    .registers 2

    .line 94
    sget-object v0, Landroid/os/Build;->MODEL:Ljava/lang/String;

    return-object v0
.end method

.method public getDiskSpace()Lcom/helpshift/meta/dto/DeviceDiskSpaceDTO;
    .registers 11

    .line 177
    new-instance v0, Landroid/os/StatFs;

    invoke-static {}, Landroid/os/Environment;->getDataDirectory()Ljava/io/File;

    move-result-object v1

    invoke-virtual {v1}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Landroid/os/StatFs;-><init>(Ljava/lang/String;)V

    .line 178
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    const-wide/high16 v2, 0x4059000000000000L    # 100.0

    const-wide/high16 v4, 0x41d0000000000000L    # 1.073741824E9

    const/16 v6, 0x12

    if-lt v1, v6, :cond_54

    .line 179
    invoke-virtual {v0}, Landroid/os/StatFs;->getAvailableBlocksLong()J

    move-result-wide v6

    long-to-double v6, v6

    .line 180
    invoke-virtual {v0}, Landroid/os/StatFs;->getBlockSizeLong()J

    move-result-wide v8

    long-to-double v8, v8

    invoke-static {v6, v7}, Ljava/lang/Double;->isNaN(D)Z

    invoke-static {v8, v9}, Ljava/lang/Double;->isNaN(D)Z

    mul-double v6, v6, v8

    div-double/2addr v6, v4

    mul-double v6, v6, v2

    .line 181
    invoke-static {v6, v7}, Ljava/lang/Math;->round(D)J

    move-result-wide v6

    long-to-double v6, v6

    invoke-static {v6, v7}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v6, v2

    .line 183
    invoke-virtual {v0}, Landroid/os/StatFs;->getBlockCountLong()J

    move-result-wide v8

    long-to-double v8, v8

    .line 184
    invoke-virtual {v0}, Landroid/os/StatFs;->getBlockSizeLong()J

    move-result-wide v0

    long-to-double v0, v0

    invoke-static {v8, v9}, Ljava/lang/Double;->isNaN(D)Z

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    mul-double v8, v8, v0

    div-double/2addr v8, v4

    mul-double v8, v8, v2

    .line 185
    invoke-static {v8, v9}, Ljava/lang/Math;->round(D)J

    move-result-wide v0

    long-to-double v0, v0

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v0, v2

    goto :goto_90

    .line 189
    :cond_54
    invoke-virtual {v0}, Landroid/os/StatFs;->getAvailableBlocks()I

    move-result v1

    int-to-double v6, v1

    .line 190
    invoke-virtual {v0}, Landroid/os/StatFs;->getBlockSize()I

    move-result v1

    int-to-double v8, v1

    invoke-static {v6, v7}, Ljava/lang/Double;->isNaN(D)Z

    invoke-static {v8, v9}, Ljava/lang/Double;->isNaN(D)Z

    mul-double v6, v6, v8

    div-double/2addr v6, v4

    mul-double v6, v6, v2

    .line 191
    invoke-static {v6, v7}, Ljava/lang/Math;->round(D)J

    move-result-wide v6

    long-to-double v6, v6

    invoke-static {v6, v7}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v6, v2

    .line 193
    invoke-virtual {v0}, Landroid/os/StatFs;->getBlockCount()I

    move-result v1

    int-to-double v8, v1

    .line 194
    invoke-virtual {v0}, Landroid/os/StatFs;->getBlockSize()I

    move-result v0

    int-to-double v0, v0

    invoke-static {v8, v9}, Ljava/lang/Double;->isNaN(D)Z

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    mul-double v8, v8, v0

    div-double/2addr v8, v4

    mul-double v8, v8, v2

    .line 195
    invoke-static {v8, v9}, Ljava/lang/Math;->round(D)J

    move-result-wide v0

    long-to-double v0, v0

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v0, v2

    .line 197
    :goto_90
    new-instance v2, Lcom/helpshift/meta/dto/DeviceDiskSpaceDTO;

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3, v0, v1}, Ljava/lang/StringBuilder;->append(D)Ljava/lang/StringBuilder;

    const-string v0, " GB"

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1, v6, v7}, Ljava/lang/StringBuilder;->append(D)Ljava/lang/StringBuilder;

    const-string v3, " GB"

    invoke-virtual {v1, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    const/4 v3, 0x0

    invoke-direct {v2, v0, v1, v3, v3}, Lcom/helpshift/meta/dto/DeviceDiskSpaceDTO;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-object v2
.end method

.method public getLanguage()Ljava/lang/String;
    .registers 2

    .line 89
    invoke-static {}, Ljava/util/Locale;->getDefault()Ljava/util/Locale;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/Locale;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getLocale()Ljava/util/Locale;
    .registers 4

    .line 221
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    .line 222
    invoke-virtual {v0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object v0

    .line 223
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v2, 0x18

    if-lt v1, v2, :cond_1a

    .line 224
    invoke-virtual {v0}, Landroid/content/res/Configuration;->getLocales()Landroid/os/LocaleList;

    move-result-object v0

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/os/LocaleList;->get(I)Ljava/util/Locale;

    move-result-object v0

    return-object v0

    .line 227
    :cond_1a
    iget-object v0, v0, Landroid/content/res/Configuration;->locale:Ljava/util/Locale;

    return-object v0
.end method

.method public getNetworkType()Ljava/lang/String;
    .registers 4

    const/4 v0, 0x0

    .line 124
    :try_start_1
    iget-object v1, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    const-string v2, "connectivity"

    invoke-virtual {v1, v2}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/net/ConnectivityManager;

    if-eqz v1, :cond_18

    .line 126
    invoke-virtual {v1}, Landroid/net/ConnectivityManager;->getActiveNetworkInfo()Landroid/net/NetworkInfo;

    move-result-object v1

    if-eqz v1, :cond_18

    .line 128
    invoke-virtual {v1}, Landroid/net/NetworkInfo;->getTypeName()Ljava/lang/String;

    move-result-object v1
    :try_end_17
    .catch Ljava/lang/SecurityException; {:try_start_1 .. :try_end_17} :catch_18

    move-object v0, v1

    :catch_18
    :cond_18
    if-nez v0, :cond_1c

    const-string v0, "Unknown"

    :cond_1c
    return-object v0
.end method

.method public getOSVersion()Ljava/lang/String;
    .registers 2

    .line 64
    sget-object v0, Landroid/os/Build$VERSION;->RELEASE:Ljava/lang/String;

    return-object v0
.end method

.method public getOSVersionNumber()I
    .registers 2

    .line 69
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    return v0
.end method

.method public getPlatformName()Ljava/lang/String;
    .registers 2

    const-string v0, "Android"

    return-object v0
.end method

.method public getPushToken()Ljava/lang/String;
    .registers 3

    .line 294
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cachedPushToken:Ljava/lang/String;

    if-nez v0, :cond_e

    .line 295
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->kvStore:Lcom/helpshift/common/platform/KVStore;

    const-string v1, "key_push_token"

    invoke-interface {v0, v1}, Lcom/helpshift/common/platform/KVStore;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cachedPushToken:Ljava/lang/String;

    .line 297
    :cond_e
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->cachedPushToken:Ljava/lang/String;

    return-object v0
.end method

.method public getRom()Ljava/lang/String;
    .registers 3

    .line 99
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "os.version"

    invoke-static {v1}, Ljava/lang/System;->getProperty(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, ":"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v1, Landroid/os/Build;->FINGERPRINT:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getSDKVersion()Ljava/lang/String;
    .registers 2

    const-string v0, "7.6.3"

    return-object v0
.end method

.method public getSimCountryIso()Ljava/lang/String;
    .registers 3

    .line 104
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    const-string v1, "phone"

    invoke-virtual {v0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/telephony/TelephonyManager;

    if-nez v0, :cond_f

    const-string v0, ""

    goto :goto_13

    .line 105
    :cond_f
    invoke-virtual {v0}, Landroid/telephony/TelephonyManager;->getSimCountryIso()Ljava/lang/String;

    move-result-object v0

    :goto_13
    return-object v0
.end method

.method public getTimeStamp()Ljava/lang/String;
    .registers 4

    .line 110
    new-instance v0, Ljava/text/SimpleDateFormat;

    const-string v1, "yyyy-MM-dd\'T\'HH:mm:ss.SSS\'Z\'"

    sget-object v2, Ljava/util/Locale;->ENGLISH:Ljava/util/Locale;

    invoke-direct {v0, v1, v2}, Ljava/text/SimpleDateFormat;-><init>(Ljava/lang/String;Ljava/util/Locale;)V

    new-instance v1, Ljava/util/Date;

    invoke-direct {v1}, Ljava/util/Date;-><init>()V

    .line 111
    invoke-virtual {v0, v1}, Ljava/text/SimpleDateFormat;->format(Ljava/util/Date;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getTimeZoneId()Ljava/lang/String;
    .registers 2

    .line 247
    invoke-static {}, Ljava/util/TimeZone;->getDefault()Ljava/util/TimeZone;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/TimeZone;->getID()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public getTimeZoneOffSet()J
    .registers 3

    .line 252
    new-instance v0, Ljava/util/GregorianCalendar;

    invoke-direct {v0}, Ljava/util/GregorianCalendar;-><init>()V

    .line 253
    invoke-virtual {v0}, Ljava/util/Calendar;->getTimeZone()Ljava/util/TimeZone;

    move-result-object v0

    .line 257
    invoke-virtual {v0}, Ljava/util/TimeZone;->getRawOffset()I

    move-result v1

    invoke-virtual {v0}, Ljava/util/TimeZone;->getDSTSavings()I

    move-result v0

    add-int/2addr v1, v0

    int-to-long v0, v1

    return-wide v0
.end method

.method public is24HourFormat()Z
    .registers 2

    .line 242
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->context:Landroid/content/Context;

    invoke-static {v0}, Landroid/text/format/DateFormat;->is24HourFormat(Landroid/content/Context;)Z

    move-result v0

    return v0
.end method

.method public setPushToken(Ljava/lang/String;)V
    .registers 4

    .line 302
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->kvStore:Lcom/helpshift/common/platform/KVStore;

    const-string v1, "key_push_token"

    invoke-interface {v0, v1, p1}, Lcom/helpshift/common/platform/KVStore;->setString(Ljava/lang/String;Ljava/lang/String;)V

    .line 303
    iput-object p1, p0, Lcom/helpshift/common/platform/AndroidDevice;->cachedPushToken:Ljava/lang/String;

    return-void
.end method

.method updateDeviceIdInBackupDAO()V
    .registers 4

    .line 324
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidDevice;->kvStore:Lcom/helpshift/common/platform/KVStore;

    const-string v1, "key_support_device_id"

    invoke-interface {v0, v1}, Lcom/helpshift/common/platform/KVStore;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 325
    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_15

    .line 327
    iget-object v1, p0, Lcom/helpshift/common/platform/AndroidDevice;->backupDAO:Lcom/helpshift/common/dao/BackupDAO;

    const-string v2, "key_support_device_id"

    invoke-interface {v1, v2, v0}, Lcom/helpshift/common/dao/BackupDAO;->storeValue(Ljava/lang/String;Ljava/io/Serializable;)V

    :cond_15
    return-void
.end method

###### Class com.helpshift.common.platform.AndroidDevice.AnonymousClass1 (com.helpshift.common.platform.AndroidDevice$1)
.class synthetic Lcom/helpshift/common/platform/AndroidDevice$1;
.super Ljava/lang/Object;
.source "AndroidDevice.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/platform/AndroidDevice;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$common$platform$Device$PermissionType:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 208
    invoke-static {}, Lcom/helpshift/common/platform/Device$PermissionType;->values()[Lcom/helpshift/common/platform/Device$PermissionType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/common/platform/AndroidDevice$1;->$SwitchMap$com$helpshift$common$platform$Device$PermissionType:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/common/platform/AndroidDevice$1;->$SwitchMap$com$helpshift$common$platform$Device$PermissionType:[I

    sget-object v1, Lcom/helpshift/common/platform/Device$PermissionType;->READ_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;

    invoke-virtual {v1}, Lcom/helpshift/common/platform/Device$PermissionType;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/common/platform/AndroidDevice$1;->$SwitchMap$com$helpshift$common$platform$Device$PermissionType:[I

    sget-object v1, Lcom/helpshift/common/platform/Device$PermissionType;->WRITE_STORAGE:Lcom/helpshift/common/platform/Device$PermissionType;

    invoke-virtual {v1}, Lcom/helpshift/common/platform/Device$PermissionType;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    return-void
.end method
