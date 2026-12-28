###### Class com.unity3d.player.o (com.unity3d.player.o)
.class final Lcom/unity3d/player/o;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity3d/player/o$a;
    }
.end annotation


# instance fields
.field private a:Lcom/unity3d/player/UnityPlayer;

.field private b:Landroid/content/Context;

.field private c:Lcom/unity3d/player/o$a;

.field private final d:Ljava/util/concurrent/Semaphore;

.field private final e:Ljava/util/concurrent/locks/Lock;

.field private f:Lcom/unity3d/player/n;

.field private g:I

.field private h:Z

.field private i:Z


# direct methods
.method constructor <init>(Lcom/unity3d/player/UnityPlayer;)V
    .registers 5

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/unity3d/player/o;->a:Lcom/unity3d/player/UnityPlayer;

    iput-object v0, p0, Lcom/unity3d/player/o;->b:Landroid/content/Context;

    new-instance v1, Ljava/util/concurrent/Semaphore;

    const/4 v2, 0x0

    invoke-direct {v1, v2}, Ljava/util/concurrent/Semaphore;-><init>(I)V

    iput-object v1, p0, Lcom/unity3d/player/o;->d:Ljava/util/concurrent/Semaphore;

    new-instance v1, Ljava/util/concurrent/locks/ReentrantLock;

    invoke-direct {v1}, Ljava/util/concurrent/locks/ReentrantLock;-><init>()V

    iput-object v1, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    iput-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    const/4 v0, 0x2

    iput v0, p0, Lcom/unity3d/player/o;->g:I

    iput-boolean v2, p0, Lcom/unity3d/player/o;->h:Z

    iput-boolean v2, p0, Lcom/unity3d/player/o;->i:Z

    iput-object p1, p0, Lcom/unity3d/player/o;->a:Lcom/unity3d/player/UnityPlayer;

    return-void
.end method

.method static synthetic a(Lcom/unity3d/player/o;I)I
    .registers 2

    iput p1, p0, Lcom/unity3d/player/o;->g:I

    return p1
.end method

.method static synthetic a(Lcom/unity3d/player/o;)Lcom/unity3d/player/n;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    return-object p0
.end method

.method static synthetic a(Lcom/unity3d/player/o;Lcom/unity3d/player/n;)Lcom/unity3d/player/n;
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    return-object p1
.end method

.method static synthetic b(Lcom/unity3d/player/o;)Ljava/util/concurrent/Semaphore;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/o;->d:Ljava/util/concurrent/Semaphore;

    return-object p0
.end method

.method static synthetic c(Lcom/unity3d/player/o;)Landroid/content/Context;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/o;->b:Landroid/content/Context;

    return-object p0
.end method

.method static synthetic d(Lcom/unity3d/player/o;)Ljava/util/concurrent/locks/Lock;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    return-object p0
.end method

.method private d()V
    .registers 3

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    if-eqz v0, :cond_1f

    iget-object v0, p0, Lcom/unity3d/player/o;->a:Lcom/unity3d/player/UnityPlayer;

    iget-object v1, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    invoke-virtual {v0, v1}, Lcom/unity3d/player/UnityPlayer;->removeViewFromPlayer(Landroid/view/View;)V

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/o;->i:Z

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    invoke-virtual {v0}, Lcom/unity3d/player/n;->destroyPlayer()V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    iget-object v0, p0, Lcom/unity3d/player/o;->c:Lcom/unity3d/player/o$a;

    if-eqz v0, :cond_1f

    iget-object v0, p0, Lcom/unity3d/player/o;->c:Lcom/unity3d/player/o$a;

    invoke-interface {v0}, Lcom/unity3d/player/o$a;->a()V

    :cond_1f
    return-void
.end method

.method static synthetic e(Lcom/unity3d/player/o;)Z
    .registers 1

    iget-boolean p0, p0, Lcom/unity3d/player/o;->i:Z

    return p0
.end method

.method static synthetic f(Lcom/unity3d/player/o;)V
    .registers 1

    invoke-direct {p0}, Lcom/unity3d/player/o;->d()V

    return-void
