###### Class com.unity3d.player.n (com.unity3d.player.n)
.class public final Lcom/unity3d/player/n;
.super Landroid/widget/FrameLayout;

# interfaces
.implements Landroid/media/MediaPlayer$OnBufferingUpdateListener;
.implements Landroid/media/MediaPlayer$OnCompletionListener;
.implements Landroid/media/MediaPlayer$OnPreparedListener;
.implements Landroid/media/MediaPlayer$OnVideoSizeChangedListener;
.implements Landroid/view/SurfaceHolder$Callback;
.implements Landroid/widget/MediaController$MediaPlayerControl;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity3d/player/n$b;,
        Lcom/unity3d/player/n$a;
    }
.end annotation


# static fields
.field private static a:Z = false


# instance fields
.field private final b:Landroid/content/Context;

.field private final c:Landroid/view/SurfaceView;

.field private final d:Landroid/view/SurfaceHolder;

.field private final e:Ljava/lang/String;

.field private final f:I

.field private final g:I

.field private final h:Z

.field private final i:J

.field private final j:J

.field private final k:Landroid/widget/FrameLayout;

.field private final l:Landroid/view/Display;

.field private m:I

.field private n:I

.field private o:I

.field private p:I

.field private q:Landroid/media/MediaPlayer;

.field private r:Landroid/widget/MediaController;

.field private s:Z

.field private t:Z

.field private u:I

.field private v:Z

.field private w:Z

.field private x:Lcom/unity3d/player/n$a;

.field private y:Lcom/unity3d/player/n$b;

