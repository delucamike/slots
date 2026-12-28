###### Class com.helpshift.util.concurrent.NotifyingRunnable (com.helpshift.util.concurrent.NotifyingRunnable)
.class public Lcom/helpshift/util/concurrent/NotifyingRunnable;
.super Ljava/lang/Object;
.source "NotifyingRunnable.java"

# interfaces
.implements Ljava/lang/Runnable;


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_NotiRunnable"


# instance fields
.field private isFinished:Z

.field private final runnable:Ljava/lang/Runnable;

.field private final syncLock:Ljava/lang/Object;


# direct methods
.method constructor <init>(Ljava/lang/Runnable;)V
    .registers 3

    .line 11
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 8
    new-instance v0, Ljava/lang/Object;

    invoke-direct {v0}, Ljava/lang/Object;-><init>()V

    iput-object v0, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->syncLock:Ljava/lang/Object;

    .line 12
    iput-object p1, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->runnable:Ljava/lang/Runnable;

    return-void
.end method


# virtual methods
.method public run()V
    .registers 4

    .line 32
    iget-object v0, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->syncLock:Ljava/lang/Object;

    monitor-enter v0

    const/4 v1, 0x1

    .line 34
    :try_start_4
    iget-object v2, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->runnable:Ljava/lang/Runnable;

    invoke-interface {v2}, Ljava/lang/Runnable;->run()V
    :try_end_9
    .catchall {:try_start_4 .. :try_end_9} :catchall_12

    .line 37
    :try_start_9
    iput-boolean v1, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->isFinished:Z

    .line 38
    iget-object v1, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->syncLock:Ljava/lang/Object;

    invoke-virtual {v1}, Ljava/lang/Object;->notifyAll()V

    .line 40
    monitor-exit v0

    return-void

    :catchall_12
    move-exception v2

    .line 37
    iput-boolean v1, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->isFinished:Z

    .line 38
    iget-object v1, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->syncLock:Ljava/lang/Object;

    invoke-virtual {v1}, Ljava/lang/Object;->notifyAll()V

    .line 39
    throw v2

    :catchall_1b
    move-exception v1

    .line 40
    monitor-exit v0
    :try_end_1d
    .catchall {:try_start_9 .. :try_end_1d} :catchall_1b

    throw v1
.end method

.method public waitForCompletion()V
    .registers 5

    .line 17
    iget-object v0, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->syncLock:Ljava/lang/Object;

    monitor-enter v0

    .line 19
    :try_start_3
    iget-boolean v1, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->isFinished:Z

    if-nez v1, :cond_1e

    .line 20
    iget-object v1, p0, Lcom/helpshift/util/concurrent/NotifyingRunnable;->syncLock:Ljava/lang/Object;

    invoke-virtual {v1}, Ljava/lang/Object;->wait()V
    :try_end_c
    .catch Ljava/lang/InterruptedException; {:try_start_3 .. :try_end_c} :catch_f
    .catchall {:try_start_3 .. :try_end_c} :catchall_d

    goto :goto_1e

    :catchall_d
    move-exception v1

    goto :goto_20

    :catch_f
    move-exception v1

    :try_start_10
    const-string v2, "Helpshift_NotiRunnable"

    const-string v3, "Exception in NotifyingRunnable"

    .line 24
    invoke-static {v2, v3, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 25
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/Thread;->interrupt()V

    .line 27
    :cond_1e
    :goto_1e
    monitor-exit v0

    return-void

    :goto_20
    monitor-exit v0
    :try_end_21
    .catchall {:try_start_10 .. :try_end_21} :catchall_d

    throw v1
.end method
