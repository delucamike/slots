###### Class com.kochava.base.i (com.kochava.base.i)
.class abstract Lcom/kochava/base/i;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# static fields
.field private static final b:Ljava/lang/Object;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# instance fields
.field final a:Lcom/kochava/base/h;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private final c:Z

.field private final d:J

.field private final e:Z

.field private final f:J

.field private g:I

.field private h:I

.field private i:Z

.field private j:Z

.field private k:Z


# direct methods
.method static constructor <clinit>()V
    .registers 1

    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    sput-object v0, Lcom/kochava/base/i;->b:Ljava/lang/Object;

    return-void
.end method

.method constructor <init>(Lcom/kochava/base/h;Z)V
    .registers 4
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput v0, p0, Lcom/kochava/base/i;->g:I

    iput v0, p0, Lcom/kochava/base/i;->h:I

    iput-boolean v0, p0, Lcom/kochava/base/i;->i:Z

    iput-boolean v0, p0, Lcom/kochava/base/i;->j:Z

    iput-boolean v0, p0, Lcom/kochava/base/i;->k:Z

    iput-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iput-boolean p2, p0, Lcom/kochava/base/i;->c:Z

    iget-object p2, p1, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {p2}, Lcom/kochava/base/b;->l()Z

    move-result p2

    iput-boolean p2, p0, Lcom/kochava/base/i;->e:Z

    iget-wide p1, p1, Lcom/kochava/base/h;->s:J

    iput-wide p1, p0, Lcom/kochava/base/i;->d:J

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide p1

    iput-wide p1, p0, Lcom/kochava/base/i;->f:J

    return-void
.end method