.field private volatile z:I


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method protected constructor <init>(Landroid/content/Context;Ljava/lang/String;IIIZJJLcom/unity3d/player/n$a;)V
    .registers 13

    invoke-direct {p0, p1}, Landroid/widget/FrameLayout;-><init>(Landroid/content/Context;)V

    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/n;->s:Z

    iput-boolean v0, p0, Lcom/unity3d/player/n;->t:Z

    iput v0, p0, Lcom/unity3d/player/n;->u:I

    iput-boolean v0, p0, Lcom/unity3d/player/n;->v:Z

    iput-boolean v0, p0, Lcom/unity3d/player/n;->w:Z

    iput v0, p0, Lcom/unity3d/player/n;->z:I

    iput-object p11, p0, Lcom/unity3d/player/n;->x:Lcom/unity3d/player/n$a;

    iput-object p1, p0, Lcom/unity3d/player/n;->b:Landroid/content/Context;

    iput-object p0, p0, Lcom/unity3d/player/n;->k:Landroid/widget/FrameLayout;

    new-instance p11, Landroid/view/SurfaceView;

    invoke-direct {p11, p1}, Landroid/view/SurfaceView;-><init>(Landroid/content/Context;)V

    iput-object p11, p0, Lcom/unity3d/player/n;->c:Landroid/view/SurfaceView;

    iget-object p1, p0, Lcom/unity3d/player/n;->c:Landroid/view/SurfaceView;

    invoke-virtual {p1}, Landroid/view/SurfaceView;->getHolder()Landroid/view/SurfaceHolder;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/n;->d:Landroid/view/SurfaceHolder;

    iget-object p1, p0, Lcom/unity3d/player/n;->d:Landroid/view/SurfaceHolder;

    invoke-interface {p1, p0}, Landroid/view/SurfaceHolder;->addCallback(Landroid/view/SurfaceHolder$Callback;)V

    iget-object p1, p0, Lcom/unity3d/player/n;->d:Landroid/view/SurfaceHolder;

    const/4 p11, 0x3

    invoke-interface {p1, p11}, Landroid/view/SurfaceHolder;->setType(I)V

    iget-object p1, p0, Lcom/unity3d/player/n;->k:Landroid/widget/FrameLayout;

    invoke-virtual {p1, p3}, Landroid/widget/FrameLayout;->setBackgroundColor(I)V

    iget-object p1, p0, Lcom/unity3d/player/n;->k:Landroid/widget/FrameLayout;

    iget-object p11, p0, Lcom/unity3d/player/n;->c:Landroid/view/SurfaceView;

    invoke-virtual {p1, p11}, Landroid/widget/FrameLayout;->addView(Landroid/view/View;)V

    iget-object p1, p0, Lcom/unity3d/player/n;->b:Landroid/content/Context;

    const-string p11, "window"

    invoke-virtual {p1, p11}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Landroid/view/WindowManager;

    invoke-interface {p1}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/n;->l:Landroid/view/Display;

    iput-object p2, p0, Lcom/unity3d/player/n;->e:Ljava/lang/String;

    iput p4, p0, Lcom/unity3d/player/n;->f:I

    iput p5, p0, Lcom/unity3d/player/n;->g:I

    iput-boolean p6, p0, Lcom/unity3d/player/n;->h:Z

    iput-wide p7, p0, Lcom/unity3d/player/n;->i:J

    iput-wide p9, p0, Lcom/unity3d/player/n;->j:J

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_6f

    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "fileName: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-object p2, p0, Lcom/unity3d/player/n;->e:Ljava/lang/String;

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_6f
    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_84

    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "backgroundColor: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_84
    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_9b

    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "controlMode: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget p2, p0, Lcom/unity3d/player/n;->f:I

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9b
    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_b2

    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "scalingMode: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget p2, p0, Lcom/unity3d/player/n;->g:I

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_b2
    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_c9

    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "isURL: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-boolean p2, p0, Lcom/unity3d/player/n;->h:Z

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_c9
    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_e0

    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "videoOffset: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-wide p2, p0, Lcom/unity3d/player/n;->i:J

    invoke-virtual {p1, p2, p3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_e0
    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_f7

    new-instance p1, Ljava/lang/StringBuilder;

    const-string p2, "videoLength: "

    invoke-direct {p1, p2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    iget-wide p2, p0, Lcom/unity3d/player/n;->j:J

    invoke-virtual {p1, p2, p3}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_f7
    const/4 p1, 0x1

    invoke-virtual {p0, p1}, Lcom/unity3d/player/n;->setFocusable(Z)V

    invoke-virtual {p0, p1}, Lcom/unity3d/player/n;->setFocusableInTouchMode(Z)V

    return-void
.end method

.method private a(I)V
    .registers 3

    iput p1, p0, Lcom/unity3d/player/n;->z:I

    iget-object p1, p0, Lcom/unity3d/player/n;->x:Lcom/unity3d/player/n$a;

    if-eqz p1, :cond_d

    iget-object p1, p0, Lcom/unity3d/player/n;->x:Lcom/unity3d/player/n$a;

    iget v0, p0, Lcom/unity3d/player/n;->z:I

    invoke-interface {p1, v0}, Lcom/unity3d/player/n$a;->a(I)V

    :cond_d
    return-void
.end method

.method static synthetic a(Ljava/lang/String;)V
    .registers 1

    invoke-static {p0}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    return-void
.end method

.method private static b(Ljava/lang/String;)V
    .registers 4

    const-string v0, "Video"

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "VideoPlayer: "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v0, p0}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    return-void
.end method

.method static synthetic b()Z
    .registers 1

    sget-boolean v0, Lcom/unity3d/player/n;->a:Z

    return v0
.end method

.method private c()V
    .registers 9

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_1e

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    iget-object v1, p0, Lcom/unity3d/player/n;->d:Landroid/view/SurfaceHolder;

    invoke-virtual {v0, v1}, Landroid/media/MediaPlayer;->setDisplay(Landroid/view/SurfaceHolder;)V

    iget-boolean v0, p0, Lcom/unity3d/player/n;->v:Z

    if-nez v0, :cond_1d

    sget-boolean v0, Lcom/unity3d/player/n;->a:Z

    if-eqz v0, :cond_18

    const-string v0, "Resuming playback"

    invoke-static {v0}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_18
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->start()V

    :cond_1d
    return-void

    :cond_1e
    const/4 v0, 0x0

    invoke-direct {p0, v0}, Lcom/unity3d/player/n;->a(I)V

    invoke-virtual {p0}, Lcom/unity3d/player/n;->doCleanUp()V

    :try_start_25
    new-instance v0, Landroid/media/MediaPlayer;

    invoke-direct {v0}, Landroid/media/MediaPlayer;-><init>()V

    iput-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    iget-boolean v0, p0, Lcom/unity3d/player/n;->h:Z

    if-eqz v0, :cond_3e

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    iget-object v1, p0, Lcom/unity3d/player/n;->b:Landroid/content/Context;

    iget-object v2, p0, Lcom/unity3d/player/n;->e:Ljava/lang/String;

    invoke-static {v2}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/media/MediaPlayer;->setDataSource(Landroid/content/Context;Landroid/net/Uri;)V

    goto :goto_92

    :cond_3e
    iget-wide v0, p0, Lcom/unity3d/player/n;->j:J

    const-wide/16 v2, 0x0

    cmp-long v4, v0, v2

    if-eqz v4, :cond_5e

    new-instance v0, Ljava/io/FileInputStream;

    iget-object v1, p0, Lcom/unity3d/player/n;->e:Ljava/lang/String;

    invoke-direct {v0, v1}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V

    iget-object v2, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Ljava/io/FileInputStream;->getFD()Ljava/io/FileDescriptor;

    move-result-object v3

    iget-wide v4, p0, Lcom/unity3d/player/n;->i:J

    iget-wide v6, p0, Lcom/unity3d/player/n;->j:J

    invoke-virtual/range {v2 .. v7}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;JJ)V

    :goto_5a
    invoke-virtual {v0}, Ljava/io/FileInputStream;->close()V

    goto :goto_92

    :cond_5e
    invoke-virtual {p0}, Lcom/unity3d/player/n;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/res/Resources;->getAssets()Landroid/content/res/AssetManager;

    move-result-object v0
    :try_end_66
    .catch Ljava/lang/Exception; {:try_start_25 .. :try_end_66} :catch_d0

    :try_start_66
    iget-object v1, p0, Lcom/unity3d/player/n;->e:Ljava/lang/String;

    invoke-virtual {v0, v1}, Landroid/content/res/AssetManager;->openFd(Ljava/lang/String;)Landroid/content/res/AssetFileDescriptor;

    move-result-object v0

    iget-object v1, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->getFileDescriptor()Ljava/io/FileDescriptor;

    move-result-object v2

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->getStartOffset()J

    move-result-wide v3

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->getLength()J

    move-result-wide v5

    invoke-virtual/range {v1 .. v6}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;JJ)V

    invoke-virtual {v0}, Landroid/content/res/AssetFileDescriptor;->close()V
    :try_end_80
    .catch Ljava/io/IOException; {:try_start_66 .. :try_end_80} :catch_81
    .catch Ljava/lang/Exception; {:try_start_66 .. :try_end_80} :catch_d0

    goto :goto_92

    :catch_81
    :try_start_81
    new-instance v0, Ljava/io/FileInputStream;

    iget-object v1, p0, Lcom/unity3d/player/n;->e:Ljava/lang/String;

    invoke-direct {v0, v1}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V

    iget-object v1, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Ljava/io/FileInputStream;->getFD()Ljava/io/FileDescriptor;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/media/MediaPlayer;->setDataSource(Ljava/io/FileDescriptor;)V

    goto :goto_5a

    :goto_92
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    iget-object v1, p0, Lcom/unity3d/player/n;->d:Landroid/view/SurfaceHolder;

    invoke-virtual {v0, v1}, Landroid/media/MediaPlayer;->setDisplay(Landroid/view/SurfaceHolder;)V

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Landroid/media/MediaPlayer;->setScreenOnWhilePlaying(Z)V

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnBufferingUpdateListener(Landroid/media/MediaPlayer$OnBufferingUpdateListener;)V

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnCompletionListener(Landroid/media/MediaPlayer$OnCompletionListener;)V

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnPreparedListener(Landroid/media/MediaPlayer$OnPreparedListener;)V

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p0}, Landroid/media/MediaPlayer;->setOnVideoSizeChangedListener(Landroid/media/MediaPlayer$OnVideoSizeChangedListener;)V

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    const/4 v1, 0x3

    invoke-virtual {v0, v1}, Landroid/media/MediaPlayer;->setAudioStreamType(I)V

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->prepareAsync()V

    new-instance v0, Lcom/unity3d/player/n$b;

    invoke-direct {v0, p0, p0}, Lcom/unity3d/player/n$b;-><init>(Lcom/unity3d/player/n;Lcom/unity3d/player/n;)V

    iput-object v0, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    new-instance v0, Ljava/lang/Thread;

    iget-object v1, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    invoke-direct {v0, v1}, Ljava/lang/Thread;-><init>(Ljava/lang/Runnable;)V

    invoke-virtual {v0}, Ljava/lang/Thread;->start()V
    :try_end_cf
    .catch Ljava/lang/Exception; {:try_start_81 .. :try_end_cf} :catch_d0

    return-void

    :catch_d0
    move-exception v0

    sget-boolean v1, Lcom/unity3d/player/n;->a:Z

    if-eqz v1, :cond_ed

    new-instance v1, Ljava/lang/StringBuilder;

    const-string v2, "error: "

    invoke-direct {v1, v2}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_ed
    const/4 v0, 0x2

    invoke-direct {p0, v0}, Lcom/unity3d/player/n;->a(I)V

    return-void