.end method

.method static synthetic g(Lcom/unity3d/player/o;)Lcom/unity3d/player/UnityPlayer;
    .registers 1

    iget-object p0, p0, Lcom/unity3d/player/o;->a:Lcom/unity3d/player/UnityPlayer;

    return-object p0
.end method

.method static synthetic h(Lcom/unity3d/player/o;)Z
    .registers 2

    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/unity3d/player/o;->i:Z

    return v0
.end method


# virtual methods
.method public final a()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->lock()V

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    if-eqz v0, :cond_28

    iget v0, p0, Lcom/unity3d/player/o;->g:I

    if-nez v0, :cond_13

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    invoke-virtual {v0}, Lcom/unity3d/player/n;->CancelOnPrepare()V

    goto :goto_28

    :cond_13
    iget-boolean v0, p0, Lcom/unity3d/player/o;->i:Z

    if-eqz v0, :cond_28

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    invoke-virtual {v0}, Lcom/unity3d/player/n;->a()Z

    move-result v0

    iput-boolean v0, p0, Lcom/unity3d/player/o;->h:Z

    iget-boolean v0, p0, Lcom/unity3d/player/o;->h:Z

    if-nez v0, :cond_28

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    invoke-virtual {v0}, Lcom/unity3d/player/n;->pause()V

    :cond_28
    :goto_28
    iget-object v0, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->unlock()V

    return-void
.end method

.method public final a(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/o$a;)Z
    .registers 26

    move-object v11, p0

    iget-object v0, v11, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->lock()V

    move-object/from16 v0, p11

    iput-object v0, v11, Lcom/unity3d/player/o;->c:Lcom/unity3d/player/o$a;

    move-object v0, p1

    iput-object v0, v11, Lcom/unity3d/player/o;->b:Landroid/content/Context;

    iget-object v0, v11, Lcom/unity3d/player/o;->d:Ljava/util/concurrent/Semaphore;

    invoke-virtual {v0}, Ljava/util/concurrent/Semaphore;->drainPermits()I

    const/4 v12, 0x2

    iput v12, v11, Lcom/unity3d/player/o;->g:I

    new-instance v13, Lcom/unity3d/player/o$1;

    move-object v0, v13

    move-object v1, p0

    move-object/from16 v2, p2

    move/from16 v3, p3

    move/from16 v4, p4

    move/from16 v5, p5

    move/from16 v6, p6

    move-wide/from16 v7, p7

    move-wide/from16 v9, p9

    invoke-direct/range {v0 .. v10}, Lcom/unity3d/player/o$1;-><init>(Lcom/unity3d/player/o;Ljava/lang/String;IIIZJJ)V

    invoke-virtual {p0, v13}, Lcom/unity3d/player/o;->runOnUiThread(Ljava/lang/Runnable;)V

    const/4 v0, 0x0

    :try_start_2e
    iget-object v1, v11, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v1}, Ljava/util/concurrent/locks/Lock;->unlock()V

    iget-object v1, v11, Lcom/unity3d/player/o;->d:Ljava/util/concurrent/Semaphore;

    invoke-virtual {v1}, Ljava/util/concurrent/Semaphore;->acquire()V

    iget-object v1, v11, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v1}, Ljava/util/concurrent/locks/Lock;->lock()V

    iget v1, v11, Lcom/unity3d/player/o;->g:I
    :try_end_3f
    .catch Ljava/lang/InterruptedException; {:try_start_2e .. :try_end_3f} :catch_42

    if-eq v1, v12, :cond_42

    const/4 v0, 0x1

    :catch_42
    :cond_42
    new-instance v1, Lcom/unity3d/player/o$2;

    invoke-direct {v1, p0}, Lcom/unity3d/player/o$2;-><init>(Lcom/unity3d/player/o;)V

    invoke-virtual {p0, v1}, Lcom/unity3d/player/o;->runOnUiThread(Ljava/lang/Runnable;)V

    if-eqz v0, :cond_57

    iget v1, v11, Lcom/unity3d/player/o;->g:I

    const/4 v2, 0x3

    if-eq v1, v2, :cond_57

    new-instance v1, Lcom/unity3d/player/o$3;

    invoke-direct {v1, p0}, Lcom/unity3d/player/o$3;-><init>(Lcom/unity3d/player/o;)V

    goto :goto_5c

    :cond_57
    new-instance v1, Lcom/unity3d/player/o$4;

    invoke-direct {v1, p0}, Lcom/unity3d/player/o$4;-><init>(Lcom/unity3d/player/o;)V

    :goto_5c
    invoke-virtual {p0, v1}, Lcom/unity3d/player/o;->runOnUiThread(Ljava/lang/Runnable;)V

    iget-object v1, v11, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v1}, Ljava/util/concurrent/locks/Lock;->unlock()V

    return v0