.method static a(Lorg/json/JSONObject;)I
    .registers 13
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "action"

    invoke-virtual {p0, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const-string v1, ""

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/String;->hashCode()I

    move-result v1

    const/4 v2, 0x2

    const/4 v3, 0x3

    const/16 v4, 0x9

    const/16 v5, 0x8

    const/4 v6, 0x7

    const/4 v7, 0x5

    const/4 v8, 0x4

    const/4 v9, 0x1

    const/4 v10, 0x0

    const/4 v11, 0x6

    sparse-switch v1, :sswitch_data_ba

    goto/16 :goto_87

    :sswitch_21
    const-string v1, "session"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x2

    goto :goto_88

    :sswitch_2b
    const-string v1, "push_token_add"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/16 v0, 0x8

    goto :goto_88

    :sswitch_36
    const-string v1, "initial"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x1

    goto :goto_88

    :sswitch_40
    const-string v1, "deeplink"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x7

    goto :goto_88

    :sswitch_4a
    const-string v1, "get_attribution"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x4

    goto :goto_88

    :sswitch_54
    const-string v1, "event"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x5

    goto :goto_88

    :sswitch_5e
    const-string v1, "init"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x0

    goto :goto_88

    :sswitch_68
    const-string v1, "identityLink"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x6

    goto :goto_88

    :sswitch_72
    const-string v1, "update"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/4 v0, 0x3

    goto :goto_88

    :sswitch_7c
    const-string v1, "push_token_remove"

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_87

    const/16 v0, 0x9

    goto :goto_88

    :cond_87
    :goto_87
    const/4 v0, -0x1

    :goto_88
    packed-switch v0, :pswitch_data_e4

    return v11

    :pswitch_8c
    const/16 p0, 0xa

    return p0

    :pswitch_8f
    return v4

    :pswitch_90
    return v5

    :pswitch_91
    return v6

    :pswitch_92
    return v11

    :pswitch_93
    return v7

    :pswitch_94
    return v8

    :pswitch_95
    const-string v0, "data"

    invoke-virtual {p0, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object p0

    if-eqz p0, :cond_b6

    const-string v0, "pause"

    const-string v1, "state"

    invoke-virtual {p0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    const-string v1, ""

    invoke-static {p0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result p0

    if-eqz p0, :cond_b6

    return v3

    :cond_b6
    return v2

    :pswitch_b7
    return v9

    :pswitch_b8
    return v10

    nop

    :sswitch_data_ba
    .sparse-switch
        -0x49e3a971 -> :sswitch_7c
        -0x31ffc737 -> :sswitch_72
        -0x735fa28 -> :sswitch_68
        0x316510 -> :sswitch_5e
        0x5c6729a -> :sswitch_54
        0x1f9b2d16 -> :sswitch_4a
        0x258156e6 -> :sswitch_40
        0x74215744 -> :sswitch_36
        0x7454ce76 -> :sswitch_2b
        0x76508296 -> :sswitch_21
    .end sparse-switch

    :pswitch_data_e4
    .packed-switch 0x0
        :pswitch_b8
        :pswitch_b7
        :pswitch_95
        :pswitch_94
        :pswitch_93
        :pswitch_92
        :pswitch_91
        :pswitch_90
        :pswitch_8f
        :pswitch_8c
    .end packed-switch
.end method

.method private a(Ljava/lang/Object;)Ljava/lang/String;
    .registers 5
    .param p1    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    instance-of v0, p1, Lorg/json/JSONObject;

    if-eqz v0, :cond_e

    check-cast p1, Lorg/json/JSONObject;

    invoke-direct {p0, p1}, Lcom/kochava/base/i;->b(Lorg/json/JSONObject;)V

    invoke-static {p1}, Lcom/kochava/base/d;->a(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object p1

    return-object p1

    :cond_e
    instance-of v0, p1, Lorg/json/JSONArray;

    if-eqz v0, :cond_2f

    check-cast p1, Lorg/json/JSONArray;

    const/4 v0, 0x0

    :goto_15
    invoke-virtual {p1}, Lorg/json/JSONArray;->length()I

    move-result v1

    if-ge v0, v1, :cond_2a

    invoke-virtual {p1, v0}, Lorg/json/JSONArray;->opt(I)Ljava/lang/Object;

    move-result-object v1

    const/4 v2, 0x1

    invoke-static {v1, v2}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v1

    invoke-direct {p0, v1}, Lcom/kochava/base/i;->b(Lorg/json/JSONObject;)V

    add-int/lit8 v0, v0, 0x1

    goto :goto_15

    :cond_2a
    invoke-static {p1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;)Ljava/lang/String;

    move-result-object p1

    return-object p1

    :cond_2f
    new-instance p1, Ljava/io/IOException;

    const-string v0, "Invalid Payload Type"

    invoke-direct {p1, v0}, Ljava/io/IOException;-><init>(Ljava/lang/String;)V

    throw p1
.end method

.method static a(ILorg/json/JSONObject;)V
    .registers 3
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    packed-switch p0, :pswitch_data_3a

    goto :goto_38

    :pswitch_4
    const-string p0, "action"

    const-string v0, "push_token_remove"

    goto :goto_35

    :pswitch_9
    const-string p0, "action"

    const-string v0, "push_token_add"

    goto :goto_35

    :pswitch_e
    const-string p0, "action"

    const-string v0, "deeplink"

    goto :goto_35

    :pswitch_13
    const-string p0, "action"

    const-string v0, "identityLink"

    goto :goto_35

    :pswitch_18
    const-string p0, "action"

    const-string v0, "event"

    goto :goto_35

    :pswitch_1d
    const-string p0, "action"

    const-string v0, "get_attribution"

    goto :goto_35

    :pswitch_22
    const-string p0, "action"

    const-string v0, "update"

    goto :goto_35

    :pswitch_27
    const-string p0, "action"

    const-string v0, "session"

    goto :goto_35

    :pswitch_2c
    const-string p0, "action"

    const-string v0, "initial"

    goto :goto_35

    :pswitch_31
    const-string p0, "action"

    const-string v0, "init"

    :goto_35
    invoke-static {p0, v0, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :goto_38
    return-void

    nop

    :pswitch_data_3a
    .packed-switch 0x0
        :pswitch_31
        :pswitch_2c
        :pswitch_27
        :pswitch_27
        :pswitch_22
        :pswitch_1d
        :pswitch_18
        :pswitch_13
        :pswitch_e
        :pswitch_9
        :pswitch_4
    .end packed-switch
.end method

.method private static a(Lcom/kochava/base/d;Lorg/json/JSONObject;)V
    .registers 5
    .param p0    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "ext_date"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p0

    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "2018-05-01T20:19:09Z"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    if-eqz p0, :cond_2d

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, " ("

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p0, ")"

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    goto :goto_2f

    :cond_2d
    const-string p0, ""

    :goto_2f
    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    const-string v0, "sdk_build_date"

    invoke-static {v0, p0, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-void
.end method

.method private static a(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;)V
    .registers 4
    .param p0    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    if-eqz p2, :cond_21

    const-string v0, "identity_link"

    invoke-static {p2, v0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result p2

    if-eqz p2, :cond_b

    goto :goto_21

    :cond_b
    const-string p2, "identity_link_all"

    invoke-virtual {p0, p2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p2

    invoke-static {p2}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object p2

    if-eqz p2, :cond_21

    const-string v0, "identity_link"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    const-string p0, "identity_link"

    invoke-static {p0, p2, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_21
    :goto_21
    return-void
.end method

.method private static a(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;Lorg/json/JSONArray;)V
    .registers 13
    .param p0    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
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

    const-string v0, "custom"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object p0

    if-eqz p0, :cond_53

    invoke-virtual {p0}, Lorg/json/JSONObject;->length()I

    move-result v0

    if-lez v0, :cond_53

    invoke-virtual {p0}, Lorg/json/JSONObject;->keys()Ljava/util/Iterator;

    move-result-object v0

    :goto_16
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_53

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    invoke-virtual {p0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    if-eqz v2, :cond_3c

    invoke-static {p3, v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-eqz v3, :cond_3c

    invoke-static {p2, v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-nez v3, :cond_3c

    invoke-static {v1, v2, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    goto :goto_16

    :cond_3c
    const/4 v3, 0x4

    const-string v4, "TSK"

    const-string v5, "addCustomItem"

    const/4 v6, 0x3

    new-array v6, v6, [Ljava/lang/Object;

    const/4 v7, 0x0

    const-string v8, "Custom item not in whitelist. Ignoring."

    aput-object v8, v6, v7

    const/4 v7, 0x1

    aput-object v1, v6, v7

    const/4 v1, 0x2

    aput-object v2, v6, v1

    invoke-static {v3, v4, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    goto :goto_16

    :cond_53
    return-void
.end method

.method private static a(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V
    .registers 6
    .param p0    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    if-eqz p2, :cond_3c

    const-string v0, "app_limit_tracking"

    invoke-static {p2, v0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result p2

    if-eqz p2, :cond_b

    goto :goto_3c

    :cond_b
    const/4 p2, 0x0

    if-eqz p3, :cond_1b

    const-string v0, "app_limit_trackingupd"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, p2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v0

    if-nez v0, :cond_1b

    return-void

    :cond_1b
    const-string v0, "app_limit_trackingupd"

    invoke-static {p2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v1

    invoke-virtual {p0, v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    const-string v0, "app_limit_tracking"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/d;->b(Ljava/lang/Object;)Ljava/lang/Boolean;

    move-result-object p0

    if-nez p0, :cond_37

    if-eqz p3, :cond_33

    return-void

    :cond_33
    invoke-static {p2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p0

    :cond_37
    const-string p2, "app_limit_tracking"

    invoke-static {p2, p0, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_3c
    :goto_3c
    return-void
.end method

.method static a(Lorg/json/JSONObject;Lcom/kochava/base/d;)V
    .registers 4
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "kochava_app_id_override"

    invoke-virtual {p1, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_12

    :goto_c
    const-string v1, "kochava_app_id"

    invoke-static {v1, v0, p0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    goto :goto_1f

    :cond_12
    const-string v0, "kochava_app_id"

    invoke-virtual {p1, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_1f

    goto :goto_c

    :cond_1f
    :goto_1f
    const-string v0, "kochava_device_id"

    invoke-virtual {p1, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    invoke-static {p1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    if-eqz p1, :cond_30

    const-string v0, "kochava_device_id"

    invoke-static {v0, p1, p0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_30
    return-void
.end method

.method private static a(Lorg/json/JSONObject;Lorg/json/JSONArray;I)V
    .registers 4
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    if-eqz p1, :cond_14

    const-string v0, "state_active_count"

    invoke-static {p1, v0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result p1

    if-eqz p1, :cond_b

    goto :goto_14

    :cond_b
    const-string p1, "state_active_count"

    invoke-static {p2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p2

    invoke-static {p1, p2, p0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_14
    :goto_14
    return-void
.end method

.method private static a(Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V
    .registers 4
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    if-eqz p1, :cond_14

    const-string v0, "state_active"

    invoke-static {p1, v0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result p1

    if-eqz p1, :cond_b

    goto :goto_14

    :cond_b
    const-string p1, "state_active"

    invoke-static {p2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p2

    invoke-static {p1, p2, p0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_14
    :goto_14
    return-void
.end method

.method private b(I)Ljava/lang/String;
    .registers 4
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const/4 v0, 0x0

    packed-switch p1, :pswitch_data_80

    const-string p1, "https://control.kochava.com/track/json"

    return-object p1

    :pswitch_7
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_push_token_remove"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_15

    const-string p1, "https://token.api.kochava.com/token/remove"

    :cond_15
    return-object p1

    :pswitch_16
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_push_token_add"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_24

    const-string p1, "https://token.api.kochava.com/token/add"

    :cond_24
    return-object p1

    :pswitch_25
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_identity_link"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_33

    const-string p1, "https://control.kochava.com/track/json"

    :cond_33
    return-object p1

    :pswitch_34
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_get_attribution"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_42

    const-string p1, "https://control.kochava.com/track/kvquery"

    :cond_42
    return-object p1

    :pswitch_43
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_update"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_51

    const-string p1, "https://control.kochava.com/track/json"

    :cond_51
    return-object p1

    :pswitch_52
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_event"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_60

    const-string p1, "https://control.kochava.com/track/json"

    :cond_60
    return-object p1

    :pswitch_61
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_initial"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_6f

    const-string p1, "https://control.kochava.com/track/json"

    :cond_6f
    return-object p1

    :pswitch_70
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    const-string v1, "url_init"

    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-nez p1, :cond_7e

    const-string p1, "https://kvinit-prod.api.kochava.com/track/kvinit"

    :cond_7e
    return-object p1

    nop

    :pswitch_data_80
    .packed-switch 0x0
        :pswitch_70
        :pswitch_61
        :pswitch_52
        :pswitch_52
        :pswitch_43
        :pswitch_34
        :pswitch_52
        :pswitch_25
        :pswitch_52
        :pswitch_16
        :pswitch_7
    .end packed-switch
.end method

.method private static b(Lcom/kochava/base/d;Lorg/json/JSONObject;)V
    .registers 3
    .param p0    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "partner_name"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p0

    if-eqz p0, :cond_11

    const-string v0, "partner_name"

    invoke-static {v0, p0, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_11
    return-void
.end method

.method private static b(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;)V
    .registers 8
    .param p0    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "conversion_type"

    invoke-static {p2, v0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_93

    const-string v0, "conversion_data"

    invoke-static {p2, v0}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result p2

    if-eqz p2, :cond_12

    goto/16 :goto_93

    :cond_12
    const-string p2, "referrer"

    invoke-virtual {p0, p2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p2

    invoke-static {p2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p2

    if-nez p2, :cond_7a

    const-string p2, "installer_package"

    invoke-virtual {p1, p2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p2

    const-string v0, ""

    invoke-static {p2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p2

    const-string v0, "install_referrer"

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v0

    const/4 v1, 0x1

    const/4 v2, 0x0

    if-eqz v0, :cond_4e

    const-string v0, "ok"

    const-string v3, "status"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const-string v4, ""

    invoke-static {v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v0, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_4e

    const/4 v0, 0x1

    goto :goto_4f

    :cond_4e
    const/4 v0, 0x0

    :goto_4f
    const-string v3, "com.android.vending"

    invoke-virtual {v3, p2}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result p2

    if-eqz p2, :cond_70

    if-nez v0, :cond_70

    :try_start_59
    sget-object p2, Lcom/kochava/base/ReferralReceiver;->a:Ljava/util/concurrent/CountDownLatch;

    const-wide/16 v3, 0xa

    sget-object v0, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-virtual {p2, v3, v4, v0}, Ljava/util/concurrent/CountDownLatch;->await(JLjava/util/concurrent/TimeUnit;)Z
    :try_end_62
    .catch Ljava/lang/InterruptedException; {:try_start_59 .. :try_end_62} :catch_63

    goto :goto_70

    :catch_63
    move-exception p2

    const/4 v0, 0x4

    const-string v3, "TSK"

    const-string v4, "addConversion"

    new-array v1, v1, [Ljava/lang/Object;

    aput-object p2, v1, v2

    invoke-static {v0, v3, v4, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_70
    :goto_70
    const-string p2, "referrer"

    invoke-virtual {p0, p2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p2

    invoke-static {p2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p2

    :cond_7a
    const-string v0, "referrer_source"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p0

    if-eqz p2, :cond_93

    if-nez p0, :cond_89

    goto :goto_93

    :cond_89
    const-string v0, "conversion_type"

    invoke-static {v0, p0, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string p0, "conversion_data"

    invoke-static {p0, p2, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_93
    :goto_93
    return-void
.end method

.method private b(Lorg/json/JSONObject;)V
    .registers 13
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    new-instance v0, Ljava/text/SimpleDateFormat;

    const-string v1, "yyyy-MM-dd\'T\'HH:mm:ss"

    sget-object v2, Ljava/util/Locale;->US:Ljava/util/Locale;

    invoke-direct {v0, v1, v2}, Ljava/text/SimpleDateFormat;-><init>(Ljava/lang/String;Ljava/util/Locale;)V

    const-string v1, "UTC"

    invoke-static {v1}, Ljava/util/TimeZone;->getTimeZone(Ljava/lang/String;)Ljava/util/TimeZone;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/text/DateFormat;->setTimeZone(Ljava/util/TimeZone;)V

    new-instance v1, Ljava/util/Date;

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v2

    invoke-direct {v1, v2, v3}, Ljava/util/Date;-><init>(J)V

    invoke-virtual {v0, v1}, Ljava/text/DateFormat;->format(Ljava/util/Date;)Ljava/lang/String;

    move-result-object v0

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "nt_id"

    invoke-virtual {p1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    const-string v3, ""

    invoke-static {v2, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "kochava_app_id"

    invoke-virtual {p1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    const-string v3, ""

    invoke-static {v2, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "kochava_device_id"

    invoke-virtual {p1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    const-string v3, ""

    invoke-static {v2, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "sdk_version"

    invoke-virtual {p1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    const-string v3, ""

    invoke-static {v2, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "data"

    invoke-virtual {p1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    const/4 v3, 0x1

    invoke-static {v2, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v2

    const-string v4, "adid"

    const-string v5, "android_id"

    const-string v6, "fire_adid"

    const-string v7, "fb_attribution_id"

    const-string v8, "custom"

    const-string v9, "custom_id"

    const-string v10, "conversion_data"

    filled-new-array/range {v4 .. v10}, [Ljava/lang/String;

    move-result-object v4

    array-length v5, v4

    const/4 v6, 0x0

    const/4 v7, 0x0

    :goto_83
    if-ge v7, v5, :cond_97

    aget-object v8, v4, v7

    invoke-virtual {v2, v8}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v8

    const-string v9, ""

    invoke-static {v8, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v1, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    add-int/lit8 v7, v7, 0x1

    goto :goto_83

    :cond_97
    const-string v4, "usertime"

    filled-new-array {v4}, [Ljava/lang/String;

    move-result-object v4

    array-length v5, v4

    const/4 v7, 0x0

    :goto_9f
    if-ge v7, v5, :cond_b5

    aget-object v8, v4, v7

    invoke-virtual {v2, v8}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v8

    invoke-static {v8, v6}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v8

    invoke-static {v8}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object v8

    invoke-virtual {v1, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    add-int/lit8 v7, v7, 0x1

    goto :goto_9f

    :cond_b5
    const-string v4, "ids"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    invoke-static {v4}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v4

    if-eqz v4, :cond_d0

    const-string v5, "email"

    invoke-virtual {v4, v5}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    const-string v5, ""

    invoke-static {v4, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v1, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    :cond_d0
    const-string v4, "install_referrer"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v2

    if-eqz v2, :cond_128

    const-string v4, "referrer"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    const-string v5, ""

    invoke-static {v4, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v1, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, "status"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    const-string v5, ""

    invoke-static {v4, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v1, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, "install_begin_time"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    invoke-static {v4}, Lcom/kochava/base/d;->c(Ljava/lang/Object;)Ljava/lang/Integer;

    move-result-object v4

    if-eqz v4, :cond_111

    invoke-virtual {v4}, Ljava/lang/Integer;->intValue()I

    move-result v4

    invoke-static {v4}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v1, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    :cond_111
    const-string v4, "referrer_click_time"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->c(Ljava/lang/Object;)Ljava/lang/Integer;

    move-result-object v2

    if-eqz v2, :cond_128

    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-static {v2}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    :cond_128
    const-wide/16 v4, 0x0

    :try_start_12a
    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    const-string v2, "UTF-8"

    invoke-virtual {v1, v2}, Ljava/lang/String;->getBytes(Ljava/lang/String;)[B

    move-result-object v1
    :try_end_134
    .catch Ljava/io/UnsupportedEncodingException; {:try_start_12a .. :try_end_134} :catch_135

    goto :goto_144

    :catch_135
    move-exception v1

    const/4 v2, 0x4

    const-string v7, "TSK"

    const-string v8, "processPayloa"

    new-array v9, v3, [Ljava/lang/Object;

    aput-object v1, v9, v6

    invoke-static {v2, v7, v8, v9}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-array v1, v6, [B

    :goto_144
    array-length v2, v1

    move-wide v7, v4

    const/4 v4, 0x0

    :goto_147
    if-ge v4, v2, :cond_152

    aget-byte v5, v1, v4

    and-int/lit16 v5, v5, 0xff

    int-to-long v9, v5

    add-long/2addr v7, v9

    add-int/lit8 v4, v4, 0x1

    goto :goto_147

    :cond_152
    sget-object v1, Ljava/util/Locale;->US:Ljava/util/Locale;

    const-string v2, "%03d"

    new-array v3, v3, [Ljava/lang/Object;

    const-wide/16 v4, 0x3e8

    rem-long/2addr v7, v4

    invoke-static {v7, v8}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v4

    aput-object v4, v3, v6

    invoke-static {v1, v2, v3}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    const-string v2, "send_date"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, "."

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, "Z"

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v2, v0, p1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-void
.end method

.method private static c(Lcom/kochava/base/d;Lorg/json/JSONObject;)V
    .registers 4
    .param p0    # Lcom/kochava/base/d;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "identity_link"

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v0

    if-eqz v0, :cond_14

    const-string v1, "identity_link"

    invoke-virtual {p0, v1}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    invoke-static {p1, v0}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    :cond_14
    return-void
.end method


# virtual methods
.method final a()J
    .registers 3
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-boolean v0, p0, Lcom/kochava/base/i;->c:Z

    if-eqz v0, :cond_7

    iget-wide v0, p0, Lcom/kochava/base/i;->d:J

    return-wide v0

    :cond_7
    iget-object v0, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-wide v0, v0, Lcom/kochava/base/h;->s:J

    return-wide v0
.end method

.method final a(ILjava/lang/Object;)Lorg/json/JSONObject;
    .registers 9
    .param p2    # Ljava/lang/Object;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const/4 v0, 0x0

    const/4 v1, 0x1

    const/4 v2, 0x4

    const/4 v3, 0x0

    :try_start_4
    iget-object v4, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v4, v4, Lcom/kochava/base/h;->a:Landroid/content/Context;

    invoke-static {v4}, Lcom/kochava/base/d;->b(Landroid/content/Context;)Z

    move-result v4

    if-eqz v4, :cond_21

    invoke-direct {p0, p1}, Lcom/kochava/base/i;->b(I)Ljava/lang/String;

    move-result-object p1

    invoke-direct {p0, p2}, Lcom/kochava/base/i;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p2

    invoke-static {p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    new-instance p2, Lorg/json/JSONObject;

    invoke-direct {p2, p1}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    move-object v3, p2

    goto :goto_3b

    :cond_21
    const-string p1, "TSK"

    const-string p2, "post"

    new-array v4, v1, [Ljava/lang/Object;

    const-string v5, "Error: No Network Connection"

    aput-object v5, v4, v0

    invoke-static {v2, p1, p2, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_2e
    .catch Ljava/lang/Throwable; {:try_start_4 .. :try_end_2e} :catch_2f

    goto :goto_3b

    :catch_2f
    move-exception p1

    const-string p2, "TSK"

    const-string v4, "post"

    new-array v1, v1, [Ljava/lang/Object;

    aput-object p1, v1, v0

    invoke-static {v2, p2, v4, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_3b
    return-object v3
.end method

.method final a(I)V
    .registers 7
    .param p1    # I
        .annotation build Landroid/support/annotation/IntRange;
            from = 0x0L
            to = 0x7fffffffL
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "TSK"

    const-string v1, "wakeSelf"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    invoke-static {p1}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    const/4 v3, 0x4

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    const v1, 0x7fffffff

    invoke-static {p1, v4, v1}, Lcom/kochava/base/d;->a(III)I

    move-result p1

    mul-int/lit16 p1, p1, 0x3e8

    int-to-long v1, p1

    invoke-virtual {v0, p0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;J)V

    return-void
.end method

.method final a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V
    .registers 24
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    move-object/from16 v1, p0

    move/from16 v0, p1

    move-object/from16 v11, p2

    move-object/from16 v12, p3

    iget-object v2, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "dp_options"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    const/4 v13, 0x1

    invoke-static {v2, v13}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v4

    iget-object v2, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "dp_override"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2, v13}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v5

    iget-object v2, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "blacklist"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v14

    iget-object v2, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "whitelist"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v15

    const-string v2, "TSK"

    const-string v3, "buildPayload"

    new-array v6, v13, [Ljava/lang/Object;

    const-string v7, "Main"

    const/4 v10, 0x0

    aput-object v7, v6, v10

    const/4 v9, 0x5

    invoke-static {v9, v2, v3, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v2, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->a:Landroid/content/Context;

    iget-object v3, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    iget-object v6, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->b:Ljava/util/List;

    move-object v7, v14

    move-object v8, v15

    move/from16 v9, p1

    move-object/from16 v10, p3

    invoke-static/range {v2 .. v10}, Lcom/kochava/base/c;->a(Landroid/content/Context;Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONObject;Ljava/util/List;Lorg/json/JSONArray;Lorg/json/JSONArray;ILorg/json/JSONObject;)V

    sget-object v2, Lcom/kochava/base/i;->b:Ljava/lang/Object;

    monitor-enter v2

    :try_start_68
    const-string v3, "TSK"

    const-string v4, "buildPayload"

    new-array v5, v13, [Ljava/lang/Object;

    const-string v6, "Extra in lock"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    const/4 v6, 0x5

    invoke-static {v6, v3, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const/4 v3, 0x3

    const/4 v4, 0x2

    if-nez v14, :cond_8f

    const/4 v5, 0x6

    if-eq v0, v5, :cond_86

    const/16 v5, 0x8

    if-eq v0, v5, :cond_86

    if-eq v0, v4, :cond_86

    if-ne v0, v3, :cond_8f

    :cond_86
    const-string v5, "backfilled"

    invoke-static {v13}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v8

    invoke-static {v5, v8, v11}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_8f
    invoke-static/range {p1 .. p2}, Lcom/kochava/base/i;->a(ILorg/json/JSONObject;)V

    iget-object v5, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v5, v5, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v11, v5}, Lcom/kochava/base/i;->a(Lorg/json/JSONObject;Lcom/kochava/base/d;)V

    const-string v5, "sdk_protocol"

    const/16 v8, 0xb

    invoke-static {v8}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object v8

    invoke-static {v5, v8, v11}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v5, "sdk_version"

    iget-object v8, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v8, v8, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v9, "sdk_version"

    invoke-virtual {v8, v9}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v8

    const-string v9, ""

    invoke-static {v8, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v8

    invoke-static {v5, v8, v11}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v5, "nt_id"

    new-instance v8, Ljava/lang/StringBuilder;

    invoke-direct {v8}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v9, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v9, v9, Lcom/kochava/base/h;->n:Ljava/lang/String;

    invoke-virtual {v8, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v9, "-"

    invoke-virtual {v8, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-static {}, Ljava/util/UUID;->randomUUID()Ljava/util/UUID;

    move-result-object v9

    invoke-virtual {v9}, Ljava/util/UUID;->toString()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v8, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v8}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v8

    invoke-static {v5, v8, v11}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v5, "data"

    invoke-static {v5, v12, v11}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v5, "usertime"

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->c()J

    move-result-wide v8

    const-wide/16 v16, 0x3e8

    div-long v8, v8, v16

    invoke-static {v8, v9}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v8

    invoke-static {v5, v8, v12}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->b()Z

    move-result v5

    const-wide v8, 0x40c3880000000000L    # 10000.0

    const-wide/16 v16, 0xa

    if-nez v5, :cond_123

    if-eq v0, v3, :cond_123

    if-ne v0, v4, :cond_106

    goto :goto_123

    :cond_106
    const-string v3, "uptime"

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->c()J

    move-result-wide v4

    iget-object v10, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    move-object/from16 v18, v14

    iget-wide v13, v10, Lcom/kochava/base/h;->p:J
    :try_end_112
    .catchall {:try_start_68 .. :try_end_112} :catchall_229

    const/4 v10, 0x0

    sub-long/2addr v4, v13

    mul-long v4, v4, v16

    long-to-double v4, v4

    invoke-static {v4, v5}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v4, v8

    :try_start_11b
    invoke-static {v4, v5}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object v4

    :goto_11f
    invoke-static {v3, v4, v12}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    goto :goto_156

    :cond_123
    :goto_123
    move-object/from16 v18, v14

    if-eq v0, v4, :cond_136

    iget-object v3, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v4, "session_window_uptime"

    invoke-virtual {v3, v4}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v7}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v10

    goto :goto_137

    :cond_136
    const/4 v10, 0x0

    :goto_137
    const-string v3, "uptime"

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->c()J

    move-result-wide v4

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->a()J

    move-result-wide v13
    :try_end_141
    .catchall {:try_start_11b .. :try_end_141} :catchall_229

    const/16 v19, 0x0

    sub-long/2addr v4, v13

    mul-long v4, v4, v16

    long-to-double v4, v4

    invoke-static {v4, v5}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v4, v8

    int-to-double v8, v10

    invoke-static {v8, v9}, Ljava/lang/Double;->isNaN(D)Z

    const/4 v10, 0x0

    add-double/2addr v4, v8

    :try_start_151
    invoke-static {v4, v5}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object v4

    goto :goto_11f

    :goto_156
    iget-object v3, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-boolean v3, v3, Lcom/kochava/base/h;->o:Z

    if-eqz v3, :cond_192

    new-instance v3, Lorg/json/JSONObject;

    invoke-direct {v3}, Lorg/json/JSONObject;-><init>()V

    const-string v4, "required"

    iget-object v5, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v5, v5, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v5}, Lcom/kochava/base/b;->d()Z

    move-result v5

    invoke-static {v5}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v5

    invoke-static {v4, v5, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object v4, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v4, v4, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v4}, Lcom/kochava/base/b;->e()Z

    move-result v4

    if-eqz v4, :cond_18d

    const-string v4, "time"

    iget-object v5, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v5, v5, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v5}, Lcom/kochava/base/b;->f()J

    move-result-wide v8

    invoke-static {v8, v9}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v5

    invoke-static {v4, v5, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_18d
    const-string v4, "consent"

    invoke-static {v4, v3, v11}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_192
    packed-switch v0, :pswitch_data_22c

    goto/16 :goto_21b

    :pswitch_197
    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->b()Z

    move-result v0

    move-object/from16 v3, v18

    :goto_19d
    invoke-static {v12, v3, v0}, Lcom/kochava/base/i;->a(Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V

    goto/16 :goto_21b

    :pswitch_1a2
    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v0, v12}, Lcom/kochava/base/i;->c(Lcom/kochava/base/d;Lorg/json/JSONObject;)V

    goto/16 :goto_21b

    :pswitch_1ab
    move-object/from16 v3, v18

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->b()Z

    move-result v0

    goto :goto_19d

    :pswitch_1b2
    move-object/from16 v3, v18

    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const/4 v4, 0x1

    invoke-static {v0, v12, v3, v4}, Lcom/kochava/base/i;->a(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V

    goto :goto_21b

    :pswitch_1bd
    move-object/from16 v3, v18

    const/4 v4, 0x1

    invoke-static {v12, v3, v4}, Lcom/kochava/base/i;->a(Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V

    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "session_state_active_count"

    invoke-virtual {v0, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v0

    invoke-static {v12, v3, v0}, Lcom/kochava/base/i;->a(Lorg/json/JSONObject;Lorg/json/JSONArray;I)V

    const-string v0, "state"

    const-string v3, "pause"

    :goto_1d8
    invoke-static {v0, v3, v12}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    goto :goto_21b

    :pswitch_1dc
    move-object/from16 v3, v18

    const/4 v0, 0x1

    invoke-static {v12, v3, v0}, Lcom/kochava/base/i;->a(Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V

    const-string v0, "state"

    const-string v3, "resume"

    goto :goto_1d8

    :pswitch_1e7
    move-object/from16 v3, v18

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/i;->b()Z

    move-result v0

    invoke-static {v12, v3, v0}, Lcom/kochava/base/i;->a(Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V

    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v0, v12, v3, v7}, Lcom/kochava/base/i;->a(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;Z)V

    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v0, v12, v3}, Lcom/kochava/base/i;->a(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;)V

    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v0, v12, v3}, Lcom/kochava/base/i;->b(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;)V

    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v0, v12, v3, v15}, Lcom/kochava/base/i;->a(Lcom/kochava/base/d;Lorg/json/JSONObject;Lorg/json/JSONArray;Lorg/json/JSONArray;)V

    goto :goto_21b

    :pswitch_20d
    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v0, v11}, Lcom/kochava/base/i;->a(Lcom/kochava/base/d;Lorg/json/JSONObject;)V

    iget-object v0, v1, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v0, v12}, Lcom/kochava/base/i;->b(Lcom/kochava/base/d;Lorg/json/JSONObject;)V

    :goto_21b
    :pswitch_21b
    monitor-exit v2
    :try_end_21c
    .catchall {:try_start_151 .. :try_end_21c} :catchall_229

    const-string v0, "TSK"

    const-string v2, "buildPayload"

    const/4 v3, 0x1

    new-array v3, v3, [Ljava/lang/Object;

    aput-object v11, v3, v7

    invoke-static {v6, v0, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :catchall_229
    move-exception v0

    :try_start_22a
    monitor-exit v2
    :try_end_22b
    .catchall {:try_start_22a .. :try_end_22b} :catchall_229

    throw v0

    :pswitch_data_22c
    .packed-switch 0x0
        :pswitch_20d
        :pswitch_1e7
        :pswitch_1dc
        :pswitch_1bd
        :pswitch_1b2
        :pswitch_21b
        :pswitch_1ab
        :pswitch_1a2
        :pswitch_197
        :pswitch_21b
        :pswitch_21b
    .end packed-switch
.end method

.method final a(Z)V
    .registers 7
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v0}, Lcom/kochava/base/b;->k()Z

    move-result v0

    if-nez v0, :cond_1b

    const/4 p1, 0x4

    const-string v0, "TSK"

    const-string v1, "wakeControlle"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x0

    const-string v4, "Controller Busy. Returning."

    aput-object v4, v2, v3

    invoke-static {p1, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_1b
    if-eqz p1, :cond_21

    invoke-virtual {p0}, Lcom/kochava/base/i;->k()V

    goto :goto_44

    :cond_21
    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    invoke-virtual {p1}, Lcom/kochava/base/h;->a()Z

    move-result p1

    if-nez p1, :cond_44

    iget-object p1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->h:Ljava/lang/Runnable;

    iget-object v1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "kvtracker_wait"

    invoke-virtual {v1, v2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    const/4 v2, 0x5

    invoke-static {v1, v2}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v1

    mul-int/lit16 v1, v1, 0x3e8

    int-to-long v1, v1

    invoke-virtual {p1, v0, v1, v2}, Lcom/kochava/base/h;->b(Ljava/lang/Runnable;J)V

    :cond_44
    :goto_44
    return-void
.end method

.method final a(Lorg/json/JSONObject;Z)Z
    .registers 13
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        value = "null, _ -> true"
    .end annotation

    const/4 v0, 0x4

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-nez p1, :cond_18

    const-string p1, "TSK"

    const-string v3, "checkErrorAnd"

    new-array v4, v2, [Ljava/lang/Object;

    const-string v5, "Network Error"

    aput-object v5, v4, v1

    invoke-static {v0, p1, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    if-eqz p2, :cond_17

    invoke-virtual {p0, v2}, Lcom/kochava/base/i;->b(Z)V

    :cond_17
    return v2

    :cond_18
    const-string v3, "error"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const-string v4, ""

    invoke-static {v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/String;->isEmpty()Z

    move-result v4

    if-nez v4, :cond_47

    const/4 v4, 0x2

    const-string v5, "TSK"

    const-string v6, "checkErrorAnd"

    new-array v7, v2, [Ljava/lang/Object;

    new-instance v8, Ljava/lang/StringBuilder;

    invoke-direct {v8}, Ljava/lang/StringBuilder;-><init>()V

    const-string v9, "Error: "

    invoke-virtual {v8, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v8, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v8}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    aput-object v3, v7, v1

    invoke-static {v4, v5, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_47
    const-string v3, "success"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v3

    if-nez v3, :cond_66

    const-string p1, "TSK"

    const-string v3, "checkErrorAnd"

    new-array v4, v2, [Ljava/lang/Object;

    const-string v5, "Success False"

    aput-object v5, v4, v1

    invoke-static {v0, p1, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    if-eqz p2, :cond_65

    invoke-virtual {p0, v1}, Lcom/kochava/base/i;->b(Z)V

    :cond_65
    return v2

    :cond_66
    const-string v3, "data"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v3

    if-eqz v3, :cond_99

    const-string v4, "retry"

    invoke-virtual {v3, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const/4 v4, -0x1

    invoke-static {v3, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    if-eq v3, v4, :cond_99

    const-string p1, "TSK"

    const-string v4, "checkErrorAnd"

    new-array v5, v2, [Ljava/lang/Object;

    const-string v6, "Retry Time"

    aput-object v6, v5, v1

    invoke-static {v0, p1, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    if-eqz p2, :cond_98

    const p1, 0x7fffffff

    invoke-static {v3, v1, p1}, Lcom/kochava/base/d;->a(III)I

    move-result p1

    invoke-virtual {p0, p1}, Lcom/kochava/base/i;->a(I)V

    :cond_98
    return v2

    :cond_99
    const-string v0, "msg"

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    invoke-static {p1}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object p1

    if-eqz p1, :cond_c5

    const/4 v0, 0x0

    :goto_a6
    invoke-virtual {p1}, Lorg/json/JSONArray;->length()I

    move-result v3

    if-ge v0, v3, :cond_c5

    invoke-virtual {p1, v0}, Lorg/json/JSONArray;->opt(I)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    const-string v4, "resonance_cascade"

    invoke-virtual {v4, v3}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v3

    if-eqz v3, :cond_c2

    if-eqz p2, :cond_c1

    invoke-virtual {p0, v1}, Lcom/kochava/base/i;->b(Z)V

    :cond_c1
    return v2

    :cond_c2
    add-int/lit8 v0, v0, 0x1

    goto :goto_a6

    :cond_c5
    return v1
.end method

.method final b(ILorg/json/JSONObject;)Lorg/json/JSONObject;
    .registers 5
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    invoke-virtual {p0, p1, v0, v1}, Lcom/kochava/base/i;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    invoke-static {v1, p2}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    return-object v1
.end method

.method final b(Z)V
    .registers 8
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "TSK"

    const-string v1, "retry"

    const/4 v2, 0x1

    new-array v3, v2, [Ljava/lang/Object;

    invoke-static {p1}, Ljava/lang/Boolean;->toString(Z)Ljava/lang/String;

    move-result-object v4

    const/4 v5, 0x0

    aput-object v4, v3, v5

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const/16 v0, 0x3c

    const/16 v1, 0xa

    if-eqz p1, :cond_37

    iget p1, p0, Lcom/kochava/base/i;->h:I

    add-int/2addr p1, v2

    invoke-static {p1, v2, v4}, Lcom/kochava/base/d;->a(III)I

    move-result p1

    iput p1, p0, Lcom/kochava/base/i;->h:I

    iget p1, p0, Lcom/kochava/base/i;->h:I

    packed-switch p1, :pswitch_data_4e

    :goto_26
    invoke-virtual {p0, v1}, Lcom/kochava/base/i;->a(I)V

    goto :goto_4c

    :pswitch_2a
    const/16 p1, 0xe10

    goto :goto_2f

    :pswitch_2d
    const/16 p1, 0x12c

    :goto_2f
    invoke-virtual {p0, p1}, Lcom/kochava/base/i;->a(I)V

    goto :goto_4c

    :pswitch_33
    invoke-virtual {p0, v0}, Lcom/kochava/base/i;->a(I)V

    goto :goto_4c

    :cond_37
    iget p1, p0, Lcom/kochava/base/i;->g:I

    add-int/2addr p1, v2

    invoke-static {p1, v2, v4}, Lcom/kochava/base/d;->a(III)I

    move-result p1

    iput p1, p0, Lcom/kochava/base/i;->g:I

    iget p1, p0, Lcom/kochava/base/i;->g:I

    packed-switch p1, :pswitch_data_58

    goto :goto_26

    :pswitch_46
    const/16 p1, 0x1e

    goto :goto_2f

    :pswitch_49
    const/16 p1, 0x14

    goto :goto_2f

    :goto_4c
    return-void

    nop

    :pswitch_data_4e
    .packed-switch 0x2
        :pswitch_33
        :pswitch_2d
        :pswitch_2a
    .end packed-switch

    :pswitch_data_58
    .packed-switch 0x2
        :pswitch_49
        :pswitch_46
        :pswitch_33
    .end packed-switch
.end method

.method final b()Z
    .registers 2
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-boolean v0, p0, Lcom/kochava/base/i;->c:Z

    if-eqz v0, :cond_7

    iget-boolean v0, p0, Lcom/kochava/base/i;->e:Z

    return v0

    :cond_7
    iget-object v0, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v0}, Lcom/kochava/base/b;->l()Z

    move-result v0

    return v0
.end method

.method final c()J
    .registers 3
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-boolean v0, p0, Lcom/kochava/base/i;->c:Z

    if-eqz v0, :cond_7

    iget-wide v0, p0, Lcom/kochava/base/i;->f:J

    return-wide v0

    :cond_7
    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v0

    return-wide v0
.end method

.method final d()V
    .registers 2
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    invoke-virtual {p0}, Lcom/kochava/base/i;->j()V

    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/kochava/base/i;->i:Z

    return-void
.end method

.method final e()Z
    .registers 2
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-boolean v0, p0, Lcom/kochava/base/i;->i:Z

    return v0
.end method

.method final f()V
    .registers 2
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/kochava/base/i;->j:Z

    return-void
.end method

.method final g()Z
    .registers 2
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-boolean v0, p0, Lcom/kochava/base/i;->j:Z

    return v0
.end method

.method final h()V
    .registers 2
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/kochava/base/i;->k:Z

    return-void
.end method

.method final i()Z
    .registers 2
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-boolean v0, p0, Lcom/kochava/base/i;->k:Z

    return v0
.end method

.method final j()V
    .registers 2
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/kochava/base/i;->i:Z

    iput-boolean v0, p0, Lcom/kochava/base/i;->j:Z

    iput v0, p0, Lcom/kochava/base/i;->g:I

    iput v0, p0, Lcom/kochava/base/i;->h:I

    iput-boolean v0, p0, Lcom/kochava/base/i;->k:Z

    return-void
.end method

.method final k()V
    .registers 4
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v1, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->h:Ljava/lang/Runnable;

    const/4 v2, 0x0

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    return-void
.end method
