###### Class com.helpshift.views.bottomsheet.HSBottomSheet (com.helpshift.views.bottomsheet.HSBottomSheet)
.class public Lcom/helpshift/views/bottomsheet/HSBottomSheet;
.super Ljava/lang/Object;
.source "HSBottomSheet.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;
    }
.end annotation


# instance fields
.field final bottomSheet:Landroid/view/ViewGroup;

.field final bottomSheetParentView:Landroid/view/View;

.field final bottomSheetWindow:Landroid/view/Window;

.field callbacks:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;",
            ">;"
        }
    .end annotation
.end field

.field final contentView:Landroid/view/View;

.field final dimOpacity:F

.field final enableDimAnimation:Z

.field final referenceWindowView:Landroid/view/View;

.field final viewToDim:Landroid/view/View;


# direct methods
.method constructor <init>(Landroid/view/View;Landroid/view/Window;Landroid/view/View;Landroid/view/View;ZFLandroid/view/View;Landroid/view/ViewGroup;)V
    .registers 10
    .param p4    # Landroid/view/View;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    .line 52
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 46
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    iput-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->callbacks:Ljava/util/List;

    .line 53
    iput-object p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->contentView:Landroid/view/View;

    .line 54
    iput-object p2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetWindow:Landroid/view/Window;

    .line 55
    iput-object p3, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->referenceWindowView:Landroid/view/View;

    .line 56
    iput-object p4, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    .line 57
    iput-boolean p5, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->enableDimAnimation:Z

    .line 58
    iput p6, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->dimOpacity:F

    .line 59
    iput-object p7, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetParentView:Landroid/view/View;

    .line 60
    iput-object p8, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheet:Landroid/view/ViewGroup;

    return-void
.end method

