###### Class com.kochava.base.Tracker (com.kochava.base.Tracker)
.class public final Lcom/kochava/base/Tracker;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/kochava/base/Tracker$ConsentPartner;,
        Lcom/kochava/base/Tracker$IdentityLink;,
        Lcom/kochava/base/Tracker$Event;,
        Lcom/kochava/base/Tracker$Configuration;
    }
.end annotation


# static fields
.field public static final EVENT_TYPE_ACHIEVEMENT:I = 0x1

.field public static final EVENT_TYPE_ADD_TO_CART:I = 0x2

.field public static final EVENT_TYPE_ADD_TO_WISH_LIST:I = 0x3

.field public static final EVENT_TYPE_AD_VIEW:I = 0xc

.field public static final EVENT_TYPE_CHECKOUT_START:I = 0x4

.field public static final EVENT_TYPE_CONSENT_GRANTED:I = 0xf

.field public static final EVENT_TYPE_LEVEL_COMPLETE:I = 0x5

.field public static final EVENT_TYPE_PURCHASE:I = 0x6

.field public static final EVENT_TYPE_PUSH_OPENED:I = 0xe

.field public static final EVENT_TYPE_PUSH_RECEIVED:I = 0xd

.field public static final EVENT_TYPE_RATING:I = 0x7

.field public static final EVENT_TYPE_REGISTRATION_COMPLETE:I = 0x8

.field public static final EVENT_TYPE_SEARCH:I = 0x9

.field public static final EVENT_TYPE_TUTORIAL_COMPLETE:I = 0xa

.field public static final EVENT_TYPE_VIEW:I = 0xb

.field public static final LOG_LEVEL_DEBUG:I = 0x4

.field public static final LOG_LEVEL_ERROR:I = 0x1

.field public static final LOG_LEVEL_INFO:I = 0x3

.field public static final LOG_LEVEL_NONE:I = 0x0

.field public static final LOG_LEVEL_TRACE:I = 0x5

.field public static final LOG_LEVEL_WARN:I = 0x2

.field private static final a:Lcom/kochava/base/Tracker;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# instance fields
.field private b:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private c:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private transient d:I

.field private transient e:Lcom/kochava/base/LogListener;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private transient f:I

.field private g:Lcom/kochava/base/a;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .registers 1

    new-instance v0, Lcom/kochava/base/Tracker;

    invoke-direct {v0}, Lcom/kochava/base/Tracker;-><init>()V

    sput-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    return-void
.end method

.method private constructor <init>()V
    .registers 3

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/Tracker;->b:Ljava/lang/String;

    iput-object v0, p0, Lcom/kochava/base/Tracker;->c:Ljava/lang/String;

    const/4 v1, 0x5

    iput v1, p0, Lcom/kochava/base/Tracker;->d:I

    iput-object v0, p0, Lcom/kochava/base/Tracker;->e:Lcom/kochava/base/LogListener;

    const/4 v1, 0x0

    iput v1, p0, Lcom/kochava/base/Tracker;->f:I

    iput-object v0, p0, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    return-void
.end method

