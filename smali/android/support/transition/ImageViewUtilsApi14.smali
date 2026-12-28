###### Class android.support.transition.ImageViewUtilsApi14 (android.support.transition.ImageViewUtilsApi14)
.class Landroid/support/transition/ImageViewUtilsApi14;
.super Ljava/lang/Object;
.source "ImageViewUtilsApi14.java"

# interfaces
.implements Landroid/support/transition/ImageViewUtilsImpl;


# annotations
.annotation build Landroid/support/annotation/RequiresApi;
    value = 0xe
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 26
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public animateTransform(Landroid/widget/ImageView;Landroid/graphics/Matrix;)V
    .registers 3

    .line 42
    invoke-virtual {p1, p2}, Landroid/widget/ImageView;->setImageMatrix(Landroid/graphics/Matrix;)V

    return-void
.end method

.method public reserveEndAnimateTransform(Landroid/widget/ImageView;Landroid/animation/Animator;)V
    .registers 4

    .line 47
    new-instance v0, Landroid/support/transition/ImageViewUtilsApi14$1;

    invoke-direct {v0, p0, p1}, Landroid/support/transition/ImageViewUtilsApi14$1;-><init>(Landroid/support/transition/ImageViewUtilsApi14;Landroid/widget/ImageView;)V

    invoke-virtual {p2, v0}, Landroid/animation/Animator;->addListener(Landroid/animation/Animator$AnimatorListener;)V

    return-void
.end method

.method public startAnimateTransform(Landroid/widget/ImageView;)V
    .registers 4

    .line 30
    invoke-virtual {p1}, Landroid/widget/ImageView;->getScaleType()Landroid/widget/ImageView$ScaleType;

    move-result-object v0

    .line 31
    sget v1, Landroid/support/transition/R$id;->save_scale_type:I

    invoke-virtual {p1, v1, v0}, Landroid/widget/ImageView;->setTag(ILjava/lang/Object;)V

    .line 32
    sget-object v1, Landroid/widget/ImageView$ScaleType;->MATRIX:Landroid/widget/ImageView$ScaleType;

    if-ne v0, v1, :cond_17

    .line 33
    sget v0, Landroid/support/transition/R$id;->save_image_matrix:I

    invoke-virtual {p1}, Landroid/widget/ImageView;->getImageMatrix()Landroid/graphics/Matrix;

    move-result-object v1

    invoke-virtual {p1, v0, v1}, Landroid/widget/ImageView;->setTag(ILjava/lang/Object;)V

    goto :goto_1c

    .line 35
    :cond_17
    sget-object v0, Landroid/widget/ImageView$ScaleType;->MATRIX:Landroid/widget/ImageView$ScaleType;

    invoke-virtual {p1, v0}, Landroid/widget/ImageView;->setScaleType(Landroid/widget/ImageView$ScaleType;)V

    .line 37
    :goto_1c
    sget-object v0, Landroid/support/transition/MatrixUtils;->IDENTITY_MATRIX:Landroid/graphics/Matrix;

    invoke-virtual {p1, v0}, Landroid/widget/ImageView;->setImageMatrix(Landroid/graphics/Matrix;)V

    return-void
.end method

###### Class android.support.transition.ImageViewUtilsApi14.AnonymousClass1 (android.support.transition.ImageViewUtilsApi14$1)
.class Landroid/support/transition/ImageViewUtilsApi14$1;
.super Landroid/animation/AnimatorListenerAdapter;
.source "ImageViewUtilsApi14.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Landroid/support/transition/ImageViewUtilsApi14;->reserveEndAnimateTransform(Landroid/widget/ImageView;Landroid/animation/Animator;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Landroid/support/transition/ImageViewUtilsApi14;

.field final synthetic val$view:Landroid/widget/ImageView;


# direct methods
.method constructor <init>(Landroid/support/transition/ImageViewUtilsApi14;Landroid/widget/ImageView;)V
    .registers 3

    .line 47
    iput-object p1, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->this$0:Landroid/support/transition/ImageViewUtilsApi14;

    iput-object p2, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->val$view:Landroid/widget/ImageView;

    invoke-direct {p0}, Landroid/animation/AnimatorListenerAdapter;-><init>()V

    return-void
.end method


# virtual methods
.method public onAnimationEnd(Landroid/animation/Animator;)V
    .registers 6

    .line 50
    iget-object v0, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->val$view:Landroid/widget/ImageView;

    sget v1, Landroid/support/transition/R$id;->save_scale_type:I

    .line 51
    invoke-virtual {v0, v1}, Landroid/widget/ImageView;->getTag(I)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/widget/ImageView$ScaleType;

    .line 52
    iget-object v1, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->val$view:Landroid/widget/ImageView;

    invoke-virtual {v1, v0}, Landroid/widget/ImageView;->setScaleType(Landroid/widget/ImageView$ScaleType;)V

    .line 53
    iget-object v1, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->val$view:Landroid/widget/ImageView;

    sget v2, Landroid/support/transition/R$id;->save_scale_type:I

    const/4 v3, 0x0

    invoke-virtual {v1, v2, v3}, Landroid/widget/ImageView;->setTag(ILjava/lang/Object;)V

    .line 54
    sget-object v1, Landroid/widget/ImageView$ScaleType;->MATRIX:Landroid/widget/ImageView$ScaleType;

    if-ne v0, v1, :cond_31

    .line 55
    iget-object v0, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->val$view:Landroid/widget/ImageView;

    iget-object v1, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->val$view:Landroid/widget/ImageView;

    sget v2, Landroid/support/transition/R$id;->save_image_matrix:I

    invoke-virtual {v1, v2}, Landroid/widget/ImageView;->getTag(I)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/graphics/Matrix;

    invoke-virtual {v0, v1}, Landroid/widget/ImageView;->setImageMatrix(Landroid/graphics/Matrix;)V

    .line 56
    iget-object v0, p0, Landroid/support/transition/ImageViewUtilsApi14$1;->val$view:Landroid/widget/ImageView;

    sget v1, Landroid/support/transition/R$id;->save_image_matrix:I

    invoke-virtual {v0, v1, v3}, Landroid/widget/ImageView;->setTag(ILjava/lang/Object;)V

    .line 58
    :cond_31
    invoke-virtual {p1, p0}, Landroid/animation/Animator;->removeListener(Landroid/animation/Animator$AnimatorListener;)V

    return-void
.end method
