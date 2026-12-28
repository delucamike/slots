###### Class com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder (com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder)
.class public Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;
.super Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;
.source "UserSelectableOptionViewDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;,
        Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/helpshift/support/conversations/messages/MessageViewDataBinder<",
        "Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;",
        "Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>(Landroid/content/Context;)V
    .registers 2

    .line 25
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder;-><init>(Landroid/content/Context;)V

    return-void
.end method


# virtual methods
.method public bridge synthetic bind(Landroid/support/v7/widget/RecyclerView$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 3

    .line 21
    check-cast p1, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;

    check-cast p2, Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;

    invoke-virtual {p0, p1, p2}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->bind(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;)V

    return-void
.end method

.method public bind(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;)V
    .registers 26

    move-object/from16 v6, p0

    move-object/from16 v7, p1

    move-object/from16 v8, p2

    .line 42
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsContainer:Landroid/widget/LinearLayout;

    invoke-virtual {v0}, Landroid/widget/LinearLayout;->removeAllViews()V

    .line 44
    iget-object v0, v8, Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    iget-object v0, v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->inputLabel:Ljava/lang/String;

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    const/16 v9, 0x8

    const/4 v10, 0x0

    if-nez v0, :cond_27

    .line 45
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsHeaderTextView:Landroid/widget/TextView;

    invoke-virtual {v0, v10}, Landroid/widget/TextView;->setVisibility(I)V

    .line 46
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsHeaderTextView:Landroid/widget/TextView;

    iget-object v1, v8, Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    iget-object v1, v1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->inputLabel:Ljava/lang/String;

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    goto :goto_2c

    .line 49
    :cond_27
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsHeaderTextView:Landroid/widget/TextView;

    invoke-virtual {v0, v9}, Landroid/widget/TextView;->setVisibility(I)V

    .line 52
    :goto_2c
    new-instance v22, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iget-object v3, v6, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    const/4 v5, 0x0

    move-object/from16 v0, v22

    move-object/from16 v1, p0

    move-object/from16 v2, p1

    move-object/from16 v4, p2

    invoke-direct/range {v0 .. v5}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;-><init>(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;Z)V

    .line 57
    iget-object v0, v6, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->context:Landroid/content/Context;

    invoke-static {v0}, Lcom/helpshift/support/util/Styles;->isTablet(Landroid/content/Context;)Z

    move-result v0

    if-eqz v0, :cond_4b

    const-wide v0, 0x3fe3333333333334L    # 0.6000000000000001

    :goto_49
    move-wide v13, v0

    goto :goto_51

    :cond_4b
    const-wide v0, 0x3fe999999999999aL    # 0.8

    goto :goto_49

    .line 58
    :goto_51
    iget-object v0, v6, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->context:Landroid/content/Context;

    invoke-virtual {v0}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v0

    sget v1, Lcom/helpshift/R$dimen;->activity_horizontal_margin_medium:I

    invoke-virtual {v0, v1}, Landroid/content/res/Resources;->getDimension(I)F

    move-result v0

    float-to-int v15, v0

    .line 60
    new-instance v0, Lcom/helpshift/support/views/HSAdjustableSelectOptionsViewInflater;

    iget-object v12, v6, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->context:Landroid/content/Context;

    iget-object v1, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsContainer:Landroid/widget/LinearLayout;

    sget v17, Lcom/helpshift/R$layout;->hs__msg_user_selectable_option:I

    sget v18, Lcom/helpshift/R$id;->selectable_option_text:I

    sget v19, Lcom/helpshift/R$drawable;->hs__pill:I

    sget v20, Lcom/helpshift/R$attr;->hs__selectableOptionColor:I

    iget-object v2, v8, Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    iget-object v2, v2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->options:Ljava/util/List;

    move-object v11, v0

    move-object/from16 v16, v1

    move-object/from16 v21, v2

    invoke-direct/range {v11 .. v22}, Lcom/helpshift/support/views/HSAdjustableSelectOptionsViewInflater;-><init>(Landroid/content/Context;DILandroid/widget/LinearLayout;IIIILjava/util/List;Landroid/view/View$OnClickListener;)V

    .line 72
    invoke-virtual {v0}, Lcom/helpshift/support/views/HSAdjustableSelectOptionsViewInflater;->inflate()V

    .line 74
    iget-object v0, v8, Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    iget-boolean v0, v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->required:Z

    if-nez v0, :cond_d4

    .line 77
    iget-object v0, v8, Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    iget-object v0, v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->skipLabel:Ljava/lang/String;

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_d4

    .line 81
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    invoke-virtual {v0}, Landroid/widget/TextView;->getPaddingLeft()I

    move-result v0

    .line 82
    iget-object v1, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    invoke-virtual {v1}, Landroid/widget/TextView;->getPaddingTop()I

    move-result v1

    .line 83
    iget-object v2, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    invoke-virtual {v2}, Landroid/widget/TextView;->getPaddingRight()I

    move-result v2

    .line 84
    iget-object v3, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    invoke-virtual {v3}, Landroid/widget/TextView;->getPaddingBottom()I

    move-result v3

    .line 85
    iget-object v4, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    sget v5, Lcom/helpshift/R$drawable;->hs__pill_small:I

    sget v9, Lcom/helpshift/R$attr;->hs__selectableOptionColor:I

    invoke-virtual {v6, v4, v5, v9}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->setDrawable(Landroid/view/View;II)V

    .line 86
    iget-object v4, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    invoke-virtual {v4, v0, v1, v2, v3}, Landroid/widget/TextView;->setPadding(IIII)V

    .line 88
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    iget-object v1, v8, Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    iget-object v1, v1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->skipLabel:Ljava/lang/String;

    invoke-virtual {v0, v1}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 89
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    invoke-virtual {v0, v10}, Landroid/widget/TextView;->setVisibility(I)V

    .line 90
    iget-object v9, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    new-instance v10, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iget-object v3, v6, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    const/4 v5, 0x1

    move-object v0, v10

    move-object/from16 v1, p0

    move-object/from16 v2, p1

    move-object/from16 v4, p2

    invoke-direct/range {v0 .. v5}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;-><init>(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;Z)V

    invoke-virtual {v9, v10}, Landroid/widget/TextView;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    goto :goto_d9

    .line 94
    :cond_d4
    iget-object v0, v7, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    invoke-virtual {v0, v9}, Landroid/widget/TextView;->setVisibility(I)V

    :goto_d9
    return-void
.end method

.method public bridge synthetic createViewHolder(Landroid/view/ViewGroup;)Landroid/support/v7/widget/RecyclerView$ViewHolder;
    .registers 2

    .line 21
    invoke-virtual {p0, p1}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;->createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;

    move-result-object p1

    return-object p1
.end method

.method public createViewHolder(Landroid/view/ViewGroup;)Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;
    .registers 5

    .line 31
    invoke-virtual {p1}, Landroid/view/ViewGroup;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Landroid/view/LayoutInflater;->from(Landroid/content/Context;)Landroid/view/LayoutInflater;

    move-result-object v0

    sget v1, Lcom/helpshift/R$layout;->hs__msg_user_selectable_options_container:I

    const/4 v2, 0x0

    invoke-virtual {v0, v1, p1, v2}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    .line 33
    new-instance v0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;-><init>(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;Landroid/view/View;)V

    .line 34
    invoke-virtual {v0, v2}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->setIsRecyclable(Z)V

    return-object v0
.end method

###### Class com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder.OnOptionSelectedListener (com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder$OnOptionSelectedListener)
.class final Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;
.super Ljava/lang/Object;
.source "UserSelectableOptionViewDataBinder.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x12
    name = "OnOptionSelectedListener"
.end annotation


# instance fields
.field final isSkip:Z

.field final message:Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;

.field final messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;

.field final viewHolder:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;Z)V
    .registers 6

    .line 122
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->this$0:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 123
    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->viewHolder:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;

    .line 124
    iput-object p3, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    .line 125
    iput-object p4, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->message:Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;

    .line 126
    iput-boolean p5, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->isSkip:Z

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 9

    .line 131
    check-cast p1, Landroid/widget/TextView;

    .line 137
    new-instance v0, Lcom/helpshift/animation/CollapseViewAnimation;

    iget-object v1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->viewHolder:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;

    iget-object v1, v1, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsMessageView:Landroid/widget/LinearLayout;

    invoke-direct {v0, v1}, Lcom/helpshift/animation/CollapseViewAnimation;-><init>(Landroid/widget/LinearLayout;)V

    const/16 v1, 0xfa

    int-to-long v1, v1

    .line 138
    invoke-virtual {v0, v1, v2}, Lcom/helpshift/animation/CollapseViewAnimation;->setDuration(J)V

    const/4 v3, 0x1

    .line 139
    invoke-virtual {v0, v3}, Lcom/helpshift/animation/CollapseViewAnimation;->setFillAfter(Z)V

    .line 142
    new-instance v4, Landroid/view/animation/AlphaAnimation;

    const/high16 v5, 0x3f800000    # 1.0f

    const/4 v6, 0x0

    invoke-direct {v4, v5, v6}, Landroid/view/animation/AlphaAnimation;-><init>(FF)V

    .line 143
    invoke-virtual {v4, v1, v2}, Landroid/view/animation/AlphaAnimation;->setDuration(J)V

    .line 144
    invoke-virtual {v4, v3}, Landroid/view/animation/AlphaAnimation;->setFillAfter(Z)V

    .line 146
    new-instance v1, Landroid/view/animation/AnimationSet;

    invoke-direct {v1, v3}, Landroid/view/animation/AnimationSet;-><init>(Z)V

    .line 147
    invoke-virtual {v1, v4}, Landroid/view/animation/AnimationSet;->addAnimation(Landroid/view/animation/Animation;)V

    .line 148
    invoke-virtual {v1, v0}, Landroid/view/animation/AnimationSet;->addAnimation(Landroid/view/animation/Animation;)V

    .line 149
    new-instance v0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;-><init>(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;Landroid/widget/TextView;)V

    invoke-virtual {v1, v0}, Landroid/view/animation/AnimationSet;->setAnimationListener(Landroid/view/animation/Animation$AnimationListener;)V

    .line 169
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->viewHolder:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsMessageView:Landroid/widget/LinearLayout;

    invoke-virtual {p1, v1}, Landroid/widget/LinearLayout;->startAnimation(Landroid/view/animation/Animation;)V

    return-void
