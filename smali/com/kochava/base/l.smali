###### Class com.kochava.base.l (com.kochava.base.l)
.class final Lcom/kochava/base/l;
.super Lcom/kochava/base/i;


# instance fields
.field private b:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method constructor <init>(Lcom/kochava/base/h;)V
    .registers 3
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    const/4 v0, 0x0

    invoke-direct {p0, p1, v0}, Lcom/kochava/base/i;-><init>(Lcom/kochava/base/h;Z)V

    const/4 p1, 0x0

    iput-object p1, p0, Lcom/kochava/base/l;->b:Lorg/json/JSONObject;

    return-void
.end method

.method static a(Ljava/lang/String;)Ljava/lang/String;
    .registers 2
    .param p0    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    if-eqz p0, :cond_15

    const-string v0, "false"

    invoke-virtual {v0, p0}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_15

    invoke-static {p0}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object p0

    if-eqz p0, :cond_15

    invoke-static {p0}, Lcom/kochava/base/d;->a(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object p0

    goto :goto_16

    :cond_15
    const/4 p0, 0x0

    :goto_16
    if-nez p0, :cond_1a

    const-string p0, "{\"attribution\":\"false\"}"

    :cond_1a
    return-object p0
.end method


# virtual methods
.method public final run()V
    .registers 16
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "TGA"

    const-string v1, "run"

    const/4 v2, 0x1

    new-array v3, v2, [Ljava/lang/Object;

    const-string v4, "run"

    const/4 v5, 0x0

    aput-object v4, v3, v5

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "attribution"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v6

    const-wide/16 v8, 0x3e8

    div-long/2addr v6, v8

    long-to-int v1, v6

    iget-object v3, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "attribution_time"

    invoke-virtual {v3, v6}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v1}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    iget-object v6, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v7, "attribution_staleness"

    invoke-virtual {v6, v7}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    const/4 v7, -0x1

    invoke-static {v6, v7}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v6

    const-string v10, "TGA"

    const-string v11, "run"

    new-array v12, v2, [Ljava/lang/Object;

    new-instance v13, Ljava/lang/StringBuilder;

    invoke-direct {v13}, Ljava/lang/StringBuilder;-><init>()V

    const-string v14, "Now: "

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v13, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v14, " Last: "

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v13, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v14, " Staleness: "

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v13, v6}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v14, " HasCache: "

    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    if-eqz v0, :cond_6f

    const/4 v14, 0x1

    goto :goto_70

    :cond_6f
    const/4 v14, 0x0

    :goto_70
    invoke-virtual {v13, v14}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v13}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v13

    aput-object v13, v12, v5

    invoke-static {v4, v10, v11, v12}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    if-ne v3, v1, :cond_8b

    iget-object v10, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v10, v10, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v11, "attribution_time"

    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v12

    invoke-virtual {v10, v11, v12}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_8b
    if-eq v6, v7, :cond_93

    add-int/2addr v3, v6

    if-lt v3, v1, :cond_91

    goto :goto_93

    :cond_91
    const/4 v1, 0x0

    goto :goto_94

    :cond_93
    :goto_93
    const/4 v1, 0x1

    :goto_94
    iget-object v3, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->e:Lcom/kochava/base/AttributionListener;

    if-nez v3, :cond_a0

    iget-object v3, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->f:Lcom/kochava/base/AttributionUpdateListener;

    if-eqz v3, :cond_ac

    :cond_a0
    if-eqz v0, :cond_a4

    if-nez v1, :cond_ac

    :cond_a4
    if-eqz v0, :cond_c0

    iget-object v1, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->f:Lcom/kochava/base/AttributionUpdateListener;

    if-nez v1, :cond_c0

    :cond_ac
    const-string v0, "TGA"

    const-string v1, "run"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "Skip"

    aput-object v3, v2, v5

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-virtual {p0}, Lcom/kochava/base/l;->d()V

    invoke-virtual {p0}, Lcom/kochava/base/l;->k()V

    return-void

    :cond_c0
    invoke-virtual {p0}, Lcom/kochava/base/l;->i()Z

    move-result v1

    if-nez v1, :cond_de

    if-nez v0, :cond_de

    invoke-virtual {p0}, Lcom/kochava/base/l;->h()V

    iget-object v0, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "getattribution_wait"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const/4 v1, 0x7

    invoke-static {v0, v1}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v0

    invoke-virtual {p0, v0}, Lcom/kochava/base/l;->a(I)V

    return-void

    :cond_de
    iget-object v1, p0, Lcom/kochava/base/l;->b:Lorg/json/JSONObject;

    const/4 v3, 0x5

    if-nez v1, :cond_101

    const-string v1, "TGA"

    const-string v6, "run"

    new-array v7, v2, [Ljava/lang/Object;

    const-string v10, "Gather"

    aput-object v10, v7, v5

    invoke-static {v3, v1, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    iput-object v1, p0, Lcom/kochava/base/l;->b:Lorg/json/JSONObject;

    iget-object v1, p0, Lcom/kochava/base/l;->b:Lorg/json/JSONObject;

    new-instance v6, Lorg/json/JSONObject;

    invoke-direct {v6}, Lorg/json/JSONObject;-><init>()V

    invoke-virtual {p0, v3, v1, v6}, Lcom/kochava/base/l;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    :cond_101
    iget-object v1, p0, Lcom/kochava/base/l;->b:Lorg/json/JSONObject;

    invoke-virtual {p0, v3, v1}, Lcom/kochava/base/l;->a(ILjava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v1

    invoke-virtual {p0, v1, v2}, Lcom/kochava/base/l;->a(Lorg/json/JSONObject;Z)Z

    move-result v3

    if-eqz v3, :cond_10e

    return-void

    :cond_10e
    const/4 v3, 0x0

    const-string v6, "data"

    invoke-virtual {v1, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    invoke-static {v1}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v1

    if-eqz v1, :cond_121

    const-string v3, "attribution"

    invoke-virtual {v1, v3}, Lorg/json/JSONObject;->optString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    :cond_121
    invoke-static {v3}, Lcom/kochava/base/l;->a(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    iget-object v3, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "attribution"

    invoke-virtual {v3, v6, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    invoke-static {v1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result v3

    if-nez v3, :cond_146

    new-instance v3, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v6

    invoke-direct {v3, v6}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    new-instance v6, Lcom/kochava/base/l$1;

    invoke-direct {v6, p0, v1, v0}, Lcom/kochava/base/l$1;-><init>(Lcom/kochava/base/l;Ljava/lang/String;Ljava/lang/String;)V

    invoke-virtual {v3, v6}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    goto :goto_153

    :cond_146
    const-string v0, "TGA"

    const-string v1, "run"

    new-array v3, v2, [Ljava/lang/Object;

    const-string v6, "Attribution Refresh Did Not Change"

    aput-object v6, v3, v5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_153
    iget-object v0, p0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "attribution_time"

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v6

    div-long/2addr v6, v8

    long-to-int v3, v6

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-virtual {v0, v1, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    invoke-virtual {p0}, Lcom/kochava/base/l;->d()V

    const/4 v0, 0x3

    const-string v1, "TGA"

    const-string v3, "Attribution"

    new-array v6, v2, [Ljava/lang/Object;

    const-string v7, "Complete"

    aput-object v7, v6, v5

    invoke-static {v0, v1, v3, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v0, "TGA"

    const-string v1, "run"

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "Complete"

    aput-object v3, v2, v5

    invoke-static {v4, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method

###### Class com.kochava.base.l.AnonymousClass1 (com.kochava.base.l$1)
.class Lcom/kochava/base/l$1;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/kochava/base/l;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Ljava/lang/String;

.field final synthetic b:Ljava/lang/String;

.field final synthetic c:Lcom/kochava/base/l;


# direct methods
.method constructor <init>(Lcom/kochava/base/l;Ljava/lang/String;Ljava/lang/String;)V
    .registers 4

    iput-object p1, p0, Lcom/kochava/base/l$1;->c:Lcom/kochava/base/l;

    iput-object p2, p0, Lcom/kochava/base/l$1;->a:Ljava/lang/String;

    iput-object p3, p0, Lcom/kochava/base/l$1;->b:Ljava/lang/String;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 8

    :try_start_0
    iget-object v0, p0, Lcom/kochava/base/l$1;->c:Lcom/kochava/base/l;

    iget-object v0, v0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->f:Lcom/kochava/base/AttributionUpdateListener;

    if-eqz v0, :cond_13

    iget-object v0, p0, Lcom/kochava/base/l$1;->c:Lcom/kochava/base/l;

    iget-object v0, v0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->f:Lcom/kochava/base/AttributionUpdateListener;

    iget-object v1, p0, Lcom/kochava/base/l$1;->a:Ljava/lang/String;

    invoke-interface {v0, v1}, Lcom/kochava/base/AttributionUpdateListener;->onAttributionUpdated(Ljava/lang/String;)V

    :cond_13
    iget-object v0, p0, Lcom/kochava/base/l$1;->b:Ljava/lang/String;

    if-nez v0, :cond_3e

    iget-object v0, p0, Lcom/kochava/base/l$1;->c:Lcom/kochava/base/l;

    iget-object v0, v0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->e:Lcom/kochava/base/AttributionListener;

    if-eqz v0, :cond_3e

    iget-object v0, p0, Lcom/kochava/base/l$1;->c:Lcom/kochava/base/l;

    iget-object v0, v0, Lcom/kochava/base/l;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->e:Lcom/kochava/base/AttributionListener;

    iget-object v1, p0, Lcom/kochava/base/l$1;->a:Ljava/lang/String;

    invoke-interface {v0, v1}, Lcom/kochava/base/AttributionListener;->onAttributionReceived(Ljava/lang/String;)V
    :try_end_2a
    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_2a} :catch_2b

    goto :goto_3e

    :catch_2b
    move-exception v0

    const-string v1, "TGA"

    const-string v2, "run"

    const/4 v3, 0x2

    new-array v4, v3, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "Exception in Host App"

    aput-object v6, v4, v5

    const/4 v5, 0x1

    aput-object v0, v4, v5

    invoke-static {v3, v1, v2, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_3e
    :goto_3e
    return-void
.end method
