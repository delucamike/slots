###### Class com.helpshift.common.domain.BackgroundThreader (com.helpshift.common.domain.BackgroundThreader)
.class Lcom/helpshift/common/domain/BackgroundThreader;
.super Ljava/lang/Object;
.source "BackgroundThreader.java"

# interfaces
.implements Lcom/helpshift/common/domain/Threader;


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_CoreBgTh"


# instance fields
.field final service:Ljava/util/concurrent/ExecutorService;


# direct methods
.method constructor <init>(Ljava/util/concurrent/ExecutorService;)V
    .registers 2

    .line 26
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 27
    iput-object p1, p0, Lcom/helpshift/common/domain/BackgroundThreader;->service:Ljava/util/concurrent/ExecutorService;

    return-void
.end method


# virtual methods
.method public thread(Lcom/helpshift/common/domain/F;)Lcom/helpshift/common/domain/F;
    .registers 3

    .line 32
    new-instance v0, Lcom/helpshift/common/domain/BackgroundThreader$1;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/common/domain/BackgroundThreader$1;-><init>(Lcom/helpshift/common/domain/BackgroundThreader;Lcom/helpshift/common/domain/F;)V

    return-object v0
.end method

###### Class com.helpshift.common.domain.BackgroundThreader.AnonymousClass1 (com.helpshift.common.domain.BackgroundThreader$1)
.class Lcom/helpshift/common/domain/BackgroundThreader$1;
.super Lcom/helpshift/common/domain/F;
.source "BackgroundThreader.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/domain/BackgroundThreader;->thread(Lcom/helpshift/common/domain/F;)Lcom/helpshift/common/domain/F;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/domain/BackgroundThreader;

.field final synthetic val$f:Lcom/helpshift/common/domain/F;


# direct methods
.method constructor <init>(Lcom/helpshift/common/domain/BackgroundThreader;Lcom/helpshift/common/domain/F;)V
    .registers 3

    .line 32
    iput-object p1, p0, Lcom/helpshift/common/domain/BackgroundThreader$1;->this$0:Lcom/helpshift/common/domain/BackgroundThreader;

    iput-object p2, p0, Lcom/helpshift/common/domain/BackgroundThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 35
    iget-object v0, p0, Lcom/helpshift/common/domain/BackgroundThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    new-instance v1, Ljava/lang/Throwable;

    invoke-direct {v1}, Ljava/lang/Throwable;-><init>()V

    iput-object v1, v0, Lcom/helpshift/common/domain/F;->cause:Ljava/lang/Throwable;

    .line 37
    :try_start_9
    iget-object v0, p0, Lcom/helpshift/common/domain/BackgroundThreader$1;->this$0:Lcom/helpshift/common/domain/BackgroundThreader;

    iget-object v0, v0, Lcom/helpshift/common/domain/BackgroundThreader;->service:Ljava/util/concurrent/ExecutorService;

    new-instance v1, Lcom/helpshift/common/domain/BackgroundThreader$1$1;

    invoke-direct {v1, p0}, Lcom/helpshift/common/domain/BackgroundThreader$1$1;-><init>(Lcom/helpshift/common/domain/BackgroundThreader$1;)V

    invoke-interface {v0, v1}, Ljava/util/concurrent/ExecutorService;->submit(Ljava/lang/Runnable;)Ljava/util/concurrent/Future;
    :try_end_15
    .catch Ljava/util/concurrent/RejectedExecutionException; {:try_start_9 .. :try_end_15} :catch_16

    goto :goto_1e

    :catch_16
    move-exception v0

    const-string v1, "Helpshift_CoreBgTh"

    const-string v2, "Rejected execution of task in BackgroundThreader"

    .line 64
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_1e
    return-void
.end method

###### Class com.helpshift.common.domain.BackgroundThreader.AnonymousClass1.RunnableC00091 (com.helpshift.common.domain.BackgroundThreader$1$1)
.class Lcom/helpshift/common/domain/BackgroundThreader$1$1;
.super Ljava/lang/Object;
.source "BackgroundThreader.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/domain/BackgroundThreader$1;->f()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/helpshift/common/domain/BackgroundThreader$1;