.end method

###### Class com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder.OnOptionSelectedListener.AnonymousClass1 (com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1)
.class Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;
.super Ljava/lang/Object;
.source "UserSelectableOptionViewDataBinder.java"

# interfaces
.implements Landroid/view/animation/Animation$AnimationListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->onClick(Landroid/view/View;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

.field final synthetic val$clickedView:Landroid/widget/TextView;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;Landroid/widget/TextView;)V
    .registers 3

    .line 149
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->this$1:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iput-object p2, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->val$clickedView:Landroid/widget/TextView;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onAnimationEnd(Landroid/view/animation/Animation;)V
    .registers 5

    .line 156
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->this$1:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->viewHolder:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsMessageView:Landroid/widget/LinearLayout;

    const/16 v0, 0x8

    invoke-virtual {p1, v0}, Landroid/widget/LinearLayout;->setVisibility(I)V

    .line 157
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->this$1:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    if-eqz p1, :cond_28

    .line 159
    iget-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->this$1:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iget-object p1, p1, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->messageClickListener:Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;

    iget-object v0, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->this$1:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iget-object v0, v0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->message:Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;

    iget-object v1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->val$clickedView:Landroid/widget/TextView;

    invoke-virtual {v1}, Landroid/widget/TextView;->getTag()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;

    iget-object v2, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener$1;->this$1:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;

    iget-boolean v2, v2, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$OnOptionSelectedListener;->isSkip:Z

    invoke-interface {p1, v0, v1, v2}, Lcom/helpshift/support/conversations/messages/MessageViewDataBinder$MessageItemClickListener;->handleOptionSelected(Lcom/helpshift/conversation/activeconversation/message/OptionInputMessageDM;Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;Z)V

    :cond_28
    return-void
