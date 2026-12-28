###### Class com.helpshift.support.HSReviewFragment (com.helpshift.support.HSReviewFragment)
.class public final Lcom/helpshift/support/HSReviewFragment;
.super Landroid/support/v4/app/DialogFragment;
.source "HSReviewFragment.java"


# static fields
.field private static alertToRateAppListener:Lcom/helpshift/support/AlertToRateAppListener;


# instance fields
.field private final TAG:Ljava/lang/String;

.field private disableReview:Z

.field rurl:Ljava/lang/String;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 32
    invoke-direct {p0}, Landroid/support/v4/app/DialogFragment;-><init>()V

    const-string v0, "Helpshift_ReviewFrag"

    .line 35
    iput-object v0, p0, Lcom/helpshift/support/HSReviewFragment;->TAG:Ljava/lang/String;

    const-string v0, ""

    .line 36
    iput-object v0, p0, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    const/4 v0, 0x1

    .line 37
    iput-boolean v0, p0, Lcom/helpshift/support/HSReviewFragment;->disableReview:Z

    return-void
.end method

.method private initAlertDialog(Landroid/support/v4/app/FragmentActivity;)Landroid/app/Dialog;
    .registers 5

    .line 87
    new-instance v0, Landroid/support/v7/app/AlertDialog$Builder;

    invoke-direct {v0, p1}, Landroid/support/v7/app/AlertDialog$Builder;-><init>(Landroid/content/Context;)V

    .line 88
    sget p1, Lcom/helpshift/R$string;->hs__review_message:I

    invoke-virtual {v0, p1}, Landroid/support/v7/app/AlertDialog$Builder;->setMessage(I)Landroid/support/v7/app/AlertDialog$Builder;

    .line 89
    invoke-virtual {v0}, Landroid/support/v7/app/AlertDialog$Builder;->create()Landroid/support/v7/app/AlertDialog;

    move-result-object p1

    .line 90
    sget v0, Lcom/helpshift/R$string;->hs__review_title:I

    invoke-virtual {p1, v0}, Landroid/support/v7/app/AlertDialog;->setTitle(I)V

    const/4 v0, 0x0

    .line 91
    invoke-virtual {p1, v0}, Landroid/support/v7/app/AlertDialog;->setCanceledOnTouchOutside(Z)V

    .line 94
    invoke-virtual {p0}, Lcom/helpshift/support/HSReviewFragment;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    sget v1, Lcom/helpshift/R$string;->hs__rate_button:I

    invoke-virtual {v0, v1}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object v0

    new-instance v1, Lcom/helpshift/support/HSReviewFragment$1;

    invoke-direct {v1, p0}, Lcom/helpshift/support/HSReviewFragment$1;-><init>(Lcom/helpshift/support/HSReviewFragment;)V

    const/4 v2, -0x1

    .line 93
    invoke-virtual {p1, v2, v0, v1}, Landroid/support/v7/app/AlertDialog;->setButton(ILjava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)V

    .line 112
    invoke-virtual {p0}, Lcom/helpshift/support/HSReviewFragment;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    sget v1, Lcom/helpshift/R$string;->hs__feedback_button:I

    invoke-virtual {v0, v1}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object v0

    new-instance v1, Lcom/helpshift/support/HSReviewFragment$2;

    invoke-direct {v1, p0}, Lcom/helpshift/support/HSReviewFragment$2;-><init>(Lcom/helpshift/support/HSReviewFragment;)V

    const/4 v2, -0x3

    .line 111
    invoke-virtual {p1, v2, v0, v1}, Landroid/support/v7/app/AlertDialog;->setButton(ILjava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)V

    .line 137
    invoke-virtual {p0}, Lcom/helpshift/support/HSReviewFragment;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    sget v1, Lcom/helpshift/R$string;->hs__review_close_button:I

    invoke-virtual {v0, v1}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object v0

    new-instance v1, Lcom/helpshift/support/HSReviewFragment$3;

    invoke-direct {v1, p0}, Lcom/helpshift/support/HSReviewFragment$3;-><init>(Lcom/helpshift/support/HSReviewFragment;)V

    const/4 v2, -0x2

    .line 136
    invoke-virtual {p1, v2, v0, v1}, Landroid/support/v7/app/AlertDialog;->setButton(ILjava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)V

    .line 145
    invoke-static {p1}, Lcom/helpshift/views/FontApplier;->apply(Landroid/app/Dialog;)V

    return-object p1
.end method

