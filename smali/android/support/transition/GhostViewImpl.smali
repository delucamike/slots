###### Class android.support.transition.GhostViewImpl (android.support.transition.GhostViewImpl)
.class interface abstract Landroid/support/transition/GhostViewImpl;
.super Ljava/lang/Object;
.source "GhostViewImpl.java"


# annotations
.annotation build Landroid/support/annotation/RequiresApi;
    value = 0xe
.end annotation

.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Landroid/support/transition/GhostViewImpl$Creator;
    }
.end annotation


# virtual methods
.method public abstract reserveEndViewTransition(Landroid/view/ViewGroup;Landroid/view/View;)V
.end method

.method public abstract setVisibility(I)V
.end method

###### Class android.support.transition.GhostViewImpl.Creator (android.support.transition.GhostViewImpl$Creator)
.class public interface abstract Landroid/support/transition/GhostViewImpl$Creator;
.super Ljava/lang/Object;
.source "GhostViewImpl.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Landroid/support/transition/GhostViewImpl;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "Creator"
.end annotation


# virtual methods
.method public abstract addGhost(Landroid/view/View;Landroid/view/ViewGroup;Landroid/graphics/Matrix;)Landroid/support/transition/GhostViewImpl;
.end method

.method public abstract removeGhost(Landroid/view/View;)V
.end method
