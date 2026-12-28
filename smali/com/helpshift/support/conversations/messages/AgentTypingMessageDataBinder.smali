###### Class com.helpshift.support.conversations.messages.AgentTypingMessageDataBinder (com.helpshift.support.conversations.messages.AgentTypingMessageDataBinder)
.class public Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;
.super Ljava/lang/Object;
.source "AgentTypingMessageDataBinder.java"


# instance fields
.field private context:Landroid/content/Context;


# direct methods
.method constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 16
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 17
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;->context:Landroid/content/Context;

    return-void
.end method


# virtual methods
.method public createViewHolder(Landroid/view/ViewGroup;)Landroid/support/v7/widget/RecyclerView$ViewHolder;
    .registers 5

    .line 21
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;->context:Landroid/content/Context;

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__msg_agent_typing:I

    const/4 v2, 0x0

    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 22
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;->context:Landroid/content/Context;

    sget v1, Lcom/helpshift/R$id;->agent_typing_container:I

    invoke-virtual {p1, v1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v1

    .line 23
    invoke-virtual {v1}, Landroid/view/View;->getBackground()Landroid/graphics/drawable/Drawable;

    move-result-object v1

    .line 22
    invoke-static {v0, v1}, Lcom/helpshift/support/util/Styles;->setAdminChatBubbleColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    .line 24
    new-instance v0, Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder$1;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder$1;-><init>(Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;Landroid/view/View;)V

    return-object v0
.end method

###### Class com.helpshift.support.conversations.messages.AgentTypingMessageDataBinder.AnonymousClass1 (com.helpshift.support.conversations.messages.AgentTypingMessageDataBinder$1)
.class Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder$1;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "AgentTypingMessageDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;->createViewHolder(Landroid/view/ViewGroup;)Landroid/support/v7/widget/RecyclerView$ViewHolder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;Landroid/view/View;)V
    .registers 3

    .line 24
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder$1;->this$0:Lcom/helpshift/support/conversations/messages/AgentTypingMessageDataBinder;

    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    return-void
.end method
