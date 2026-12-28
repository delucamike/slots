###### Class com.helpshift.JavaCore (com.helpshift.JavaCore)
.class public Lcom/helpshift/JavaCore;
.super Ljava/lang/Object;
.source "JavaCore.java"

# interfaces
.implements Lcom/helpshift/CoreApi;


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_JavaCore"


# instance fields
.field final analyticsEventDM:Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

.field private domain:Lcom/helpshift/common/domain/Domain;

.field private isSDKSessionActive:Z

.field private final metaDataDM:Lcom/helpshift/meta/MetaDataDM;

.field private final parallelThreader:Lcom/helpshift/common/domain/Threader;

.field final platform:Lcom/helpshift/common/platform/Platform;

.field final sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

.field private userManagerDM:Lcom/helpshift/account/domainmodel/UserManagerDM;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/platform/Platform;)V
    .registers 3

    .line 64
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x0

    .line 62
    iput-boolean v0, p0, Lcom/helpshift/JavaCore;->isSDKSessionActive:Z

    .line 65
    iput-object p1, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    .line 66
    new-instance v0, Lcom/helpshift/common/domain/Domain;

    invoke-direct {v0, p1}, Lcom/helpshift/common/domain/Domain;-><init>(Lcom/helpshift/common/platform/Platform;)V

    iput-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    .line 67
    iget-object p1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/JavaCore;->userManagerDM:Lcom/helpshift/account/domainmodel/UserManagerDM;

    .line 68
    iget-object p1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getParallelThreader()Lcom/helpshift/common/domain/Threader;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/JavaCore;->parallelThreader:Lcom/helpshift/common/domain/Threader;

    .line 69
    iget-object p1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/JavaCore;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    .line 70
    iget-object p1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/JavaCore;->analyticsEventDM:Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    .line 71
    iget-object p1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getMetaDataDM()Lcom/helpshift/meta/MetaDataDM;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/JavaCore;->metaDataDM:Lcom/helpshift/meta/MetaDataDM;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/JavaCore;)Lcom/helpshift/account/domainmodel/UserManagerDM;
    .registers 1

    .line 52
    iget-object p0, p0, Lcom/helpshift/JavaCore;->userManagerDM:Lcom/helpshift/account/domainmodel/UserManagerDM;

    return-object p0
.end method

.method static synthetic access$100(Lcom/helpshift/JavaCore;)Lcom/helpshift/common/domain/Domain;
    .registers 1

    .line 52
    iget-object p0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    return-object p0
.end method

.method private runParallel(Lcom/helpshift/common/domain/F;)V
    .registers 3

    .line 408
    iget-object v0, p0, Lcom/helpshift/JavaCore;->parallelThreader:Lcom/helpshift/common/domain/Threader;

    invoke-interface {v0, p1}, Lcom/helpshift/common/domain/Threader;->thread(Lcom/helpshift/common/domain/F;)Lcom/helpshift/common/domain/F;

    move-result-object p1

    invoke-virtual {p1}, Lcom/helpshift/common/domain/F;->f()V

    return-void
.end method