.method protected static setAlertToRateAppListener(Lcom/helpshift/support/AlertToRateAppListener;)V
    .registers 1

    .line 40
    sput-object p0, Lcom/helpshift/support/HSReviewFragment;->alertToRateAppListener:Lcom/helpshift/support/AlertToRateAppListener;

    return-void
.end method


# virtual methods
.method gotoApp(Ljava/lang/String;)V
    .registers 4

    .line 70
    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_2d

    .line 71
    new-instance v0, Landroid/content/Intent;

    const-string v1, "android.intent.action.VIEW"

    invoke-direct {v0, v1}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    .line 72
    invoke-virtual {p1}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object p1

    invoke-virtual {v0, p1}, Landroid/content/Intent;->setData(Landroid/net/Uri;)Landroid/content/Intent;

    .line 73
    invoke-virtual {p0}, Lcom/helpshift/support/HSReviewFragment;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-virtual {p1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object p1

    invoke-virtual {v0, p1}, Landroid/content/Intent;->resolveActivity(Landroid/content/pm/PackageManager;)Landroid/content/ComponentName;

    move-result-object p1

    if-eqz p1, :cond_2d

    .line 74
    invoke-virtual {p0}, Lcom/helpshift/support/HSReviewFragment;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-virtual {p1, v0}, Landroid/content/Context;->startActivity(Landroid/content/Intent;)V

    :cond_2d
    return-void
.end method

.method public onCancel(Landroid/content/DialogInterface;)V
    .registers 2

    const-string p1, "later"

    .line 56
    invoke-virtual {p0, p1}, Lcom/helpshift/support/HSReviewFragment;->sendReviewActionEvent(Ljava/lang/String;)V

    const/4 p1, 0x2

    .line 57
    invoke-virtual {p0, p1}, Lcom/helpshift/support/HSReviewFragment;->sendAlertToRateAppAction(I)V

    return-void
.end method

.method public onCreateDialog(Landroid/os/Bundle;)Landroid/app/Dialog;
    .registers 5

    .line 45
    invoke-virtual {p0}, Lcom/helpshift/support/HSReviewFragment;->getActivity()Landroid/support/v4/app/FragmentActivity;

    move-result-object p1

    .line 46
    invoke-virtual {p1}, Landroid/support/v4/app/FragmentActivity;->getIntent()Landroid/content/Intent;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/Intent;->getExtras()Landroid/os/Bundle;

    move-result-object v0

    if-eqz v0, :cond_1f

    const-string v1, "disableReview"

    const/4 v2, 0x1

    .line 48
    invoke-virtual {v0, v1, v2}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;Z)Z

    move-result v1

    iput-boolean v1, p0, Lcom/helpshift/support/HSReviewFragment;->disableReview:Z

    const-string v1, "rurl"

    .line 49
    invoke-virtual {v0, v1}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    .line 51
    :cond_1f
    invoke-direct {p0, p1}, Lcom/helpshift/support/HSReviewFragment;->initAlertDialog(Landroid/support/v4/app/FragmentActivity;)Landroid/app/Dialog;

    move-result-object p1

    return-object p1
.end method

.method public onDestroyView()V
    .registers 3

    .line 62
    invoke-super {p0}, Landroid/support/v4/app/DialogFragment;->onDestroyView()V

    .line 63
    iget-boolean v0, p0, Lcom/helpshift/support/HSReviewFragment;->disableReview:Z

    if-eqz v0, :cond_13

    .line 64
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object v0

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->setAppReviewed(Z)V

    .line 66
    :cond_13
    invoke-virtual {p0}, Lcom/helpshift/support/HSReviewFragment;->getActivity()Landroid/support/v4/app/FragmentActivity;

    move-result-object v0

    invoke-virtual {v0}, Landroid/support/v4/app/FragmentActivity;->finish()V

    return-void
.end method

.method sendAlertToRateAppAction(I)V
    .registers 3

    .line 80
    sget-object v0, Lcom/helpshift/support/HSReviewFragment;->alertToRateAppListener:Lcom/helpshift/support/AlertToRateAppListener;

    if-eqz v0, :cond_9

    .line 81
    sget-object v0, Lcom/helpshift/support/HSReviewFragment;->alertToRateAppListener:Lcom/helpshift/support/AlertToRateAppListener;

    invoke-interface {v0, p1}, Lcom/helpshift/support/AlertToRateAppListener;->onAction(I)V

    :cond_9
    const/4 p1, 0x0

    .line 83
    sput-object p1, Lcom/helpshift/support/HSReviewFragment;->alertToRateAppListener:Lcom/helpshift/support/AlertToRateAppListener;

    return-void
