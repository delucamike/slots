###### Class com.helpshift.conversation.viewmodel.NewConversationVM (com.helpshift.conversation.viewmodel.NewConversationVM)
.class public Lcom/helpshift/conversation/viewmodel/NewConversationVM;
.super Ljava/lang/Object;
.source "NewConversationVM.java"

# interfaces
.implements Lcom/helpshift/conversation/domainmodel/ConversationController$StartNewConversationListener;
.implements Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_NewConvVM"


# instance fields
.field final attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

.field final conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

.field final descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

.field final domain:Lcom/helpshift/common/domain/Domain;

.field final emailViewState:Lcom/helpshift/widget/MutableTextViewState;

.field final imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

.field final nameViewState:Lcom/helpshift/widget/MutableTextViewState;

.field final platform:Lcom/helpshift/common/platform/Platform;

.field final profileFormViewState:Lcom/helpshift/widget/MutableBaseViewState;

.field final progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

.field rendererWeakRef:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;",
            ">;"
        }
    .end annotation
.end field

.field final sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

.field final startConversationButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

.field wasSearchPerformed:Z

.field final widgetGateway:Lcom/helpshift/widget/WidgetGateway;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/conversation/domainmodel/ConversationController;Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;)V
    .registers 7

    .line 59
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    .line 55
    iput-boolean v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->wasSearchPerformed:Z

    .line 60
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->platform:Lcom/helpshift/common/platform/Platform;

    .line 61
    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 62
    invoke-virtual {p2}, Lcom/helpshift/common/domain/Domain;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    .line 63
    iput-object p3, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    .line 66
    new-instance p1, Lcom/helpshift/widget/WidgetGateway;

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    invoke-direct {p1, v0, p3}, Lcom/helpshift/widget/WidgetGateway;-><init>(Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;Lcom/helpshift/conversation/domainmodel/ConversationController;)V

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    .line 67
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    invoke-virtual {p1}, Lcom/helpshift/widget/WidgetGateway;->makeDescriptionViewState()Lcom/helpshift/widget/MutableTextViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    .line 68
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    invoke-virtual {p1}, Lcom/helpshift/widget/WidgetGateway;->makeNameViewState()Lcom/helpshift/widget/MutableTextViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    .line 69
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    invoke-virtual {p1}, Lcom/helpshift/widget/WidgetGateway;->makeEmailViewState()Lcom/helpshift/widget/MutableTextViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    .line 70
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    invoke-virtual {p1}, Lcom/helpshift/widget/WidgetGateway;->makeImageAttachmentWidget()Lcom/helpshift/widget/MutableImageAttachmentViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    .line 71
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    invoke-virtual {p1}, Lcom/helpshift/widget/WidgetGateway;->makeProgressBarViewState()Lcom/helpshift/widget/MutableBaseViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    .line 72
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {p1, v0, v1}, Lcom/helpshift/widget/WidgetGateway;->makeProfileFormViewState(Lcom/helpshift/widget/TextViewState;Lcom/helpshift/widget/TextViewState;)Lcom/helpshift/widget/MutableBaseViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->profileFormViewState:Lcom/helpshift/widget/MutableBaseViewState;

    .line 73
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {p1, v0}, Lcom/helpshift/widget/WidgetGateway;->makeNewConversationAttachImageButtonViewState(Lcom/helpshift/widget/MutableImageAttachmentViewState;)Lcom/helpshift/widget/MutableBaseViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    .line 74
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    invoke-virtual {p1}, Lcom/helpshift/widget/WidgetGateway;->makeStartConversationButtonViewState()Lcom/helpshift/widget/MutableBaseViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->startConversationButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    .line 76
    invoke-virtual {p3, p0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->registerStartNewConversationListener(Lcom/helpshift/conversation/domainmodel/ConversationController$StartNewConversationListener;)V

    .line 77
    invoke-virtual {p2}, Lcom/helpshift/common/domain/Domain;->getAuthenticationFailureDM()Lcom/helpshift/account/AuthenticationFailureDM;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/helpshift/account/AuthenticationFailureDM;->registerListener(Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;)V

    .line 79
    new-instance p1, Ljava/lang/ref/WeakReference;

    invoke-direct {p1, p4}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)Z
    .registers 1

    .line 37
    invoke-direct {p0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->isFormValid()Z

    move-result p0

    return p0
.end method

.method private handleException(Ljava/lang/Exception;)V
    .registers 4

    .line 233
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/Exception;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method private isFormValid()Z
    .registers 3

    .line 248
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {p0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->validateDescription()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableTextViewState;->setError(Lcom/helpshift/widget/TextViewState$TextViewStatesError;)V

    .line 249
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {p0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->validateName()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableTextViewState;->setError(Lcom/helpshift/widget/TextViewState$TextViewStatesError;)V

    .line 250
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {p0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->validateEmail()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableTextViewState;->setError(Lcom/helpshift/widget/TextViewState$TextViewStatesError;)V

    .line 252
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getError()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object v0

    if-nez v0, :cond_35

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    .line 253
    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getError()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object v0

    if-nez v0, :cond_35

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    .line 254
    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getError()Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    move-result-object v0

    if-nez v0, :cond_35

    const/4 v0, 0x1

    goto :goto_36

    :cond_35
    const/4 v0, 0x0

    :goto_36
    return v0
.end method

.method private showSearchOrStartNewConversationInternal(Z)V
    .registers 4

    .line 140
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Z)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method


# virtual methods
.method public getAttachImageButtonViewState()Lcom/helpshift/widget/BaseViewState;
    .registers 2

    .line 418
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object v0
.end method

.method public getDescriptionViewState()Lcom/helpshift/widget/TextViewState;
    .registers 2

    .line 406
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    return-object v0
.end method

.method public getEmailViewState()Lcom/helpshift/widget/TextViewState;
    .registers 2

    .line 430
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    return-object v0
.end method

.method public getImageAttachmentViewState()Lcom/helpshift/widget/ImageAttachmentViewState;
    .registers 2

    .line 422
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    return-object v0
.end method

.method public getNameViewState()Lcom/helpshift/widget/TextViewState;
    .registers 2

    .line 426
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    return-object v0
.end method

.method public getProfileFormViewState()Lcom/helpshift/widget/BaseViewState;
    .registers 2

    .line 434
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->profileFormViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object v0
.end method

.method public getProgressBarViewState()Lcom/helpshift/widget/BaseViewState;
    .registers 2

    .line 410
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object v0
.end method

.method public getStartConversationButtonState()Lcom/helpshift/widget/BaseViewState;
    .registers 2

    .line 414
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->startConversationButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object v0
.end method

.method public handleImageAttachmentClearButtonClick()V
    .registers 3

    .line 319
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableBaseViewState;->isVisible()Z

    move-result v0

    if-eqz v0, :cond_9

    return-void

    .line 323
    :cond_9
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$9;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$9;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    const/4 v0, 0x0

    .line 332
    invoke-virtual {p0, v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setImageAttachment(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    return-void
.end method

.method public handleImageAttachmentClick()V
    .registers 3

    .line 353
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableBaseViewState;->isVisible()Z

    move-result v0

    if-eqz v0, :cond_9

    return-void

    .line 357
    :cond_9
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public onAuthenticationFailure()V
    .registers 3

    .line 395
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$14;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$14;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public onCreateConversationFailure(Ljava/lang/Exception;)V
    .registers 4

    .line 217
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 218
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->startConversationButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 219
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->setClickable(Z)V

    .line 220
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->getImagePath()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 221
    invoke-direct {p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->handleException(Ljava/lang/Exception;)V

    return-void
.end method

.method public onCreateConversationSuccess(J)V
    .registers 5

    .line 192
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 193
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->startConversationButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 194
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableTextViewState;->setText(Ljava/lang/String;)V

    .line 195
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->setImagePickerFile(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    .line 196
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->getImagePath()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 197
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;

    invoke-direct {v1, p0, p1, p2}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;J)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setConversationViewState(I)V
    .registers 4

    .line 385
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$13;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$13;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;I)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setDescription(Ljava/lang/String;)V
    .registers 4

    .line 83
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setEmail(Ljava/lang/String;)V
    .registers 4

    .line 108
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setImageAttachment(Lcom/helpshift/conversation/dto/ImagePickerFile;)V
    .registers 4

    .line 336
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setName(Ljava/lang/String;)V
    .registers 4

    .line 96
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setSearchQuery(Ljava/lang/String;)V
    .registers 4

    .line 304
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setShouldDropCustomMetadata(Z)V
    .registers 4

    .line 376
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$12;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$12;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Z)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setWasSearchPerformed(Z)V
    .registers 4

    .line 120
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Z)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method shouldShowSearchOnNewConversation()Z
    .registers 3

    .line 186
    iget-boolean v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->wasSearchPerformed:Z

    if-nez v0, :cond_10

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    const-string v1, "showSearchOnNewConversation"

    .line 187
    invoke-virtual {v0, v1}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getBoolean(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_10

    const/4 v0, 0x1

    goto :goto_11

    :cond_10
    const/4 v0, 0x0

    :goto_11
    return v0
.end method

.method public showSearchOrStartNewConversation()V
    .registers 2

    const/4 v0, 0x1

    .line 132
    invoke-direct {p0, v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->showSearchOrStartNewConversationInternal(Z)V

    return-void
.end method

.method public startNewConversation()V
    .registers 2

    const/4 v0, 0x0

    .line 136
    invoke-direct {p0, v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->showSearchOrStartNewConversationInternal(Z)V

    return-void
.end method

.method public unregisterRenderer(Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;)V
    .registers 3

    .line 225
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    if-eqz v0, :cond_14

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-ne v0, p1, :cond_14

    .line 226
    new-instance p1, Ljava/lang/ref/WeakReference;

    const/4 v0, 0x0

    invoke-direct {p1, v0}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    .line 228
    :cond_14
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getAuthenticationFailureDM()Lcom/helpshift/account/AuthenticationFailureDM;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/helpshift/account/AuthenticationFailureDM;->unregisterListener(Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;)V

    .line 229
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    invoke-virtual {p1, p0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->unregisterStartNewConversationListener(Lcom/helpshift/conversation/domainmodel/ConversationController$StartNewConversationListener;)V

    return-void
.end method

.method public validateDescription()Lcom/helpshift/widget/TextViewState$TextViewStatesError;
    .registers 3

    .line 258
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v0

    .line 259
    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v1

    if-nez v1, :cond_f

    .line 260
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->EMPTY:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0

    .line 262
    :cond_f
    sget-object v1, Lcom/helpshift/widget/TextViewState;->specialCharactersPattern:Ljava/util/regex/Pattern;

    invoke-virtual {v1, v0}, Ljava/util/regex/Pattern;->matcher(Ljava/lang/CharSequence;)Ljava/util/regex/Matcher;

    move-result-object v1

    invoke-virtual {v1}, Ljava/util/regex/Matcher;->matches()Z

    move-result v1

    if-eqz v1, :cond_1e

    .line 263
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->ONLY_SPECIAL_CHARACTERS:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0

    .line 265
    :cond_1e
    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v0

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    invoke-virtual {v1}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getMinimumConversationDescriptionLength()I

    move-result v1

    if-ge v0, v1, :cond_2d

    .line 266
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->LESS_THAN_MINIMUM_LENGTH:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0

    :cond_2d
    const/4 v0, 0x0

    return-object v0
.end method

.method public validateEmail()Lcom/helpshift/widget/TextViewState$TextViewStatesError;
    .registers 4

    .line 287
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v0

    .line 288
    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v1

    const/4 v2, 0x0

    if-nez v1, :cond_19

    .line 290
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->isRequired()Z

    move-result v0

    if-eqz v0, :cond_18

    .line 291
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->EMPTY:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0

    :cond_18
    return-object v2

    .line 297
    :cond_19
    invoke-static {v0}, Lcom/helpshift/util/HSPattern;->isValidEmail(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_22

    .line 298
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->INVALID_EMAIL:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0

    :cond_22
    return-object v2
.end method

.method public validateName()Lcom/helpshift/widget/TextViewState$TextViewStatesError;
    .registers 3

    .line 274
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v0

    .line 275
    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v1

    if-nez v1, :cond_f

    .line 276
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->EMPTY:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0

    .line 278
    :cond_f
    sget-object v1, Lcom/helpshift/widget/TextViewState;->specialCharactersPattern:Ljava/util/regex/Pattern;

    invoke-virtual {v1, v0}, Ljava/util/regex/Pattern;->matcher(Ljava/lang/CharSequence;)Ljava/util/regex/Matcher;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/regex/Matcher;->matches()Z

    move-result v0

    if-eqz v0, :cond_1e

    .line 279
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->ONLY_SPECIAL_CHARACTERS:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0

    :cond_1e
    const/4 v0, 0x0

    return-object v0
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass1 (com.helpshift.conversation.viewmodel.NewConversationVM$1)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setDescription(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$description:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V
    .registers 3

    .line 83
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->val$description:Ljava/lang/String;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 86
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v0

    .line 87
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->val$description:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_24

    .line 88
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->val$description:Ljava/lang/String;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableTextViewState;->setText(Ljava/lang/String;)V

    .line 89
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/WidgetGateway;->save(Lcom/helpshift/widget/MutableTextViewState;)V

    :cond_24
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass10 (com.helpshift.conversation.viewmodel.NewConversationVM$10)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setImageAttachment(Lcom/helpshift/conversation/dto/ImagePickerFile;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$imagePickerFile:Lcom/helpshift/conversation/dto/ImagePickerFile;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Lcom/helpshift/conversation/dto/ImagePickerFile;)V
    .registers 3

    .line 336
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->val$imagePickerFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 339
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->val$imagePickerFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->setImagePickerFile(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    .line 340
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->widgetGateway:Lcom/helpshift/widget/WidgetGateway;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/WidgetGateway;->save(Lcom/helpshift/widget/MutableImageAttachmentViewState;)V

    .line 341
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableBaseViewState;->isVisible()Z

    move-result v0

    if-eqz v0, :cond_27

    .line 342
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    goto :goto_3a

    .line 345
    :cond_27
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$10;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->getImagePath()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    :goto_3a
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass11 (com.helpshift.conversation.viewmodel.NewConversationVM$11)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->handleImageAttachmentClick()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)V
    .registers 2

    .line 357
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 360
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->getImagePickerFile()Lcom/helpshift/conversation/dto/ImagePickerFile;

    move-result-object v0

    if-eqz v0, :cond_1e

    .line 361
    iget-object v1, v0, Lcom/helpshift/conversation/dto/ImagePickerFile;->filePath:Ljava/lang/String;

    invoke-static {v1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_1e

    .line 362
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v2, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;

    invoke-direct {v2, p0, v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    invoke-virtual {v1, v2}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_1e
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass11.AnonymousClass1 (com.helpshift.conversation.viewmodel.NewConversationVM$11$1)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;->f()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;

.field final synthetic val$attachmentFile:Lcom/helpshift/conversation/dto/ImagePickerFile;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;Lcom/helpshift/conversation/dto/ImagePickerFile;)V
    .registers 3

    .line 362
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;->val$attachmentFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 365
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-eqz v0, :cond_1d

    .line 366
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$11$1;->val$attachmentFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-interface {v0, v1}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->showAttachmentPreviewScreenFromDraft(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    :cond_1d
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass12 (com.helpshift.conversation.viewmodel.NewConversationVM$12)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$12;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setShouldDropCustomMetadata(Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$dropMetadata:Z


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Z)V
    .registers 3

    .line 376
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$12;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-boolean p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$12;->val$dropMetadata:Z

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 379
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$12;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    iget-boolean v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$12;->val$dropMetadata:Z

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/domainmodel/ConversationController;->setShouldDropCustomMetadata(Z)V

    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass13 (com.helpshift.conversation.viewmodel.NewConversationVM$13)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$13;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setConversationViewState(I)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$conversationViewState:I


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;I)V
    .registers 3

    .line 385
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$13;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$13;->val$conversationViewState:I

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 388
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$13;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    iget v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$13;->val$conversationViewState:I

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/domainmodel/ConversationController;->setConversationViewState(I)V

    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass14 (com.helpshift.conversation.viewmodel.NewConversationVM$14)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$14;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->onAuthenticationFailure()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)V
    .registers 2

    .line 395
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$14;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 398
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$14;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-eqz v0, :cond_17

    .line 399
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$14;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;

    invoke-interface {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->onAuthenticationFailure()V

    :cond_17
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass2 (com.helpshift.conversation.viewmodel.NewConversationVM$2)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setName(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$name:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V
    .registers 3

    .line 96
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;->val$name:Ljava/lang/String;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 99
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v0

    .line 100
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;->val$name:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_19

    .line 101
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$2;->val$name:Ljava/lang/String;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableTextViewState;->setText(Ljava/lang/String;)V

    :cond_19
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass3 (com.helpshift.conversation.viewmodel.NewConversationVM$3)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setEmail(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$email:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V
    .registers 3

    .line 108
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;->val$email:Ljava/lang/String;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 111
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v0

    .line 112
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;->val$email:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_19

    .line 113
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$3;->val$email:Ljava/lang/String;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableTextViewState;->setText(Ljava/lang/String;)V

    :cond_19
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass4 (com.helpshift.conversation.viewmodel.NewConversationVM$4)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setWasSearchPerformed(Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$searchPerformed:Z


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Z)V
    .registers 3

    .line 120
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-boolean p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;->val$searchPerformed:Z

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 123
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-boolean v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;->val$searchPerformed:Z

    iput-boolean v1, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->wasSearchPerformed:Z

    .line 124
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->shouldShowSearchOnNewConversation()Z

    move-result v0

    if-eqz v0, :cond_15

    .line 125
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$4;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->triggerFAQSearchIndexing()V

    :cond_15
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass5 (com.helpshift.conversation.viewmodel.NewConversationVM$5)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->showSearchOrStartNewConversationInternal(Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$checkForShowingSearch:Z


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Z)V
    .registers 3

    .line 140
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-boolean p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->val$checkForShowingSearch:Z

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 6

    .line 143
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-static {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->access$000(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)Z

    move-result v0

    if-eqz v0, :cond_a5

    .line 144
    iget-boolean v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->val$checkForShowingSearch:Z

    if-eqz v0, :cond_42

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-virtual {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->shouldShowSearchOnNewConversation()Z

    move-result v0

    if-eqz v0, :cond_42

    .line 145
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v1}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getFAQSearchResults(Ljava/lang/String;)Ljava/util/ArrayList;

    move-result-object v0

    .line 146
    invoke-virtual {v0}, Ljava/util/ArrayList;->size()I

    move-result v1

    if-lez v1, :cond_42

    .line 147
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v1}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v1

    if-eqz v1, :cond_41

    .line 148
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v1}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;

    invoke-interface {v1, v0}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->showSearchResultFragment(Ljava/util/ArrayList;)V

    :cond_41
    return-void

    .line 154
    :cond_42
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getActiveConversationFromStorage()Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object v0

    if-eqz v0, :cond_59

    .line 156
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v2, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;

    invoke-direct {v2, p0, v0}, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;-><init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;Lcom/helpshift/conversation/activeconversation/model/Conversation;)V

    invoke-virtual {v1, v2}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    goto :goto_a5

    :cond_59
    const-string v0, "Helpshift_NewConvVM"

    const-string v1, "Creating new conversation"

    .line 170
    invoke-static {v0, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    .line 171
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 172
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->startConversationButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 173
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 174
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->setClickable(Z)V

    .line 175
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->conversationController:Lcom/helpshift/conversation/domainmodel/ConversationController;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v1}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v1

    iget-object v2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v2, v2, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->nameViewState:Lcom/helpshift/widget/MutableTextViewState;

    .line 176
    invoke-virtual {v2}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v2

    iget-object v3, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v3, v3, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->emailViewState:Lcom/helpshift/widget/MutableTextViewState;

    .line 177
    invoke-virtual {v3}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v3

    iget-object v4, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v4, v4, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    .line 178
    invoke-virtual {v4}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->getImagePickerFile()Lcom/helpshift/conversation/dto/ImagePickerFile;

    move-result-object v4

    .line 175
    invoke-virtual {v0, v1, v2, v3, v4}, Lcom/helpshift/conversation/domainmodel/ConversationController;->startNewConversation(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    :cond_a5
    :goto_a5
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass5.AnonymousClass1 (com.helpshift.conversation.viewmodel.NewConversationVM$5$1)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->f()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

.field final synthetic val$activeConversation:Lcom/helpshift/conversation/activeconversation/model/Conversation;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;Lcom/helpshift/conversation/activeconversation/model/Conversation;)V
    .registers 3

    .line 156
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->val$activeConversation:Lcom/helpshift/conversation/activeconversation/model/Conversation;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 159
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 160
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->startConversationButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 161
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->setClickable(Z)V

    .line 162
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->attachImageButtonViewState:Lcom/helpshift/widget/MutableBaseViewState;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v1}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->getImagePath()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 163
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-eqz v0, :cond_57

    .line 164
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->this$1:Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$5$1;->val$activeConversation:Lcom/helpshift/conversation/activeconversation/model/Conversation;

    iget-object v1, v1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->localId:Ljava/lang/Long;

    invoke-virtual {v1}, Ljava/lang/Long;->longValue()J

    move-result-wide v1

    invoke-interface {v0, v1, v2}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->gotoConversation(J)V

    :cond_57
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass6 (com.helpshift.conversation.viewmodel.NewConversationVM$6)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->onCreateConversationSuccess(J)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$conversationLocalId:J


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;J)V
    .registers 4

    .line 197
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-wide p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;->val$conversationLocalId:J

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 200
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-eqz v0, :cond_38

    .line 201
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;

    .line 202
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    const-string v2, "gotoConversationAfterContactUs"

    invoke-virtual {v1, v2}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getBoolean(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_32

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    const-string v2, "disableInAppConversation"

    .line 203
    invoke-virtual {v1, v2}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getBoolean(Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_32

    .line 204
    iget-wide v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$6;->val$conversationLocalId:J

    invoke-interface {v0, v1, v2}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->gotoConversation(J)V

    goto :goto_38

    .line 207
    :cond_32
    invoke-interface {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->showConversationStartedMessage()V

    .line 208
    invoke-interface {v0}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->exit()V

    :cond_38
    :goto_38
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass7 (com.helpshift.conversation.viewmodel.NewConversationVM$7)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->handleException(Ljava/lang/Exception;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$e:Ljava/lang/Exception;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/Exception;)V
    .registers 3

    .line 233
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;->val$e:Ljava/lang/Exception;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 236
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;->val$e:Ljava/lang/Exception;

    instance-of v0, v0, Lcom/helpshift/common/exception/RootAPIException;

    if-eqz v0, :cond_23

    .line 237
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;->val$e:Ljava/lang/Exception;

    check-cast v0, Lcom/helpshift/common/exception/RootAPIException;

    .line 238
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v1}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v1

    if-eqz v1, :cond_23

    .line 239
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$7;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->rendererWeakRef:Ljava/lang/ref/WeakReference;

    invoke-virtual {v1}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;

    .line 240
    iget-object v0, v0, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    invoke-interface {v1, v0}, Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;->showErrorView(Lcom/helpshift/common/exception/ExceptionType;)V

    :cond_23
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass8 (com.helpshift.conversation.viewmodel.NewConversationVM$8)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->setSearchQuery(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

.field final synthetic val$searchQuery:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;Ljava/lang/String;)V
    .registers 3

    .line 304
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;->val$searchQuery:Ljava/lang/String;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 5

    .line 307
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableTextViewState;->getText()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_3e

    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;->val$searchQuery:Ljava/lang/String;

    .line 308
    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_3e

    .line 309
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;->val$searchQuery:Ljava/lang/String;

    const/4 v2, 0x0

    const/4 v3, 0x1

    invoke-virtual {v1, v2, v3}, Ljava/lang/String;->substring(II)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v1}, Ljava/lang/String;->toUpperCase()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;->val$searchQuery:Ljava/lang/String;

    .line 310
    invoke-virtual {v1, v3}, Ljava/lang/String;->substring(I)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 311
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$8;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->descriptionViewState:Lcom/helpshift/widget/MutableTextViewState;

    invoke-virtual {v1, v0}, Lcom/helpshift/widget/MutableTextViewState;->setText(Ljava/lang/String;)V

    :cond_3e
    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.NewConversationVM.AnonymousClass9 (com.helpshift.conversation.viewmodel.NewConversationVM$9)
.class Lcom/helpshift/conversation/viewmodel/NewConversationVM$9;
.super Lcom/helpshift/common/domain/F;
.source "NewConversationVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/NewConversationVM;->handleImageAttachmentClearButtonClick()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/NewConversationVM;)V
    .registers 2

    .line 323
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$9;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 326
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$9;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v0, v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->imageAttachmentViewState:Lcom/helpshift/widget/MutableImageAttachmentViewState;

    invoke-virtual {v0}, Lcom/helpshift/widget/MutableImageAttachmentViewState;->getImagePickerFile()Lcom/helpshift/conversation/dto/ImagePickerFile;

    move-result-object v0

    if-eqz v0, :cond_19

    .line 327
    iget-object v1, v0, Lcom/helpshift/conversation/dto/ImagePickerFile;->filePath:Ljava/lang/String;

    if-eqz v1, :cond_19

    .line 328
    iget-object v1, p0, Lcom/helpshift/conversation/viewmodel/NewConversationVM$9;->this$0:Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, v1, Lcom/helpshift/conversation/viewmodel/NewConversationVM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v1}, Lcom/helpshift/common/domain/Domain;->getAttachmentFileManagerDM()Lcom/helpshift/common/domain/AttachmentFileManagerDM;

    move-result-object v1

    invoke-virtual {v1, v0}, Lcom/helpshift/common/domain/AttachmentFileManagerDM;->deleteAttachmentLocalCopy(Lcom/helpshift/conversation/dto/ImagePickerFile;)V

    :cond_19
    return-void
.end method