# virtual methods
.method public declared-synchronized clearAnonymousUser()Z
    .registers 4

    monitor-enter p0

    .line 142
    :try_start_1
    new-instance v0, Lcom/helpshift/account/domainmodel/UserLoginManager;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v2, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v0, p0, v1, v2}, Lcom/helpshift/account/domainmodel/UserLoginManager;-><init>(Lcom/helpshift/CoreApi;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserLoginManager;->clearAnonymousUser()Z

    move-result v0
    :try_end_e
    .catchall {:try_start_1 .. :try_end_e} :catchall_10

    monitor-exit p0

    return v0

    :catchall_10
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public fetchServerConfig()V
    .registers 2

    .line 196
    new-instance v0, Lcom/helpshift/JavaCore$1;

    invoke-direct {v0, p0}, Lcom/helpshift/JavaCore$1;-><init>(Lcom/helpshift/JavaCore;)V

    invoke-direct {p0, v0}, Lcom/helpshift/JavaCore;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public getActiveConversation()Lcom/helpshift/conversation/activeconversation/model/Conversation;
    .registers 2

    .line 111
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    .line 112
    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getActiveConversationFromStorage()Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object v0

    return-object v0
.end method

.method public getActiveConversationOrPreIssue()Lcom/helpshift/conversation/activeconversation/model/Conversation;
    .registers 2

    .line 117
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getActiveConversationOrPreIssue()Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object v0

    return-object v0
.end method

.method public getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;
    .registers 2

    .line 248
    iget-object v0, p0, Lcom/helpshift/JavaCore;->analyticsEventDM:Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    return-object v0
.end method

.method public getAttachmentFileManagerDM()Lcom/helpshift/common/domain/AttachmentFileManagerDM;
    .registers 2

    .line 362
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getAttachmentFileManagerDM()Lcom/helpshift/common/domain/AttachmentFileManagerDM;

    move-result-object v0

    return-object v0
.end method

.method public getAutoRetryFailedEventDM()Lcom/helpshift/common/AutoRetryFailedEventDM;
    .registers 2

    .line 367
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getAutoRetryFailedEventDM()Lcom/helpshift/common/AutoRetryFailedEventDM;

    move-result-object v0

    return-object v0
.end method

.method public getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;
    .registers 2

    .line 342
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationInboxManagerDM()Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;->getActiveConversationInboxDM()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    return-object v0
.end method

.method getConversationInboxManagerDM()Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;
    .registers 2

    .line 399
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getConversationInboxManagerDM()Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;

    move-result-object v0

    return-object v0
.end method

.method public getConversationInboxPoller()Lcom/helpshift/conversation/ConversationInboxPoller;
    .registers 2

    .line 303
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getConversationInboxPoller()Lcom/helpshift/conversation/ConversationInboxPoller;

    move-result-object v0

    return-object v0
.end method

.method public getConversationInfoViewModel(Lcom/helpshift/conversation/activeconversation/ConversationInfoRenderer;)Lcom/helpshift/conversation/viewmodel/ConversationInfoVM;
    .registers 4

    .line 101
    new-instance v0, Lcom/helpshift/conversation/viewmodel/ConversationInfoVM;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-direct {v0, v1, p1}, Lcom/helpshift/conversation/viewmodel/ConversationInfoVM;-><init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/conversation/activeconversation/ConversationInfoRenderer;)V

    return-object v0
.end method

.method public getConversationalViewModel(ZLjava/lang/Long;Lcom/helpshift/conversation/activeconversation/ConversationalRenderer;Z)Lcom/helpshift/conversation/viewmodel/ConversationalVM;
    .registers 14

    .line 88
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    .line 89
    invoke-virtual {v0, p1, p2}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getViewableConversation(ZLjava/lang/Long;)Lcom/helpshift/conversation/activeconversation/ViewableConversation;

    move-result-object v5

    .line 90
    new-instance p2, Lcom/helpshift/conversation/viewmodel/ConversationalVM;

    iget-object v2, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    iget-object v3, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    .line 92
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v4

    move-object v1, p2

    move-object v6, p3

    move v7, p1

    move v8, p4

    invoke-direct/range {v1 .. v8}, Lcom/helpshift/conversation/viewmodel/ConversationalVM;-><init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/conversation/domainmodel/ConversationController;Lcom/helpshift/conversation/activeconversation/ViewableConversation;Lcom/helpshift/conversation/activeconversation/ConversationalRenderer;ZZ)V

    return-object p2
.end method

.method public getCryptoDM()Lcom/helpshift/crypto/CryptoDM;
    .registers 2

    .line 352
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getCryptoDM()Lcom/helpshift/crypto/CryptoDM;

    move-result-object v0

    return-object v0
.end method

.method public getCustomIssueFieldDM()Lcom/helpshift/cif/CustomIssueFieldDM;
    .registers 2

    .line 293
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getCustomIssueFieldDM()Lcom/helpshift/cif/CustomIssueFieldDM;

    move-result-object v0

    return-object v0
.end method