.method private attachBehaviourCallback()V
    .registers 3

    .line 160
    invoke-virtual {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->getBottomSheetBehaviour()Landroid/support/design/widget/BottomSheetBehavior;

    move-result-object v0

    new-instance v1, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;

    invoke-direct {v1, p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;-><init>(Lcom/helpshift/views/bottomsheet/HSBottomSheet;)V

    invoke-virtual {v0, v1}, Landroid/support/design/widget/BottomSheetBehavior;->setBottomSheetCallback(Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;)V

    return-void
.end method

.method private attachBottomSheetToWindow(Landroid/view/ViewGroup$LayoutParams;)V
    .registers 4

    .line 155
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetWindow:Landroid/view/Window;

    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetParentView:Landroid/view/View;

    invoke-virtual {v0, v1, p1}, Landroid/view/Window;->addContentView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    return-void
.end method

.method private initiateReferenceViewAttachment()V
    .registers 3

    .line 118
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->referenceWindowView:Landroid/view/View;

    invoke-static {v0}, Landroid/support/v4/view/ViewCompat;->isLaidOut(Landroid/view/View;)Z

    move-result v0

    if-eqz v0, :cond_c

    .line 119
    invoke-virtual {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->showOnReferenceView()V

    goto :goto_16

    .line 122
    :cond_c
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->referenceWindowView:Landroid/view/View;

    new-instance v1, Lcom/helpshift/views/bottomsheet/HSBottomSheet$1;

    invoke-direct {v1, p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet$1;-><init>(Lcom/helpshift/views/bottomsheet/HSBottomSheet;)V

    invoke-virtual {v0, v1}, Landroid/view/View;->post(Ljava/lang/Runnable;)Z

    :goto_16
    return-void
.end method


# virtual methods
.method public addBottomSheetCallback(Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;)V
    .registers 3
    .param p1    # Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    .line 107
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->callbacks:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    return-void
.end method

.method public getBottomSheetBehaviour()Landroid/support/design/widget/BottomSheetBehavior;
    .registers 2

    .line 231
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheet:Landroid/view/ViewGroup;

    invoke-static {v0}, Landroid/support/design/widget/BottomSheetBehavior;->from(Landroid/view/View;)Landroid/support/design/widget/BottomSheetBehavior;

    move-result-object v0

    return-object v0
.end method

.method public getBottomSheetContentView()Landroid/view/View;
    .registers 2

    .line 132
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->contentView:Landroid/view/View;

    return-object v0
.end method

.method getParamsForReferenceView()Landroid/view/ViewGroup$LayoutParams;
    .registers 3

    .line 148
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->contentView:Landroid/view/View;

    invoke-virtual {v0}, Landroid/view/View;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v0

    const/4 v1, -0x1

    .line 149
    iput v1, v0, Landroid/view/ViewGroup$LayoutParams;->height:I

    .line 150
    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->referenceWindowView:Landroid/view/View;

    invoke-virtual {v1}, Landroid/view/View;->getWidth()I

    move-result v1

    iput v1, v0, Landroid/view/ViewGroup$LayoutParams;->width:I

    return-object v0
.end method

.method getParamsForWindow()Landroid/view/ViewGroup$LayoutParams;
    .registers 3

    .line 141
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->contentView:Landroid/view/View;

    invoke-virtual {v0}, Landroid/view/View;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v0

    const/4 v1, -0x1

    .line 142
    iput v1, v0, Landroid/view/ViewGroup$LayoutParams;->height:I

    .line 143
    iput v1, v0, Landroid/view/ViewGroup$LayoutParams;->width:I

    return-object v0
.end method

.method public remove()V
    .registers 3

    .line 82
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetParentView:Landroid/view/View;

    invoke-static {v0}, Landroid/support/v4/view/ViewCompat;->isAttachedToWindow(Landroid/view/View;)Z

    move-result v0

    if-eqz v0, :cond_15

    .line 83
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetParentView:Landroid/view/View;

    invoke-virtual {v0}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetParentView:Landroid/view/View;

    invoke-virtual {v0, v1}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    .line 86
    :cond_15
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    if-eqz v0, :cond_2e

    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    invoke-static {v0}, Landroid/support/v4/view/ViewCompat;->isAttachedToWindow(Landroid/view/View;)Z

    move-result v0

    if-eqz v0, :cond_2e

    .line 87
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    invoke-virtual {v0}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    check-cast v0, Landroid/view/ViewGroup;

    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    invoke-virtual {v0, v1}, Landroid/view/ViewGroup;->removeView(Landroid/view/View;)V

    :cond_2e
    return-void
.end method

.method public removeAllBottomSheetCallbacks()V
    .registers 2

    .line 111
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->callbacks:Ljava/util/List;

    invoke-interface {v0}, Ljava/util/List;->clear()V

    return-void
.end method

.method public setDraggable(Z)V
    .registers 3

    .line 97
    invoke-virtual {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->getBottomSheetBehaviour()Landroid/support/design/widget/BottomSheetBehavior;

    move-result-object v0

    check-cast v0, Lcom/helpshift/views/bottomsheet/HSBottomSheetBehaviour;

    invoke-virtual {v0, p1}, Lcom/helpshift/views/bottomsheet/HSBottomSheetBehaviour;->setDraggable(Z)V

    return-void
.end method

.method setupBottomSheetView()V
    .registers 6

    const/4 v0, 0x2

    .line 203
    new-array v1, v0, [I

    .line 204
    iget-object v2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->referenceWindowView:Landroid/view/View;

    invoke-virtual {v2, v1}, Landroid/view/View;->getLocationInWindow([I)V

    .line 207
    iget-object v2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetWindow:Landroid/view/Window;

    invoke-virtual {v2}, Landroid/view/Window;->getDecorView()Landroid/view/View;

    move-result-object v2

    const/4 v3, 0x0

    if-eqz v2, :cond_22

    const v4, 0x1020002

    .line 209
    invoke-virtual {v2, v4}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v2

    if-eqz v2, :cond_22

    .line 211
    new-array v0, v0, [I

    .line 212
    invoke-virtual {v2, v0}, Landroid/view/View;->getLocationInWindow([I)V

    .line 213
    aget v0, v0, v3

    goto :goto_23

    :cond_22
    const/4 v0, 0x0

    .line 222
    :goto_23
    iget-object v2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetParentView:Landroid/view/View;

    aget v1, v1, v3

    sub-int/2addr v1, v0

    invoke-static {v3, v1}, Ljava/lang/Math;->max(II)I

    move-result v0

    int-to-float v0, v0

    invoke-virtual {v2, v0}, Landroid/view/View;->setX(F)V

    return-void
.end method

.method public show()V
    .registers 4

    .line 67
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheet:Landroid/view/ViewGroup;

    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->contentView:Landroid/view/View;

    invoke-virtual {v0, v1}, Landroid/view/ViewGroup;->addView(Landroid/view/View;)V

    .line 68
    invoke-direct {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->attachBehaviourCallback()V

    .line 70
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->referenceWindowView:Landroid/view/View;

    if-eqz v0, :cond_12

    .line 71
    invoke-direct {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->initiateReferenceViewAttachment()V

    goto :goto_1d

    .line 74
    :cond_12
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetWindow:Landroid/view/Window;

    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->bottomSheetParentView:Landroid/view/View;

    invoke-virtual {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->getParamsForWindow()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/view/Window;->addContentView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    :goto_1d
    return-void
.end method

.method showOnReferenceView()V
    .registers 2

    .line 136
    invoke-virtual {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->setupBottomSheetView()V

    .line 137
    invoke-virtual {p0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->getParamsForReferenceView()Landroid/view/ViewGroup$LayoutParams;

    move-result-object v0

    invoke-direct {p0, v0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->attachBottomSheetToWindow(Landroid/view/ViewGroup$LayoutParams;)V

    return-void
.end method

###### Class com.helpshift.views.bottomsheet.HSBottomSheet.AnonymousClass1 (com.helpshift.views.bottomsheet.HSBottomSheet$1)
.class Lcom/helpshift/views/bottomsheet/HSBottomSheet$1;
.super Ljava/lang/Object;
.source "HSBottomSheet.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/views/bottomsheet/HSBottomSheet;->initiateReferenceViewAttachment()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;


# direct methods
.method constructor <init>(Lcom/helpshift/views/bottomsheet/HSBottomSheet;)V
    .registers 2

    .line 122
    iput-object p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$1;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 2

    .line 125
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$1;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    invoke-virtual {v0}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->showOnReferenceView()V

    return-void
.end method

###### Class com.helpshift.views.bottomsheet.HSBottomSheet.AnonymousClass2 (com.helpshift.views.bottomsheet.HSBottomSheet$2)
.class Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;
.super Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;
.source "HSBottomSheet.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/views/bottomsheet/HSBottomSheet;->attachBehaviourCallback()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;


# direct methods
.method constructor <init>(Lcom/helpshift/views/bottomsheet/HSBottomSheet;)V
    .registers 2

    .line 160
    iput-object p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    invoke-direct {p0}, Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;-><init>()V

    return-void
.end method


# virtual methods
.method public onSlide(Landroid/view/View;F)V
    .registers 7
    .param p1    # Landroid/view/View;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 184
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-boolean v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->enableDimAnimation:Z

    if-eqz v0, :cond_26

    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    if-eqz v0, :cond_26

    const/4 v0, 0x0

    cmpl-float v1, p2, v0

    if-lez v1, :cond_12

    move v0, p2

    .line 187
    :cond_12
    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget v1, v1, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->dimOpacity:F

    mul-float v0, v0, v1

    .line 188
    iget-object v1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v1, v1, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    const/4 v2, 0x0

    const/high16 v3, -0x1000000

    invoke-static {v2, v3, v0}, Landroid/support/v4/graphics/ColorUtils;->blendARGB(IIF)I

    move-result v0

    invoke-virtual {v1, v0}, Landroid/view/View;->setBackgroundColor(I)V

    .line 191
    :cond_26
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->callbacks:Ljava/util/List;

    invoke-interface {v0}, Ljava/util/List;->size()I

    move-result v0

    if-lez v0, :cond_48

    .line 192
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->callbacks:Ljava/util/List;

    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_38
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_48

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;

    .line 193
    invoke-virtual {v1, p1, p2}, Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;->onSlide(Landroid/view/View;F)V

    goto :goto_38

    :cond_48
    return-void
.end method

.method public onStateChanged(Landroid/view/View;I)V
    .registers 5
    .param p1    # Landroid/view/View;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 164
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    if-eqz v0, :cond_1d

    const/4 v0, 0x3

    if-ne p2, v0, :cond_12

    .line 167
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Landroid/view/View;->setClickable(Z)V

    goto :goto_1d

    :cond_12
    const/4 v0, 0x4

    if-ne p2, v0, :cond_1d

    .line 171
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->viewToDim:Landroid/view/View;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/view/View;->setClickable(Z)V

    .line 175
    :cond_1d
    :goto_1d
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->callbacks:Ljava/util/List;

    invoke-interface {v0}, Ljava/util/List;->size()I

    move-result v0

    if-lez v0, :cond_3f

    .line 176
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$2;->this$0:Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v0, v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;->callbacks:Ljava/util/List;

    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_2f
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_3f

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;

    .line 177
    invoke-virtual {v1, p1, p2}, Landroid/support/design/widget/BottomSheetBehavior$BottomSheetCallback;->onStateChanged(Landroid/view/View;I)V

    goto :goto_2f

    :cond_3f
    return-void
.end method

###### Class com.helpshift.views.bottomsheet.HSBottomSheet.Builder (com.helpshift.views.bottomsheet.HSBottomSheet$Builder)
.class public Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;
.super Ljava/lang/Object;
.source "HSBottomSheet.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/views/bottomsheet/HSBottomSheet;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Builder"
.end annotation


# instance fields
.field private content:Landroid/view/View;

.field private dimOpacity:F

.field private enableDimAnimation:Z

.field private layoutId:I

.field private layoutWindow:Landroid/view/Window;

.field private referenceView:Landroid/view/View;


# direct methods
.method public constructor <init>(Landroid/view/Window;)V
    .registers 3
    .param p1    # Landroid/view/Window;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 251
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/high16 v0, 0x3f800000    # 1.0f

    .line 242
    iput v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->dimOpacity:F

    .line 252
    iput-object p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutWindow:Landroid/view/Window;

    return-void
.end method


# virtual methods
.method public contentView(I)Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;
    .registers 2
    .param p1    # I
        .annotation build Landroid/support/annotation/LayoutRes;
        .end annotation
    .end param

    .line 261
    iput p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutId:I

    return-object p0
.end method

.method public dimOpacity(F)Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;
    .registers 2

    .line 297
    iput p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->dimOpacity:F

    return-object p0
.end method

.method public enableDimAnimation(Z)Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;
    .registers 2

    .line 286
    iput-boolean p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->enableDimAnimation:Z

    return-object p0
.end method

.method public inflateAndBuild()Lcom/helpshift/views/bottomsheet/HSBottomSheet;
    .registers 14
    .annotation build Landroid/annotation/SuppressLint;
        value = {
            "InflateParams"
        }
    .end annotation

    .line 313
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutWindow:Landroid/view/Window;

    if-eqz v0, :cond_57

    .line 321
    iget-boolean v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->enableDimAnimation:Z

    const/4 v1, 0x0

    if-eqz v0, :cond_21

    .line 322
    new-instance v0, Landroid/view/View;

    iget-object v2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->referenceView:Landroid/view/View;

    invoke-virtual {v2}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object v2

    invoke-direct {v0, v2}, Landroid/view/View;-><init>(Landroid/content/Context;)V

    .line 323
    iget-object v2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutWindow:Landroid/view/Window;

    iget-object v3, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutWindow:Landroid/view/Window;

    invoke-virtual {v3}, Landroid/view/Window;->getAttributes()Landroid/view/WindowManager$LayoutParams;

    move-result-object v3

    invoke-virtual {v2, v0, v3}, Landroid/view/Window;->addContentView(Landroid/view/View;Landroid/view/ViewGroup$LayoutParams;)V

    move-object v8, v0

    goto :goto_22

    :cond_21
    move-object v8, v1

    .line 326
    :goto_22
    iget-object v0, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutWindow:Landroid/view/Window;

    invoke-virtual {v0}, Landroid/view/Window;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    .line 327
    iget v2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutId:I

    invoke-virtual {v0, v2, v1}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;)Landroid/view/View;

    move-result-object v2

    iput-object v2, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->content:Landroid/view/View;

    .line 328
    sget v2, Lcom/helpshift/R$layout;->hs__bottomsheet_wrapper:I

    invoke-virtual {v0, v2, v1}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;)Landroid/view/View;

    move-result-object v0

    move-object v11, v0

    check-cast v11, Landroid/support/design/widget/CoordinatorLayout;

    .line 329
    sget v0, Lcom/helpshift/R$id;->hs__bottom_sheet:I

    invoke-virtual {v11, v0}, Landroid/support/design/widget/CoordinatorLayout;->findViewById(I)Landroid/view/View;

    move-result-object v0

    move-object v12, v0

    check-cast v12, Landroid/widget/FrameLayout;

    .line 330
    new-instance v0, Lcom/helpshift/views/bottomsheet/HSBottomSheet;

    iget-object v5, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->content:Landroid/view/View;

    iget-object v6, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->layoutWindow:Landroid/view/Window;

    iget-object v7, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->referenceView:Landroid/view/View;

    iget-boolean v9, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->enableDimAnimation:Z

    iget v10, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->dimOpacity:F

    move-object v4, v0

    invoke-direct/range {v4 .. v12}, Lcom/helpshift/views/bottomsheet/HSBottomSheet;-><init>(Landroid/view/View;Landroid/view/Window;Landroid/view/View;Landroid/view/View;ZFLandroid/view/View;Landroid/view/ViewGroup;)V

    return-object v0

    .line 314
    :cond_57
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Bottomsheet layout window can not be null"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0
.end method

.method public referenceView(Landroid/view/View;)Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;
    .registers 2
    .param p1    # Landroid/view/View;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    .line 276
    iput-object p1, p0, Lcom/helpshift/views/bottomsheet/HSBottomSheet$Builder;->referenceView:Landroid/view/View;

    return-object p0
.end method