.end method

.method sendReviewActionEvent(Ljava/lang/String;)V
    .registers 5

    .line 150
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    const-string v1, "type"

    const-string v2, "periodic"

    .line 151
    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "response"

    .line 152
    invoke-interface {v0, v1, p1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 153
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object p1

    invoke-interface {p1}, Lcom/helpshift/CoreApi;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object p1

    sget-object v1, Lcom/helpshift/analytics/AnalyticsEventType;->REVIEWED_APP:Lcom/helpshift/analytics/AnalyticsEventType;

    invoke-virtual {p1, v1, v0}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->pushEvent(Lcom/helpshift/analytics/AnalyticsEventType;Ljava/util/Map;)V

    return-void
.end method

###### Class com.helpshift.support.HSReviewFragment.AnonymousClass1 (com.helpshift.support.HSReviewFragment$1)
.class Lcom/helpshift/support/HSReviewFragment$1;
.super Ljava/lang/Object;
.source "HSReviewFragment.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/HSReviewFragment;->initAlertDialog(Landroid/support/v4/app/FragmentActivity;)Landroid/app/Dialog;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/HSReviewFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/HSReviewFragment;)V
    .registers 2

    .line 95
    iput-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 4

    .line 99
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    iget-object p1, p1, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result p1

    if-eqz p1, :cond_1c

    .line 100
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object p2

    invoke-interface {p2}, Lcom/helpshift/CoreApi;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object p2

    const-string v0, "reviewUrl"

    invoke-virtual {p2, v0}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p2

    iput-object p2, p1, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    .line 102
    :cond_1c
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    iget-object p2, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    iget-object p2, p2, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    invoke-virtual {p2}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object p2

    iput-object p2, p1, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    .line 103
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    iget-object p1, p1, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result p1

    if-nez p1, :cond_3b

    .line 104
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    iget-object p2, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    iget-object p2, p2, Lcom/helpshift/support/HSReviewFragment;->rurl:Ljava/lang/String;

    invoke-virtual {p1, p2}, Lcom/helpshift/support/HSReviewFragment;->gotoApp(Ljava/lang/String;)V

    .line 106
    :cond_3b
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    const-string p2, "reviewed"

    invoke-virtual {p1, p2}, Lcom/helpshift/support/HSReviewFragment;->sendReviewActionEvent(Ljava/lang/String;)V

    .line 107
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$1;->this$0:Lcom/helpshift/support/HSReviewFragment;

    const/4 p2, 0x0

    invoke-virtual {p1, p2}, Lcom/helpshift/support/HSReviewFragment;->sendAlertToRateAppAction(I)V

    return-void
.end method

###### Class com.helpshift.support.HSReviewFragment.AnonymousClass2 (com.helpshift.support.HSReviewFragment$2)
.class Lcom/helpshift/support/HSReviewFragment$2;
.super Ljava/lang/Object;
.source "HSReviewFragment.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/HSReviewFragment;->initAlertDialog(Landroid/support/v4/app/FragmentActivity;)Landroid/app/Dialog;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/HSReviewFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/HSReviewFragment;)V
    .registers 2

    .line 113
    iput-object p1, p0, Lcom/helpshift/support/HSReviewFragment$2;->this$0:Lcom/helpshift/support/HSReviewFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 5

    .line 117
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$2;->this$0:Lcom/helpshift/support/HSReviewFragment;

    const-string p2, "feedback"

    invoke-virtual {p1, p2}, Lcom/helpshift/support/HSReviewFragment;->sendReviewActionEvent(Ljava/lang/String;)V

    .line 118
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$2;->this$0:Lcom/helpshift/support/HSReviewFragment;

    const/4 p2, 0x1

    invoke-virtual {p1, p2}, Lcom/helpshift/support/HSReviewFragment;->sendAlertToRateAppAction(I)V

    .line 119
    invoke-static {}, Lcom/helpshift/support/storage/IMAppSessionStorage;->getInstance()Lcom/helpshift/support/storage/IMAppSessionStorage;

    move-result-object p1

    const-string v0, "current_open_screen"

    invoke-virtual {p1, v0}, Lcom/helpshift/support/storage/IMAppSessionStorage;->get(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object p1

    check-cast p1, Lcom/helpshift/support/util/AppSessionConstants$Screen;

    .line 120
    sget-object v0, Lcom/helpshift/support/util/AppSessionConstants$Screen;->NEW_CONVERSATION:Lcom/helpshift/support/util/AppSessionConstants$Screen;

    if-eq p1, v0, :cond_62

    sget-object v0, Lcom/helpshift/support/util/AppSessionConstants$Screen;->CONVERSATION:Lcom/helpshift/support/util/AppSessionConstants$Screen;

    if-eq p1, v0, :cond_62

    sget-object v0, Lcom/helpshift/support/util/AppSessionConstants$Screen;->CONVERSATION_INFO:Lcom/helpshift/support/util/AppSessionConstants$Screen;

    if-eq p1, v0, :cond_62

    sget-object v0, Lcom/helpshift/support/util/AppSessionConstants$Screen;->SCREENSHOT_PREVIEW:Lcom/helpshift/support/util/AppSessionConstants$Screen;

    if-eq p1, v0, :cond_62

    .line 124
    new-instance p1, Landroid/content/Intent;

    iget-object v0, p0, Lcom/helpshift/support/HSReviewFragment$2;->this$0:Lcom/helpshift/support/HSReviewFragment;

    invoke-virtual {v0}, Lcom/helpshift/support/HSReviewFragment;->getContext()Landroid/content/Context;

    move-result-object v0

    const-class v1, Lcom/helpshift/support/activities/ParentActivity;

    invoke-direct {p1, v0, v1}, Landroid/content/Intent;-><init>(Landroid/content/Context;Ljava/lang/Class;)V

    const-string v0, "support_mode"

    .line 125
    invoke-virtual {p1, v0, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;I)Landroid/content/Intent;

    const-string v0, "decomp"

    .line 126
    invoke-virtual {p1, v0, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Z)Landroid/content/Intent;

    const-string v0, "showInFullScreen"

    .line 127
    iget-object v1, p0, Lcom/helpshift/support/HSReviewFragment$2;->this$0:Lcom/helpshift/support/HSReviewFragment;

    .line 128
    invoke-virtual {v1}, Lcom/helpshift/support/HSReviewFragment;->getActivity()Landroid/support/v4/app/FragmentActivity;

    move-result-object v1

    invoke-static {v1}, Lcom/helpshift/util/ActivityUtil;->isFullScreen(Landroid/app/Activity;)Ljava/lang/Boolean;

    move-result-object v1

    .line 127
    invoke-virtual {p1, v0, v1}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Ljava/io/Serializable;)Landroid/content/Intent;

    const-string v0, "isRoot"

    .line 129
    invoke-virtual {p1, v0, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Z)Landroid/content/Intent;

    const-string v0, "search_performed"

    .line 130
    invoke-virtual {p1, v0, p2}, Landroid/content/Intent;->putExtra(Ljava/lang/String;Z)Landroid/content/Intent;

    .line 131
    iget-object p2, p0, Lcom/helpshift/support/HSReviewFragment$2;->this$0:Lcom/helpshift/support/HSReviewFragment;

    invoke-virtual {p2}, Lcom/helpshift/support/HSReviewFragment;->getActivity()Landroid/support/v4/app/FragmentActivity;

    move-result-object p2

    invoke-virtual {p2, p1}, Landroid/support/v4/app/FragmentActivity;->startActivity(Landroid/content/Intent;)V

    :cond_62
    return-void
.end method

###### Class com.helpshift.support.HSReviewFragment.AnonymousClass3 (com.helpshift.support.HSReviewFragment$3)
.class Lcom/helpshift/support/HSReviewFragment$3;
.super Ljava/lang/Object;
.source "HSReviewFragment.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/HSReviewFragment;->initAlertDialog(Landroid/support/v4/app/FragmentActivity;)Landroid/app/Dialog;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/HSReviewFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/HSReviewFragment;)V
    .registers 2

    .line 138
    iput-object p1, p0, Lcom/helpshift/support/HSReviewFragment$3;->this$0:Lcom/helpshift/support/HSReviewFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 3

    .line 141
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$3;->this$0:Lcom/helpshift/support/HSReviewFragment;

    const-string p2, "later"

    invoke-virtual {p1, p2}, Lcom/helpshift/support/HSReviewFragment;->sendReviewActionEvent(Ljava/lang/String;)V

    .line 142
    iget-object p1, p0, Lcom/helpshift/support/HSReviewFragment$3;->this$0:Lcom/helpshift/support/HSReviewFragment;

    const/4 p2, 0x2

    invoke-virtual {p1, p2}, Lcom/helpshift/support/HSReviewFragment;->sendAlertToRateAppAction(I)V

    return-void
.end method
