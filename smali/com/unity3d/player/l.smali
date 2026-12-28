###### Class com.unity3d.player.l (com.unity3d.player.l)
.class final Lcom/unity3d/player/l;
.super Ljava/lang/Object;


# static fields
.field private static a:Z = false


# instance fields
.field private b:Z

.field private c:Z

.field private d:Z

.field private e:Z


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method constructor <init>()V
    .registers 3

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    sget-boolean v0, Lcom/unity3d/player/h;->c:Z

    const/4 v1, 0x1

    xor-int/2addr v0, v1

    iput-boolean v0, p0, Lcom/unity3d/player/l;->b:Z

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/l;->c:Z

    iput-boolean v0, p0, Lcom/unity3d/player/l;->d:Z

    iput-boolean v1, p0, Lcom/unity3d/player/l;->e:Z

    return-void
.end method

.method static a()V
    .registers 1

    const/4 v0, 0x1

    sput-boolean v0, Lcom/unity3d/player/l;->a:Z

    return-void
.end method

.method static b()V
    .registers 1

    const/4 v0, 0x0

    sput-boolean v0, Lcom/unity3d/player/l;->a:Z

    return-void
.end method

.method static c()Z
    .registers 1

    sget-boolean v0, Lcom/unity3d/player/l;->a:Z

    return v0
.end method


# virtual methods
.method final a(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/l;->c:Z

    return-void
.end method

.method final b(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/l;->e:Z

    return-void
.end method

.method final c(Z)V
    .registers 2

    iput-boolean p1, p0, Lcom/unity3d/player/l;->d:Z

    return-void
.end method

.method final d()V
    .registers 2

    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/unity3d/player/l;->b:Z

    return-void
.end method

.method final e()Z
    .registers 2

    iget-boolean v0, p0, Lcom/unity3d/player/l;->e:Z

    return v0
.end method

.method final f()Z
    .registers 2

    sget-boolean v0, Lcom/unity3d/player/l;->a:Z

    if-eqz v0, :cond_16

    iget-boolean v0, p0, Lcom/unity3d/player/l;->c:Z

    if-eqz v0, :cond_16

    iget-boolean v0, p0, Lcom/unity3d/player/l;->b:Z

    if-eqz v0, :cond_16

    iget-boolean v0, p0, Lcom/unity3d/player/l;->e:Z

    if-nez v0, :cond_16

    iget-boolean v0, p0, Lcom/unity3d/player/l;->d:Z

    if-nez v0, :cond_16

    const/4 v0, 0x1

    return v0

    :cond_16
    const/4 v0, 0x0

    return v0
.end method

.method final g()Z
    .registers 2

    iget-boolean v0, p0, Lcom/unity3d/player/l;->d:Z

    return v0
.end method

.method public final toString()Ljava/lang/String;
    .registers 2

    invoke-super {p0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method