.method public getDelegate()Lcom/helpshift/delegate/UIThreadDelegateDecorator;
    .registers 2

    .line 264
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getDelegate()Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    move-result-object v0

    return-object v0
.end method

.method public getDomain()Lcom/helpshift/common/domain/Domain;
    .registers 2

    .line 76
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    return-object v0
.end method

.method public getErrorReportsDM()Lcom/helpshift/logger/ErrorReportsDM;
    .registers 2

    .line 404
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getErrorReportsDM()Lcom/helpshift/logger/ErrorReportsDM;

    move-result-object v0

    return-object v0
.end method

.method public getFaqDM()Lcom/helpshift/faq/FaqsDM;
    .registers 2

    .line 347
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getFaqsDM()Lcom/helpshift/faq/FaqsDM;

    move-result-object v0

    return-object v0
.end method

.method public getLocaleProviderDM()Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;
    .registers 2

    .line 357
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getLocaleProviderDM()Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;

    move-result-object v0

    return-object v0
.end method

.method public getMetaDataDM()Lcom/helpshift/meta/MetaDataDM;
    .registers 2

    .line 288
    iget-object v0, p0, Lcom/helpshift/JavaCore;->metaDataDM:Lcom/helpshift/meta/MetaDataDM;

    return-object v0
.end method

.method public getNewConversationViewModel(Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;)Lcom/helpshift/conversation/viewmodel/NewConversationVM;
    .registers 6

    .line 81
    new-instance v0, Lcom/helpshift/conversation/viewmodel/NewConversationVM;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    iget-object v2, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v3

    invoke-direct {v0, v1, v2, v3, p1}, Lcom/helpshift/conversation/viewmodel/NewConversationVM;-><init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/conversation/domainmodel/ConversationController;Lcom/helpshift/conversation/viewmodel/NewConversationRenderer;)V

    return-object v0
.end method

.method public getNotificationCountAsync(Lcom/helpshift/common/FetchDataFromThread;)V
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/common/FetchDataFromThread<",
            "Lcom/helpshift/util/ValuePair<",
            "Ljava/lang/Integer;",
            "Ljava/lang/Boolean;",
            ">;",
            "Ljava/lang/Object;",
            ">;)V"
        }
    .end annotation

    .line 319
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/JavaCore$4;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/JavaCore$4;-><init>(Lcom/helpshift/JavaCore;Lcom/helpshift/common/FetchDataFromThread;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public getNotificationCountSync()I
    .registers 2

    .line 313
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getNotificationCountSync()I

    move-result v0

    return v0
.end method

.method public getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;
    .registers 2

    .line 298
    iget-object v0, p0, Lcom/helpshift/JavaCore;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    return-object v0
.end method

.method public getScreenshotPreviewModel(Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;)Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;
    .registers 4

    .line 106
    new-instance v0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-direct {v0, v1, p1}, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;-><init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;)V

    return-object v0
.end method

.method public getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;
    .registers 2

    .line 283
    iget-object v0, p0, Lcom/helpshift/JavaCore;->userManagerDM:Lcom/helpshift/account/domainmodel/UserManagerDM;

    return-object v0
.end method

.method public getUserSetupVM(Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;)Lcom/helpshift/conversation/usersetup/UserSetupVM;
    .registers 6

    .line 122
    new-instance v0, Lcom/helpshift/conversation/usersetup/UserSetupVM;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    iget-object v2, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v3

    invoke-virtual {v3}, Lcom/helpshift/account/domainmodel/UserManagerDM;->getActiveUserSetupDM()Lcom/helpshift/account/domainmodel/UserSetupDM;

    move-result-object v3

    invoke-direct {v0, v1, v2, v3, p1}, Lcom/helpshift/conversation/usersetup/UserSetupVM;-><init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/account/domainmodel/UserSetupDM;Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;)V

    return-object v0
.end method