.end method

.method public final b()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->lock()V

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    if-eqz v0, :cond_16

    iget-boolean v0, p0, Lcom/unity3d/player/o;->i:Z

    if-eqz v0, :cond_16

    iget-boolean v0, p0, Lcom/unity3d/player/o;->h:Z

    if-nez v0, :cond_16

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    invoke-virtual {v0}, Lcom/unity3d/player/n;->start()V

    :cond_16
    iget-object v0, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->unlock()V

    return-void
.end method

.method public final c()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->lock()V

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    if-eqz v0, :cond_e

    iget-object v0, p0, Lcom/unity3d/player/o;->f:Lcom/unity3d/player/n;

    invoke-virtual {v0}, Lcom/unity3d/player/n;->updateVideoLayout()V

    :cond_e
    iget-object v0, p0, Lcom/unity3d/player/o;->e:Ljava/util/concurrent/locks/Lock;

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->unlock()V

    return-void
.end method

.method protected final runOnUiThread(Ljava/lang/Runnable;)V
    .registers 3

    iget-object v0, p0, Lcom/unity3d/player/o;->b:Landroid/content/Context;

    instance-of v0, v0, Landroid/app/Activity;

    if-eqz v0, :cond_e

    iget-object v0, p0, Lcom/unity3d/player/o;->b:Landroid/content/Context;

    check-cast v0, Landroid/app/Activity;

    invoke-virtual {v0, p1}, Landroid/app/Activity;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void

    :cond_e
    const/4 p1, 0x5

    const-string v0, "Not running from an Activity; Ignoring execution request..."

    invoke-static {p1, v0}, Lcom/unity3d/player/e;->Log(ILjava/lang/String;)V

    return-void
.end method

###### Class com.unity3d.player.o.AnonymousClass1 (com.unity3d.player.o$1)
.class final Lcom/unity3d/player/o$1;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/o;->a(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/o$a;)Z
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Ljava/lang/String;

.field final synthetic b:I

.field final synthetic c:I

.field final synthetic d:I

.field final synthetic e:Z

.field final synthetic f:J

.field final synthetic g:J

.field final synthetic h:Lcom/unity3d/player/o;


