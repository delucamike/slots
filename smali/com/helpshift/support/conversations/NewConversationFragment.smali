###### Class com.helpshift.support.conversations.NewConversationFragment (com.helpshift.support.conversations.NewConversationFragment)
.class public Lcom/helpshift/support/conversations/NewConversationFragment;
.super Lcom/helpshift/support/conversations/BaseConversationFragment;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/support/conversations/NewConversationRouter;


# static fields
.field public static final FRAGMENT_TAG:Ljava/lang/String; = "HSNewConversationFragment"

.field public static final SEARCH_PERFORMED:Ljava/lang/String; = "search_performed"

.field public static final SHOULD_DROP_META:Ljava/lang/String; = "dropMeta"

.field public static final SOURCE_SEARCH_QUERY:Ljava/lang/String; = "source_search_query"


# instance fields
.field private descriptionField:Landroid/support/design/widget/TextInputEditText;

.field newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field private renderer:Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

.field private selectedImageFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

.field private shouldUpdateAttachment:Z


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 42
    invoke-direct {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;-><init>()V

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;
    .registers 1

    .line 42
    iget-object p0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->renderer:Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    return-object p0
.end method

.method private addViewStateObservers()V
    .registers 4

    .line 94
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getDomain()Lcom/helpshift/common/domain/Domain;

    move-result-object v0

    .line 97
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getDescriptionViewState()Lcom/helpshift/widget/TextViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$1;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$1;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/TextViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    .line 107
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getProgressBarViewState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$2;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$2;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/BaseViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    .line 116
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getStartConversationButtonState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$3;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$3;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/BaseViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    .line 125
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getAttachImageButtonViewState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$4;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$4;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/BaseViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    .line 134
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getImageAttachmentViewState()Lcom/helpshift/widget/ImageAttachmentViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$5;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$5;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/ImageAttachmentViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    .line 144
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getNameViewState()Lcom/helpshift/widget/TextViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$6;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$6;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/TextViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    .line 154
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getEmailViewState()Lcom/helpshift/widget/TextViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$7;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$7;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/TextViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    .line 164
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getProfileFormViewState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v1

    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$8;

    invoke-direct {v2, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$8;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v1, v0, v2}, Lcom/helpshift/widget/BaseViewState;->subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V

    return-void
.end method

.method private initialize(Landroid/view/View;)V
    .registers 23

    move-object/from16 v14, p0

    move-object/from16 v0, p1

    move-object/from16 v15, p0

    .line 233
    sget v1, Lcom/helpshift/R$id;->hs__conversationDetailWrapper:I

    invoke-virtual {v0, v1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/support/design/widget/TextInputLayout;

    move-object v2, v1

    const/4 v3, 0x0

    .line 234
    invoke-virtual {v1, v3}, Landroid/support/design/widget/TextInputLayout;->setHintEnabled(Z)V

    .line 235
    invoke-virtual {v1, v3}, Landroid/support/design/widget/TextInputLayout;->setHintAnimationEnabled(Z)V

    .line 236
    sget v1, Lcom/helpshift/R$id;->hs__conversationDetail:I

    invoke-virtual {v0, v1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/support/design/widget/TextInputEditText;

    iput-object v1, v14, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    .line 238
    sget v1, Lcom/helpshift/R$id;->hs__usernameWrapper:I

    invoke-virtual {v0, v1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/support/design/widget/TextInputLayout;

    move-object v4, v1

    .line 239
    invoke-virtual {v1, v3}, Landroid/support/design/widget/TextInputLayout;->setHintEnabled(Z)V

    .line 240
    invoke-virtual {v1, v3}, Landroid/support/design/widget/TextInputLayout;->setHintAnimationEnabled(Z)V

    .line 241
    sget v1, Lcom/helpshift/R$id;->hs__username:I

    invoke-virtual {v0, v1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/support/design/widget/TextInputEditText;

    move-object v5, v1

    .line 243
    sget v6, Lcom/helpshift/R$id;->hs__emailWrapper:I

    invoke-virtual {v0, v6}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v6

    move-object v7, v6

    check-cast v7, Landroid/support/design/widget/TextInputLayout;

    move-object v6, v7

    .line 244
    invoke-virtual {v7, v3}, Landroid/support/design/widget/TextInputLayout;->setHintEnabled(Z)V

    .line 245
    invoke-virtual {v7, v3}, Landroid/support/design/widget/TextInputLayout;->setHintAnimationEnabled(Z)V

    .line 246
    sget v7, Lcom/helpshift/R$id;->hs__email:I

    invoke-virtual {v0, v7}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v7

    move-object v13, v7

    check-cast v13, Landroid/support/design/widget/TextInputEditText;

    move-object v7, v13

    .line 248
    sget v8, Lcom/helpshift/R$id;->progress_bar:I

    invoke-virtual {v0, v8}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v8

    check-cast v8, Landroid/widget/ProgressBar;

    .line 249
    sget v9, Lcom/helpshift/R$id;->hs__screenshot:I

    invoke-virtual {v0, v9}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v9

    check-cast v9, Landroid/widget/ImageView;

    .line 250
    sget v10, Lcom/helpshift/R$id;->attachment_file_name:I

    invoke-virtual {v0, v10}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v10

    check-cast v10, Landroid/widget/TextView;

    .line 251
    sget v11, Lcom/helpshift/R$id;->attachment_file_size:I

    invoke-virtual {v0, v11}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v11

    check-cast v11, Landroid/widget/TextView;

    .line 252
    sget v12, Lcom/helpshift/R$id;->screenshot_view_container:I

    invoke-virtual {v0, v12}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v12

    check-cast v12, Landroid/support/v7/widget/CardView;

    const v3, 0x102001a

    .line 253
    invoke-virtual {v0, v3}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/ImageButton;

    move-object v3, v13

    move-object v13, v0

    .line 255
    new-instance v0, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-object/from16 v17, v0

    invoke-virtual/range {p0 .. p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getContext()Landroid/content/Context;

    move-result-object v16

    move-object/from16 v18, v1

    move-object/from16 v1, v16

    move-object/from16 v19, v3

    iget-object v3, v14, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    move-object/from16 v20, v19

    .line 268
    invoke-virtual/range {p0 .. p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getView()Landroid/view/View;

    move-result-object v16

    move-object/from16 v14, v16

    .line 270
    invoke-virtual/range {p0 .. p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object v16

    invoke-direct/range {v0 .. v16}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;-><init>(Landroid/content/Context;Landroid/support/design/widget/TextInputLayout;Landroid/support/design/widget/TextInputEditText;Landroid/support/design/widget/TextInputLayout;Landroid/support/design/widget/TextInputEditText;Landroid/support/design/widget/TextInputLayout;Landroid/support/design/widget/TextInputEditText;Landroid/widget/ProgressBar;Landroid/widget/ImageView;Landroid/widget/TextView;Landroid/widget/TextView;Landroid/support/v7/widget/CardView;Landroid/widget/ImageButton;Landroid/view/View;Lcom/helpshift/support/conversations/NewConversationRouter;Lcom/helpshift/support/fragments/IToolbarMenuItemRenderer;)V

    move-object/from16 v1, v17

    move-object/from16 v0, p0

    iput-object v1, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->renderer:Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    .line 271
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v1

    iget-object v2, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->renderer:Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    invoke-interface {v1, v2}, Lcom/helpshift/CoreApi;->getNewConversationViewModel(Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;)Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    move-result-object v1

    iput-object v1, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    .line 274
    iget-boolean v1, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->shouldUpdateAttachment:Z

    if-eqz v1, :cond_c5

    .line 275
    iget-object v1, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v2, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->selectedImageFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-virtual {v1, v2}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setImageAttachment(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    const/4 v1, 0x0

    .line 276
    iput-boolean v1, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->shouldUpdateAttachment:Z

    goto :goto_c6

    :cond_c5
    const/4 v1, 0x0

    .line 279
    :goto_c6
    iget-object v2, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    new-instance v3, Lcom/helpshift/support/conversations/NewConversationFragment$9;

    invoke-direct {v3, v0}, Lcom/helpshift/support/conversations/NewConversationFragment$9;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v2, v3}, Landroid/support/design/widget/TextInputEditText;->addTextChangedListener(Landroid/text/TextWatcher;)V

    .line 286
    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$10;

    invoke-direct {v2, v0}, Lcom/helpshift/support/conversations/NewConversationFragment$10;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    move-object/from16 v3, v18

    invoke-virtual {v3, v2}, Landroid/support/design/widget/TextInputEditText;->addTextChangedListener(Landroid/text/TextWatcher;)V

    .line 293
    new-instance v2, Lcom/helpshift/support/conversations/NewConversationFragment$11;

    invoke-direct {v2, v0}, Lcom/helpshift/support/conversations/NewConversationFragment$11;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    move-object/from16 v7, v20

    invoke-virtual {v7, v2}, Landroid/support/design/widget/TextInputEditText;->addTextChangedListener(Landroid/text/TextWatcher;)V

    .line 300
    invoke-virtual/range {p0 .. p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v2

    if-eqz v2, :cond_10f

    const-string v3, "source_search_query"

    .line 302
    invoke-virtual {v2, v3}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    .line 303
    iget-object v4, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v4, v3}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setSearchQuery(Ljava/lang/String;)V

    const-string v3, "dropMeta"

    .line 305
    invoke-virtual {v2, v3}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;)Z

    move-result v2

    .line 306
    iget-object v3, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v3, v2}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setShouldDropCustomMetadata(Z)V

    .line 308
    invoke-virtual/range {p0 .. p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v2

    const-string v3, "search_performed"

    invoke-virtual {v2, v3, v1}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;Z)Z

    move-result v1

    .line 309
    iget-object v2, v0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v2, v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setWasSearchPerformed(Z)V

    :cond_10f
    return-void
.end method

.method public static newInstance(Landroid/os/Bundle;)Lcom/helpshift/support/conversations/NewConversationFragment;
    .registers 2

    .line 60
    new-instance v0, Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;-><init>()V

    .line 61
    invoke-virtual {v0, p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->setArguments(Landroid/os/Bundle;)V

    return-object v0
.end method

.method private removeViewStateObservers()V
    .registers 2

    .line 175
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getDescriptionViewState()Lcom/helpshift/widget/TextViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/TextViewState;->unsubscribe()V

    .line 176
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getProgressBarViewState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/BaseViewState;->unsubscribe()V

    .line 177
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getStartConversationButtonState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/BaseViewState;->unsubscribe()V

    .line 178
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getAttachImageButtonViewState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/BaseViewState;->unsubscribe()V

    .line 179
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getImageAttachmentViewState()Lcom/helpshift/widget/ImageAttachmentViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/ImageAttachmentViewState;->unsubscribe()V

    .line 180
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getNameViewState()Lcom/helpshift/widget/TextViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/TextViewState;->unsubscribe()V

    .line 181
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getEmailViewState()Lcom/helpshift/widget/TextViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/TextViewState;->unsubscribe()V

    .line 182
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getProfileFormViewState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/widget/BaseViewState;->unsubscribe()V

    return-void
.end method

.method private setViewListeners(Landroid/view/View;)V
    .registers 4

    .line 318
    sget v0, Lcom/helpshift/R$id;->hs__conversationDetail:I

    invoke-virtual {p1, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/support/design/widget/TextInputEditText;

    iput-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    .line 319
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    new-instance v1, Lcom/helpshift/support/conversations/NewConversationFragment$12;

    invoke-direct {v1, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$12;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v0, v1}, Landroid/support/design/widget/TextInputEditText;->setOnTouchListener(Landroid/view/View$OnTouchListener;)V

    const v0, 0x102001a

    .line 334
    invoke-virtual {p1, v0}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/ImageButton;

    const/16 v1, 0x8

    .line 335
    invoke-virtual {v0, v1}, Landroid/widget/ImageButton;->setVisibility(I)V

    .line 336
    sget v1, Lcom/helpshift/R$id;->hs__screenshot:I

    invoke-virtual {p1, v1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/ImageView;

    .line 337
    new-instance v1, Lcom/helpshift/support/conversations/NewConversationFragment$13;

    invoke-direct {v1, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$13;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {v0, v1}, Landroid/widget/ImageButton;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 343
    new-instance v0, Lcom/helpshift/support/conversations/NewConversationFragment$14;

    invoke-direct {v0, p0}, Lcom/helpshift/support/conversations/NewConversationFragment$14;-><init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V

    invoke-virtual {p1, v0}, Landroid/widget/ImageView;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    return-void
.end method


# virtual methods
.method public exitNewConversationView()V
    .registers 2

    .line 400
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/support/fragments/SupportFragment;->exitSdkSession()V

    return-void
.end method

.method protected getScreenshotMode()I
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

.method protected getToolbarTitle()Ljava/lang/String;
    .registers 2

    .line 197
    sget v0, Lcom/helpshift/R$string;->hs__new_conversation_header:I

    invoke-virtual {p0, v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getString(I)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method protected getViewName()Lcom/helpshift/support/util/AppSessionConstants$Screen;
    .registers 2

    .line 192
    sget-object v0, Lcom/helpshift/support/util/AppSessionConstants$Screen;->NEW_CONVERSATION:Lcom/helpshift/support/util/AppSessionConstants$Screen;

    return-object v0
.end method

.method public handleScreenshotAction(Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;Lcom/helpshift/conversation/dto/ImagePickerFile;)Z
    .registers 4

    .line 362
    sget-object v0, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction:[I

    invoke-virtual {p1}, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;->ordinal()I

    move-result p1

    aget p1, v0, p1

    const/4 v0, 0x1

    packed-switch p1, :pswitch_data_2e

    const/4 p1, 0x0

    return p1

    .line 375
    :pswitch_e
    iget-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    const/4 p2, 0x0

    if-nez p1, :cond_18

    .line 376
    iput-object p2, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->selectedImageFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    .line 377
    iput-boolean v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->shouldUpdateAttachment:Z

    goto :goto_1d

    .line 380
    :cond_18
    iget-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {p1, p2}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setImageAttachment(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    :goto_1d
    return v0

    .line 365
    :pswitch_1e
    iget-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    if-nez p1, :cond_27

    .line 366
    iput-object p2, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->selectedImageFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    .line 367
    iput-boolean v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->shouldUpdateAttachment:Z

    goto :goto_2c

    .line 370
    :cond_27
    iget-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {p1, p2}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setImageAttachment(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    :goto_2c
    return v0

    nop

    :pswitch_data_2e
    .packed-switch 0x1
        :pswitch_1e
        :pswitch_e
    .end packed-switch
.end method

.method public onAuthenticationFailure()V
    .registers 2

    .line 419
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportController()Lcom/helpshift/support/controllers/SupportController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/support/controllers/SupportController;->onAuthenticationFailure()V

    return-void
.end method

.method public onCreateOptionMenuCalled()V
    .registers 3

    .line 424
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->renderer:Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    .line 425
    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getStartConversationButtonState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/widget/BaseViewState;->isVisible()Z

    move-result v1

    .line 424
    invoke-virtual {v0, v1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateStartConversationButton(Z)V

    .line 426
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->renderer:Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    .line 427
    invoke-virtual {v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->getAttachImageButtonViewState()Lcom/helpshift/widget/BaseViewState;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/widget/BaseViewState;->isVisible()Z

    move-result v1

    invoke-virtual {v0, v1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateImageAttachmentButton(Z)V

    return-void
.end method

.method public onCreateView(Landroid/view/LayoutInflater;Landroid/view/ViewGroup;Landroid/os/Bundle;)Landroid/view/View;
    .registers 5

    .line 68
    sget p3, Lcom/helpshift/R$layout;->hs__new_conversation_fragment:I

    const/4 v0, 0x0

    invoke-virtual {p1, p3, p2, v0}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    return-object p1
.end method

.method public onDestroyView()V
    .registers 3

    .line 220
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->renderer:Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->unregisterRenderer(Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;)V

    .line 221
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    const/4 v1, -0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setConversationViewState(I)V

    .line 222
    invoke-super {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->onDestroyView()V

    return-void
.end method

.method public onMenuItemClicked(Lcom/helpshift/support/fragments/HSMenuItemType;)V
    .registers 4

    .line 432
    sget-object v0, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    invoke-virtual {p1}, Lcom/helpshift/support/fragments/HSMenuItemType;->ordinal()I

    move-result p1

    aget p1, v0, p1

    packed-switch p1, :pswitch_data_30

    goto :goto_2e

    .line 437
    :pswitch_c
    new-instance p1, Landroid/os/Bundle;

    invoke-direct {p1}, Landroid/os/Bundle;-><init>()V

    const-string v0, "key_screenshot_mode"

    .line 438
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getScreenshotMode()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Landroid/os/Bundle;->putInt(Ljava/lang/String;I)V

    const-string v0, "key_refers_id"

    const/4 v1, 0x0

    .line 439
    invoke-virtual {p1, v0, v1}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    .line 440
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object v0

    const/4 v1, 0x1

    invoke-virtual {v0, v1, p1}, Lcom/helpshift/support/fragments/SupportFragment;->launchImagePicker(ZLandroid/os/Bundle;)V

    goto :goto_2e

    .line 434
    :pswitch_29
    iget-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->showSearchOrStartNewConversation()V

    :goto_2e
    return-void

    nop

    :pswitch_data_30
    .packed-switch 0x1
        :pswitch_29
        :pswitch_c
    .end packed-switch
.end method

.method public onPause()V
    .registers 3

    .line 227
    invoke-direct {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->removeViewStateObservers()V

    .line 228
    invoke-super {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->onPause()V

    .line 229
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getContext()Landroid/content/Context;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    invoke-static {v0, v1}, Lcom/helpshift/support/util/KeyboardUtil;->hideKeyboard(Landroid/content/Context;Landroid/view/View;)V

    return-void
.end method

.method protected onPermissionGranted(I)V
    .registers 4

    const/4 v0, 0x2

    if-eq p1, v0, :cond_4

    goto :goto_1a

    .line 204
    :cond_4
    new-instance p1, Landroid/os/Bundle;

    invoke-direct {p1}, Landroid/os/Bundle;-><init>()V

    const-string v0, "key_screenshot_mode"

    .line 205
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getScreenshotMode()I

    move-result v1

    invoke-virtual {p1, v0, v1}, Landroid/os/Bundle;->putInt(Ljava/lang/String;I)V

    .line 206
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object v0

    const/4 v1, 0x0

    invoke-virtual {v0, v1, p1}, Lcom/helpshift/support/fragments/SupportFragment;->launchImagePicker(ZLandroid/os/Bundle;)V

    :goto_1a
    return-void
.end method

.method public onResume()V
    .registers 3

    .line 82
    invoke-super {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->onResume()V

    .line 83
    invoke-direct {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V

    .line 84
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_19

    .line 85
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object v0

    sget-object v1, Lcom/helpshift/analytics/AnalyticsEventType;->REPORTED_ISSUE:Lcom/helpshift/analytics/AnalyticsEventType;

    invoke-virtual {v0, v1}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->pushEvent(Lcom/helpshift/analytics/AnalyticsEventType;)V

    .line 87
    :cond_19
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    invoke-virtual {v0}, Landroid/support/design/widget/TextInputEditText;->requestFocus()Z

    .line 88
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getContext()Landroid/content/Context;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->descriptionField:Landroid/support/design/widget/TextInputEditText;

    invoke-static {v0, v1}, Lcom/helpshift/support/util/KeyboardUtil;->showKeyboard(Landroid/content/Context;Landroid/view/View;)V

    .line 89
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setConversationViewState(I)V

    return-void
.end method

.method public onStart()V
    .registers 2

    .line 74
    invoke-super {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->onStart()V

    .line 75
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_14

    .line 76
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->deleteCachedFilesForResolvedConversations()V

    :cond_14
    return-void
.end method

.method public onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
    .registers 3

    .line 213
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/NewConversationFragment;->initialize(Landroid/view/View;)V

    .line 214
    invoke-super {p0, p1, p2}, Lcom/helpshift/support/conversations/BaseConversationFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V

    .line 215
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/NewConversationFragment;->setViewListeners(Landroid/view/View;)V

    return-void
.end method

.method public showAttachmentPreviewScreenFromDraft(Lcom/helpshift/conversation/dto/ImagePickerFile;)V
    .registers 5

    .line 411
    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "key_screenshot_mode"

    const/4 v2, 0x2

    .line 412
    invoke-virtual {v0, v1, v2}, Landroid/os/Bundle;->putInt(Ljava/lang/String;I)V

    .line 413
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportController()Lcom/helpshift/support/controllers/SupportController;

    move-result-object v1

    sget-object v2, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$LaunchSource;->ATTACHMENT_DRAFT:Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$LaunchSource;

    invoke-virtual {v1, p1, v0, v2}, Lcom/helpshift/support/controllers/SupportController;->startScreenshotPreviewFragment(Lcom/helpshift/conversation/dto/ImagePickerFile;Landroid/os/Bundle;Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$LaunchSource;)V

    return-void
.end method

.method public showConversationScreen()V
    .registers 2

    .line 405
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->isResumed()Z

    move-result v0

    if-eqz v0, :cond_d

    .line 406
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportController()Lcom/helpshift/support/controllers/SupportController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/support/controllers/SupportController;->startConversationFlow()V

    :cond_d
    return-void
.end method

.method public showSearchResultFragment(Ljava/util/ArrayList;)V
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/ArrayList<",
            "Lcom/helpshift/support/Faq;",
            ">;)V"
        }
    .end annotation

    .line 393
    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "search_fragment_results"

    .line 394
    invoke-virtual {v0, v1, p1}, Landroid/os/Bundle;->putParcelableArrayList(Ljava/lang/String;Ljava/util/ArrayList;)V

    .line 395
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/NewConversationFragment;->getSupportController()Lcom/helpshift/support/controllers/SupportController;

    move-result-object p1

    invoke-virtual {p1, v0}, Lcom/helpshift/support/controllers/SupportController;->showConversationSearchResultFragment(Landroid/os/Bundle;)V

    return-void
.end method

.method public startNewConversation()V
    .registers 2

    .line 388
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->startNewConversation()V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass1 (com.helpshift.support.conversations.NewConversationFragment$1)
.class Lcom/helpshift/support/conversations/NewConversationFragment$1;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 97
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$1;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 4

    .line 100
    check-cast p1, Lcom/helpshift/widget/TextViewState;

    .line 102
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$1;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/TextViewState;->getText()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->setDescription(Ljava/lang/String;)V

    .line 103
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$1;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/TextViewState;->getError()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object p1

    invoke-virtual {v0, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateDescriptionErrorState(Lcom/helpshift/widget/TextViewState$TextViewStatesError;)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass10 (com.helpshift.support.conversations.NewConversationFragment$10)
.class Lcom/helpshift/support/conversations/NewConversationFragment$10;
.super Lcom/helpshift/support/conversations/TextWatcherAdapter;
.source "NewConversationFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->initialize(Landroid/view/View;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 286
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$10;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Lcom/helpshift/support/conversations/TextWatcherAdapter;-><init>()V

    return-void
.end method


# virtual methods
.method public onTextChanged(Ljava/lang/CharSequence;III)V
    .registers 5

    .line 289
    iget-object p2, p0, Lcom/helpshift/support/conversations/NewConversationFragment$10;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    iget-object p2, p2, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-interface {p1}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p2, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setName(Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass11 (com.helpshift.support.conversations.NewConversationFragment$11)
.class Lcom/helpshift/support/conversations/NewConversationFragment$11;
.super Lcom/helpshift/support/conversations/TextWatcherAdapter;
.source "NewConversationFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->initialize(Landroid/view/View;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 293
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$11;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Lcom/helpshift/support/conversations/TextWatcherAdapter;-><init>()V

    return-void
.end method


# virtual methods
.method public onTextChanged(Ljava/lang/CharSequence;III)V
    .registers 5

    .line 296
    iget-object p2, p0, Lcom/helpshift/support/conversations/NewConversationFragment$11;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    iget-object p2, p2, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-interface {p1}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p2, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setEmail(Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass12 (com.helpshift.support.conversations.NewConversationFragment$12)
.class Lcom/helpshift/support/conversations/NewConversationFragment$12;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Landroid/view/View$OnTouchListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->setViewListeners(Landroid/view/View;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 319
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$12;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onTouch(Landroid/view/View;Landroid/view/MotionEvent;)Z
    .registers 6

    .line 322
    invoke-virtual {p1}, Landroid/view/View;->getId()I

    move-result v0

    sget v1, Lcom/helpshift/R$id;->hs__conversationDetail:I

    const/4 v2, 0x0

    if-ne v0, v1, :cond_21

    .line 323
    invoke-virtual {p1}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object v0

    const/4 v1, 0x1

    invoke-interface {v0, v1}, Landroid/view/ViewParent;->requestDisallowInterceptTouchEvent(Z)V

    .line 324
    invoke-virtual {p2}, Landroid/view/MotionEvent;->getAction()I

    move-result p2

    and-int/lit16 p2, p2, 0xff

    if-eq p2, v1, :cond_1a

    goto :goto_21

    .line 326
    :cond_1a
    invoke-virtual {p1}, Landroid/view/View;->getParent()Landroid/view/ViewParent;

    move-result-object p1

    invoke-interface {p1, v2}, Landroid/view/ViewParent;->requestDisallowInterceptTouchEvent(Z)V

    :cond_21
    :goto_21
    return v2
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass13 (com.helpshift.support.conversations.NewConversationFragment$13)
.class Lcom/helpshift/support/conversations/NewConversationFragment$13;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->setViewListeners(Landroid/view/View;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 337
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$13;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 2

    .line 340
    iget-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$13;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    iget-object p1, p1, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->handleImageAttachmentClearButtonClick()V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass14 (com.helpshift.support.conversations.NewConversationFragment$14)
.class Lcom/helpshift/support/conversations/NewConversationFragment$14;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->setViewListeners(Landroid/view/View;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 343
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$14;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 2

    .line 346
    iget-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$14;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    iget-object p1, p1, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->handleImageAttachmentClick()V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass15 (com.helpshift.support.conversations.NewConversationFragment$15)
.class synthetic Lcom/helpshift/support/conversations/NewConversationFragment$15;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

.field static final synthetic $SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction:[I


# direct methods
.method static constructor <clinit>()V
    .registers 4

    .line 432
    invoke-static {}, Lcom/helpshift/support/fragments/HSMenuItemType;->values()[Lcom/helpshift/support/fragments/HSMenuItemType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    const/4 v0, 0x1

    :try_start_a
    sget-object v1, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    sget-object v2, Lcom/helpshift/support/fragments/HSMenuItemType;->START_NEW_CONVERSATION:Lcom/helpshift/support/fragments/HSMenuItemType;

    invoke-virtual {v2}, Lcom/helpshift/support/fragments/HSMenuItemType;->ordinal()I

    move-result v2

    aput v0, v1, v2
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_a .. :try_end_14} :catch_14

    :catch_14
    const/4 v1, 0x2

    :try_start_15
    sget-object v2, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    sget-object v3, Lcom/helpshift/support/fragments/HSMenuItemType;->SCREENSHOT_ATTACHMENT:Lcom/helpshift/support/fragments/HSMenuItemType;

    invoke-virtual {v3}, Lcom/helpshift/support/fragments/HSMenuItemType;->ordinal()I

    move-result v3

    aput v1, v2, v3
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_15 .. :try_end_1f} :catch_1f

    .line 362
    :catch_1f
    invoke-static {}, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;->values()[Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;

    move-result-object v2

    array-length v2, v2

    new-array v2, v2, [I

    sput-object v2, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction:[I

    :try_start_28
    sget-object v2, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction:[I

    sget-object v3, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;->ADD:Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;

    invoke-virtual {v3}, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;->ordinal()I

    move-result v3

    aput v0, v2, v3
    :try_end_32
    .catch Ljava/lang/NoSuchFieldError; {:try_start_28 .. :try_end_32} :catch_32

    :catch_32
    :try_start_32
    sget-object v0, Lcom/helpshift/support/conversations/NewConversationFragment$15;->$SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction:[I

    sget-object v2, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;->REMOVE:Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;

    invoke-virtual {v2}, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$ScreenshotAction;->ordinal()I

    move-result v2

    aput v1, v0, v2
    :try_end_3c
    .catch Ljava/lang/NoSuchFieldError; {:try_start_32 .. :try_end_3c} :catch_3c

    :catch_3c
    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass2 (com.helpshift.support.conversations.NewConversationFragment$2)
.class Lcom/helpshift/support/conversations/NewConversationFragment$2;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 107
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$2;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 3

    .line 111
    check-cast p1, Lcom/helpshift/widget/BaseViewState;

    .line 112
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$2;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/BaseViewState;->isVisible()Z

    move-result p1

    invoke-virtual {v0, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateProgressBarVisibility(Z)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass3 (com.helpshift.support.conversations.NewConversationFragment$3)
.class Lcom/helpshift/support/conversations/NewConversationFragment$3;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 116
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$3;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 3

    .line 120
    check-cast p1, Lcom/helpshift/widget/BaseViewState;

    .line 121
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$3;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/BaseViewState;->isVisible()Z

    move-result p1

    invoke-virtual {v0, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateStartConversationButton(Z)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass4 (com.helpshift.support.conversations.NewConversationFragment$4)
.class Lcom/helpshift/support/conversations/NewConversationFragment$4;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 125
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$4;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 3

    .line 129
    check-cast p1, Lcom/helpshift/widget/BaseViewState;

    .line 130
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$4;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/BaseViewState;->isVisible()Z

    move-result p1

    invoke-virtual {v0, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateImageAttachmentButton(Z)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass5 (com.helpshift.support.conversations.NewConversationFragment$5)
.class Lcom/helpshift/support/conversations/NewConversationFragment$5;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 134
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$5;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 4

    .line 137
    check-cast p1, Lcom/helpshift/widget/ImageAttachmentViewState;

    .line 138
    invoke-virtual {p1}, Lcom/helpshift/widget/ImageAttachmentViewState;->getImagePickerFile()Lcom/helpshift/conversation/dto/ImagePickerFile;

    move-result-object v0

    .line 139
    iget-object v1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$5;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v1}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v1

    invoke-virtual {v1, v0}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateImageAttachmentPickerFile(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    .line 140
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$5;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/ImageAttachmentViewState;->isClickable()Z

    move-result p1

    invoke-virtual {v0, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateImageAttachmentClick(Z)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass6 (com.helpshift.support.conversations.NewConversationFragment$6)
.class Lcom/helpshift/support/conversations/NewConversationFragment$6;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 144
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$6;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 4

    .line 148
    check-cast p1, Lcom/helpshift/widget/TextViewState;

    .line 149
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$6;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/TextViewState;->getText()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->setName(Ljava/lang/String;)V

    .line 150
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$6;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/TextViewState;->getError()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object p1

    invoke-virtual {v0, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateNameErrorState(Lcom/helpshift/widget/TextViewState$TextViewStatesError;)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass7 (com.helpshift.support.conversations.NewConversationFragment$7)
.class Lcom/helpshift/support/conversations/NewConversationFragment$7;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 154
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$7;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 4

    .line 158
    check-cast p1, Lcom/helpshift/widget/TextViewState;

    .line 159
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$7;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/TextViewState;->getText()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->setEmail(Ljava/lang/String;)V

    .line 160
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$7;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/TextViewState;->getError()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object v1

    invoke-virtual {p1}, Lcom/helpshift/widget/TextViewState;->isRequired()Z

    move-result p1

    invoke-virtual {v0, v1, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateEmailErrorState(Lcom/helpshift/widget/TextViewState$TextViewStatesError;Z)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass8 (com.helpshift.support.conversations.NewConversationFragment$8)
.class Lcom/helpshift/support/conversations/NewConversationFragment$8;
.super Ljava/lang/Object;
.source "NewConversationFragment.java"

# interfaces
.implements Lcom/helpshift/widget/HSObserver;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->addViewStateObservers()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 164
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$8;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onChanged(Ljava/lang/Object;)V
    .registers 3

    .line 168
    check-cast p1, Lcom/helpshift/widget/BaseViewState;

    .line 169
    iget-object v0, p0, Lcom/helpshift/support/conversations/NewConversationFragment$8;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-static {v0}, Lcom/helpshift/support/conversations/NewConversationFragment;->access$000(Lcom/helpshift/support/conversations/NewConversationFragment;)Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;

    move-result-object v0

    invoke-virtual {p1}, Lcom/helpshift/widget/BaseViewState;->isVisible()Z

    move-result p1

    invoke-virtual {v0, p1}, Lcom/helpshift/support/conversations/NewConversationFragmentRenderer;->updateProfileForm(Z)V

    return-void
.end method

###### Class com.helpshift.support.conversations.NewConversationFragment.AnonymousClass9 (com.helpshift.support.conversations.NewConversationFragment$9)
.class Lcom/helpshift/support/conversations/NewConversationFragment$9;
.super Lcom/helpshift/support/conversations/TextWatcherAdapter;
.source "NewConversationFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/NewConversationFragment;->initialize(Landroid/view/View;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/NewConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/NewConversationFragment;)V
    .registers 2

    .line 279
    iput-object p1, p0, Lcom/helpshift/support/conversations/NewConversationFragment$9;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-direct {p0}, Lcom/helpshift/support/conversations/TextWatcherAdapter;-><init>()V

    return-void
.end method


# virtual methods
.method public onTextChanged(Ljava/lang/CharSequence;III)V
    .registers 5

    .line 282
    iget-object p2, p0, Lcom/helpshift/support/conversations/NewConversationFragment$9;->this$0:Lcom/helpshift/support/conversations/NewConversationFragment;

    iget-object p2, p2, Lcom/helpshift/support/conversations/NewConversationFragment;->newConversationVM:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-interface {p1}, Ljava/lang/CharSequence;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {p2, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setDescription(Ljava/lang/String;)V

    return-void
.end method
