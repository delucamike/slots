###### Class com.bhvr.nativereview.AndroidNativeReview (com.bhvr.nativereview.AndroidNativeReview)
.class public Lcom/bhvr/nativereview/AndroidNativeReview;
.super Ljava/lang/Object;
.source "AndroidNativeReview.java"


# static fields
.field private static KeyListener:Landroid/content/DialogInterface$OnKeyListener; = null

.field private static _kCallback:Lcom/bhvr/nativereview/ICallback; = null

.field private static _kDecline:Ljava/lang/String; = "Decline"

.field private static _kOutsideRate:Ljava/lang/String; = "OutsideRate"

.field private static _kRemind:Ljava/lang/String; = "Remind"

.field private static _kUrlMarket:Ljava/lang/String; = "market://details?id="


# direct methods
.method static constructor <clinit>()V
    .registers 1

    .line 72
    new-instance v0, Lcom/bhvr/nativereview/AndroidNativeReview$4;

    invoke-direct {v0}, Lcom/bhvr/nativereview/AndroidNativeReview$4;-><init>()V

    sput-object v0, Lcom/bhvr/nativereview/AndroidNativeReview;->KeyListener:Landroid/content/DialogInterface$OnKeyListener;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 17
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method private static GetTheme()I
    .registers 2

    .line 66
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x15

    if-lt v0, v1, :cond_a

    const v0, 0x1030239

    goto :goto_d

    :cond_a
    const v0, 0x103006f

    :goto_d
    return v0
.end method

.method public static GoToRatingPage(Ljava/lang/String;)V
    .registers 3

    .line 59
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    sget-object v1, Lcom/bhvr/nativereview/AndroidNativeReview;->_kUrlMarket:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object p0

    .line 60
    new-instance v0, Landroid/content/Intent;

    const-string v1, "android.intent.action.VIEW"

    invoke-direct {v0, v1, p0}, Landroid/content/Intent;-><init>(Ljava/lang/String;Landroid/net/Uri;)V

    .line 61
    sget-object p0, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    invoke-virtual {p0, v0}, Landroid/app/Activity;->startActivity(Landroid/content/Intent;)V

    return-void
.end method

.method public static ShowRatePopup(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/nativereview/ICallback;)V
    .registers 10

    .line 27
    sput-object p5, Lcom/bhvr/nativereview/AndroidNativeReview;->_kCallback:Lcom/bhvr/nativereview/ICallback;

    .line 28
    new-instance v0, Landroid/app/AlertDialog$Builder;

    new-instance v1, Landroid/view/ContextThemeWrapper;

    sget-object v2, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->GetTheme()I

    move-result v3

    invoke-direct {v1, v2, v3}, Landroid/view/ContextThemeWrapper;-><init>(Landroid/content/Context;I)V

    invoke-direct {v0, v1}, Landroid/app/AlertDialog$Builder;-><init>(Landroid/content/Context;)V

    .line 29
    invoke-virtual {v0, p0}, Landroid/app/AlertDialog$Builder;->setTitle(Ljava/lang/CharSequence;)Landroid/app/AlertDialog$Builder;

    .line 30
    invoke-virtual {v0, p1}, Landroid/app/AlertDialog$Builder;->setMessage(Ljava/lang/CharSequence;)Landroid/app/AlertDialog$Builder;

    .line 31
    new-instance p0, Lcom/bhvr/nativereview/AndroidNativeReview$1;

    invoke-direct {p0, p5}, Lcom/bhvr/nativereview/AndroidNativeReview$1;-><init>(Lcom/bhvr/nativereview/ICallback;)V

    invoke-virtual {v0, p2, p0}, Landroid/app/AlertDialog$Builder;->setPositiveButton(Ljava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)Landroid/app/AlertDialog$Builder;

    .line 38
    new-instance p0, Lcom/bhvr/nativereview/AndroidNativeReview$2;

    invoke-direct {p0, p5}, Lcom/bhvr/nativereview/AndroidNativeReview$2;-><init>(Lcom/bhvr/nativereview/ICallback;)V

    invoke-virtual {v0, p4, p0}, Landroid/app/AlertDialog$Builder;->setNegativeButton(Ljava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)Landroid/app/AlertDialog$Builder;

    .line 46
    new-instance p0, Lcom/bhvr/nativereview/AndroidNativeReview$3;

    invoke-direct {p0, p5}, Lcom/bhvr/nativereview/AndroidNativeReview$3;-><init>(Lcom/bhvr/nativereview/ICallback;)V

    invoke-virtual {v0, p3, p0}, Landroid/app/AlertDialog$Builder;->setNeutralButton(Ljava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)Landroid/app/AlertDialog$Builder;

    .line 53
    sget-object p0, Lcom/bhvr/nativereview/AndroidNativeReview;->KeyListener:Landroid/content/DialogInterface$OnKeyListener;

    invoke-virtual {v0, p0}, Landroid/app/AlertDialog$Builder;->setOnKeyListener(Landroid/content/DialogInterface$OnKeyListener;)Landroid/app/AlertDialog$Builder;

    const/4 p0, 0x0

    .line 54
    invoke-virtual {v0, p0}, Landroid/app/AlertDialog$Builder;->setCancelable(Z)Landroid/app/AlertDialog$Builder;

    .line 55
    invoke-virtual {v0}, Landroid/app/AlertDialog$Builder;->show()Landroid/app/AlertDialog;

    return-void
