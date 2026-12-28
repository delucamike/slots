###### Class com.unity3d.player.j (com.unity3d.player.j)
.class public final Lcom/unity3d/player/j;
.super Landroid/view/View;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity3d/player/j$a;
    }
.end annotation


# instance fields
.field final a:I

.field final b:I

.field c:Landroid/graphics/Bitmap;

.field d:Landroid/graphics/Bitmap;


# direct methods
.method public constructor <init>(Landroid/content/Context;I)V
    .registers 5

    invoke-direct {p0, p1}, Landroid/view/View;-><init>(Landroid/content/Context;)V

    iput p2, p0, Lcom/unity3d/player/j;->a:I

    invoke-virtual {p0}, Lcom/unity3d/player/j;->getResources()Landroid/content/res/Resources;

    move-result-object p1

    const-string p2, "unity_static_splash"

    const-string v0, "drawable"

    invoke-virtual {p0}, Lcom/unity3d/player/j;->getContext()Landroid/content/Context;

    move-result-object v1

    invoke-virtual {v1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p1, p2, v0, v1}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result p1

    iput p1, p0, Lcom/unity3d/player/j;->b:I

    iget p1, p0, Lcom/unity3d/player/j;->b:I

    if-eqz p1, :cond_22

    invoke-virtual {p0}, Lcom/unity3d/player/j;->forceLayout()V

    :cond_22
    return-void
.end method


# virtual methods
.method public final onDetachedFromWindow()V
    .registers 3

    invoke-super {p0}, Landroid/view/View;->onDetachedFromWindow()V

    iget-object v0, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    const/4 v1, 0x0

    if-eqz v0, :cond_f

    iget-object v0, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    invoke-virtual {v0}, Landroid/graphics/Bitmap;->recycle()V

    iput-object v1, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    :cond_f
    iget-object v0, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    if-eqz v0, :cond_1a

    iget-object v0, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    invoke-virtual {v0}, Landroid/graphics/Bitmap;->recycle()V

    iput-object v1, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    :cond_1a
    return-void
.end method

