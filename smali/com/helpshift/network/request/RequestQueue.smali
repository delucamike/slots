###### Class com.helpshift.network.request.RequestQueue (com.helpshift.network.request.RequestQueue)
.class public Lcom/helpshift/network/request/RequestQueue;
.super Ljava/lang/Object;
.source "RequestQueue.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/network/request/RequestQueue$DeliveryType;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "HS_RequestQueue"


# instance fields
.field final delivery:Lcom/helpshift/network/response/ResponseDelivery;

.field private dispatcherPool:Ljava/util/concurrent/ExecutorService;

.field final network:Lcom/helpshift/network/Network;


# direct methods
.method protected constructor <init>(Lcom/helpshift/network/Network;Lcom/helpshift/network/response/ResponseDelivery;Ljava/util/concurrent/ExecutorService;)V
    .registers 4

    .line 26
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 27
    iput-object p1, p0, Lcom/helpshift/network/request/RequestQueue;->network:Lcom/helpshift/network/Network;

    .line 28
    iput-object p3, p0, Lcom/helpshift/network/request/RequestQueue;->dispatcherPool:Ljava/util/concurrent/ExecutorService;

    .line 29
    iput-object p2, p0, Lcom/helpshift/network/request/RequestQueue;->delivery:Lcom/helpshift/network/response/ResponseDelivery;

    return-void
.end method