# direct methods
.method constructor <init>(Lcom/helpshift/common/domain/BackgroundThreader$1;)V
    .registers 2

    .line 37
    iput-object p1, p0, Lcom/helpshift/common/domain/BackgroundThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundThreader$1;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 8

    const/4 v0, 0x2

    const/4 v1, 0x1

    const/4 v2, 0x0

    .line 41
    :try_start_3
    iget-object v3, p0, Lcom/helpshift/common/domain/BackgroundThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundThreader$1;

    iget-object v3, v3, Lcom/helpshift/common/domain/BackgroundThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    invoke-virtual {v3}, Lcom/helpshift/common/domain/F;->f()V
    :try_end_a
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_3 .. :try_end_a} :catch_22
    .catch Ljava/lang/Exception; {:try_start_3 .. :try_end_a} :catch_b

    goto :goto_5c

    :catch_b
    move-exception v3

    const-string v4, "Caught unhandled exception inside BackgroundThreader"

    const-string v5, "Helpshift_CoreBgTh"

    .line 58
    new-array v0, v0, [Ljava/lang/Throwable;

    aput-object v3, v0, v2

    iget-object v3, p0, Lcom/helpshift/common/domain/BackgroundThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundThreader$1;

    iget-object v3, v3, Lcom/helpshift/common/domain/BackgroundThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    iget-object v3, v3, Lcom/helpshift/common/domain/F;->cause:Ljava/lang/Throwable;

    aput-object v3, v0, v1

    new-array v1, v2, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v5, v4, v0, v1}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_5c

    :catch_22
    move-exception v3

    .line 44
    invoke-virtual {v3}, Lcom/helpshift/common/exception/RootAPIException;->shouldLog()Z

    move-result v4

    if-eqz v4, :cond_5c

    const/4 v4, 0x0

    .line 46
    iget-object v5, v3, Lcom/helpshift/common/exception/RootAPIException;->message:Ljava/lang/String;

    if-nez v5, :cond_31

    const-string v5, ""

    goto :goto_33

    :cond_31
    iget-object v5, v3, Lcom/helpshift/common/exception/RootAPIException;->message:Ljava/lang/String;

    .line 47
    :goto_33
    iget-object v6, v3, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    instance-of v6, v6, Lcom/helpshift/common/exception/NetworkException;

    if-eqz v6, :cond_45

    .line 48
    iget-object v4, v3, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    check-cast v4, Lcom/helpshift/common/exception/NetworkException;

    iget-object v4, v4, Lcom/helpshift/common/exception/NetworkException;->route:Ljava/lang/String;

    const-string v6, "route"

    .line 49
    invoke-static {v6, v4}, Lcom/helpshift/logger/logmodels/LogExtrasModelProvider;->fromString(Ljava/lang/String;Ljava/lang/String;)Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    move-result-object v4

    :cond_45
    const-string v6, "Helpshift_CoreBgTh"

    .line 51
    new-array v0, v0, [Ljava/lang/Throwable;

    iget-object v3, v3, Lcom/helpshift/common/exception/RootAPIException;->exception:Ljava/lang/Exception;

    aput-object v3, v0, v2

    iget-object v3, p0, Lcom/helpshift/common/domain/BackgroundThreader$1$1;->this$1:Lcom/helpshift/common/domain/BackgroundThreader$1;

    iget-object v3, v3, Lcom/helpshift/common/domain/BackgroundThreader$1;->val$f:Lcom/helpshift/common/domain/F;

    iget-object v3, v3, Lcom/helpshift/common/domain/F;->cause:Ljava/lang/Throwable;

    aput-object v3, v0, v1

    new-array v1, v1, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    aput-object v4, v1, v2

    invoke-static {v6, v5, v0, v1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    :cond_5c
    :goto_5c
    return-void
.end method
