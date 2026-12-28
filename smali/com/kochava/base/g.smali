###### Class com.kochava.base.g (com.kochava.base.g)
.class final Lcom/kochava/base/g;
.super Ljava/lang/Object;

# interfaces
.implements Landroid/app/Application$ActivityLifecycleCallbacks;
.implements Landroid/content/ComponentCallbacks2;


# instance fields
.field private final a:Landroid/os/Handler;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private final b:Lcom/kochava/base/f;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private c:Ljava/lang/ref/WeakReference;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Landroid/app/Activity;",
            ">;"
        }
    .end annotation
.end field

.field private d:Z

.field private final e:Ljava/lang/Runnable;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# direct methods
.method constructor <init>(Landroid/content/Context;Landroid/os/Handler;Lcom/kochava/base/f;)V
    .registers 10
    .param p1    # Landroid/content/Context;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Landroid/os/Handler;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Lcom/kochava/base/f;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    iput-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/kochava/base/g;->d:Z

    new-instance v1, Lcom/kochava/base/g$1;

    invoke-direct {v1, p0}, Lcom/kochava/base/g$1;-><init>(Lcom/kochava/base/g;)V

    iput-object v1, p0, Lcom/kochava/base/g;->e:Ljava/lang/Runnable;

    iput-object p3, p0, Lcom/kochava/base/g;->b:Lcom/kochava/base/f;

    iput-object p2, p0, Lcom/kochava/base/g;->a:Landroid/os/Handler;

    const-string p2, "SMO"

    const-string v1, "SessionMonito"

    new-array v2, v0, [Ljava/lang/Object;

    const/4 v3, 0x5

    invoke-static {v3, p2, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    instance-of p2, p1, Landroid/app/Application;

    const/4 v1, 0x1

    if-eqz p2, :cond_2d

    move-object p2, p1

    check-cast p2, Landroid/app/Application;

    invoke-virtual {p2, p0}, Landroid/app/Application;->registerActivityLifecycleCallbacks(Landroid/app/Application$ActivityLifecycleCallbacks;)V

    invoke-virtual {p1, p0}, Landroid/content/Context;->registerComponentCallbacks(Landroid/content/ComponentCallbacks;)V

    goto :goto_3b

    :cond_2d
    const/4 p2, 0x2

    const-string v2, "SMO"

    const-string v3, "SessionMonito"

    new-array v4, v1, [Ljava/lang/Object;

    const-string v5, "Invalid Application Context"

    aput-object v5, v4, v0

    invoke-static {p2, v2, v3, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_3b
    invoke-static {p1}, Lcom/kochava/base/d;->a(Landroid/content/Context;)Z

    move-result p1

    if-eqz p1, :cond_46

    iput-boolean v1, p0, Lcom/kochava/base/g;->d:Z

    invoke-interface {p3, v1}, Lcom/kochava/base/f;->c(Z)V

    :cond_46
    return-void
.end method

.method static synthetic a(Lcom/kochava/base/g;)Lcom/kochava/base/f;
    .registers 1

    iget-object p0, p0, Lcom/kochava/base/g;->b:Lcom/kochava/base/f;

    return-object p0
.end method

.method static synthetic a(Lcom/kochava/base/g;Z)Z
    .registers 2

    iput-boolean p1, p0, Lcom/kochava/base/g;->d:Z

    return p1
.end method

.method private b()V
    .registers 8

    iget-object v0, p0, Lcom/kochava/base/g;->a:Landroid/os/Handler;

    iget-object v1, p0, Lcom/kochava/base/g;->e:Ljava/lang/Runnable;

    invoke-virtual {v0, v1}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-boolean v0, p0, Lcom/kochava/base/g;->d:Z

    if-nez v0, :cond_22

    const/4 v0, 0x4

    const-string v1, "SMO"

    const-string v2, "goActive"

    const/4 v3, 0x1

    new-array v4, v3, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "goActive"

    aput-object v6, v4, v5

    invoke-static {v0, v1, v2, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iput-boolean v3, p0, Lcom/kochava/base/g;->d:Z

    iget-object v0, p0, Lcom/kochava/base/g;->b:Lcom/kochava/base/f;

    invoke-interface {v0, v3}, Lcom/kochava/base/f;->c(Z)V

    :cond_22
    return-void
.end method


# virtual methods
.method final a()Z
    .registers 2
    .annotation build Lorg/jetbrains/annotations/Contract;
        pure = true
    .end annotation

    iget-boolean v0, p0, Lcom/kochava/base/g;->d:Z

    return v0
.end method

.method public final onActivityCreated(Landroid/app/Activity;Landroid/os/Bundle;)V
    .registers 5
    .param p1    # Landroid/app/Activity;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    const-string p1, "SMO"

    const-string p2, "onActivityCre"

    const/4 v0, 0x0

    new-array v0, v0, [Ljava/lang/Object;

    const/4 v1, 0x5

    invoke-static {v1, p1, p2, v0}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method

.method public final onActivityDestroyed(Landroid/app/Activity;)V
    .registers 5
    .param p1    # Landroid/app/Activity;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    const-string p1, "SMO"

    const-string v0, "onActivityDes"

    const/4 v1, 0x0

    new-array v1, v1, [Ljava/lang/Object;

    const/4 v2, 0x5

    invoke-static {v2, p1, v0, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method

.method public final onActivityPaused(Landroid/app/Activity;)V
    .registers 6
    .param p1    # Landroid/app/Activity;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    const-string v0, "SMO"

    const-string v1, "onActivityPau"

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    if-nez v0, :cond_16

    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    :cond_16
    return-void
.end method

.method public final onActivityResumed(Landroid/app/Activity;)V
    .registers 6
    .param p1    # Landroid/app/Activity;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    const-string v0, "SMO"

    const-string v1, "onActivityRes"

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    if-nez v0, :cond_16

    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    :cond_16
    invoke-direct {p0}, Lcom/kochava/base/g;->b()V

    return-void
.end method

.method public final onActivitySaveInstanceState(Landroid/app/Activity;Landroid/os/Bundle;)V
    .registers 5
    .param p1    # Landroid/app/Activity;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    const-string p1, "SMO"

    const-string p2, "onActivitySav"

    const/4 v0, 0x0

    new-array v0, v0, [Ljava/lang/Object;

    const/4 v1, 0x5

    invoke-static {v1, p1, p2, v0}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method

.method public final onActivityStarted(Landroid/app/Activity;)V
    .registers 7
    .param p1    # Landroid/app/Activity;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    const-string v0, "SMO"

    const-string v1, "onActivitySta"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    iget-boolean v3, p0, Lcom/kochava/base/g;->d:Z

    invoke-static {v3}, Ljava/lang/Boolean;->toString(Z)Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    invoke-direct {p0}, Lcom/kochava/base/g;->b()V

    return-void
.end method

.method public final onActivityStopped(Landroid/app/Activity;)V
    .registers 8
    .param p1    # Landroid/app/Activity;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/MainThread;
    .end annotation

    const-string v0, "SMO"

    const-string v1, "onActivitySto"

    const/4 v2, 0x1

    new-array v3, v2, [Ljava/lang/Object;

    iget-boolean v4, p0, Lcom/kochava/base/g;->d:Z

    invoke-static {v4}, Ljava/lang/Boolean;->toString(Z)Ljava/lang/String;

    move-result-object v4

    const/4 v5, 0x0

    aput-object v4, v3, v5

    const/4 v4, 0x5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-boolean v0, p0, Lcom/kochava/base/g;->d:Z

    if-eqz v0, :cond_49

    iget-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    if-eqz v0, :cond_49

    iget-object v0, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/app/Activity;

    if-eqz v0, :cond_49

    invoke-virtual {v0, p1}, Ljava/lang/Object;->equals(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_49

    const-string p1, "SMO"

    const-string v0, "onActivitySto"

    new-array v1, v2, [Ljava/lang/Object;

    const-string v2, "?GoInactive?"

    aput-object v2, v1, v5

    invoke-static {v4, p1, v0, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object p1, p0, Lcom/kochava/base/g;->a:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/g;->e:Ljava/lang/Runnable;

    invoke-virtual {p1, v0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iget-object p1, p0, Lcom/kochava/base/g;->a:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/g;->e:Ljava/lang/Runnable;

    const-wide/16 v1, 0xbb8

    invoke-virtual {p1, v0, v1, v2}, Landroid/os/Handler;->postDelayed(Ljava/lang/Runnable;J)Z

    :cond_49
    const/4 p1, 0x0

    iput-object p1, p0, Lcom/kochava/base/g;->c:Ljava/lang/ref/WeakReference;

    return-void
.end method

.method public final onConfigurationChanged(Landroid/content/res/Configuration;)V
    .registers 5
    .param p1    # Landroid/content/res/Configuration;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string p1, "SMO"

    const-string v0, "onConfigurati"

    const/4 v1, 0x0

    new-array v1, v1, [Ljava/lang/Object;

    const/4 v2, 0x5

    invoke-static {v2, p1, v0, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method

.method public final onLowMemory()V
    .registers 5

    const-string v0, "SMO"

    const-string v1, "onLowMemory"

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x5

    invoke-static {v3, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method

.method public final onTrimMemory(I)V
    .registers 8

    const-string v0, "SMO"

    const-string v1, "onTrimMemory"

    const/4 v2, 0x1

    new-array v3, v2, [Ljava/lang/Object;

    iget-boolean v4, p0, Lcom/kochava/base/g;->d:Z

    invoke-static {v4}, Ljava/lang/Boolean;->toString(Z)Ljava/lang/String;

    move-result-object v4

    const/4 v5, 0x0

    aput-object v4, v3, v5

    const/4 v4, 0x5

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-boolean v0, p0, Lcom/kochava/base/g;->d:Z

    if-eqz v0, :cond_37

    const/16 v0, 0x14

    if-ne p1, v0, :cond_37

    const-string p1, "SMO"

    const-string v0, "onTrimMemory"

    new-array v1, v2, [Ljava/lang/Object;

    const-string v2, "GoInactive"

    aput-object v2, v1, v5

    invoke-static {v4, p1, v0, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object p1, p0, Lcom/kochava/base/g;->a:Landroid/os/Handler;

    iget-object v0, p0, Lcom/kochava/base/g;->e:Ljava/lang/Runnable;

    invoke-virtual {p1, v0}, Landroid/os/Handler;->removeCallbacks(Ljava/lang/Runnable;)V

    iput-boolean v5, p0, Lcom/kochava/base/g;->d:Z

    iget-object p1, p0, Lcom/kochava/base/g;->b:Lcom/kochava/base/f;

    invoke-interface {p1, v5}, Lcom/kochava/base/f;->c(Z)V

    :cond_37
    return-void
.end method

###### Class com.kochava.base.g.AnonymousClass1 (com.kochava.base.g$1)
.class Lcom/kochava/base/g$1;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/kochava/base/g;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/kochava/base/g;


# direct methods
.method constructor <init>(Lcom/kochava/base/g;)V
    .registers 2

    iput-object p1, p0, Lcom/kochava/base/g$1;->a:Lcom/kochava/base/g;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 6
    .annotation build Landroid/support/annotation/WorkerThread;
    .end annotation

    const-string v0, "SMO"

    const-string v1, "goInactive"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/g$1;->a:Lcom/kochava/base/g;

    invoke-static {v0, v2}, Lcom/kochava/base/g;->a(Lcom/kochava/base/g;Z)Z

    iget-object v0, p0, Lcom/kochava/base/g$1;->a:Lcom/kochava/base/g;

    invoke-static {v0}, Lcom/kochava/base/g;->a(Lcom/kochava/base/g;)Lcom/kochava/base/f;

    move-result-object v0

    invoke-interface {v0, v2}, Lcom/kochava/base/f;->c(Z)V

    return-void
.end method