.method public final onLayout(ZIIII)V
    .registers 13

    iget p1, p0, Lcom/unity3d/player/j;->b:I

    if-nez p1, :cond_5

    return-void

    :cond_5
    iget-object p1, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    const/4 p2, 0x0

    if-nez p1, :cond_1d

    new-instance p1, Landroid/graphics/BitmapFactory$Options;

    invoke-direct {p1}, Landroid/graphics/BitmapFactory$Options;-><init>()V

    iput-boolean p2, p1, Landroid/graphics/BitmapFactory$Options;->inScaled:Z

    invoke-virtual {p0}, Lcom/unity3d/player/j;->getResources()Landroid/content/res/Resources;

    move-result-object p3

    iget p4, p0, Lcom/unity3d/player/j;->b:I

    invoke-static {p3, p4, p1}, Landroid/graphics/BitmapFactory;->decodeResource(Landroid/content/res/Resources;ILandroid/graphics/BitmapFactory$Options;)Landroid/graphics/Bitmap;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    :cond_1d
    iget-object p1, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    invoke-virtual {p1}, Landroid/graphics/Bitmap;->getWidth()I

    move-result p1

    iget-object p3, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    invoke-virtual {p3}, Landroid/graphics/Bitmap;->getHeight()I

    move-result p3

    invoke-virtual {p0}, Lcom/unity3d/player/j;->getWidth()I

    move-result p4

    invoke-virtual {p0}, Lcom/unity3d/player/j;->getHeight()I

    move-result p5

    if-eqz p4, :cond_cc

    if-nez p5, :cond_37

    goto/16 :goto_cc

    :cond_37
    int-to-float v0, p1

    int-to-float v1, p3

    div-float/2addr v0, v1

    int-to-float v1, p4

    int-to-float v2, p5

    div-float v3, v1, v2

    cmpg-float v3, v3, v0

    const/4 v4, 0x1

    if-gtz v3, :cond_45

    const/4 v3, 0x1

    goto :goto_46

    :cond_45
    const/4 v3, 0x0

    :goto_46
    sget-object v5, Lcom/unity3d/player/j$1;->a:[I

    iget v6, p0, Lcom/unity3d/player/j;->a:I

    sub-int/2addr v6, v4

    aget v5, v5, v6

    packed-switch v5, :pswitch_data_ce

    goto :goto_6c

    :pswitch_51
    iget p1, p0, Lcom/unity3d/player/j;->a:I

    sget p3, Lcom/unity3d/player/j$a;->c:I

    if-ne p1, p3, :cond_59

    const/4 p1, 0x1

    goto :goto_5a

    :cond_59
    const/4 p1, 0x0

    :goto_5a
    xor-int/2addr p1, v3

    if-eqz p1, :cond_68

    div-float/2addr v1, v0

    float-to-int p3, v1

    move p1, p4

    goto :goto_6c

    :pswitch_61
    if-ge p4, p1, :cond_66

    div-float/2addr v1, v0

    float-to-int p3, v1

    move p1, p4

    :cond_66
    if-ge p5, p3, :cond_6c

    :cond_68
    mul-float v2, v2, v0

    float-to-int p1, v2

    move p3, p5

    :cond_6c
    :goto_6c
    iget-object p4, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    if-eqz p4, :cond_8f

    iget-object p4, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    invoke-virtual {p4}, Landroid/graphics/Bitmap;->getWidth()I

    move-result p4

    if-ne p4, p1, :cond_81

    iget-object p4, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    invoke-virtual {p4}, Landroid/graphics/Bitmap;->getHeight()I

    move-result p4

    if-ne p4, p3, :cond_81

    return-void

    :cond_81
    iget-object p4, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    iget-object p5, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    if-eq p4, p5, :cond_8f

    iget-object p4, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    invoke-virtual {p4}, Landroid/graphics/Bitmap;->recycle()V

    const/4 p4, 0x0

    iput-object p4, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    :cond_8f
    iget-object p4, p0, Lcom/unity3d/player/j;->c:Landroid/graphics/Bitmap;

    invoke-static {p4, p1, p3, v4}, Landroid/graphics/Bitmap;->createScaledBitmap(Landroid/graphics/Bitmap;IIZ)Landroid/graphics/Bitmap;

    move-result-object p1

    iput-object p1, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    iget-object p1, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    invoke-virtual {p0}, Lcom/unity3d/player/j;->getResources()Landroid/content/res/Resources;

    move-result-object p3

    invoke-virtual {p3}, Landroid/content/res/Resources;->getDisplayMetrics()Landroid/util/DisplayMetrics;

    move-result-object p3

    iget p3, p3, Landroid/util/DisplayMetrics;->densityDpi:I

    invoke-virtual {p1, p3}, Landroid/graphics/Bitmap;->setDensity(I)V

    new-instance p1, Landroid/graphics/drawable/ColorDrawable;

    const/high16 p3, -0x1000000

    invoke-direct {p1, p3}, Landroid/graphics/drawable/ColorDrawable;-><init>(I)V

    new-instance p3, Landroid/graphics/drawable/BitmapDrawable;

    invoke-virtual {p0}, Lcom/unity3d/player/j;->getResources()Landroid/content/res/Resources;

    move-result-object p4

    iget-object p5, p0, Lcom/unity3d/player/j;->d:Landroid/graphics/Bitmap;

    invoke-direct {p3, p4, p5}, Landroid/graphics/drawable/BitmapDrawable;-><init>(Landroid/content/res/Resources;Landroid/graphics/Bitmap;)V

    const/16 p4, 0x11

    invoke-virtual {p3, p4}, Landroid/graphics/drawable/BitmapDrawable;->setGravity(I)V

    new-instance p4, Landroid/graphics/drawable/LayerDrawable;

    const/4 p5, 0x2

    new-array p5, p5, [Landroid/graphics/drawable/Drawable;

    aput-object p1, p5, p2

    aput-object p3, p5, v4

    invoke-direct {p4, p5}, Landroid/graphics/drawable/LayerDrawable;-><init>([Landroid/graphics/drawable/Drawable;)V

    invoke-virtual {p0, p4}, Lcom/unity3d/player/j;->setBackground(Landroid/graphics/drawable/Drawable;)V

    :cond_cc
    :goto_cc
    return-void

    nop

    :pswitch_data_ce
    .packed-switch 0x1
        :pswitch_61
        :pswitch_51
        :pswitch_51
    .end packed-switch
.end method

###### Class com.unity3d.player.j.AnonymousClass1 (com.unity3d.player.j$1)
.class final synthetic Lcom/unity3d/player/j$1;
.super Ljava/lang/Object;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/j;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic a:[I


# direct methods
.method static constructor <clinit>()V
    .registers 4

    invoke-static {}, Lcom/unity3d/player/j$a;->a()[I

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/unity3d/player/j$1;->a:[I

    const/4 v0, 0x1

    :try_start_a
    sget-object v1, Lcom/unity3d/player/j$1;->a:[I

    sget v2, Lcom/unity3d/player/j$a;->a:I

    sub-int/2addr v2, v0

    aput v0, v1, v2
    :try_end_11
    .catch Ljava/lang/NoSuchFieldError; {:try_start_a .. :try_end_11} :catch_11

    :catch_11
    :try_start_11
    sget-object v1, Lcom/unity3d/player/j$1;->a:[I

    sget v2, Lcom/unity3d/player/j$a;->b:I

    sub-int/2addr v2, v0

    const/4 v3, 0x2

    aput v3, v1, v2
    :try_end_19
    .catch Ljava/lang/NoSuchFieldError; {:try_start_11 .. :try_end_19} :catch_19

    :catch_19
    :try_start_19
    sget-object v1, Lcom/unity3d/player/j$1;->a:[I

    sget v2, Lcom/unity3d/player/j$a;->c:I

    sub-int/2addr v2, v0

    const/4 v0, 0x3

    aput v0, v1, v2
    :try_end_21
    .catch Ljava/lang/NoSuchFieldError; {:try_start_19 .. :try_end_21} :catch_21

    :catch_21
    return-void
.end method

###### Class com.unity3d.player.j.a (com.unity3d.player.j$a)
.class final Lcom/unity3d/player/j$a;
.super Ljava/lang/Enum;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity3d/player/j;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4018
    name = "a"
.end annotation


# static fields
.field public static final enum a:I = 0x1

.field public static final enum b:I = 0x2

.field public static final enum c:I = 0x3

.field private static final synthetic d:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    const/4 v0, 0x3

    new-array v0, v0, [I

    sget v1, Lcom/unity3d/player/j$a;->a:I

    const/4 v2, 0x0

    aput v1, v0, v2

    sget v1, Lcom/unity3d/player/j$a;->b:I

    const/4 v2, 0x1

    aput v1, v0, v2

    sget v1, Lcom/unity3d/player/j$a;->c:I

    const/4 v2, 0x2

    aput v1, v0, v2

    sput-object v0, Lcom/unity3d/player/j$a;->d:[I

    return-void
.end method

.method public static a()[I
    .registers 1

    sget-object v0, Lcom/unity3d/player/j$a;->d:[I

    invoke-virtual {v0}, [I->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [I

    return-object v0
.end method
