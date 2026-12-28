###### Class com.kochava.base.h (com.kochava.base.h)
.class final Lcom/kochava/base/h;
.super Ljava/lang/Object;


# annotations
.annotation build Landroid/support/annotation/AnyThread;
.end annotation


# instance fields
.field final a:Landroid/content/Context;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final b:Ljava/util/List;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation
.end field

.field final c:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final d:Lcom/kochava/base/d;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final e:Lcom/kochava/base/AttributionListener;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field final f:Lcom/kochava/base/AttributionUpdateListener;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field final g:Lcom/kochava/base/ConsentStatusChangeListener;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field final h:Ljava/lang/Runnable;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final i:Lcom/kochava/base/b;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final j:Landroid/os/Handler;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final k:Landroid/os/Handler;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final l:Landroid/os/HandlerThread;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final m:Landroid/os/HandlerThread;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field final n:Ljava/lang/String;

.field final o:Z

.field final p:J

.field final q:Z

.field volatile r:I

.field volatile s:J

.field private t:Ljava/lang/Object;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method constructor <init>(Landroid/content/Context;Ljava/lang/Runnable;Lcom/kochava/base/b;Lorg/json/JSONObject;Lcom/kochava/base/AttributionListener;Lcom/kochava/base/AttributionUpdateListener;Lcom/kochava/base/ConsentStatusChangeListener;Z)V
    .registers 13
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/Runnable;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Lcom/kochava/base/b;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p4    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p5    # Lcom/kochava/base/AttributionListener;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p6    # Lcom/kochava/base/AttributionUpdateListener;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p7    # Lcom/kochava/base/ConsentStatusChangeListener;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    invoke-static {v0}, Ljava/util/Collections;->synchronizedList(Ljava/util/List;)Ljava/util/List;

    move-result-object v0

    iput-object v0, p0, Lcom/kochava/base/h;->b:Ljava/util/List;

    new-instance v0, Landroid/os/HandlerThread;

    const-string v1, "EventThread"

    invoke-direct {v0, v1}, Landroid/os/HandlerThread;-><init>(Ljava/lang/String;)V

    iput-object v0, p0, Lcom/kochava/base/h;->l:Landroid/os/HandlerThread;

    new-instance v0, Landroid/os/HandlerThread;

    const-string v1, "ControllerThread"

    invoke-direct {v0, v1}, Landroid/os/HandlerThread;-><init>(Ljava/lang/String;)V

    iput-object v0, p0, Lcom/kochava/base/h;->m:Landroid/os/HandlerThread;

    invoke-static {}, Ljava/util/UUID;->randomUUID()Ljava/util/UUID;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/UUID;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x0

    const/4 v2, 0x5

    invoke-virtual {v0, v1, v2}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/kochava/base/h;->n:Ljava/lang/String;

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v2

    iput-wide v2, p0, Lcom/kochava/base/h;->p:J

    iput v1, p0, Lcom/kochava/base/h;->r:I

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v2

    iput-wide v2, p0, Lcom/kochava/base/h;->s:J

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/h;->t:Ljava/lang/Object;

    iput-object p1, p0, Lcom/kochava/base/h;->a:Landroid/content/Context;

    iput-object p2, p0, Lcom/kochava/base/h;->h:Ljava/lang/Runnable;

    iput-object p3, p0, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    iput-object p4, p0, Lcom/kochava/base/h;->c:Lorg/json/JSONObject;

    iput-object p5, p0, Lcom/kochava/base/h;->e:Lcom/kochava/base/AttributionListener;

    iput-object p6, p0, Lcom/kochava/base/h;->f:Lcom/kochava/base/AttributionUpdateListener;

    iput-object p7, p0, Lcom/kochava/base/h;->g:Lcom/kochava/base/ConsentStatusChangeListener;

    iput-boolean p8, p0, Lcom/kochava/base/h;->o:Z

    new-instance p2, Lcom/kochava/base/d;

    invoke-direct {p2, p1, p8}, Lcom/kochava/base/d;-><init>(Landroid/content/Context;Z)V

    iput-object p2, p0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    new-instance p1, Lcom/kochava/base/h$1;

    invoke-direct {p1, p0}, Lcom/kochava/base/h$1;-><init>(Lcom/kochava/base/h;)V

    iget-object p2, p0, Lcom/kochava/base/h;->l:Landroid/os/HandlerThread;

    invoke-virtual {p2, p1}, Landroid/os/HandlerThread;->setUncaughtExceptionHandler(Ljava/lang/Thread$UncaughtExceptionHandler;)V

    iget-object p2, p0, Lcom/kochava/base/h;->m:Landroid/os/HandlerThread;

    invoke-virtual {p2, p1}, Landroid/os/HandlerThread;->setUncaughtExceptionHandler(Ljava/lang/Thread$UncaughtExceptionHandler;)V

    iget-object p1, p0, Lcom/kochava/base/h;->l:Landroid/os/HandlerThread;

    invoke-virtual {p1}, Landroid/os/HandlerThread;->start()V

    iget-object p1, p0, Lcom/kochava/base/h;->m:Landroid/os/HandlerThread;

    invoke-virtual {p1}, Landroid/os/HandlerThread;->start()V

    new-instance p1, Landroid/os/Handler;

    iget-object p2, p0, Lcom/kochava/base/h;->l:Landroid/os/HandlerThread;

    invoke-virtual {p2}, Landroid/os/HandlerThread;->getLooper()Landroid/os/Looper;

    move-result-object p2

    invoke-direct {p1, p2}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object p1, p0, Lcom/kochava/base/h;->j:Landroid/os/Handler;

    new-instance p1, Landroid/os/Handler;

    iget-object p2, p0, Lcom/kochava/base/h;->m:Landroid/os/HandlerThread;

    invoke-virtual {p2}, Landroid/os/HandlerThread;->getLooper()Landroid/os/Looper;

    move-result-object p2

    invoke-direct {p1, p2}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object p1, p0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object p1, p0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string p2, "kochava_device_id"

    invoke-virtual {p1, p2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    if-nez p1, :cond_a0

    iget-object p1, p0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string p2, "kvinit_wait"

    invoke-virtual {p1, p2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    if-nez p1, :cond_a0

    const/4 v1, 0x1

    :cond_a0
    iput-boolean v1, p0, Lcom/kochava/base/h;->q:Z

    return-void
.end method


# virtual methods
.method final a(Ljava/lang/Runnable;)V
    .registers 3
    .param p1    # Ljava/lang/Runnable;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    iget-object v0, p0, Lcom/kochava/base/h;->j:Landroid/os/Handler;

    invoke-virtual {v0, p1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void
.end method

.method final a(Ljava/lang/Runnable;J)V
    .registers 5
    .param p1    # Ljava/lang/Runnable;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    iget-object v0, p0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    invoke-virtual {v0, p1, p2, p3}, Landroid/os/Handler;->postDelayed(Ljava/lang/Runnable;J)Z

    return-void
.end method

.method final a(Ljava/lang/Runnable;Z)V
    .registers 3
    .param p1    # Ljava/lang/Runnable;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    if-eqz p2, :cond_8

    iget-object p2, p0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    invoke-virtual {p2, p1}, Landroid/os/Handler;->postAtFrontOfQueue(Ljava/lang/Runnable;)Z

    goto :goto_d

    :cond_8
    iget-object p2, p0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    invoke-virtual {p2, p1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    :goto_d
    return-void
.end method

.method final a()Z
    .registers 2
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-object v0, p0, Lcom/kochava/base/h;->t:Ljava/lang/Object;

    if-eqz v0, :cond_6

    const/4 v0, 0x1

    goto :goto_7

    :cond_6
    const/4 v0, 0x0

    :goto_7
    return v0
.end method

.method final b()V
    .registers 3

    iget-object v0, p0, Lcom/kochava/base/h;->t:Ljava/lang/Object;

    if-eqz v0, :cond_e

    iget-object v0, p0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object v1, p0, Lcom/kochava/base/h;->t:Ljava/lang/Object;

    invoke-virtual {v0, v1}, Landroid/os/Handler;->removeCallbacksAndMessages(Ljava/lang/Object;)V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/h;->t:Ljava/lang/Object;

    :cond_e
    return-void
.end method

.method final b(Ljava/lang/Runnable;J)V
    .registers 8
    .param p1    # Ljava/lang/Runnable;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    iput-object v0, p0, Lcom/kochava/base/h;->t:Ljava/lang/Object;

    iget-object v0, p0, Lcom/kochava/base/h;->k:Landroid/os/Handler;

    iget-object v1, p0, Lcom/kochava/base/h;->t:Ljava/lang/Object;

    invoke-static {}, Landroid/os/SystemClock;->uptimeMillis()J

    move-result-wide v2

    add-long/2addr v2, p2

    invoke-virtual {v0, p1, v1, v2, v3}, Landroid/os/Handler;->postAtTime(Ljava/lang/Runnable;Ljava/lang/Object;J)Z

    return-void
.end method

###### Class com.kochava.base.h.AnonymousClass1 (com.kochava.base.h$1)
.class Lcom/kochava/base/h$1;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Thread$UncaughtExceptionHandler;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/kochava/base/h;-><init>(Landroid/content/Context;Ljava/lang/Runnable;Lcom/kochava/base/b;Lorg/json/JSONObject;Lcom/kochava/base/AttributionListener;Lcom/kochava/base/AttributionUpdateListener;Lcom/kochava/base/ConsentStatusChangeListener;Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/kochava/base/h;


# direct methods
.method constructor <init>(Lcom/kochava/base/h;)V
    .registers 2

    iput-object p1, p0, Lcom/kochava/base/h$1;->a:Lcom/kochava/base/h;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final uncaughtException(Ljava/lang/Thread;Ljava/lang/Throwable;)V
    .registers 7
    .param p1    # Ljava/lang/Thread;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/Throwable;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string p1, "STT"

    const-string v0, "uncaughtExcep"

    const/4 v1, 0x2

    new-array v1, v1, [Ljava/lang/Object;

    const-string v2, "Critical Error: Shutting Down"

    const/4 v3, 0x0

    aput-object v2, v1, v3

    const/4 v2, 0x1

    aput-object p2, v1, v2

    invoke-static {v2, p1, v0, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-static {}, Lcom/kochava/base/Tracker;->unConfigure()V

    return-void
.end method