.method static varargs a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    .registers 11
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            value = 0x3L
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            max = 0xdL
            min = 0x3L
        .end annotation
    .end param
    .param p3    # [Ljava/lang/Object;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    if-eqz p0, :cond_145

    :try_start_5
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v1, v1, Lcom/kochava/base/Tracker;->d:I

    if-eqz v1, :cond_11

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v1, v1, Lcom/kochava/base/Tracker;->d:I

    if-ge v1, p0, :cond_1f

    :cond_11
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v1, v1, Lcom/kochava/base/Tracker;->f:I

    if-eqz v1, :cond_145

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v1, v1, Lcom/kochava/base/Tracker;->f:I

    if-ge v1, p0, :cond_1f

    goto/16 :goto_145

    :cond_1f
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "KO/"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "TR/"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/String;->length()I

    move-result v2

    const/4 v3, 0x3

    invoke-static {v2, v3}, Ljava/lang/Math;->min(II)I

    move-result v2

    const/4 v3, 0x0

    invoke-virtual {v1, p1, v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/CharSequence;II)Ljava/lang/StringBuilder;

    const-string p1, "/"

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/String;->length()I

    move-result p1

    const/16 v2, 0xd

    invoke-static {p1, v2}, Ljava/lang/Math;->min(II)I

    move-result p1

    invoke-virtual {v1, p2, v3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/CharSequence;II)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    if-eqz p3, :cond_e8

    const/4 v1, 0x0

    :goto_59
    array-length v2, p3

    if-ge v1, v2, :cond_e8

    aget-object v2, p3, v1
    :try_end_5e
    .catchall {:try_start_5 .. :try_end_5e} :catchall_143

    if-nez v2, :cond_62

    goto/16 :goto_e4

    :cond_62
    const/4 v2, 0x0

    :try_start_63
    aget-object v4, p3, v1

    instance-of v4, v4, Ljava/lang/String;

    const/4 v5, 0x2

    if-eqz v4, :cond_8b

    aget-object v4, p3, v1

    invoke-static {v4}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v4

    aget-object v6, p3, v1

    invoke-static {v6}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v6

    if-eqz v4, :cond_7c

    invoke-virtual {v4, v5}, Lorg/json/JSONObject;->toString(I)Ljava/lang/String;

    move-result-object v2

    :cond_7c
    if-nez v2, :cond_84

    if-eqz v6, :cond_84

    invoke-virtual {v6, v5}, Lorg/json/JSONArray;->toString(I)Ljava/lang/String;

    move-result-object v2

    :cond_84
    if-nez v2, :cond_d5

    aget-object v2, p3, v1

    check-cast v2, Ljava/lang/String;

    goto :goto_d5

    :cond_8b
    aget-object v2, p3, v1

    instance-of v2, v2, Lorg/json/JSONObject;

    if-eqz v2, :cond_9a

    aget-object v2, p3, v1

    check-cast v2, Lorg/json/JSONObject;

    invoke-virtual {v2, v5}, Lorg/json/JSONObject;->toString(I)Ljava/lang/String;

    move-result-object v2

    goto :goto_d5

    :cond_9a
    aget-object v2, p3, v1

    instance-of v2, v2, Lorg/json/JSONArray;

    if-eqz v2, :cond_a9

    aget-object v2, p3, v1

    check-cast v2, Lorg/json/JSONArray;

    invoke-virtual {v2, v5}, Lorg/json/JSONArray;->toString(I)Ljava/lang/String;

    move-result-object v2

    goto :goto_d5

    :cond_a9
    aget-object v2, p3, v1

    instance-of v2, v2, Ljava/lang/Throwable;

    if-eqz v2, :cond_b8

    aget-object v2, p3, v1

    check-cast v2, Ljava/lang/Throwable;

    invoke-static {v2}, Landroid/util/Log;->getStackTraceString(Ljava/lang/Throwable;)Ljava/lang/String;

    move-result-object v2

    goto :goto_d5

    :cond_b8
    aget-object v2, p3, v1

    invoke-virtual {v2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2
    :try_end_be
    .catch Ljava/lang/Throwable; {:try_start_63 .. :try_end_be} :catch_bf
    .catchall {:try_start_63 .. :try_end_be} :catchall_143

    goto :goto_d5

    :catch_bf
    move-exception v2

    :try_start_c0
    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    const-string v5, "Failed to build message.\n"

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-static {v2}, Landroid/util/Log;->getStackTraceString(Ljava/lang/Throwable;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v4, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    :cond_d5
    :goto_d5
    if-eqz v2, :cond_e4

    invoke-virtual {p2, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    array-length v2, p3

    add-int/lit8 v2, v2, -0x1

    if-ge v1, v2, :cond_e4

    const-string v2, "\n"

    invoke-virtual {p2, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    :cond_e4
    :goto_e4
    add-int/lit8 v1, v1, 0x1

    goto/16 :goto_59

    :cond_e8
    invoke-virtual {p2}, Ljava/lang/StringBuilder;->length()I

    move-result p3

    if-nez p3, :cond_f3

    const-string p3, " "

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    :cond_f3
    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    const-string p3, "\n"

    invoke-virtual {p2, p3}, Ljava/lang/String;->split(Ljava/lang/String;)[Ljava/lang/String;

    move-result-object p2

    array-length p3, p2

    :goto_fe
    if-ge v3, p3, :cond_141

    aget-object v1, p2, v3

    sget-object v2, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v2, v2, Lcom/kochava/base/Tracker;->f:I

    if-lez v2, :cond_11b

    sget-object v2, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v2, v2, Lcom/kochava/base/Tracker;->f:I

    if-gt p0, v2, :cond_11b

    sget-object v2, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v2, v2, Lcom/kochava/base/Tracker;->e:Lcom/kochava/base/LogListener;
    :try_end_112
    .catchall {:try_start_c0 .. :try_end_112} :catchall_143

    if-eqz v2, :cond_11b

    :try_start_114
    sget-object v2, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v2, v2, Lcom/kochava/base/Tracker;->e:Lcom/kochava/base/LogListener;

    invoke-interface {v2, p0, p1, v1}, Lcom/kochava/base/LogListener;->onLog(ILjava/lang/String;Ljava/lang/String;)V
    :try_end_11b
    .catch Ljava/lang/Throwable; {:try_start_114 .. :try_end_11b} :catch_11b
    .catchall {:try_start_114 .. :try_end_11b} :catchall_143

    :catch_11b
    :cond_11b
    :try_start_11b
    sget-object v2, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v2, v2, Lcom/kochava/base/Tracker;->d:I

    if-lez v2, :cond_13e

    sget-object v2, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v2, v2, Lcom/kochava/base/Tracker;->d:I

    if-gt p0, v2, :cond_13e

    packed-switch p0, :pswitch_data_14a

    goto :goto_13e

    :pswitch_12b
    invoke-static {p1, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_13e

    :pswitch_12f
    invoke-static {p1, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_13e

    :pswitch_133
    invoke-static {p1, v1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_13e

    :pswitch_137
    invoke-static {p1, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_13e

    :pswitch_13b
    invoke-static {p1, v1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    :cond_13e
    :goto_13e
    :pswitch_13e
    add-int/lit8 v3, v3, 0x1

    goto :goto_fe

    :cond_141
    monitor-exit v0

    return-void

    :catchall_143
    move-exception p0

    goto :goto_147

    :cond_145
    :goto_145
    monitor-exit v0

    return-void

    :goto_147
    monitor-exit v0
    :try_end_148
    .catchall {:try_start_11b .. :try_end_148} :catchall_143

    throw p0

    nop

    :pswitch_data_14a
    .packed-switch 0x0
        :pswitch_13e
        :pswitch_13b
        :pswitch_137
        :pswitch_133
        :pswitch_12f
        :pswitch_12b
    .end packed-switch
.end method

.method public static addPushToken(Ljava/lang/String;)V
    .registers 9
    .param p0    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "addPushToken"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "addPushToken"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_29

    if-eqz p0, :cond_29

    invoke-virtual {p0}, Ljava/lang/String;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_29

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1, p0, v4}, Lcom/kochava/base/a;->a(Ljava/lang/String;Z)V

    goto :goto_37

    :cond_29
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "addPushToken"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_37
    monitor-exit v0

    return-void

    :catchall_39
    move-exception p0

    monitor-exit v0
    :try_end_3b
    .catchall {:try_start_4 .. :try_end_3b} :catchall_39

    throw p0
.end method

.method public static clearConsentShouldPrompt()V
    .registers 8

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "clearConsentS"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "clearConsentShouldPrompt"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_21

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->i()V

    goto :goto_2f

    :cond_21
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "clearConsentS"

    new-array v4, v4, [Ljava/lang/Object;

    const-string v5, "Invalid Configuration or Parameter"

    aput-object v5, v4, v7

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_2f
    monitor-exit v0

    return-void

    :catchall_31
    move-exception v1

    monitor-exit v0
    :try_end_33
    .catchall {:try_start_4 .. :try_end_33} :catchall_31

    throw v1
.end method

.method public static configure(Lcom/kochava/base/Tracker$Configuration;)V
    .registers 22
    .param p0    # Lcom/kochava/base/Tracker$Configuration;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/annotation/SuppressLint;
        value = {
            "ObsoleteSdkInt"
        }
    .end annotation

    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v1

    :try_start_3
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v2, 0xe

    const/4 v3, 0x1

    const/4 v4, 0x0

    if-ge v0, v2, :cond_1a

    const-string v0, "TRA"

    const-string v2, "configure"

    new-array v5, v3, [Ljava/lang/Object;

    const-string v6, "Below API 14 is unsupported. Cannot Configure."

    aput-object v6, v5, v4

    invoke-static {v3, v0, v2, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    monitor-exit v1
    :try_end_19
    .catchall {:try_start_3 .. :try_end_19} :catchall_220

    return-void

    :cond_1a
    const/4 v2, 0x2

    const/4 v5, 0x0

    :try_start_1c
    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v0, v0, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v0, :cond_31

    const-string v0, "TRA"

    const-string v6, "configure"

    new-array v7, v3, [Ljava/lang/Object;

    const-string v8, "Already Configured"

    aput-object v8, v7, v4

    invoke-static {v2, v0, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_2f
    .catch Ljava/lang/Throwable; {:try_start_1c .. :try_end_2f} :catch_209
    .catchall {:try_start_1c .. :try_end_2f} :catchall_220

    :try_start_2f
    monitor-exit v1
    :try_end_30
    .catchall {:try_start_2f .. :try_end_30} :catchall_220

    return-void

    :cond_31
    if-nez p0, :cond_42

    :try_start_33
    const-string v0, "TRA"

    const-string v6, "configure"

    new-array v7, v3, [Ljava/lang/Object;

    const-string v8, "Null Configuration"

    aput-object v8, v7, v4

    invoke-static {v3, v0, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_40
    .catch Ljava/lang/Throwable; {:try_start_33 .. :try_end_40} :catch_209
    .catchall {:try_start_33 .. :try_end_40} :catchall_220

    :try_start_40
    monitor-exit v1
    :try_end_41
    .catchall {:try_start_40 .. :try_end_41} :catchall_220

    return-void

    :cond_42
    :try_start_42
    sget-object v6, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->a(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/Integer;

    move-result-object v7

    const/4 v8, 0x3

    invoke-static {v7, v8}, Lcom/kochava/base/d;->a(Ljava/lang/Object;I)I

    move-result v7

    iput v7, v6, Lcom/kochava/base/Tracker;->d:I

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->b(Lcom/kochava/base/Tracker$Configuration;)Landroid/content/Context;

    move-result-object v6

    if-eqz v6, :cond_1fa

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->b(Lcom/kochava/base/Tracker$Configuration;)Landroid/content/Context;

    move-result-object v6

    invoke-virtual {v6}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object v6

    if-nez v6, :cond_61

    goto/16 :goto_1fa

    :cond_61
    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->b(Lcom/kochava/base/Tracker$Configuration;)Landroid/content/Context;

    move-result-object v6

    invoke-virtual {v6}, Landroid/content/Context;->getApplicationContext()Landroid/content/Context;

    move-result-object v10

    const-string v6, "koov"

    invoke-virtual {v10, v6, v4}, Landroid/content/Context;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v6

    invoke-interface {v6}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v7

    invoke-interface {v7}, Landroid/content/SharedPreferences$Editor;->apply()V

    const-string v7, "log_level"

    const/4 v9, -0x1

    invoke-interface {v6, v7, v9}, Landroid/content/SharedPreferences;->getInt(Ljava/lang/String;I)I

    move-result v7

    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v7

    sget-object v9, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v9, v9, Lcom/kochava/base/Tracker;->d:I

    invoke-static {v7, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;I)I

    move-result v7

    sget-object v9, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v9, v9, Lcom/kochava/base/Tracker;->d:I

    const/4 v11, 0x4

    if-eq v7, v9, :cond_b0

    sget-object v9, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput v7, v9, Lcom/kochava/base/Tracker;->d:I

    const-string v9, "TRA"

    const-string v12, "configure"

    new-array v13, v3, [Ljava/lang/Object;

    new-instance v14, Ljava/lang/StringBuilder;

    invoke-direct {v14}, Ljava/lang/StringBuilder;-><init>()V

    const-string v15, "Override LogLevel "

    invoke-virtual {v14, v15}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v14, v7}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v14}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    aput-object v7, v13, v4

    invoke-static {v11, v9, v12, v13}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_b0
    new-instance v7, Lorg/json/JSONObject;

    invoke-direct {v7}, Lorg/json/JSONObject;-><init>()V

    const-string v9, "url_init"

    const-string v12, "url_init"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    invoke-static {v9, v12, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    const-string v9, "url_push_token_add"

    const-string v12, "url_push_token_add"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    invoke-static {v9, v12, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    const-string v9, "url_push_token_remove"

    const-string v12, "url_push_token_remove"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    invoke-static {v9, v12, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    const-string v9, "url_get_attribution"

    const-string v12, "url_get_attribution"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    invoke-static {v9, v12, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    const-string v9, "url_initial"

    const-string v12, "url_initial"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    invoke-static {v9, v12, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    const-string v9, "url_update"

    const-string v12, "url_update"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    invoke-static {v9, v12, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    const-string v9, "url_identity_link"

    const-string v12, "url_identity_link"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    invoke-static {v9, v12, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    const-string v9, "url_event"

    const-string v12, "url_event"

    invoke-interface {v6, v12, v5}, Landroid/content/SharedPreferences;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v6

    invoke-static {v9, v6, v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;I)V

    invoke-virtual {v7}, Lorg/json/JSONObject;->length()I

    move-result v6

    if-eqz v6, :cond_122

    const-string v6, "TRA"

    const-string v9, "configure"

    new-array v12, v2, [Ljava/lang/Object;

    const-string v13, "Override URLs"

    aput-object v13, v12, v4

    aput-object v7, v12, v3

    invoke-static {v11, v6, v9, v12}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_122
    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->c(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;

    move-result-object v6

    if-eqz v6, :cond_139

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->c(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/String;->isEmpty()Z

    move-result v6

    if-eqz v6, :cond_137

    goto :goto_139

    :cond_137
    const/4 v6, 0x0

    goto :goto_13a

    :cond_139
    :goto_139
    const/4 v6, 0x1

    :goto_13a
    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->d(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;

    move-result-object v9

    if-eqz v9, :cond_151

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->d(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v9}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v9}, Ljava/lang/String;->isEmpty()Z

    move-result v9

    if-eqz v9, :cond_14f

    goto :goto_151

    :cond_14f
    const/4 v9, 0x0

    goto :goto_152

    :cond_151
    :goto_151
    const/4 v9, 0x1

    :goto_152
    if-eqz v6, :cond_156

    if-nez v9, :cond_15a

    :cond_156
    if-nez v6, :cond_169

    if-nez v9, :cond_169

    :cond_15a
    const-string v0, "TRA"

    const-string v6, "configure"

    new-array v7, v3, [Ljava/lang/Object;

    const-string v8, "Either (but not both) App Guid or Partner Name required"

    aput-object v8, v7, v4

    invoke-static {v3, v0, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_167
    .catch Ljava/lang/Throwable; {:try_start_42 .. :try_end_167} :catch_209
    .catchall {:try_start_42 .. :try_end_167} :catchall_220

    :try_start_167
    monitor-exit v1
    :try_end_168
    .catchall {:try_start_167 .. :try_end_168} :catchall_220

    return-void

    :cond_169
    :try_start_169
    sget-object v6, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    new-instance v15, Lcom/kochava/base/a;

    invoke-static {}, Lcom/kochava/base/Tracker;->getVersion()Ljava/lang/String;

    move-result-object v11

    sget-object v9, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v12, v9, Lcom/kochava/base/Tracker;->c:Ljava/lang/String;

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->c(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;

    move-result-object v13

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->d(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;

    move-result-object v14

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->e(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/AttributionListener;

    move-result-object v16

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->f(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/AttributionUpdateListener;

    move-result-object v17

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->g(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/ConsentStatusChangeListener;

    move-result-object v18

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->h(Lcom/kochava/base/Tracker$Configuration;)Lorg/json/JSONObject;

    move-result-object v19

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->i(Lcom/kochava/base/Tracker$Configuration;)Z

    move-result v20

    move-object v9, v15

    move-object v5, v15

    move-object/from16 v15, v16

    move-object/from16 v16, v17

    move-object/from16 v17, v18

    move-object/from16 v18, v7

    invoke-direct/range {v9 .. v20}, Lcom/kochava/base/a;-><init>(Landroid/content/Context;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/kochava/base/AttributionListener;Lcom/kochava/base/AttributionUpdateListener;Lcom/kochava/base/ConsentStatusChangeListener;Lorg/json/JSONObject;Lorg/json/JSONObject;Z)V

    iput-object v5, v6, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->j(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/Boolean;

    move-result-object v5

    if-eqz v5, :cond_1b5

    sget-object v5, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v5, v5, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->j(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/Boolean;

    move-result-object v6

    invoke-virtual {v6}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v6

    invoke-virtual {v5, v6}, Lcom/kochava/base/a;->a(Z)V

    :cond_1b5
    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->k(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/Tracker$IdentityLink;

    move-result-object v5

    if-eqz v5, :cond_1c6

    sget-object v5, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v5, v5, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-static/range {p0 .. p0}, Lcom/kochava/base/Tracker$Configuration;->k(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/Tracker$IdentityLink;

    move-result-object v0

    invoke-virtual {v5, v0}, Lcom/kochava/base/a;->a(Lcom/kochava/base/Tracker$IdentityLink;)V

    :cond_1c6
    const-string v0, "TRA"

    const-string v5, "configure"

    new-array v6, v3, [Ljava/lang/Object;

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v9, "Complete: "

    invoke-virtual {v7, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-static {}, Lcom/kochava/base/Tracker;->getVersion()Ljava/lang/String;

    move-result-object v9

    invoke-virtual {v7, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    aput-object v7, v6, v4

    invoke-static {v8, v0, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget v0, v0, Lcom/kochava/base/Tracker;->d:I

    if-le v0, v8, :cond_21e

    const-string v0, "TRA"

    const-string v5, "configure"

    new-array v6, v3, [Ljava/lang/Object;

    const-string v7, "Log Level set higher than recommended for publishing"

    aput-object v7, v6, v4

    invoke-static {v2, v0, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    goto :goto_21e

    :cond_1fa
    :goto_1fa
    const-string v0, "TRA"

    const-string v5, "configure"

    new-array v6, v3, [Ljava/lang/Object;

    const-string v7, "Null Context"

    aput-object v7, v6, v4

    invoke-static {v3, v0, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_207
    .catch Ljava/lang/Throwable; {:try_start_169 .. :try_end_207} :catch_209
    .catchall {:try_start_169 .. :try_end_207} :catchall_220

    :try_start_207
    monitor-exit v1

    return-void

    :catch_209
    move-exception v0

    const-string v5, "TRA"

    const-string v6, "configure"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v7, "Unknown"

    aput-object v7, v2, v4

    aput-object v0, v2, v3

    invoke-static {v3, v5, v6, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    const/4 v2, 0x0

    iput-object v2, v0, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    :cond_21e
    :goto_21e
    monitor-exit v1

    return-void

    :catchall_220
    move-exception v0

    monitor-exit v1
    :try_end_222
    .catchall {:try_start_207 .. :try_end_222} :catchall_220

    throw v0
.end method

.method public static ext(Ljava/lang/String;Ljava/lang/String;)V
    .registers 4
    .param p0    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    if-eqz p0, :cond_22

    :try_start_5
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->b:Ljava/lang/String;

    if-nez v1, :cond_22

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->c:Ljava/lang/String;

    if-nez v1, :cond_22

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-nez v1, :cond_22

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput-object p0, v1, Lcom/kochava/base/Tracker;->b:Ljava/lang/String;

    sget-object p0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput-object p1, p0, Lcom/kochava/base/Tracker;->c:Ljava/lang/String;

    goto :goto_22

    :catchall_20
    move-exception p0

    goto :goto_24

    :cond_22
    :goto_22
    monitor-exit v0

    return-void

    :goto_24
    monitor-exit v0
    :try_end_25
    .catchall {:try_start_5 .. :try_end_25} :catchall_20

    throw p0
.end method

.method public static getAttribution()Ljava/lang/String;
    .registers 7
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_15

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const-string v2, "attribution"

    invoke-virtual {v1, v2}, Lcom/kochava/base/a;->a(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    monitor-exit v0

    return-object v1

    :cond_15
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "getAttributio"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v1, ""

    monitor-exit v0

    return-object v1

    :catchall_29
    move-exception v1

    monitor-exit v0
    :try_end_2b
    .catchall {:try_start_3 .. :try_end_2b} :catchall_29

    throw v1
.end method

.method public static getConsentDescription()Ljava/lang/String;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_13

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->c()Ljava/lang/String;

    move-result-object v1

    monitor-exit v0

    return-object v1

    :cond_13
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "getConsentDes"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v1, ""

    monitor-exit v0

    return-object v1

    :catchall_27
    move-exception v1

    monitor-exit v0
    :try_end_29
    .catchall {:try_start_3 .. :try_end_29} :catchall_27

    throw v1
.end method

.method public static getConsentPartners()[Lcom/kochava/base/Tracker$ConsentPartner;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const/4 v2, 0x0

    const/4 v3, 0x1

    if-eqz v1, :cond_30

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->j()Lorg/json/JSONArray;

    move-result-object v1

    invoke-virtual {v1}, Lorg/json/JSONArray;->length()I

    move-result v4

    new-array v4, v4, [Lcom/kochava/base/Tracker$ConsentPartner;

    :goto_19
    array-length v5, v4

    if-ge v2, v5, :cond_2e

    new-instance v5, Lcom/kochava/base/Tracker$ConsentPartner;

    invoke-virtual {v1, v2}, Lorg/json/JSONArray;->opt(I)Ljava/lang/Object;

    move-result-object v6

    invoke-static {v6, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v6

    invoke-direct {v5, v6}, Lcom/kochava/base/Tracker$ConsentPartner;-><init>(Lorg/json/JSONObject;)V

    aput-object v5, v4, v2

    add-int/lit8 v2, v2, 0x1

    goto :goto_19

    :cond_2e
    monitor-exit v0

    return-object v4

    :cond_30
    const/4 v1, 0x2

    const-string v4, "TRA"

    const-string v5, "getConsentPar"

    new-array v3, v3, [Ljava/lang/Object;

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v3, v2

    invoke-static {v1, v4, v5, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-array v1, v2, [Lcom/kochava/base/Tracker$ConsentPartner;

    monitor-exit v0

    return-object v1

    :catchall_42
    move-exception v1

    monitor-exit v0
    :try_end_44
    .catchall {:try_start_3 .. :try_end_44} :catchall_42

    throw v1
.end method

.method public static getConsentPartnersJson()Ljava/lang/String;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_17

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->j()Lorg/json/JSONArray;

    move-result-object v1

    invoke-static {v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;)Ljava/lang/String;

    move-result-object v1

    monitor-exit v0

    return-object v1

    :cond_17
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "getConsentPar"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v1, "[]"

    monitor-exit v0

    return-object v1

    :catchall_2b
    move-exception v1

    monitor-exit v0
    :try_end_2d
    .catchall {:try_start_3 .. :try_end_2d} :catchall_2b

    throw v1
.end method

.method public static getConsentResponseTime()J
    .registers 7

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_13

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->f()J

    move-result-wide v1

    monitor-exit v0

    return-wide v1

    :cond_13
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "getConsentRes"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-wide/16 v1, 0x0

    monitor-exit v0

    return-wide v1

    :catchall_27
    move-exception v1

    monitor-exit v0
    :try_end_29
    .catchall {:try_start_3 .. :try_end_29} :catchall_27

    throw v1
.end method

.method public static getDeviceId()Ljava/lang/String;
    .registers 7
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_15

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const-string v2, "kochava_device_id"

    invoke-virtual {v1, v2}, Lcom/kochava/base/a;->a(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    monitor-exit v0

    return-object v1

    :cond_15
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "getDeviceId"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v4, v5

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v1, ""

    monitor-exit v0

    return-object v1

    :catchall_29
    move-exception v1

    monitor-exit v0
    :try_end_2b
    .catchall {:try_start_3 .. :try_end_2b} :catchall_29

    throw v1
.end method

.method public static getInstallReferrer()Lcom/kochava/base/InstallReferrer;
    .registers 7
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const/4 v2, 0x0

    if-eqz v1, :cond_24

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const-string v3, "install_referrer"

    invoke-virtual {v1, v3}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v1

    sget-object v3, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v3, v3, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const-string v4, "referrer"

    invoke-virtual {v3, v4}, Lcom/kochava/base/a;->a(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    invoke-static {v1, v2, v3}, Lcom/kochava/base/c$a;->a(Lorg/json/JSONObject;ZLjava/lang/String;)Lcom/kochava/base/InstallReferrer;

    move-result-object v1

    monitor-exit v0

    return-object v1

    :cond_24
    const/4 v1, 0x2

    const-string v3, "TRA"

    const-string v4, "getInstallRef"

    const/4 v5, 0x1

    new-array v5, v5, [Ljava/lang/Object;

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v5, v2

    invoke-static {v1, v3, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    const/4 v3, 0x0

    invoke-static {v1, v2, v3}, Lcom/kochava/base/c$a;->a(Lorg/json/JSONObject;ZLjava/lang/String;)Lcom/kochava/base/InstallReferrer;

    move-result-object v1

    monitor-exit v0

    return-object v1

    :catchall_3f
    move-exception v1

    monitor-exit v0
    :try_end_41
    .catchall {:try_start_3 .. :try_end_41} :catchall_3f

    throw v1
.end method

.method public static getVersion()Ljava/lang/String;
    .registers 3
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->b:Ljava/lang/String;

    if-eqz v1, :cond_24

    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "AndroidTracker 3.4.0 ("

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v2, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v2, v2, Lcom/kochava/base/Tracker;->b:Ljava/lang/String;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, ")"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    goto :goto_26

    :cond_24
    const-string v1, "AndroidTracker 3.4.0"

    :goto_26
    monitor-exit v0

    return-object v1

    :catchall_28
    move-exception v1

    monitor-exit v0
    :try_end_2a
    .catchall {:try_start_3 .. :try_end_2a} :catchall_28

    throw v1
.end method

.method public static isConfigured()Z
    .registers 2
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_b

    const/4 v1, 0x1

    goto :goto_c

    :cond_b
    const/4 v1, 0x0

    :goto_c
    monitor-exit v0

    return v1

    :catchall_e
    move-exception v1

    monitor-exit v0
    :try_end_10
    .catchall {:try_start_3 .. :try_end_10} :catchall_e

    throw v1
.end method

.method public static isConsentGranted()Z
    .registers 7

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_13

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->e()Z

    move-result v1

    monitor-exit v0

    return v1

    :cond_13
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "isConsentGran"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const-string v5, "Invalid Configuration or Parameter"

    const/4 v6, 0x0

    aput-object v5, v4, v6

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    monitor-exit v0

    return v6

    :catchall_25
    move-exception v1

    monitor-exit v0
    :try_end_27
    .catchall {:try_start_3 .. :try_end_27} :catchall_25

    throw v1
.end method

.method public static isConsentGrantedOrNotRequired()Z
    .registers 1

    invoke-static {}, Lcom/kochava/base/Tracker;->isConsentRequired()Z

    move-result v0

    if-eqz v0, :cond_f

    invoke-static {}, Lcom/kochava/base/Tracker;->isConsentGranted()Z

    move-result v0

    if-eqz v0, :cond_d

    goto :goto_f

    :cond_d
    const/4 v0, 0x0

    goto :goto_10

    :cond_f
    :goto_f
    const/4 v0, 0x1

    :goto_10
    return v0
.end method

.method public static isConsentRequired()Z
    .registers 8

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_13

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->d()Z

    move-result v1

    monitor-exit v0

    return v1

    :cond_13
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "isConsentRequ"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const/4 v6, 0x0

    const-string v7, "Invalid Configuration or Parameter"

    aput-object v7, v5, v6

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    monitor-exit v0

    return v4

    :catchall_25
    move-exception v1

    monitor-exit v0
    :try_end_27
    .catchall {:try_start_3 .. :try_end_27} :catchall_25

    throw v1
.end method

.method public static isConsentShouldPrompt()Z
    .registers 7

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_13

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->h()Z

    move-result v1

    monitor-exit v0

    return v1

    :cond_13
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "isConsentShou"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const-string v5, "Invalid Configuration or Parameter"

    const/4 v6, 0x0

    aput-object v5, v4, v6

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    monitor-exit v0

    return v6

    :catchall_25
    move-exception v1

    monitor-exit v0
    :try_end_27
    .catchall {:try_start_3 .. :try_end_27} :catchall_25

    throw v1
.end method

.method public static isSessionActive()Z
    .registers 7
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_13

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->l()Z

    move-result v1

    monitor-exit v0

    return v1

    :cond_13
    const/4 v1, 0x2

    const-string v2, "TRA"

    const-string v3, "isSessionActi"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const-string v5, "Invalid Configuration or Parameter"

    const/4 v6, 0x0

    aput-object v5, v4, v6

    invoke-static {v1, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    monitor-exit v0

    return v6

    :catchall_25
    move-exception v1

    monitor-exit v0
    :try_end_27
    .catchall {:try_start_3 .. :try_end_27} :catchall_25

    throw v1
.end method

.method public static isSleep()Z
    .registers 7
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const/4 v2, 0x0

    const/4 v3, 0x1

    if-eqz v1, :cond_18

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->b()I

    move-result v1

    if-ne v1, v3, :cond_16

    const/4 v2, 0x1

    :cond_16
    monitor-exit v0

    return v2

    :cond_18
    const/4 v1, 0x2

    const-string v4, "TRA"

    const-string v5, "isSleep"

    new-array v3, v3, [Ljava/lang/Object;

    const-string v6, "Invalid Configuration or Parameter"

    aput-object v6, v3, v2

    invoke-static {v1, v4, v5, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    monitor-exit v0

    return v2

    :catchall_28
    move-exception v1

    monitor-exit v0
    :try_end_2a
    .catchall {:try_start_3 .. :try_end_2a} :catchall_28

    throw v1
.end method

.method public static removePushToken(Ljava/lang/String;)V
    .registers 9
    .param p0    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "removePushTok"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "removePushToken"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_29

    if-eqz p0, :cond_29

    invoke-virtual {p0}, Ljava/lang/String;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_29

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1, p0, v7}, Lcom/kochava/base/a;->a(Ljava/lang/String;Z)V

    goto :goto_37

    :cond_29
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "removePushTok"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_37
    monitor-exit v0

    return-void

    :catchall_39
    move-exception p0

    monitor-exit v0
    :try_end_3b
    .catchall {:try_start_4 .. :try_end_3b} :catchall_39

    throw p0
.end method

.method public static sendEvent(Lcom/kochava/base/Tracker$Event;)V
    .registers 10
    .param p0    # Lcom/kochava/base/Tracker$Event;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/annotation/SuppressLint;
        value = {
            "CheckResult"
        }
    .end annotation

    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "sendEvent"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "sendEvent(Event)"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_73

    if-eqz p0, :cond_73

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->b:Ljava/lang/String;

    invoke-virtual {v1}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/String;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_73

    iget-boolean v1, p0, Lcom/kochava/base/Tracker$Event;->d:Z

    if-eqz v1, :cond_5d

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v1

    iget-wide v3, p0, Lcom/kochava/base/Tracker$Event;->c:J
    :try_end_31
    .catchall {:try_start_4 .. :try_end_31} :catchall_83

    const/4 v5, 0x0

    sub-long v3, v1, v3

    long-to-double v3, v3

    const-wide/high16 v5, 0x4059000000000000L    # 100.0

    invoke-static {v3, v4}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v3, v5

    :try_start_3b
    invoke-static {v3, v4}, Ljava/lang/Math;->round(D)J

    move-result-wide v3
    :try_end_3f
    .catchall {:try_start_3b .. :try_end_3f} :catchall_83

    long-to-double v3, v3

    const-wide/high16 v5, 0x4024000000000000L    # 10.0

    invoke-static {v3, v4}, Ljava/lang/Double;->isNaN(D)Z

    div-double/2addr v3, v5

    :try_start_46
    new-instance v5, Ljava/util/Date;

    iget-wide v6, p0, Lcom/kochava/base/Tracker$Event;->c:J

    invoke-direct {v5, v6, v7}, Ljava/util/Date;-><init>(J)V

    invoke-virtual {p0, v5}, Lcom/kochava/base/Tracker$Event;->setStartDate(Ljava/util/Date;)Lcom/kochava/base/Tracker$Event;

    move-result-object v5

    new-instance v6, Ljava/util/Date;

    invoke-direct {v6, v1, v2}, Ljava/util/Date;-><init>(J)V

    invoke-virtual {v5, v6}, Lcom/kochava/base/Tracker$Event;->setEndDate(Ljava/util/Date;)Lcom/kochava/base/Tracker$Event;

    move-result-object v1

    invoke-virtual {v1, v3, v4}, Lcom/kochava/base/Tracker$Event;->setDuration(D)Lcom/kochava/base/Tracker$Event;

    :cond_5d
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v2, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const/4 v3, 0x6

    iget-object v4, p0, Lcom/kochava/base/Tracker$Event;->b:Ljava/lang/String;

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v1}, Lcom/kochava/base/d;->a(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v5

    iget-object v6, p0, Lcom/kochava/base/Tracker$Event;->e:Ljava/lang/String;

    iget-object v7, p0, Lcom/kochava/base/Tracker$Event;->f:Ljava/lang/String;

    const/4 v8, 0x0

    invoke-virtual/range {v2 .. v8}, Lcom/kochava/base/a;->a(ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_81

    :cond_73
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "sendEvent"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_81
    monitor-exit v0

    return-void

    :catchall_83
    move-exception p0

    monitor-exit v0
    :try_end_85
    .catchall {:try_start_46 .. :try_end_85} :catchall_83

    throw p0
.end method

.method public static sendEvent(Ljava/lang/String;Ljava/lang/String;)V
    .registers 11
    .param p0    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "sendEvent"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "sendEvent(String,String)"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_35

    if-eqz p0, :cond_35

    if-eqz p1, :cond_35

    invoke-virtual {p0}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/String;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_35

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v2, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const/4 v3, 0x6

    const/4 v6, 0x0

    const/4 v7, 0x0

    const/4 v8, 0x0

    move-object v4, p0

    move-object v5, p1

    invoke-virtual/range {v2 .. v8}, Lcom/kochava/base/a;->a(ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_43

    :cond_35
    const/4 p0, 0x2

    const-string p1, "TRA"

    const-string v1, "sendEvent"

    new-array v2, v4, [Ljava/lang/Object;

    const-string v3, "Invalid Configuration or Parameter"

    aput-object v3, v2, v7

    invoke-static {p0, p1, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_43
    monitor-exit v0

    return-void

    :catchall_45
    move-exception p0

    monitor-exit v0
    :try_end_47
    .catchall {:try_start_4 .. :try_end_47} :catchall_45

    throw p0
.end method

.method public static sendEventDeepLink(Ljava/lang/String;)V
    .registers 10
    .param p0    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "sendEventDeep"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "sendEventDeepLink"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_34

    if-eqz p0, :cond_34

    invoke-virtual {p0}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/String;->isEmpty()Z

    move-result v1

    if-nez v1, :cond_34

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v2, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    const/16 v3, 0x8

    const/4 v4, 0x0

    const/4 v5, 0x0

    const/4 v6, 0x0

    const/4 v7, 0x0

    move-object v8, p0

    invoke-virtual/range {v2 .. v8}, Lcom/kochava/base/a;->a(ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_42

    :cond_34
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "sendEventDeep"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_42
    monitor-exit v0

    return-void

    :catchall_44
    move-exception p0

    monitor-exit v0
    :try_end_46
    .catchall {:try_start_4 .. :try_end_46} :catchall_44

    throw p0
.end method

.method public static setAppLimitAdTracking(Z)V
    .registers 9
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "setAppLimitAd"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "setAppLimitAdTracking"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_21

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1, p0}, Lcom/kochava/base/a;->a(Z)V

    goto :goto_2f

    :cond_21
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "setAppLimitAd"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_2f
    monitor-exit v0

    return-void

    :catchall_31
    move-exception p0

    monitor-exit v0
    :try_end_33
    .catchall {:try_start_4 .. :try_end_33} :catchall_31

    throw p0
.end method

.method public static setConsentGranted(Z)V
    .registers 9

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "setConsentGra"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "setConsentGranted"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_21

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1, p0}, Lcom/kochava/base/a;->b(Z)V

    goto :goto_2f

    :cond_21
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "setConsentGra"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_2f
    monitor-exit v0

    return-void

    :catchall_31
    move-exception p0

    monitor-exit v0
    :try_end_33
    .catchall {:try_start_4 .. :try_end_33} :catchall_31

    throw p0
.end method

.method public static setDeepLinkListener(Landroid/net/Uri;ILcom/kochava/base/DeepLinkListener;)V
    .registers 11
    .param p0    # Landroid/net/Uri;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p1    # I
        .annotation build Landroid/support/annotation/Size;
            max = 0x2710L
            min = 0xfaL
        .end annotation
    .end param
    .param p2    # Lcom/kochava/base/DeepLinkListener;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "setDeepLinkLi"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "setDeepLinkListener"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_23

    if-eqz p2, :cond_23

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1, p0, p1, p2}, Lcom/kochava/base/a;->a(Landroid/net/Uri;ILcom/kochava/base/DeepLinkListener;)V

    goto :goto_31

    :cond_23
    const/4 p0, 0x2

    const-string p1, "TRA"

    const-string p2, "setDeepLinkLi"

    new-array v1, v4, [Ljava/lang/Object;

    const-string v2, "Invalid Configuration or Parameter"

    aput-object v2, v1, v7

    invoke-static {p0, p1, p2, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_31
    monitor-exit v0

    return-void

    :catchall_33
    move-exception p0

    monitor-exit v0
    :try_end_35
    .catchall {:try_start_4 .. :try_end_35} :catchall_33

    throw p0
.end method

.method public static setDeepLinkListener(Landroid/net/Uri;Lcom/kochava/base/DeepLinkListener;)V
    .registers 3
    .param p0    # Landroid/net/Uri;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p1    # Lcom/kochava/base/DeepLinkListener;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const/16 v0, 0xfa0

    invoke-static {p0, v0, p1}, Lcom/kochava/base/Tracker;->setDeepLinkListener(Landroid/net/Uri;ILcom/kochava/base/DeepLinkListener;)V

    return-void
.end method

.method public static setIdentityLink(Lcom/kochava/base/Tracker$IdentityLink;)V
    .registers 9
    .param p0    # Lcom/kochava/base/Tracker$IdentityLink;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "setIdentityLi"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "setIdentityLink"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_2b

    if-eqz p0, :cond_2b

    iget-object v1, p0, Lcom/kochava/base/Tracker$IdentityLink;->a:Lorg/json/JSONObject;

    invoke-virtual {v1}, Lorg/json/JSONObject;->length()I

    move-result v1

    if-lez v1, :cond_2b

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1, p0}, Lcom/kochava/base/a;->a(Lcom/kochava/base/Tracker$IdentityLink;)V

    goto :goto_39

    :cond_2b
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "setIdentityLi"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_39
    monitor-exit v0

    return-void

    :catchall_3b
    move-exception p0

    monitor-exit v0
    :try_end_3d
    .catchall {:try_start_4 .. :try_end_3d} :catchall_3b

    throw p0
.end method

.method static setLogListener(Lcom/kochava/base/LogListener;I)V
    .registers 4
    .param p0    # Lcom/kochava/base/LogListener;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    :try_start_3
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput-object p0, v1, Lcom/kochava/base/Tracker;->e:Lcom/kochava/base/LogListener;

    if-lez p1, :cond_10

    const/4 p0, 0x5

    if-gt p1, p0, :cond_10

    sget-object p0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput p1, p0, Lcom/kochava/base/Tracker;->f:I

    :cond_10
    monitor-exit v0

    return-void

    :catchall_12
    move-exception p0

    monitor-exit v0
    :try_end_14
    .catchall {:try_start_3 .. :try_end_14} :catchall_12

    throw p0
.end method

.method public static setSleep(Z)V
    .registers 9
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x3

    :try_start_4
    const-string v2, "TRA"

    const-string v3, "setSleep"

    const/4 v4, 0x1

    new-array v5, v4, [Ljava/lang/Object;

    const-string v6, "setSleep"

    const/4 v7, 0x0

    aput-object v6, v5, v7

    invoke-static {v1, v2, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_21

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1, p0}, Lcom/kochava/base/a;->a(I)V

    goto :goto_2f

    :cond_21
    const/4 p0, 0x2

    const-string v1, "TRA"

    const-string v2, "setSleep"

    new-array v3, v4, [Ljava/lang/Object;

    const-string v4, "Invalid Configuration or Parameter"

    aput-object v4, v3, v7

    invoke-static {p0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_2f
    monitor-exit v0

    return-void

    :catchall_31
    move-exception p0

    monitor-exit v0
    :try_end_33
    .catchall {:try_start_4 .. :try_end_33} :catchall_31

    throw p0
.end method

.method static unConfigure()V
    .registers 8
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    sget-object v0, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    monitor-enter v0

    const/4 v1, 0x2

    const/4 v2, 0x0

    const/4 v3, 0x1

    :try_start_6
    const-string v4, "TRA"

    const-string v5, "unConfigure"

    new-array v6, v3, [Ljava/lang/Object;

    const-string v7, "UnConfigure Tracker"

    aput-object v7, v6, v2

    invoke-static {v1, v4, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    const/4 v4, 0x3

    iput v4, v1, Lcom/kochava/base/Tracker;->d:I

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    const/4 v4, 0x0

    iput-object v4, v1, Lcom/kochava/base/Tracker;->b:Ljava/lang/String;

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput-object v4, v1, Lcom/kochava/base/Tracker;->c:Ljava/lang/String;

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput-object v4, v1, Lcom/kochava/base/Tracker;->e:Lcom/kochava/base/LogListener;

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput v2, v1, Lcom/kochava/base/Tracker;->f:I

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    if-eqz v1, :cond_36

    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iget-object v1, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;

    invoke-virtual {v1}, Lcom/kochava/base/a;->a()V

    :cond_36
    sget-object v1, Lcom/kochava/base/Tracker;->a:Lcom/kochava/base/Tracker;

    iput-object v4, v1, Lcom/kochava/base/Tracker;->g:Lcom/kochava/base/a;
    :try_end_3a
    .catch Ljava/lang/Throwable; {:try_start_6 .. :try_end_3a} :catch_3b
    .catchall {:try_start_6 .. :try_end_3a} :catchall_4b

    goto :goto_47

    :catch_3b
    move-exception v1

    :try_start_3c
    const-string v4, "TRA"

    const-string v5, "unConfigure"

    new-array v6, v3, [Ljava/lang/Object;

    aput-object v1, v6, v2

    invoke-static {v3, v4, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_47
    monitor-exit v0

    return-void

    :goto_49
    monitor-exit v0
    :try_end_4a
    .catchall {:try_start_3c .. :try_end_4a} :catchall_4b

    throw v1

    :catchall_4b
    move-exception v1

    goto :goto_49
.end method

###### Class com.kochava.base.Tracker.Configuration (com.kochava.base.Tracker$Configuration)
.class public Lcom/kochava/base/Tracker$Configuration;
.super Ljava/lang/Object;


# annotations
.annotation build Landroid/support/annotation/AnyThread;
.end annotation

.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/Tracker;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Configuration"
.end annotation


# instance fields
.field private final a:Landroid/content/Context;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private b:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private c:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private d:Ljava/lang/Integer;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private e:Lcom/kochava/base/AttributionListener;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private f:Lcom/kochava/base/AttributionUpdateListener;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private g:Lcom/kochava/base/ConsentStatusChangeListener;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private h:Z

.field private i:Ljava/lang/Boolean;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private j:Lcom/kochava/base/Tracker$IdentityLink;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private k:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field final sdkVersionDeclaration:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Keep;
    .end annotation
.end field


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 4
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const-string v0, "!SDK-VERSION-STRING!:com.kochava:tracker:release:3.4.0"

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->sdkVersionDeclaration:Ljava/lang/String;

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->b:Ljava/lang/String;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->c:Ljava/lang/String;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->d:Ljava/lang/Integer;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->e:Lcom/kochava/base/AttributionListener;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->f:Lcom/kochava/base/AttributionUpdateListener;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->g:Lcom/kochava/base/ConsentStatusChangeListener;

    const/4 v1, 0x0

    iput-boolean v1, p0, Lcom/kochava/base/Tracker$Configuration;->h:Z

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->i:Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->j:Lcom/kochava/base/Tracker$IdentityLink;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->a:Landroid/content/Context;

    return-void
.end method

.method static synthetic a(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/Integer;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->d:Ljava/lang/Integer;

    return-object p0
.end method

.method static synthetic b(Lcom/kochava/base/Tracker$Configuration;)Landroid/content/Context;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->a:Landroid/content/Context;

    return-object p0
.end method

.method static synthetic c(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->b:Ljava/lang/String;

    return-object p0
.end method

.method static synthetic d(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/String;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->c:Ljava/lang/String;

    return-object p0
.end method

.method static synthetic e(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/AttributionListener;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->e:Lcom/kochava/base/AttributionListener;

    return-object p0
.end method

.method static synthetic f(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/AttributionUpdateListener;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->f:Lcom/kochava/base/AttributionUpdateListener;

    return-object p0
.end method

.method static synthetic g(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/ConsentStatusChangeListener;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->g:Lcom/kochava/base/ConsentStatusChangeListener;

    return-object p0
.end method

.method static synthetic h(Lcom/kochava/base/Tracker$Configuration;)Lorg/json/JSONObject;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    return-object p0
.end method

.method static synthetic i(Lcom/kochava/base/Tracker$Configuration;)Z
    .registers 1

    iget-boolean p0, p0, Lcom/kochava/base/Tracker$Configuration;->h:Z

    return p0
.end method

.method static synthetic j(Lcom/kochava/base/Tracker$Configuration;)Ljava/lang/Boolean;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->i:Ljava/lang/Boolean;

    return-object p0
.end method

.method static synthetic k(Lcom/kochava/base/Tracker$Configuration;)Lcom/kochava/base/Tracker$IdentityLink;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/Tracker$Configuration;->j:Lcom/kochava/base/Tracker$IdentityLink;

    return-object p0
.end method


# virtual methods
.method public final addCustom(Ljava/lang/String;Ljava/lang/String;)Lcom/kochava/base/Tracker$Configuration;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    if-nez v0, :cond_b

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    :cond_b
    iget-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    invoke-static {p1, p2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final addCustom(Lorg/json/JSONObject;)Lcom/kochava/base/Tracker$Configuration;
    .registers 3
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    if-eqz p1, :cond_18

    invoke-virtual {p1}, Lorg/json/JSONObject;->length()I

    move-result v0

    if-lez v0, :cond_18

    iget-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    if-nez v0, :cond_13

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    :cond_13
    iget-object v0, p0, Lcom/kochava/base/Tracker$Configuration;->k:Lorg/json/JSONObject;

    invoke-static {v0, p1}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    :cond_18
    return-object p0
.end method

.method public final setAppGuid(Ljava/lang/String;)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->b:Ljava/lang/String;

    return-object p0
.end method

.method public final setAppLimitAdTracking(Z)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    invoke-static {p1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p1

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->i:Ljava/lang/Boolean;

    return-object p0
.end method

.method public final setAttributionListener(Lcom/kochava/base/AttributionListener;)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .param p1    # Lcom/kochava/base/AttributionListener;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation runtime Ljava/lang/Deprecated;
    .end annotation

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->e:Lcom/kochava/base/AttributionListener;

    return-object p0
.end method

.method public final setAttributionUpdateListener(Lcom/kochava/base/AttributionUpdateListener;)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .param p1    # Lcom/kochava/base/AttributionUpdateListener;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->f:Lcom/kochava/base/AttributionUpdateListener;

    return-object p0
.end method

.method public final setConsentStatusChangeListener(Lcom/kochava/base/ConsentStatusChangeListener;)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .param p1    # Lcom/kochava/base/ConsentStatusChangeListener;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->g:Lcom/kochava/base/ConsentStatusChangeListener;

    return-object p0
.end method

.method public final setIdentityLink(Lcom/kochava/base/Tracker$IdentityLink;)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .param p1    # Lcom/kochava/base/Tracker$IdentityLink;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->j:Lcom/kochava/base/Tracker$IdentityLink;

    return-object p0
.end method

.method public final setIntelligentConsentManagement(Z)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iput-boolean p1, p0, Lcom/kochava/base/Tracker$Configuration;->h:Z

    return-object p0
.end method

.method public final setLogLevel(I)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->d:Ljava/lang/Integer;

    return-object p0
.end method

.method public final setPartnerName(Ljava/lang/String;)Lcom/kochava/base/Tracker$Configuration;
    .registers 2
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iput-object p1, p0, Lcom/kochava/base/Tracker$Configuration;->c:Ljava/lang/String;

    return-object p0
.end method

###### Class com.kochava.base.Tracker.ConsentPartner (com.kochava.base.Tracker$ConsentPartner)
.class public Lcom/kochava/base/Tracker$ConsentPartner;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/os/Parcelable;


# annotations
.annotation build Landroid/support/annotation/AnyThread;
.end annotation

.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/Tracker;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "ConsentPartner"
.end annotation


# static fields
.field public static final CREATOR:Landroid/os/Parcelable$Creator;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator<",
            "Lcom/kochava/base/Tracker$ConsentPartner;",
            ">;"
        }
    .end annotation
.end field

.field public static KEY_DESCRIPTION:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field public static KEY_GRANTED:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field public static KEY_NAME:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field public static KEY_PARTNERS:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field public static KEY_RESPONSE_TIME:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# instance fields
.field public final description:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field public final granted:Z

.field public final name:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field public final responseTime:J


# direct methods
.method static constructor <clinit>()V
    .registers 1

    new-instance v0, Lcom/kochava/base/Tracker$ConsentPartner$1;

    invoke-direct {v0}, Lcom/kochava/base/Tracker$ConsentPartner$1;-><init>()V

    sput-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->CREATOR:Landroid/os/Parcelable$Creator;

    const-string v0, "name"

    sput-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_NAME:Ljava/lang/String;

    const-string v0, "description"

    sput-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_DESCRIPTION:Ljava/lang/String;

    const-string v0, "granted"

    sput-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_GRANTED:Ljava/lang/String;

    const-string v0, "response_time"

    sput-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_RESPONSE_TIME:Ljava/lang/String;

    const-string v0, "partners"

    sput-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_PARTNERS:Ljava/lang/String;

    return-void
.end method

.method protected constructor <init>(Landroid/os/Parcel;)V
    .registers 4
    .param p1    # Landroid/os/Parcel;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->name:Ljava/lang/String;

    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->description:Ljava/lang/String;

    invoke-virtual {p1}, Landroid/os/Parcel;->readByte()B

    move-result v0

    if-eqz v0, :cond_17

    const/4 v0, 0x1

    goto :goto_18

    :cond_17
    const/4 v0, 0x0

    :goto_18
    iput-boolean v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->granted:Z

    invoke-virtual {p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->responseTime:J

    return-void
.end method

.method constructor <init>(Lorg/json/JSONObject;)V
    .registers 5
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    sget-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_NAME:Ljava/lang/String;

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const-string v1, ""

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->name:Ljava/lang/String;

    sget-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_DESCRIPTION:Ljava/lang/String;

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const-string v1, ""

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->description:Ljava/lang/String;

    sget-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_RESPONSE_TIME:Ljava/lang/String;

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const-wide/16 v1, 0x0

    invoke-static {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;J)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->responseTime:J

    sget-object v0, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_GRANTED:Ljava/lang/String;

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    const/4 v0, 0x0

    invoke-static {p1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result p1

    iput-boolean p1, p0, Lcom/kochava/base/Tracker$ConsentPartner;->granted:Z

    return-void
.end method


# virtual methods
.method public describeContents()I
    .registers 2

    const/4 v0, 0x0

    return v0
.end method

.method public writeToParcel(Landroid/os/Parcel;I)V
    .registers 5
    .param p1    # Landroid/os/Parcel;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    iget-object p2, p0, Lcom/kochava/base/Tracker$ConsentPartner;->name:Ljava/lang/String;

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    iget-object p2, p0, Lcom/kochava/base/Tracker$ConsentPartner;->description:Ljava/lang/String;

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    iget-boolean p2, p0, Lcom/kochava/base/Tracker$ConsentPartner;->granted:Z

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeByte(B)V

    iget-wide v0, p0, Lcom/kochava/base/Tracker$ConsentPartner;->responseTime:J

    invoke-virtual {p1, v0, v1}, Landroid/os/Parcel;->writeLong(J)V

    return-void
.end method

###### Class com.kochava.base.Tracker.ConsentPartner.AnonymousClass1 (com.kochava.base.Tracker$ConsentPartner$1)
.class final Lcom/kochava/base/Tracker$ConsentPartner$1;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/os/Parcelable$Creator;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/Tracker$ConsentPartner;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Landroid/os/Parcelable$Creator<",
        "Lcom/kochava/base/Tracker$ConsentPartner;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public a(Landroid/os/Parcel;)Lcom/kochava/base/Tracker$ConsentPartner;
    .registers 3

    new-instance v0, Lcom/kochava/base/Tracker$ConsentPartner;

    invoke-direct {v0, p1}, Lcom/kochava/base/Tracker$ConsentPartner;-><init>(Landroid/os/Parcel;)V

    return-object v0
.end method

.method public a(I)[Lcom/kochava/base/Tracker$ConsentPartner;
    .registers 2

    new-array p1, p1, [Lcom/kochava/base/Tracker$ConsentPartner;

    return-object p1
.end method

.method public synthetic createFromParcel(Landroid/os/Parcel;)Ljava/lang/Object;
    .registers 2

    invoke-virtual {p0, p1}, Lcom/kochava/base/Tracker$ConsentPartner$1;->a(Landroid/os/Parcel;)Lcom/kochava/base/Tracker$ConsentPartner;

    move-result-object p1

    return-object p1
.end method

.method public synthetic newArray(I)[Ljava/lang/Object;
    .registers 2

    invoke-virtual {p0, p1}, Lcom/kochava/base/Tracker$ConsentPartner$1;->a(I)[Lcom/kochava/base/Tracker$ConsentPartner;

    move-result-object p1

    return-object p1
.end method

###### Class com.kochava.base.Tracker.Event (com.kochava.base.Tracker$Event)
.class public Lcom/kochava/base/Tracker$Event;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/os/Parcelable;


# annotations
.annotation build Landroid/support/annotation/AnyThread;
.end annotation

.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/Tracker;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Event"
.end annotation


# static fields
.field public static final CREATOR:Landroid/os/Parcelable$Creator;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Landroid/os/Parcelable$Creator<",
            "Lcom/kochava/base/Tracker$Event;",
            ">;"
        }
    .end annotation
.end field


# instance fields
.field final a:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final b:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field c:J

.field d:Z

.field e:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field f:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method static constructor <clinit>()V
    .registers 1

    new-instance v0, Lcom/kochava/base/Tracker$Event$1;

    invoke-direct {v0}, Lcom/kochava/base/Tracker$Event$1;-><init>()V

    sput-object v0, Lcom/kochava/base/Tracker$Event;->CREATOR:Landroid/os/Parcelable$Creator;

    return-void
.end method

.method public constructor <init>(I)V
    .registers 4

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lcom/kochava/base/Tracker$Event;->c:J

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/kochava/base/Tracker$Event;->d:Z

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->e:Ljava/lang/String;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->f:Ljava/lang/String;

    packed-switch p1, :pswitch_data_52

    const-string p1, ""

    :goto_1b
    iput-object p1, p0, Lcom/kochava/base/Tracker$Event;->b:Ljava/lang/String;

    goto :goto_4b

    :pswitch_1e
    const-string p1, "Consent Granted"

    goto :goto_1b

    :pswitch_21
    const-string p1, "Push Opened"

    goto :goto_1b

    :pswitch_24
    const-string p1, "Push Received"

    goto :goto_1b

    :pswitch_27
    const-string p1, "Ad View"

    goto :goto_1b

    :pswitch_2a
    const-string p1, "View"

    goto :goto_1b

    :pswitch_2d
    const-string p1, "Tutorial Complete"

    goto :goto_1b

    :pswitch_30
    const-string p1, "Search"

    goto :goto_1b

    :pswitch_33
    const-string p1, "Registration Complete"

    goto :goto_1b

    :pswitch_36
    const-string p1, "Rating"

    goto :goto_1b

    :pswitch_39
    const-string p1, "Purchase"

    goto :goto_1b

    :pswitch_3c
    const-string p1, "Level Complete"

    goto :goto_1b

    :pswitch_3f
    const-string p1, "Checkout Start"

    goto :goto_1b

    :pswitch_42
    const-string p1, "Add to Wish List"

    goto :goto_1b

    :pswitch_45
    const-string p1, "Add to Cart"

    goto :goto_1b

    :pswitch_48
    const-string p1, "Achievement"

    goto :goto_1b

    :goto_4b
    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/kochava/base/Tracker$Event;->c:J

    return-void

    :pswitch_data_52
    .packed-switch 0x1
        :pswitch_48
        :pswitch_45
        :pswitch_42
        :pswitch_3f
        :pswitch_3c
        :pswitch_39
        :pswitch_36
        :pswitch_33
        :pswitch_30
        :pswitch_2d
        :pswitch_2a
        :pswitch_27
        :pswitch_24
        :pswitch_21
        :pswitch_1e
    .end packed-switch
.end method

.method protected constructor <init>(Landroid/os/Parcel;)V
    .registers 10
    .param p1    # Landroid/os/Parcel;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lcom/kochava/base/Tracker$Event;->c:J

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/kochava/base/Tracker$Event;->d:Z

    const/4 v1, 0x0

    iput-object v1, p0, Lcom/kochava/base/Tracker$Event;->e:Ljava/lang/String;

    iput-object v1, p0, Lcom/kochava/base/Tracker$Event;->f:Ljava/lang/String;

    const/4 v2, 0x1

    :try_start_17
    new-instance v3, Lorg/json/JSONObject;

    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v4

    invoke-direct {v3, v4}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V
    :try_end_20
    .catch Lorg/json/JSONException; {:try_start_17 .. :try_end_20} :catch_22

    move-object v1, v3

    goto :goto_2f

    :catch_22
    move-exception v3

    const/4 v4, 0x2

    const-string v5, "EVT"

    const-string v6, "Event"

    new-array v7, v2, [Ljava/lang/Object;

    aput-object v3, v7, v0

    invoke-static {v4, v5, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_2f
    if-eqz v1, :cond_36

    iget-object v3, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v3, v1}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    :cond_36
    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v1

    iput-object v1, p0, Lcom/kochava/base/Tracker$Event;->b:Ljava/lang/String;

    invoke-virtual {p1}, Landroid/os/Parcel;->readLong()J

    move-result-wide v3

    iput-wide v3, p0, Lcom/kochava/base/Tracker$Event;->c:J

    invoke-virtual {p1}, Landroid/os/Parcel;->readByte()B

    move-result v1

    if-eqz v1, :cond_49

    const/4 v0, 0x1

    :cond_49
    iput-boolean v0, p0, Lcom/kochava/base/Tracker$Event;->d:Z

    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->e:Ljava/lang/String;

    invoke-virtual {p1}, Landroid/os/Parcel;->readString()Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/kochava/base/Tracker$Event;->f:Ljava/lang/String;

    return-void
.end method

.method public constructor <init>(Ljava/lang/String;)V
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    const-wide/16 v0, -0x1

    iput-wide v0, p0, Lcom/kochava/base/Tracker$Event;->c:J

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/kochava/base/Tracker$Event;->d:Z

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->e:Ljava/lang/String;

    iput-object v0, p0, Lcom/kochava/base/Tracker$Event;->f:Ljava/lang/String;

    if-eqz p1, :cond_19

    goto :goto_1b

    :cond_19
    const-string p1, ""

    :goto_1b
    iput-object p1, p0, Lcom/kochava/base/Tracker$Event;->b:Ljava/lang/String;

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v0

    iput-wide v0, p0, Lcom/kochava/base/Tracker$Event;->c:J

    return-void
.end method


# virtual methods
.method public final addCustom(Ljava/lang/String;D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    invoke-static {p2, p3}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p2

    iget-object p3, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {p1, p2, p3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final addCustom(Ljava/lang/String;J)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    invoke-static {p2, p3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object p2

    iget-object p3, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {p1, p2, p3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final addCustom(Ljava/lang/String;Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {p1, p2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final addCustom(Ljava/lang/String;Ljava/util/Date;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p2    # Ljava/util/Date;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {p1, p2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final addCustom(Ljava/lang/String;Z)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    invoke-static {p2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p2

    iget-object v0, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {p1, p2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final addCustom(Lorg/json/JSONObject;)Lcom/kochava/base/Tracker$Event;
    .registers 7
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const/4 v0, 0x1

    if-eqz p1, :cond_10

    invoke-virtual {p1}, Lorg/json/JSONObject;->length()I

    move-result v1

    if-ge v1, v0, :cond_a

    goto :goto_10

    :cond_a
    iget-object v0, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    return-object p0

    :cond_10
    :goto_10
    const/4 p1, 0x2

    const-string v1, "EVT"

    const-string v2, "addCustom"

    new-array v0, v0, [Ljava/lang/Object;

    const/4 v3, 0x0

    const-string v4, "Invalid keyValue object"

    aput-object v4, v0, v3

    invoke-static {p1, v1, v2, v0}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-object p0
.end method

.method public final describeContents()I
    .registers 2
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    const/4 v0, 0x0

    return v0
.end method

.method final enableDurationTracking()Lcom/kochava/base/Tracker$Event;
    .registers 2
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/kochava/base/Tracker$Event;->d:Z

    return-object p0
.end method

.method public final setAction(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "action"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdCampaignId(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_campaign_id"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdCampaignName(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_campaign_name"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdDeviceType(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "device_type"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdGroupId(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_group_id"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdGroupName(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_group_name"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdMediationName(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_mediation_name"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdNetworkName(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_network_name"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdPlacement(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "placement"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdSize(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_size"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setAdType(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "ad_type"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setBackground(Z)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "background"

    invoke-static {p1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p1

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setCheckoutAsGuest(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "checkout_as_guest"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setCompleted(Z)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "completed"

    invoke-static {p1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p1

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setContentId(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "content_id"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setContentType(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "content_type"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setCurrency(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "currency"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setDate(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "date"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setDate(Ljava/util/Date;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/util/Date;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "date"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setDescription(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "description"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setDestination(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "destination"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setDuration(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "duration"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setEndDate(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "end_date"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setEndDate(Ljava/util/Date;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/util/Date;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "end_date"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setGooglePlayReceipt(Ljava/lang/String;Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 7
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    if-eqz p1, :cond_1d

    if-eqz p2, :cond_1d

    invoke-virtual {p1}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/String;->isEmpty()Z

    move-result v0

    if-nez v0, :cond_1d

    invoke-virtual {p2}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/String;->isEmpty()Z

    move-result v0

    if-nez v0, :cond_1d

    iput-object p1, p0, Lcom/kochava/base/Tracker$Event;->e:Ljava/lang/String;

    iput-object p2, p0, Lcom/kochava/base/Tracker$Event;->f:Ljava/lang/String;

    goto :goto_2d

    :cond_1d
    const/4 p1, 0x2

    const-string p2, "EVT"

    const-string v0, "setGooglePlay"

    const/4 v1, 0x1

    new-array v1, v1, [Ljava/lang/Object;

    const/4 v2, 0x0

    const-string v3, "Invalid Input"

    aput-object v3, v1, v2

    invoke-static {p1, p2, v0, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_2d
    return-object p0
.end method

.method public final setItemAddedFrom(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "item_added_from"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setLevel(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "level"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setMaxRatingValue(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "max_rating_value"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setName(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "name"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setOrderId(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "order_id"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setOrigin(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "origin"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setPayload(Landroid/os/Bundle;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "payload"

    invoke-static {p1}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object p1

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setPayload(Lorg/json/JSONObject;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "payload"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setPrice(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "price"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setQuantity(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "quantity"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setRatingValue(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "rating_value"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setReceiptId(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "receipt_id"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setReferralFrom(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "referral_from"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setRegistrationMethod(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "registration_method"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setResults(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "results"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setScore(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "score"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setSearchTerm(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "search_term"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setSpatialX(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "spatial_x"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setSpatialY(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "spatial_y"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setSpatialZ(D)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "spatial_z"

    invoke-static {p1, p2}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, p2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setStartDate(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "start_date"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setStartDate(Ljava/util/Date;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/util/Date;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "start_date"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setSuccess(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "success"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setUserId(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "user_id"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setUserName(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "user_name"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final setValidated(Ljava/lang/String;)Lcom/kochava/base/Tracker$Event;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    const-string v0, "validated"

    iget-object v1, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final writeToParcel(Landroid/os/Parcel;I)V
    .registers 5
    .param p1    # Landroid/os/Parcel;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->a:Lorg/json/JSONObject;

    invoke-static {p2}, Lcom/kochava/base/d;->a(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->b:Ljava/lang/String;

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    iget-wide v0, p0, Lcom/kochava/base/Tracker$Event;->c:J

    invoke-virtual {p1, v0, v1}, Landroid/os/Parcel;->writeLong(J)V

    iget-boolean p2, p0, Lcom/kochava/base/Tracker$Event;->d:Z

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeByte(B)V

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->e:Ljava/lang/String;

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    iget-object p2, p0, Lcom/kochava/base/Tracker$Event;->f:Ljava/lang/String;

    invoke-virtual {p1, p2}, Landroid/os/Parcel;->writeString(Ljava/lang/String;)V

    return-void
.end method

###### Class com.kochava.base.Tracker.Event.AnonymousClass1 (com.kochava.base.Tracker$Event$1)
.class final Lcom/kochava/base/Tracker$Event$1;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/os/Parcelable$Creator;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/Tracker$Event;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Landroid/os/Parcelable$Creator<",
        "Lcom/kochava/base/Tracker$Event;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final a(Landroid/os/Parcel;)Lcom/kochava/base/Tracker$Event;
    .registers 3
    .param p1    # Landroid/os/Parcel;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    new-instance v0, Lcom/kochava/base/Tracker$Event;

    invoke-direct {v0, p1}, Lcom/kochava/base/Tracker$Event;-><init>(Landroid/os/Parcel;)V

    return-object v0
.end method

.method public final a(I)[Lcom/kochava/base/Tracker$Event;
    .registers 2
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    new-array p1, p1, [Lcom/kochava/base/Tracker$Event;

    return-object p1
.end method

.method public synthetic createFromParcel(Landroid/os/Parcel;)Ljava/lang/Object;
    .registers 2
    .param p1    # Landroid/os/Parcel;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    invoke-virtual {p0, p1}, Lcom/kochava/base/Tracker$Event$1;->a(Landroid/os/Parcel;)Lcom/kochava/base/Tracker$Event;

    move-result-object p1

    return-object p1
.end method

.method public synthetic newArray(I)[Ljava/lang/Object;
    .registers 2
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    invoke-virtual {p0, p1}, Lcom/kochava/base/Tracker$Event$1;->a(I)[Lcom/kochava/base/Tracker$Event;

    move-result-object p1

    return-object p1
.end method

###### Class com.kochava.base.Tracker.IdentityLink (com.kochava.base.Tracker$IdentityLink)
.class public Lcom/kochava/base/Tracker$IdentityLink;
.super Ljava/lang/Object;


# annotations
.annotation build Landroid/support/annotation/AnyThread;
.end annotation

.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/Tracker;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "IdentityLink"
.end annotation


# instance fields
.field final a:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# direct methods
.method public constructor <init>()V
    .registers 2

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/Tracker$IdentityLink;->a:Lorg/json/JSONObject;

    return-void
.end method


# virtual methods
.method public final add(Ljava/lang/String;Ljava/lang/String;)Lcom/kochava/base/Tracker$IdentityLink;
    .registers 4
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/Tracker$IdentityLink;->a:Lorg/json/JSONObject;

    invoke-static {p1, p2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    return-object p0
.end method

.method public final add(Ljava/util/Map;)Lcom/kochava/base/Tracker$IdentityLink;
    .registers 7
    .param p1    # Ljava/util/Map;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation

        .annotation build Landroid/support/annotation/Size;
            min = 0x1L
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;)",
            "Lcom/kochava/base/Tracker$IdentityLink;"
        }
    .end annotation

    invoke-static {p1}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object p1

    const/4 v0, 0x1

    if-eqz p1, :cond_13

    invoke-virtual {p1}, Lorg/json/JSONObject;->length()I

    move-result v1

    if-lt v1, v0, :cond_13

    iget-object v0, p0, Lcom/kochava/base/Tracker$IdentityLink;->a:Lorg/json/JSONObject;

    invoke-static {v0, p1}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    goto :goto_22

    :cond_13
    const/4 p1, 0x2

    const-string v1, "IDL"

    const-string v2, "add"

    new-array v0, v0, [Ljava/lang/Object;

    const/4 v3, 0x0

    const-string v4, "Invalid Input"

    aput-object v4, v0, v3

    invoke-static {p1, v1, v2, v0}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_22
    return-object p0
.end method
