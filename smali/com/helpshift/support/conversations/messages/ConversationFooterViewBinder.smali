###### Class com.helpshift.support.conversations.messages.ConversationFooterViewBinder (com.helpshift.support.conversations.messages.ConversationFooterViewBinder)
.class public Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;
.super Ljava/lang/Object;
.source "ConversationFooterViewBinder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;,
        Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;
    }
.end annotation


# instance fields
.field private context:Landroid/content/Context;

.field footerClickListener:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 25
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 26
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->context:Landroid/content/Context;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;)Landroid/content/Context;
    .registers 1

    .line 21
    iget-object p0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->context:Landroid/content/Context;

    return-object p0
.end method


# virtual methods
.method public bind(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;)V
    .registers 11

    .line 45
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    sget v1, Lcom/helpshift/R$string;->hs__conversation_end_msg:I

    invoke-virtual {v0, v1}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object v0

    .line 46
    sget-object v1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result p2

    aget p2, v1, p2

    const/4 v1, 0x1

    const/4 v2, 0x0

    packed-switch p2, :pswitch_data_d0

    :goto_19
    const/4 p2, 0x1

    :goto_1a
    const/4 v3, 0x0

    :goto_1b
    const/4 v4, 0x0

    :goto_1c
    const/4 v5, 0x0

    :goto_1d
    const/4 v6, 0x0

    goto :goto_5c

    :pswitch_1f
    const/4 p2, 0x0

    goto :goto_4a

    .line 73
    :pswitch_21
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->context:Landroid/content/Context;

    invoke-virtual {p2}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p2

    sget v0, Lcom/helpshift/R$string;->hs__conversation_rejected_status:I

    invoke-virtual {p2, v0}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object v0

    goto :goto_49

    :pswitch_2e
    const/4 p2, 0x0

    const/4 v3, 0x1

    const/4 v4, 0x0

    const/4 v5, 0x0

    const/4 v6, 0x1

    goto :goto_5c

    :pswitch_34
    const/4 p2, 0x0

    const/4 v3, 0x1

    const/4 v4, 0x0

    const/4 v5, 0x1

    goto :goto_1d

    .line 59
    :pswitch_39
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->context:Landroid/content/Context;

    invoke-virtual {p2}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p2

    sget v0, Lcom/helpshift/R$string;->hs__confirmation_footer_msg:I

    invoke-virtual {p2, v0}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object v0

    const/4 p2, 0x1

    const/4 v3, 0x1

    const/4 v4, 0x1

    goto :goto_1c

    :goto_49
    :pswitch_49
    const/4 p2, 0x1

    :goto_4a
    const/4 v3, 0x1

    goto :goto_1b

    .line 52
    :pswitch_4c
    iget-object p2, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->context:Landroid/content/Context;

    invoke-virtual {p2}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object p2

    sget v0, Lcom/helpshift/R$string;->hs__confirmation_footer_msg:I

    invoke-virtual {p2, v0}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object v0

    goto :goto_19

    :pswitch_59
    const/4 p2, 0x0

    const/4 v1, 0x0

    goto :goto_1a

    :goto_5c
    const/16 v7, 0x8

    if-eqz v1, :cond_ca

    .line 83
    iget-object v1, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->conversationFooter:Landroid/view/View;

    invoke-virtual {v1, v2}, Landroid/view/View;->setVisibility(I)V

    if-eqz p2, :cond_72

    .line 86
    iget-object p2, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->footerMessage:Landroid/widget/TextView;

    invoke-virtual {p2, v0}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 87
    iget-object p2, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->footerMessage:Landroid/widget/TextView;

    invoke-virtual {p2, v2}, Landroid/widget/TextView;->setVisibility(I)V

    goto :goto_77

    .line 90
    :cond_72
    iget-object p2, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->footerMessage:Landroid/widget/TextView;

    invoke-virtual {p2, v7}, Landroid/widget/TextView;->setVisibility(I)V

    :goto_77
    const/4 p2, 0x0

    if-eqz v3, :cond_85

    .line 94
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationBox:Landroid/widget/LinearLayout;

    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->setVisibility(I)V

    .line 95
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationButton:Landroid/widget/Button;

    invoke-virtual {v0, p1}, Landroid/widget/Button;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    goto :goto_8f

    .line 98
    :cond_85
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationBox:Landroid/widget/LinearLayout;

    invoke-virtual {v0, v7}, Landroid/widget/LinearLayout;->setVisibility(I)V

    .line 99
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationBox:Landroid/widget/LinearLayout;

    invoke-virtual {v0, p2}, Landroid/widget/LinearLayout;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    :goto_8f
    if-eqz v4, :cond_9c

    .line 103
    iget-object p2, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->csatView:Lcom/helpshift/support/widget/CSATView;

    invoke-virtual {p2, v2}, Lcom/helpshift/support/widget/CSATView;->setVisibility(I)V

    .line 104
    iget-object p2, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->csatView:Lcom/helpshift/support/widget/CSATView;

    invoke-virtual {p2, p1}, Lcom/helpshift/support/widget/CSATView;->setCSATListener(Lcom/helpshift/support/widget/CSATView$CSATListener;)V

    goto :goto_a6

    .line 107
    :cond_9c
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->csatView:Lcom/helpshift/support/widget/CSATView;

    invoke-virtual {v0, v7}, Lcom/helpshift/support/widget/CSATView;->setVisibility(I)V

    .line 108
    iget-object v0, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->csatView:Lcom/helpshift/support/widget/CSATView;

    invoke-virtual {v0, p2}, Lcom/helpshift/support/widget/CSATView;->setCSATListener(Lcom/helpshift/support/widget/CSATView$CSATListener;)V

    :goto_a6
    if-eqz v5, :cond_b5

    .line 112
    iget-object p2, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationReason:Landroid/widget/TextView;

    invoke-virtual {p2, v2}, Landroid/widget/TextView;->setVisibility(I)V

    .line 113
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationReason:Landroid/widget/TextView;

    sget p2, Lcom/helpshift/R$string;->hs__issue_archival_message:I

    invoke-virtual {p1, p2}, Landroid/widget/TextView;->setText(I)V

    goto :goto_cf

    :cond_b5
    if-eqz v6, :cond_c4

    .line 116
    iget-object p2, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationReason:Landroid/widget/TextView;

    invoke-virtual {p2, v2}, Landroid/widget/TextView;->setVisibility(I)V

    .line 117
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationReason:Landroid/widget/TextView;

    sget p2, Lcom/helpshift/R$string;->hs__new_conversation_footer_generic_reason:I

    invoke-virtual {p1, p2}, Landroid/widget/TextView;->setText(I)V

    goto :goto_cf

    .line 120
    :cond_c4
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationReason:Landroid/widget/TextView;

    invoke-virtual {p1, v7}, Landroid/widget/TextView;->setVisibility(I)V

    goto :goto_cf

    .line 124
    :cond_ca
    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->conversationFooter:Landroid/view/View;

    invoke-virtual {p1, v7}, Landroid/view/View;->setVisibility(I)V

    :goto_cf
    return-void

    :pswitch_data_d0
    .packed-switch 0x1
        :pswitch_59
        :pswitch_4c
        :pswitch_49
        :pswitch_39
        :pswitch_34
        :pswitch_2e
        :pswitch_21
        :pswitch_1f
    .end packed-switch
