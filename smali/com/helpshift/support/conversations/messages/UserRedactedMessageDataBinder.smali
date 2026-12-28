###### Class com.helpshift.support.conversations.messages.UserRedactedMessageDataBinder (com.helpshift.support.conversations.messages.UserRedactedMessageDataBinder)
.class public Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;
.super Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;
.source "UserRedactedMessageDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/helpshift/support/conversations/messages/MessageViewDataBinder<",
        "Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;",
        "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
        ">;"
    }
.end annotation


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 23
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;-><init>(Landroid/content/Context;)V

    return-void
.end method


# virtual methods
.method public bridge synthetic bind(Landroid/support/v7/widget/RecyclerView$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 3

    .line 19
    check-cast p1, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;

    invoke-virtual {p0, p1, p2}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    return-void
.end method

.method public bind(Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 8

    .line 41
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->body:Ljava/lang/String;

    invoke-virtual {p0, v1}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->escapeHtml(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p0, v1}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->getRedactedBodyText(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 42
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    invoke-virtual {p0, v0}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->applyRedactionStyle(Landroid/widget/TextView;)V

    .line 43
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->context:Landroid/content/Context;

    sget v1, Lcom/helpshift/R$string;->hs__user_sent_message_voice_over:I

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    .line 44
    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->getAccessbilityMessageTime()Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    invoke-virtual {v0, v1, v2}, Landroid/content/Context;->getString(I[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    .line 45
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    invoke-virtual {v1, v0}, Landroid/view/View;->setContentDescription(Ljava/lang/CharSequence;)V

    .line 46
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    const/4 v1, 0x0

    invoke-virtual {p0, v0, v1}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->linkify(Landroid/widget/TextView;Lcom/helpshift/util/HSLinkify$LinkClickListener;)V

    .line 47
    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->getUiViewState()Lcom/helpshift/conversation/activeconversation/message/UIViewState;

    move-result-object v0

    .line 48
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageBubble:Landroid/widget/FrameLayout;

    invoke-virtual {p0, v1, v0}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->setUserMessageContainerBackground(Landroid/view/View;Lcom/helpshift/conversation/activeconversation/message/UIViewState;)V

    .line 49
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->getSubText()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p0, p1, v0, p2}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->setUserMessageSubText(Landroid/widget/TextView;Lcom/helpshift/conversation/activeconversation/message/UIViewState;Ljava/lang/String;)V

    return-void
.end method

.method public bridge synthetic createViewHolder(Landroid/view/ViewGroup;)Landroid/support/v7/widget/RecyclerView$ViewHolder;
    .registers 2

    .line 19
    invoke-virtual {p0, p1}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;

    move-result-object p1

    return-object p1
.end method

.method public createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;
    .registers 5

    .line 28
    invoke-virtual {p1}, Landroid/view/ViewGroup;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__msg_txt_user:I

    const/4 v2, 0x0

    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 31
    new-instance v0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;-><init>(Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;Landroid/view/View;)V

    .line 34
    iget-object p1, v0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageBubble:Landroid/widget/FrameLayout;

    invoke-virtual {p1}, Landroid/widget/FrameLayout;->getLayoutParams()Landroid/view/ViewGroup$LayoutParams;

    move-result-object p1

    invoke-virtual {p0, p1}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->setUserMessageLayoutMargin(Landroid/view/ViewGroup$LayoutParams;)V

    .line 35
    invoke-virtual {v0}, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->setListeners()V

    return-object v0
.end method

###### Class com.helpshift.support.conversations.messages.UserRedactedMessageDataBinder.ViewHolder (com.helpshift.support.conversations.messages.UserRedactedMessageDataBinder$ViewHolder)
.class public final Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "UserRedactedMessageDataBinder.java"

# interfaces
.implements Landroid/view/View$OnCreateContextMenuListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x14
    name = "ViewHolder"
.end annotation


# instance fields
.field final messageBubble:Landroid/widget/FrameLayout;

.field final messageLayout:Landroid/view/View;

.field final messageText:Landroid/widget/TextView;

.field final subText:Landroid/widget/TextView;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;Landroid/view/View;)V
    .registers 3

    .line 60
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;

    .line 61
    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    .line 62
    sget p1, Lcom/helpshift/R$id;->user_message_text:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    .line 63
    sget p1, Lcom/helpshift/R$id;->user_date_text:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    .line 64
    sget p1, Lcom/helpshift/R$id;->user_message_container:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/FrameLayout;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageBubble:Landroid/widget/FrameLayout;

    .line 65
    sget p1, Lcom/helpshift/R$id;->user_text_message_layout:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    return-void
.end method


# virtual methods
.method public onCreateContextMenu(Landroid/view/ContextMenu;Landroid/view/View;Landroid/view/ContextMenu$ContextMenuInfo;)V
    .registers 4

    .line 75
    iget-object p3, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;

    iget-object p3, p3, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    if-eqz p3, :cond_17

    .line 76
    check-cast p2, Landroid/widget/TextView;

    invoke-virtual {p2}, Landroid/widget/TextView;->getText()Ljava/lang/CharSequence;

    move-result-object p2

    invoke-interface {p2}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object p2

    .line 77
    iget-object p3, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;

    iget-object p3, p3, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    invoke-interface {p3, p1, p2}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;->onCreateContextMenu(Landroid/view/ContextMenu;Ljava/lang/String;)V

    :cond_17
    return-void
.end method

.method setListeners()V
    .registers 2

    .line 69
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/UserRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    invoke-virtual {v0, p0}, Landroid/widget/TextView;->setOnCreateContextMenuListener(Landroid/view/View$OnCreateContextMenuListener;)V

    return-void
.end method