.end method

.method private d()V
    .registers 2

    invoke-virtual {p0}, Lcom/unity3d/player/n;->isPlaying()Z

    move-result v0

    if-eqz v0, :cond_7

    return-void

    :cond_7
    const/4 v0, 0x1

    invoke-direct {p0, v0}, Lcom/unity3d/player/n;->a(I)V

    sget-boolean v0, Lcom/unity3d/player/n;->a:Z

    if-eqz v0, :cond_14

    const-string v0, "startVideoPlayback"

    invoke-static {v0}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_14
    invoke-virtual {p0}, Lcom/unity3d/player/n;->updateVideoLayout()V

    iget-boolean v0, p0, Lcom/unity3d/player/n;->v:Z

    if-nez v0, :cond_1e

    invoke-virtual {p0}, Lcom/unity3d/player/n;->start()V

    :cond_1e
    return-void
.end method


# virtual methods
.method public final CancelOnPrepare()V
    .registers 2

    const/4 v0, 0x2

    invoke-direct {p0, v0}, Lcom/unity3d/player/n;->a(I)V

    return-void
.end method

.method final a()Z
    .registers 2

    iget-boolean v0, p0, Lcom/unity3d/player/n;->v:Z

    return v0
.end method

.method public final canPause()Z
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

.method public final canSeekBackward()Z
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

