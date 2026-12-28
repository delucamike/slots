###### Class com.helpshift.common.domain.BackgroundDelayedThreader (com.helpshift.common.domain.BackgroundDelayedThreader)
.class Lcom/helpshift/common/domain/BackgroundDelayedThreader;
.super Ljava/lang/Object;
.source "BackgroundDelayedThreader.java"

# interfaces
.implements Lcom/helpshift/common/domain/DelayedThreader;


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_CoreDelayTh"


# instance fields
.field final service:Ljava/util/concurrent/ScheduledExecutorService;


# direct methods
.method constructor <init>(Ljava/util/concurrent/ScheduledExecutorService;)V
    .registers 2

    .line 18
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 19
    iput-object p1, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader;->service:Ljava/util/concurrent/ScheduledExecutorService;

    return-void
.end method


# virtual methods
.method public thread(Lcom/helpshift/common/domain/F;J)Lcom/helpshift/common/domain/F;
    .registers 5

    .line 24
    new-instance v0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;

    invoke-direct {v0, p0, p1, p2, p3}, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;-><init>(Lcom/helpshift/common/domain/BackgroundDelayedThreader;Lcom/helpshift/common/domain/F;J)V

    return-object v0
.end method

###### Class com.helpshift.common.domain.BackgroundDelayedThreader.AnonymousClass1 (com.helpshift.common.domain.BackgroundDelayedThreader$1)
.class Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;
.super Lcom/helpshift/common/domain/F;
.source "BackgroundDelayedThreader.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/domain/BackgroundDelayedThreader;->thread(Lcom/helpshift/common/domain/F;J)Lcom/helpshift/common/domain/F;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/domain/BackgroundDelayedThreader;

.field final synthetic val$delayInMillis:J

.field final synthetic val$f:Lcom/helpshift/common/domain/F;


# direct methods
.method constructor <init>(Lcom/helpshift/common/domain/BackgroundDelayedThreader;Lcom/helpshift/common/domain/F;J)V
    .registers 5

    .line 24
    iput-object p1, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->this$0:Lcom/helpshift/common/domain/BackgroundDelayedThreader;

    iput-object p2, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    iput-wide p3, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->val$delayInMillis:J

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 6

    .line 27
    iget-object v0, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    new-instance v1, Ljava/lang/Throwable;

    invoke-direct {v1}, Ljava/lang/Throwable;-><init>()V

    iput-object v1, v0, Lcom/helpshift/common/domain/F;->cause:Ljava/lang/Throwable;

    .line 29
    :try_start_9
    iget-object v0, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->this$0:Lcom/helpshift/common/domain/BackgroundDelayedThreader;

    iget-object v0, v0, Lcom/helpshift/common/domain/BackgroundDelayedThreader;->service:Ljava/util/concurrent/ScheduledExecutorService;

    new-instance v1, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1$1;

    invoke-direct {v1, p0}, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1$1;-><init>(Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;)V

    iget-wide v2, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->val$delayInMillis:J

    sget-object v4, Ljava/util/concurrent/TimeUnit;->MILLISECONDS:Ljava/util/concurrent/TimeUnit;

    invoke-interface {v0, v1, v2, v3, v4}, Ljava/util/concurrent/ScheduledExecutorService;->schedule(Ljava/lang/Runnable;JLjava/util/concurrent/TimeUnit;)Ljava/util/concurrent/ScheduledFuture;
    :try_end_19
    .catch Ljava/util/concurrent/RejectedExecutionException; {:try_start_9 .. :try_end_19} :catch_1a

    goto :goto_22

    :catch_1a
    move-exception v0

    const-string v1, "Helpshift_CoreDelayTh"

    const-string v2, "Rejected execution of task in BackgroundDelayedThreader"

    .line 56
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_22
    return-void
.end method

###### Class com.helpshift.common.domain.BackgroundDelayedThreader.AnonymousClass1.RunnableC00081 (com.helpshift.common.domain.BackgroundDelayedThreader$1$1)
.class Lcom/helpshift/common/domain/BackgroundDelayedThreader$1$1;
.super Ljava/lang/Object;
.source "BackgroundDelayedThreader.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->f()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;


# direct methods
.method constructor <init>(Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;)V
    .registers 2

    .line 29
    iput-object p1, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 8

    const/4 v0, 0x2

    const/4 v1, 0x1

    const/4 v2, 0x0

    .line 33
    :try_start_3
    iget-object v3, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;

    iget-object v3, v3, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    invoke-virtual {v3}, Lcom/helpshift/common/domain/F;->f()V
    :try_end_a
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_3 .. :try_end_a} :catch_22
    .catch Ljava/lang/Exception; {:try_start_3 .. :try_end_a} :catch_b

    goto :goto_5c

    :catch_b
    move-exception v3

    const-string v4, "Caught unhandled exception inside BackgroundThreader"

    const-string v5, "Helpshift_CoreDelayTh"

    .line 50
    new-array v0, v0, [Ljava/lang/Throwable;

    aput-object v3, v0, v2

    iget-object v3, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;

    iget-object v3, v3, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    iget-object v3, v3, Lcom/helpshift/common/domain/F;->cause:Ljava/lang/Throwable;

    aput-object v3, v0, v1

    new-array v1, v2, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v5, v4, v0, v1}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_5c

    :catch_22
    move-exception v3

    .line 36
    invoke-virtual {v3}, Lcom/helpshift/common/exception/RootAPIException;->shouldLog()Z

    move-result v4

    if-eqz v4, :cond_5c

    const/4 v4, 0x0

    .line 38
    iget-object v5, v3, Lcom/helpshift/common/exception/RootAPIException;->message:Ljava/lang/String;

    if-nez v5, :cond_31

    const-string v5, ""

    goto :goto_33

    :cond_31
    iget-object v5, v3, Lcom/helpshift/common/exception/RootAPIException;->message:Ljava/lang/String;

    .line 39
    :goto_33
    iget-object v6, v3, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    instance-of v6, v6, Lcom/helpshift/common/exception/NetworkException;

    if-eqz v6, :cond_45

    .line 40
    iget-object v4, v3, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    check-cast v4, Lcom/helpshift/common/exception/NetworkException;

    iget-object v4, v4, Lcom/helpshift/common/exception/NetworkException;->route:Ljava/lang/String;

    const-string v6, "route"

    .line 41
    invoke-static {v6, v4}, Lcom/helpshift/logger/logmodels/LogExtrasModelProvider;->fromString(Ljava/lang/String;Ljava/lang/String;)Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    move-result-object v4

    :cond_45
    const-string v6, "Helpshift_CoreDelayTh"

    .line 43
    new-array v0, v0, [Ljava/lang/Throwable;

    iget-object v3, v3, Lcom/helpshift/common/exception/RootAPIException;->exception:Ljava/lang/Exception;

    aput-object v3, v0, v2

    iget-object v3, p0, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;

    iget-object v3, v3, Lcom/helpshift/common/domain/BackgroundDelayedThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    iget-object v3, v3, Lcom/helpshift/common/domain/F;->cause:Ljava/lang/Throwable;

    aput-object v3, v0, v1

    new-array v1, v1, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    aput-object v4, v1, v2

    invoke-static {v6, v5, v0, v1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    :cond_5c
    :goto_5c
    return-void
.end method