# direct methods
.method constructor <init>(Lcom/unity3d/player/o;Ljava/lang/String;IIIZJJ)V
    .registers 11

    iput-object p1, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    iput-object p2, p0, Lcom/unity3d/player/o$1;->a:Ljava/lang/String;

    iput p3, p0, Lcom/unity3d/player/o$1;->b:I

    iput p4, p0, Lcom/unity3d/player/o$1;->c:I

    iput p5, p0, Lcom/unity3d/player/o$1;->d:I

    iput-boolean p6, p0, Lcom/unity3d/player/o$1;->e:Z

    iput-wide p7, p0, Lcom/unity3d/player/o$1;->f:J

    iput-wide p9, p0, Lcom/unity3d/player/o$1;->g:J

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 15

    iget-object v0, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;)Lcom/unity3d/player/n;

    move-result-object v0

    if-eqz v0, :cond_1e

    const/4 v0, 0x5

    const-string v1, "Video already playing"

    invoke-static {v0, v1}, Lcom/unity3d/player/e;->Log(ILjava/lang/String;)V

    iget-object v0, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    const/4 v1, 0x2

    invoke-static {v0, v1}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;I)I

    iget-object v0, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->b(Lcom/unity3d/player/o;)Ljava/util/concurrent/Semaphore;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/concurrent/Semaphore;->release()V

    return-void

    :cond_1e
    iget-object v0, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    new-instance v13, Lcom/unity3d/player/n;

    iget-object v1, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v1}, Lcom/unity3d/player/o;->c(Lcom/unity3d/player/o;)Landroid/content/Context;

    move-result-object v2

    iget-object v3, p0, Lcom/unity3d/player/o$1;->a:Ljava/lang/String;

    iget v4, p0, Lcom/unity3d/player/o$1;->b:I

    iget v5, p0, Lcom/unity3d/player/o$1;->c:I

    iget v6, p0, Lcom/unity3d/player/o$1;->d:I

    iget-boolean v7, p0, Lcom/unity3d/player/o$1;->e:Z

    iget-wide v8, p0, Lcom/unity3d/player/o$1;->f:J

    iget-wide v10, p0, Lcom/unity3d/player/o$1;->g:J

    new-instance v12, Lcom/unity3d/player/o$1$1;

    invoke-direct {v12, p0}, Lcom/unity3d/player/o$1$1;-><init>(Lcom/unity3d/player/o$1;)V

    move-object v1, v13

    invoke-direct/range {v1 .. v12}, Lcom/unity3d/player/n;-><init>(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/n$a;)V

    invoke-static {v0, v13}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;Lcom/unity3d/player/n;)Lcom/unity3d/player/n;

    iget-object v0, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;)Lcom/unity3d/player/n;

    move-result-object v0

    if-eqz v0, :cond_59

    iget-object v0, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->g(Lcom/unity3d/player/o;)Lcom/unity3d/player/UnityPlayer;

    move-result-object v0

    iget-object v1, p0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v1}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;)Lcom/unity3d/player/n;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/unity3d/player/UnityPlayer;->addView(Landroid/view/View;)V

    :cond_59
    return-void
.end method

###### Class com.unity3d.player.o.AnonymousClass1.C00191 (com.unity3d.player.o$1$1)
.class final Lcom/unity3d/player/o$1$1;
.super Ljava/lang/Object;

# interfaces
.implements Lcom/unity3d/player/n$a;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/o$1;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/o$1;


# direct methods
.method constructor <init>(Lcom/unity3d/player/o$1;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final a(I)V
    .registers 4

    iget-object v0, p0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->d(Lcom/unity3d/player/o;)Ljava/util/concurrent/locks/Lock;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/concurrent/locks/Lock;->lock()V

    iget-object v0, p0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0, p1}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;I)I

    const/4 v0, 0x3

    if-ne p1, v0, :cond_2b

    iget-object v0, p0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->e(Lcom/unity3d/player/o;)Z

    move-result v0

    if-eqz v0, :cond_2b

    iget-object v0, p0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    new-instance v1, Lcom/unity3d/player/o$1$1$1;

    invoke-direct {v1, p0}, Lcom/unity3d/player/o$1$1$1;-><init>(Lcom/unity3d/player/o$1$1;)V

    invoke-virtual {v0, v1}, Lcom/unity3d/player/o;->runOnUiThread(Ljava/lang/Runnable;)V

    :cond_2b
    if-eqz p1, :cond_38

    iget-object p1, p0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object p1, p1, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {p1}, Lcom/unity3d/player/o;->b(Lcom/unity3d/player/o;)Ljava/util/concurrent/Semaphore;

    move-result-object p1

    invoke-virtual {p1}, Ljava/util/concurrent/Semaphore;->release()V

    :cond_38
    iget-object p1, p0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object p1, p1, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {p1}, Lcom/unity3d/player/o;->d(Lcom/unity3d/player/o;)Ljava/util/concurrent/locks/Lock;

    move-result-object p1

    invoke-interface {p1}, Ljava/util/concurrent/locks/Lock;->unlock()V

    return-void
.end method

###### Class com.unity3d.player.o.AnonymousClass1.C00191.RunnableC00201 (com.unity3d.player.o$1$1$1)
.class final Lcom/unity3d/player/o$1$1$1;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/o$1$1;->a(I)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/o$1$1;