.method public final canSeekForward()Z
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

.method protected final destroyPlayer()V
    .registers 2

    sget-boolean v0, Lcom/unity3d/player/n;->a:Z

    if-eqz v0, :cond_9

    const-string v0, "destroyPlayer"

    invoke-static {v0}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9
    iget-boolean v0, p0, Lcom/unity3d/player/n;->v:Z

    if-nez v0, :cond_10

    invoke-virtual {p0}, Lcom/unity3d/player/n;->pause()V

    :cond_10
    invoke-virtual {p0}, Lcom/unity3d/player/n;->doCleanUp()V

    return-void
.end method

.method protected final doCleanUp()V
    .registers 3

    iget-object v0, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    const/4 v1, 0x0

    if-eqz v0, :cond_c

    iget-object v0, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    invoke-virtual {v0}, Lcom/unity3d/player/n$b;->a()V

    iput-object v1, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    :cond_c
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-eqz v0, :cond_17

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->release()V

    iput-object v1, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    :cond_17
    const/4 v0, 0x0

    iput v0, p0, Lcom/unity3d/player/n;->o:I

    iput v0, p0, Lcom/unity3d/player/n;->p:I

    iput-boolean v0, p0, Lcom/unity3d/player/n;->t:Z

    iput-boolean v0, p0, Lcom/unity3d/player/n;->s:Z

    return-void
.end method

.method public final getBufferPercentage()I
    .registers 2

    iget-boolean v0, p0, Lcom/unity3d/player/n;->h:Z

    if-eqz v0, :cond_7

    iget v0, p0, Lcom/unity3d/player/n;->u:I

    return v0

    :cond_7
    const/16 v0, 0x64

    return v0
.end method

.method public final getCurrentPosition()I
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-nez v0, :cond_6

    const/4 v0, 0x0

    return v0

    :cond_6
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->getCurrentPosition()I

    move-result v0

    return v0
.end method

.method public final getDuration()I
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-nez v0, :cond_6

    const/4 v0, 0x0

    return v0

    :cond_6
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->getDuration()I

    move-result v0

    return v0
.end method