.method public handlePushNotification(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 5

    .line 308
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0, p1, p2, p3}, Lcom/helpshift/conversation/domainmodel/ConversationController;->handlePushNotification(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public isActiveConversationActionable()Z
    .registers 2

    .line 127
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->isActiveConversationActionable()Z

    move-result v0

    return v0
.end method

.method public isSDKSessionActive()Z
    .registers 2

    .line 132
    iget-boolean v0, p0, Lcom/helpshift/JavaCore;->isSDKSessionActive:Z

    return v0
.end method

.method public declared-synchronized login(Lcom/helpshift/HelpshiftUser;)Z
    .registers 5

    monitor-enter p0

    .line 146
    :try_start_1
    new-instance v0, Lcom/helpshift/account/domainmodel/UserLoginManager;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v2, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v0, p0, v1, v2}, Lcom/helpshift/account/domainmodel/UserLoginManager;-><init>(Lcom/helpshift/CoreApi;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V

    invoke-virtual {v0, p1}, Lcom/helpshift/account/domainmodel/UserLoginManager;->login(Lcom/helpshift/HelpshiftUser;)Z

    move-result p1
    :try_end_e
    .catchall {:try_start_1 .. :try_end_e} :catchall_10

    monitor-exit p0

    return p1

    :catchall_10
    move-exception p1

    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized logout()Z
    .registers 4

    monitor-enter p0

    .line 159
    :try_start_1
    new-instance v0, Lcom/helpshift/account/domainmodel/UserLoginManager;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v2, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v0, p0, v1, v2}, Lcom/helpshift/account/domainmodel/UserLoginManager;-><init>(Lcom/helpshift/CoreApi;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserLoginManager;->logout()Z

    move-result v0
    :try_end_e
    .catchall {:try_start_1 .. :try_end_e} :catchall_10

    monitor-exit p0

    return v0

    :catchall_10
    move-exception v0

    monitor-exit p0

    throw v0
.end method

.method public onSDKSessionEnded()V
    .registers 2

    const/4 v0, 0x0

    .line 190
    iput-boolean v0, p0, Lcom/helpshift/JavaCore;->isSDKSessionActive:Z

    .line 191
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getDelegate()Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->sessionEnded()V

    return-void
.end method

.method public onSDKSessionStarted()V
    .registers 2

    const/4 v0, 0x1

    .line 184
    iput-boolean v0, p0, Lcom/helpshift/JavaCore;->isSDKSessionActive:Z

    .line 185
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getDelegate()Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->sessionBegan()V

    return-void
.end method

.method public refreshPoller()V
    .registers 3

    .line 214
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationInboxPoller()Lcom/helpshift/conversation/ConversationInboxPoller;

    move-result-object v0

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/ConversationInboxPoller;->refreshPoller(Z)V

    return-void
.end method

.method public resetPreIssueConversations()V
    .registers 2

    .line 395
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getConversationInboxManagerDM()Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;->resetPreIssueConversations()V

    return-void
.end method

.method public resetUsersSyncStatusAndStartSetupForActiveUser()V
    .registers 2

    .line 413
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserManagerDM;->resetSyncStateForAllUsers()V

    .line 414
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserManagerDM;->getActiveUserSetupDM()Lcom/helpshift/account/domainmodel/UserSetupDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserSetupDM;->startSetup()V

    return-void
.end method

.method public sendAnalyticsEvent()V
    .registers 2

    .line 233
    new-instance v0, Lcom/helpshift/JavaCore$2;

    invoke-direct {v0, p0}, Lcom/helpshift/JavaCore$2;-><init>(Lcom/helpshift/JavaCore;)V

    invoke-direct {p0, v0}, Lcom/helpshift/JavaCore;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public sendAppStartEvent()V
    .registers 2

    .line 253
    new-instance v0, Lcom/helpshift/JavaCore$3;

    invoke-direct {v0, p0}, Lcom/helpshift/JavaCore$3;-><init>(Lcom/helpshift/JavaCore;)V

    invoke-direct {p0, v0}, Lcom/helpshift/JavaCore;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public sendFailedApiCalls()V
    .registers 2

    .line 271
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getFaqDM()Lcom/helpshift/faq/FaqsDM;

    .line 272
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v0

    .line 273
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    .line 276
    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserManagerDM;->getActiveUserSetupDM()Lcom/helpshift/account/domainmodel/UserSetupDM;

    .line 277
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    .line 278
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getAutoRetryFailedEventDM()Lcom/helpshift/common/AutoRetryFailedEventDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/common/AutoRetryFailedEventDM;->sendAllEvents()V

    return-void
.end method

.method public sendRequestIdsForSuccessfulApiCalls()V
    .registers 3

    .line 372
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/JavaCore$5;

    invoke-direct {v1, p0}, Lcom/helpshift/JavaCore$5;-><init>(Lcom/helpshift/JavaCore;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public setDelegateListener(Lcom/helpshift/delegate/RootDelegate;)V
    .registers 3

    .line 137
    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0, p1}, Lcom/helpshift/common/domain/Domain;->setDelegate(Lcom/helpshift/delegate/RootDelegate;)V

    return-void
.end method

.method public setNameAndEmail(Ljava/lang/String;Ljava/lang/String;)V
    .registers 4

    .line 153
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0, p1}, Lcom/helpshift/conversation/domainmodel/ConversationController;->saveName(Ljava/lang/String;)V

    .line 154
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object p1

    invoke-virtual {p1, p2}, Lcom/helpshift/conversation/domainmodel/ConversationController;->saveEmail(Ljava/lang/String;)V

    return-void
