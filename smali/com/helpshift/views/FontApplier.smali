###### Class com.helpshift.views.FontApplier (com.helpshift.views.FontApplier)
.class public final Lcom/helpshift/views/FontApplier;
.super Ljava/lang/Object;
.source "FontApplier.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/views/FontApplier$FontLayoutListener;
    }
.end annotation


# static fields
.field public static final TAG:Ljava/lang/String; = "HS_FontApplier"

.field private static typeface:Landroid/graphics/Typeface; = null

.field private static typefaceInitialisationTried:Z = false

.field private static typefaceSpan:Lcom/helpshift/views/HSTypefaceSpan;


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method private constructor <init>()V
    .registers 1

    .line 23
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static apply(Landroid/app/Dialog;)V
    .registers 2

    const v0, 0x1020002

    .line 36
    invoke-virtual {p0, v0}, Landroid/app/Dialog;->findViewById(I)Landroid/view/View;

    move-result-object p0

    .line 37
    invoke-static {p0}, Lcom/helpshift/views/FontApplier;->apply(Landroid/view/View;)V

    return-void
.end method

.method public static apply(Landroid/view/View;)V
    .registers 3

    .line 41
    invoke-virtual {p0}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/views/FontApplier;->initTypeface(Landroid/content/Context;)V

    .line 42
    sget-object v0, Lcom/helpshift/views/FontApplier;->typeface:Landroid/graphics/Typeface;

    if-nez v0, :cond_c

    return-void

    .line 45
    :cond_c
    invoke-virtual {p0}, Landroid/view/View;->getViewTreeObserver()Landroid/view/ViewTreeObserver;

    move-result-object v0

    new-instance v1, Lcom/helpshift/views/FontApplier$FontLayoutListener;

    invoke-direct {v1, p0}, Lcom/helpshift/views/FontApplier$FontLayoutListener;-><init>(Landroid/view/View;)V

    invoke-virtual {v0, v1}, Landroid/view/ViewTreeObserver;->addOnGlobalLayoutListener(Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;)V

    return-void
.end method

.method public static apply(Landroid/widget/TextView;)V
    .registers 2

    .line 28
    invoke-virtual {p0}, Landroid/widget/TextView;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/views/FontApplier;->initTypeface(Landroid/content/Context;)V

    .line 29
    sget-object v0, Lcom/helpshift/views/FontApplier;->typeface:Landroid/graphics/Typeface;

    if-nez v0, :cond_c

    return-void

    .line 32
    :cond_c
    sget-object v0, Lcom/helpshift/views/FontApplier;->typeface:Landroid/graphics/Typeface;

    invoke-virtual {p0, v0}, Landroid/widget/TextView;->setTypeface(Landroid/graphics/Typeface;)V

    return-void
.end method

.method static applyInternal(Landroid/view/View;)V
    .registers 3

    .line 49
    instance-of v0, p0, Landroid/widget/TextView;

    if-eqz v0, :cond_a

    .line 50
    check-cast p0, Landroid/widget/TextView;

    invoke-static {p0}, Lcom/helpshift/views/FontApplier;->apply(Landroid/widget/TextView;)V

    goto :goto_21

    .line 52
    :cond_a
    instance-of v0, p0, Landroid/view/ViewGroup;

    if-eqz v0, :cond_21

    .line 53
    check-cast p0, Landroid/view/ViewGroup;

    const/4 v0, 0x0

    .line 54
    :goto_11
    invoke-virtual {p0}, Landroid/view/ViewGroup;->getChildCount()I

    move-result v1

    if-ge v0, v1, :cond_21

    .line 55
    invoke-virtual {p0, v0}, Landroid/view/ViewGroup;->getChildAt(I)Landroid/view/View;

    move-result-object v1

    invoke-static {v1}, Lcom/helpshift/views/FontApplier;->applyInternal(Landroid/view/View;)V

    add-int/lit8 v0, v0, 0x1

    goto :goto_11

    :cond_21
    :goto_21
    return-void
.end method

