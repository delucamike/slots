###### Class com.helpshift.app.CampaignAppLifeCycleListener (com.helpshift.app.CampaignAppLifeCycleListener)
.class public Lcom/helpshift/app/CampaignAppLifeCycleListener;
.super Ljava/lang/Object;
.source "CampaignAppLifeCycleListener.java"

# interfaces
.implements Lcom/helpshift/applifecycle/HSAppLifeCycleListener;


# instance fields
.field private cachedExecutorService:Ljava/util/concurrent/ExecutorService;

.field private lifecycleListeners:Ljava/util/concurrent/LinkedBlockingDeque;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/LinkedBlockingDeque<",
            "Lcom/helpshift/app/LifecycleListener;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>()V
    .registers 3

    .line 12
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 14
    new-instance v0, Ljava/util/concurrent/LinkedBlockingDeque;

    invoke-direct {v0}, Ljava/util/concurrent/LinkedBlockingDeque;-><init>()V

    iput-object v0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->lifecycleListeners:Ljava/util/concurrent/LinkedBlockingDeque;

    .line 15
    new-instance v0, Lcom/helpshift/common/domain/HSThreadFactory;

    const-string v1, "m-lcycle"

    invoke-direct {v0, v1}, Lcom/helpshift/common/domain/HSThreadFactory;-><init>(Ljava/lang/String;)V

    invoke-static {v0}, Ljava/util/concurrent/Executors;->newCachedThreadPool(Ljava/util/concurrent/ThreadFactory;)Ljava/util/concurrent/ExecutorService;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->cachedExecutorService:Ljava/util/concurrent/ExecutorService;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/app/CampaignAppLifeCycleListener;)Ljava/util/concurrent/LinkedBlockingDeque;
    .registers 1

    .line 12
    iget-object p0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->lifecycleListeners:Ljava/util/concurrent/LinkedBlockingDeque;

    return-object p0
.end method


# virtual methods
.method public addLifecycleListener(Lcom/helpshift/app/LifecycleListener;)V
    .registers 4

    .line 23
    iget-object v0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->lifecycleListeners:Ljava/util/concurrent/LinkedBlockingDeque;

    invoke-virtual {v0, p1}, Ljava/util/concurrent/LinkedBlockingDeque;->addFirst(Ljava/lang/Object;)V

    .line 28
    iget-object v0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->cachedExecutorService:Ljava/util/concurrent/ExecutorService;

    new-instance v1, Lcom/helpshift/app/CampaignAppLifeCycleListener$1;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/app/CampaignAppLifeCycleListener$1;-><init>(Lcom/helpshift/app/CampaignAppLifeCycleListener;Lcom/helpshift/app/LifecycleListener;)V

    invoke-interface {v0, v1}, Ljava/util/concurrent/ExecutorService;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

.method public onAppBackground(Landroid/content/Context;)V
    .registers 3

    .line 67
    iget-object p1, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->lifecycleListeners:Ljava/util/concurrent/LinkedBlockingDeque;

    invoke-virtual {p1}, Ljava/util/concurrent/LinkedBlockingDeque;->size()I

    move-result p1

    if-nez p1, :cond_9

    return-void

    .line 72
    :cond_9
    iget-object p1, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->cachedExecutorService:Ljava/util/concurrent/ExecutorService;

    new-instance v0, Lcom/helpshift/app/CampaignAppLifeCycleListener$3;

    invoke-direct {v0, p0}, Lcom/helpshift/app/CampaignAppLifeCycleListener$3;-><init>(Lcom/helpshift/app/CampaignAppLifeCycleListener;)V

    invoke-interface {p1, v0}, Ljava/util/concurrent/ExecutorService;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

.method public onAppForeground(Landroid/content/Context;)V
    .registers 3

    .line 45
    iget-object p1, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->lifecycleListeners:Ljava/util/concurrent/LinkedBlockingDeque;

    invoke-virtual {p1}, Ljava/util/concurrent/LinkedBlockingDeque;->size()I

    move-result p1

    if-nez p1, :cond_9

    return-void

    .line 50
    :cond_9
    iget-object p1, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener;->cachedExecutorService:Ljava/util/concurrent/ExecutorService;

    new-instance v0, Lcom/helpshift/app/CampaignAppLifeCycleListener$2;

    invoke-direct {v0, p0}, Lcom/helpshift/app/CampaignAppLifeCycleListener$2;-><init>(Lcom/helpshift/app/CampaignAppLifeCycleListener;)V

    invoke-interface {p1, v0}, Ljava/util/concurrent/ExecutorService;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

