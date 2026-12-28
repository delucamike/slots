###### Class com.helpshift.support.conversations.messages.HistoryLoadingViewBinder (com.helpshift.support.conversations.messages.HistoryLoadingViewBinder)
.class public Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;
.super Ljava/lang/Object;
.source "HistoryLoadingViewBinder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;,
        Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;
    }
.end annotation


# instance fields
.field private context:Landroid/content/Context;

.field private historyLoadingClickListener:Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 17
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 18
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;->context:Landroid/content/Context;

    return-void
.end method

.method static synthetic access$300(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;)Landroid/content/Context;
    .registers 1

    .line 13
    iget-object p0, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;->context:Landroid/content/Context;

    return-object p0
.end method

.method static synthetic access$400(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;)Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;
    .registers 1

    .line 13
    iget-object p0, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;->historyLoadingClickListener:Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;

    return-object p0
.end method


# virtual methods
.method public bind(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;)V
    .registers 8

    .line 33
    sget-object v0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$HistoryLoadingState:[I

    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->ordinal()I

    move-result p2

    aget p2, v0, p2

    const/4 v0, 0x1

    const/4 v1, 0x0

    packed-switch p2, :pswitch_data_42

    const/4 p2, 0x0

    :goto_e
    const/4 v2, 0x0

    goto :goto_18

    :pswitch_10
    const/4 p2, 0x0

    const/4 v2, 0x1

    goto :goto_18

    :pswitch_13
    const/4 p2, 0x1

    goto :goto_e

    :pswitch_15
    const/4 p2, 0x0

    const/4 v0, 0x0

    goto :goto_e

    .line 45
    :goto_18
    invoke-static {p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->access$000(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;)Landroid/view/View;

    move-result-object v3

    const/16 v4, 0x8

    if-eqz v0, :cond_22

    const/4 v0, 0x0

    goto :goto_24

    :cond_22
    const/16 v0, 0x8

    :goto_24
    invoke-virtual {v3, v0}, Landroid/view/View;->setVisibility(I)V

    .line 46
    invoke-static {p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->access$100(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;)Landroid/view/View;

    move-result-object v0

    if-eqz p2, :cond_2f

    const/4 p2, 0x0

    goto :goto_31

    :cond_2f
    const/16 p2, 0x8

    :goto_31
    invoke-virtual {v0, p2}, Landroid/view/View;->setVisibility(I)V

    .line 47
    invoke-static {p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->access$200(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;)Landroid/view/View;

    move-result-object p1

    if-eqz v2, :cond_3b

    goto :goto_3d

    :cond_3b
    const/16 v1, 0x8

    :goto_3d
    invoke-virtual {p1, v1}, Landroid/view/View;->setVisibility(I)V

    return-void

    nop

    :pswitch_data_42
    .packed-switch 0x1
        :pswitch_15
        :pswitch_13
        :pswitch_10
    .end packed-switch
.end method

.method public createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;
    .registers 5

    .line 22
    invoke-virtual {p1}, Landroid/view/ViewGroup;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__history_loading_view_layout:I

    const/4 v2, 0x0

    .line 23
    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 24
    new-instance v0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;-><init>(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;Landroid/view/View;)V

    return-object v0
.end method

.method public setHistoryLoadingClickListener(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;)V
    .registers 2

    .line 51
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;->historyLoadingClickListener:Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;

    return-void
.end method

###### Class com.helpshift.support.conversations.messages.HistoryLoadingViewBinder.AnonymousClass1 (com.helpshift.support.conversations.messages.HistoryLoadingViewBinder$1)
.class synthetic Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$1;
.super Ljava/lang/Object;
.source "HistoryLoadingViewBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$conversation$activeconversation$message$HistoryLoadingState:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 33
    invoke-static {}, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->values()[Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$HistoryLoadingState:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$HistoryLoadingState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->NONE:Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$HistoryLoadingState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->LOADING:Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$HistoryLoadingState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->ERROR:Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/HistoryLoadingState;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    return-void
.end method

###### Class com.helpshift.support.conversations.messages.HistoryLoadingViewBinder.HistoryLoadingClickListener (com.helpshift.support.conversations.messages.HistoryLoadingViewBinder$HistoryLoadingClickListener)
.class public interface abstract Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;
.super Ljava/lang/Object;
.source "HistoryLoadingViewBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "HistoryLoadingClickListener"
.end annotation


# virtual methods
.method public abstract onHistoryLoadingRetryClicked()V
.end method

###### Class com.helpshift.support.conversations.messages.HistoryLoadingViewBinder.ViewHolder (com.helpshift.support.conversations.messages.HistoryLoadingViewBinder$ViewHolder)
.class public Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "HistoryLoadingViewBinder.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1
    name = "ViewHolder"
.end annotation


# instance fields
.field private final errorStateView:Landroid/view/View;

.field private final layoutView:Landroid/view/View;

.field private final loadingErrorTapToRetry:Landroid/view/View;

.field private final loadingStateView:Landroid/view/View;

.field private final progress:Landroid/widget/ProgressBar;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;


# direct methods
.method public constructor <init>(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;Landroid/view/View;)V
    .registers 4

    .line 67
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;

    .line 68
    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    .line 69
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->itemView:Landroid/view/View;

    sget v0, Lcom/helpshift/R$id;->history_loading_layout_view:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->layoutView:Landroid/view/View;

    .line 70
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->itemView:Landroid/view/View;

    sget v0, Lcom/helpshift/R$id;->loading_state_view:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->loadingStateView:Landroid/view/View;

    .line 71
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->itemView:Landroid/view/View;

    sget v0, Lcom/helpshift/R$id;->loading_error_state_view:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->errorStateView:Landroid/view/View;

    .line 72
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->itemView:Landroid/view/View;

    sget v0, Lcom/helpshift/R$id;->loading_error_tap_to_retry:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->loadingErrorTapToRetry:Landroid/view/View;

    .line 73
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->loadingErrorTapToRetry:Landroid/view/View;

    invoke-virtual {p2, p0}, Landroid/view/View;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 74
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->itemView:Landroid/view/View;

    sget v0, Lcom/helpshift/R$id;->loading_progressbar:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    check-cast p2, Landroid/widget/ProgressBar;

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->progress:Landroid/widget/ProgressBar;

    .line 75
    invoke-static {p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;->access$300(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;)Landroid/content/Context;

    move-result-object p1

    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->progress:Landroid/widget/ProgressBar;

    invoke-virtual {p2}, Landroid/widget/ProgressBar;->getIndeterminateDrawable()Landroid/graphics/drawable/Drawable;

    move-result-object p2

    invoke-static {p1, p2}, Lcom/helpshift/support/util/Styles;->setAccentColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;)Landroid/view/View;
    .registers 1

    .line 59
    iget-object p0, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->layoutView:Landroid/view/View;

    return-object p0
.end method

.method static synthetic access$100(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;)Landroid/view/View;
    .registers 1

    .line 59
    iget-object p0, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->loadingStateView:Landroid/view/View;

    return-object p0
.end method

.method static synthetic access$200(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;)Landroid/view/View;
    .registers 1

    .line 59
    iget-object p0, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->errorStateView:Landroid/view/View;

    return-object p0
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 2

    .line 80
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;

    invoke-static {p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;->access$400(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;)Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;

    move-result-object p1

    if-eqz p1, :cond_11

    .line 81
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;

    invoke-static {p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;->access$400(Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder;)Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;

    move-result-object p1

    invoke-interface {p1}, Lcom/helpshift/support/conversations/messages/HistoryLoadingViewBinder$HistoryLoadingClickListener;->onHistoryLoadingRetryClicked()V

    :cond_11
    return-void
.end method