.method public static getRequestQueue(Lcom/helpshift/network/Network;Ljava/lang/Integer;Ljava/util/concurrent/ExecutorService;)Lcom/helpshift/network/request/RequestQueue;
    .registers 5

    .line 34
    sget-object v0, Lcom/helpshift/network/request/RequestQueue$DeliveryType;->ON_NEW_THREAD:Ljava/lang/Integer;

    invoke-virtual {v0, p1}, Ljava/lang/Integer;->equals(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_21

    .line 35
    new-instance p1, Landroid/os/HandlerThread;

    const-string v0, "HS-cmnet-rspns"

    invoke-direct {p1, v0}, Landroid/os/HandlerThread;-><init>(Ljava/lang/String;)V

    .line 36
    invoke-virtual {p1}, Landroid/os/HandlerThread;->start()V

    .line 37
    invoke-virtual {p1}, Landroid/os/HandlerThread;->getLooper()Landroid/os/Looper;

    move-result-object p1

    .line 38
    new-instance v0, Landroid/os/Handler;

    invoke-direct {v0, p1}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    .line 39
    new-instance p1, Lcom/helpshift/network/response/ExecutorDelivery;

    invoke-direct {p1, v0}, Lcom/helpshift/network/response/ExecutorDelivery;-><init>(Landroid/os/Handler;)V

    goto :goto_2f

    .line 42
    :cond_21
    new-instance p1, Lcom/helpshift/network/response/ExecutorDelivery;

    new-instance v0, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-direct {v0, v1}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    invoke-direct {p1, v0}, Lcom/helpshift/network/response/ExecutorDelivery;-><init>(Landroid/os/Handler;)V

    .line 44
    :goto_2f
    new-instance v0, Lcom/helpshift/network/request/RequestQueue;

    invoke-direct {v0, p0, p1, p2}, Lcom/helpshift/network/request/RequestQueue;-><init>(Lcom/helpshift/network/Network;Lcom/helpshift/network/response/ResponseDelivery;Ljava/util/concurrent/ExecutorService;)V

    return-object v0
.end method


# virtual methods
.method public add(Lcom/helpshift/network/request/Request;)Ljava/util/concurrent/Future;
    .registers 4

    .line 55
    iget-object v0, p0, Lcom/helpshift/network/request/RequestQueue;->dispatcherPool:Ljava/util/concurrent/ExecutorService;

    new-instance v1, Lcom/helpshift/network/request/RequestQueue$1;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/network/request/RequestQueue$1;-><init>(Lcom/helpshift/network/request/RequestQueue;Lcom/helpshift/network/request/Request;)V

    invoke-interface {v0, v1}, Ljava/util/concurrent/ExecutorService;->submit(Ljava/util/concurrent/Callable;)Ljava/util/concurrent/Future;

    move-result-object p1

    return-object p1
.end method

.method protected parseAndDeliverNetworkError(Lcom/helpshift/network/request/Request;Lcom/helpshift/network/errors/NetworkError;)V
    .registers 4

    .line 92
    invoke-virtual {p1, p2}, Lcom/helpshift/network/request/Request;->parseNetworkError(Lcom/helpshift/network/errors/NetworkError;)Lcom/helpshift/network/errors/NetworkError;

    move-result-object p2

    .line 93
    iget-object v0, p0, Lcom/helpshift/network/request/RequestQueue;->delivery:Lcom/helpshift/network/response/ResponseDelivery;

    invoke-interface {v0, p1, p2}, Lcom/helpshift/network/response/ResponseDelivery;->postError(Lcom/helpshift/network/request/Request;Lcom/helpshift/network/errors/NetworkError;)V

    return-void
.end method

###### Class com.helpshift.network.request.RequestQueue.AnonymousClass1 (com.helpshift.network.request.RequestQueue$1)
.class Lcom/helpshift/network/request/RequestQueue$1;
.super Ljava/lang/Object;
.source "RequestQueue.java"

# interfaces
.implements Ljava/util/concurrent/Callable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/network/request/RequestQueue;->add(Lcom/helpshift/network/request/Request;)Ljava/util/concurrent/Future;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/network/request/RequestQueue;

.field final synthetic val$request:Lcom/helpshift/network/request/Request;


# direct methods
.method constructor <init>(Lcom/helpshift/network/request/RequestQueue;Lcom/helpshift/network/request/Request;)V
    .registers 3

    .line 55
    iput-object p1, p0, Lcom/helpshift/network/request/RequestQueue$1;->this$0:Lcom/helpshift/network/request/RequestQueue;

    iput-object p2, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public call()Ljava/lang/Object;
    .registers 10
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/Exception;
        }
    .end annotation

    .line 60
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/network/request/RequestQueue$1;->this$0:Lcom/helpshift/network/request/RequestQueue;

    iget-object v0, v0, Lcom/helpshift/network/request/RequestQueue;->network:Lcom/helpshift/network/Network;

    iget-object v1, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    invoke-interface {v0, v1}, Lcom/helpshift/network/Network;->performRequest(Lcom/helpshift/network/request/Request;)Lcom/helpshift/network/response/NetworkResponse;

    move-result-object v0

    .line 62
    iget v1, v0, Lcom/helpshift/network/response/NetworkResponse;->statusCode:I

    const/16 v2, 0x12c

    if-lt v1, v2, :cond_34

    const-string v1, "HS_RequestQueue"

    .line 63
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Api result : "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v3, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    iget-object v3, v3, Lcom/helpshift/network/request/Request;->url:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, ", Status : "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v3, v0, Lcom/helpshift/network/response/NetworkResponse;->statusCode:I

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    .line 68
    :cond_34
    iget-boolean v1, v0, Lcom/helpshift/network/response/NetworkResponse;->notModified:Z

    if-eqz v1, :cond_4a

    .line 69
    iget-object v0, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    invoke-virtual {v0}, Lcom/helpshift/network/request/Request;->hasHadResponseDelivered()Z

    move-result v0

    if-eqz v0, :cond_42

    const/4 v0, 0x0

    return-object v0

    .line 73
    :cond_42
    new-instance v0, Lcom/helpshift/network/errors/NetworkError;

    sget-object v1, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->CONTENT_UNCHANGED:Ljava/lang/Integer;

    invoke-direct {v0, v1}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v0

    .line 76
    :cond_4a
    iget-object v1, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    invoke-virtual {v1, v0}, Lcom/helpshift/network/request/Request;->parseNetworkResponse(Lcom/helpshift/network/response/NetworkResponse;)Lcom/helpshift/network/response/Response;

    move-result-object v0

    .line 77
    iget-object v1, p0, Lcom/helpshift/network/request/RequestQueue$1;->this$0:Lcom/helpshift/network/request/RequestQueue;

    iget-object v1, v1, Lcom/helpshift/network/request/RequestQueue;->delivery:Lcom/helpshift/network/response/ResponseDelivery;

    iget-object v2, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    invoke-interface {v1, v2, v0}, Lcom/helpshift/network/response/ResponseDelivery;->postResponse(Lcom/helpshift/network/request/Request;Lcom/helpshift/network/response/Response;)V
    :try_end_59
    .catch Lcom/helpshift/network/errors/NetworkError; {:try_start_0 .. :try_end_59} :catch_5a

    return-object v0

    :catch_5a
    move-exception v0

    const-string v1, "HS_RequestQueue"

    const-string v2, "Network error"

    const/4 v3, 0x1

    .line 81
    new-array v4, v3, [Ljava/lang/Throwable;

    const/4 v5, 0x0

    aput-object v0, v4, v5

    const/4 v6, 0x2

    new-array v6, v6, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v7, "route"

    iget-object v8, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    iget-object v8, v8, Lcom/helpshift/network/request/Request;->url:Ljava/lang/String;

    .line 82
    invoke-static {v7, v8}, Lcom/helpshift/logger/logmodels/LogExtrasModelProvider;->fromString(Ljava/lang/String;Ljava/lang/String;)Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    move-result-object v7

    aput-object v7, v6, v5

    const-string v5, "reason"

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    .line 83
    invoke-virtual {v0}, Lcom/helpshift/network/errors/NetworkError;->getReason()Ljava/lang/Integer;

    move-result-object v8

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v8, ""

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    invoke-static {v5, v7}, Lcom/helpshift/logger/logmodels/LogExtrasModelProvider;->fromString(Ljava/lang/String;Ljava/lang/String;)Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    move-result-object v5

    aput-object v5, v6, v3

    .line 81
    invoke-static {v1, v2, v4, v6}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 84
    iget-object v1, p0, Lcom/helpshift/network/request/RequestQueue$1;->this$0:Lcom/helpshift/network/request/RequestQueue;

    iget-object v2, p0, Lcom/helpshift/network/request/RequestQueue$1;->val$request:Lcom/helpshift/network/request/Request;

    invoke-virtual {v1, v2, v0}, Lcom/helpshift/network/request/RequestQueue;->parseAndDeliverNetworkError(Lcom/helpshift/network/request/Request;Lcom/helpshift/network/errors/NetworkError;)V

    return-object v0
.end method

###### Class com.helpshift.network.request.RequestQueue.DeliveryType (com.helpshift.network.request.RequestQueue$DeliveryType)
.class public Lcom/helpshift/network/request/RequestQueue$DeliveryType;
.super Ljava/lang/Object;
.source "RequestQueue.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/network/request/RequestQueue;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "DeliveryType"
.end annotation


# static fields
.field public static final ON_NEW_THREAD:Ljava/lang/Integer;


# direct methods
.method static constructor <clinit>()V
    .registers 1

    const/4 v0, 0x1

    .line 97
    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    sput-object v0, Lcom/helpshift/network/request/RequestQueue$DeliveryType;->ON_NEW_THREAD:Ljava/lang/Integer;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 96
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method
