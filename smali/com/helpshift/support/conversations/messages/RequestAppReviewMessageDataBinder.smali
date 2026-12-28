###### Class com.helpshift.support.conversations.messages.RequestAppReviewMessageDataBinder (com.helpshift.support.conversations.messages.RequestAppReviewMessageDataBinder)
.class public Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;
.super Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;
.source "RequestAppReviewMessageDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/helpshift/support/conversations/messages/MessageViewDataBinder<",
        "Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;",
        "Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;",
        ">;"
    }
.end annotation


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 18
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;-><init>(Landroid/content/Context;)V

    return-void
.end method


# virtual methods
.method public bridge synthetic bind(Landroid/support/v7/widget/RecyclerView$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 3

    .line 14
    check-cast p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;

    check-cast p2, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;

    invoke-virtual {p0, p1, p2}, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;)V

    return-void
.end method

.method public bind(Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;)V
    .registers 7

    .line 31
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->message:Landroid/widget/TextView;

    sget v1, Lcom/helpshift/R$string;->hs__review_request_message:I

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(I)V

    .line 32
    iget-boolean v0, p2, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;->isAnswered:Z

    if-eqz v0, :cond_13

    .line 33
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->reviewButton:Landroid/widget/Button;

    const/16 v1, 0x8

    invoke-virtual {v0, v1}, Landroid/widget/Button;->setVisibility(I)V

    goto :goto_19

    .line 36
    :cond_13
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->reviewButton:Landroid/widget/Button;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/widget/Button;->setVisibility(I)V

    .line 38
    :goto_19
    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;->getUiViewState()Lcom/helpshift/conversation/activeconversation/message/UIViewState;

    move-result-object v0

    .line 40
    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/UIViewState;->isRoundedBackground()Z

    move-result v1

    if-eqz v1, :cond_26

    sget v1, Lcom/helpshift/R$drawable;->hs__chat_bubble_rounded:I

    goto :goto_28

    :cond_26
    sget v1, Lcom/helpshift/R$drawable;->hs__chat_bubble_admin:I

    .line 41
    :goto_28
    iget-object v2, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->messageContainer:Landroid/view/View;

    sget v3, Lcom/helpshift/R$attr;->hs__chatBubbleAdminBackgroundColor:I

    invoke-virtual {p0, v2, v1, v3}, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->setDrawable(Landroid/view/View;II)V

    .line 42
    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/UIViewState;->isFooterVisible()Z

    move-result v1

    if-eqz v1, :cond_3e

    .line 43
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;->getSubText()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 45
    :cond_3e
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/UIViewState;->isFooterVisible()Z

    move-result v0

    invoke-virtual {p0, v1, v0}, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->setViewVisibility(Landroid/view/View;Z)V

    .line 46
    iget-boolean v0, p2, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;->isReviewButtonClickable:Z

    if-eqz v0, :cond_56

    .line 47
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->reviewButton:Landroid/widget/Button;

    new-instance v1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;

    invoke-direct {v1, p0, p2}, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;-><init>(Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;)V

    invoke-virtual {v0, v1}, Landroid/widget/Button;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    goto :goto_5c

    .line 57
    :cond_56
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->reviewButton:Landroid/widget/Button;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/widget/Button;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 59
    :goto_5c
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    invoke-virtual {p0, p2}, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->getAdminMessageContentDesciption(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, p2}, Landroid/view/View;->setContentDescription(Ljava/lang/CharSequence;)V

    return-void
.end method

.method public bridge synthetic createViewHolder(Landroid/view/ViewGroup;)Landroid/support/v7/widget/RecyclerView$ViewHolder;
    .registers 2

    .line 14
    invoke-virtual {p0, p1}, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;

    move-result-object p1

    return-object p1
.end method

.method public createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;
    .registers 5

    .line 23
    invoke-virtual {p1}, Landroid/view/ViewGroup;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__msg_review_request:I

    const/4 v2, 0x0

    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 25
    new-instance v0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;-><init>(Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;Landroid/view/View;)V

    return-object v0
.end method

###### Class com.helpshift.support.conversations.messages.RequestAppReviewMessageDataBinder.AnonymousClass1 (com.helpshift.support.conversations.messages.RequestAppReviewMessageDataBinder$1)
.class Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;
.super Ljava/lang/Object;
.source "RequestAppReviewMessageDataBinder.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;

.field final synthetic val$message:Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;)V
    .registers 3

    .line 47
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;->val$message:Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 3

    .line 50
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    if-eqz p1, :cond_f

    .line 51
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$1;->val$message:Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;

    invoke-interface {p1, v0}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;->handleReplyReviewButtonClick(Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;)V

    :cond_f
    return-void
.end method

###### Class com.helpshift.support.conversations.messages.RequestAppReviewMessageDataBinder.ViewHolder (com.helpshift.support.conversations.messages.RequestAppReviewMessageDataBinder$ViewHolder)
.class public final Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "RequestAppReviewMessageDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x14
    name = "ViewHolder"
.end annotation


# instance fields
.field final message:Landroid/widget/TextView;

.field final messageContainer:Landroid/view/View;

.field final messageLayout:Landroid/view/View;

.field final reviewButton:Landroid/widget/Button;

.field final subText:Landroid/widget/TextView;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;Landroid/view/View;)V
    .registers 3

    .line 70
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder;

    .line 71
    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    .line 72
    sget p1, Lcom/helpshift/R$id;->admin_review_message_layout:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    .line 73
    sget p1, Lcom/helpshift/R$id;->review_request_message:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->message:Landroid/widget/TextView;

    .line 74
    sget p1, Lcom/helpshift/R$id;->review_request_button:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/Button;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->reviewButton:Landroid/widget/Button;

    .line 75
    sget p1, Lcom/helpshift/R$id;->review_request_date:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    .line 76
    sget p1, Lcom/helpshift/R$id;->review_request_message_container:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestAppReviewMessageDataBinder$ViewHolder;->messageContainer:Landroid/view/View;

    return-void
.end method
