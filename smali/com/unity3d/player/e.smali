###### Class com.unity3d.player.e (com.unity3d.player.e)
.class final Lcom/unity3d/player/e;
.super Ljava/lang/Object;


# static fields
.field protected static a:Z = false


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method protected static Log(ILjava/lang/String;)V
    .registers 3

    sget-boolean v0, Lcom/unity3d/player/e;->a:Z

    if-eqz v0, :cond_5

    return-void

    :cond_5
    const/4 v0, 0x6

    if-ne p0, v0, :cond_d

    const-string v0, "Unity"

    invoke-static {v0, p1}, Landroid/util/Log;->e(Ljava/lang/String;Ljava/lang/String;)I

    :cond_d
    const/4 v0, 0x5

    if-ne p0, v0, :cond_15

    const-string p0, "Unity"

    invoke-static {p0, p1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    :cond_15
    return-void
.end method