.end method

.method public setPushToken(Ljava/lang/String;)V
    .registers 3

    if-nez p1, :cond_3

    return-void

    .line 169
    :cond_3
    iget-object v0, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v0}, Lcom/helpshift/common/platform/Platform;->getDevice()Lcom/helpshift/common/platform/Device;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/common/platform/Device;->getPushToken()Ljava/lang/String;

    move-result-object v0

    .line 170
    invoke-virtual {p1, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_14

    return-void

    .line 174
    :cond_14
    iget-object v0, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v0}, Lcom/helpshift/common/platform/Platform;->getDevice()Lcom/helpshift/common/platform/Device;

    move-result-object v0

    invoke-interface {v0, p1}, Lcom/helpshift/common/platform/Device;->setPushToken(Ljava/lang/String;)V

    .line 177
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object p1

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserManagerDM;->resetPushTokenSyncStatusForUsers()V

    .line 179
    invoke-virtual {p0}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object p1

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserManagerDM;->sendPushToken()V

    return-void
.end method

.method public updateApiConfig(Lcom/helpshift/configuration/dto/RootApiConfig;)V
    .registers 4

    .line 224
    iget-object v0, p0, Lcom/helpshift/JavaCore;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    invoke-virtual {v0, p1}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->updateApiConfig(Lcom/helpshift/configuration/dto/RootApiConfig;)V

    .line 225
    iget-object v0, p1, Lcom/helpshift/configuration/dto/RootApiConfig;->enableFullPrivacy:Ljava/lang/Boolean;

    if-eqz v0, :cond_1d

    iget-object p1, p1, Lcom/helpshift/configuration/dto/RootApiConfig;->enableFullPrivacy:Ljava/lang/Boolean;

    invoke-virtual {p1}, Ljava/lang/Boolean;->booleanValue()Z

    move-result p1

    if-eqz p1, :cond_1d

    .line 227
    new-instance p1, Lcom/helpshift/account/domainmodel/UserLoginManager;

    iget-object v0, p0, Lcom/helpshift/JavaCore;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v1, p0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {p1, p0, v0, v1}, Lcom/helpshift/account/domainmodel/UserLoginManager;-><init>(Lcom/helpshift/CoreApi;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserLoginManager;->clearPersonallyIdentifiableInformation()V

    :cond_1d
    return-void
.end method

.method public updateInstallConfig(Lcom/helpshift/configuration/dto/RootInstallConfig;)V
    .registers 3

    .line 219
    iget-object v0, p0, Lcom/helpshift/JavaCore;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    invoke-virtual {v0, p1}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->updateInstallConfig(Lcom/helpshift/configuration/dto/RootInstallConfig;)V

    return-void
.end method

###### Class com.helpshift.JavaCore.AnonymousClass1 (com.helpshift.JavaCore$1)
.class Lcom/helpshift/JavaCore$1;
.super Lcom/helpshift/common/domain/F;
.source "JavaCore.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/JavaCore;->fetchServerConfig()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/JavaCore;


# direct methods
.method constructor <init>(Lcom/helpshift/JavaCore;)V
    .registers 2

    .line 196
    iput-object p1, p0, Lcom/helpshift/JavaCore$1;->this$0:Lcom/helpshift/JavaCore;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 6

    .line 199
    iget-object v0, p0, Lcom/helpshift/JavaCore$1;->this$0:Lcom/helpshift/JavaCore;

    invoke-static {v0}, Lcom/helpshift/JavaCore;->access$000(Lcom/helpshift/JavaCore;)Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserManagerDM;->getActiveUser()Lcom/helpshift/account/domainmodel/UserDM;

    move-result-object v0

    .line 200
    iget-object v1, p0, Lcom/helpshift/JavaCore$1;->this$0:Lcom/helpshift/JavaCore;

    iget-object v1, v1, Lcom/helpshift/JavaCore;->sdkConfigurationDM:Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    iget-object v2, p0, Lcom/helpshift/JavaCore$1;->this$0:Lcom/helpshift/JavaCore;

    invoke-static {v2}, Lcom/helpshift/JavaCore;->access$000(Lcom/helpshift/JavaCore;)Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v2

    invoke-virtual {v1, v2}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->fetchServerConfig(Lcom/helpshift/account/domainmodel/UserManagerDM;)Lcom/helpshift/configuration/response/RootServerConfig;

    move-result-object v1

    if-eqz v1, :cond_30

    .line 203
    new-instance v2, Lcom/helpshift/redaction/RedactionAgent;

    iget-object v3, p0, Lcom/helpshift/JavaCore$1;->this$0:Lcom/helpshift/JavaCore;

    iget-object v3, v3, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    iget-object v4, p0, Lcom/helpshift/JavaCore$1;->this$0:Lcom/helpshift/JavaCore;

    invoke-static {v4}, Lcom/helpshift/JavaCore;->access$100(Lcom/helpshift/JavaCore;)Lcom/helpshift/common/domain/Domain;

    move-result-object v4

    invoke-direct {v2, v3, v4}, Lcom/helpshift/redaction/RedactionAgent;-><init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;)V

    .line 204
    iget-object v3, v1, Lcom/helpshift/configuration/response/RootServerConfig;->profileCreatedAt:Ljava/lang/Long;

    iget-object v1, v1, Lcom/helpshift/configuration/response/RootServerConfig;->lastRedactionAt:Ljava/lang/Long;

    invoke-virtual {v2, v0, v3, v1}, Lcom/helpshift/redaction/RedactionAgent;->checkAndUpdateRedactionState(Lcom/helpshift/account/domainmodel/UserDM;Ljava/lang/Long;Ljava/lang/Long;)V

    :cond_30
    return-void