.end method

.method static synthetic access$000()Ljava/lang/String;
    .registers 1

    .line 17
    sget-object v0, Lcom/bhvr/nativereview/AndroidNativeReview;->_kOutsideRate:Ljava/lang/String;

    return-object v0
.end method

.method static synthetic access$100()Ljava/lang/String;
    .registers 1

    .line 17
    sget-object v0, Lcom/bhvr/nativereview/AndroidNativeReview;->_kDecline:Ljava/lang/String;

    return-object v0
.end method

.method static synthetic access$200()Ljava/lang/String;
    .registers 1

    .line 17
    sget-object v0, Lcom/bhvr/nativereview/AndroidNativeReview;->_kRemind:Ljava/lang/String;

    return-object v0
.end method

.method static synthetic access$300()Lcom/bhvr/nativereview/ICallback;
    .registers 1

    .line 17
    sget-object v0, Lcom/bhvr/nativereview/AndroidNativeReview;->_kCallback:Lcom/bhvr/nativereview/ICallback;

    return-object v0
.end method

###### Class com.bhvr.nativereview.AndroidNativeReview.AnonymousClass1 (com.bhvr.nativereview.AndroidNativeReview$1)
.class final Lcom/bhvr/nativereview/AndroidNativeReview$1;
.super Ljava/lang/Object;
.source "AndroidNativeReview.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/bhvr/nativereview/AndroidNativeReview;->ShowRatePopup(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/nativereview/ICallback;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$callback:Lcom/bhvr/nativereview/ICallback;


# direct methods
.method constructor <init>(Lcom/bhvr/nativereview/ICallback;)V
    .registers 2

    .line 31
    iput-object p1, p0, Lcom/bhvr/nativereview/AndroidNativeReview$1;->val$callback:Lcom/bhvr/nativereview/ICallback;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 4

    const-string p1, "AndroidRatePopup"

    const-string p2, "OnRateCallBack"

    .line 34
    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$000()Ljava/lang/String;

    move-result-object v0

    invoke-static {p1, p2, v0}, Lcom/unity3d/player/UnityPlayer;->UnitySendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    .line 35
    iget-object p1, p0, Lcom/bhvr/nativereview/AndroidNativeReview$1;->val$callback:Lcom/bhvr/nativereview/ICallback;

    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$000()Ljava/lang/String;

    move-result-object p2

    invoke-interface {p1, p2}, Lcom/bhvr/nativereview/ICallback;->onCallback(Ljava/lang/String;)V

    return-void
.end method

###### Class com.bhvr.nativereview.AndroidNativeReview.AnonymousClass2 (com.bhvr.nativereview.AndroidNativeReview$2)
.class final Lcom/bhvr/nativereview/AndroidNativeReview$2;
.super Ljava/lang/Object;
.source "AndroidNativeReview.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/bhvr/nativereview/AndroidNativeReview;->ShowRatePopup(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/nativereview/ICallback;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$callback:Lcom/bhvr/nativereview/ICallback;