###### Class com.helpshift.app.CampaignAppLifeCycleListener.AnonymousClass1 (com.helpshift.app.CampaignAppLifeCycleListener$1)
.class Lcom/helpshift/app/CampaignAppLifeCycleListener$1;
.super Ljava/lang/Object;
.source "CampaignAppLifeCycleListener.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/app/CampaignAppLifeCycleListener;->addLifecycleListener(Lcom/helpshift/app/LifecycleListener;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;

.field final synthetic val$listener:Lcom/helpshift/app/LifecycleListener;


# direct methods
.method constructor <init>(Lcom/helpshift/app/CampaignAppLifeCycleListener;Lcom/helpshift/app/LifecycleListener;)V
    .registers 3

    .line 28
    iput-object p1, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener$1;->this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;

    iput-object p2, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener$1;->val$listener:Lcom/helpshift/app/LifecycleListener;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 2

    .line 31
    invoke-static {}, Lcom/helpshift/applifecycle/HSAppLifeCycleController;->getInstance()Lcom/helpshift/applifecycle/HSAppLifeCycleController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/applifecycle/HSAppLifeCycleController;->isAppInForeground()Z

    move-result v0

    if-eqz v0, :cond_f

    .line 32
    iget-object v0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener$1;->val$listener:Lcom/helpshift/app/LifecycleListener;

    invoke-interface {v0}, Lcom/helpshift/app/LifecycleListener;->onForeground()V

    :cond_f
    return-void
.end method

###### Class com.helpshift.app.CampaignAppLifeCycleListener.AnonymousClass2 (com.helpshift.app.CampaignAppLifeCycleListener$2)
.class Lcom/helpshift/app/CampaignAppLifeCycleListener$2;
.super Ljava/lang/Object;
.source "CampaignAppLifeCycleListener.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/app/CampaignAppLifeCycleListener;->onAppForeground(Landroid/content/Context;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;


# direct methods
.method constructor <init>(Lcom/helpshift/app/CampaignAppLifeCycleListener;)V
    .registers 2

    .line 50
    iput-object p1, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener$2;->this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 53
    iget-object v0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener$2;->this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;

    invoke-static {v0}, Lcom/helpshift/app/CampaignAppLifeCycleListener;->access$000(Lcom/helpshift/app/CampaignAppLifeCycleListener;)Ljava/util/concurrent/LinkedBlockingDeque;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/concurrent/LinkedBlockingDeque;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_a
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_1a

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/app/LifecycleListener;

    .line 54
    invoke-interface {v1}, Lcom/helpshift/app/LifecycleListener;->onForeground()V

    goto :goto_a

    :cond_1a
    return-void
.end method

###### Class com.helpshift.app.CampaignAppLifeCycleListener.AnonymousClass3 (com.helpshift.app.CampaignAppLifeCycleListener$3)
.class Lcom/helpshift/app/CampaignAppLifeCycleListener$3;
.super Ljava/lang/Object;
.source "CampaignAppLifeCycleListener.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/app/CampaignAppLifeCycleListener;->onAppBackground(Landroid/content/Context;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;


# direct methods
.method constructor <init>(Lcom/helpshift/app/CampaignAppLifeCycleListener;)V
    .registers 2

    .line 72
    iput-object p1, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener$3;->this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 75
    iget-object v0, p0, Lcom/helpshift/app/CampaignAppLifeCycleListener$3;->this$0:Lcom/helpshift/app/CampaignAppLifeCycleListener;

    invoke-static {v0}, Lcom/helpshift/app/CampaignAppLifeCycleListener;->access$000(Lcom/helpshift/app/CampaignAppLifeCycleListener;)Ljava/util/concurrent/LinkedBlockingDeque;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/concurrent/LinkedBlockingDeque;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_a
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_1a

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/app/LifecycleListener;

    .line 76
    invoke-interface {v1}, Lcom/helpshift/app/LifecycleListener;->onBackground()V

    goto :goto_a

    :cond_1a
    return-void
.end method
