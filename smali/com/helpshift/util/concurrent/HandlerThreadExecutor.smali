###### Class com.helpshift.util.concurrent.HandlerThreadExecutor (com.helpshift.util.concurrent.HandlerThreadExecutor)
.class public Lcom/helpshift/util/concurrent/HandlerThreadExecutor;
.super Ljava/lang/Object;
.source "HandlerThreadExecutor.java"

# interfaces
.implements Lcom/helpshift/util/concurrent/ApiExecutor;


# instance fields
.field private handler:Landroid/os/Handler;

.field private final syncLock:Ljava/lang/Object;

.field uiHandler:Landroid/os/Handler;


# direct methods
.method public constructor <init>(Ljava/lang/String;)V
    .registers 3

    .line 13
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 9
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    iput-object v0, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->syncLock:Ljava/lang/Object;

    .line 14
    new-instance v0, Landroid/os/HandlerThread;

    invoke-direct {v0, p1}, Landroid/os/HandlerThread;-><init>(Ljava/lang/String;)V

    .line 15
    invoke-virtual {v0}, Landroid/os/HandlerThread;->start()V

    .line 16
    new-instance p1, Landroid/os/Handler;

    invoke-virtual {v0}, Landroid/os/HandlerThread;->getLooper()Landroid/os/Looper;

    move-result-object v0

    invoke-direct {p1, v0}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object p1, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->handler:Landroid/os/Handler;

    .line 17
    new-instance p1, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v0

    invoke-direct {p1, v0}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    iput-object p1, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->uiHandler:Landroid/os/Handler;

    return-void
.end method


# virtual methods
.method public awaitForSyncExecution()V
    .registers 2

    .line 47
    new-instance v0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$2;

    invoke-direct {v0, p0}, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$2;-><init>(Lcom/helpshift/util/concurrent/HandlerThreadExecutor;)V

    invoke-virtual {p0, v0}, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->runSync(Ljava/lang/Runnable;)V

    return-void
.end method

.method public runAsync(Ljava/lang/Runnable;)V
    .registers 3

    .line 22
    iget-object v0, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->handler:Landroid/os/Handler;

    invoke-virtual {v0, p1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void
.end method

.method public runOnUiThread(Ljava/lang/Runnable;)V
    .registers 3

    .line 37
    new-instance v0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$1;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$1;-><init>(Lcom/helpshift/util/concurrent/HandlerThreadExecutor;Ljava/lang/Runnable;)V

    invoke-virtual {p0, v0}, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->runAsync(Ljava/lang/Runnable;)V

    return-void
.end method

.method public runSync(Ljava/lang/Runnable;)V
    .registers 4

    .line 28
    new-instance v0, Lcom/helpshift/util/concurrent/NotifyingRunnable;

    invoke-direct {v0, p1}, Lcom/helpshift/util/concurrent/NotifyingRunnable;-><init>(Ljava/lang/Runnable;)V

    .line 29
    iget-object p1, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->syncLock:Ljava/lang/Object;

    monitor-enter p1

    .line 30
    :try_start_8
    iget-object v1, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->handler:Landroid/os/Handler;

    invoke-virtual {v1, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    .line 31
    invoke-virtual {v0}, Lcom/helpshift/util/concurrent/NotifyingRunnable;->waitForCompletion()V

    .line 32
    monitor-exit p1

    return-void

    :catchall_12
    move-exception v0

    monitor-exit p1
    :try_end_14
    .catchall {:try_start_8 .. :try_end_14} :catchall_12

    throw v0
.end method

###### Class com.helpshift.util.concurrent.HandlerThreadExecutor.AnonymousClass1 (com.helpshift.util.concurrent.HandlerThreadExecutor$1)
.class Lcom/helpshift/util/concurrent/HandlerThreadExecutor$1;
.super Ljava/lang/Object;
.source "HandlerThreadExecutor.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->runOnUiThread(Ljava/lang/Runnable;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/util/concurrent/HandlerThreadExecutor;

.field final synthetic val$r:Ljava/lang/Runnable;


# direct methods
.method constructor <init>(Lcom/helpshift/util/concurrent/HandlerThreadExecutor;Ljava/lang/Runnable;)V
    .registers 3

    .line 37
    iput-object p1, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$1;->this$0:Lcom/helpshift/util/concurrent/HandlerThreadExecutor;

    iput-object p2, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$1;->val$r:Ljava/lang/Runnable;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 40
    iget-object v0, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$1;->this$0:Lcom/helpshift/util/concurrent/HandlerThreadExecutor;

    iget-object v0, v0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->uiHandler:Landroid/os/Handler;

    iget-object v1, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$1;->val$r:Ljava/lang/Runnable;

    invoke-virtual {v0, v1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void
.end method

###### Class com.helpshift.util.concurrent.HandlerThreadExecutor.AnonymousClass2 (com.helpshift.util.concurrent.HandlerThreadExecutor$2)
.class Lcom/helpshift/util/concurrent/HandlerThreadExecutor$2;
.super Ljava/lang/Object;
.source "HandlerThreadExecutor.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/util/concurrent/HandlerThreadExecutor;->awaitForSyncExecution()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/util/concurrent/HandlerThreadExecutor;


# direct methods
.method constructor <init>(Lcom/helpshift/util/concurrent/HandlerThreadExecutor;)V
    .registers 2

    .line 47
    iput-object p1, p0, Lcom/helpshift/util/concurrent/HandlerThreadExecutor$2;->this$0:Lcom/helpshift/util/concurrent/HandlerThreadExecutor;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 1

    return-void
.end method
