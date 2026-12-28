###### Class com.unity3d.player.GoogleARProxy (com.unity3d.player.GoogleARProxy)
.class Lcom/unity3d/player/GoogleARProxy;
.super Lcom/unity3d/player/b;


# instance fields
.field private f:Z


# direct methods
.method constructor <init>(Lcom/unity3d/player/d;)V
    .registers 3

    const-string v0, "Google AR"

    invoke-direct {p0, v0, p1}, Lcom/unity3d/player/b;-><init>(Ljava/lang/String;Lcom/unity3d/player/d;)V

    const/4 p1, 0x0

    iput-boolean p1, p0, Lcom/unity3d/player/GoogleARProxy;->f:Z

    return-void
.end method

.method public static a()Z
    .registers 5

    const/4 v0, 0x1

    :try_start_1
    const-class v1, Lcom/unity3d/player/UnityPlayer;

    invoke-virtual {v1}, Ljava/lang/Class;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v1

    const-string v2, "com.unity3d.unitygar.GoogleAR"

    invoke-virtual {v1, v2}, Ljava/lang/ClassLoader;->loadClass(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object v1

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Class;

    invoke-virtual {v1, v3}, Ljava/lang/Class;->getConstructor([Ljava/lang/Class;)Ljava/lang/reflect/Constructor;

    move-result-object v3

    new-array v4, v2, [Ljava/lang/Object;

    invoke-virtual {v3, v4}, Ljava/lang/reflect/Constructor;->newInstance([Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v3

    new-instance v4, Lcom/unity3d/player/m;

    invoke-direct {v4, v1, v3}, Lcom/unity3d/player/m;-><init>(Ljava/lang/Class;Ljava/lang/Object;)V

    const-string v1, "getClassVersion"

    new-array v3, v2, [Ljava/lang/Class;

    invoke-virtual {v4, v1, v3}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Class;)V

    const-string v1, "getClassVersion"

    new-array v3, v2, [Ljava/lang/Object;

    invoke-virtual {v4, v1, v3}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/Number;

    invoke-virtual {v1}, Ljava/lang/Number;->intValue()I

    move-result v1

    if-lez v1, :cond_3e

    const-string v1, "Unity"

    const-string v3, "Loading ARCore V1+ path."

    invoke-static {v1, v3}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    return v2

    :cond_3e
    const-string v1, "Unity"

    const-string v2, "Loading ARCore Preview path (Version <= 1)."

    invoke-static {v1, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_45
    .catch Ljava/lang/Exception; {:try_start_1 .. :try_end_45} :catch_46

    return v0

    :catch_46
    const-string v1, "Unity"

    const-string v2, "Loading ARCore Preview path."

    invoke-static {v1, v2}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    return v0
.end method

.method private a(Ljava/lang/ClassLoader;)Z
    .registers 7

    iget-boolean v0, p0, Lcom/unity3d/player/GoogleARProxy;->f:Z

    const/4 v1, 0x1

    if-eqz v0, :cond_6

    return v1

    :cond_6
    const/4 v0, 0x0

    :try_start_7
    const-string v2, "com.unity3d.unitygar.GoogleAR"

    invoke-virtual {p1, v2}, Ljava/lang/ClassLoader;->loadClass(Ljava/lang/String;)Ljava/lang/Class;

    move-result-object p1

    new-array v2, v0, [Ljava/lang/Class;

    invoke-virtual {p1, v2}, Ljava/lang/Class;->getConstructor([Ljava/lang/Class;)Ljava/lang/reflect/Constructor;

    move-result-object v2

    new-array v3, v0, [Ljava/lang/Object;

    invoke-virtual {v2, v3}, Ljava/lang/reflect/Constructor;->newInstance([Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v2

    new-instance v3, Lcom/unity3d/player/m;

    invoke-direct {v3, p1, v2}, Lcom/unity3d/player/m;-><init>(Ljava/lang/Class;Ljava/lang/Object;)V

    const-string p1, "initialize"

    new-array v2, v1, [Ljava/lang/Class;

    const-class v4, Landroid/app/Activity;

    aput-object v4, v2, v0

    invoke-virtual {v3, p1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Class;)V

    const-string p1, "create"

    new-array v2, v0, [Ljava/lang/Class;

    invoke-virtual {v3, p1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Class;)V

    const-string p1, "pause"

    new-array v2, v0, [Ljava/lang/Class;

    invoke-virtual {v3, p1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Class;)V

    const-string p1, "resume"

    new-array v2, v0, [Ljava/lang/Class;

    invoke-virtual {v3, p1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Class;)V

    iput-object v3, p0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    iput-boolean v1, p0, Lcom/unity3d/player/GoogleARProxy;->f:Z
    :try_end_42
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_42} :catch_43

    return v1

    :catch_43
    move-exception p1

    iget-object v1, p0, Lcom/unity3d/player/GoogleARProxy;->b:Lcom/unity3d/player/d;

    const-string v2, "Google AR Error"

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p1}, Ljava/lang/Exception;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/Exception;->getLocalizedMessage()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-interface {v1, v2, p1}, Lcom/unity3d/player/d;->reportError(Ljava/lang/String;Ljava/lang/String;)V

    return v0
.end method

.method private final native tangoOnCreate(Landroid/app/Activity;)V
.end method

.method private final native tangoOnServiceConnected(Landroid/os/IBinder;)V
.end method

.method private final native tangoOnStop()V
.end method


# virtual methods
.method final a(Landroid/app/Activity;Landroid/content/Context;)V
    .registers 4

    const-class v0, Lcom/unity3d/player/UnityPlayer;

    invoke-virtual {v0}, Ljava/lang/Class;->getClassLoader()Ljava/lang/ClassLoader;

    move-result-object v0

    invoke-direct {p0, v0}, Lcom/unity3d/player/GoogleARProxy;->a(Ljava/lang/ClassLoader;)Z

    move-result v0

    if-nez v0, :cond_d

    return-void

    :cond_d
    iput-object p2, p0, Lcom/unity3d/player/GoogleARProxy;->c:Landroid/content/Context;

    new-instance p2, Lcom/unity3d/player/GoogleARProxy$1;

    invoke-direct {p2, p0, p1}, Lcom/unity3d/player/GoogleARProxy$1;-><init>(Lcom/unity3d/player/GoogleARProxy;Landroid/app/Activity;)V

    invoke-virtual {p0, p2}, Lcom/unity3d/player/GoogleARProxy;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method final b()V
    .registers 2

    new-instance v0, Lcom/unity3d/player/GoogleARProxy$2;

    invoke-direct {v0, p0}, Lcom/unity3d/player/GoogleARProxy$2;-><init>(Lcom/unity3d/player/GoogleARProxy;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/GoogleARProxy;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method final c()V
    .registers 2

    new-instance v0, Lcom/unity3d/player/GoogleARProxy$3;

    invoke-direct {v0, p0}, Lcom/unity3d/player/GoogleARProxy$3;-><init>(Lcom/unity3d/player/GoogleARProxy;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/GoogleARProxy;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method final d()V
    .registers 2

    new-instance v0, Lcom/unity3d/player/GoogleARProxy$4;

    invoke-direct {v0, p0}, Lcom/unity3d/player/GoogleARProxy$4;-><init>(Lcom/unity3d/player/GoogleARProxy;)V

    invoke-virtual {p0, v0}, Lcom/unity3d/player/GoogleARProxy;->runOnUiThread(Ljava/lang/Runnable;)V

    return-void
.end method

.method public final e()Z
    .registers 2

    iget-boolean v0, p0, Lcom/unity3d/player/GoogleARProxy;->f:Z

    return v0
.end method

###### Class com.unity3d.player.GoogleARProxy.AnonymousClass1 (com.unity3d.player.GoogleARProxy$1)
.class final Lcom/unity3d/player/GoogleARProxy$1;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/GoogleARProxy;->a(Landroid/app/Activity;Landroid/content/Context;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Landroid/app/Activity;

.field final synthetic b:Lcom/unity3d/player/GoogleARProxy;


# direct methods
.method constructor <init>(Lcom/unity3d/player/GoogleARProxy;Landroid/app/Activity;)V
    .registers 3

    iput-object p1, p0, Lcom/unity3d/player/GoogleARProxy$1;->b:Lcom/unity3d/player/GoogleARProxy;

    iput-object p2, p0, Lcom/unity3d/player/GoogleARProxy$1;->a:Landroid/app/Activity;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 6

    :try_start_0
    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$1;->b:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    if-eqz v0, :cond_17

    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$1;->b:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    const-string v1, "initialize"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x0

    iget-object v4, p0, Lcom/unity3d/player/GoogleARProxy$1;->a:Landroid/app/Activity;

    aput-object v4, v2, v3

    invoke-virtual {v0, v1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_17
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_17} :catch_18

    :cond_17
    return-void

    :catch_18
    move-exception v0

    iget-object v1, p0, Lcom/unity3d/player/GoogleARProxy$1;->b:Lcom/unity3d/player/GoogleARProxy;

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Exception creating "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object v3, p0, Lcom/unity3d/player/GoogleARProxy$1;->b:Lcom/unity3d/player/GoogleARProxy;

    iget-object v3, v3, Lcom/unity3d/player/GoogleARProxy;->e:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " VR on UI Thread. "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/Exception;->getLocalizedMessage()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Lcom/unity3d/player/GoogleARProxy;->reportError(Ljava/lang/String;)V

    return-void
.end method

###### Class com.unity3d.player.GoogleARProxy.AnonymousClass2 (com.unity3d.player.GoogleARProxy$2)
.class final Lcom/unity3d/player/GoogleARProxy$2;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/GoogleARProxy;->b()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/GoogleARProxy;


# direct methods
.method constructor <init>(Lcom/unity3d/player/GoogleARProxy;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/GoogleARProxy$2;->a:Lcom/unity3d/player/GoogleARProxy;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 5

    :try_start_0
    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$2;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    if-eqz v0, :cond_12

    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$2;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    const-string v1, "create"

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    invoke-virtual {v0, v1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_12
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_12} :catch_13

    :cond_12
    return-void

    :catch_13
    move-exception v0

    iget-object v1, p0, Lcom/unity3d/player/GoogleARProxy$2;->a:Lcom/unity3d/player/GoogleARProxy;

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Exception creating "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object v3, p0, Lcom/unity3d/player/GoogleARProxy$2;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v3, v3, Lcom/unity3d/player/GoogleARProxy;->e:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " VR on UI Thread. "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/Exception;->getLocalizedMessage()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Lcom/unity3d/player/GoogleARProxy;->reportError(Ljava/lang/String;)V

    return-void
.end method

###### Class com.unity3d.player.GoogleARProxy.AnonymousClass3 (com.unity3d.player.GoogleARProxy$3)
.class final Lcom/unity3d/player/GoogleARProxy$3;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/GoogleARProxy;->c()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/GoogleARProxy;


# direct methods
.method constructor <init>(Lcom/unity3d/player/GoogleARProxy;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/GoogleARProxy$3;->a:Lcom/unity3d/player/GoogleARProxy;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 5

    :try_start_0
    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$3;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    if-eqz v0, :cond_12

    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$3;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    const-string v1, "pause"

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    invoke-virtual {v0, v1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_12
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_12} :catch_13

    :cond_12
    return-void

    :catch_13
    move-exception v0

    iget-object v1, p0, Lcom/unity3d/player/GoogleARProxy$3;->a:Lcom/unity3d/player/GoogleARProxy;

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Exception pausing "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object v3, p0, Lcom/unity3d/player/GoogleARProxy$3;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v3, v3, Lcom/unity3d/player/GoogleARProxy;->e:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " VR on UI Thread. "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/Exception;->getLocalizedMessage()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Lcom/unity3d/player/GoogleARProxy;->reportError(Ljava/lang/String;)V

    return-void
.end method

###### Class com.unity3d.player.GoogleARProxy.AnonymousClass4 (com.unity3d.player.GoogleARProxy$4)
.class final Lcom/unity3d/player/GoogleARProxy$4;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity3d/player/GoogleARProxy;->d()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/GoogleARProxy;


# direct methods
.method constructor <init>(Lcom/unity3d/player/GoogleARProxy;)V
    .registers 2

    iput-object p1, p0, Lcom/unity3d/player/GoogleARProxy$4;->a:Lcom/unity3d/player/GoogleARProxy;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 5

    :try_start_0
    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$4;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    if-eqz v0, :cond_12

    iget-object v0, p0, Lcom/unity3d/player/GoogleARProxy$4;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v0, v0, Lcom/unity3d/player/GoogleARProxy;->a:Lcom/unity3d/player/m;

    const-string v1, "resume"

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/Object;

    invoke-virtual {v0, v1, v2}, Lcom/unity3d/player/m;->a(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_12
    .catch Ljava/lang/Exception; {:try_start_0 .. :try_end_12} :catch_13

    :cond_12
    return-void

    :catch_13
    move-exception v0

    iget-object v1, p0, Lcom/unity3d/player/GoogleARProxy$4;->a:Lcom/unity3d/player/GoogleARProxy;

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "Exception resuming "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object v3, p0, Lcom/unity3d/player/GoogleARProxy$4;->a:Lcom/unity3d/player/GoogleARProxy;

    iget-object v3, v3, Lcom/unity3d/player/GoogleARProxy;->e:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " VR on UI Thread. "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/Exception;->getLocalizedMessage()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v1, v0}, Lcom/unity3d/player/GoogleARProxy;->reportError(Ljava/lang/String;)V

    return-void
.end method