.end method

###### Class com.helpshift.JavaCore.AnonymousClass2 (com.helpshift.JavaCore$2)
.class Lcom/helpshift/JavaCore$2;
.super Lcom/helpshift/common/domain/F;
.source "JavaCore.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/JavaCore;->sendAnalyticsEvent()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/JavaCore;


# direct methods
.method constructor <init>(Lcom/helpshift/JavaCore;)V
    .registers 2

    .line 233
    iput-object p1, p0, Lcom/helpshift/JavaCore$2;->this$0:Lcom/helpshift/JavaCore;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 236
    iget-object v0, p0, Lcom/helpshift/JavaCore$2;->this$0:Lcom/helpshift/JavaCore;

    iget-object v0, v0, Lcom/helpshift/JavaCore;->analyticsEventDM:Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    if-eqz v0, :cond_17

    .line 240
    iget-object v0, p0, Lcom/helpshift/JavaCore$2;->this$0:Lcom/helpshift/JavaCore;

    iget-object v0, v0, Lcom/helpshift/JavaCore;->analyticsEventDM:Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    iget-object v1, p0, Lcom/helpshift/JavaCore$2;->this$0:Lcom/helpshift/JavaCore;

    invoke-virtual {v1}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserManagerDM;->getActiveUser()Lcom/helpshift/account/domainmodel/UserDM;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->sendEventsToServer(Lcom/helpshift/account/domainmodel/UserDM;)V

    :cond_17
    return-void
