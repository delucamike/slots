###### Class com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder (com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder)
.class public Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;
.super Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;
.source "RequestScreenshotMessageDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/helpshift/support/conversations/messages/MessageViewDataBinder<",
        "Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;",
        "Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;",
        ">;"
    }
.end annotation


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 21
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;-><init>(Landroid/content/Context;)V

    return-void
.end method


# virtual methods
.method public bridge synthetic bind(Landroid/support/v7/widget/RecyclerView$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 3

    .line 17
    check-cast p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;

    check-cast p2, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    invoke-virtual {p0, p1, p2}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V

    return-void
.end method

.method public bind(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V
    .registers 7

    .line 33
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->adminRequestText:Landroid/widget/TextView;

    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;->body:Ljava/lang/String;

    invoke-virtual {p0, v1}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->escapeHtml(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 35
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->attachButton:Landroid/widget/Button;

    iget-boolean v1, p2, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;->isAnswered:Z

    xor-int/lit8 v1, v1, 0x1

    invoke-virtual {p0, v0, v1}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->setViewVisibility(Landroid/view/View;Z)V

    .line 36
    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;->getUiViewState()Lcom/helpshift/conversation/activeconversation/message/UIViewState;

    move-result-object v0

    .line 38
    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/UIViewState;->isRoundedBackground()Z

    move-result v1

    if-eqz v1, :cond_21

    sget v1, Lcom/helpshift/R$drawable;->hs__chat_bubble_rounded:I

    goto :goto_23

    :cond_21
    sget v1, Lcom/helpshift/R$drawable;->hs__chat_bubble_admin:I

    .line 39
    :goto_23
    invoke-static {p1}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->access$000(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;)Landroid/widget/LinearLayout;

    move-result-object v2

    sget v3, Lcom/helpshift/R$attr;->hs__chatBubbleAdminBackgroundColor:I

    invoke-virtual {p0, v2, v1, v3}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->setDrawable(Landroid/view/View;II)V

    .line 41
    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/UIViewState;->isFooterVisible()Z

    move-result v1

    if-eqz v1, :cond_3b

    .line 42
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;->getSubText()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 44
    :cond_3b
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/UIViewState;->isFooterVisible()Z

    move-result v0

    invoke-virtual {p0, v1, v0}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->setViewVisibility(Landroid/view/View;Z)V

    .line 45
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->attachButton:Landroid/widget/Button;

    new-instance v1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;

    invoke-direct {v1, p0, p2}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;-><init>(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V

    invoke-virtual {v0, v1}, Landroid/widget/Button;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 54
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    invoke-virtual {p0, p2}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->getAdminMessageContentDesciption(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/view/View;->setContentDescription(Ljava/lang/CharSequence;)V

    .line 56
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->adminRequestText:Landroid/widget/TextView;

    new-instance v0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;

    invoke-direct {v0, p0, p2}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;-><init>(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V

    invoke-virtual {p0, p1, v0}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->linkify(Landroid/widget/TextView;Lcom/helpshift/util/HSLinkify$LinkClickListener;)V

    return-void
.end method

.method public bridge synthetic createViewHolder(Landroid/view/ViewGroup;)Landroid/support/v7/widget/RecyclerView$ViewHolder;
    .registers 2

    .line 17
    invoke-virtual {p0, p1}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;

    move-result-object p1

    return-object p1
.end method

.method public createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;
    .registers 5

    .line 26
    invoke-virtual {p1}, Landroid/view/ViewGroup;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__msg_request_screenshot:I

    const/4 v2, 0x0

    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 28
    new-instance v0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;-><init>(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;Landroid/view/View;)V

    return-object v0
.end method

###### Class com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder.AnonymousClass1 (com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder$1)
.class Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;
.super Ljava/lang/Object;
.source "RequestScreenshotMessageDataBinder.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

.field final synthetic val$message:Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V
    .registers 3

    .line 45
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;->val$message:Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 3

    .line 48
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;->val$message:Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;->isAttachmentButtonClickable()Z

    move-result p1

    if-eqz p1, :cond_17

    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    if-eqz p1, :cond_17

    .line 49
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$1;->val$message:Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    invoke-interface {p1, v0}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;->launchImagePicker(Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V

    :cond_17
    return-void
.end method

###### Class com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder.AnonymousClass2 (com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder$2)
.class Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;
.super Ljava/lang/Object;
.source "RequestScreenshotMessageDataBinder.java"

# interfaces
.implements Lcom/helpshift/util/HSLinkify$LinkClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->bind(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

.field final synthetic val$message:Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;)V
    .registers 3

    .line 56
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;->this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;->val$message:Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onLinkClicked(Ljava/lang/String;)V
    .registers 4

    .line 59
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;->this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

    iget-object v0, v0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    if-eqz v0, :cond_f

    .line 60
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;->this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

    iget-object v0, v0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    iget-object v1, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$2;->val$message:Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    invoke-interface {v0, p1, v1}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;->onAdminMessageLinkClicked(Ljava/lang/String;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    :cond_f
    return-void
.end method

###### Class com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder.ViewHolder (com.helpshift.support.conversations.messages.RequestScreenshotMessageDataBinder$ViewHolder)
.class public final Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "RequestScreenshotMessageDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x14
    name = "ViewHolder"
.end annotation


# instance fields
.field private final adminMessage:Landroid/widget/LinearLayout;

.field final adminRequestText:Landroid/widget/TextView;

.field final attachButton:Landroid/widget/Button;

.field final messageLayout:Landroid/view/View;

.field final subText:Landroid/widget/TextView;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;Landroid/view/View;)V
    .registers 4

    .line 73
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;

    .line 74
    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    .line 75
    sget v0, Lcom/helpshift/R$id;->agent_screenshot_request_message_layout:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->messageLayout:Landroid/view/View;

    .line 76
    sget v0, Lcom/helpshift/R$id;->admin_attachment_request_text:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/TextView;

    iput-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->adminRequestText:Landroid/widget/TextView;

    .line 77
    sget v0, Lcom/helpshift/R$id;->admin_attach_screenshot_button:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/Button;

    iput-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->attachButton:Landroid/widget/Button;

    .line 78
    sget v0, Lcom/helpshift/R$id;->admin_message:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/LinearLayout;

    iput-object v0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->adminMessage:Landroid/widget/LinearLayout;

    .line 79
    sget v0, Lcom/helpshift/R$id;->admin_date_text:I

    invoke-virtual {p2, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    check-cast p2, Landroid/widget/TextView;

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->subText:Landroid/widget/TextView;

    .line 81
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder;->context:Landroid/content/Context;

    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->adminMessage:Landroid/widget/LinearLayout;

    invoke-virtual {p2}, Landroid/widget/LinearLayout;->getBackground()Landroid/graphics/drawable/Drawable;

    move-result-object p2

    invoke-static {p1, p2}, Lcom/helpshift/support/util/Styles;->setAdminChatBubbleColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;)Landroid/widget/LinearLayout;
    .registers 1

    .line 66
    iget-object p0, p0, Lcom/helpshift/support/conversations/messages/RequestScreenshotMessageDataBinder$ViewHolder;->adminMessage:Landroid/widget/LinearLayout;

    return-object p0
.end method
