###### Class com.kochava.base.c (com.kochava.base.c)
.class final Lcom/kochava/base/c;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/kochava/base/c$c;,
        Lcom/kochava/base/c$b;,
        Lcom/kochava/base/c$a;
    }
.end annotation


# static fields
.field static final a:[Lcom/kochava/base/c;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# instance fields
.field final b:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field private final c:I
    .annotation build Landroid/support/annotation/IntRange;
        from = -0x1L
    .end annotation
.end field

.field private final d:[I
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private final e:[I
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .registers 16

    const/16 v0, 0x2c

    new-array v0, v0, [Lcom/kochava/base/c;

    new-instance v1, Lcom/kochava/base/c;

    const-string v2, "screen_brightness"

    const/4 v3, 0x5

    new-array v4, v3, [I

    fill-array-data v4, :array_2be

    const/16 v5, 0xf

    const/4 v6, 0x0

    invoke-direct {v1, v2, v5, v4, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/4 v2, 0x0

    aput-object v1, v0, v2

    new-instance v1, Lcom/kochava/base/c;

    const-string v4, "device_orientation"

    new-array v7, v3, [I

    fill-array-data v7, :array_2cc

    invoke-direct {v1, v4, v5, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/4 v4, 0x1

    aput-object v1, v0, v4

    new-instance v1, Lcom/kochava/base/c;

    const-string v7, "network_conn_type"

    new-array v8, v3, [I

    fill-array-data v8, :array_2da

    const/16 v9, 0x1e

    invoke-direct {v1, v7, v9, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/4 v7, 0x2

    aput-object v1, v0, v7

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "volume"

    new-array v10, v3, [I

    fill-array-data v10, :array_2e8

    const/16 v11, 0xa

    invoke-direct {v1, v8, v11, v10, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/4 v8, 0x3

    aput-object v1, v0, v8

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "ssid"

    new-array v10, v3, [I

    fill-array-data v10, :array_2f6

    const/16 v12, 0x3c

    invoke-direct {v1, v8, v12, v10, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/4 v8, 0x4

    aput-object v1, v0, v8

    new-instance v1, Lcom/kochava/base/c;

    const-string v10, "bssid"

    new-array v13, v3, [I

    fill-array-data v13, :array_304

    invoke-direct {v1, v10, v12, v13, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    aput-object v1, v0, v3

    new-instance v1, Lcom/kochava/base/c;

    const-string v10, "carrier_name"

    new-array v13, v3, [I

    fill-array-data v13, :array_312

    invoke-direct {v1, v10, v12, v13, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/4 v10, 0x6

    aput-object v1, v0, v10

    new-instance v1, Lcom/kochava/base/c;

    const-string v13, "adid"

    new-array v14, v7, [I

    fill-array-data v14, :array_320

    const/4 v15, -0x1

    invoke-direct {v1, v13, v15, v14, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/4 v13, 0x7

    aput-object v1, v0, v13

    new-instance v1, Lcom/kochava/base/c;

    const-string v13, "fire_adid"

    new-array v14, v7, [I

    fill-array-data v14, :array_328

    invoke-direct {v1, v13, v15, v14, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v13, 0x8

    aput-object v1, v0, v13

    new-instance v1, Lcom/kochava/base/c;

    const-string v14, "platform"

    new-array v8, v4, [I

    aput v2, v8, v2

    invoke-direct {v1, v14, v15, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v8, 0x9

    aput-object v1, v0, v8

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "device"

    new-array v14, v3, [I

    fill-array-data v14, :array_330

    invoke-direct {v1, v8, v15, v14, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    aput-object v1, v0, v11

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "disp_h"

    new-array v11, v3, [I

    fill-array-data v11, :array_33e

    invoke-direct {v1, v8, v12, v11, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v8, 0xb

    aput-object v1, v0, v8

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "disp_w"

    new-array v11, v3, [I

    fill-array-data v11, :array_34c

    invoke-direct {v1, v8, v12, v11, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v8, 0xc

    aput-object v1, v0, v8

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "package"

    new-array v11, v7, [I

    fill-array-data v11, :array_35a

    invoke-direct {v1, v8, v15, v11, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v8, 0xd

    aput-object v1, v0, v8

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "installed_date"

    new-array v11, v4, [I

    aput v4, v11, v2

    invoke-direct {v1, v8, v15, v11, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v8, 0xe

    aput-object v1, v0, v8

    new-instance v1, Lcom/kochava/base/c;

    const-string v8, "app_version"

    new-array v11, v10, [I

    fill-array-data v11, :array_362

    invoke-direct {v1, v8, v15, v11, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "app_short_string"

    new-array v8, v10, [I

    fill-array-data v8, :array_372

    invoke-direct {v1, v5, v15, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x10

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "android_id"

    new-array v8, v7, [I

    fill-array-data v8, :array_382

    invoke-direct {v1, v5, v12, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x11

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "os_version"

    new-array v8, v10, [I

    fill-array-data v8, :array_38a

    invoke-direct {v1, v5, v15, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x12

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "device_limit_tracking"

    new-array v8, v7, [I

    fill-array-data v8, :array_39a

    invoke-direct {v1, v5, v15, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x13

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "fb_attribution_id"

    new-array v8, v4, [I

    aput v4, v8, v2

    invoke-direct {v1, v5, v15, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x14

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "ids"

    new-array v8, v7, [I

    fill-array-data v8, :array_3a2

    invoke-direct {v1, v5, v15, v6, v8}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x15

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "is_genuine"

    new-array v8, v7, [I

    fill-array-data v8, :array_3aa

    invoke-direct {v1, v5, v15, v8, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x16

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "language"

    new-array v7, v7, [I

    fill-array-data v7, :array_3b2

    invoke-direct {v1, v5, v12, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x17

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "screen_dpi"

    new-array v7, v3, [I

    fill-array-data v7, :array_3ba

    invoke-direct {v1, v5, v12, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x18

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "screen_inches"

    new-array v7, v4, [I

    aput v4, v7, v2

    invoke-direct {v1, v5, v12, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x19

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "manufacturer"

    new-array v7, v3, [I

    fill-array-data v7, :array_3c8

    invoke-direct {v1, v5, v15, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x1a

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "product_name"

    new-array v7, v3, [I

    fill-array-data v7, :array_3d6

    invoke-direct {v1, v5, v15, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x1b

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "architecture"

    new-array v7, v3, [I

    fill-array-data v7, :array_3e4

    invoke-direct {v1, v5, v15, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x1c

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "battery_status"

    new-array v7, v3, [I

    fill-array-data v7, :array_3f2

    invoke-direct {v1, v5, v12, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x1d

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "battery_level"

    new-array v7, v3, [I

    fill-array-data v7, :array_400

    invoke-direct {v1, v5, v12, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    aput-object v1, v0, v9

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "device_cores"

    new-array v7, v4, [I

    aput v4, v7, v2

    invoke-direct {v1, v5, v15, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x1f

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "signal_bars"

    new-array v7, v3, [I

    fill-array-data v7, :array_40e

    invoke-direct {v1, v5, v9, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x20

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "installer_package"

    new-array v7, v4, [I

    aput v4, v7, v2

    invoke-direct {v1, v5, v15, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x21

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "instant_app"

    new-array v7, v3, [I

    fill-array-data v7, :array_41c

    invoke-direct {v1, v5, v15, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x22

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "locale"

    new-array v7, v13, [I

    fill-array-data v7, :array_42a

    invoke-direct {v1, v5, v12, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x23

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "timezone"

    new-array v7, v13, [I

    fill-array-data v7, :array_43e

    invoke-direct {v1, v5, v12, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x24

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "bluetooth_name"

    new-array v7, v3, [I

    fill-array-data v7, :array_452

    invoke-direct {v1, v5, v9, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x25

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "connected_devices"

    new-array v7, v3, [I

    fill-array-data v7, :array_460

    invoke-direct {v1, v5, v9, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x26

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "capabilities"

    new-array v7, v3, [I

    fill-array-data v7, :array_46e

    invoke-direct {v1, v5, v15, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x27

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "ui_mode"

    new-array v7, v3, [I

    fill-array-data v7, :array_47c

    invoke-direct {v1, v5, v9, v7, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v5, 0x28

    aput-object v1, v0, v5

    new-instance v1, Lcom/kochava/base/c;

    const-string v5, "notifications_enabled"

    new-array v3, v3, [I

    fill-array-data v3, :array_48a

    invoke-direct {v1, v5, v9, v3, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v3, 0x29

    aput-object v1, v0, v3

    new-instance v1, Lcom/kochava/base/c;

    const-string v3, "install_referrer"

    new-array v5, v4, [I

    aput v4, v5, v2

    invoke-direct {v1, v3, v15, v5, v6}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v2, 0x2a

    aput-object v1, v0, v2

    new-instance v1, Lcom/kochava/base/c;

    const-string v2, "location"

    const/4 v3, 0x4

    new-array v3, v3, [I

    fill-array-data v3, :array_498

    invoke-direct {v1, v2, v4, v6, v3}, Lcom/kochava/base/c;-><init>(Ljava/lang/String;I[I[I)V

    const/16 v2, 0x2b

    aput-object v1, v0, v2

    sput-object v0, Lcom/kochava/base/c;->a:[Lcom/kochava/base/c;

    return-void

    nop

    :array_2be
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_2cc
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_2da
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_2e8
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_2f6
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_304
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_312
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_320
    .array-data 4
        0x1
        0x4
    .end array-data

    :array_328
    .array-data 4
        0x1
        0x4
    .end array-data

    :array_330
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_33e
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_34c
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_35a
    .array-data 4
        0x0
        0x1
    .end array-data

    :array_362
    .array-data 4
        0x1
        0x2
        0x3
        0x4
        0x8
        0x6
    .end array-data

    :array_372
    .array-data 4
        0x1
        0x2
        0x3
        0x4
        0x8
        0x6
    .end array-data

    :array_382
    .array-data 4
        0x1
        0x4
    .end array-data

    :array_38a
    .array-data 4
        0x1
        0x2
        0x3
        0x4
        0x8
        0x6
    .end array-data

    :array_39a
    .array-data 4
        0x1
        0x4
    .end array-data

    :array_3a2
    .array-data 4
        0x1
        0x4
    .end array-data

    :array_3aa
    .array-data 4
        0x1
        0x4
    .end array-data

    :array_3b2
    .array-data 4
        0x1
        0x4
    .end array-data

    :array_3ba
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_3c8
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_3d6
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_3e4
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_3f2
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_400
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_40e
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_41c
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_42a
    .array-data 4
        0x0
        0x1
        0x2
        0x3
        0x8
        0x6
        0x9
        0xa
    .end array-data

    :array_43e
    .array-data 4
        0x0
        0x1
        0x2
        0x3
        0x8
        0x6
        0x9
        0xa
    .end array-data

    :array_452
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_460
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_46e
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_47c
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_48a
    .array-data 4
        0x1
        0x2
        0x3
        0x8
        0x6
    .end array-data

    :array_498
    .array-data 4
        0x1
        0x2
        0x8
        0x6
    .end array-data
.end method

.method private constructor <init>(Ljava/lang/String;I[I[I)V
    .registers 10
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = -0x1L
        .end annotation
    .end param
    .param p3    # [I
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p4    # [I
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const-string v0, "DPT"

    const-string v1, "Data"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, ","

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iput-object p1, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    iput p2, p0, Lcom/kochava/base/c;->c:I

    iput-object p3, p0, Lcom/kochava/base/c;->d:[I

    iput-object p4, p0, Lcom/kochava/base/c;->e:[I

    return-void
.end method

.method private static A(Landroid/content/Context;)Ljava/lang/String;
    .registers 2
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Landroid/content/pm/PackageManager;->getInstallerPackageName(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static B(Landroid/content/Context;)Z
    .registers 1
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-static {p0}, Lcom/google/android/instantapps/InstantApps;->isInstantApp(Landroid/content/Context;)Z

    move-result p0

    return p0
.end method

.method private static C(Landroid/content/Context;)Ljava/lang/String;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/RequiresPermission;
        value = "android.permission.BLUETOOTH"
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "android.permission.BLUETOOTH"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->b(Landroid/content/Context;Ljava/lang/String;)Z

    move-result p0

    const/4 v0, 0x0

    if-nez p0, :cond_a

    return-object v0

    :cond_a
    invoke-static {}, Landroid/bluetooth/BluetoothAdapter;->getDefaultAdapter()Landroid/bluetooth/BluetoothAdapter;

    move-result-object p0

    if-eqz p0, :cond_1c

    invoke-virtual {p0}, Landroid/bluetooth/BluetoothAdapter;->isEnabled()Z

    move-result v1

    if-nez v1, :cond_17

    goto :goto_1c

    :cond_17
    invoke-virtual {p0}, Landroid/bluetooth/BluetoothAdapter;->getName()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :cond_1c
    :goto_1c
    return-object v0
.end method

.method private static D(Landroid/content/Context;)Lorg/json/JSONArray;
    .registers 7
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    :try_start_5
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v2, 0x12

    if-lt v1, v2, :cond_6a

    const-string v1, "bluetooth"

    invoke-virtual {p0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/bluetooth/BluetoothManager;

    if-nez p0, :cond_16

    return-object v0

    :cond_16
    new-instance v1, Ljava/util/ArrayList;

    invoke-direct {v1}, Ljava/util/ArrayList;-><init>()V

    const/4 v2, 0x7

    invoke-virtual {p0, v2}, Landroid/bluetooth/BluetoothManager;->getConnectedDevices(I)Ljava/util/List;

    move-result-object v2

    invoke-interface {v1, v2}, Ljava/util/List;->addAll(Ljava/util/Collection;)Z

    const/16 v2, 0x8

    invoke-virtual {p0, v2}, Landroid/bluetooth/BluetoothManager;->getConnectedDevices(I)Ljava/util/List;

    move-result-object p0

    invoke-interface {v1, p0}, Ljava/util/List;->addAll(Ljava/util/Collection;)Z

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p0

    :cond_30
    :goto_30
    invoke-interface {p0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_6a

    invoke-interface {p0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/bluetooth/BluetoothDevice;

    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "BT-LE: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Landroid/bluetooth/BluetoothDevice;->getName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_30

    invoke-virtual {v0, v1}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;
    :try_end_5a
    .catch Ljava/lang/Throwable; {:try_start_5 .. :try_end_5a} :catch_5b

    goto :goto_30

    :catch_5b
    move-exception p0

    const/4 v1, 0x4

    const-string v2, "DPT"

    const-string v3, "devicesBle"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    aput-object p0, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_6a
    return-object v0
.end method

.method private static E(Landroid/content/Context;)Lorg/json/JSONArray;
    .registers 10
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    const/4 v1, 0x0

    :try_start_6
    sget v2, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x10

    if-lt v2, v3, :cond_1e5

    const-string v2, "input"

    invoke-virtual {p0, v2}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/hardware/input/InputManager;

    if-eqz p0, :cond_1e5

    invoke-virtual {p0}, Landroid/hardware/input/InputManager;->getInputDeviceIds()[I

    move-result-object v2

    array-length v3, v2

    const/4 v4, 0x0

    :goto_1c
    if-ge v4, v3, :cond_1e5

    aget v5, v2, v4

    invoke-virtual {p0, v5}, Landroid/hardware/input/InputManager;->getInputDevice(I)Landroid/view/InputDevice;

    move-result-object v5

    invoke-virtual {v5}, Landroid/view/InputDevice;->isVirtual()Z

    move-result v6

    if-eqz v6, :cond_2c

    goto/16 :goto_1d3

    :cond_2c
    invoke-virtual {v5}, Landroid/view/InputDevice;->getSources()I

    move-result v6

    and-int/lit16 v7, v6, 0x4002

    const/16 v8, 0x4002

    if-ne v7, v8, :cond_54

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Stylus: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_54

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_54
    and-int/lit16 v7, v6, 0x201

    const/16 v8, 0x201

    if-ne v7, v8, :cond_78

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "D-pad: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_78

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_78
    and-int/lit16 v7, v6, 0x401

    const/16 v8, 0x401

    if-ne v7, v8, :cond_9c

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "GamePad: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_9c

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_9c
    const v7, 0x1000010

    and-int v8, v6, v7

    if-ne v8, v7, :cond_c1

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Joystick: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_c1

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_c1
    and-int/lit16 v7, v6, 0x101

    const/16 v8, 0x101

    if-ne v7, v8, :cond_ec

    invoke-virtual {v5}, Landroid/view/InputDevice;->getKeyboardType()I

    move-result v7

    const/4 v8, 0x2

    if-ne v7, v8, :cond_ec

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Keyboard: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_ec

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_ec
    and-int/lit16 v7, v6, 0x2002

    const/16 v8, 0x2002

    if-ne v7, v8, :cond_110

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Mouse: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_110

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_110
    const v7, 0x100008

    and-int v8, v6, v7

    if-ne v8, v7, :cond_135

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "TouchPad: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_135

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_135
    const v7, 0x10004

    and-int v8, v6, v7

    if-ne v8, v7, :cond_15a

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Trackball: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_15a

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_15a
    sget v7, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v8, 0x17

    if-lt v7, v8, :cond_185

    const v7, 0xc002

    and-int v8, v6, v7

    if-ne v8, v7, :cond_185

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Bluetooth Stylus "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_185

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_185
    sget v7, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v8, 0x1a

    if-lt v7, v8, :cond_1d3

    const v7, 0x20004

    and-int v8, v6, v7

    if-ne v8, v7, :cond_1b0

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Mouse Relative: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v0, v7}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v8

    if-nez v8, :cond_1b0

    invoke-virtual {v0, v7}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_1b0
    const/high16 v7, 0x400000

    and-int/2addr v6, v7

    if-ne v6, v7, :cond_1d3

    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    const-string v7, "Rotary Encoder: "

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Landroid/view/InputDevice;->getName()Ljava/lang/String;

    move-result-object v5

    invoke-virtual {v6, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    invoke-static {v0, v5}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v6

    if-nez v6, :cond_1d3

    invoke-virtual {v0, v5}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;
    :try_end_1d3
    .catch Ljava/lang/Throwable; {:try_start_6 .. :try_end_1d3} :catch_1d7

    :cond_1d3
    :goto_1d3
    add-int/lit8 v4, v4, 0x1

    goto/16 :goto_1c

    :catch_1d7
    move-exception p0

    const/4 v2, 0x4

    const-string v3, "DPT"

    const-string v4, "devicesInput"

    const/4 v5, 0x1

    new-array v5, v5, [Ljava/lang/Object;

    aput-object p0, v5, v1

    invoke-static {v2, v3, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_1e5
    return-object v0
.end method

.method private static F(Landroid/content/Context;)Lorg/json/JSONArray;
    .registers 7
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    :try_start_5
    new-instance v1, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;

    invoke-direct {v1, p0}, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;-><init>(Landroid/content/Context;)V

    sget-object p0, Lcom/google/android/gms/wearable/Wearable;->API:Lcom/google/android/gms/common/api/Api;

    invoke-virtual {v1, p0}, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;->addApi(Lcom/google/android/gms/common/api/Api;)Lcom/google/android/gms/common/api/GoogleApiClient$Builder;

    move-result-object p0

    invoke-virtual {p0}, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;->build()Lcom/google/android/gms/common/api/GoogleApiClient;

    move-result-object p0

    sget-object v1, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v2, 0x2

    invoke-virtual {p0, v2, v3, v1}, Lcom/google/android/gms/common/api/GoogleApiClient;->blockingConnect(JLjava/util/concurrent/TimeUnit;)Lcom/google/android/gms/common/ConnectionResult;

    move-result-object v1

    invoke-virtual {v1}, Lcom/google/android/gms/common/ConnectionResult;->isSuccess()Z

    move-result v1

    if-nez v1, :cond_23

    return-object v0

    :cond_23
    sget-object v1, Lcom/google/android/gms/wearable/Wearable;->NodeApi:Lcom/google/android/gms/wearable/NodeApi;

    invoke-interface {v1, p0}, Lcom/google/android/gms/wearable/NodeApi;->getConnectedNodes(Lcom/google/android/gms/common/api/GoogleApiClient;)Lcom/google/android/gms/common/api/PendingResult;

    move-result-object v1

    sget-object v4, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {v1, v2, v3, v4}, Lcom/google/android/gms/common/api/PendingResult;->await(JLjava/util/concurrent/TimeUnit;)Lcom/google/android/gms/common/api/Result;

    move-result-object v1

    check-cast v1, Lcom/google/android/gms/wearable/NodeApi$GetConnectedNodesResult;

    invoke-interface {v1}, Lcom/google/android/gms/wearable/NodeApi$GetConnectedNodesResult;->getNodes()Ljava/util/List;

    move-result-object v1

    invoke-interface {v1}, Ljava/util/List;->isEmpty()Z

    move-result v2

    if-eqz v2, :cond_3c

    return-object v0

    :cond_3c
    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :cond_40
    :goto_40
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_6b

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Lcom/google/android/gms/wearable/Node;

    invoke-interface {v2}, Lcom/google/android/gms/wearable/Node;->isNearby()Z

    move-result v3

    if-eqz v3, :cond_40

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Wearable: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-interface {v2}, Lcom/google/android/gms/wearable/Node;->getDisplayName()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v2}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    goto :goto_40

    :cond_6b
    invoke-virtual {p0}, Lcom/google/android/gms/common/api/GoogleApiClient;->disconnect()V
    :try_end_6e
    .catch Ljava/lang/Throwable; {:try_start_5 .. :try_end_6e} :catch_6f

    goto :goto_7e

    :catch_6f
    move-exception p0

    const/4 v1, 0x4

    const-string v2, "DPT"

    const-string v3, "devicesNode"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    aput-object p0, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_7e
    return-object v0
.end method

.method private static G(Landroid/content/Context;)Lorg/json/JSONArray;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    const-string v1, "android.permission.BLUETOOTH"

    invoke-static {p0, v1}, Lcom/kochava/base/d;->b(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_1b

    invoke-static {}, Lcom/kochava/base/c;->j()Lorg/json/JSONArray;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Lorg/json/JSONArray;)V

    invoke-static {p0}, Lcom/kochava/base/c;->D(Landroid/content/Context;)Lorg/json/JSONArray;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Lorg/json/JSONArray;)V

    :cond_1b
    invoke-static {p0}, Lcom/kochava/base/c;->E(Landroid/content/Context;)Lorg/json/JSONArray;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Lorg/json/JSONArray;)V

    invoke-static {p0}, Lcom/kochava/base/c;->F(Landroid/content/Context;)Lorg/json/JSONArray;

    move-result-object p0

    invoke-static {v0, p0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Lorg/json/JSONArray;)V

    invoke-virtual {v0}, Lorg/json/JSONArray;->length()I

    move-result p0

    if-eqz p0, :cond_30

    goto :goto_31

    :cond_30
    const/4 v0, 0x0

    :goto_31
    return-object v0
.end method

.method private static H(Landroid/content/Context;)Lorg/json/JSONArray;
    .registers 1
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const/4 p0, 0x0

    return-object p0
.end method

.method private static I(Landroid/content/Context;)Ljava/lang/String;
    .registers 2
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "uimode"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/app/UiModeManager;

    const/4 v0, 0x0

    if-nez p0, :cond_c

    return-object v0

    :cond_c
    invoke-virtual {p0}, Landroid/app/UiModeManager;->getCurrentModeType()I

    move-result p0

    packed-switch p0, :pswitch_data_2c

    return-object v0

    :pswitch_14
    const-string p0, "VR_Headset"

    return-object p0

    :pswitch_17
    const-string p0, "Watch"

    return-object p0

    :pswitch_1a
    const-string p0, "Appliance"

    return-object p0

    :pswitch_1d
    const-string p0, "Television"

    return-object p0

    :pswitch_20
    const-string p0, "Car"

    return-object p0

    :pswitch_23
    const-string p0, "Desk"

    return-object p0

    :pswitch_26
    const-string p0, "Normal"

    return-object p0

    :pswitch_29
    const-string p0, "Undefined"

    return-object p0

    :pswitch_data_2c
    .packed-switch 0x0
        :pswitch_29
        :pswitch_26
        :pswitch_23
        :pswitch_20
        :pswitch_1d
        :pswitch_1a
        :pswitch_17
        :pswitch_14
    .end packed-switch
.end method

.method private static J(Landroid/content/Context;)Z
    .registers 7
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/4 v1, 0x1

    const/4 v2, 0x0

    const/16 v3, 0x18

    if-lt v0, v3, :cond_42

    const-string v0, "notification"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/app/NotificationManager;

    if-eqz v0, :cond_42

    sget p0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x1a

    if-lt p0, v3, :cond_3d

    invoke-virtual {v0}, Landroid/app/NotificationManager;->getNotificationChannels()Ljava/util/List;

    move-result-object p0

    invoke-interface {p0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v3

    :cond_20
    :goto_20
    invoke-interface {v3}, Ljava/util/Iterator;->hasNext()Z

    move-result v4

    if-eqz v4, :cond_34

    invoke-interface {v3}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v4

    check-cast v4, Landroid/app/NotificationChannel;

    invoke-virtual {v4}, Landroid/app/NotificationChannel;->getImportance()I

    move-result v4

    if-eqz v4, :cond_20

    const/4 v1, 0x0

    goto :goto_20

    :cond_34
    if-eqz v1, :cond_3d

    invoke-interface {p0}, Ljava/util/List;->isEmpty()Z

    move-result p0

    if-nez p0, :cond_3d

    return v2

    :cond_3d
    invoke-virtual {v0}, Landroid/app/NotificationManager;->areNotificationsEnabled()Z

    move-result p0

    return p0

    :cond_42
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x13

    if-lt v0, v3, :cond_7c

    :try_start_48
    const-string v0, "android.support.v4.app.NotificationManagerCompat"

    invoke-static {v0}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v0

    const-string v3, "from"

    new-array v4, v1, [Ljava/lang/Class;

    const-class v5, Landroid/content/Context;

    aput-object v5, v4, v2

    invoke-virtual {v0, v3, v4}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v0

    const/4 v3, 0x0

    new-array v4, v1, [Ljava/lang/Object;

    aput-object p0, v4, v2

    invoke-virtual {v0, v3, v4}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v0

    const-string v3, "areNotificationsEnabled"

    new-array v4, v2, [Ljava/lang/Class;

    invoke-virtual {v0, v3, v4}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v0

    new-array v2, v2, [Ljava/lang/Object;

    invoke-virtual {v0, p0, v2}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/Boolean;

    invoke-virtual {p0}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p0
    :try_end_7b
    .catch Ljava/lang/Throwable; {:try_start_48 .. :try_end_7b} :catch_7c

    return p0

    :catch_7c
    :cond_7c
    return v1
.end method

.method private static a(Landroid/content/Context;)D
    .registers 11
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object p0

    const-string v0, "screen_brightness"

    invoke-static {p0, v0}, Landroid/provider/Settings$System;->getInt(Landroid/content/ContentResolver;Ljava/lang/String;)I

    move-result p0

    int-to-double v0, p0

    const-wide v2, 0x406fe00000000000L    # 255.0

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v0, v2

    const-wide v2, 0x40c3880000000000L    # 10000.0

    mul-double v0, v0, v2

    invoke-static {v0, v1}, Ljava/lang/Math;->round(D)J

    move-result-wide v0

    long-to-double v0, v0

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    div-double v4, v0, v2

    const-wide/16 v6, 0x0

    const-wide/high16 v8, 0x3ff0000000000000L    # 1.0

    invoke-static/range {v4 .. v9}, Lcom/kochava/base/d;->a(DDD)D

    move-result-wide v0

    return-wide v0
.end method

.method static a(Landroid/content/Context;IID)Lcom/kochava/base/InstallReferrer;
    .registers 31
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # I
        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p2    # I
        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p3    # D
        .annotation build Landroid/support/annotation/Size;
            min = 0x0L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v1

    new-instance v3, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v0

    invoke-direct {v3, v0}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    const/4 v4, 0x0

    const/4 v5, 0x0

    move-object v7, v4

    const/4 v0, 0x0

    const/4 v6, 0x0

    :goto_12
    const-wide v8, 0x408f400000000000L    # 1000.0

    move/from16 v10, p1

    if-ge v6, v10, :cond_80

    add-int/lit8 v7, v0, 0x1

    new-instance v0, Lcom/kochava/base/c$a;

    move-object/from16 v11, p0

    invoke-direct {v0, v11}, Lcom/kochava/base/c$a;-><init>(Landroid/content/Context;)V

    invoke-virtual {v3, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    move/from16 v12, p2

    invoke-virtual {v0, v12}, Lcom/kochava/base/c$a;->b(I)V

    const-string v13, "attempt_count"

    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v14

    iget-object v15, v0, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v13, v14, v15}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v13, "duration"

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v14

    sub-long/2addr v14, v1

    long-to-double v14, v14

    invoke-static {v14, v15}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v14, v8

    invoke-static {v14, v15}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object v14

    iget-object v15, v0, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v13, v14, v15}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object v0, v0, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    const/4 v13, 0x1

    invoke-static {v0, v13, v4}, Lcom/kochava/base/c$a;->a(Lorg/json/JSONObject;ZLjava/lang/String;)Lcom/kochava/base/InstallReferrer;

    move-result-object v14

    invoke-virtual {v14}, Lcom/kochava/base/InstallReferrer;->isValid()Z

    move-result v0

    if-nez v0, :cond_7d

    invoke-virtual {v14}, Lcom/kochava/base/InstallReferrer;->isSupported()Z

    move-result v0

    if-nez v0, :cond_60

    goto :goto_7d

    :cond_60
    mul-double v8, v8, p3

    :try_start_62
    invoke-static {v8, v9}, Ljava/lang/Math;->round(D)J

    move-result-wide v8

    invoke-static {v8, v9}, Ljava/lang/Thread;->sleep(J)V
    :try_end_69
    .catch Ljava/lang/InterruptedException; {:try_start_62 .. :try_end_69} :catch_6a

    goto :goto_77

    :catch_6a
    move-exception v0

    const/4 v8, 0x4

    const-string v9, "DPT"

    const-string v4, "getInstallRef"

    new-array v13, v13, [Ljava/lang/Object;

    aput-object v0, v13, v5

    invoke-static {v8, v9, v4, v13}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_77
    add-int/lit8 v6, v6, 0x1

    move v0, v7

    move-object v7, v14

    const/4 v4, 0x0

    goto :goto_12

    :cond_7d
    :goto_7d
    move/from16 v23, v7

    goto :goto_83

    :cond_80
    move/from16 v23, v0

    move-object v14, v7

    :goto_83
    if-eqz v14, :cond_86

    goto :goto_a2

    :cond_86
    new-instance v0, Lcom/kochava/base/InstallReferrer;

    const-string v16, ""

    const-wide/16 v17, -0x1

    const-wide/16 v19, -0x1

    const/16 v21, 0x4

    const/16 v22, 0x0

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v3

    sub-long/2addr v3, v1

    long-to-double v1, v3

    invoke-static {v1, v2}, Ljava/lang/Double;->isNaN(D)Z

    div-double v24, v1, v8

    move-object v15, v0

    invoke-direct/range {v15 .. v25}, Lcom/kochava/base/InstallReferrer;-><init>(Ljava/lang/String;JJIZID)V

    move-object v14, v0

    :goto_a2
    return-object v14
.end method

.method private a(Landroid/content/Context;Lcom/kochava/base/d;Ljava/lang/Object;Ljava/lang/Object;ZLjava/util/List;Lorg/json/JSONObject;)Ljava/lang/Object;
    .registers 13
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p4    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p6    # Ljava/util/List;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p7    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/content/Context;",
            "Lcom/kochava/base/d;",
            "Ljava/lang/Object;",
            "Ljava/lang/Object;",
            "Z",
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;",
            "Lorg/json/JSONObject;",
            ")",
            "Ljava/lang/Object;"
        }
    .end annotation

    if-eqz p3, :cond_4

    move-object v0, p3

    goto :goto_a

    :cond_4
    iget-object v0, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {p2, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    :goto_a
    if-eqz p3, :cond_10

    if-nez p5, :cond_10

    if-eqz p4, :cond_85

    :cond_10
    const/4 p5, 0x1

    if-nez p4, :cond_27

    :try_start_13
    invoke-static {p0, p1, p7, v0}, Lcom/kochava/base/c;->a(Lcom/kochava/base/c;Landroid/content/Context;Lorg/json/JSONObject;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p1
    :try_end_17
    .catch Ljava/lang/Throwable; {:try_start_13 .. :try_end_17} :catch_19

    move-object p4, p1

    goto :goto_27

    :catch_19
    move-exception p1

    const/4 p7, 0x4

    const-string v1, "DPT"

    const-string v2, "getValueNew"

    new-array v3, p5, [Ljava/lang/Object;

    const/4 v4, 0x0

    aput-object p1, v3, v4

    invoke-static {p7, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_27
    :goto_27
    if-eqz p4, :cond_85

    iget-object p1, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-interface {p6, p1}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result p1

    if-nez p1, :cond_36

    iget-object p1, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-interface {p6, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    :cond_36
    if-eqz p3, :cond_3e

    invoke-static {p4, p3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result p1

    if-nez p1, :cond_85

    :cond_3e
    iget-object p1, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {p2, p1, p4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p3, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p3, "_ts"

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide p6

    const-wide/16 v1, 0x3e8

    div-long/2addr p6, v1

    long-to-int p3, p6

    invoke-static {p3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p3

    invoke-virtual {p2, p1, p3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    invoke-static {p4, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result p1

    if-nez p1, :cond_85

    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p3, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p3, "_upd"

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p5}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p3

    invoke-virtual {p2, p1, p3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_85
    return-object p4
.end method

.method static a(Lcom/kochava/base/c;Landroid/content/Context;Lorg/json/JSONObject;Ljava/lang/Object;)Ljava/lang/Object;
    .registers 5
    .param p0    # Lcom/kochava/base/c;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    iget-object p0, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {p0}, Ljava/lang/String;->hashCode()I

    move-result v0

    sparse-switch v0, :sswitch_data_306

    goto/16 :goto_20a

    :sswitch_b
    const-string v0, "app_short_string"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x12

    goto/16 :goto_20b

    :sswitch_17
    const-string v0, "carrier_name"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x7

    goto/16 :goto_20b

    :sswitch_22
    const-string v0, "location"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x2b

    goto/16 :goto_20b

    :sswitch_2e
    const-string v0, "platform"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x0

    goto/16 :goto_20b

    :sswitch_39
    const-string v0, "connected_devices"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x26

    goto/16 :goto_20b

    :sswitch_45
    const-string v0, "fb_attribution_id"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0xb

    goto/16 :goto_20b

    :sswitch_51
    const-string v0, "device_orientation"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x2

    goto/16 :goto_20b

    :sswitch_5c
    const-string v0, "screen_brightness"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x1

    goto/16 :goto_20b

    :sswitch_67
    const-string v0, "is_genuine"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x16

    goto/16 :goto_20b

    :sswitch_73
    const-string v0, "install_referrer"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x2a

    goto/16 :goto_20b

    :sswitch_7f
    const-string v0, "screen_inches"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x18

    goto/16 :goto_20b

    :sswitch_8b
    const-string v0, "product_name"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x1a

    goto/16 :goto_20b

    :sswitch_97
    const-string v0, "architecture"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x1b

    goto/16 :goto_20b

    :sswitch_a3
    const-string v0, "notifications_enabled"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x29

    goto/16 :goto_20b

    :sswitch_af
    const-string v0, "android_id"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x13

    goto/16 :goto_20b

    :sswitch_bb
    const-string v0, "os_version"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x14

    goto/16 :goto_20b

    :sswitch_c7
    const-string v0, "signal_bars"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x1f

    goto/16 :goto_20b

    :sswitch_d3
    const-string v0, "bluetooth_name"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x25

    goto/16 :goto_20b

    :sswitch_df
    const-string v0, "bssid"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x6

    goto/16 :goto_20b

    :sswitch_ea
    const-string v0, "ssid"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x5

    goto/16 :goto_20b

    :sswitch_f5
    const-string v0, "adid"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x8

    goto/16 :goto_20b

    :sswitch_101
    const-string v0, "ids"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x15

    goto/16 :goto_20b

    :sswitch_10d
    const-string v0, "network_conn_type"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x3

    goto/16 :goto_20b

    :sswitch_118
    const-string v0, "fire_adid"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x9

    goto/16 :goto_20b

    :sswitch_124
    const-string v0, "installer_package"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x20

    goto/16 :goto_20b

    :sswitch_130
    const-string v0, "screen_dpi"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x17

    goto/16 :goto_20b

    :sswitch_13c
    const-string v0, "ui_mode"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x28

    goto/16 :goto_20b

    :sswitch_148
    const-string v0, "device_cores"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x1e

    goto/16 :goto_20b

    :sswitch_154
    const-string v0, "package"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0xf

    goto/16 :goto_20b

    :sswitch_160
    const-string v0, "volume"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/4 p0, 0x4

    goto/16 :goto_20b

    :sswitch_16b
    const-string v0, "battery_level"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x1d

    goto/16 :goto_20b

    :sswitch_177
    const-string v0, "app_version"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x11

    goto/16 :goto_20b

    :sswitch_183
    const-string v0, "locale"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x22

    goto/16 :goto_20b

    :sswitch_18f
    const-string v0, "device_limit_tracking"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0xa

    goto/16 :goto_20b

    :sswitch_19b
    const-string v0, "battery_status"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x1c

    goto/16 :goto_20b

    :sswitch_1a7
    const-string v0, "disp_w"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0xe

    goto :goto_20b

    :sswitch_1b2
    const-string v0, "disp_h"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0xd

    goto :goto_20b

    :sswitch_1bd
    const-string v0, "device"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0xc

    goto :goto_20b

    :sswitch_1c8
    const-string v0, "capabilities"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x27

    goto :goto_20b

    :sswitch_1d3
    const-string v0, "language"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x23

    goto :goto_20b

    :sswitch_1de
    const-string v0, "installed_date"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x10

    goto :goto_20b

    :sswitch_1e9
    const-string v0, "manufacturer"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x19

    goto :goto_20b

    :sswitch_1f4
    const-string v0, "timezone"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x24

    goto :goto_20b

    :sswitch_1ff
    const-string v0, "instant_app"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_20a

    const/16 p0, 0x21

    goto :goto_20b

    :cond_20a
    :goto_20a
    const/4 p0, -0x1

    :goto_20b
    packed-switch p0, :pswitch_data_3b8

    const/4 p0, 0x0

    return-object p0

    :pswitch_210
    invoke-static {p1, p2, p3}, Lcom/kochava/base/c;->a(Landroid/content/Context;Lorg/json/JSONObject;Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object p0

    return-object p0

    :pswitch_215
    invoke-static {p1, p2}, Lcom/kochava/base/c;->a(Landroid/content/Context;Lorg/json/JSONObject;)Lorg/json/JSONObject;

    move-result-object p0

    return-object p0

    :pswitch_21a
    invoke-static {p1}, Lcom/kochava/base/c;->J(Landroid/content/Context;)Z

    move-result p0

    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0

    :pswitch_223
    invoke-static {p1}, Lcom/kochava/base/c;->I(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_228
    invoke-static {p1}, Lcom/kochava/base/c;->H(Landroid/content/Context;)Lorg/json/JSONArray;

    move-result-object p0

    return-object p0

    :pswitch_22d
    invoke-static {p1}, Lcom/kochava/base/c;->G(Landroid/content/Context;)Lorg/json/JSONArray;

    move-result-object p0

    return-object p0

    :pswitch_232
    invoke-static {p1}, Lcom/kochava/base/c;->C(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_237
    invoke-static {}, Lcom/kochava/base/c;->i()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_23c
    invoke-static {}, Lcom/kochava/base/c;->h()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_241
    invoke-static {p1}, Lcom/kochava/base/c;->B(Landroid/content/Context;)Z

    move-result p0

    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0

    :pswitch_24a
    invoke-static {p1}, Lcom/kochava/base/c;->A(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_24f
    invoke-static {p1}, Lcom/kochava/base/c;->z(Landroid/content/Context;)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :pswitch_254
    invoke-static {}, Lcom/kochava/base/c;->g()I

    move-result p0

    invoke-static {p0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :pswitch_25d
    invoke-static {p1}, Lcom/kochava/base/c;->y(Landroid/content/Context;)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :pswitch_262
    invoke-static {p1}, Lcom/kochava/base/c;->x(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_267
    invoke-static {}, Lcom/kochava/base/c;->f()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_26c
    invoke-static {}, Lcom/kochava/base/c;->e()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_271
    invoke-static {}, Lcom/kochava/base/c;->d()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_276
    invoke-static {p1}, Lcom/kochava/base/c;->w(Landroid/content/Context;)Ljava/lang/Double;

    move-result-object p0

    return-object p0

    :pswitch_27b
    invoke-static {p1}, Lcom/kochava/base/c;->v(Landroid/content/Context;)I

    move-result p0

    invoke-static {p0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :pswitch_284
    invoke-static {}, Lcom/kochava/base/c;->c()Z

    move-result p0

    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0

    :pswitch_28d
    invoke-static {p1}, Lcom/kochava/base/c;->u(Landroid/content/Context;)Lorg/json/JSONObject;

    move-result-object p0

    return-object p0

    :pswitch_292
    invoke-static {}, Lcom/kochava/base/c;->b()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_297
    invoke-static {p1}, Lcom/kochava/base/c;->p(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_29c
    invoke-static {p1}, Lcom/kochava/base/c;->o(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2a1
    invoke-static {p1}, Lcom/kochava/base/c;->n(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2a6
    invoke-static {p1}, Lcom/kochava/base/c;->m(Landroid/content/Context;)I

    move-result p0

    invoke-static {p0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :pswitch_2af
    invoke-static {p1}, Lcom/kochava/base/c;->l(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2b4
    invoke-static {p1}, Lcom/kochava/base/c;->k(Landroid/content/Context;)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :pswitch_2b9
    invoke-static {p1}, Lcom/kochava/base/c;->j(Landroid/content/Context;)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :pswitch_2be
    invoke-static {}, Lcom/kochava/base/c;->a()Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2c3
    invoke-static {p1}, Lcom/kochava/base/c;->t(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2c8
    invoke-static {p1}, Lcom/kochava/base/c;->q(Landroid/content/Context;)Z

    move-result p0

    invoke-static {p0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    return-object p0

    :pswitch_2d1
    invoke-static {p1}, Lcom/kochava/base/c;->i(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2d6
    invoke-static {p1}, Lcom/kochava/base/c;->h(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2db
    invoke-static {p1}, Lcom/kochava/base/c;->g(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2e0
    invoke-static {p1}, Lcom/kochava/base/c;->f(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2e5
    invoke-static {p1}, Lcom/kochava/base/c;->e(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2ea
    invoke-static {p1}, Lcom/kochava/base/c;->d(Landroid/content/Context;)Ljava/lang/Double;

    move-result-object p0

    return-object p0

    :pswitch_2ef
    invoke-static {p1}, Lcom/kochava/base/c;->c(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2f4
    invoke-static {p1}, Lcom/kochava/base/c;->b(Landroid/content/Context;)Ljava/lang/String;

    move-result-object p0

    return-object p0

    :pswitch_2f9
    invoke-static {p1}, Lcom/kochava/base/c;->a(Landroid/content/Context;)D

    move-result-wide p0

    invoke-static {p0, p1}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p0

    return-object p0

    :pswitch_302
    const-string p0, "android"

    return-object p0

    nop

    :sswitch_data_306
    .sparse-switch
        -0x7c5d093d -> :sswitch_1ff
        -0x7bc0b807 -> :sswitch_1f4
        -0x7561dc2f -> :sswitch_1e9
        -0x74b7f2ad -> :sswitch_1de
        -0x602d6ca8 -> :sswitch_1d3
        -0x58aaf04a -> :sswitch_1c8
        -0x4f94e1aa -> :sswitch_1bd
        -0x4f5dc6f5 -> :sswitch_1b2
        -0x4f5dc6e6 -> :sswitch_1a7
        -0x4834599c -> :sswitch_19b
        -0x4437e03c -> :sswitch_18f
        -0x4169f1a6 -> :sswitch_183
        -0x35c17346 -> :sswitch_177
        -0x3449d12e -> :sswitch_16b
        -0x305518e6 -> :sswitch_160
        -0x301acbba -> :sswitch_154
        -0x23c7d275 -> :sswitch_148
        -0x1a2c1f92 -> :sswitch_13c
        -0x18dba0f6 -> :sswitch_130
        -0x149bf571 -> :sswitch_124
        -0x11182f19 -> :sswitch_118
        -0xb00d864 -> :sswitch_10d
        0x196b8 -> :sswitch_101
        0x2d9c7e -> :sswitch_f5
        0x36037b -> :sswitch_ea
        0x59b02dd -> :sswitch_df
        0xd67ed7c -> :sswitch_d3
        0x281639f7 -> :sswitch_c7
        0x281aad7d -> :sswitch_bb
        0x2b17f0eb -> :sswitch_af
        0x30a65eea -> :sswitch_a3
        0x320c6953 -> :sswitch_97
        0x3c7623db -> :sswitch_8b
        0x49fab1ab -> :sswitch_7f
        0x4f36a643 -> :sswitch_73
        0x54ad1886 -> :sswitch_67
        0x67748604 -> :sswitch_5c
        0x67d1a167 -> :sswitch_51
        0x68bb6ebe -> :sswitch_45
        0x69c72da7 -> :sswitch_39
        0x6fbd6873 -> :sswitch_2e
        0x714f9fb5 -> :sswitch_22
        0x75afef72 -> :sswitch_17
        0x7e404292 -> :sswitch_b
    .end sparse-switch

    :pswitch_data_3b8
    .packed-switch 0x0
        :pswitch_302
        :pswitch_2f9
        :pswitch_2f4
        :pswitch_2ef
        :pswitch_2ea
        :pswitch_2e5
        :pswitch_2e0
        :pswitch_2db
        :pswitch_2d6
        :pswitch_2d1
        :pswitch_2c8
        :pswitch_2c3
        :pswitch_2be
        :pswitch_2b9
        :pswitch_2b4
        :pswitch_2af
        :pswitch_2a6
        :pswitch_2a1
        :pswitch_29c
        :pswitch_297
        :pswitch_292
        :pswitch_28d
        :pswitch_284
        :pswitch_27b
        :pswitch_276
        :pswitch_271
        :pswitch_26c
        :pswitch_267
        :pswitch_262
        :pswitch_25d
        :pswitch_254
        :pswitch_24f
        :pswitch_24a
        :pswitch_241
        :pswitch_23c
        :pswitch_23c
        :pswitch_237
        :pswitch_232
        :pswitch_22d
        :pswitch_228
        :pswitch_223
        :pswitch_21a
        :pswitch_215
        :pswitch_210
    .end packed-switch
.end method

.method private static a()Ljava/lang/String;
    .registers 2
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    sget-object v1, Landroid/os/Build;->MODEL:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, "-"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v1, Landroid/os/Build;->BRAND:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private static a(Landroid/content/Context;III)Lorg/json/JSONObject;
    .registers 11
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xaL
            to = 0x2710L
        .end annotation
    .end param
    .param p2    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0x3L
            to = 0x3cL
        .end annotation
    .end param
    .param p3    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xfL
            to = 0x93a80L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "DPT"

    const-string v1, "getWithGoogle"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const/4 v0, 0x0

    const/4 v1, 0x1

    :try_start_d
    new-instance v3, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;

    invoke-direct {v3, p0}, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;-><init>(Landroid/content/Context;)V

    sget-object p0, Lcom/google/android/gms/location/LocationServices;->API:Lcom/google/android/gms/common/api/Api;

    invoke-virtual {v3, p0}, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;->addApi(Lcom/google/android/gms/common/api/Api;)Lcom/google/android/gms/common/api/GoogleApiClient$Builder;

    move-result-object p0

    invoke-virtual {p0}, Lcom/google/android/gms/common/api/GoogleApiClient$Builder;->build()Lcom/google/android/gms/common/api/GoogleApiClient;

    move-result-object p0
    :try_end_1c
    .catch Ljava/lang/Throwable; {:try_start_d .. :try_end_1c} :catch_1d

    goto :goto_2a

    :catch_1d
    move-exception p0

    const-string v3, "DPT"

    const-string v5, "getWithGoogle"

    new-array v6, v1, [Ljava/lang/Object;

    aput-object p0, v6, v2

    invoke-static {v4, v3, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    move-object p0, v0

    :goto_2a
    const/4 v3, 0x4

    if-nez p0, :cond_3b

    const-string p0, "DPT"

    const-string p1, "getWithGoogle"

    new-array p2, v1, [Ljava/lang/Object;

    const-string p3, "Failed to connect to Google Play Services"

    aput-object p3, p2, v2

    invoke-static {v3, p0, p1, p2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-object v0

    :cond_3b
    const-wide/16 v4, 0x2

    sget-object v0, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {p0, v4, v5, v0}, Lcom/google/android/gms/common/api/GoogleApiClient;->blockingConnect(JLjava/util/concurrent/TimeUnit;)Lcom/google/android/gms/common/ConnectionResult;

    move-result-object v0

    invoke-virtual {v0}, Lcom/google/android/gms/common/ConnectionResult;->isSuccess()Z

    move-result v4

    if-nez v4, :cond_5e

    const-string p0, "DPT"

    const-string p1, "getWithGoogle"

    new-array p2, v1, [Ljava/lang/Object;

    invoke-virtual {v0}, Lcom/google/android/gms/common/ConnectionResult;->getErrorMessage()Ljava/lang/String;

    move-result-object p3

    aput-object p3, p2, v2

    invoke-static {v3, p0, p1, p2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance p0, Lorg/json/JSONObject;

    invoke-direct {p0}, Lorg/json/JSONObject;-><init>()V

    return-object p0

    :cond_5e
    new-instance v0, Lcom/kochava/base/c$c;

    invoke-direct {v0}, Lcom/kochava/base/c$c;-><init>()V

    iget-object v4, v0, Lcom/kochava/base/c$c;->b:Lorg/json/JSONObject;

    sget-object v5, Lcom/google/android/gms/location/LocationServices;->FusedLocationApi:Lcom/google/android/gms/location/FusedLocationProviderApi;

    invoke-interface {v5, p0}, Lcom/google/android/gms/location/FusedLocationProviderApi;->getLastLocation(Lcom/google/android/gms/common/api/GoogleApiClient;)Landroid/location/Location;

    move-result-object v5

    iget-object v6, v0, Lcom/kochava/base/c$c;->d:Ljava/lang/String;

    invoke-static {v4, v5, v6}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;Landroid/location/Location;Ljava/lang/String;)V

    iget-object v4, v0, Lcom/kochava/base/c$c;->b:Lorg/json/JSONObject;

    invoke-static {v4, p1, p3}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;II)Z

    move-result p3

    if-eqz p3, :cond_8b

    invoke-virtual {p0}, Lcom/google/android/gms/common/api/GoogleApiClient;->disconnect()V

    const-string p0, "DPT"

    const-string p1, "getWithGoogle"

    new-array p2, v1, [Ljava/lang/Object;

    const-string p3, "Returning Last Known"

    aput-object p3, p2, v2

    invoke-static {v3, p0, p1, p2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object p0, v0, Lcom/kochava/base/c$c;->b:Lorg/json/JSONObject;

    return-object p0

    :cond_8b
    :try_start_8b
    new-instance p3, Lcom/google/android/gms/location/LocationRequest;

    invoke-direct {p3}, Lcom/google/android/gms/location/LocationRequest;-><init>()V

    invoke-virtual {p3, v1}, Lcom/google/android/gms/location/LocationRequest;->setNumUpdates(I)Lcom/google/android/gms/location/LocationRequest;

    move-result-object p3

    const/16 v4, 0x32

    if-ge p1, v4, :cond_9e

    const/16 p1, 0x64

    invoke-virtual {p3, p1}, Lcom/google/android/gms/location/LocationRequest;->setPriority(I)Lcom/google/android/gms/location/LocationRequest;

    goto :goto_b7

    :cond_9e
    const/16 v4, 0x3e8

    if-ge p1, v4, :cond_a8

    const/16 p1, 0x66

    invoke-virtual {p3, p1}, Lcom/google/android/gms/location/LocationRequest;->setPriority(I)Lcom/google/android/gms/location/LocationRequest;

    goto :goto_b7

    :cond_a8
    const/16 v4, 0x2710

    if-ge p1, v4, :cond_b2

    const/16 p1, 0x68

    invoke-virtual {p3, p1}, Lcom/google/android/gms/location/LocationRequest;->setPriority(I)Lcom/google/android/gms/location/LocationRequest;

    goto :goto_b7

    :cond_b2
    const/16 p1, 0x69

    invoke-virtual {p3, p1}, Lcom/google/android/gms/location/LocationRequest;->setPriority(I)Lcom/google/android/gms/location/LocationRequest;

    :goto_b7
    sget-object p1, Lcom/google/android/gms/location/LocationServices;->FusedLocationApi:Lcom/google/android/gms/location/FusedLocationProviderApi;

    invoke-interface {p1, p0, p3, v0}, Lcom/google/android/gms/location/FusedLocationProviderApi;->requestLocationUpdates(Lcom/google/android/gms/common/api/GoogleApiClient;Lcom/google/android/gms/location/LocationRequest;Lcom/google/android/gms/location/LocationListener;)Lcom/google/android/gms/common/api/PendingResult;

    move-result-object p1

    int-to-long v4, p2

    sget-object p3, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {p1, v0, v4, v5, p3}, Lcom/google/android/gms/common/api/PendingResult;->setResultCallback(Lcom/google/android/gms/common/api/ResultCallback;JLjava/util/concurrent/TimeUnit;)V
    :try_end_c3
    .catch Ljava/lang/Exception; {:try_start_8b .. :try_end_c3} :catch_c4

    goto :goto_d0

    :catch_c4
    move-exception p1

    const-string p3, "DPT"

    const-string v4, "getWithGoogle"

    new-array v1, v1, [Ljava/lang/Object;

    aput-object p1, v1, v2

    invoke-static {v3, p3, v4, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_d0
    invoke-virtual {v0, p2}, Lcom/kochava/base/c$c;->a(I)V

    sget-object p1, Lcom/google/android/gms/location/LocationServices;->FusedLocationApi:Lcom/google/android/gms/location/FusedLocationProviderApi;

    invoke-interface {p1, p0, v0}, Lcom/google/android/gms/location/FusedLocationProviderApi;->removeLocationUpdates(Lcom/google/android/gms/common/api/GoogleApiClient;Lcom/google/android/gms/location/LocationListener;)Lcom/google/android/gms/common/api/PendingResult;

    invoke-virtual {p0}, Lcom/google/android/gms/common/api/GoogleApiClient;->disconnect()V

    invoke-virtual {v0}, Lcom/kochava/base/c$c;->a()Lorg/json/JSONObject;

    move-result-object p0

    return-object p0
.end method

.method private static a(Landroid/content/Context;IIILjava/lang/String;)Lorg/json/JSONObject;
    .registers 13
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xaL
            to = 0x2710L
        .end annotation
    .end param
    .param p2    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0x3L
            to = 0x3cL
        .end annotation
    .end param
    .param p3    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xfL
            to = 0x93a80L
        .end annotation
    .end param
    .param p4    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "DPT"

    const-string v1, "getLocation"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v0, "android.permission.ACCESS_FINE_LOCATION"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->a(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x1

    const/4 v3, 0x0

    if-nez v0, :cond_2c

    const-string v0, "android.permission.ACCESS_COARSE_LOCATION"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->a(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_2c

    const/4 p0, 0x3

    const-string p1, "DPT"

    const-string p2, "getLocation"

    new-array p3, v1, [Ljava/lang/Object;

    const-string p4, "Missing Permission: android.permission.ACCESS_FINE_LOCATION android.permission.ACCESS_COARSE_LOCATION"

    aput-object p4, p3, v2

    invoke-static {p0, p1, p2, p3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-object v3

    :cond_2c
    const/4 v0, -0x1

    const-string v4, "auto"

    invoke-virtual {v4, p4}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v4

    if-nez v4, :cond_3d

    const-string v4, "googleplay"

    invoke-virtual {v4, p4}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v4

    if-eqz v4, :cond_55

    :cond_3d
    :try_start_3d
    invoke-static {}, Lcom/google/android/gms/common/GoogleApiAvailability;->getInstance()Lcom/google/android/gms/common/GoogleApiAvailability;

    move-result-object v4

    invoke-virtual {v4, p0}, Lcom/google/android/gms/common/GoogleApiAvailability;->isGooglePlayServicesAvailable(Landroid/content/Context;)I

    move-result v4
    :try_end_45
    .catch Ljava/lang/Throwable; {:try_start_3d .. :try_end_45} :catch_47

    move v0, v4

    goto :goto_55

    :catch_47
    const/4 v4, 0x4

    const-string v5, "DPT"

    const-string v6, "getLocation"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v7, "Missing Google Play Services"

    aput-object v7, v1, v2

    invoke-static {v4, v5, v6, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_55
    :goto_55
    if-nez v0, :cond_5b

    invoke-static {p0, p1, p2, p3}, Lcom/kochava/base/c;->a(Landroid/content/Context;III)Lorg/json/JSONObject;

    move-result-object v3

    :cond_5b
    if-nez v3, :cond_71

    const-string v0, "auto"

    invoke-virtual {v0, p4}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_6d

    const-string v0, "device"

    invoke-virtual {v0, p4}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result p4

    if-eqz p4, :cond_71

    :cond_6d
    invoke-static {p0, p1, p2, p3}, Lcom/kochava/base/c;->b(Landroid/content/Context;III)Lorg/json/JSONObject;

    move-result-object v3

    :cond_71
    return-object v3
.end method

.method static a(Landroid/content/Context;Lorg/json/JSONObject;)Lorg/json/JSONObject;
    .registers 14
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const/4 v0, 0x2

    const/4 v1, 0x1

    const/16 v2, 0xa

    const-wide/high16 v3, 0x3ff0000000000000L    # 1.0

    if-eqz p1, :cond_57

    const-string v5, "install_referrer_attempts"

    invoke-virtual {p1, v5}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v5

    const v6, 0x7fffffff

    if-eqz v5, :cond_22

    const-string v5, "install_referrer_attempts"

    invoke-virtual {p1, v5}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v5

    invoke-static {v5, v0}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v5

    invoke-static {v5, v1, v6}, Lcom/kochava/base/d;->a(III)I

    move-result v5

    goto :goto_23

    :cond_22
    const/4 v5, 0x2

    :goto_23
    const-string v7, "install_referrer_wait"

    invoke-virtual {p1, v7}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v7

    if-eqz v7, :cond_39

    const-string v7, "install_referrer_wait"

    invoke-virtual {p1, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    invoke-static {v7, v2}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v2

    invoke-static {v2, v1, v6}, Lcom/kochava/base/d;->a(III)I

    move-result v2

    :cond_39
    const-string v6, "install_referrer_retry_wait"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v6

    if-eqz v6, :cond_58

    const-string v6, "install_referrer_retry_wait"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    invoke-static {p1, v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;D)D

    move-result-wide v6

    const-wide/16 v8, 0x0

    const-wide v10, 0x7fefffffffffffffL    # Double.MAX_VALUE

    invoke-static/range {v6 .. v11}, Lcom/kochava/base/d;->a(DDD)D

    move-result-wide v3

    goto :goto_58

    :cond_57
    const/4 v5, 0x2

    :cond_58
    :goto_58
    const/4 p1, 0x4

    const-string v6, "DPT"

    const-string v7, "getInstallRef"

    const/4 v8, 0x3

    new-array v8, v8, [Ljava/lang/Object;

    const/4 v9, 0x0

    new-instance v10, Ljava/lang/StringBuilder;

    invoke-direct {v10}, Ljava/lang/StringBuilder;-><init>()V

    const-string v11, "Attempts: "

    invoke-virtual {v10, v11}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v10, v5}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v10}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v10

    aput-object v10, v8, v9

    new-instance v9, Ljava/lang/StringBuilder;

    invoke-direct {v9}, Ljava/lang/StringBuilder;-><init>()V

    const-string v10, "AttemptWait: "

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v9, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    aput-object v9, v8, v1

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v9, "AttemptRetryWait: "

    invoke-virtual {v1, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, v3, v4}, Ljava/lang/StringBuilder;->append(D)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    aput-object v1, v8, v0

    invoke-static {p1, v6, v7, v8}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-static {p0, v5, v2, v3, v4}, Lcom/kochava/base/c;->a(Landroid/content/Context;IID)Lcom/kochava/base/InstallReferrer;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/c$a;->a(Lcom/kochava/base/InstallReferrer;)Lorg/json/JSONObject;

    move-result-object p0

    return-object p0
.end method

.method private static a(Landroid/content/Context;Lorg/json/JSONObject;Ljava/lang/Object;)Lorg/json/JSONObject;
    .registers 15
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p2    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "auto"

    const/4 v1, 0x1

    const/4 v2, 0x0

    const/16 v3, 0x32

    const/16 v4, 0xa

    const/16 v5, 0x5a

    if-eqz p1, :cond_63

    const-string v6, "accuracy"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v6

    const v7, 0x7fffffff

    if-eqz v6, :cond_25

    const-string v6, "accuracy"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    invoke-static {v6, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    invoke-static {v3, v2, v7}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    :cond_25
    const-string v6, "timeout"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v6

    if-eqz v6, :cond_3b

    const-string v6, "timeout"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    invoke-static {v6, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v4

    invoke-static {v4, v1, v7}, Lcom/kochava/base/d;->a(III)I

    move-result v4

    :cond_3b
    const-string v6, "staleness"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v6

    if-eqz v6, :cond_51

    const-string v6, "staleness"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    invoke-static {v6, v5}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v5

    invoke-static {v5, v2, v7}, Lcom/kochava/base/d;->a(III)I

    move-result v5

    :cond_51
    const-string v6, "mode"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v6

    if-eqz v6, :cond_63

    const-string v6, "mode"

    invoke-virtual {p1, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    invoke-static {p1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    :cond_63
    const-string p1, "DPT"

    const-string v6, "getLocation11"

    const/4 v7, 0x4

    new-array v8, v7, [Ljava/lang/Object;

    new-instance v9, Ljava/lang/StringBuilder;

    invoke-direct {v9}, Ljava/lang/StringBuilder;-><init>()V

    const-string v10, "Accuracy: "

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v9, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    aput-object v9, v8, v2

    new-instance v9, Ljava/lang/StringBuilder;

    invoke-direct {v9}, Ljava/lang/StringBuilder;-><init>()V

    const-string v10, "Timeout: "

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v9, v4}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    aput-object v9, v8, v1

    const/4 v9, 0x2

    new-instance v10, Ljava/lang/StringBuilder;

    invoke-direct {v10}, Ljava/lang/StringBuilder;-><init>()V

    const-string v11, "Staleness: "

    invoke-virtual {v10, v11}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v10, v5}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v10}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v10

    aput-object v10, v8, v9

    const/4 v9, 0x3

    new-instance v10, Ljava/lang/StringBuilder;

    invoke-direct {v10}, Ljava/lang/StringBuilder;-><init>()V

    const-string v11, "Mode: "

    invoke-virtual {v10, v11}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v10, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v10}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v10

    aput-object v10, v8, v9

    invoke-static {v7, p1, v6, v8}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    instance-of p1, p2, Lorg/json/JSONObject;

    if-eqz p1, :cond_c2

    check-cast p2, Lorg/json/JSONObject;

    goto :goto_c3

    :cond_c2
    const/4 p2, 0x0

    :goto_c3
    invoke-static {p2, v3, v5}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;II)Z

    move-result p1

    if-eqz p1, :cond_d7

    const-string p0, "DPT"

    const-string p1, "getLocation11"

    new-array v0, v1, [Ljava/lang/Object;

    const-string v1, "Returning Cached"

    aput-object v1, v0, v2

    invoke-static {v7, p0, p1, v0}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-object p2

    :cond_d7
    invoke-static {p0, v3, v4, v5, v0}, Lcom/kochava/base/c;->a(Landroid/content/Context;IIILjava/lang/String;)Lorg/json/JSONObject;

    move-result-object p0

    return-object p0
.end method

.method static a(Landroid/content/Context;Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONObject;Ljava/util/List;Lorg/json/JSONArray;Lorg/json/JSONArray;ILorg/json/JSONObject;)V
    .registers 27
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p4    # Ljava/util/List;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p5    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p6    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p8    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/content/Context;",
            "Lcom/kochava/base/d;",
            "Lorg/json/JSONObject;",
            "Lorg/json/JSONObject;",
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;",
            "Lorg/json/JSONArray;",
            "Lorg/json/JSONArray;",
            "I",
            "Lorg/json/JSONObject;",
            ")V"
        }
    .end annotation

    move/from16 v0, p7

    const/4 v1, 0x0

    const/4 v2, 0x1

    const/4 v3, 0x4

    if-ne v0, v3, :cond_9

    const/4 v3, 0x1

    goto :goto_a

    :cond_9
    const/4 v3, 0x0

    :goto_a
    if-ne v0, v2, :cond_e

    const/4 v13, 0x1

    goto :goto_f

    :cond_e
    const/4 v13, 0x0

    :goto_f
    const/4 v14, 0x0

    :goto_10
    sget-object v4, Lcom/kochava/base/c;->a:[Lcom/kochava/base/c;

    array-length v4, v4

    if-ge v14, v4, :cond_6e

    sget-object v4, Lcom/kochava/base/c;->a:[Lcom/kochava/base/c;

    aget-object v4, v4, v14

    move-object/from16 v15, p5

    move-object/from16 v12, p6

    invoke-static {v4, v0, v12, v15}, Lcom/kochava/base/c;->a(Lcom/kochava/base/c;ILorg/json/JSONArray;Lorg/json/JSONArray;)Z

    move-result v5

    if-nez v5, :cond_24

    goto :goto_6b

    :cond_24
    const/4 v5, 0x5

    const-string v6, "DPT"

    const-string v7, "get"

    new-array v8, v2, [Ljava/lang/Object;

    new-instance v9, Ljava/lang/StringBuilder;

    invoke-direct {v9}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v9, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v10, ","

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v10, v4, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {v9, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v9}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    aput-object v9, v8, v1

    invoke-static {v5, v6, v7, v8}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v5, v4, Lcom/kochava/base/c;->b:Ljava/lang/String;

    move-object/from16 v11, p3

    invoke-virtual {v11, v5}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v16

    iget-object v5, v4, Lcom/kochava/base/c;->b:Ljava/lang/String;

    move-object/from16 v10, p2

    invoke-virtual {v10, v5}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v5

    invoke-static {v5}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v17

    move-object/from16 v5, p0

    move-object/from16 v6, p1

    move-object/from16 v7, p8

    move v8, v3

    move v9, v13

    move-object/from16 v10, p4

    move-object/from16 v11, v16

    move-object/from16 v12, v17

    invoke-direct/range {v4 .. v12}, Lcom/kochava/base/c;->a(Landroid/content/Context;Lcom/kochava/base/d;Lorg/json/JSONObject;ZZLjava/util/List;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :goto_6b
    add-int/lit8 v14, v14, 0x1

    goto :goto_10

    :cond_6e
    return-void
.end method

.method private a(Landroid/content/Context;Lcom/kochava/base/d;Lorg/json/JSONObject;ZZLjava/util/List;Ljava/lang/Object;Lorg/json/JSONObject;)V
    .registers 22
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p6    # Ljava/util/List;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p7    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p8    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/content/Context;",
            "Lcom/kochava/base/d;",
            "Lorg/json/JSONObject;",
            "ZZ",
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;",
            "Ljava/lang/Object;",
            "Lorg/json/JSONObject;",
            ")V"
        }
    .end annotation

    move-object v9, p0

    move-object v0, p2

    move/from16 v10, p4

    monitor-enter p0

    :try_start_5
    iget-object v1, v9, Lcom/kochava/base/c;->b:Ljava/lang/String;

    move-object/from16 v7, p6

    invoke-interface {v7, v1}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result v1

    invoke-virtual {p0, p2, v10, v1}, Lcom/kochava/base/c;->a(Lcom/kochava/base/d;ZZ)Ljava/lang/Object;

    move-result-object v11

    move-object v1, p0

    move-object v2, p1

    move-object v3, p2

    move-object v4, v11

    move-object/from16 v5, p7

    move/from16 v6, p4

    move-object/from16 v7, p6

    move-object/from16 v8, p8

    invoke-direct/range {v1 .. v8}, Lcom/kochava/base/c;->a(Landroid/content/Context;Lcom/kochava/base/d;Ljava/lang/Object;Ljava/lang/Object;ZLjava/util/List;Lorg/json/JSONObject;)Ljava/lang/Object;

    move-result-object v3

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, v9, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "_upd"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p2, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    const/4 v7, 0x0

    invoke-static {v1, v7}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v6

    const/4 v1, 0x4

    const-string v2, "DPT"

    const-string v4, "addToPayload"

    const/4 v5, 0x1

    new-array v5, v5, [Ljava/lang/Object;

    new-instance v8, Ljava/lang/StringBuilder;

    invoke-direct {v8}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v12, v9, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {v8, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v12, ": "

    invoke-virtual {v8, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v8, v11}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v12, ","

    invoke-virtual {v8, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v8, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v12, " hasUpdated: "

    invoke-virtual {v8, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v8, v6}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    const-string v12, " isEqual: "

    invoke-virtual {v8, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-static {v3, v11}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result v12

    invoke-virtual {v8, v12}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v8}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v8

    aput-object v8, v5, v7

    invoke-static {v1, v2, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    move-object v1, p0

    move-object/from16 v2, p3

    move-object v4, v11

    move/from16 v5, p4

    invoke-direct/range {v1 .. v6}, Lcom/kochava/base/c;->a(Lorg/json/JSONObject;Ljava/lang/Object;Ljava/lang/Object;ZZ)V

    if-nez p5, :cond_89

    if-eqz v10, :cond_a3

    :cond_89
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, v9, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "_upd"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v7}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-virtual {p2, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_a3
    monitor-exit p0

    return-void

    :catchall_a5
    move-exception v0

    monitor-exit p0
    :try_end_a7
    .catchall {:try_start_5 .. :try_end_a7} :catchall_a5

    throw v0
.end method

.method private a(Lorg/json/JSONObject;Ljava/lang/Object;Ljava/lang/Object;ZZ)V
    .registers 8
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    const/4 v0, 0x0

    const/4 v1, 0x1

    if-eqz p4, :cond_17

    if-eqz p2, :cond_17

    if-nez p5, :cond_11

    :try_start_8
    invoke-static {p2, p3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result p5

    if-nez p5, :cond_17

    goto :goto_11

    :catch_f
    move-exception p1

    goto :goto_37

    :cond_11
    :goto_11
    iget-object p3, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    :goto_13
    invoke-direct {p0, p1, p3, p2}, Lcom/kochava/base/c;->a(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_43

    :cond_17
    if-nez p4, :cond_1e

    if-eqz p2, :cond_1e

    iget-object p3, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    goto :goto_13

    :cond_1e
    if-nez p4, :cond_28

    if-eqz p3, :cond_28

    iget-object p2, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-direct {p0, p1, p2, p3}, Lcom/kochava/base/c;->a(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_43

    :cond_28
    const/4 p1, 0x5

    const-string p2, "DPT"

    const-string p3, "addToData"

    new-array p4, v1, [Ljava/lang/Object;

    const-string p5, "Skip"

    aput-object p5, p4, v0

    invoke-static {p1, p2, p3, p4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_36
    .catch Lorg/json/JSONException; {:try_start_8 .. :try_end_36} :catch_f

    goto :goto_43

    :goto_37
    const/4 p2, 0x4

    const-string p3, "DPT"

    const-string p4, "addToData"

    new-array p5, v1, [Ljava/lang/Object;

    aput-object p1, p5, v0

    invoke-static {p2, p3, p4, p5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_43
    return-void
.end method

.method private a(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/Object;)V
    .registers 5
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    instance-of v0, p3, Lorg/json/JSONObject;

    if-eqz v0, :cond_d

    move-object v0, p3

    check-cast v0, Lorg/json/JSONObject;

    invoke-virtual {v0}, Lorg/json/JSONObject;->length()I

    move-result v0

    if-eqz v0, :cond_1a

    :cond_d
    instance-of v0, p3, Lorg/json/JSONArray;

    if-eqz v0, :cond_1b

    move-object v0, p3

    check-cast v0, Lorg/json/JSONArray;

    invoke-virtual {v0}, Lorg/json/JSONArray;->length()I

    move-result v0

    if-nez v0, :cond_1b

    :cond_1a
    return-void

    :cond_1b
    invoke-virtual {p1, p2, p3}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method static a(Lcom/kochava/base/c;ILorg/json/JSONArray;Lorg/json/JSONArray;)Z
    .registers 9
    .param p0    # Lcom/kochava/base/c;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    const/4 v0, 0x0

    if-eqz p3, :cond_c

    iget-object v1, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-static {p3, v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result p3

    if-eqz p3, :cond_f

    return v0

    :cond_c
    if-eqz p1, :cond_f

    return v0

    :cond_f
    iget-object p3, p0, Lcom/kochava/base/c;->d:[I

    const/4 v1, 0x1

    if-eqz p3, :cond_22

    iget-object p3, p0, Lcom/kochava/base/c;->d:[I

    array-length v2, p3

    const/4 v3, 0x0

    :goto_18
    if-ge v3, v2, :cond_22

    aget v4, p3, v3

    if-ne v4, p1, :cond_1f

    return v1

    :cond_1f
    add-int/lit8 v3, v3, 0x1

    goto :goto_18

    :cond_22
    if-eqz p2, :cond_3f

    iget-object p3, p0, Lcom/kochava/base/c;->e:[I

    if-eqz p3, :cond_3f

    iget-object p3, p0, Lcom/kochava/base/c;->e:[I

    array-length v2, p3

    const/4 v3, 0x0

    :goto_2c
    if-ge v3, v2, :cond_3f

    aget v4, p3, v3

    if-eq v4, p1, :cond_33

    goto :goto_3c

    :cond_33
    iget-object v4, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-static {p2, v4}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v4

    if-eqz v4, :cond_3c

    return v1

    :cond_3c
    :goto_3c
    add-int/lit8 v3, v3, 0x1

    goto :goto_2c

    :cond_3f
    return v0
.end method

.method private static b()Ljava/lang/String;
    .registers 2
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Android "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v1, Landroid/os/Build$VERSION;->RELEASE:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private static b(Landroid/content/Context;)Ljava/lang/String;
    .registers 2
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p0

    invoke-virtual {p0}, Landroid/content/res/Resources;->getConfiguration()Landroid/content/res/Configuration;

    move-result-object p0

    iget p0, p0, Landroid/content/res/Configuration;->orientation:I

    const/4 v0, 0x2

    if-ne p0, v0, :cond_10

    const-string p0, "landscape"

    return-object p0

    :cond_10
    const-string p0, "portrait"

    return-object p0
.end method

.method private static b(Landroid/content/Context;III)Lorg/json/JSONObject;
    .registers 12
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xaL
            to = 0x2710L
        .end annotation
    .end param
    .param p2    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0x3L
            to = 0x3cL
        .end annotation
    .end param
    .param p3    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xfL
            to = 0x93a80L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "DPT"

    const-string v1, "getWithDevice"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v0, Lcom/kochava/base/c$b;

    const-string v1, "device"

    invoke-direct {v0, v1}, Lcom/kochava/base/c$b;-><init>(Ljava/lang/String;)V

    const-string v1, "location"

    invoke-virtual {p0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/location/LocationManager;

    if-nez v1, :cond_21

    invoke-virtual {v0}, Lcom/kochava/base/c$b;->a()Lorg/json/JSONObject;

    move-result-object p0

    return-object p0

    :cond_21
    const/16 v3, 0x32

    if-ge p1, v3, :cond_3a

    const-string v4, "android.permission.ACCESS_FINE_LOCATION"

    invoke-static {p0, v4}, Lcom/kochava/base/d;->a(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v4

    if-eqz v4, :cond_3a

    iget-object v4, v0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    const-string v5, "gps"

    invoke-virtual {v1, v5}, Landroid/location/LocationManager;->getLastKnownLocation(Ljava/lang/String;)Landroid/location/Location;

    move-result-object v5

    iget-object v6, v0, Lcom/kochava/base/c$b;->d:Ljava/lang/String;

    invoke-static {v4, v5, v6}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;Landroid/location/Location;Ljava/lang/String;)V

    :cond_3a
    iget-object v4, v0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    invoke-virtual {v4}, Lorg/json/JSONObject;->length()I

    move-result v4

    const/16 v5, 0x2710

    if-nez v4, :cond_53

    if-ge p1, v5, :cond_53

    iget-object v4, v0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    const-string v6, "network"

    invoke-virtual {v1, v6}, Landroid/location/LocationManager;->getLastKnownLocation(Ljava/lang/String;)Landroid/location/Location;

    move-result-object v6

    iget-object v7, v0, Lcom/kochava/base/c$b;->d:Ljava/lang/String;

    invoke-static {v4, v6, v7}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;Landroid/location/Location;Ljava/lang/String;)V

    :cond_53
    iget-object v4, v0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    invoke-virtual {v4}, Lorg/json/JSONObject;->length()I

    move-result v4

    if-nez v4, :cond_68

    iget-object v4, v0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    const-string v6, "passive"

    invoke-virtual {v1, v6}, Landroid/location/LocationManager;->getLastKnownLocation(Ljava/lang/String;)Landroid/location/Location;

    move-result-object v6

    iget-object v7, v0, Lcom/kochava/base/c$b;->d:Ljava/lang/String;

    invoke-static {v4, v6, v7}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;Landroid/location/Location;Ljava/lang/String;)V

    :cond_68
    iget-object v4, v0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    invoke-static {v4, p1, p3}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;II)Z

    move-result p3

    const/4 v4, 0x4

    const/4 v6, 0x1

    if-eqz p3, :cond_82

    const-string p0, "DPT"

    const-string p1, "getWithDevice"

    new-array p2, v6, [Ljava/lang/Object;

    const-string p3, "Returning Last Known"

    aput-object p3, p2, v2

    invoke-static {v4, p0, p1, p2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object p0, v0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    return-object p0

    :cond_82
    :try_start_82
    new-instance p3, Landroid/location/Criteria;

    invoke-direct {p3}, Landroid/location/Criteria;-><init>()V

    if-ge p1, v3, :cond_9c

    const-string v3, "android.permission.ACCESS_FINE_LOCATION"

    invoke-static {p0, v3}, Lcom/kochava/base/d;->a(Landroid/content/Context;Ljava/lang/String;)Z

    move-result p0

    if-eqz p0, :cond_9c

    invoke-virtual {p3, v6}, Landroid/location/Criteria;->setAccuracy(I)V

    const/4 p0, 0x3

    invoke-virtual {p3, p0}, Landroid/location/Criteria;->setPowerRequirement(I)V

    :goto_98
    invoke-virtual {p3, v6}, Landroid/location/Criteria;->setCostAllowed(Z)V

    goto :goto_ac

    :cond_9c
    const/4 p0, 0x2

    if-ge p1, v5, :cond_a6

    invoke-virtual {p3, p0}, Landroid/location/Criteria;->setAccuracy(I)V

    invoke-virtual {p3, p0}, Landroid/location/Criteria;->setPowerRequirement(I)V

    goto :goto_98

    :cond_a6
    invoke-virtual {p3, p0}, Landroid/location/Criteria;->setAccuracy(I)V

    invoke-virtual {p3, v6}, Landroid/location/Criteria;->setPowerRequirement(I)V

    :goto_ac
    invoke-virtual {p3, v6}, Landroid/location/Criteria;->setAltitudeRequired(Z)V

    invoke-virtual {p3, v6}, Landroid/location/Criteria;->setBearingRequired(Z)V

    invoke-virtual {p3, v6}, Landroid/location/Criteria;->setSpeedRequired(Z)V

    const/4 p0, 0x0

    invoke-virtual {v1, p3, v0, p0}, Landroid/location/LocationManager;->requestSingleUpdate(Landroid/location/Criteria;Landroid/location/LocationListener;Landroid/os/Looper;)V
    :try_end_b9
    .catch Ljava/lang/Exception; {:try_start_82 .. :try_end_b9} :catch_ba

    goto :goto_c6

    :catch_ba
    move-exception p0

    const-string p1, "DPT"

    const-string p3, "getWithDevice"

    new-array v3, v6, [Ljava/lang/Object;

    aput-object p0, v3, v2

    invoke-static {v4, p1, p3, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_c6
    invoke-virtual {v0, p2}, Lcom/kochava/base/c$b;->a(I)V

    invoke-virtual {v1, v0}, Landroid/location/LocationManager;->removeUpdates(Landroid/location/LocationListener;)V

    invoke-virtual {v0}, Lcom/kochava/base/c$b;->a()Lorg/json/JSONObject;

    move-result-object p0

    return-object p0
.end method

.method private static c(Landroid/content/Context;)Ljava/lang/String;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/RequiresPermission;
        value = "android.permission.ACCESS_NETWORK_STATE"
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "android.permission.ACCESS_NETWORK_STATE"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->b(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x0

    if-nez v0, :cond_a

    return-object v1

    :cond_a
    const-string v0, "connectivity"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/net/ConnectivityManager;

    if-nez p0, :cond_15

    return-object v1

    :cond_15
    invoke-virtual {p0}, Landroid/net/ConnectivityManager;->getActiveNetworkInfo()Landroid/net/NetworkInfo;

    move-result-object p0

    if-eqz p0, :cond_41

    invoke-virtual {p0}, Landroid/net/NetworkInfo;->isConnected()Z

    move-result v0

    if-eqz v0, :cond_41

    invoke-virtual {p0}, Landroid/net/NetworkInfo;->getType()I

    move-result p0

    if-eqz p0, :cond_3e

    const/4 v0, 0x4

    if-eq p0, v0, :cond_3e

    const/4 v0, 0x5

    if-eq p0, v0, :cond_3e

    const/4 v0, 0x2

    if-eq p0, v0, :cond_3e

    const/4 v0, 0x3

    if-ne p0, v0, :cond_34

    goto :goto_3e

    :cond_34
    const/16 v0, 0x9

    if-ne p0, v0, :cond_3b

    const-string p0, "wired"

    return-object p0

    :cond_3b
    const-string p0, "wifi"

    return-object p0

    :cond_3e
    :goto_3e
    const-string p0, "cellular"

    return-object p0

    :cond_41
    const-string p0, "none"

    return-object p0
.end method

.method private static c()Z
    .registers 12
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Landroid/os/Build;->TAGS:Ljava/lang/String;

    const/4 v1, 0x0

    if-eqz v0, :cond_e

    const-string v2, "test-keys"

    invoke-virtual {v0, v2}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result v0

    if-eqz v0, :cond_e

    return v1

    :cond_e
    const-string v2, "/system/app/Superuser.apk"

    const-string v3, "/sbin/su"

    const-string v4, "/system/bin/su"

    const-string v5, "/system/xbin/su"

    const-string v6, "/data/local/xbin/su"

    const-string v7, "/data/local/bin/su"

    const-string v8, "/system/sd/xbin/su"

    const-string v9, "/system/bin/failsafe/su"

    const-string v10, "/data/local/su"

    const-string v11, "/su/bin/su"

    filled-new-array/range {v2 .. v11}, [Ljava/lang/String;

    move-result-object v0

    array-length v2, v0

    const/4 v3, 0x0

    :goto_28
    if-ge v3, v2, :cond_3b

    aget-object v4, v0, v3

    new-instance v5, Ljava/io/File;

    invoke-direct {v5, v4}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-virtual {v5}, Ljava/io/File;->exists()Z

    move-result v4

    if-eqz v4, :cond_38

    return v1

    :cond_38
    add-int/lit8 v3, v3, 0x1

    goto :goto_28

    :cond_3b
    const/4 v0, 0x1

    return v0
.end method

.method private static d(Landroid/content/Context;)Ljava/lang/Double;
    .registers 11
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "audio"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/media/AudioManager;

    if-nez p0, :cond_c

    const/4 p0, 0x0

    return-object p0

    :cond_c
    const-wide/high16 v0, 0x3ff0000000000000L    # 1.0

    const/4 v2, 0x3

    invoke-virtual {p0, v2}, Landroid/media/AudioManager;->getStreamVolume(I)I

    move-result v3

    int-to-double v3, v3

    invoke-static {v3, v4}, Ljava/lang/Double;->isNaN(D)Z

    mul-double v3, v3, v0

    invoke-virtual {p0, v2}, Landroid/media/AudioManager;->getStreamMaxVolume(I)I

    move-result p0

    int-to-double v0, p0

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v3, v0

    const-wide v0, 0x40c3880000000000L    # 10000.0

    mul-double v3, v3, v0

    invoke-static {v3, v4}, Ljava/lang/Math;->round(D)J

    move-result-wide v2

    long-to-double v2, v2

    invoke-static {v2, v3}, Ljava/lang/Double;->isNaN(D)Z

    div-double v4, v2, v0

    const-wide/16 v6, 0x0

    const-wide/high16 v8, 0x3ff0000000000000L    # 1.0

    invoke-static/range {v4 .. v9}, Lcom/kochava/base/d;->a(DDD)D

    move-result-wide v0

    invoke-static {v0, v1}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p0

    return-object p0
.end method

.method private static d()Ljava/lang/String;
    .registers 1
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Landroid/os/Build;->MANUFACTURER:Ljava/lang/String;

    return-object v0
.end method

.method private static e()Ljava/lang/String;
    .registers 1
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Landroid/os/Build;->PRODUCT:Ljava/lang/String;

    return-object v0
.end method

.method private static e(Landroid/content/Context;)Ljava/lang/String;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/RequiresPermission;
        value = "android.permission.ACCESS_WIFI_STATE"
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "android.permission.ACCESS_WIFI_STATE"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->b(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x0

    if-nez v0, :cond_a

    return-object v1

    :cond_a
    invoke-virtual {p0}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object p0

    const-string v0, "wifi"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/net/wifi/WifiManager;

    if-nez p0, :cond_19

    return-object v1

    :cond_19
    invoke-virtual {p0}, Landroid/net/wifi/WifiManager;->getConnectionInfo()Landroid/net/wifi/WifiInfo;

    move-result-object p0

    invoke-virtual {p0}, Landroid/net/wifi/WifiInfo;->getSSID()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static f()Ljava/lang/String;
    .registers 1
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "os.arch"

    invoke-static {v0}, Ljava/lang/System;->getProperty(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private static f(Landroid/content/Context;)Ljava/lang/String;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/RequiresPermission;
        value = "android.permission.ACCESS_WIFI_STATE"
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "android.permission.ACCESS_WIFI_STATE"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->b(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x0

    if-nez v0, :cond_a

    return-object v1

    :cond_a
    invoke-virtual {p0}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object p0

    const-string v0, "wifi"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/net/wifi/WifiManager;

    if-nez p0, :cond_19

    return-object v1

    :cond_19
    invoke-virtual {p0}, Landroid/net/wifi/WifiManager;->getConnectionInfo()Landroid/net/wifi/WifiInfo;

    move-result-object p0

    invoke-virtual {p0}, Landroid/net/wifi/WifiInfo;->getBSSID()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static g()I
    .registers 3
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-static {}, Ljava/lang/Runtime;->getRuntime()Ljava/lang/Runtime;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/Runtime;->availableProcessors()I

    move-result v0

    const/4 v1, 0x1

    const v2, 0x7fffffff

    invoke-static {v0, v1, v2}, Lcom/kochava/base/d;->a(III)I

    move-result v0

    return v0
.end method

.method private static g(Landroid/content/Context;)Ljava/lang/String;
    .registers 2
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "phone"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/telephony/TelephonyManager;

    if-nez p0, :cond_c

    const/4 p0, 0x0

    return-object p0

    :cond_c
    invoke-virtual {p0}, Landroid/telephony/TelephonyManager;->getNetworkOperatorName()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static h()Ljava/lang/String;
    .registers 2
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-static {}, Ljava/util/Locale;->getDefault()Ljava/util/Locale;

    move-result-object v1

    invoke-virtual {v1}, Ljava/util/Locale;->getLanguage()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, "-"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-static {}, Ljava/util/Locale;->getDefault()Ljava/util/Locale;

    move-result-object v1

    invoke-virtual {v1}, Ljava/util/Locale;->getCountry()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private static h(Landroid/content/Context;)Ljava/lang/String;
    .registers 1
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-static {p0}, Lcom/google/android/gms/ads/identifier/AdvertisingIdClient;->getAdvertisingIdInfo(Landroid/content/Context;)Lcom/google/android/gms/ads/identifier/AdvertisingIdClient$Info;

    move-result-object p0

    if-nez p0, :cond_8

    const/4 p0, 0x0

    return-object p0

    :cond_8
    invoke-virtual {p0}, Lcom/google/android/gms/ads/identifier/AdvertisingIdClient$Info;->getId()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static i()Ljava/lang/String;
    .registers 1
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-static {}, Ljava/util/TimeZone;->getDefault()Ljava/util/TimeZone;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/TimeZone;->getID()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method private static i(Landroid/content/Context;)Ljava/lang/String;
    .registers 2
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object p0

    const-string v0, "advertising_id"

    invoke-static {p0, v0}, Landroid/provider/Settings$Secure;->getString(Landroid/content/ContentResolver;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static j(Landroid/content/Context;)Ljava/lang/Integer;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "window"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/view/WindowManager;

    const/4 v0, 0x0

    if-nez p0, :cond_c

    return-object v0

    :cond_c
    invoke-interface {p0}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object p0

    if-nez p0, :cond_13

    return-object v0

    :cond_13
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x11

    if-lt v0, v1, :cond_28

    new-instance v0, Landroid/graphics/Point;

    invoke-direct {v0}, Landroid/graphics/Point;-><init>()V

    invoke-virtual {p0, v0}, Landroid/view/Display;->getRealSize(Landroid/graphics/Point;)V

    :goto_21
    iget p0, v0, Landroid/graphics/Point;->y:I

    invoke-static {p0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :cond_28
    new-instance v0, Landroid/graphics/Point;

    invoke-direct {v0}, Landroid/graphics/Point;-><init>()V

    invoke-virtual {p0, v0}, Landroid/view/Display;->getSize(Landroid/graphics/Point;)V

    goto :goto_21
.end method

.method private static j()Lorg/json/JSONArray;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    const/4 v1, 0x1

    :try_start_6
    invoke-static {}, Landroid/bluetooth/BluetoothAdapter;->getDefaultAdapter()Landroid/bluetooth/BluetoothAdapter;

    move-result-object v2

    if-eqz v2, :cond_d3

    invoke-virtual {v2}, Landroid/bluetooth/BluetoothAdapter;->isEnabled()Z

    move-result v3

    if-nez v3, :cond_14

    goto/16 :goto_d3

    :cond_14
    invoke-virtual {v2}, Landroid/bluetooth/BluetoothAdapter;->getBondedDevices()Ljava/util/Set;

    move-result-object v3

    if-eqz v3, :cond_49

    invoke-interface {v3}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v3

    :cond_1e
    :goto_1e
    invoke-interface {v3}, Ljava/util/Iterator;->hasNext()Z

    move-result v4

    if-eqz v4, :cond_49

    invoke-interface {v3}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v4

    check-cast v4, Landroid/bluetooth/BluetoothDevice;

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "BT-PAIRED: "

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Landroid/bluetooth/BluetoothDevice;->getName()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v5, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-static {v0, v4}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v5

    if-nez v5, :cond_1e

    invoke-virtual {v0, v4}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    goto :goto_1e

    :cond_49
    sget v3, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v4, 0x12

    if-lt v3, v4, :cond_e2

    invoke-virtual {v2, v1}, Landroid/bluetooth/BluetoothAdapter;->getProfileConnectionState(I)I

    move-result v3

    const/4 v5, 0x2

    if-ne v3, v5, :cond_63

    const-string v3, "BT-PROFILE: HEADSET"

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-nez v3, :cond_63

    const-string v3, "BT-PROFILE: HEADSET"

    invoke-virtual {v0, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_63
    invoke-virtual {v2, v5}, Landroid/bluetooth/BluetoothAdapter;->getProfileConnectionState(I)I

    move-result v3

    if-ne v3, v5, :cond_76

    const-string v3, "BT-PROFILE: A2DP"

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-nez v3, :cond_76

    const-string v3, "BT-PROFILE: A2DP"

    invoke-virtual {v0, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_76
    const/4 v3, 0x3

    invoke-virtual {v2, v3}, Landroid/bluetooth/BluetoothAdapter;->getProfileConnectionState(I)I

    move-result v3

    if-ne v3, v5, :cond_8a

    const-string v3, "BT-PROFILE: HEALTH"

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-nez v3, :cond_8a

    const-string v3, "BT-PROFILE: HEALTH"

    invoke-virtual {v0, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_8a
    sget v3, Landroid/os/Build$VERSION;->SDK_INT:I

    if-lt v3, v4, :cond_b7

    const/4 v3, 0x7

    invoke-virtual {v2, v3}, Landroid/bluetooth/BluetoothAdapter;->getProfileConnectionState(I)I

    move-result v3

    if-ne v3, v5, :cond_a2

    const-string v3, "BT-PROFILE: GATT"

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-nez v3, :cond_a2

    const-string v3, "BT-PROFILE: GATT"

    invoke-virtual {v0, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_a2
    const/16 v3, 0x8

    invoke-virtual {v2, v3}, Landroid/bluetooth/BluetoothAdapter;->getProfileConnectionState(I)I

    move-result v3

    if-ne v3, v5, :cond_b7

    const-string v3, "BT-PROFILE: GATT_SERVER"

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-nez v3, :cond_b7

    const-string v3, "BT-PROFILE: GATT_SERVER"

    invoke-virtual {v0, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_b7
    sget v3, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v4, 0x17

    if-lt v3, v4, :cond_e2

    const/16 v3, 0xa

    invoke-virtual {v2, v3}, Landroid/bluetooth/BluetoothAdapter;->getProfileConnectionState(I)I

    move-result v2

    if-ne v2, v5, :cond_e2

    const-string v2, "BT-PROFILE: SAP"

    invoke-static {v0, v2}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_e2

    const-string v2, "BT-PROFILE: SAP"

    invoke-virtual {v0, v2}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;
    :try_end_d2
    .catch Ljava/lang/Throwable; {:try_start_6 .. :try_end_d2} :catch_d4

    goto :goto_e2

    :cond_d3
    :goto_d3
    return-object v0

    :catch_d4
    move-exception v2

    const/4 v3, 0x4

    const-string v4, "DPT"

    const-string v5, "devicesBtPair"

    new-array v1, v1, [Ljava/lang/Object;

    const/4 v6, 0x0

    aput-object v2, v1, v6

    invoke-static {v3, v4, v5, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_e2
    :goto_e2
    return-object v0
.end method

.method private static k(Landroid/content/Context;)Ljava/lang/Integer;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "window"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/view/WindowManager;

    const/4 v0, 0x0

    if-nez p0, :cond_c

    return-object v0

    :cond_c
    invoke-interface {p0}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object p0

    if-nez p0, :cond_13

    return-object v0

    :cond_13
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x11

    if-lt v0, v1, :cond_28

    new-instance v0, Landroid/graphics/Point;

    invoke-direct {v0}, Landroid/graphics/Point;-><init>()V

    invoke-virtual {p0, v0}, Landroid/view/Display;->getRealSize(Landroid/graphics/Point;)V

    :goto_21
    iget p0, v0, Landroid/graphics/Point;->x:I

    invoke-static {p0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :cond_28
    new-instance v0, Landroid/graphics/Point;

    invoke-direct {v0}, Landroid/graphics/Point;-><init>()V

    invoke-virtual {p0, v0}, Landroid/view/Display;->getSize(Landroid/graphics/Point;)V

    goto :goto_21
.end method

.method private static l(Landroid/content/Context;)Ljava/lang/String;
    .registers 1
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static m(Landroid/content/Context;)I
    .registers 5
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    const/4 v1, 0x0

    invoke-virtual {v0, p0, v1}, Landroid/content/pm/PackageManager;->getPackageInfo(Ljava/lang/String;I)Landroid/content/pm/PackageInfo;

    move-result-object p0

    iget-wide v0, p0, Landroid/content/pm/PackageInfo;->firstInstallTime:J

    const-wide/16 v2, 0x3e8

    div-long/2addr v0, v2

    long-to-int p0, v0

    return p0
.end method

.method private static n(Landroid/content/Context;)Ljava/lang/String;
    .registers 4
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p0}, Landroid/content/Context;->getApplicationInfo()Landroid/content/pm/ApplicationInfo;

    move-result-object v1

    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/content/pm/ApplicationInfo;->loadLabel(Landroid/content/pm/PackageManager;)Ljava/lang/CharSequence;

    move-result-object v1

    invoke-interface {v1}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v1

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    const/4 v2, 0x0

    invoke-virtual {v1, p0, v2}, Landroid/content/pm/PackageManager;->getPackageInfo(Ljava/lang/String;I)Landroid/content/pm/PackageInfo;

    move-result-object p0

    iget p0, p0, Landroid/content/pm/PackageInfo;->versionCode:I

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static o(Landroid/content/Context;)Ljava/lang/String;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    const/4 v1, 0x0

    invoke-virtual {v0, p0, v1}, Landroid/content/pm/PackageManager;->getPackageInfo(Ljava/lang/String;I)Landroid/content/pm/PackageInfo;

    move-result-object p0

    iget-object p0, p0, Landroid/content/pm/PackageInfo;->versionName:Ljava/lang/String;

    return-object p0
.end method

.method private static p(Landroid/content/Context;)Ljava/lang/String;
    .registers 2
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/annotation/SuppressLint;
        value = {
            "HardwareIds"
        }
    .end annotation

    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object p0

    const-string v0, "android_id"

    invoke-static {p0, v0}, Landroid/provider/Settings$Secure;->getString(Landroid/content/ContentResolver;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method

.method private static q(Landroid/content/Context;)Z
    .registers 7
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    :try_start_0
    invoke-static {p0}, Lcom/kochava/base/c;->r(Landroid/content/Context;)Z

    move-result v0
    :try_end_4
    .catch Ljava/lang/UnsupportedOperationException; {:try_start_0 .. :try_end_4} :catch_5

    return v0

    :catch_5
    move-exception v0

    const/4 v1, 0x4

    const-string v2, "DPT"

    const-string v3, "getDeviceLimi"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    aput-object v0, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-static {p0}, Lcom/kochava/base/c;->s(Landroid/content/Context;)Z

    move-result p0

    return p0
.end method

.method private static r(Landroid/content/Context;)Z
    .registers 8
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const/4 v0, 0x0

    const/4 v1, 0x1

    :try_start_2
    invoke-virtual {p0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object p0

    const-string v2, "limit_ad_tracking"

    const/4 v3, -0x1

    invoke-static {p0, v2, v3}, Landroid/provider/Settings$Secure;->getInt(Landroid/content/ContentResolver;Ljava/lang/String;I)I

    move-result p0

    if-ltz p0, :cond_2e

    const/4 v2, 0x5

    const-string v3, "DPT"

    const-string v4, "getFireDevice"

    new-array v5, v1, [Ljava/lang/Object;

    const-string v6, "Kindle Fire"

    aput-object v6, v5, v0

    invoke-static {v2, v3, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_1d
    .catch Ljava/lang/Throwable; {:try_start_2 .. :try_end_1d} :catch_21

    if-eqz p0, :cond_20

    const/4 v0, 0x1

    :cond_20
    return v0

    :catch_21
    move-exception p0

    const/4 v2, 0x4

    new-array v1, v1, [Ljava/lang/Object;

    aput-object p0, v1, v0

    const-string p0, "DPT"

    const-string v0, "getFireDevice"

    invoke-static {v2, p0, v0, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_2e
    new-instance p0, Ljava/lang/UnsupportedOperationException;

    const-string v0, "Unsupported Device"

    invoke-direct {p0, v0}, Ljava/lang/UnsupportedOperationException;-><init>(Ljava/lang/String;)V

    throw p0
.end method

.method private static s(Landroid/content/Context;)Z
    .registers 4
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    :try_start_0
    invoke-static {p0}, Lcom/google/android/gms/ads/identifier/AdvertisingIdClient;->getAdvertisingIdInfo(Landroid/content/Context;)Lcom/google/android/gms/ads/identifier/AdvertisingIdClient$Info;

    move-result-object p0

    if-eqz p0, :cond_1a

    invoke-virtual {p0}, Lcom/google/android/gms/ads/identifier/AdvertisingIdClient$Info;->isLimitAdTrackingEnabled()Z

    move-result p0
    :try_end_a
    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_a} :catch_b

    return p0

    :catch_b
    move-exception p0

    const/4 v0, 0x4

    const/4 v1, 0x1

    new-array v1, v1, [Ljava/lang/Object;

    const/4 v2, 0x0

    aput-object p0, v1, v2

    const-string p0, "DPT"

    const-string v2, "getGoogleDevi"

    invoke-static {v0, p0, v2, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_1a
    new-instance p0, Ljava/lang/UnsupportedOperationException;

    const-string v0, "Unsupported Device"

    invoke-direct {p0, v0}, Ljava/lang/UnsupportedOperationException;-><init>(Ljava/lang/String;)V

    throw p0
.end method

.method private static t(Landroid/content/Context;)Ljava/lang/String;
    .registers 7
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getContentResolver()Landroid/content/ContentResolver;

    move-result-object v0

    const-string p0, "content://com.facebook.katana.provider.AttributionIdProvider"

    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v1

    const-string p0, "aid"

    filled-new-array {p0}, [Ljava/lang/String;

    move-result-object v2

    const/4 v3, 0x0

    const/4 v4, 0x0

    const/4 v5, 0x0

    invoke-virtual/range {v0 .. v5}, Landroid/content/ContentResolver;->query(Landroid/net/Uri;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p0

    const/4 v0, 0x0

    if-nez p0, :cond_1b

    return-object v0

    :cond_1b
    invoke-interface {p0}, Landroid/database/Cursor;->moveToFirst()Z

    move-result v1

    if-eqz v1, :cond_2e

    const-string v1, "aid"

    invoke-interface {p0, v1}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v1

    const/4 v2, -0x1

    if-eq v1, v2, :cond_2e

    invoke-interface {p0, v1}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v0

    :cond_2e
    invoke-interface {p0}, Landroid/database/Cursor;->close()V

    return-object v0
.end method

.method private static u(Landroid/content/Context;)Lorg/json/JSONObject;
    .registers 11
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/RequiresPermission;
        value = "android.permission.GET_ACCOUNTS"
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "android.permission.GET_ACCOUNTS"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->a(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x4

    const/4 v2, 0x0

    const/4 v3, 0x1

    const/4 v4, 0x0

    if-nez v0, :cond_1a

    const-string p0, "DPT"

    const-string v0, "ids"

    new-array v3, v3, [Ljava/lang/Object;

    const-string v5, "Missing Permission: android.permission.GET_ACCOUNTS"

    aput-object v5, v3, v4

    invoke-static {v1, p0, v0, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-object v2

    :cond_1a
    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    :try_start_1f
    const-string v5, "android.accounts.AccountManager"

    invoke-static {v5}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v5

    const-string v6, "android.accounts.Account"

    invoke-static {v6}, Ljava/lang/Class;->forName(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v6

    const-string v7, "name"

    invoke-virtual {v6, v7}, Ljava/lang/Class;->getField(Ljava/lang/String;)Ljava/lang/reflect/Field;

    move-result-object v6

    const-string v7, "get"

    new-array v8, v3, [Ljava/lang/Class;

    const-class v9, Landroid/content/Context;

    aput-object v9, v8, v4

    invoke-virtual {v5, v7, v8}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v5

    new-array v7, v3, [Ljava/lang/Object;

    aput-object p0, v7, v4

    invoke-virtual {v5, v2, v7}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v5

    const-string v7, "getAccounts"

    new-array v8, v4, [Ljava/lang/Class;

    invoke-virtual {v5, v7, v8}, Ljava/lang/Class;->getMethod(Ljava/lang/String;[Ljava/lang/Class;)Ljava/lang/reflect/Method;

    move-result-object v5

    new-array v7, v4, [Ljava/lang/Object;

    invoke-virtual {v5, p0, v7}, Ljava/lang/reflect/Method;->invoke(Ljava/lang/Object;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, [Ljava/lang/Object;

    check-cast p0, [Ljava/lang/Object;

    array-length v5, p0

    const/4 v7, 0x0

    :goto_5d
    if-ge v7, v5, :cond_85

    aget-object v8, p0, v7

    invoke-virtual {v6, v8}, Ljava/lang/reflect/Field;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v8

    check-cast v8, Ljava/lang/String;

    sget-object v9, Landroid/util/Patterns;->EMAIL_ADDRESS:Ljava/util/regex/Pattern;

    invoke-virtual {v9, v8}, Ljava/util/regex/Pattern;->matcher(Ljava/lang/CharSequence;)Ljava/util/regex/Matcher;

    move-result-object v9

    invoke-virtual {v9}, Ljava/util/regex/Matcher;->matches()Z

    move-result v9

    if-eqz v9, :cond_76

    invoke-static {v8, v0, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Lorg/json/JSONArray;Z)V
    :try_end_76
    .catch Ljava/lang/Throwable; {:try_start_1f .. :try_end_76} :catch_79

    :cond_76
    add-int/lit8 v7, v7, 0x1

    goto :goto_5d

    :catch_79
    move-exception p0

    const-string v5, "DPT"

    const-string v6, "getIds"

    new-array v3, v3, [Ljava/lang/Object;

    aput-object p0, v3, v4

    invoke-static {v1, v5, v6, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_85
    invoke-virtual {v0}, Lorg/json/JSONArray;->length()I

    move-result p0

    if-gtz p0, :cond_8c

    return-object v2

    :cond_8c
    new-instance p0, Lorg/json/JSONObject;

    invoke-direct {p0}, Lorg/json/JSONObject;-><init>()V

    const-string v1, "email"

    invoke-static {v0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;)Ljava/lang/String;

    move-result-object v0

    const-string v2, "\""

    const-string v3, ""

    invoke-virtual {v0, v2, v3}, Ljava/lang/String;->replaceAll(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v1, v0, p0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method private static v(Landroid/content/Context;)I
    .registers 1
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p0

    invoke-virtual {p0}, Landroid/content/res/Resources;->getDisplayMetrics()Landroid/util/DisplayMetrics;

    move-result-object p0

    iget p0, p0, Landroid/util/DisplayMetrics;->densityDpi:I

    return p0
.end method

.method private static w(Landroid/content/Context;)Ljava/lang/Double;
    .registers 7
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p0

    invoke-virtual {p0}, Landroid/content/res/Resources;->getDisplayMetrics()Landroid/util/DisplayMetrics;

    move-result-object p0

    if-nez p0, :cond_c

    const/4 p0, 0x0

    return-object p0

    :cond_c
    iget v0, p0, Landroid/util/DisplayMetrics;->widthPixels:I

    int-to-float v0, v0

    iget v1, p0, Landroid/util/DisplayMetrics;->xdpi:F

    div-float/2addr v0, v1

    float-to-double v0, v0

    const-wide/high16 v2, 0x4000000000000000L    # 2.0

    invoke-static {v0, v1, v2, v3}, Ljava/lang/Math;->pow(DD)D

    move-result-wide v0

    iget v4, p0, Landroid/util/DisplayMetrics;->heightPixels:I

    int-to-float v4, v4

    iget p0, p0, Landroid/util/DisplayMetrics;->ydpi:F

    div-float/2addr v4, p0

    float-to-double v4, v4

    invoke-static {v4, v5, v2, v3}, Ljava/lang/Math;->pow(DD)D

    move-result-wide v2

    add-double/2addr v0, v2

    invoke-static {v0, v1}, Ljava/lang/Math;->sqrt(D)D

    move-result-wide v0

    const-wide/high16 v2, 0x4024000000000000L    # 10.0

    mul-double v0, v0, v2

    invoke-static {v0, v1}, Ljava/lang/Math;->round(D)J

    move-result-wide v0

    long-to-double v0, v0

    invoke-static {v0, v1}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v0, v2

    invoke-static {v0, v1}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p0

    return-object p0
.end method

.method private static x(Landroid/content/Context;)Ljava/lang/String;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-instance v0, Landroid/content/IntentFilter;

    const-string v1, "android.intent.action.BATTERY_CHANGED"

    invoke-direct {v0, v1}, Landroid/content/IntentFilter;-><init>(Ljava/lang/String;)V

    const/4 v1, 0x0

    invoke-virtual {p0, v1, v0}, Landroid/content/Context;->registerReceiver(Landroid/content/BroadcastReceiver;Landroid/content/IntentFilter;)Landroid/content/Intent;

    move-result-object p0

    if-eqz p0, :cond_30

    const-string v0, "status"

    invoke-virtual {p0, v0}, Landroid/content/Intent;->hasExtra(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_17

    goto :goto_30

    :cond_17
    const-string v0, "status"

    const/4 v1, -0x1

    invoke-virtual {p0, v0, v1}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result p0

    packed-switch p0, :pswitch_data_32

    const-string p0, "unknown"

    return-object p0

    :pswitch_24
    const-string p0, "full"

    return-object p0

    :pswitch_27
    const-string p0, "not_charging"

    return-object p0

    :pswitch_2a
    const-string p0, "discharging"

    return-object p0

    :pswitch_2d
    const-string p0, "charging"

    return-object p0

    :cond_30
    :goto_30
    return-object v1

    nop

    :pswitch_data_32
    .packed-switch 0x2
        :pswitch_2d
        :pswitch_2a
        :pswitch_27
        :pswitch_24
    .end packed-switch
.end method

.method private static y(Landroid/content/Context;)Ljava/lang/Integer;
    .registers 3
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-instance v0, Landroid/content/IntentFilter;

    const-string v1, "android.intent.action.BATTERY_CHANGED"

    invoke-direct {v0, v1}, Landroid/content/IntentFilter;-><init>(Ljava/lang/String;)V

    const/4 v1, 0x0

    invoke-virtual {p0, v1, v0}, Landroid/content/Context;->registerReceiver(Landroid/content/BroadcastReceiver;Landroid/content/IntentFilter;)Landroid/content/Intent;

    move-result-object p0

    if-eqz p0, :cond_2a

    const-string v0, "level"

    invoke-virtual {p0, v0}, Landroid/content/Intent;->hasExtra(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_17

    goto :goto_2a

    :cond_17
    const-string v0, "level"

    const/4 v1, -0x1

    invoke-virtual {p0, v0, v1}, Landroid/content/Intent;->getIntExtra(Ljava/lang/String;I)I

    move-result p0

    const/4 v0, 0x0

    const/16 v1, 0x64

    invoke-static {p0, v0, v1}, Lcom/kochava/base/d;->a(III)I

    move-result p0

    invoke-static {p0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p0

    return-object p0

    :cond_2a
    :goto_2a
    return-object v1
.end method

.method private static z(Landroid/content/Context;)Ljava/lang/Integer;
    .registers 7
    .param p0    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const-string v0, "android.permission.ACCESS_COARSE_LOCATION"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->a(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x0

    if-nez v0, :cond_14

    const-string v0, "android.permission.ACCESS_FINE_LOCATION"

    invoke-static {p0, v0}, Lcom/kochava/base/d;->a(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_12

    goto :goto_14

    :cond_12
    const/4 v0, 0x0

    goto :goto_15

    :cond_14
    :goto_14
    const/4 v0, 0x1

    :goto_15
    const/4 v2, 0x0

    if-nez v0, :cond_19

    return-object v2

    :cond_19
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v3, 0x11

    if-ge v0, v3, :cond_20

    return-object v2

    :cond_20
    const-string v0, "phone"

    invoke-virtual {p0, v0}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Landroid/telephony/TelephonyManager;

    if-nez p0, :cond_2b

    return-object v2

    :cond_2b
    invoke-virtual {p0}, Landroid/telephony/TelephonyManager;->getAllCellInfo()Ljava/util/List;

    move-result-object p0

    if-nez p0, :cond_32

    return-object v2

    :cond_32
    invoke-interface {p0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p0

    :cond_36
    :goto_36
    invoke-interface {p0}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    const/4 v3, -0x1

    if-eqz v0, :cond_8c

    invoke-interface {p0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/telephony/CellInfo;

    invoke-virtual {v0}, Landroid/telephony/CellInfo;->isRegistered()Z

    move-result v4

    if-nez v4, :cond_4a

    goto :goto_36

    :cond_4a
    instance-of v4, v0, Landroid/telephony/CellInfoGsm;

    if-eqz v4, :cond_59

    check-cast v0, Landroid/telephony/CellInfoGsm;

    invoke-virtual {v0}, Landroid/telephony/CellInfoGsm;->getCellSignalStrength()Landroid/telephony/CellSignalStrengthGsm;

    move-result-object p0

    invoke-virtual {p0}, Landroid/telephony/CellSignalStrengthGsm;->getLevel()I

    move-result p0

    goto :goto_8d

    :cond_59
    instance-of v4, v0, Landroid/telephony/CellInfoCdma;

    if-eqz v4, :cond_68

    check-cast v0, Landroid/telephony/CellInfoCdma;

    invoke-virtual {v0}, Landroid/telephony/CellInfoCdma;->getCellSignalStrength()Landroid/telephony/CellSignalStrengthCdma;

    move-result-object p0

    invoke-virtual {p0}, Landroid/telephony/CellSignalStrengthCdma;->getLevel()I

    move-result p0

    goto :goto_8d

    :cond_68
    instance-of v4, v0, Landroid/telephony/CellInfoLte;

    if-eqz v4, :cond_77

    check-cast v0, Landroid/telephony/CellInfoLte;

    invoke-virtual {v0}, Landroid/telephony/CellInfoLte;->getCellSignalStrength()Landroid/telephony/CellSignalStrengthLte;

    move-result-object p0

    invoke-virtual {p0}, Landroid/telephony/CellSignalStrengthLte;->getLevel()I

    move-result p0

    goto :goto_8d

    :cond_77
    sget v4, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v5, 0x12

    if-lt v4, v5, :cond_36

    instance-of v4, v0, Landroid/telephony/CellInfoWcdma;

    if-eqz v4, :cond_36

    check-cast v0, Landroid/telephony/CellInfoWcdma;

    invoke-virtual {v0}, Landroid/telephony/CellInfoWcdma;->getCellSignalStrength()Landroid/telephony/CellSignalStrengthWcdma;

    move-result-object p0

    invoke-virtual {p0}, Landroid/telephony/CellSignalStrengthWcdma;->getLevel()I

    move-result p0

    goto :goto_8d

    :cond_8c
    const/4 p0, -0x1

    :goto_8d
    if-ne p0, v3, :cond_90

    return-object v2

    :cond_90
    mul-int/lit8 p0, p0, 0x19

    const/16 v0, 0x64

    invoke-static {p0, v1, v0}, Lcom/kochava/base/d;->a(III)I

    move-result p0

    invoke-static {p0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p0

    return-object p0
.end method


# virtual methods
.method final a(Lcom/kochava/base/d;ZZ)Ljava/lang/Object;
    .registers 10
    .param p1    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {p1, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const/4 v1, 0x0

    if-nez v0, :cond_a

    return-object v1

    :cond_a
    if-eqz p2, :cond_d

    return-object v0

    :cond_d
    iget p2, p0, Lcom/kochava/base/c;->c:I

    const/4 v2, -0x1

    if-ne p2, v2, :cond_17

    if-eqz p3, :cond_15

    goto :goto_16

    :cond_15
    move-object v0, v1

    :goto_16
    return-object v0

    :cond_17
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p3, p0, Lcom/kochava/base/c;->b:Ljava/lang/String;

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p3, "_ts"

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, p2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    invoke-static {p1}, Lcom/kochava/base/d;->c(Ljava/lang/Object;)Ljava/lang/Integer;

    move-result-object p1

    if-eqz p1, :cond_49

    invoke-virtual {p1}, Ljava/lang/Integer;->intValue()I

    move-result p1

    iget p2, p0, Lcom/kochava/base/c;->c:I

    add-int/2addr p1, p2

    int-to-long p1, p1

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v2

    const-wide/16 v4, 0x3e8

    div-long/2addr v2, v4

    cmp-long p3, p1, v2

    if-gez p3, :cond_48

    goto :goto_49

    :cond_48
    return-object v0

    :cond_49
    :goto_49
    return-object v1
.end method

###### Class com.kochava.base.c.a (com.kochava.base.c$a)
.class final Lcom/kochava/base/c$a;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation build Landroid/support/annotation/AnyThread;
.end annotation

.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/c;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x18
    name = "a"
.end annotation


# instance fields
.field final a:Ljava/util/concurrent/CountDownLatch;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final b:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private final c:Landroid/content/Context;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# direct methods
.method constructor <init>(Landroid/content/Context;)V
    .registers 4
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Ljava/util/concurrent/CountDownLatch;

    const/4 v1, 0x1

    invoke-direct {v0, v1}, Ljava/util/concurrent/CountDownLatch;-><init>(I)V

    iput-object v0, p0, Lcom/kochava/base/c$a;->a:Ljava/util/concurrent/CountDownLatch;

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    iput-object p1, p0, Lcom/kochava/base/c$a;->c:Landroid/content/Context;

    return-void
.end method

.method static a(Ljava/lang/String;)I
    .registers 10
    .param p0    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0}, Ljava/lang/String;->hashCode()I

    move-result v0

    const/4 v1, 0x5

    const/4 v2, 0x4

    const/4 v3, 0x3

    const/4 v4, 0x2

    const/4 v5, 0x1

    const/4 v6, 0x0

    const/4 v7, -0x1

    const/4 v8, 0x6

    sparse-switch v0, :sswitch_data_6c

    goto :goto_60

    :sswitch_10
    const-string v0, "service_disconnected"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x0

    goto :goto_61

    :sswitch_1a
    const-string v0, "not_gathered"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x7

    goto :goto_61

    :sswitch_24
    const-string v0, "timed_out"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x5

    goto :goto_61

    :sswitch_2e
    const-string v0, "ok"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x1

    goto :goto_61

    :sswitch_38
    const-string v0, "developer_error"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x4

    goto :goto_61

    :sswitch_42
    const-string v0, "missing_dependency"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x6

    goto :goto_61

    :sswitch_4c
    const-string v0, "feature_not_supported"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x3

    goto :goto_61

    :sswitch_56
    const-string v0, "service_unavailable"

    invoke-virtual {p0, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_60

    const/4 p0, 0x2

    goto :goto_61

    :cond_60
    :goto_60
    const/4 p0, -0x1

    :goto_61
    packed-switch p0, :pswitch_data_8e

    :pswitch_64
    return v8

    :pswitch_65
    return v1

    :pswitch_66
    return v2

    :pswitch_67
    return v3

    :pswitch_68
    return v4

    :pswitch_69
    return v5

    :pswitch_6a
    return v6

    :pswitch_6b
    return v7

    :sswitch_data_6c
    .sparse-switch
        -0x294f6a3a -> :sswitch_56
        -0x130dcb47 -> :sswitch_4c
        -0xe14143c -> :sswitch_42
        -0x3cc62ad -> :sswitch_38
        0xddc -> :sswitch_2e
        0x26c7246 -> :sswitch_24
        0x36dbdbc6 -> :sswitch_1a
        0x7aa69f85 -> :sswitch_10
    .end sparse-switch

    :pswitch_data_8e
    .packed-switch 0x0
        :pswitch_6b
        :pswitch_6a
        :pswitch_69
        :pswitch_68
        :pswitch_67
        :pswitch_66
        :pswitch_65
        :pswitch_64
    .end packed-switch
.end method

.method static a(Lorg/json/JSONObject;ZLjava/lang/String;)Lcom/kochava/base/InstallReferrer;
    .registers 20
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    move-object/from16 v0, p0

    const-string v1, "status"

    invoke-virtual {v0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    invoke-static {v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    if-eqz p1, :cond_10

    const/4 v2, 0x4

    goto :goto_11

    :cond_10
    const/4 v2, 0x6

    :goto_11
    if-eqz v1, :cond_17

    invoke-static {v1}, Lcom/kochava/base/c$a;->a(Ljava/lang/String;)I

    move-result v2

    :cond_17
    const-string v1, "attempt_count"

    invoke-virtual {v0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    const/4 v3, -0x1

    invoke-static {v1, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v12

    const-string v1, "duration"

    invoke-virtual {v0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    const-wide/high16 v4, -0x4010000000000000L    # -1.0

    invoke-static {v1, v4, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;D)D

    move-result-wide v13

    const-string v1, ""

    const-wide/16 v4, 0x0

    const/4 v6, 0x0

    const-wide/16 v7, -0x1

    if-nez v2, :cond_5f

    const-string v1, "referrer"

    invoke-virtual {v0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    const-string v4, ""

    invoke-static {v1, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    const-string v4, "install_begin_time"

    invoke-virtual {v0, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    invoke-static {v4, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v4

    int-to-long v4, v4

    const-string v7, "referrer_click_time"

    invoke-virtual {v0, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v0

    int-to-long v7, v0

    move v10, v2

    move-wide v8, v7

    const/4 v11, 0x0

    move-wide v6, v4

    move-object v5, v1

    goto :goto_75

    :cond_5f
    if-eqz p2, :cond_6f

    invoke-virtual/range {p2 .. p2}, Ljava/lang/String;->isEmpty()Z

    move-result v3

    if-nez v3, :cond_6f

    const/4 v1, 0x1

    move-wide v6, v4

    move-wide v8, v6

    const/4 v10, 0x0

    const/4 v11, 0x1

    move-object/from16 v5, p2

    goto :goto_75

    :cond_6f
    move-object v5, v1

    move v10, v2

    const/4 v11, 0x0

    move-wide v15, v7

    move-wide v8, v15

    move-wide v6, v8

    :goto_75
    new-instance v0, Lcom/kochava/base/InstallReferrer;

    move-object v4, v0

    invoke-direct/range {v4 .. v14}, Lcom/kochava/base/InstallReferrer;-><init>(Ljava/lang/String;JJIZID)V

    return-object v0
.end method

.method static a(I)Ljava/lang/String;
    .registers 1
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    packed-switch p0, :pswitch_data_1e

    const-string p0, "not_gathered"

    return-object p0

    :pswitch_6
    const-string p0, "not_gathered"

    return-object p0

    :pswitch_9
    const-string p0, "missing_dependency"

    return-object p0

    :pswitch_c
    const-string p0, "timed_out"

    return-object p0

    :pswitch_f
    const-string p0, "developer_error"

    return-object p0

    :pswitch_12
    const-string p0, "feature_not_supported"

    return-object p0

    :pswitch_15
    const-string p0, "service_unavailable"

    return-object p0

    :pswitch_18
    const-string p0, "ok"

    return-object p0

    :pswitch_1b
    const-string p0, "service_disconnected"

    return-object p0

    :pswitch_data_1e
    .packed-switch -0x1
        :pswitch_1b
        :pswitch_18
        :pswitch_15
        :pswitch_12
        :pswitch_f
        :pswitch_c
        :pswitch_9
        :pswitch_6
    .end packed-switch
.end method

.method static a(Lcom/kochava/base/InstallReferrer;)Lorg/json/JSONObject;
    .registers 5
    .param p0    # Lcom/kochava/base/InstallReferrer;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    const-string v1, "status"

    iget v2, p0, Lcom/kochava/base/InstallReferrer;->status:I

    invoke-static {v2}, Lcom/kochava/base/c$a;->a(I)Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v1, "attempt_count"

    iget v2, p0, Lcom/kochava/base/InstallReferrer;->attemptCount:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-static {v1, v2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v1, "duration"

    iget-wide v2, p0, Lcom/kochava/base/InstallReferrer;->duration:D

    invoke-static {v2, v3}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object v2

    invoke-static {v1, v2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    invoke-virtual {p0}, Lcom/kochava/base/InstallReferrer;->isValid()Z

    move-result v1

    if-eqz v1, :cond_49

    const-string v1, "referrer"

    iget-object v2, p0, Lcom/kochava/base/InstallReferrer;->referrer:Ljava/lang/String;

    invoke-static {v1, v2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v1, "install_begin_time"

    iget-wide v2, p0, Lcom/kochava/base/InstallReferrer;->installBeginTime:J

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-static {v1, v2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v1, "referrer_click_time"

    iget-wide v2, p0, Lcom/kochava/base/InstallReferrer;->referrerClickTime:J

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object p0

    invoke-static {v1, p0, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_49
    return-object v0
.end method

.method private a()V
    .registers 4

    iget-object v0, p0, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    const-string v1, "status"

    invoke-virtual {v0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    if-nez v0, :cond_1a

    const-string v0, "status"

    const/4 v1, 0x5

    invoke-static {v1}, Lcom/kochava/base/c$a;->a(I)Ljava/lang/String;

    move-result-object v1

    iget-object v2, p0, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_1a
    return-void
.end method

.method static synthetic a(Lcom/kochava/base/c$a;)V
    .registers 1

    invoke-direct {p0}, Lcom/kochava/base/c$a;->a()V

    return-void
.end method


# virtual methods
.method final b(I)V
    .registers 7

    :try_start_0
    iget-object v0, p0, Lcom/kochava/base/c$a;->a:Ljava/util/concurrent/CountDownLatch;

    int-to-long v1, p1

    sget-object p1, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {v0, v1, v2, p1}, Ljava/util/concurrent/CountDownLatch;->await(JLjava/util/concurrent/TimeUnit;)Z
    :try_end_8
    .catch Ljava/lang/InterruptedException; {:try_start_0 .. :try_end_8} :catch_9

    goto :goto_18

    :catch_9
    move-exception p1

    const/4 v0, 0x5

    const-string v1, "IRH"

    const-string v2, "waitOnLock"

    const/4 v3, 0x1

    new-array v3, v3, [Ljava/lang/Object;

    const/4 v4, 0x0

    aput-object p1, v3, v4

    invoke-static {v0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_18
    return-void
.end method

.method public final run()V
    .registers 7
    .annotation build Landroid/support/annotation/UiThread;
    .end annotation

    :try_start_0
    iget-object v0, p0, Lcom/kochava/base/c$a;->c:Landroid/content/Context;

    invoke-static {v0}, Lcom/android/installreferrer/api/InstallReferrerClient;->newBuilder(Landroid/content/Context;)Lcom/android/installreferrer/api/InstallReferrerClient$Builder;

    move-result-object v0

    invoke-virtual {v0}, Lcom/android/installreferrer/api/InstallReferrerClient$Builder;->build()Lcom/android/installreferrer/api/InstallReferrerClient;

    move-result-object v0

    new-instance v1, Lcom/kochava/base/c$a$1;

    invoke-direct {v1, p0, v0}, Lcom/kochava/base/c$a$1;-><init>(Lcom/kochava/base/c$a;Lcom/android/installreferrer/api/InstallReferrerClient;)V

    invoke-virtual {v0, v1}, Lcom/android/installreferrer/api/InstallReferrerClient;->startConnection(Lcom/android/installreferrer/api/InstallReferrerStateListener;)V
    :try_end_12
    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_12} :catch_13

    goto :goto_2a

    :catch_13
    move-exception v0

    const/4 v1, 0x5

    const-string v2, "IRH"

    const-string v3, "run"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    aput-object v0, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-direct {p0}, Lcom/kochava/base/c$a;->a()V

    iget-object v0, p0, Lcom/kochava/base/c$a;->a:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v0}, Ljava/util/concurrent/CountDownLatch;->countDown()V

    :goto_2a
    return-void
.end method

###### Class com.kochava.base.c.a.AnonymousClass1 (com.kochava.base.c$a$1)
.class Lcom/kochava/base/c$a$1;
.super Ljava/lang/Object;

# interfaces
.implements Lcom/android/installreferrer/api/InstallReferrerStateListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/kochava/base/c$a;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/android/installreferrer/api/InstallReferrerClient;

.field final synthetic b:Lcom/kochava/base/c$a;


# direct methods
.method constructor <init>(Lcom/kochava/base/c$a;Lcom/android/installreferrer/api/InstallReferrerClient;)V
    .registers 3

    iput-object p1, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iput-object p2, p0, Lcom/kochava/base/c$a$1;->a:Lcom/android/installreferrer/api/InstallReferrerClient;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final onInstallReferrerServiceDisconnected()V
    .registers 8

    const/4 v0, 0x5

    const/4 v1, 0x0

    const/4 v2, 0x1

    :try_start_3
    const-string v3, "IRH"

    const-string v4, "onInstallRefe"

    new-array v5, v2, [Ljava/lang/Object;

    const-string v6, "Disconnected"

    aput-object v6, v5, v1

    invoke-static {v0, v3, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v0, "status"

    const/4 v3, -0x1

    invoke-static {v3}, Lcom/kochava/base/c$a;->a(I)Ljava/lang/String;

    move-result-object v3

    iget-object v4, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v4, v4, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v0, v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object v0, p0, Lcom/kochava/base/c$a$1;->a:Lcom/android/installreferrer/api/InstallReferrerClient;

    invoke-virtual {v0}, Lcom/android/installreferrer/api/InstallReferrerClient;->endConnection()V
    :try_end_23
    .catch Ljava/lang/Throwable; {:try_start_3 .. :try_end_23} :catch_24

    goto :goto_36

    :catch_24
    move-exception v0

    const/4 v3, 0x4

    const-string v4, "IRH"

    const-string v5, "onInstallRefe"

    new-array v2, v2, [Ljava/lang/Object;

    aput-object v0, v2, v1

    invoke-static {v3, v4, v5, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    invoke-static {v0}, Lcom/kochava/base/c$a;->a(Lcom/kochava/base/c$a;)V

    :goto_36
    iget-object v0, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v0, v0, Lcom/kochava/base/c$a;->a:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {v0}, Ljava/util/concurrent/CountDownLatch;->countDown()V

    return-void
.end method

.method public final onInstallReferrerSetupFinished(I)V
    .registers 11

    const/4 v0, 0x5

    const/4 v1, 0x0

    const/4 v2, 0x1

    :try_start_3
    const-string v3, "IRH"

    const-string v4, "onInstallRefe"

    const/4 v5, 0x2

    new-array v6, v5, [Ljava/lang/Object;

    const-string v7, "Setup Finished"

    aput-object v7, v6, v1

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "Response Code: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    aput-object v7, v6, v2

    invoke-static {v0, v3, v4, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    if-nez p1, :cond_6b

    iget-object p1, p0, Lcom/kochava/base/c$a$1;->a:Lcom/android/installreferrer/api/InstallReferrerClient;

    invoke-virtual {p1}, Lcom/android/installreferrer/api/InstallReferrerClient;->getInstallReferrer()Lcom/android/installreferrer/api/ReferrerDetails;

    move-result-object p1

    if-eqz p1, :cond_96

    const-string v0, "status"

    invoke-static {v1}, Lcom/kochava/base/c$a;->a(I)Ljava/lang/String;

    move-result-object v3

    iget-object v4, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v4, v4, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v0, v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v0, "referrer"

    invoke-virtual {p1}, Lcom/android/installreferrer/api/ReferrerDetails;->getInstallReferrer()Ljava/lang/String;

    move-result-object v3

    iget-object v4, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v4, v4, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v0, v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v0, "install_begin_time"

    invoke-virtual {p1}, Lcom/android/installreferrer/api/ReferrerDetails;->getInstallBeginTimestampSeconds()J

    move-result-wide v3

    invoke-static {v3, v4}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v3

    iget-object v4, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v4, v4, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v0, v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v0, "referrer_click_time"

    invoke-virtual {p1}, Lcom/android/installreferrer/api/ReferrerDetails;->getReferrerClickTimestampSeconds()J

    move-result-wide v3

    invoke-static {v3, v4}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object p1

    iget-object v3, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v3, v3, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    invoke-static {v0, p1, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    goto :goto_96

    :cond_6b
    if-ne p1, v2, :cond_7b

    const-string p1, "status"

    invoke-static {v2}, Lcom/kochava/base/c$a;->a(I)Ljava/lang/String;

    move-result-object v0

    iget-object v3, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v3, v3, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    :goto_77
    invoke-static {p1, v0, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    goto :goto_96

    :cond_7b
    if-ne p1, v5, :cond_88

    const-string p1, "status"

    invoke-static {v5}, Lcom/kochava/base/c$a;->a(I)Ljava/lang/String;

    move-result-object v0

    iget-object v3, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v3, v3, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    goto :goto_77

    :cond_88
    const/4 v0, 0x3

    if-ne p1, v0, :cond_96

    const-string p1, "status"

    invoke-static {v0}, Lcom/kochava/base/c$a;->a(I)Ljava/lang/String;

    move-result-object v0

    iget-object v3, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object v3, v3, Lcom/kochava/base/c$a;->b:Lorg/json/JSONObject;

    goto :goto_77

    :cond_96
    :goto_96
    iget-object p1, p0, Lcom/kochava/base/c$a$1;->a:Lcom/android/installreferrer/api/InstallReferrerClient;

    invoke-virtual {p1}, Lcom/android/installreferrer/api/InstallReferrerClient;->endConnection()V
    :try_end_9b
    .catch Ljava/lang/Throwable; {:try_start_3 .. :try_end_9b} :catch_9c

    goto :goto_ae

    :catch_9c
    move-exception p1

    const/4 v0, 0x4

    const-string v3, "IRH"

    const-string v4, "onInstallRefe"

    new-array v2, v2, [Ljava/lang/Object;

    aput-object p1, v2, v1

    invoke-static {v0, v3, v4, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object p1, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    invoke-static {p1}, Lcom/kochava/base/c$a;->a(Lcom/kochava/base/c$a;)V

    :goto_ae
    iget-object p1, p0, Lcom/kochava/base/c$a$1;->b:Lcom/kochava/base/c$a;

    iget-object p1, p1, Lcom/kochava/base/c$a;->a:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {p1}, Ljava/util/concurrent/CountDownLatch;->countDown()V

    return-void
.end method

###### Class com.kochava.base.c.b (com.kochava.base.c$b)
.class Lcom/kochava/base/c$b;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/location/LocationListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/c;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = "b"
.end annotation


# instance fields
.field final a:Ljava/util/concurrent/CountDownLatch;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final b:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final c:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final d:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# direct methods
.method constructor <init>(Ljava/lang/String;)V
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Ljava/util/concurrent/CountDownLatch;

    const/4 v1, 0x1

    invoke-direct {v0, v1}, Ljava/util/concurrent/CountDownLatch;-><init>(I)V

    iput-object v0, p0, Lcom/kochava/base/c$b;->a:Ljava/util/concurrent/CountDownLatch;

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/c$b;->c:Lorg/json/JSONObject;

    iput-object p1, p0, Lcom/kochava/base/c$b;->d:Ljava/lang/String;

    return-void
.end method

.method static a(Lorg/json/JSONObject;Landroid/location/Location;Ljava/lang/String;)V
    .registers 11
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Landroid/location/Location;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    if-eqz p1, :cond_94

    const/4 v0, 0x0

    :try_start_3
    const-string v1, "latitude"

    invoke-virtual {p1}, Landroid/location/Location;->getLatitude()D

    move-result-wide v2

    invoke-virtual {p0, v1, v2, v3}, Lorg/json/JSONObject;->put(Ljava/lang/String;D)Lorg/json/JSONObject;

    const-string v1, "longitude"

    invoke-virtual {p1}, Landroid/location/Location;->getLongitude()D

    move-result-wide v2

    invoke-virtual {p0, v1, v2, v3}, Lorg/json/JSONObject;->put(Ljava/lang/String;D)Lorg/json/JSONObject;

    const-string v1, "accuracy"

    invoke-virtual {p1}, Landroid/location/Location;->getAccuracy()F

    move-result v2

    invoke-static {v2}, Ljava/lang/Math;->round(F)I

    move-result v2

    invoke-virtual {p0, v1, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    const-string v1, "time"

    invoke-virtual {p1}, Landroid/location/Location;->getTime()J

    move-result-wide v2

    const-wide/16 v4, 0x3e8

    div-long/2addr v2, v4

    long-to-int v2, v2

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v6

    div-long/2addr v6, v4

    long-to-int v3, v6

    invoke-static {v2, v0, v3}, Lcom/kochava/base/d;->a(III)I

    move-result v2

    invoke-virtual {p0, v1, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    invoke-virtual {p1}, Landroid/location/Location;->hasAltitude()Z

    move-result v1

    if-eqz v1, :cond_48

    const-string v1, "altitude"

    invoke-virtual {p1}, Landroid/location/Location;->getAltitude()D

    move-result-wide v2

    invoke-virtual {p0, v1, v2, v3}, Lorg/json/JSONObject;->put(Ljava/lang/String;D)Lorg/json/JSONObject;

    :cond_48
    invoke-virtual {p1}, Landroid/location/Location;->hasBearing()Z

    move-result v1

    if-eqz v1, :cond_58

    const-string v1, "direction"

    invoke-virtual {p1}, Landroid/location/Location;->getBearing()F

    move-result v2

    float-to-double v2, v2

    invoke-virtual {p0, v1, v2, v3}, Lorg/json/JSONObject;->put(Ljava/lang/String;D)Lorg/json/JSONObject;

    :cond_58
    invoke-virtual {p1}, Landroid/location/Location;->hasSpeed()Z

    move-result v1

    if-eqz v1, :cond_68

    const-string v1, "speed"

    invoke-virtual {p1}, Landroid/location/Location;->getSpeed()F

    move-result v2

    float-to-double v2, v2

    invoke-virtual {p0, v1, v2, v3}, Lorg/json/JSONObject;->put(Ljava/lang/String;D)Lorg/json/JSONObject;

    :cond_68
    const-string v1, "mode"

    invoke-virtual {p0, v1, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string p2, "provider"

    invoke-virtual {p1}, Landroid/location/Location;->getProvider()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p0, p2, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    sget p2, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x12

    if-lt p2, v1, :cond_94

    const-string p2, "mock"

    invoke-virtual {p1}, Landroid/location/Location;->isFromMockProvider()Z

    move-result p1

    invoke-virtual {p0, p2, p1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;
    :try_end_85
    .catch Lorg/json/JSONException; {:try_start_3 .. :try_end_85} :catch_86

    goto :goto_94

    :catch_86
    move-exception p0

    const/4 p1, 0x4

    const-string p2, "DPT"

    const-string v1, "toJson"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    aput-object p0, v2, v0

    invoke-static {p1, p2, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_94
    :goto_94
    return-void
.end method

.method static a(Lorg/json/JSONObject;II)Z
    .registers 11
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p1    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xaL
            to = 0x2710L
        .end annotation
    .end param
    .param p2    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0xfL
            to = 0x93a80L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        value = "null, _, _ -> false"
    .end annotation

    const/4 v0, 0x0

    if-nez p0, :cond_4

    return v0

    :cond_4
    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v1

    const-wide/16 v3, 0x3e8

    div-long/2addr v1, v3

    long-to-int v1, v1

    const-string v2, "time"

    const-wide/16 v3, 0x0

    invoke-virtual {p0, v2, v3, v4}, Lorg/json/JSONObject;->optLong(Ljava/lang/String;J)J

    move-result-wide v2

    long-to-int v2, v2

    const-string v3, "accuracy"

    invoke-virtual {p0, v3}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;)I

    move-result p0

    sub-int v3, v1, v2

    const/4 v4, 0x1

    if-gt v3, p2, :cond_24

    if-gt p0, p1, :cond_24

    const/4 p2, 0x1

    goto :goto_25

    :cond_24
    const/4 p2, 0x0

    :goto_25
    const-string v3, "DPT"

    const-string v5, "WithinCriteri"

    const/4 v6, 0x6

    new-array v6, v6, [Ljava/lang/Object;

    const-string v7, "Within: "

    aput-object v7, v6, v0

    invoke-static {p2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    aput-object v0, v6, v4

    const/4 v0, 0x2

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    const-string v7, "timeNow: "

    invoke-virtual {v4, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    aput-object v1, v6, v0

    const/4 v0, 0x3

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "timeLocation: "

    invoke-virtual {v1, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    aput-object v1, v6, v0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "accuracy: "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    const/4 v0, 0x4

    aput-object p1, v6, v0

    const/4 p1, 0x5

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "accuracyLocation: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    aput-object p0, v6, p1

    invoke-static {v0, v3, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return p2
.end method


# virtual methods
.method final a()Lorg/json/JSONObject;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/c$b;->c:Lorg/json/JSONObject;

    invoke-virtual {v0}, Lorg/json/JSONObject;->length()I

    move-result v0

    const/4 v1, 0x0

    const/4 v2, 0x1

    const/4 v3, 0x4

    if-eqz v0, :cond_1b

    const-string v0, "DPT"

    const-string v4, "getLocation"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v5, "Returning New"

    aput-object v5, v2, v1

    invoke-static {v3, v0, v4, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/c$b;->c:Lorg/json/JSONObject;

    return-object v0

    :cond_1b
    iget-object v0, p0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    invoke-virtual {v0}, Lorg/json/JSONObject;->length()I

    move-result v0

    if-eqz v0, :cond_33

    const-string v0, "DPT"

    const-string v4, "getLocation"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v5, "Returning Last"

    aput-object v5, v2, v1

    invoke-static {v3, v0, v4, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/c$b;->b:Lorg/json/JSONObject;

    return-object v0

    :cond_33
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    return-object v0
.end method

.method final a(I)V
    .registers 7

    :try_start_0
    iget-object v0, p0, Lcom/kochava/base/c$b;->a:Ljava/util/concurrent/CountDownLatch;

    int-to-long v1, p1

    sget-object p1, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {v0, v1, v2, p1}, Ljava/util/concurrent/CountDownLatch;->await(JLjava/util/concurrent/TimeUnit;)Z
    :try_end_8
    .catch Ljava/lang/InterruptedException; {:try_start_0 .. :try_end_8} :catch_9

    goto :goto_18

    :catch_9
    move-exception p1

    const/4 v0, 0x4

    const-string v1, "DPT"

    const-string v2, "waitOnLock"

    const/4 v3, 0x1

    new-array v3, v3, [Ljava/lang/Object;

    const/4 v4, 0x0

    aput-object p1, v3, v4

    invoke-static {v0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_18
    return-void
.end method

.method public onLocationChanged(Landroid/location/Location;)V
    .registers 4

    iget-object v0, p0, Lcom/kochava/base/c$b;->c:Lorg/json/JSONObject;

    iget-object v1, p0, Lcom/kochava/base/c$b;->d:Ljava/lang/String;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/c$b;->a(Lorg/json/JSONObject;Landroid/location/Location;Ljava/lang/String;)V

    iget-object p1, p0, Lcom/kochava/base/c$b;->a:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {p1}, Ljava/util/concurrent/CountDownLatch;->countDown()V

    return-void
.end method

.method public final onProviderDisabled(Ljava/lang/String;)V
    .registers 2
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    return-void
.end method

.method public final onProviderEnabled(Ljava/lang/String;)V
    .registers 2
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    return-void
.end method

.method public final onStatusChanged(Ljava/lang/String;ILandroid/os/Bundle;)V
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    return-void
.end method

###### Class com.kochava.base.c.C0015c (com.kochava.base.c$c)
.class final Lcom/kochava/base/c$c;
.super Lcom/kochava/base/c$b;

# interfaces
.implements Lcom/google/android/gms/common/api/ResultCallback;
.implements Lcom/google/android/gms/location/LocationListener;


# annotations
.annotation build Landroid/support/annotation/VisibleForTesting;
.end annotation

.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/c;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x18
    name = "c"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/kochava/base/c$b;",
        "Lcom/google/android/gms/common/api/ResultCallback<",
        "Lcom/google/android/gms/common/api/Status;",
        ">;",
        "Lcom/google/android/gms/location/LocationListener;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .registers 2

    const-string v0, "googleplay"

    invoke-direct {p0, v0}, Lcom/kochava/base/c$b;-><init>(Ljava/lang/String;)V

    return-void
.end method


# virtual methods
.method public final a(Lcom/google/android/gms/common/api/Status;)V
    .registers 2
    .param p1    # Lcom/google/android/gms/common/api/Status;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    invoke-virtual {p1}, Lcom/google/android/gms/common/api/Status;->isSuccess()Z

    move-result p1

    if-nez p1, :cond_b

    iget-object p1, p0, Lcom/kochava/base/c$c;->a:Ljava/util/concurrent/CountDownLatch;

    invoke-virtual {p1}, Ljava/util/concurrent/CountDownLatch;->countDown()V

    :cond_b
    return-void
.end method

.method public synthetic onResult(Lcom/google/android/gms/common/api/Result;)V
    .registers 2
    .param p1    # Lcom/google/android/gms/common/api/Result;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    check-cast p1, Lcom/google/android/gms/common/api/Status;

    invoke-virtual {p0, p1}, Lcom/kochava/base/c$c;->a(Lcom/google/android/gms/common/api/Status;)V

    return-void
.end method