.end method

###### Class com.helpshift.JavaCore.AnonymousClass3 (com.helpshift.JavaCore$3)
.class Lcom/helpshift/JavaCore$3;
.super Lcom/helpshift/common/domain/F;
.source "JavaCore.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/JavaCore;->sendAppStartEvent()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/JavaCore;


# direct methods
.method constructor <init>(Lcom/helpshift/JavaCore;)V
    .registers 2

    .line 253
    iput-object p1, p0, Lcom/helpshift/JavaCore$3;->this$0:Lcom/helpshift/JavaCore;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 257
    iget-object v0, p0, Lcom/helpshift/JavaCore$3;->this$0:Lcom/helpshift/JavaCore;

    iget-object v0, v0, Lcom/helpshift/JavaCore;->analyticsEventDM:Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    iget-object v1, p0, Lcom/helpshift/JavaCore$3;->this$0:Lcom/helpshift/JavaCore;

    invoke-virtual {v1}, Lcom/helpshift/JavaCore;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserManagerDM;->getActiveUser()Lcom/helpshift/account/domainmodel/UserDM;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->sendAppStartEvent(Lcom/helpshift/account/domainmodel/UserDM;)V

    return-void
.end method

###### Class com.helpshift.JavaCore.AnonymousClass4 (com.helpshift.JavaCore$4)
.class Lcom/helpshift/JavaCore$4;
.super Lcom/helpshift/common/domain/F;
.source "JavaCore.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/JavaCore;->getNotificationCountAsync(Lcom/helpshift/common/FetchDataFromThread;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/JavaCore;

.field final synthetic val$callback:Lcom/helpshift/common/FetchDataFromThread;


# direct methods
.method constructor <init>(Lcom/helpshift/JavaCore;Lcom/helpshift/common/FetchDataFromThread;)V
    .registers 3

    .line 319
    iput-object p1, p0, Lcom/helpshift/JavaCore$4;->this$0:Lcom/helpshift/JavaCore;

    iput-object p2, p0, Lcom/helpshift/JavaCore$4;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 324
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/JavaCore$4;->this$0:Lcom/helpshift/JavaCore;

    invoke-virtual {v0}, Lcom/helpshift/JavaCore;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/conversation/domainmodel/ConversationController;->fetchConversationsAndGetNotificationCount()Lcom/helpshift/util/ValuePair;

    move-result-object v0
    :try_end_a
    .catchall {:try_start_0 .. :try_end_a} :catchall_26

    .line 327
    iget-object v1, p0, Lcom/helpshift/JavaCore$4;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    if-eqz v1, :cond_25

    if-eqz v0, :cond_20

    .line 328
    iget-object v1, v0, Lcom/helpshift/util/ValuePair;->first:Ljava/lang/Object;

    check-cast v1, Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    if-ltz v1, :cond_20

    .line 329
    iget-object v1, p0, Lcom/helpshift/JavaCore$4;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onDataFetched(Ljava/lang/Object;)V

    goto :goto_25

    .line 332
    :cond_20
    iget-object v1, p0, Lcom/helpshift/JavaCore$4;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onFailure(Ljava/lang/Object;)V

    :cond_25
    :goto_25
    return-void

    :catchall_26
    move-exception v0

    .line 327
    iget-object v1, p0, Lcom/helpshift/JavaCore$4;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    if-eqz v1, :cond_31

    .line 332
    iget-object v1, p0, Lcom/helpshift/JavaCore$4;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    const/4 v2, 0x0

    invoke-interface {v1, v2}, Lcom/helpshift/common/FetchDataFromThread;->onFailure(Ljava/lang/Object;)V

    .line 335
    :cond_31
    throw v0
