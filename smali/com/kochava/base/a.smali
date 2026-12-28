###### Class com.kochava.base.a (com.kochava.base.a)
.class final Lcom/kochava/base/a;
.super Ljava/lang/Object;

# interfaces
.implements Lcom/kochava/base/b;
.implements Lcom/kochava/base/f;
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/kochava/base/a$b;,
        Lcom/kochava/base/a$c;,
        Lcom/kochava/base/a$a;
    }
.end annotation


# instance fields
.field final a:Lcom/kochava/base/h;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field final b:Lcom/kochava/base/n;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field final c:Lcom/kochava/base/s;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field final d:Lcom/kochava/base/o;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field final e:Lcom/kochava/base/l;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field final f:Lcom/kochava/base/q;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field final g:Lcom/kochava/base/a$c;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation
.end field

.field private final h:Lcom/kochava/base/g;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private final i:Lcom/kochava/base/a$a;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private j:Lcom/kochava/base/e;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method constructor <init>(Landroid/content/Context;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/kochava/base/AttributionListener;Lcom/kochava/base/AttributionUpdateListener;Lcom/kochava/base/ConsentStatusChangeListener;Lorg/json/JSONObject;Lorg/json/JSONObject;Z)V
    .registers 26
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p4    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p5    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p6    # Lcom/kochava/base/AttributionListener;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p7    # Lcom/kochava/base/AttributionUpdateListener;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p8    # Lcom/kochava/base/ConsentStatusChangeListener;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p9    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p10    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    move-object v9, p0

    move-object/from16 v10, p2

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput-object v0, v9, Lcom/kochava/base/a;->j:Lcom/kochava/base/e;

    const-string v0, "CTR"

    const-string v1, "Controller"

    const/4 v2, 0x6

    new-array v2, v2, [Ljava/lang/Object;

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "version: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, v10}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v5, "extensionDate: "

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-object/from16 v5, p3

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const/4 v11, 0x1

    aput-object v3, v2, v11

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "appGuid: "

    invoke-virtual {v3, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-object/from16 v6, p4

    invoke-virtual {v3, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const/4 v7, 0x2

    aput-object v3, v2, v7

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v7, "partnerName: "

    invoke-virtual {v3, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-object/from16 v7, p5

    invoke-virtual {v3, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const/4 v8, 0x3

    aput-object v3, v2, v8

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "attributionListener: "

    invoke-virtual {v3, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    if-eqz p6, :cond_73

    const/4 v4, 0x1

    :cond_73
    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x4

    aput-object v3, v2, v4

    const/4 v3, 0x5

    new-instance v12, Ljava/lang/StringBuilder;

    invoke-direct {v12}, Ljava/lang/StringBuilder;-><init>()V

    const-string v13, "custom: "

    invoke-virtual {v12, v13}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    move-object/from16 v13, p10

    invoke-virtual {v12, v13}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v12}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v12

    aput-object v12, v2, v3

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v12, Lcom/kochava/base/a$a;

    move-object v0, v12

    move-object/from16 v1, p2

    move-object/from16 v2, p4

    move-object/from16 v3, p5

    move-object/from16 v4, p10

    move-object/from16 v5, p3

    invoke-direct/range {v0 .. v5}, Lcom/kochava/base/a$a;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lorg/json/JSONObject;Ljava/lang/String;)V

    iput-object v12, v9, Lcom/kochava/base/a;->i:Lcom/kochava/base/a$a;

    new-instance v12, Lcom/kochava/base/h;

    move-object v0, v12

    move-object v1, p1

    move-object v2, p0

    move-object v3, p0

    move-object/from16 v4, p9

    move-object/from16 v5, p6

    move-object/from16 v6, p7

    move-object/from16 v7, p8

    move/from16 v8, p11

    invoke-direct/range {v0 .. v8}, Lcom/kochava/base/h;-><init>(Landroid/content/Context;Ljava/lang/Runnable;Lcom/kochava/base/b;Lorg/json/JSONObject;Lcom/kochava/base/AttributionListener;Lcom/kochava/base/AttributionUpdateListener;Lcom/kochava/base/ConsentStatusChangeListener;Z)V

    iput-object v12, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    new-instance v0, Lcom/kochava/base/a$c;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-direct {v0, v1, p0}, Lcom/kochava/base/a$c;-><init>(Lcom/kochava/base/h;Lcom/kochava/base/b;)V

    iput-object v0, v9, Lcom/kochava/base/a;->g:Lcom/kochava/base/a$c;

    new-instance v0, Lcom/kochava/base/n;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-direct {v0, v1}, Lcom/kochava/base/n;-><init>(Lcom/kochava/base/h;)V

    iput-object v0, v9, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    new-instance v0, Lcom/kochava/base/s;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-direct {v0, v1}, Lcom/kochava/base/s;-><init>(Lcom/kochava/base/h;)V

    iput-object v0, v9, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    new-instance v0, Lcom/kochava/base/o;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-direct {v0, v1}, Lcom/kochava/base/o;-><init>(Lcom/kochava/base/h;)V

    iput-object v0, v9, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    new-instance v0, Lcom/kochava/base/l;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-direct {v0, v1}, Lcom/kochava/base/l;-><init>(Lcom/kochava/base/h;)V

    iput-object v0, v9, Lcom/kochava/base/a;->e:Lcom/kochava/base/l;

    new-instance v0, Lcom/kochava/base/q;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-direct {v0, v1}, Lcom/kochava/base/q;-><init>(Lcom/kochava/base/h;)V

    iput-object v0, v9, Lcom/kochava/base/a;->f:Lcom/kochava/base/q;

    iget-object v0, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "sdk_version"

    invoke-virtual {v0, v1, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, v9, Lcom/kochava/base/a;->i:Lcom/kochava/base/a$a;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-virtual {v0, v1}, Lcom/kochava/base/a$a;->a(Lcom/kochava/base/h;)V

    new-instance v0, Lcom/kochava/base/g;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->a:Landroid/content/Context;

    iget-object v2, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->j:Landroid/os/Handler;

    invoke-direct {v0, v1, v2, p0}, Lcom/kochava/base/g;-><init>(Landroid/content/Context;Landroid/os/Handler;Lcom/kochava/base/f;)V

    iput-object v0, v9, Lcom/kochava/base/a;->h:Lcom/kochava/base/g;

    iget-object v0, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    if-eqz v0, :cond_124

    invoke-virtual {p0}, Lcom/kochava/base/a;->d()Z

    move-result v0

    if-eqz v0, :cond_124

    invoke-virtual {p0}, Lcom/kochava/base/a;->e()Z

    move-result v0

    if-eqz v0, :cond_12b

    :cond_124
    iget-object v0, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v0, v11}, Lcom/kochava/base/d;->c(Z)V

    :cond_12b
    iget-object v0, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, v9, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->h:Ljava/lang/Runnable;

    const-wide/16 v2, 0x32

    invoke-virtual {v0, v1, v2, v3}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;J)V

    return-void
.end method


# virtual methods
.method final a(Ljava/lang/String;)Ljava/lang/String;
    .registers 3
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v0, p1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    const-string v0, ""

    invoke-static {p1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method final a()V
    .registers 3

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->j:Landroid/os/Handler;

    const/4 v1, 0x0

    if-eqz v0, :cond_13

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->j:Landroid/os/Handler;

    invoke-virtual {v0, v1}, Landroid/os/Handler;->removeCallbacksAndMessages(Ljava/lang/Object;)V

    :cond_13
    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    if-eqz v0, :cond_20

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    invoke-virtual {v0, v1}, Landroid/os/Handler;->removeCallbacksAndMessages(Ljava/lang/Object;)V

    :cond_20
    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->l:Landroid/os/HandlerThread;

    if-eqz v0, :cond_2d

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->l:Landroid/os/HandlerThread;

    invoke-virtual {v0}, Landroid/os/HandlerThread;->quit()Z

    :cond_2d
    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->m:Landroid/os/HandlerThread;

    if-eqz v0, :cond_3a

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->m:Landroid/os/HandlerThread;

    invoke-virtual {v0}, Landroid/os/HandlerThread;->quit()Z

    :cond_3a
    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    if-eqz v0, :cond_47

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v0}, Lcom/kochava/base/d;->b()V

    :cond_47
    iget-object v0, p0, Lcom/kochava/base/a;->h:Lcom/kochava/base/g;

    if-eqz v0, :cond_65

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->a:Landroid/content/Context;

    if-eqz v0, :cond_65

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->a:Landroid/content/Context;

    check-cast v0, Landroid/app/Application;

    iget-object v1, p0, Lcom/kochava/base/a;->h:Lcom/kochava/base/g;

    invoke-virtual {v0, v1}, Landroid/app/Application;->unregisterActivityLifecycleCallbacks(Landroid/app/Application$ActivityLifecycleCallbacks;)V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->a:Landroid/content/Context;

    iget-object v1, p0, Lcom/kochava/base/a;->h:Lcom/kochava/base/g;

    invoke-virtual {v0, v1}, Landroid/content/Context;->unregisterComponentCallbacks(Landroid/content/ComponentCallbacks;)V

    :cond_65
    return-void
.end method

.method final a(I)V
    .registers 9

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget v0, v0, Lcom/kochava/base/h;->r:I

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-ne v0, p1, :cond_17

    const/4 p1, 0x4

    const-string v0, "CTR"

    const-string v3, "setOperatingM"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v4, "Rejecting same as current"

    aput-object v4, v2, v1

    invoke-static {p1, v0, v3, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_17
    const/4 v0, 0x3

    const-string v3, "CTR"

    const-string v4, "setOperatingM"

    new-array v5, v2, [Ljava/lang/Object;

    iget-object v6, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget v6, v6, Lcom/kochava/base/h;->r:I

    invoke-static {v6}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v6

    aput-object v6, v5, v1

    invoke-static {v0, v3, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iput p1, v0, Lcom/kochava/base/h;->r:I

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget p1, p1, Lcom/kochava/base/h;->r:I

    if-nez p1, :cond_3e

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->h:Ljava/lang/Runnable;

    invoke-virtual {p1, v0, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    :cond_3e
    return-void
.end method

.method final a(ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 11
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p4    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p5    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p6    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    const-string v0, "CTR"

    const-string v1, "sendEvent"

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "payload"

    invoke-virtual {v0, v1, p1}, Landroid/os/Bundle;->putInt(Ljava/lang/String;I)V

    const-string p1, "eventName"

    invoke-virtual {v0, p1, p2}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    const-string p1, "eventData"

    invoke-virtual {v0, p1, p3}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    const-string p1, "receiptJson"

    invoke-virtual {v0, p1, p4}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    const-string p1, "receiptSignature"

    invoke-virtual {v0, p1, p5}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    const-string p1, "uri"

    invoke-virtual {v0, p1, p6}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    iget-object p1, p0, Lcom/kochava/base/a;->g:Lcom/kochava/base/a$c;

    new-instance p2, Lcom/kochava/base/a$b;

    const-string p3, "sendEvent"

    invoke-direct {p2, p3, v0}, Lcom/kochava/base/a$b;-><init>(Ljava/lang/String;Landroid/os/Bundle;)V

    invoke-virtual {p1, p2}, Lcom/kochava/base/a$c;->a(Lcom/kochava/base/a$b;)V

    return-void
.end method

.method final a(Landroid/net/Uri;ILcom/kochava/base/DeepLinkListener;)V
    .registers 6
    .param p1    # Landroid/net/Uri;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Lcom/kochava/base/DeepLinkListener;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    iget-object v0, p0, Lcom/kochava/base/a;->j:Lcom/kochava/base/e;

    if-eqz v0, :cond_c

    iget-object v0, p0, Lcom/kochava/base/a;->j:Lcom/kochava/base/e;

    invoke-virtual {v0}, Lcom/kochava/base/e;->a()V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/a;->j:Lcom/kochava/base/e;

    :cond_c
    new-instance v0, Lcom/kochava/base/e;

    iget-object v1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-direct {v0, p1, p2, v1, p3}, Lcom/kochava/base/e;-><init>(Landroid/net/Uri;ILcom/kochava/base/h;Lcom/kochava/base/DeepLinkListener;)V

    iput-object v0, p0, Lcom/kochava/base/a;->j:Lcom/kochava/base/e;

    return-void
.end method

.method final a(Lcom/kochava/base/Tracker$IdentityLink;)V
    .registers 5
    .param p1    # Lcom/kochava/base/Tracker$IdentityLink;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "identityLink"

    iget-object p1, p1, Lcom/kochava/base/Tracker$IdentityLink;->a:Lorg/json/JSONObject;

    invoke-static {p1}, Lcom/kochava/base/d;->a(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v0, v1, p1}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    iget-object p1, p0, Lcom/kochava/base/a;->g:Lcom/kochava/base/a$c;

    new-instance v1, Lcom/kochava/base/a$b;

    const-string v2, "setIdentityLink"

    invoke-direct {v1, v2, v0}, Lcom/kochava/base/a$b;-><init>(Ljava/lang/String;Landroid/os/Bundle;)V

    invoke-virtual {p1, v1}, Lcom/kochava/base/a$c;->a(Lcom/kochava/base/a$b;)V

    return-void
.end method

.method final a(Ljava/lang/String;Z)V
    .registers 5
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "token"

    invoke-virtual {v0, v1, p1}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    const-string p1, "enable"

    invoke-virtual {v0, p1, p2}, Landroid/os/Bundle;->putBoolean(Ljava/lang/String;Z)V

    iget-object p1, p0, Lcom/kochava/base/a;->g:Lcom/kochava/base/a$c;

    new-instance p2, Lcom/kochava/base/a$b;

    const-string v1, "setPushToken"

    invoke-direct {p2, v1, v0}, Lcom/kochava/base/a$b;-><init>(Ljava/lang/String;Landroid/os/Bundle;)V

    invoke-virtual {p1, p2}, Lcom/kochava/base/a$c;->a(Lcom/kochava/base/a$b;)V

    return-void
.end method

.method final a(Z)V
    .registers 5
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "appLimitAdTracking"

    invoke-virtual {v0, v1, p1}, Landroid/os/Bundle;->putBoolean(Ljava/lang/String;Z)V

    iget-object p1, p0, Lcom/kochava/base/a;->g:Lcom/kochava/base/a$c;

    new-instance v1, Lcom/kochava/base/a$b;

    const-string v2, "setAppLimitAdTracking"

    invoke-direct {v1, v2, v0}, Lcom/kochava/base/a$b;-><init>(Ljava/lang/String;Landroid/os/Bundle;)V

    invoke-virtual {p1, v1}, Lcom/kochava/base/a$c;->a(Lcom/kochava/base/a$b;)V

    return-void
.end method

.method final b()I
    .registers 2
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget v0, v0, Lcom/kochava/base/h;->r:I

    return v0
.end method

.method final b(Ljava/lang/String;)Lorg/json/JSONObject;
    .registers 3
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v0, p1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    const/4 v0, 0x1

    invoke-static {p1, v0}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object p1

    return-object p1
.end method

.method final b(Z)V
    .registers 11

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-nez v0, :cond_17

    const/4 p1, 0x3

    const-string v0, "CTR"

    const-string v3, "setConsentGra"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v4, "Consent system disabled: Ignoring"

    aput-object v4, v2, v1

    invoke-static {p1, v0, v3, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_17
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    invoke-static {v0, p1}, Lcom/kochava/base/d;->a(Lorg/json/JSONObject;Z)V

    const-string v3, "should_prompt"

    invoke-static {v1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v4

    invoke-static {v3, v4, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object v3, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v4, "consent_last_prompt"

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v5

    const-wide/16 v7, 0x3e8

    div-long/2addr v5, v7

    long-to-int v5, v5

    invoke-static {v5}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v5

    invoke-virtual {v3, v4, v5, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v3, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v4, "consent"

    invoke-virtual {v3, v4, v0, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    if-eqz p1, :cond_95

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {p1, v2}, Lcom/kochava/base/d;->c(Z)V

    iget-object p1, p0, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    invoke-virtual {p1}, Lcom/kochava/base/o;->j()V

    iget-object p1, p0, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    invoke-virtual {p1}, Lcom/kochava/base/s;->j()V

    iget-object p1, p0, Lcom/kochava/base/a;->f:Lcom/kochava/base/q;

    invoke-virtual {p1}, Lcom/kochava/base/q;->j()V

    iget-object p1, p0, Lcom/kochava/base/a;->e:Lcom/kochava/base/l;

    invoke-virtual {p1}, Lcom/kochava/base/l;->j()V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v0, "blacklist"

    invoke-virtual {p1, v0}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    if-nez p1, :cond_82

    iget-object p1, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {p1}, Lcom/kochava/base/n;->j()V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v0, "init_last_sent"

    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v1

    invoke-virtual {p1, v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    :cond_82
    iget-object p1, p0, Lcom/kochava/base/a;->i:Lcom/kochava/base/a$a;

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-virtual {p1, v0}, Lcom/kochava/base/a$a;->a(Lcom/kochava/base/h;)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->h:Ljava/lang/Runnable;

    const-wide/16 v1, 0x32

    invoke-virtual {p1, v0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;J)V

    goto :goto_d7

    :cond_95
    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    invoke-virtual {p1, p0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {p1, v0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    invoke-virtual {p1, v0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    invoke-virtual {p1, v0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/a;->f:Lcom/kochava/base/q;

    invoke-virtual {p1, v0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/a;->e:Lcom/kochava/base/l;

    invoke-virtual {p1, v0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {p1, v1}, Lcom/kochava/base/d;->a(Z)V

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object p1, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {p1, v1}, Lcom/kochava/base/d;->c(Z)V

    :goto_d7
    iget-object p1, p0, Lcom/kochava/base/a;->g:Lcom/kochava/base/a$c;

    invoke-virtual {p1}, Lcom/kochava/base/a$c;->a()V

    return-void
.end method

.method final c()Ljava/lang/String;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    if-nez v0, :cond_19

    const/4 v0, 0x3

    const-string v1, "CTR"

    const-string v2, "getConsentDes"

    const/4 v3, 0x1

    new-array v3, v3, [Ljava/lang/Object;

    const/4 v4, 0x0

    const-string v5, "Consent system disabled: Ignoring"

    aput-object v5, v3, v4

    invoke-static {v0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v0, ""

    return-object v0

    :cond_19
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    sget-object v1, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_DESCRIPTION:Ljava/lang/String;

    invoke-virtual {v0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const-string v1, ""

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public final c(Z)V
    .registers 14
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "session_tracking"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const/4 v1, 0x1

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v0

    iget-object v2, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "initial_data"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    const/4 v3, 0x0

    if-eqz v2, :cond_21

    goto :goto_22

    :cond_21
    const/4 v1, 0x0

    :goto_22
    iget-object v2, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v4, "initial_ever_sent"

    invoke-virtual {v2, v4}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v2

    if-eqz v0, :cond_65

    if-nez v1, :cond_36

    if-eqz v2, :cond_65

    :cond_36
    if-eqz p1, :cond_54

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v0

    iput-wide v0, p1, Lcom/kochava/base/h;->s:J

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    new-instance v0, Lcom/kochava/base/k;

    iget-object v5, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    const/4 v6, 0x2

    const/4 v7, 0x0

    const/4 v8, 0x0

    const/4 v9, 0x0

    const/4 v10, 0x0

    const/4 v11, 0x0

    move-object v4, v0

    invoke-direct/range {v4 .. v11}, Lcom/kochava/base/k;-><init>(Lcom/kochava/base/h;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    :goto_50
    invoke-virtual {p1, v0, v3}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    goto :goto_72

    :cond_54
    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    new-instance v0, Lcom/kochava/base/k;

    iget-object v5, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    const/4 v6, 0x3

    const/4 v7, 0x0

    const/4 v8, 0x0

    const/4 v9, 0x0

    const/4 v10, 0x0

    const/4 v11, 0x0

    move-object v4, v0

    invoke-direct/range {v4 .. v11}, Lcom/kochava/base/k;-><init>(Lcom/kochava/base/h;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_50

    :cond_65
    if-eqz p1, :cond_72

    iget-object p1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->h:Ljava/lang/Runnable;

    const-wide/16 v1, 0x32

    invoke-virtual {p1, v0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;J)V

    :cond_72
    :goto_72
    return-void
.end method

.method public final d()Z
    .registers 7

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    const/4 v1, 0x1

    if-nez v0, :cond_17

    const/4 v0, 0x3

    const-string v2, "CTR"

    const-string v3, "isConsentRequ"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v4, "Consent system disabled: Ignoring"

    const/4 v5, 0x0

    aput-object v4, v1, v5

    invoke-static {v0, v2, v3, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return v5

    :cond_17
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    const-string v2, "required"

    invoke-virtual {v0, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v0

    return v0
.end method

.method public final e()Z
    .registers 7

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    const/4 v1, 0x0

    if-nez v0, :cond_17

    const/4 v0, 0x3

    const-string v2, "CTR"

    const-string v3, "isConsentGran"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const-string v5, "Consent system disabled: Ignoring"

    aput-object v5, v4, v1

    invoke-static {v0, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return v1

    :cond_17
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    sget-object v2, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_GRANTED:Ljava/lang/String;

    invoke-virtual {v0, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v0

    return v0
.end method

.method public final f()J
    .registers 9

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    const-wide/16 v1, 0x0

    if-nez v0, :cond_19

    const/4 v0, 0x3

    const-string v3, "CTR"

    const-string v4, "getConsentTim"

    const/4 v5, 0x1

    new-array v5, v5, [Ljava/lang/Object;

    const/4 v6, 0x0

    const-string v7, "Consent system disabled: Ignoring"

    aput-object v7, v5, v6

    invoke-static {v0, v3, v4, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-wide v1

    :cond_19
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    sget-object v3, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_RESPONSE_TIME:Ljava/lang/String;

    invoke-virtual {v0, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;J)J

    move-result-wide v0

    return-wide v0
.end method

.method public final g()Ljava/lang/String;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    if-nez v0, :cond_19

    const/4 v0, 0x3

    const-string v1, "CTR"

    const-string v2, "getConsentPro"

    const/4 v3, 0x1

    new-array v3, v3, [Ljava/lang/Object;

    const/4 v4, 0x0

    const-string v5, "Consent system disabled: Ignoring"

    aput-object v5, v3, v4

    invoke-static {v0, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v0, ""

    return-object v0

    :cond_19
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    const-string v1, "prompt_id"

    invoke-virtual {v0, v1}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const-string v1, ""

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method final h()Z
    .registers 7

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    const/4 v1, 0x0

    if-nez v0, :cond_17

    const/4 v0, 0x3

    const-string v2, "CTR"

    const-string v3, "isConsentShou"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const-string v5, "Consent system disabled: Ignoring"

    aput-object v5, v4, v1

    invoke-static {v0, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return v1

    :cond_17
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    const-string v2, "should_prompt"

    invoke-virtual {v0, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v0

    return v0
.end method

.method final i()V
    .registers 8

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    const/4 v1, 0x0

    const/4 v2, 0x1

    if-nez v0, :cond_17

    const/4 v0, 0x3

    const-string v3, "CTR"

    const-string v4, "clearConsentS"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v5, "Consent system disabled: Ignoring"

    aput-object v5, v2, v1

    invoke-static {v0, v3, v4, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_17
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    const-string v3, "should_prompt"

    invoke-static {v1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v1

    invoke-static {v3, v1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object v1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "consent"

    invoke-virtual {v1, v3, v0, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "consent_last_prompt"

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v3

    const-wide/16 v5, 0x3e8

    div-long/2addr v3, v5

    long-to-int v3, v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-virtual {v0, v1, v3, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    return-void
.end method

.method final j()Lorg/json/JSONArray;
    .registers 7
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    const/4 v1, 0x1

    if-nez v0, :cond_1c

    const/4 v0, 0x3

    const-string v2, "CTR"

    const-string v3, "getConsentPar"

    new-array v1, v1, [Ljava/lang/Object;

    const/4 v4, 0x0

    const-string v5, "Consent system disabled: Ignoring"

    aput-object v5, v1, v4

    invoke-static {v0, v2, v3, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    return-object v0

    :cond_1c
    const-string v0, "consent"

    invoke-virtual {p0, v0}, Lcom/kochava/base/a;->b(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v0

    sget-object v2, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_PARTNERS:Ljava/lang/String;

    invoke-virtual {v0, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/Object;Z)Lorg/json/JSONArray;

    move-result-object v0

    return-object v0
.end method

.method public final k()Z
    .registers 2
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {v0}, Lcom/kochava/base/n;->e()Z

    move-result v0

    if-eqz v0, :cond_1a

    iget-object v0, p0, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    invoke-virtual {v0}, Lcom/kochava/base/s;->e()Z

    move-result v0

    if-eqz v0, :cond_1a

    iget-object v0, p0, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    invoke-virtual {v0}, Lcom/kochava/base/o;->e()Z

    move-result v0

    if-eqz v0, :cond_1a

    const/4 v0, 0x1

    goto :goto_1b

    :cond_1a
    const/4 v0, 0x0

    :goto_1b
    return v0
.end method

.method public final l()Z
    .registers 2
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/a;->h:Lcom/kochava/base/g;

    if-eqz v0, :cond_f

    iget-object v0, p0, Lcom/kochava/base/a;->h:Lcom/kochava/base/g;

    invoke-virtual {v0}, Lcom/kochava/base/g;->a()Z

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

.method public final run()V
    .registers 15
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "CTR"

    const-string v1, "Controller"

    const/4 v2, 0x1

    new-array v3, v2, [Ljava/lang/Object;

    const-string v4, "WAKE"

    const/4 v5, 0x0

    aput-object v4, v3, v5

    const/4 v4, 0x5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget v0, v0, Lcom/kochava/base/h;->r:I

    if-eq v0, v2, :cond_236

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget v0, v0, Lcom/kochava/base/h;->r:I

    const/4 v1, 0x2

    if-ne v0, v1, :cond_1f

    goto/16 :goto_236

    :cond_1f
    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-virtual {v0}, Lcom/kochava/base/h;->b()V

    iget-object v0, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {v0}, Lcom/kochava/base/n;->e()Z

    move-result v0

    if-eqz v0, :cond_b7

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "kvinit_staleness"

    invoke-virtual {v0, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const v3, 0x15180

    invoke-static {v0, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v0

    iget-object v3, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "init_last_sent"

    invoke-virtual {v3, v6}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v6

    const-wide/16 v8, 0x3e8

    div-long/2addr v6, v8

    long-to-int v6, v6

    invoke-static {v3, v6}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    const-string v6, "CTR"

    const-string v7, "Controller"

    const/4 v10, 0x3

    new-array v10, v10, [Ljava/lang/Object;

    new-instance v11, Ljava/lang/StringBuilder;

    invoke-direct {v11}, Ljava/lang/StringBuilder;-><init>()V

    const-string v12, "initLastSent: "

    invoke-virtual {v11, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v11, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v11}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v11

    aput-object v11, v10, v5

    new-instance v11, Ljava/lang/StringBuilder;

    invoke-direct {v11}, Ljava/lang/StringBuilder;-><init>()V

    const-string v12, "initStaleness: "

    invoke-virtual {v11, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v11, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v11}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v11

    aput-object v11, v10, v2

    new-instance v11, Ljava/lang/StringBuilder;

    invoke-direct {v11}, Ljava/lang/StringBuilder;-><init>()V

    const-string v12, "now: "

    invoke-virtual {v11, v12}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v12

    div-long/2addr v12, v8

    long-to-int v12, v12

    invoke-virtual {v11, v12}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v11}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v11

    aput-object v11, v10, v1

    invoke-static {v4, v6, v7, v10}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    add-int/2addr v3, v0

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v0

    div-long/2addr v0, v8

    long-to-int v0, v0

    if-gt v3, v0, :cond_b7

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "init_last_sent"

    invoke-static {v5}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-virtual {v0, v1, v3, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v0, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {v0}, Lcom/kochava/base/n;->j()V

    :cond_b7
    iget-object v0, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {v0}, Lcom/kochava/base/n;->e()Z

    move-result v0

    if-nez v0, :cond_ef

    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v3, v2, [Ljava/lang/Object;

    const-string v6, "INIT"

    aput-object v6, v3, v5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {v0}, Lcom/kochava/base/n;->g()Z

    move-result v0

    if-nez v0, :cond_e1

    iget-object v0, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {v0}, Lcom/kochava/base/n;->f()V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, p0, Lcom/kochava/base/a;->b:Lcom/kochava/base/n;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    goto :goto_ee

    :cond_e1
    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "INIT SKIP"

    aput-object v3, v2, v5

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_ee
    return-void

    :cond_ef
    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    if-eqz v0, :cond_102

    invoke-virtual {p0}, Lcom/kochava/base/a;->d()Z

    move-result v0

    if-eqz v0, :cond_102

    invoke-virtual {p0}, Lcom/kochava/base/a;->e()Z

    move-result v0

    if-nez v0, :cond_102

    return-void

    :cond_102
    iget-object v0, p0, Lcom/kochava/base/a;->g:Lcom/kochava/base/a$c;

    invoke-virtual {v0}, Lcom/kochava/base/a$c;->a()V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "push"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v0

    if-eqz v0, :cond_157

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "push_token"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    iget-object v1, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push_token_enable"

    invoke-virtual {v1, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    invoke-static {v1}, Lcom/kochava/base/d;->b(Ljava/lang/Object;)Ljava/lang/Boolean;

    move-result-object v1

    iget-object v3, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "push_token_sent"

    invoke-virtual {v3, v6}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v3

    if-eqz v0, :cond_157

    if-eqz v1, :cond_157

    if-nez v3, :cond_157

    iget-object v3, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    new-instance v6, Lcom/kochava/base/p;

    iget-object v7, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    invoke-virtual {v1}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v1

    invoke-direct {v6, v7, v0, v1, v2}, Lcom/kochava/base/p;-><init>(Lcom/kochava/base/h;Ljava/lang/String;ZZ)V

    invoke-virtual {v3, v6, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    :cond_157
    iget-object v0, p0, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    invoke-virtual {v0}, Lcom/kochava/base/s;->e()Z

    move-result v0

    if-nez v0, :cond_18f

    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v3, v2, [Ljava/lang/Object;

    const-string v6, "UPDATE"

    aput-object v6, v3, v5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    invoke-virtual {v0}, Lcom/kochava/base/s;->g()Z

    move-result v0

    if-nez v0, :cond_181

    iget-object v0, p0, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    invoke-virtual {v0}, Lcom/kochava/base/s;->f()V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, p0, Lcom/kochava/base/a;->c:Lcom/kochava/base/s;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    goto :goto_18e

    :cond_181
    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "UPDATE SKIP"

    aput-object v3, v2, v5

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_18e
    return-void

    :cond_18f
    iget-object v0, p0, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    invoke-virtual {v0}, Lcom/kochava/base/o;->e()Z

    move-result v0

    if-nez v0, :cond_1c7

    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v3, v2, [Ljava/lang/Object;

    const-string v6, "INITIAL"

    aput-object v6, v3, v5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    invoke-virtual {v0}, Lcom/kochava/base/o;->g()Z

    move-result v0

    if-nez v0, :cond_1b9

    iget-object v0, p0, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    invoke-virtual {v0}, Lcom/kochava/base/o;->f()V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, p0, Lcom/kochava/base/a;->d:Lcom/kochava/base/o;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    goto :goto_1c6

    :cond_1b9
    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "INITIAL SKIP"

    aput-object v3, v2, v5

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_1c6
    return-void

    :cond_1c7
    iget-object v0, p0, Lcom/kochava/base/a;->e:Lcom/kochava/base/l;

    invoke-virtual {v0}, Lcom/kochava/base/l;->e()Z

    move-result v0

    if-nez v0, :cond_1fe

    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v3, v2, [Ljava/lang/Object;

    const-string v6, "GET_ATTRIBUTION"

    aput-object v6, v3, v5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a;->e:Lcom/kochava/base/l;

    invoke-virtual {v0}, Lcom/kochava/base/l;->g()Z

    move-result v0

    if-nez v0, :cond_1f1

    iget-object v0, p0, Lcom/kochava/base/a;->e:Lcom/kochava/base/l;

    invoke-virtual {v0}, Lcom/kochava/base/l;->f()V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, p0, Lcom/kochava/base/a;->e:Lcom/kochava/base/l;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    goto :goto_1fe

    :cond_1f1
    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v3, v2, [Ljava/lang/Object;

    const-string v6, "GET_ATTRIBUTION SKIP"

    aput-object v6, v3, v5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_1fe
    :goto_1fe
    iget-object v0, p0, Lcom/kochava/base/a;->f:Lcom/kochava/base/q;

    invoke-virtual {v0}, Lcom/kochava/base/q;->e()Z

    move-result v0

    if-nez v0, :cond_235

    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v3, v2, [Ljava/lang/Object;

    const-string v6, "QUEUE"

    aput-object v6, v3, v5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a;->f:Lcom/kochava/base/q;

    invoke-virtual {v0}, Lcom/kochava/base/q;->g()Z

    move-result v0

    if-nez v0, :cond_228

    iget-object v0, p0, Lcom/kochava/base/a;->f:Lcom/kochava/base/q;

    invoke-virtual {v0}, Lcom/kochava/base/q;->f()V

    iget-object v0, p0, Lcom/kochava/base/a;->a:Lcom/kochava/base/h;

    iget-object v1, p0, Lcom/kochava/base/a;->f:Lcom/kochava/base/q;

    invoke-virtual {v0, v1, v5}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;Z)V

    goto :goto_235

    :cond_228
    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "QUEUE SKIP"

    aput-object v3, v2, v5

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_235
    :goto_235
    return-void

    :cond_236
    :goto_236
    const-string v0, "CTR"

    const-string v1, "Controller"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "SLEEP: SKIP"

    aput-object v3, v2, v5

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method

###### Class com.kochava.base.a.C0014a (com.kochava.base.a$a)
.class Lcom/kochava/base/a$a;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/a;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "a"
.end annotation


# instance fields
.field final a:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final b:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field final c:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field final d:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field final e:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method constructor <init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lorg/json/JSONObject;Ljava/lang/String;)V
    .registers 6
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p4    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p5    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/kochava/base/a$a;->a:Ljava/lang/String;

    iput-object p2, p0, Lcom/kochava/base/a$a;->b:Ljava/lang/String;

    iput-object p3, p0, Lcom/kochava/base/a$a;->c:Ljava/lang/String;

    iput-object p4, p0, Lcom/kochava/base/a$a;->d:Lorg/json/JSONObject;

    iput-object p5, p0, Lcom/kochava/base/a$a;->e:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method final a(Lcom/kochava/base/h;)V
    .registers 8
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "sdk_version"

    iget-object v2, p0, Lcom/kochava/base/a$a;->a:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a$a;->b:Ljava/lang/String;

    if-eqz v0, :cond_17

    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "kochava_app_id"

    iget-object v2, p0, Lcom/kochava/base/a$a;->b:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_1e

    :cond_17
    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "kochava_app_id"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    :goto_1e
    iget-object v0, p0, Lcom/kochava/base/a$a;->c:Ljava/lang/String;

    if-eqz v0, :cond_2c

    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "partner_name"

    iget-object v2, p0, Lcom/kochava/base/a$a;->c:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_33

    :cond_2c
    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "partner_name"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    :goto_33
    iget-object v0, p0, Lcom/kochava/base/a$a;->d:Lorg/json/JSONObject;

    if-eqz v0, :cond_41

    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "custom"

    iget-object v2, p0, Lcom/kochava/base/a$a;->d:Lorg/json/JSONObject;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_48

    :cond_41
    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "custom"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    :goto_48
    iget-object v0, p0, Lcom/kochava/base/a$a;->e:Ljava/lang/String;

    if-eqz v0, :cond_56

    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "ext_date"

    iget-object v2, p0, Lcom/kochava/base/a$a;->e:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_5d

    :cond_56
    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "ext_date"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    :goto_5d
    iget-object v0, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "kochava_device_id"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    if-nez v0, :cond_b9

    const-string v0, "3.4.0"

    const-string v1, "."

    const-string v2, ""

    invoke-virtual {v0, v1, v2}, Ljava/lang/String;->replace(Ljava/lang/CharSequence;Ljava/lang/CharSequence;)Ljava/lang/String;

    move-result-object v0

    new-instance v1, Ljava/text/SimpleDateFormat;

    const-string v2, "yyyyMMdd"

    sget-object v3, Ljava/util/Locale;->US:Ljava/util/Locale;

    invoke-direct {v1, v2, v3}, Ljava/text/SimpleDateFormat;-><init>(Ljava/lang/String;Ljava/util/Locale;)V

    new-instance v2, Ljava/util/Date;

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v3

    invoke-direct {v2, v3, v4}, Ljava/util/Date;-><init>(J)V

    invoke-virtual {v1, v2}, Ljava/text/SimpleDateFormat;->format(Ljava/util/Date;)Ljava/lang/String;

    move-result-object v1

    invoke-static {}, Ljava/util/UUID;->randomUUID()Ljava/util/UUID;

    move-result-object v2

    invoke-virtual {v2}, Ljava/util/UUID;->toString()Ljava/lang/String;

    move-result-object v2

    const-string v3, "-"

    const-string v4, ""

    invoke-virtual {v2, v3, v4}, Ljava/lang/String;->replaceAll(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    iget-object p1, p1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "kochava_device_id"

    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    const-string v5, "KA"

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p1, v3, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_b9
    return-void
.end method

###### Class com.kochava.base.a.b (com.kochava.base.a$b)
.class Lcom/kochava/base/a$b;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/a;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "b"
.end annotation


# instance fields
.field final a:Ljava/lang/String;

.field final b:Landroid/os/Bundle;


# direct methods
.method constructor <init>(Ljava/lang/String;Landroid/os/Bundle;)V
    .registers 3
    .param p1    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p1, p0, Lcom/kochava/base/a$b;->a:Ljava/lang/String;

    iput-object p2, p0, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    return-void
.end method

###### Class com.kochava.base.a.c (com.kochava.base.a$c)
.class Lcom/kochava/base/a$c;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/a;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = "c"
.end annotation


# instance fields
.field final a:Ljava/util/concurrent/BlockingQueue;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/BlockingQueue<",
            "Lcom/kochava/base/a$b;",
            ">;"
        }
    .end annotation
.end field

.field private final b:Lcom/kochava/base/h;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private final c:Lcom/kochava/base/b;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# direct methods
.method constructor <init>(Lcom/kochava/base/h;Lcom/kochava/base/b;)V
    .registers 5
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lcom/kochava/base/b;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Ljava/util/concurrent/ArrayBlockingQueue;

    const/16 v1, 0x64

    invoke-direct {v0, v1}, Ljava/util/concurrent/ArrayBlockingQueue;-><init>(I)V

    iput-object v0, p0, Lcom/kochava/base/a$c;->a:Ljava/util/concurrent/BlockingQueue;

    iput-object p1, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    iput-object p2, p0, Lcom/kochava/base/a$c;->c:Lcom/kochava/base/b;

    return-void
.end method


# virtual methods
.method final a()V
    .registers 6

    const-string v0, "QUP"

    const-string v1, "queueProcess"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "start"

    const/4 v4, 0x0

    aput-object v3, v2, v4

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    invoke-virtual {v0, p0}, Lcom/kochava/base/h;->a(Ljava/lang/Runnable;)V

    return-void
.end method

.method final a(Lcom/kochava/base/a$b;)V
    .registers 7
    .param p1    # Lcom/kochava/base/a$b;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "QUP"

    const-string v1, "queueProcess"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "add"

    const/4 v4, 0x0

    aput-object v3, v2, v4

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/a$c;->a:Ljava/util/concurrent/BlockingQueue;

    invoke-interface {v0, p1}, Ljava/util/concurrent/BlockingQueue;->offer(Ljava/lang/Object;)Z

    invoke-virtual {p0}, Lcom/kochava/base/a$c;->a()V

    return-void
.end method

.method public final run()V
    .registers 15

    const-string v0, "QUP"

    const-string v1, "queueProcess"

    const/4 v2, 0x1

    new-array v3, v2, [Ljava/lang/Object;

    const-string v4, "run"

    const/4 v5, 0x0

    aput-object v4, v3, v5

    const/4 v4, 0x5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_10
    :goto_10
    iget-object v0, p0, Lcom/kochava/base/a$c;->a:Ljava/util/concurrent/BlockingQueue;

    invoke-interface {v0}, Ljava/util/concurrent/BlockingQueue;->isEmpty()Z

    move-result v0

    if-nez v0, :cond_151

    iget-object v0, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    if-eqz v0, :cond_32

    iget-object v0, p0, Lcom/kochava/base/a$c;->c:Lcom/kochava/base/b;

    invoke-interface {v0}, Lcom/kochava/base/b;->d()Z

    move-result v0

    if-eqz v0, :cond_32

    iget-object v0, p0, Lcom/kochava/base/a$c;->c:Lcom/kochava/base/b;

    invoke-interface {v0}, Lcom/kochava/base/b;->f()J

    move-result-wide v0

    const-wide/16 v3, 0x0

    cmp-long v6, v0, v3

    if-eqz v6, :cond_151

    :cond_32
    const/4 v0, 0x2

    :try_start_33
    iget-object v1, p0, Lcom/kochava/base/a$c;->a:Ljava/util/concurrent/BlockingQueue;

    invoke-interface {v1}, Ljava/util/concurrent/BlockingQueue;->poll()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/kochava/base/a$b;

    if-eqz v1, :cond_10

    iget-object v3, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    iget-boolean v3, v3, Lcom/kochava/base/h;->o:Z

    const/4 v4, 0x3

    if-eqz v3, :cond_73

    iget-object v3, p0, Lcom/kochava/base/a$c;->c:Lcom/kochava/base/b;

    invoke-interface {v3}, Lcom/kochava/base/b;->d()Z

    move-result v3

    if-eqz v3, :cond_73

    iget-object v3, p0, Lcom/kochava/base/a$c;->c:Lcom/kochava/base/b;

    invoke-interface {v3}, Lcom/kochava/base/b;->e()Z

    move-result v3

    if-nez v3, :cond_73

    const-string v3, "QUP"

    const-string v6, "queueProcess"

    new-array v7, v2, [Ljava/lang/Object;

    new-instance v8, Ljava/lang/StringBuilder;

    invoke-direct {v8}, Ljava/lang/StringBuilder;-><init>()V

    const-string v9, "Consent denied. Dropping Incoming Action: "

    invoke-virtual {v8, v9}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, v1, Lcom/kochava/base/a$b;->a:Ljava/lang/String;

    invoke-virtual {v8, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v8}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    aput-object v1, v7, v5

    invoke-static {v4, v3, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    goto :goto_10

    :cond_73
    iget-object v3, v1, Lcom/kochava/base/a$b;->a:Ljava/lang/String;

    const/4 v6, -0x1

    invoke-virtual {v3}, Ljava/lang/String;->hashCode()I

    move-result v7

    const v8, -0x6ffa6ca6

    if-eq v7, v8, :cond_ac

    const v8, -0x20b6ce4a

    if-eq v7, v8, :cond_a2

    const v8, 0x2a27f2

    if-eq v7, v8, :cond_99

    const v4, 0x2d53acbd

    if-eq v7, v4, :cond_8f

    goto :goto_b6

    :cond_8f
    const-string v4, "setPushToken"

    invoke-virtual {v3, v4}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_b6

    const/4 v4, 0x0

    goto :goto_b7

    :cond_99
    const-string v7, "sendEvent"

    invoke-virtual {v3, v7}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_b6

    goto :goto_b7

    :cond_a2
    const-string v4, "setAppLimitAdTracking"

    invoke-virtual {v3, v4}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_b6

    const/4 v4, 0x1

    goto :goto_b7

    :cond_ac
    const-string v4, "setIdentityLink"

    invoke-virtual {v3, v4}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_b6

    const/4 v4, 0x2

    goto :goto_b7

    :cond_b6
    :goto_b6
    const/4 v4, -0x1

    :goto_b7
    packed-switch v4, :pswitch_data_152

    goto/16 :goto_10

    :pswitch_bc
    new-instance v3, Lcom/kochava/base/k;

    iget-object v7, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    iget-object v4, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v6, "payload"

    invoke-virtual {v4, v6}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result v8

    iget-object v4, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v6, "eventName"

    invoke-virtual {v4, v6}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v9

    iget-object v4, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v6, "eventData"

    invoke-virtual {v4, v6}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v10

    iget-object v4, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v6, "receiptJson"

    invoke-virtual {v4, v6}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v11

    iget-object v4, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v6, "receiptSignature"

    invoke-virtual {v4, v6}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v12

    iget-object v1, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v4, "uri"

    invoke-virtual {v1, v4}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v13

    move-object v6, v3

    invoke-direct/range {v6 .. v13}, Lcom/kochava/base/k;-><init>(Lcom/kochava/base/h;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    invoke-virtual {v3}, Lcom/kochava/base/k;->run()V

    goto/16 :goto_10

    :pswitch_f9
    new-instance v3, Lcom/kochava/base/m;

    iget-object v4, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v6, "identityLink"

    invoke-virtual {v1, v6}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v1, v2}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v1

    invoke-direct {v3, v4, v1}, Lcom/kochava/base/m;-><init>(Lcom/kochava/base/h;Lorg/json/JSONObject;)V

    invoke-virtual {v3}, Lcom/kochava/base/m;->run()V

    goto/16 :goto_10

    :pswitch_111
    new-instance v3, Lcom/kochava/base/j;

    iget-object v4, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v6, "appLimitAdTracking"

    invoke-virtual {v1, v6}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;)Z

    move-result v1

    invoke-direct {v3, v4, v1}, Lcom/kochava/base/j;-><init>(Lcom/kochava/base/h;Z)V

    invoke-virtual {v3}, Lcom/kochava/base/j;->run()V

    goto/16 :goto_10

    :pswitch_125
    new-instance v3, Lcom/kochava/base/p;

    iget-object v4, p0, Lcom/kochava/base/a$c;->b:Lcom/kochava/base/h;

    iget-object v6, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v7, "token"

    const-string v8, ""

    invoke-virtual {v6, v7, v8}, Landroid/os/Bundle;->getString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v6

    iget-object v1, v1, Lcom/kochava/base/a$b;->b:Landroid/os/Bundle;

    const-string v7, "enable"

    invoke-virtual {v1, v7}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;)Z

    move-result v1

    invoke-direct {v3, v4, v6, v1, v5}, Lcom/kochava/base/p;-><init>(Lcom/kochava/base/h;Ljava/lang/String;ZZ)V

    invoke-virtual {v3}, Lcom/kochava/base/p;->run()V
    :try_end_141
    .catch Ljava/lang/Throwable; {:try_start_33 .. :try_end_141} :catch_143

    goto/16 :goto_10

    :catch_143
    move-exception v1

    const-string v3, "QUP"

    const-string v4, "queue"

    new-array v6, v2, [Ljava/lang/Object;

    aput-object v1, v6, v5

    invoke-static {v0, v3, v4, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    goto/16 :goto_10

    :cond_151
    return-void

    :pswitch_data_152
    .packed-switch 0x0
        :pswitch_125
        :pswitch_111
        :pswitch_f9
        :pswitch_bc
    .end packed-switch
.end method