.end method

.method public createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;
    .registers 5

    .line 30
    invoke-virtual {p1}, Landroid/view/ViewGroup;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__messages_list_footer:I

    const/4 v2, 0x0

    .line 31
    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 34
    new-instance v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;-><init>(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;Landroid/view/View;)V

    return-object v0
.end method

.method public setConversationFooterClickListener(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;)V
    .registers 2

    .line 129
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->footerClickListener:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;

    return-void
.end method

###### Class com.helpshift.support.conversations.messages.ConversationFooterViewBinder.AnonymousClass1 (com.helpshift.support.conversations.messages.ConversationFooterViewBinder$1)
.class synthetic Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;
.super Ljava/lang/Object;
.source "ConversationFooterViewBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 46
    invoke-static {}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->values()[Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->NONE:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->CONVERSATION_ENDED_MESSAGE:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->START_NEW_CONVERSATION:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    :try_start_2a
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->CSAT_RATING:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/4 v2, 0x4

    aput v2, v0, v1
    :try_end_35
    .catch Ljava/lang/NoSuchFieldError; {:try_start_2a .. :try_end_35} :catch_35

    :catch_35
    :try_start_35
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ARCHIVAL_MESSAGE:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/4 v2, 0x5

    aput v2, v0, v1
    :try_end_40
    .catch Ljava/lang/NoSuchFieldError; {:try_start_35 .. :try_end_40} :catch_40

    :catch_40
    :try_start_40
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->AUTHOR_MISMATCH:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/4 v2, 0x6

    aput v2, v0, v1
    :try_end_4b
    .catch Ljava/lang/NoSuchFieldError; {:try_start_40 .. :try_end_4b} :catch_4b

    :catch_4b
    :try_start_4b
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->REJECTED_MESSAGE:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/4 v2, 0x7

    aput v2, v0, v1
    :try_end_56
    .catch Ljava/lang/NoSuchFieldError; {:try_start_4b .. :try_end_56} :catch_56

    :catch_56
    :try_start_56
    sget-object v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$ConversationFooterState:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->REDACTED_STATE:Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/ConversationFooterState;->ordinal()I

    move-result v1

    const/16 v2, 0x8

    aput v2, v0, v1
    :try_end_62
    .catch Ljava/lang/NoSuchFieldError; {:try_start_56 .. :try_end_62} :catch_62

    :catch_62
    return-void
.end method

###### Class com.helpshift.support.conversations.messages.ConversationFooterViewBinder.ConversationFooterClickListener (com.helpshift.support.conversations.messages.ConversationFooterViewBinder$ConversationFooterClickListener)
.class public interface abstract Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;
.super Ljava/lang/Object;
.source "ConversationFooterViewBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "ConversationFooterClickListener"
.end annotation


# virtual methods
.method public abstract onCSATSurveySubmitted(ILjava/lang/String;)V
.end method

.method public abstract onStartNewConversationButtonClick()V
.end method

###### Class com.helpshift.support.conversations.messages.ConversationFooterViewBinder.ViewHolder (com.helpshift.support.conversations.messages.ConversationFooterViewBinder$ViewHolder)
.class public final Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "ConversationFooterViewBinder.java"

# interfaces
.implements Landroid/view/View$OnClickListener;
.implements Lcom/helpshift/support/widget/CSATView$CSATListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x11
    name = "ViewHolder"
.end annotation


# instance fields
.field final conversationFooter:Landroid/view/View;

.field final csatView:Lcom/helpshift/support/widget/CSATView;

.field final footerMessage:Landroid/widget/TextView;

.field final newConversationBox:Landroid/widget/LinearLayout;

.field final newConversationButton:Landroid/widget/Button;

.field final newConversationReason:Landroid/widget/TextView;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;


# direct methods
.method public constructor <init>(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;Landroid/view/View;)V
    .registers 3

    .line 149
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    .line 150
    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    .line 151
    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->conversationFooter:Landroid/view/View;

    .line 152
    sget p1, Lcom/helpshift/R$id;->footer_message:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->footerMessage:Landroid/widget/TextView;

    .line 153
    sget p1, Lcom/helpshift/R$id;->hs__new_conversation:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/LinearLayout;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationBox:Landroid/widget/LinearLayout;

    .line 154
    sget p1, Lcom/helpshift/R$id;->hs__new_conversation_btn:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/Button;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationButton:Landroid/widget/Button;

    .line 155
    sget p1, Lcom/helpshift/R$id;->csat_view_layout:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Lcom/helpshift/support/widget/CSATView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->csatView:Lcom/helpshift/support/widget/CSATView;

    .line 156
    sget p1, Lcom/helpshift/R$id;->hs__new_conversation_footer_reason:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationReason:Landroid/widget/TextView;

    .line 157
    invoke-direct {p0}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->setBorderToNewConversationButton()V

    return-void
.end method

.method private setBorderToNewConversationButton()V
    .registers 8

    .line 175
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    .line 176
    invoke-static {v0}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->access$000(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;)Landroid/content/Context;

    move-result-object v0

    sget v1, Lcom/helpshift/R$drawable;->hs__button_with_border:I

    invoke-static {v0, v1}, Landroid/support/v4/content/ContextCompat;->getDrawable(Landroid/content/Context;I)Landroid/graphics/drawable/Drawable;

    move-result-object v0

    move-object v2, v0

    check-cast v2, Landroid/graphics/drawable/GradientDrawable;

    .line 177
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    invoke-static {v0}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->access$000(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;)Landroid/content/Context;

    move-result-object v0

    const/high16 v1, 0x3f800000    # 1.0f

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->dpToPx(Landroid/content/Context;F)F

    move-result v0

    float-to-int v0, v0

    .line 179
    iget-object v1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    invoke-static {v1}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->access$000(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;)Landroid/content/Context;

    move-result-object v1

    sget v3, Lcom/helpshift/R$attr;->colorAccent:I

    invoke-static {v1, v3}, Lcom/helpshift/util/Styles;->getColor(Landroid/content/Context;I)I

    move-result v1

    invoke-virtual {v2, v0, v1}, Landroid/graphics/drawable/GradientDrawable;->setStroke(II)V

    .line 181
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    invoke-static {v0}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->access$000(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;)Landroid/content/Context;

    move-result-object v0

    sget v1, Lcom/helpshift/R$attr;->hs__footerPromptBackground:I

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->getColor(Landroid/content/Context;I)I

    move-result v0

    invoke-virtual {v2, v0}, Landroid/graphics/drawable/GradientDrawable;->setColor(I)V

    .line 183
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    invoke-static {v0}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->access$000(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;)Landroid/content/Context;

    move-result-object v0

    const/high16 v1, 0x40800000    # 4.0f

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->dpToPx(Landroid/content/Context;F)F

    move-result v0

    float-to-int v5, v0

    .line 184
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    invoke-static {v0}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->access$000(Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;)Landroid/content/Context;

    move-result-object v0

    const/high16 v1, 0x40c00000    # 6.0f

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->dpToPx(Landroid/content/Context;F)F

    move-result v0

    float-to-int v6, v0

    .line 185
    new-instance v0, Landroid/graphics/drawable/InsetDrawable;

    move-object v1, v0

    move v3, v5

    move v4, v6

    invoke-direct/range {v1 .. v6}, Landroid/graphics/drawable/InsetDrawable;-><init>(Landroid/graphics/drawable/Drawable;IIII)V

    .line 187
    sget v1, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v2, 0x10

    if-lt v1, v2, :cond_68

    .line 188
    iget-object v1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationButton:Landroid/widget/Button;

    invoke-virtual {v1, v0}, Landroid/widget/Button;->setBackground(Landroid/graphics/drawable/Drawable;)V

    goto :goto_6d

    .line 191
    :cond_68
    iget-object v1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->newConversationButton:Landroid/widget/Button;

    invoke-virtual {v1, v0}, Landroid/widget/Button;->setBackgroundDrawable(Landroid/graphics/drawable/Drawable;)V

    :goto_6d
    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 2

    .line 162
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->footerClickListener:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;

    if-eqz p1, :cond_d

    .line 163
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->footerClickListener:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;

    invoke-interface {p1}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;->onStartNewConversationButtonClick()V

    :cond_d
    return-void
.end method

.method public sendCSATSurvey(ILjava/lang/String;)V
    .registers 4

    .line 169
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    iget-object v0, v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->footerClickListener:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;

    if-eqz v0, :cond_d

    .line 170
    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;

    iget-object v0, v0, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder;->footerClickListener:Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;

    invoke-interface {v0, p1, p2}, Lcom/helpshift/support/conversations/messages/ConversationFooterViewBinder$ConversationFooterClickListener;->onCSATSurveySubmitted(ILjava/lang/String;)V

    :cond_d
    return-void
.end method