.end method

.method public onAnimationRepeat(Landroid/view/animation/Animation;)V
    .registers 2

    return-void
.end method

.method public onAnimationStart(Landroid/view/animation/Animation;)V
    .registers 2

    return-void
.end method

###### Class com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder.ViewHolder (com.helpshift.support.conversations.messages.UserSelectableOptionViewDataBinder$ViewHolder)
.class public final Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;
.super Landroid/support/v7/widget/RecyclerView$ViewHolder;
.source "UserSelectableOptionViewDataBinder.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x14
    name = "ViewHolder"
.end annotation


# instance fields
.field final optionsContainer:Landroid/widget/LinearLayout;

.field final optionsHeaderTextView:Landroid/widget/TextView;

.field final optionsMessageView:Landroid/widget/LinearLayout;

.field final optionsSkipTextView:Landroid/widget/TextView;

.field final synthetic this$0:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;Landroid/view/View;)V
    .registers 3

    .line 105
    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->this$0:Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder;

    .line 106
    invoke-direct {p0, p2}, Landroid/support/v7/widget/RecyclerView$ViewHolder;-><init>(Landroid/view/View;)V

    .line 107
    sget p1, Lcom/helpshift/R$id;->options_message_view:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/LinearLayout;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsMessageView:Landroid/widget/LinearLayout;

    .line 108
    sget p1, Lcom/helpshift/R$id;->selectable_options_container:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/LinearLayout;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsContainer:Landroid/widget/LinearLayout;

    .line 109
    sget p1, Lcom/helpshift/R$id;->options_header:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsHeaderTextView:Landroid/widget/TextView;

    .line 110
    sget p1, Lcom/helpshift/R$id;->selectable_option_skip:I

    invoke-virtual {p2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/TextView;

    iput-object p1, p0, Lcom/helpshift/support/conversations/messages/UserSelectableOptionViewDataBinder$ViewHolder;->optionsSkipTextView:Landroid/widget/TextView;

    return-void
.end method
