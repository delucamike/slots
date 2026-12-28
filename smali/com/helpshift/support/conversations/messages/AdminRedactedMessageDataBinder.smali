###### Class com.helpshift.support.conversations.messages.AdminRedactedMessageDataBinder (com.helpshift.support.conversations.messages.AdminRedactedMessageDataBinder)
.class public Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;
.super Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;
.source "AdminRedactedMessageDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/helpshift/support/conversations/messages/MessageViewDataBinder<",
        "Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;",
        "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
        ">;"
    }
.end annotation


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 24
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;-><init>(Landroid/content/Context;)V

    return-void
.end method


# virtual methods
.method public bridge synthetic bind(Landroid/support/v7/widget/RecyclerView$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 3

    .line 20
    check-cast p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;

    invoke-virtual {p0, p1, p2}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    return-void
.end method

.method public bind(Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 6

    .line 38
    iget-object v0, p2, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->body:Ljava/lang/String;

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_10

    .line 39
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    const/16 p2, 0x8

    invoke-virtual {p1, p2}, Landroid/view/View;->setVisibility(I)V

    return-void

    .line 43
    :cond_10
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/view/View;->setVisibility(I)V

    .line 45
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->body:Ljava/lang/String;

    invoke-virtual {p0, v1}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->escapeHtml(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p0, v1}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->getRedactedBodyText(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 46
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    invoke-virtual {p0, v0}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->applyRedactionStyle(Landroid/widget/TextView;)V

    .line 47
    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->getUiViewState()Lcom/helpshift/conversation/activeconversation/message/UIViewState;

    move-result-object v0

    .line 48
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageContainer:Landroid/view/View;

    invoke-virtual {p0, v1, v0}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->setAdminMessageContainerBackground(Landroid/view/View;Lcom/helpshift/conversation/activeconversation/message/UIViewState;)V

    .line 49
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->dateText:Landroid/widget/TextView;

    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->getSubText()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {p0, v1, v0, v2}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->setAdminMessageSubText(Landroid/widget/TextView;Lcom/helpshift/conversation/activeconversation/message/UIViewState;Ljava/lang/String;)V

    .line 50
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    invoke-virtual {p0, p2}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->getAdminMessageContentDesciption(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/view/View;->setContentDescription(Ljava/lang/CharSequence;)V

    .line 51
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    new-instance v0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;

    invoke-direct {v0, p0, p2}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;-><init>(Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    invoke-virtual {p0, p1, v0}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->linkify(Landroid/widget/TextView;Lcom/helpshift/util/HSLinkify$LinkClickListener;)V

    return-void
.end method

.method public bridge synthetic createViewHolder(Landroid/view/ViewGroup;)Landroid/support/v7/widget/RecyclerView$ViewHolder;
    .registers 2

    .line 20
    invoke-virtual {p0, p1}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;

    move-result-object p1

    return-object p1
.end method

.method public createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;
    .registers 5

    .line 29
    invoke-virtual {p1}, Landroid/view/ViewGroup;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__msg_txt_admin:I

    const/4 v2, 0x0

    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 31
    new-instance v0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;-><init>(Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;Landroid/view/View;)V

    .line 32
    invoke-virtual {v0}, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->setListeners()V

    return-object v0
.end method

###### Class com.helpshift.support.conversations.messages.AdminRedactedMessageDataBinder.AnonymousClass1 (com.helpshift.support.conversations.messages.AdminRedactedMessageDataBinder$1)
.class Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;
.super Ljava/lang/Object;
.source "AdminRedactedMessageDataBinder.java"

# interfaces
.implements Lcom/helpshift/util/HSLinkify$LinkClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;

.field final synthetic val$message:Lcom/helpshift/conversation/activeconversation/message/MessageDM;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 3

    .line 51
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;->val$message:Lcom/helpshift/conversation/activeconversation/message/MessageDM;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onLinkClicked(Ljava/lang/String;)V
    .registers 4

    .line 54
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;

    iget-object v0, v0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    if-eqz v0, :cond_f

    .line 55
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;

    iget-object v0, v0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    iget-object v1, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$1;->val$message:Lcom/helpshift/conversation/activeconversation/message/MessageDM;

    invoke-interface {v0, p1, v1}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;->onAdminMessageLinkClicked(Ljava/lang/String;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    :cond_f
    return-void
.end method

###### Class com.helpshift.support.conversations.messages.AdminRedactedMessageDataBinder.ViewHolder (com.helpshift.support.conversations.messages.AdminRedactedMessageDataBinder$ViewHolder)
.class public final Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "AdminRedactedMessageDataBinder.java"

# interfaces
.implements Landroid/view/View$OnCreateContextMenuListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x14
    name = "ViewHolder"
.end annotation


# instance fields
.field final dateText:Landroid/widget/TextView;

.field final messageContainer:Landroid/view/View;

.field final messageLayout:Landroid/view/View;

.field final messageText:Landroid/widget/TextView;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;Landroid/view/View;)V
    .registers 3

    .line 68
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;

    .line 69
    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    .line 70
    sget p1, Lcom/helpshift/R$id;->admin_text_message_layout:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    .line 71
    sget p1, Lcom/helpshift/R$id;->admin_message_text:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    .line 72
    sget p1, Lcom/helpshift/R$id;->admin_date_text:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->dateText:Landroid/widget/TextView;

    .line 73
    sget p1, Lcom/helpshift/R$id;->admin_message_container:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageContainer:Landroid/view/View;

    return-void
.end method


# virtual methods
.method public onCreateContextMenu(Landroid/view/ContextMenu;Landroid/view/View;Landroid/view/ContextMenu$ContextMenuInfo;)V
    .registers 4

    .line 83
    iget-object p3, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;

    iget-object p3, p3, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    if-eqz p3, :cond_17

    .line 84
    check-cast p2, Landroid/widget/TextView;

    invoke-virtual {p2}, Landroid/widget/TextView;->getText()Ljava/lang/CharSequence;

    move-result-object p2

    invoke-interface {p2}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object p2

    .line 85
    iget-object p3, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;

    iget-object p3, p3, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    invoke-interface {p3, p1, p2}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;->onCreateContextMenu(Landroid/view/ContextMenu;Ljava/lang/String;)V

    :cond_17
    return-void
.end method

.method setListeners()V
    .registers 2

    .line 77
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/AdminRedactedMessageDataBinder$ViewHolder;->messageText:Landroid/widget/TextView;

    invoke-virtual {v0, p0}, Landroid/widget/TextView;->setOnCreateContextMenuListener(Landroid/view/View$OnCreateContextMenuListener;)V

    return-void
.end method