.method public static getFontPath()Ljava/lang/String;
    .registers 1
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .line 70
    invoke-static {}, Lcom/helpshift/model/InfoModelFactory;->getInstance()Lcom/helpshift/model/InfoModelFactory;

    move-result-object v0

    iget-object v0, v0, Lcom/helpshift/model/InfoModelFactory;->appInfoModel:Lcom/helpshift/model/AppInfoModel;

    invoke-virtual {v0}, Lcom/helpshift/model/AppInfoModel;->getFontPath()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public static getTypefaceSpan()Lcom/helpshift/views/HSTypefaceSpan;
    .registers 2
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .line 62
    sget-object v0, Lcom/helpshift/views/FontApplier;->typeface:Landroid/graphics/Typeface;

    if-eqz v0, :cond_11

    sget-object v0, Lcom/helpshift/views/FontApplier;->typefaceSpan:Lcom/helpshift/views/HSTypefaceSpan;

    if-nez v0, :cond_11

    .line 63
    new-instance v0, Lcom/helpshift/views/HSTypefaceSpan;

    sget-object v1, Lcom/helpshift/views/FontApplier;->typeface:Landroid/graphics/Typeface;

    invoke-direct {v0, v1}, Lcom/helpshift/views/HSTypefaceSpan;-><init>(Landroid/graphics/Typeface;)V

    sput-object v0, Lcom/helpshift/views/FontApplier;->typefaceSpan:Lcom/helpshift/views/HSTypefaceSpan;

    .line 65
    :cond_11
    sget-object v0, Lcom/helpshift/views/FontApplier;->typefaceSpan:Lcom/helpshift/views/HSTypefaceSpan;

    return-object v0
.end method

.method private static initTypeface(Landroid/content/Context;)V
    .registers 5

    .line 74
    invoke-static {}, Lcom/helpshift/views/FontApplier;->getFontPath()Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_3d

    .line 75
    sget-object v1, Lcom/helpshift/views/FontApplier;->typeface:Landroid/graphics/Typeface;

    if-nez v1, :cond_3d

    sget-boolean v1, Lcom/helpshift/views/FontApplier;->typefaceInitialisationTried:Z

    if-nez v1, :cond_3d

    const/4 v1, 0x1

    .line 77
    :try_start_f
    invoke-virtual {p0}, Landroid/content/Context;->getAssets()Landroid/content/res/AssetManager;

    move-result-object p0

    invoke-static {p0, v0}, Landroid/graphics/Typeface;->createFromAsset(Landroid/content/res/AssetManager;Ljava/lang/String;)Landroid/graphics/Typeface;

    move-result-object p0

    sput-object p0, Lcom/helpshift/views/FontApplier;->typeface:Landroid/graphics/Typeface;
    :try_end_19
    .catch Ljava/lang/Exception; {:try_start_f .. :try_end_19} :catch_1e
    .catchall {:try_start_f .. :try_end_19} :catchall_1c

    .line 83
    :goto_19
    sput-boolean v1, Lcom/helpshift/views/FontApplier;->typefaceInitialisationTried:Z

    goto :goto_3d

    :catchall_1c
    move-exception p0

    goto :goto_3a

    :catch_1e
    move-exception p0

    :try_start_1f
    const-string v0, "HS_FontApplier"

    .line 80
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Typeface initialisation failed. Using default typeface. "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v0, p0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;)V
    :try_end_39
    .catchall {:try_start_1f .. :try_end_39} :catchall_1c

    goto :goto_19

    .line 83
    :goto_3a
    sput-boolean v1, Lcom/helpshift/views/FontApplier;->typefaceInitialisationTried:Z

    .line 84
    throw p0

    :cond_3d
    :goto_3d
    return-void
.end method

###### Class com.helpshift.views.FontApplier.FontLayoutListener (com.helpshift.views.FontApplier$FontLayoutListener)
.class Lcom/helpshift/views/FontApplier$FontLayoutListener;
.super Ljava/lang/Object;
.source "FontApplier.java"

# interfaces
.implements Landroid/view/ViewTreeObserver$OnGlobalLayoutListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/views/FontApplier;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "FontLayoutListener"
.end annotation


# instance fields
.field private final viewRef:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Landroid/view/View;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>(Landroid/view/View;)V
    .registers 3

    .line 92
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 93
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/helpshift/views/FontApplier$FontLayoutListener;->viewRef:Ljava/lang/ref/WeakReference;

    return-void
.end method


# virtual methods
.method public onGlobalLayout()V
    .registers 2

    .line 98
    iget-object v0, p0, Lcom/helpshift/views/FontApplier$FontLayoutListener;->viewRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/view/View;

    if-nez v0, :cond_b

    return-void

    .line 102
    :cond_b
    invoke-static {v0}, Lcom/helpshift/views/FontApplier;->applyInternal(Landroid/view/View;)V

    return-void
.end method