.method public final isPlaying()Z
    .registers 5

    iget-boolean v0, p0, Lcom/unity3d/player/n;->t:Z

    const/4 v1, 0x1

    const/4 v2, 0x0

    if-eqz v0, :cond_c

    iget-boolean v0, p0, Lcom/unity3d/player/n;->s:Z

    if-eqz v0, :cond_c

    const/4 v0, 0x1

    goto :goto_d

    :cond_c
    const/4 v0, 0x0

    :goto_d
    iget-object v3, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-nez v3, :cond_15

    if-nez v0, :cond_14

    return v1

    :cond_14
    return v2

    :cond_15
    iget-object v3, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v3}, Landroid/media/MediaPlayer;->isPlaying()Z

    move-result v3

    if-nez v3, :cond_21

    if-nez v0, :cond_20

    goto :goto_21

    :cond_20
    return v2

    :cond_21
    :goto_21
    return v1
.end method

.method public final onBufferingUpdate(Landroid/media/MediaPlayer;I)V
    .registers 4

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_15

    new-instance p1, Ljava/lang/StringBuilder;

    const-string v0, "onBufferingUpdate percent:"

    invoke-direct {p1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_15
    iput p2, p0, Lcom/unity3d/player/n;->u:I

    return-void
.end method

.method public final onCompletion(Landroid/media/MediaPlayer;)V
    .registers 2

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_9

    const-string p1, "onCompletion called"

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9
    invoke-virtual {p0}, Lcom/unity3d/player/n;->destroyPlayer()V

    const/4 p1, 0x3

    invoke-direct {p0, p1}, Lcom/unity3d/player/n;->a(I)V

    return-void
.end method

.method public final onKeyDown(ILandroid/view/KeyEvent;)Z
    .registers 5

    const/4 v0, 0x4

    if-eq p1, v0, :cond_21

    iget v0, p0, Lcom/unity3d/player/n;->f:I

    const/4 v1, 0x2

    if-ne v0, v1, :cond_11

    if-eqz p1, :cond_11

    invoke-virtual {p2}, Landroid/view/KeyEvent;->isSystem()Z

    move-result v0

    if-nez v0, :cond_11

    goto :goto_21

    :cond_11
    iget-object v0, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    if-eqz v0, :cond_1c

    iget-object v0, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    invoke-virtual {v0, p1, p2}, Landroid/widget/MediaController;->onKeyDown(ILandroid/view/KeyEvent;)Z

    move-result p1

    return p1

    :cond_1c
    invoke-super {p0, p1, p2}, Landroid/widget/FrameLayout;->onKeyDown(ILandroid/view/KeyEvent;)Z

    move-result p1

    return p1

    :cond_21
    :goto_21
    invoke-virtual {p0}, Lcom/unity3d/player/n;->destroyPlayer()V

    const/4 p1, 0x3

    invoke-direct {p0, p1}, Lcom/unity3d/player/n;->a(I)V

    const/4 p1, 0x1

    return p1
.end method

.method public final onPrepared(Landroid/media/MediaPlayer;)V
    .registers 4

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_9

    const-string p1, "onPrepared called"

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9
    iget-object p1, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    if-eqz p1, :cond_15

    iget-object p1, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    invoke-virtual {p1}, Lcom/unity3d/player/n$b;->a()V

    const/4 p1, 0x0

    iput-object p1, p0, Lcom/unity3d/player/n;->y:Lcom/unity3d/player/n$b;

    :cond_15
    iget p1, p0, Lcom/unity3d/player/n;->f:I

    const/4 v0, 0x1

    if-eqz p1, :cond_1e

    iget p1, p0, Lcom/unity3d/player/n;->f:I

    if-ne p1, v0, :cond_3b

    :cond_1e
    new-instance p1, Landroid/widget/MediaController;

    iget-object v1, p0, Lcom/unity3d/player/n;->b:Landroid/content/Context;

    invoke-direct {p1, v1}, Landroid/widget/MediaController;-><init>(Landroid/content/Context;)V

    iput-object p1, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    iget-object p1, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    invoke-virtual {p1, p0}, Landroid/widget/MediaController;->setMediaPlayer(Landroid/widget/MediaController$MediaPlayerControl;)V

    iget-object p1, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    invoke-virtual {p1, p0}, Landroid/widget/MediaController;->setAnchorView(Landroid/view/View;)V

    iget-object p1, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    invoke-virtual {p1, v0}, Landroid/widget/MediaController;->setEnabled(Z)V

    iget-object p1, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    invoke-virtual {p1}, Landroid/widget/MediaController;->show()V

    :cond_3b
    iput-boolean v0, p0, Lcom/unity3d/player/n;->t:Z

    iget-boolean p1, p0, Lcom/unity3d/player/n;->t:Z

    if-eqz p1, :cond_48

    iget-boolean p1, p0, Lcom/unity3d/player/n;->s:Z

    if-eqz p1, :cond_48

    invoke-direct {p0}, Lcom/unity3d/player/n;->d()V

    :cond_48
    return-void
.end method

.method public final onTouchEvent(Landroid/view/MotionEvent;)Z
    .registers 5

    invoke-virtual {p1}, Landroid/view/MotionEvent;->getAction()I

    move-result v0

    and-int/lit16 v0, v0, 0xff

    iget v1, p0, Lcom/unity3d/player/n;->f:I

    const/4 v2, 0x2

    if-ne v1, v2, :cond_16

    if-nez v0, :cond_16

    invoke-virtual {p0}, Lcom/unity3d/player/n;->destroyPlayer()V

    const/4 p1, 0x3

    invoke-direct {p0, p1}, Lcom/unity3d/player/n;->a(I)V

    const/4 p1, 0x1

    return p1

    :cond_16
    iget-object v0, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    if-eqz v0, :cond_21

    iget-object v0, p0, Lcom/unity3d/player/n;->r:Landroid/widget/MediaController;

    invoke-virtual {v0, p1}, Landroid/widget/MediaController;->onTouchEvent(Landroid/view/MotionEvent;)Z

    move-result p1

    return p1

    :cond_21
    invoke-super {p0, p1}, Landroid/widget/FrameLayout;->onTouchEvent(Landroid/view/MotionEvent;)Z

    move-result p1

    return p1
.end method

.method public final onVideoSizeChanged(Landroid/media/MediaPlayer;II)V
    .registers 5

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_1d

    new-instance p1, Ljava/lang/StringBuilder;

    const-string v0, "onVideoSizeChanged called "

    invoke-direct {p1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v0, "x"

    invoke-virtual {p1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_1d
    if-eqz p2, :cond_35

    if-nez p3, :cond_22

    goto :goto_35

    :cond_22
    const/4 p1, 0x1

    iput-boolean p1, p0, Lcom/unity3d/player/n;->s:Z

    iput p2, p0, Lcom/unity3d/player/n;->o:I

    iput p3, p0, Lcom/unity3d/player/n;->p:I

    iget-boolean p1, p0, Lcom/unity3d/player/n;->t:Z

    if-eqz p1, :cond_34

    iget-boolean p1, p0, Lcom/unity3d/player/n;->s:Z

    if-eqz p1, :cond_34

    invoke-direct {p0}, Lcom/unity3d/player/n;->d()V

    :cond_34
    return-void

    :cond_35
    :goto_35
    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_57

    new-instance p1, Ljava/lang/StringBuilder;

    const-string v0, "invalid video width("

    invoke-direct {p1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p2, ") or height("

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p2, ")"

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_57
    return-void
.end method

.method public final pause()V
    .registers 2

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget-boolean v0, p0, Lcom/unity3d/player/n;->w:Z

    if-eqz v0, :cond_e

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->pause()V

    :cond_e
    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/unity3d/player/n;->v:Z

    return-void
.end method

.method public final seekTo(I)V
    .registers 3

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-nez v0, :cond_5

    return-void

    :cond_5
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0, p1}, Landroid/media/MediaPlayer;->seekTo(I)V

    return-void
.end method

.method public final start()V
    .registers 2

    sget-boolean v0, Lcom/unity3d/player/n;->a:Z

    if-eqz v0, :cond_9

    const-string v0, "Start"

    invoke-static {v0}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-nez v0, :cond_e

    return-void

    :cond_e
    iget-boolean v0, p0, Lcom/unity3d/player/n;->w:Z

    if-eqz v0, :cond_17

    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    invoke-virtual {v0}, Landroid/media/MediaPlayer;->start()V

    :cond_17
    const/4 v0, 0x0

    iput-boolean v0, p0, Lcom/unity3d/player/n;->v:Z

    return-void
.end method

.method public final surfaceChanged(Landroid/view/SurfaceHolder;III)V
    .registers 6

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_25

    new-instance p1, Ljava/lang/StringBuilder;

    const-string v0, "surfaceChanged called "

    invoke-direct {p1, v0}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p2, " "

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p2, "x"

    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1, p4}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_25
    iget p1, p0, Lcom/unity3d/player/n;->m:I

    if-ne p1, p3, :cond_2d

    iget p1, p0, Lcom/unity3d/player/n;->n:I

    if-eq p1, p4, :cond_38

    :cond_2d
    iput p3, p0, Lcom/unity3d/player/n;->m:I

    iput p4, p0, Lcom/unity3d/player/n;->n:I

    iget-boolean p1, p0, Lcom/unity3d/player/n;->w:Z

    if-eqz p1, :cond_38

    invoke-virtual {p0}, Lcom/unity3d/player/n;->updateVideoLayout()V

    :cond_38
    return-void
.end method

.method public final surfaceCreated(Landroid/view/SurfaceHolder;)V
    .registers 2

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_9

    const-string p1, "surfaceCreated called"

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9
    const/4 p1, 0x1

    iput-boolean p1, p0, Lcom/unity3d/player/n;->w:Z

    invoke-direct {p0}, Lcom/unity3d/player/n;->c()V

    return-void
.end method

.method public final surfaceDestroyed(Landroid/view/SurfaceHolder;)V
    .registers 2

    sget-boolean p1, Lcom/unity3d/player/n;->a:Z

    if-eqz p1, :cond_9

    const-string p1, "surfaceDestroyed called"

    invoke-static {p1}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9
    const/4 p1, 0x0

    iput-boolean p1, p0, Lcom/unity3d/player/n;->w:Z

    return-void
.end method

.method protected final updateVideoLayout()V
    .registers 7

    sget-boolean v0, Lcom/unity3d/player/n;->a:Z

    if-eqz v0, :cond_9

    const-string v0, "updateVideoLayout"

    invoke-static {v0}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_9
    iget-object v0, p0, Lcom/unity3d/player/n;->q:Landroid/media/MediaPlayer;

    if-nez v0, :cond_e

    return-void

    :cond_e
    iget v0, p0, Lcom/unity3d/player/n;->m:I

    if-eqz v0, :cond_16

    iget v0, p0, Lcom/unity3d/player/n;->n:I

    if-nez v0, :cond_34

    :cond_16
    iget-object v0, p0, Lcom/unity3d/player/n;->b:Landroid/content/Context;

    const-string v1, "window"

    invoke-virtual {v0, v1}, Landroid/content/Context;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/view/WindowManager;

    invoke-interface {v0}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object v1

    invoke-virtual {v1}, Landroid/view/Display;->getWidth()I

    move-result v1

    iput v1, p0, Lcom/unity3d/player/n;->m:I

    invoke-interface {v0}, Landroid/view/WindowManager;->getDefaultDisplay()Landroid/view/Display;

    move-result-object v0

    invoke-virtual {v0}, Landroid/view/Display;->getHeight()I

    move-result v0

    iput v0, p0, Lcom/unity3d/player/n;->n:I

    :cond_34
    iget v0, p0, Lcom/unity3d/player/n;->m:I

    iget v1, p0, Lcom/unity3d/player/n;->n:I

    iget-boolean v2, p0, Lcom/unity3d/player/n;->s:Z

    if-eqz v2, :cond_73

    iget v2, p0, Lcom/unity3d/player/n;->o:I

    int-to-float v2, v2

    iget v3, p0, Lcom/unity3d/player/n;->p:I

    int-to-float v3, v3

    div-float/2addr v2, v3

    iget v3, p0, Lcom/unity3d/player/n;->m:I

    int-to-float v3, v3

    iget v4, p0, Lcom/unity3d/player/n;->n:I

    int-to-float v4, v4

    div-float/2addr v3, v4

    iget v4, p0, Lcom/unity3d/player/n;->g:I

    const/4 v5, 0x1

    if-ne v4, v5, :cond_60

    cmpg-float v3, v3, v2

    if-gtz v3, :cond_59

    :goto_53
    iget v1, p0, Lcom/unity3d/player/n;->m:I

    int-to-float v1, v1

    div-float/2addr v1, v2

    float-to-int v1, v1

    goto :goto_7c

    :cond_59
    iget v0, p0, Lcom/unity3d/player/n;->n:I

    int-to-float v0, v0

    mul-float v0, v0, v2

    float-to-int v0, v0

    goto :goto_7c

    :cond_60
    iget v4, p0, Lcom/unity3d/player/n;->g:I

    const/4 v5, 0x2

    if-ne v4, v5, :cond_6a

    cmpl-float v3, v3, v2

    if-ltz v3, :cond_59

    goto :goto_53

    :cond_6a
    iget v2, p0, Lcom/unity3d/player/n;->g:I

    if-nez v2, :cond_7c

    iget v0, p0, Lcom/unity3d/player/n;->o:I

    iget v1, p0, Lcom/unity3d/player/n;->p:I

    goto :goto_7c

    :cond_73
    sget-boolean v2, Lcom/unity3d/player/n;->a:Z

    if-eqz v2, :cond_7c

    const-string v2, "updateVideoLayout: Video size is not known yet"

    invoke-static {v2}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_7c
    :goto_7c
    iget v2, p0, Lcom/unity3d/player/n;->m:I

    if-ne v2, v0, :cond_84

    iget v2, p0, Lcom/unity3d/player/n;->n:I

    if-eq v2, v1, :cond_af

    :cond_84
    sget-boolean v2, Lcom/unity3d/player/n;->a:Z

    if-eqz v2, :cond_a1

    new-instance v2, Ljava/lang/StringBuilder;

    const-string v3, "frameWidth = "

    invoke-direct {v2, v3}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v3, "; frameHeight = "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-static {v2}, Lcom/unity3d/player/n;->b(Ljava/lang/String;)V

    :cond_a1
    new-instance v2, Landroid/widget/FrameLayout$LayoutParams;

    const/16 v3, 0x11

    invoke-direct {v2, v0, v1, v3}, Landroid/widget/FrameLayout$LayoutParams;-><init>(III)V

    iget-object v0, p0, Lcom/unity3d/player/n;->k:Landroid/widget/FrameLayout;

    iget-object v1, p0, Lcom/unity3d/player/n;->c:Landroid/view/SurfaceView;

    invoke-virtual {v0, v1, v2}, Landroid/widget/FrameLayout;->updateViewLayout(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    :cond_af
    return-void
.end method

###### Class com.unity3d.player.n.a (com.unity3d.player.n$a)
.class public interface abstract Lcom/unity3d/player/n$a;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/n;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "a"
.end annotation


# virtual methods
.method public abstract a(I)V
.end method

###### Class com.unity3d.player.n.b (com.unity3d.player.n$b)
.class public final Lcom/unity3d/player/n$b;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/n;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1
    name = "b"
.end annotation


# instance fields
.field final synthetic a:Lcom/unity3d/player/n;

.field private b:Lcom/unity3d/player/n;

.field private c:Z


# direct methods
.method public constructor <init>(Lcom/unity3d/player/n;Lcom/unity3d/player/n;)V
    .registers 3

    iput-object p1, p0, Lcom/unity3d/player/n$b;->a:Lcom/unity3d/player/n;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    iput-object p2, p0, Lcom/unity3d/player/n$b;->b:Lcom/unity3d/player/n;

    const/4 p1, 0x0

    iput-boolean p1, p0, Lcom/unity3d/player/n$b;->c:Z

    return-void
.end method


# virtual methods
.method public final a()V
    .registers 2

    const/4 v0, 0x1

    iput-boolean v0, p0, Lcom/unity3d/player/n$b;->c:Z

    return-void
.end method

.method public final run()V
    .registers 3

    const-wide/16 v0, 0x1388

    :try_start_2
    invoke-static {v0, v1}, Ljava/lang/Thread;->sleep(J)V
    :try_end_5
    .catch Ljava/lang/InterruptedException; {:try_start_2 .. :try_end_5} :catch_6

    goto :goto_d

    :catch_6
    invoke-static {}, Ljava/lang/Thread;->currentThread()Ljava/lang/Thread;

    move-result-object v0

    invoke-virtual {v0}, Ljava/lang/Thread;->interrupt()V

    :goto_d
    iget-boolean v0, p0, Lcom/unity3d/player/n$b;->c:Z

    if-nez v0, :cond_21

    invoke-static {}, Lcom/unity3d/player/n;->b()Z

    move-result v0

    if-eqz v0, :cond_1c

    const-string v0, "Stopping the video player due to timeout."

    invoke-static {v0}, Lcom/unity3d/player/n;->a(Ljava/lang/String;)V

    :cond_1c
    iget-object v0, p0, Lcom/unity3d/player/n$b;->b:Lcom/unity3d/player/n;

    invoke-virtual {v0}, Lcom/unity3d/player/n;->CancelOnPrepare()V

    :cond_21
    return-void
.end method