# direct methods
.method constructor <init>(Lcom/unity3d/player/o$1$1;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/o$1$1$1;->a:Lcom/unity3d/player/o$1$1;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/o$1$1$1;->a:Lcom/unity3d/player/o$1$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->f(Lcom/unity3d/player/o;)V

    iget-object v0, p0, Lcom/unity3d/player/o$1$1$1;->a:Lcom/unity3d/player/o$1$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1$1;->a:Lcom/unity3d/player/o$1;

    iget-object v0, v0, Lcom/unity3d/player/o$1;->h:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->g(Lcom/unity3d/player/o;)Lcom/unity3d/player/UnityPlayer;

    move-result-object v0

    invoke-virtual {v0}, Lcom/unity3d/player/UnityPlayer;->resume()V

    return-void
.end method

###### Class com.unity3d.player.o.AnonymousClass2 (com.unity3d.player.o$2)
.class final Lcom/unity3d/player/o$2;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/o;->a(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/o$a;)Z
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/o;


# direct methods
.method constructor <init>(Lcom/unity3d/player/o;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/o$2;->a:Lcom/unity3d/player/o;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/o$2;->a:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->g(Lcom/unity3d/player/o;)Lcom/unity3d/player/UnityPlayer;

    move-result-object v0

    invoke-virtual {v0}, Lcom/unity3d/player/UnityPlayer;->pause()V

    return-void
.end method

###### Class com.unity3d.player.o.AnonymousClass3 (com.unity3d.player.o$3)
.class final Lcom/unity3d/player/o$3;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/o;->a(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/o$a;)Z
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/o;


# direct methods
.method constructor <init>(Lcom/unity3d/player/o;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/o$3;->a:Lcom/unity3d/player/o;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 4

    iget-object v0, p0, Lcom/unity3d/player/o$3;->a:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;)Lcom/unity3d/player/n;

    move-result-object v0

    if-eqz v0, :cond_26

    iget-object v0, p0, Lcom/unity3d/player/o$3;->a:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->g(Lcom/unity3d/player/o;)Lcom/unity3d/player/UnityPlayer;

    move-result-object v0

    iget-object v1, p0, Lcom/unity3d/player/o$3;->a:Lcom/unity3d/player/o;

    invoke-static {v1}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;)Lcom/unity3d/player/n;

    move-result-object v1

    const/4 v2, 0x1

    invoke-virtual {v0, v1, v2}, Lcom/unity3d/player/UnityPlayer;->addViewToPlayer(Landroid/view/View;Z)Z

    iget-object v0, p0, Lcom/unity3d/player/o$3;->a:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->h(Lcom/unity3d/player/o;)Z

    iget-object v0, p0, Lcom/unity3d/player/o$3;->a:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->a(Lcom/unity3d/player/o;)Lcom/unity3d/player/n;

    move-result-object v0

    invoke-virtual {v0}, Lcom/unity3d/player/n;->requestFocus()Z

    :cond_26
    return-void
.end method

###### Class com.unity3d.player.o.AnonymousClass4 (com.unity3d.player.o$4)
.class final Lcom/unity3d/player/o$4;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/o;->a(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/o$a;)Z
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/o;


# direct methods
.method constructor <init>(Lcom/unity3d/player/o;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/o$4;->a:Lcom/unity3d/player/o;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/o$4;->a:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->f(Lcom/unity3d/player/o;)V

    iget-object v0, p0, Lcom/unity3d/player/o$4;->a:Lcom/unity3d/player/o;

    invoke-static {v0}, Lcom/unity3d/player/o;->g(Lcom/unity3d/player/o;)Lcom/unity3d/player/UnityPlayer;

    move-result-object v0

    invoke-virtual {v0}, Lcom/unity3d/player/UnityPlayer;->resume()V

    return-void
.end method

###### Class com.unity3d.player.o.a (com.unity3d.player.o$a)
.class public interface abstract Lcom/unity3d/player/o$a;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/o;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "a"
.end annotation


# virtual methods
.method public abstract a()V
.end method