# direct methods
.method constructor <init>(Lcom/bhvr/nativereview/ICallback;)V
    .registers 2

    .line 38
    iput-object p1, p0, Lcom/bhvr/nativereview/AndroidNativeReview$2;->val$callback:Lcom/bhvr/nativereview/ICallback;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 4

    const-string p1, "AndroidRatePopup"

    const-string p2, "OnRateCallBack"

    .line 41
    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$100()Ljava/lang/String;

    move-result-object v0

    invoke-static {p1, p2, v0}, Lcom/unity3d/player/UnityPlayer;->UnitySendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    .line 42
    iget-object p1, p0, Lcom/bhvr/nativereview/AndroidNativeReview$2;->val$callback:Lcom/bhvr/nativereview/ICallback;

    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$100()Ljava/lang/String;

    move-result-object p2

    invoke-interface {p1, p2}, Lcom/bhvr/nativereview/ICallback;->onCallback(Ljava/lang/String;)V

    return-void
.end method

###### Class com.bhvr.nativereview.AndroidNativeReview.AnonymousClass3 (com.bhvr.nativereview.AndroidNativeReview$3)
.class final Lcom/bhvr/nativereview/AndroidNativeReview$3;
.super Ljava/lang/Object;
.source "AndroidNativeReview.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/bhvr/nativereview/AndroidNativeReview;->ShowRatePopup(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/nativereview/ICallback;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$callback:Lcom/bhvr/nativereview/ICallback;


# direct methods
.method constructor <init>(Lcom/bhvr/nativereview/ICallback;)V
    .registers 2

    .line 46
    iput-object p1, p0, Lcom/bhvr/nativereview/AndroidNativeReview$3;->val$callback:Lcom/bhvr/nativereview/ICallback;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 4

    const-string p1, "AndroidRatePopup"

    const-string p2, "OnRateCallBack"

    .line 49
    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$200()Ljava/lang/String;

    move-result-object v0

    invoke-static {p1, p2, v0}, Lcom/unity3d/player/UnityPlayer;->UnitySendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    .line 50
    iget-object p1, p0, Lcom/bhvr/nativereview/AndroidNativeReview$3;->val$callback:Lcom/bhvr/nativereview/ICallback;

    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$200()Ljava/lang/String;

    move-result-object p2

    invoke-interface {p1, p2}, Lcom/bhvr/nativereview/ICallback;->onCallback(Ljava/lang/String;)V

    return-void
.end method

###### Class com.bhvr.nativereview.AndroidNativeReview.AnonymousClass4 (com.bhvr.nativereview.AndroidNativeReview$4)
.class final Lcom/bhvr/nativereview/AndroidNativeReview$4;
.super Ljava/lang/Object;
.source "AndroidNativeReview.java"

# interfaces
.implements Landroid/content/DialogInterface$OnKeyListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/bhvr/nativereview/AndroidNativeReview;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 72
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onKey(Landroid/content/DialogInterface;ILandroid/view/KeyEvent;)Z
    .registers 5

    const/4 p3, 0x4

    if-ne p2, p3, :cond_1c

    const-string p2, "AndroidRatePopup"

    const-string p3, "OnRateCallBack"

    .line 76
    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$200()Ljava/lang/String;

    move-result-object v0

    invoke-static {p2, p3, v0}, Lcom/unity3d/player/UnityPlayer;->UnitySendMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    .line 77
    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$300()Lcom/bhvr/nativereview/ICallback;

    move-result-object p2

    invoke-static {}, Lcom/bhvr/nativereview/AndroidNativeReview;->access$200()Ljava/lang/String;

    move-result-object p3

    invoke-interface {p2, p3}, Lcom/bhvr/nativereview/ICallback;->onCallback(Ljava/lang/String;)V

    .line 78
    invoke-interface {p1}, Landroid/content/DialogInterface;->dismiss()V

    :cond_1c
    const/4 p1, 0x0

    return p1
.end method
