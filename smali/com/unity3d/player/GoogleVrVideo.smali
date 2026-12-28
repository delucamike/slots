###### Class com.unity3d.player.GoogleVrVideo (com.unity3d.player.GoogleVrVideo)
.class public interface abstract Lcom/unity3d/player/GoogleVrVideo;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity3d/player/GoogleVrVideo$GoogleVrVideoCallbacks;
    }
.end annotation


# virtual methods
.method public abstract deregisterGoogleVrVideoListener(Lcom/unity3d/player/GoogleVrVideo$GoogleVrVideoCallbacks;)V
.end method

.method public abstract registerGoogleVrVideoListener(Lcom/unity3d/player/GoogleVrVideo$GoogleVrVideoCallbacks;)V
.end method

.method public abstract setVideoLocationTransform([F)V
.end method

###### Class com.unity3d.player.GoogleVrVideo.GoogleVrVideoCallbacks (com.unity3d.player.GoogleVrVideo$GoogleVrVideoCallbacks)
.class public interface abstract Lcom/unity3d/player/GoogleVrVideo$GoogleVrVideoCallbacks;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/GoogleVrVideo;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "GoogleVrVideoCallbacks"
.end annotation


# virtual methods
.method public abstract onFrameAvailable()V
.end method

.method public abstract onSurfaceAvailable(Landroid/view/Surface;)V
.end method

.method public abstract onSurfaceUnavailable()V
.end method