.end method

###### Class com.helpshift.JavaCore.AnonymousClass5 (com.helpshift.JavaCore$5)
.class Lcom/helpshift/JavaCore$5;
.super Lcom/helpshift/common/domain/F;
.source "JavaCore.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/JavaCore;->sendRequestIdsForSuccessfulApiCalls()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/JavaCore;


# direct methods
.method constructor <init>(Lcom/helpshift/JavaCore;)V
    .registers 2

    .line 372
    iput-object p1, p0, Lcom/helpshift/JavaCore$5;->this$0:Lcom/helpshift/JavaCore;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 5

    const-string v0, "/clear-idempotent-cache/"

    .line 376
    new-instance v1, Lcom/helpshift/common/domain/network/POSTNetwork;

    iget-object v2, p0, Lcom/helpshift/JavaCore$5;->this$0:Lcom/helpshift/JavaCore;

    invoke-static {v2}, Lcom/helpshift/JavaCore;->access$100(Lcom/helpshift/JavaCore;)Lcom/helpshift/common/domain/Domain;

    move-result-object v2

    iget-object v3, p0, Lcom/helpshift/JavaCore$5;->this$0:Lcom/helpshift/JavaCore;

    iget-object v3, v3, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v1, v0, v2, v3}, Lcom/helpshift/common/domain/network/POSTNetwork;-><init>(Ljava/lang/String;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V

    .line 377
    new-instance v0, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;

    iget-object v2, p0, Lcom/helpshift/JavaCore$5;->this$0:Lcom/helpshift/JavaCore;

    iget-object v2, v2, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v0, v1, v2}, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;Lcom/helpshift/common/platform/Platform;)V

    .line 379
    iget-object v1, p0, Lcom/helpshift/JavaCore$5;->this$0:Lcom/helpshift/JavaCore;

    iget-object v1, v1, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v1}, Lcom/helpshift/common/platform/Platform;->getNetworkRequestDAO()Lcom/helpshift/common/platform/network/NetworkRequestDAO;

    move-result-object v1

    .line 380
    invoke-interface {v1}, Lcom/helpshift/common/platform/network/NetworkRequestDAO;->getAllSuccessfulRequestIds()Ljava/util/Set;

    move-result-object v1

    .line 381
    invoke-interface {v1}, Ljava/util/Set;->isEmpty()Z

    move-result v2

    if-nez v2, :cond_55

    .line 382
    iget-object v2, p0, Lcom/helpshift/JavaCore$5;->this$0:Lcom/helpshift/JavaCore;

    iget-object v2, v2, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v2

    invoke-interface {v2, v1}, Lcom/helpshift/common/platform/Jsonifier;->jsonify(Ljava/util/Collection;)Ljava/lang/String;

    move-result-object v1

    .line 384
    new-instance v2, Ljava/util/HashMap;

    invoke-direct {v2}, Ljava/util/HashMap;-><init>()V

    const-string v3, "request_ids"

    .line 385
    invoke-interface {v2, v3, v1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 386
    new-instance v1, Lcom/helpshift/common/platform/network/RequestData;

    invoke-direct {v1, v2}, Lcom/helpshift/common/platform/network/RequestData;-><init>(Ljava/util/Map;)V

    invoke-interface {v0, v1}, Lcom/helpshift/common/domain/network/Network;->makeRequest(Lcom/helpshift/common/platform/network/RequestData;)Lcom/helpshift/common/platform/network/Response;

    .line 387
    iget-object v0, p0, Lcom/helpshift/JavaCore$5;->this$0:Lcom/helpshift/JavaCore;

    iget-object v0, v0, Lcom/helpshift/JavaCore;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v0}, Lcom/helpshift/common/platform/Platform;->getNetworkRequestDAO()Lcom/helpshift/common/platform/network/NetworkRequestDAO;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/common/platform/network/NetworkRequestDAO;->clearSuccessfulRequestIds()V

    :cond_55
    return-void
.end method
