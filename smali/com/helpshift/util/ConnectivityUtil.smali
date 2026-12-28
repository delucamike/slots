###### Class com.helpshift.util.ConnectivityUtil (com.helpshift.util.ConnectivityUtil)
.class public Lcom/helpshift/util/ConnectivityUtil;
.super Ljava/lang/Object;
.source "ConnectivityUtil.java"


# instance fields
.field private final defaultBatchSize:I

.field private final maximumBatchSize:I


# direct methods
.method public constructor <init>(II)V
    .registers 3

    .line 11
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 12
    iput p1, p0, Lcom/helpshift/util/ConnectivityUtil;->defaultBatchSize:I

    .line 13
    iput p2, p0, Lcom/helpshift/util/ConnectivityUtil;->maximumBatchSize:I

    return-void
.end method


# virtual methods
.method public getBatchSize()I
    .registers 3

    .line 18
    invoke-static {}, Lcom/helpshift/network/connectivity/HSConnectivityManager;->getInstance()Lcom/helpshift/network/connectivity/HSConnectivityManager;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/network/connectivity/HSConnectivityManager;->getConnectivityType()Lcom/helpshift/network/connectivity/HSConnectivityType;

    move-result-object v0

    .line 19
    sget-object v1, Lcom/helpshift/util/ConnectivityUtil$1;->$SwitchMap$com$helpshift$network$connectivity$HSConnectivityType:[I

    invoke-virtual {v0}, Lcom/helpshift/network/connectivity/HSConnectivityType;->ordinal()I

    move-result v0

    aget v0, v1, v0

    packed-switch v0, :pswitch_data_26

    .line 33
    iget v0, p0, Lcom/helpshift/util/ConnectivityUtil;->defaultBatchSize:I

    goto :goto_25

    .line 30
    :pswitch_16
    iget v0, p0, Lcom/helpshift/util/ConnectivityUtil;->defaultBatchSize:I

    div-int/lit8 v0, v0, 0x2

    goto :goto_25

    .line 27
    :pswitch_1b
    iget v0, p0, Lcom/helpshift/util/ConnectivityUtil;->defaultBatchSize:I

    mul-int/lit8 v0, v0, 0x4

    goto :goto_25

    .line 24
    :pswitch_20
    iget v0, p0, Lcom/helpshift/util/ConnectivityUtil;->maximumBatchSize:I

    goto :goto_25

    .line 21
    :pswitch_23
    iget v0, p0, Lcom/helpshift/util/ConnectivityUtil;->defaultBatchSize:I

    :goto_25
    return v0

    :pswitch_data_26
    .packed-switch 0x1
        :pswitch_23
        :pswitch_20
        :pswitch_1b
        :pswitch_16
    .end packed-switch
.end method

###### Class com.helpshift.util.ConnectivityUtil.AnonymousClass1 (com.helpshift.util.ConnectivityUtil$1)
.class synthetic Lcom/helpshift/util/ConnectivityUtil$1;
.super Ljava/lang/Object;
.source "ConnectivityUtil.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/util/ConnectivityUtil;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$network$connectivity$HSConnectivityType:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 19
    invoke-static {}, Lcom/helpshift/network/connectivity/HSConnectivityType;->values()[Lcom/helpshift/network/connectivity/HSConnectivityType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/util/ConnectivityUtil$1;->$SwitchMap$com$helpshift$network$connectivity$HSConnectivityType:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/util/ConnectivityUtil$1;->$SwitchMap$com$helpshift$network$connectivity$HSConnectivityType:[I

    sget-object v1, Lcom/helpshift/network/connectivity/HSConnectivityType;->UNKNOWN:Lcom/helpshift/network/connectivity/HSConnectivityType;

    invoke-virtual {v1}, Lcom/helpshift/network/connectivity/HSConnectivityType;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/util/ConnectivityUtil$1;->$SwitchMap$com$helpshift$network$connectivity$HSConnectivityType:[I

    sget-object v1, Lcom/helpshift/network/connectivity/HSConnectivityType;->WIFI:Lcom/helpshift/network/connectivity/HSConnectivityType;

    invoke-virtual {v1}, Lcom/helpshift/network/connectivity/HSConnectivityType;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/util/ConnectivityUtil$1;->$SwitchMap$com$helpshift$network$connectivity$HSConnectivityType:[I

    sget-object v1, Lcom/helpshift/network/connectivity/HSConnectivityType;->MOBILE_4G:Lcom/helpshift/network/connectivity/HSConnectivityType;

    invoke-virtual {v1}, Lcom/helpshift/network/connectivity/HSConnectivityType;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    :try_start_2a
    sget-object v0, Lcom/helpshift/util/ConnectivityUtil$1;->$SwitchMap$com$helpshift$network$connectivity$HSConnectivityType:[I

    sget-object v1, Lcom/helpshift/network/connectivity/HSConnectivityType;->MOBILE_2G:Lcom/helpshift/network/connectivity/HSConnectivityType;

    invoke-virtual {v1}, Lcom/helpshift/network/connectivity/HSConnectivityType;->ordinal()I

    move-result v1

    const/4 v2, 0x4

    aput v2, v0, v1
    :try_end_35
    .catch Ljava/lang/NoSuchFieldError; {:try_start_2a .. :try_end_35} :catch_35

    :catch_35
    return-void
.end method
