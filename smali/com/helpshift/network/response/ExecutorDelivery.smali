###### Class com.helpshift.network.response.ExecutorDelivery (com.helpshift.network.response.ExecutorDelivery)
.class public Lcom/helpshift/network/response/ExecutorDelivery;
.super Ljava/lang/Object;
.source "ExecutorDelivery.java"

# interfaces
.implements Lcom/helpshift/network/response/ResponseDelivery;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;
    }
.end annotation


# instance fields
.field private final responsePoster:Ljava/util/concurrent/Executor;


# direct methods
.method public constructor <init>(Landroid/os/Handler;)V
    .registers 3

    .line 39
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 40
    new-instance v0, Lcom/helpshift/network/response/ExecutorDelivery$1;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/network/response/ExecutorDelivery$1;-><init>(Lcom/helpshift/network/response/ExecutorDelivery;Landroid/os/Handler;)V

    iput-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery;->responsePoster:Ljava/util/concurrent/Executor;

    return-void
.end method


# virtual methods
.method public postError(Lcom/helpshift/network/request/Request;Lcom/helpshift/network/errors/NetworkError;)V
    .registers 6

    .line 55
    invoke-virtual {p1}, Lcom/helpshift/network/request/Request;->getSequence()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    invoke-static {p2, v0}, Lcom/helpshift/network/response/Response;->error(Lcom/helpshift/network/errors/NetworkError;Ljava/lang/Integer;)Lcom/helpshift/network/response/Response;

    move-result-object p2

    .line 56
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery;->responsePoster:Ljava/util/concurrent/Executor;

    new-instance v1, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;

    const/4 v2, 0x0

    invoke-direct {v1, p0, p1, p2, v2}, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;-><init>(Lcom/helpshift/network/response/ExecutorDelivery;Lcom/helpshift/network/request/Request;Lcom/helpshift/network/response/Response;Ljava/lang/Runnable;)V

    invoke-interface {v0, v1}, Ljava/util/concurrent/Executor;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

.method public postResponse(Lcom/helpshift/network/request/Request;Lcom/helpshift/network/response/Response;)V
    .registers 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/network/request/Request;",
            "Lcom/helpshift/network/response/Response<",
            "*>;)V"
        }
    .end annotation

    .line 50
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery;->responsePoster:Ljava/util/concurrent/Executor;

    new-instance v1, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;

    const/4 v2, 0x0

    invoke-direct {v1, p0, p1, p2, v2}, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;-><init>(Lcom/helpshift/network/response/ExecutorDelivery;Lcom/helpshift/network/request/Request;Lcom/helpshift/network/response/Response;Ljava/lang/Runnable;)V

    invoke-interface {v0, v1}, Ljava/util/concurrent/Executor;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

###### Class com.helpshift.network.response.ExecutorDelivery.AnonymousClass1 (com.helpshift.network.response.ExecutorDelivery$1)
.class Lcom/helpshift/network/response/ExecutorDelivery$1;
.super Ljava/lang/Object;
.source "ExecutorDelivery.java"

# interfaces
.implements Ljava/util/concurrent/Executor;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/network/response/ExecutorDelivery;-><init>(Landroid/os/Handler;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/network/response/ExecutorDelivery;

.field final synthetic val$handler:Landroid/os/Handler;


# direct methods
.method constructor <init>(Lcom/helpshift/network/response/ExecutorDelivery;Landroid/os/Handler;)V
    .registers 3

    .line 40
    iput-object p1, p0, Lcom/helpshift/network/response/ExecutorDelivery$1;->this$0:Lcom/helpshift/network/response/ExecutorDelivery;

    iput-object p2, p0, Lcom/helpshift/network/response/ExecutorDelivery$1;->val$handler:Landroid/os/Handler;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public execute(Ljava/lang/Runnable;)V
    .registers 3

    .line 43
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery$1;->val$handler:Landroid/os/Handler;

    invoke-virtual {v0, p1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void
.end method

###### Class com.helpshift.network.response.ExecutorDelivery.ResponseDeliveryRunnable (com.helpshift.network.response.ExecutorDelivery$ResponseDeliveryRunnable)
.class Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;
.super Ljava/lang/Object;
.source "ExecutorDelivery.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/network/response/ExecutorDelivery;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x2
    name = "ResponseDeliveryRunnable"
.end annotation


# instance fields
.field private final request:Lcom/helpshift/network/request/Request;

.field private final response:Lcom/helpshift/network/response/Response;

.field private final runnable:Ljava/lang/Runnable;

.field final synthetic this$0:Lcom/helpshift/network/response/ExecutorDelivery;


# direct methods
.method public constructor <init>(Lcom/helpshift/network/response/ExecutorDelivery;Lcom/helpshift/network/request/Request;Lcom/helpshift/network/response/Response;Ljava/lang/Runnable;)V
    .registers 5

    .line 64
    iput-object p1, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->this$0:Lcom/helpshift/network/response/ExecutorDelivery;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 65
    iput-object p2, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->request:Lcom/helpshift/network/request/Request;

    .line 66
    iput-object p3, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->response:Lcom/helpshift/network/response/Response;

    .line 67
    iput-object p4, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->runnable:Ljava/lang/Runnable;

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 73
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->response:Lcom/helpshift/network/response/Response;

    invoke-virtual {v0}, Lcom/helpshift/network/response/Response;->isSuccess()Z

    move-result v0

    if-eqz v0, :cond_12

    .line 74
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->request:Lcom/helpshift/network/request/Request;

    iget-object v1, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->response:Lcom/helpshift/network/response/Response;

    iget-object v1, v1, Lcom/helpshift/network/response/Response;->result:Ljava/lang/Object;

    invoke-virtual {v0, v1}, Lcom/helpshift/network/request/Request;->deliverResponse(Ljava/lang/Object;)V

    goto :goto_1b

    .line 77
    :cond_12
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->request:Lcom/helpshift/network/request/Request;

    iget-object v1, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->response:Lcom/helpshift/network/response/Response;

    iget-object v1, v1, Lcom/helpshift/network/response/Response;->error:Lcom/helpshift/network/errors/NetworkError;

    invoke-virtual {v0, v1}, Lcom/helpshift/network/request/Request;->deliverError(Lcom/helpshift/network/errors/NetworkError;)V
    :try_end_1b
    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_1b} :catch_1b

    .line 83
    :catch_1b
    :goto_1b
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->request:Lcom/helpshift/network/request/Request;

    invoke-virtual {v0}, Lcom/helpshift/network/request/Request;->markDelivered()V

    .line 84
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->runnable:Ljava/lang/Runnable;

    if-eqz v0, :cond_29

    .line 85
    iget-object v0, p0, Lcom/helpshift/network/response/ExecutorDelivery$ResponseDeliveryRunnable;->runnable:Ljava/lang/Runnable;

    invoke-interface {v0}, Ljava/lang/Runnable;->run()V

    :cond_29
    return-void
.end method
