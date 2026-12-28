###### Class com.helpshift.faq.FaqsDM (com.helpshift.faq.FaqsDM)
.class public Lcom/helpshift/faq/FaqsDM;
.super Ljava/lang/Object;
.source "FaqsDM.java"

# interfaces
.implements Lcom/helpshift/common/AutoRetriableDM;


# instance fields
.field final domain:Lcom/helpshift/common/domain/Domain;

.field final faqEventDAO:Lcom/helpshift/faq/dao/FaqEventDAO;

.field final platform:Lcom/helpshift/common/platform/Platform;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V
    .registers 3

    .line 43
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 44
    iput-object p1, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 45
    iput-object p2, p0, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    .line 46
    invoke-interface {p2}, Lcom/helpshift/common/platform/Platform;->getFaqEventDAO()Lcom/helpshift/faq/dao/FaqEventDAO;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/faq/FaqsDM;->faqEventDAO:Lcom/helpshift/faq/dao/FaqEventDAO;

    .line 47
    iget-object p1, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getAutoRetryFailedEventDM()Lcom/helpshift/common/AutoRetryFailedEventDM;

    move-result-object p1

    sget-object p2, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->FAQ:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {p1, p2, p0}, Lcom/helpshift/common/AutoRetryFailedEventDM;->register(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;Lcom/helpshift/common/AutoRetriableDM;)V

    return-void
.end method


# virtual methods
.method public fetchFaqs(Lcom/helpshift/common/FetchDataFromThread;)V
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/common/FetchDataFromThread<",
            "Lcom/helpshift/faq/FaqsResponse;",
            "Lcom/helpshift/common/exception/ExceptionType;",
            ">;)V"
        }
    .end annotation

    if-nez p1, :cond_3

    return-void

    .line 144
    :cond_3
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/faq/FaqsDM$3;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/faq/FaqsDM$3;-><init>(Lcom/helpshift/faq/FaqsDM;Lcom/helpshift/common/FetchDataFromThread;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public fetchQuestion(Lcom/helpshift/common/FetchDataFromThread;Ljava/lang/String;Ljava/lang/String;Z)V
    .registers 13
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/common/FetchDataFromThread<",
            "Lcom/helpshift/faq/FaqCore;",
            "Ljava/lang/Integer;",
            ">;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Z)V"
        }
    .end annotation

    .line 84
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v7, Lcom/helpshift/faq/FaqsDM$2;

    move-object v1, v7

    move-object v2, p0

    move-object v3, p3

    move v4, p4

    move-object v5, p2

    move-object v6, p1

    invoke-direct/range {v1 .. v6}, Lcom/helpshift/faq/FaqsDM$2;-><init>(Lcom/helpshift/faq/FaqsDM;Ljava/lang/String;ZLjava/lang/String;Lcom/helpshift/common/FetchDataFromThread;)V

    invoke-virtual {v0, v7}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method getFaqsNetwork(Ljava/lang/String;)Lcom/helpshift/common/domain/network/Network;
    .registers 5

    .line 248
    new-instance v0, Lcom/helpshift/common/domain/network/GETNetwork;

    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v0, p1, v1, v2}, Lcom/helpshift/common/domain/network/GETNetwork;-><init>(Ljava/lang/String;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V

    .line 249
    new-instance v1, Lcom/helpshift/common/domain/network/FailedAPICallNetworkDecorator;

    invoke-direct {v1, v0}, Lcom/helpshift/common/domain/network/FailedAPICallNetworkDecorator;-><init>(Lcom/helpshift/common/domain/network/Network;)V

    .line 250
    new-instance v0, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;

    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v0, v1, v2}, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;Lcom/helpshift/common/platform/Platform;)V

    .line 251
    new-instance v1, Lcom/helpshift/common/domain/network/ContentUnchangedNetwork;

    invoke-direct {v1, v0}, Lcom/helpshift/common/domain/network/ContentUnchangedNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;)V

    .line 252
    new-instance v0, Lcom/helpshift/common/domain/network/GuardOKNetwork;

    invoke-direct {v0, v1}, Lcom/helpshift/common/domain/network/GuardOKNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;)V

    .line 253
    new-instance v1, Lcom/helpshift/common/domain/network/ETagNetwork;

    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v1, v0, v2, p1}, Lcom/helpshift/common/domain/network/ETagNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;Lcom/helpshift/common/platform/Platform;Ljava/lang/String;)V

    return-object v1
.end method

.method public markHelpful(Ljava/lang/String;Z)V
    .registers 5

    .line 52
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/faq/FaqsDM$1;

    invoke-direct {v1, p0, p1, p2}, Lcom/helpshift/faq/FaqsDM$1;-><init>(Lcom/helpshift/faq/FaqsDM;Ljava/lang/String;Z)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    if-eqz p2, :cond_f

    .line 74
    sget-object p2, Lcom/helpshift/analytics/AnalyticsEventType;->MARKED_HELPFUL:Lcom/helpshift/analytics/AnalyticsEventType;

    goto :goto_11

    .line 77
    :cond_f
    sget-object p2, Lcom/helpshift/analytics/AnalyticsEventType;->MARKED_UNHELPFUL:Lcom/helpshift/analytics/AnalyticsEventType;

    .line 79
    :goto_11
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object v0

    invoke-virtual {v0, p2, p1}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->pushEvent(Lcom/helpshift/analytics/AnalyticsEventType;Ljava/lang/String;)V

    return-void
.end method

.method send(Ljava/lang/String;Z)V
    .registers 5

    if-eqz p2, :cond_19

    .line 219
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v0, "/faqs/"

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p1, "/helpful/"

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    goto :goto_2f

    .line 222
    :cond_19
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v0, "/faqs/"

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p1, "/unhelpful/"

    invoke-virtual {p2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    .line 224
    :goto_2f
    new-instance p2, Lcom/helpshift/common/domain/network/POSTNetwork;

    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {p2, p1, v0, v1}, Lcom/helpshift/common/domain/network/POSTNetwork;-><init>(Ljava/lang/String;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V

    .line 225
    new-instance p1, Lcom/helpshift/common/domain/network/FailedAPICallNetworkDecorator;

    invoke-direct {p1, p2}, Lcom/helpshift/common/domain/network/FailedAPICallNetworkDecorator;-><init>(Lcom/helpshift/common/domain/network/Network;)V

    .line 226
    new-instance p2, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;

    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {p2, p1, v0}, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;Lcom/helpshift/common/platform/Platform;)V

    .line 227
    new-instance p1, Lcom/helpshift/common/domain/network/GuardOKNetwork;

    invoke-direct {p1, p2}, Lcom/helpshift/common/domain/network/GuardOKNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;)V

    .line 229
    new-instance p2, Lcom/helpshift/common/platform/network/RequestData;

    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    invoke-direct {p2, v0}, Lcom/helpshift/common/platform/network/RequestData;-><init>(Ljava/util/Map;)V

    .line 230
    invoke-interface {p1, p2}, Lcom/helpshift/common/domain/network/Network;->makeRequest(Lcom/helpshift/common/platform/network/RequestData;)Lcom/helpshift/common/platform/network/Response;

    return-void
.end method

.method public sendFailedApiCalls(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)V
    .registers 7

    .line 192
    sget-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->FAQ:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    if-eq p1, v0, :cond_5

    return-void

    .line 195
    :cond_5
    iget-object p1, p0, Lcom/helpshift/faq/FaqsDM;->faqEventDAO:Lcom/helpshift/faq/dao/FaqEventDAO;

    invoke-interface {p1}, Lcom/helpshift/faq/dao/FaqEventDAO;->getUnSentFaqMarkHelpfulEvents()Ljava/util/Map;

    move-result-object p1

    if-eqz p1, :cond_42

    .line 197
    invoke-interface {p1}, Ljava/util/Map;->keySet()Ljava/util/Set;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_15
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_42

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    .line 198
    invoke-interface {p1, v1}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/Boolean;

    .line 200
    :try_start_27
    invoke-virtual {v2}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v2

    invoke-virtual {p0, v1, v2}, Lcom/helpshift/faq/FaqsDM;->send(Ljava/lang/String;Z)V

    .line 201
    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM;->faqEventDAO:Lcom/helpshift/faq/dao/FaqEventDAO;

    invoke-interface {v2, v1}, Lcom/helpshift/faq/dao/FaqEventDAO;->removeFaqMarkHelpfulEvent(Ljava/lang/String;)V
    :try_end_33
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_27 .. :try_end_33} :catch_34

    goto :goto_15

    :catch_34
    move-exception v2

    .line 204
    iget-object v3, v2, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    sget-object v4, Lcom/helpshift/common/exception/NetworkException;->NON_RETRIABLE:Lcom/helpshift/common/exception/NetworkException;

    if-ne v3, v4, :cond_41

    .line 205
    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM;->faqEventDAO:Lcom/helpshift/faq/dao/FaqEventDAO;

    invoke-interface {v2, v1}, Lcom/helpshift/faq/dao/FaqEventDAO;->removeFaqMarkHelpfulEvent(Ljava/lang/String;)V

    goto :goto_15

    .line 208
    :cond_41
    throw v2

    :cond_42
    return-void
.end method

.method setFaqsCustomHeaders(Lcom/helpshift/common/platform/network/RequestData;Ljava/lang/String;)V
    .registers 9

    .line 234
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    .line 236
    invoke-static {p2}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_26

    .line 237
    iget-object p2, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p2}, Lcom/helpshift/common/domain/Domain;->getLocaleProviderDM()Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;

    move-result-object p2

    invoke-virtual {p2}, Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;->getSDKLanguage()Ljava/lang/String;

    move-result-object p2

    .line 238
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v1}, Lcom/helpshift/common/domain/Domain;->getLocaleProviderDM()Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;->getDefaultLanguage()Ljava/lang/String;

    move-result-object v1

    .line 240
    invoke-static {p2}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v2

    if-eqz v2, :cond_26

    move-object p2, v1

    :cond_26
    const-string v1, "Accept-Language"

    .line 243
    sget-object v2, Ljava/util/Locale;->ENGLISH:Ljava/util/Locale;

    const-string v3, "%s;q=1.0"

    const/4 v4, 0x1

    new-array v4, v4, [Ljava/lang/Object;

    const/4 v5, 0x0

    aput-object p2, v4, v5

    invoke-static {v2, v3, v4}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p2

    invoke-interface {v0, v1, p2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 244
    invoke-virtual {p1, v0}, Lcom/helpshift/common/platform/network/RequestData;->setCustomHeaders(Ljava/util/Map;)V

    return-void
.end method

###### Class com.helpshift.faq.FaqsDM.AnonymousClass1 (com.helpshift.faq.FaqsDM$1)
.class Lcom/helpshift/faq/FaqsDM$1;
.super Lcom/helpshift/common/domain/F;
.source "FaqsDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/faq/FaqsDM;->markHelpful(Ljava/lang/String;Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/faq/FaqsDM;

.field final synthetic val$faqId:Ljava/lang/String;

.field final synthetic val$isHelpful:Z


# direct methods
.method constructor <init>(Lcom/helpshift/faq/FaqsDM;Ljava/lang/String;Z)V
    .registers 4

    .line 52
    iput-object p1, p0, Lcom/helpshift/faq/FaqsDM$1;->this$0:Lcom/helpshift/faq/FaqsDM;

    iput-object p2, p0, Lcom/helpshift/faq/FaqsDM$1;->val$faqId:Ljava/lang/String;

    iput-boolean p3, p0, Lcom/helpshift/faq/FaqsDM$1;->val$isHelpful:Z

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 5

    .line 56
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM$1;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$1;->val$faqId:Ljava/lang/String;

    iget-boolean v2, p0, Lcom/helpshift/faq/FaqsDM$1;->val$isHelpful:Z

    invoke-virtual {v0, v1, v2}, Lcom/helpshift/faq/FaqsDM;->send(Ljava/lang/String;Z)V
    :try_end_9
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_0 .. :try_end_9} :catch_a

    goto :goto_11

    :catch_a
    move-exception v0

    .line 59
    iget-object v1, v0, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    sget-object v2, Lcom/helpshift/common/exception/NetworkException;->NON_RETRIABLE:Lcom/helpshift/common/exception/NetworkException;

    if-ne v1, v2, :cond_12

    :goto_11
    return-void

    .line 61
    :cond_12
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$1;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v1, v1, Lcom/helpshift/faq/FaqsDM;->faqEventDAO:Lcom/helpshift/faq/dao/FaqEventDAO;

    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM$1;->val$faqId:Ljava/lang/String;

    iget-boolean v3, p0, Lcom/helpshift/faq/FaqsDM$1;->val$isHelpful:Z

    invoke-interface {v1, v2, v3}, Lcom/helpshift/faq/dao/FaqEventDAO;->insertFaqMarkHelpfulEvent(Ljava/lang/String;Z)V

    .line 64
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$1;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v1, v1, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v1}, Lcom/helpshift/common/domain/Domain;->getAutoRetryFailedEventDM()Lcom/helpshift/common/AutoRetryFailedEventDM;

    move-result-object v1

    sget-object v2, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->FAQ:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v0}, Lcom/helpshift/common/exception/RootAPIException;->getServerStatusCode()I

    move-result v3

    invoke-virtual {v1, v2, v3}, Lcom/helpshift/common/AutoRetryFailedEventDM;->scheduleRetryTaskForEventType(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;I)V

    .line 65
    throw v0
.end method

###### Class com.helpshift.faq.FaqsDM.AnonymousClass2 (com.helpshift.faq.FaqsDM$2)
.class Lcom/helpshift/faq/FaqsDM$2;
.super Lcom/helpshift/common/domain/F;
.source "FaqsDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/faq/FaqsDM;->fetchQuestion(Lcom/helpshift/common/FetchDataFromThread;Ljava/lang/String;Ljava/lang/String;Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/faq/FaqsDM;

.field final synthetic val$callback:Lcom/helpshift/common/FetchDataFromThread;

.field final synthetic val$faqLanguage:Ljava/lang/String;

.field final synthetic val$isAdminSuggested:Z

.field final synthetic val$publishId:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/faq/FaqsDM;Ljava/lang/String;ZLjava/lang/String;Lcom/helpshift/common/FetchDataFromThread;)V
    .registers 6

    .line 84
    iput-object p1, p0, Lcom/helpshift/faq/FaqsDM$2;->this$0:Lcom/helpshift/faq/FaqsDM;

    iput-object p2, p0, Lcom/helpshift/faq/FaqsDM$2;->val$faqLanguage:Ljava/lang/String;

    iput-boolean p3, p0, Lcom/helpshift/faq/FaqsDM$2;->val$isAdminSuggested:Z

    iput-object p4, p0, Lcom/helpshift/faq/FaqsDM$2;->val$publishId:Ljava/lang/String;

    iput-object p5, p0, Lcom/helpshift/faq/FaqsDM$2;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 5

    .line 88
    :try_start_0
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    .line 91
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$2;->val$faqLanguage:Ljava/lang/String;

    .line 92
    iget-boolean v2, p0, Lcom/helpshift/faq/FaqsDM$2;->val$isAdminSuggested:Z

    if-eqz v2, :cond_d

    const/4 v2, 0x1

    goto :goto_1b

    .line 96
    :cond_d
    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM$2;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v2, v2, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v2}, Lcom/helpshift/common/domain/Domain;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object v2

    const-string v3, "defaultFallbackLanguageEnable"

    invoke-virtual {v2, v3}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getBoolean(Ljava/lang/String;)Z

    move-result v2

    :goto_1b
    const-string v3, "edfl"

    .line 98
    invoke-static {v2}, Ljava/lang/String;->valueOf(Z)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v3, v2}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 99
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "/faqs/"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v3, p0, Lcom/helpshift/faq/FaqsDM$2;->val$publishId:Ljava/lang/String;

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, "/"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    .line 101
    new-instance v3, Lcom/helpshift/common/platform/network/RequestData;

    invoke-direct {v3, v0}, Lcom/helpshift/common/platform/network/RequestData;-><init>(Ljava/util/Map;)V

    .line 102
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM$2;->this$0:Lcom/helpshift/faq/FaqsDM;

    invoke-virtual {v0, v3, v1}, Lcom/helpshift/faq/FaqsDM;->setFaqsCustomHeaders(Lcom/helpshift/common/platform/network/RequestData;Ljava/lang/String;)V

    .line 104
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM$2;->this$0:Lcom/helpshift/faq/FaqsDM;

    invoke-virtual {v0, v2}, Lcom/helpshift/faq/FaqsDM;->getFaqsNetwork(Ljava/lang/String;)Lcom/helpshift/common/domain/network/Network;

    move-result-object v0

    .line 106
    invoke-interface {v0, v3}, Lcom/helpshift/common/domain/network/Network;->makeRequest(Lcom/helpshift/common/platform/network/RequestData;)Lcom/helpshift/common/platform/network/Response;

    move-result-object v0

    .line 107
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$2;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v1, v1, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v1}, Lcom/helpshift/common/platform/Platform;->getResponseParser()Lcom/helpshift/common/platform/network/ResponseParser;

    move-result-object v1

    iget-object v0, v0, Lcom/helpshift/common/platform/network/Response;->responseString:Ljava/lang/String;

    invoke-interface {v1, v0}, Lcom/helpshift/common/platform/network/ResponseParser;->parseSingleFAQ(Ljava/lang/String;)Lcom/helpshift/faq/FaqCore;

    move-result-object v0

    .line 108
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$2;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onDataFetched(Ljava/lang/Object;)V
    :try_end_63
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_0 .. :try_end_63} :catch_64

    goto :goto_c0

    :catch_64
    move-exception v0

    .line 112
    iget-object v1, v0, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    sget-object v2, Lcom/helpshift/common/exception/NetworkException;->CONTENT_UNCHANGED:Lcom/helpshift/common/exception/NetworkException;

    if-eq v1, v2, :cond_c0

    .line 113
    invoke-virtual {v0}, Lcom/helpshift/common/exception/RootAPIException;->getServerStatusCode()I

    move-result v0

    .line 114
    sget-object v1, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->FORBIDDEN_ACCESS:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    if-eq v0, v1, :cond_7f

    sget-object v1, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->CONTENT_NOT_FOUND:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    if-ne v0, v1, :cond_b7

    .line 126
    :cond_7f
    iget-boolean v1, p0, Lcom/helpshift/faq/FaqsDM$2;->val$isAdminSuggested:Z

    if-eqz v1, :cond_92

    .line 127
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$2;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v1, v1, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v1}, Lcom/helpshift/common/platform/Platform;->getFAQSuggestionsDAO()Lcom/helpshift/conversation/dao/FAQSuggestionsDAO;

    move-result-object v1

    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM$2;->val$publishId:Ljava/lang/String;

    iget-object v3, p0, Lcom/helpshift/faq/FaqsDM$2;->val$faqLanguage:Ljava/lang/String;

    invoke-interface {v1, v2, v3}, Lcom/helpshift/conversation/dao/FAQSuggestionsDAO;->removeFAQ(Ljava/lang/String;Ljava/lang/String;)V

    .line 129
    :cond_92
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "/faqs/"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM$2;->val$publishId:Ljava/lang/String;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "/"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 130
    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM$2;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v2, v2, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getNetworkRequestDAO()Lcom/helpshift/common/platform/network/NetworkRequestDAO;

    move-result-object v2

    const-string v3, ""

    invoke-interface {v2, v1, v3}, Lcom/helpshift/common/platform/network/NetworkRequestDAO;->storeETag(Ljava/lang/String;Ljava/lang/String;)V

    .line 132
    :cond_b7
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$2;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onFailure(Ljava/lang/Object;)V

    :cond_c0
    :goto_c0
    return-void
.end method

###### Class com.helpshift.faq.FaqsDM.AnonymousClass3 (com.helpshift.faq.FaqsDM$3)
.class Lcom/helpshift/faq/FaqsDM$3;
.super Lcom/helpshift/common/domain/F;
.source "FaqsDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/faq/FaqsDM;->fetchFaqs(Lcom/helpshift/common/FetchDataFromThread;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/faq/FaqsDM;

.field final synthetic val$callback:Lcom/helpshift/common/FetchDataFromThread;


# direct methods
.method constructor <init>(Lcom/helpshift/faq/FaqsDM;Lcom/helpshift/common/FetchDataFromThread;)V
    .registers 3

    .line 144
    iput-object p1, p0, Lcom/helpshift/faq/FaqsDM$3;->this$0:Lcom/helpshift/faq/FaqsDM;

    iput-object p2, p0, Lcom/helpshift/faq/FaqsDM$3;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 11

    .line 148
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/faq/FaqsDM$3;->this$0:Lcom/helpshift/faq/FaqsDM;

    const-string v1, "/faqs/"

    invoke-virtual {v0, v1}, Lcom/helpshift/faq/FaqsDM;->getFaqsNetwork(Ljava/lang/String;)Lcom/helpshift/common/domain/network/Network;

    move-result-object v0

    .line 150
    new-instance v1, Ljava/util/HashMap;

    invoke-direct {v1}, Ljava/util/HashMap;-><init>()V

    .line 152
    iget-object v2, p0, Lcom/helpshift/faq/FaqsDM$3;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v2, v2, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v2}, Lcom/helpshift/common/domain/Domain;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object v2

    const-string v3, "defaultFallbackLanguageEnable"

    invoke-virtual {v2, v3}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getBoolean(Ljava/lang/String;)Z

    move-result v2

    const-string v3, "edfl"

    .line 153
    invoke-static {v2}, Ljava/lang/String;->valueOf(Z)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v3, v2}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 155
    new-instance v2, Lcom/helpshift/common/platform/network/RequestData;

    invoke-direct {v2, v1}, Lcom/helpshift/common/platform/network/RequestData;-><init>(Ljava/util/Map;)V

    .line 157
    new-instance v1, Ljava/util/HashMap;

    invoke-direct {v1}, Ljava/util/HashMap;-><init>()V

    .line 159
    iget-object v3, p0, Lcom/helpshift/faq/FaqsDM$3;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v3, v3, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v3}, Lcom/helpshift/common/domain/Domain;->getLocaleProviderDM()Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;

    move-result-object v3

    invoke-virtual {v3}, Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;->getSDKLanguage()Ljava/lang/String;

    move-result-object v3

    .line 160
    iget-object v4, p0, Lcom/helpshift/faq/FaqsDM$3;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v4, v4, Lcom/helpshift/faq/FaqsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v4}, Lcom/helpshift/common/domain/Domain;->getLocaleProviderDM()Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;

    move-result-object v4

    invoke-virtual {v4}, Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;->getDefaultLanguage()Ljava/lang/String;

    move-result-object v4

    .line 162
    invoke-static {v3}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v5

    if-eqz v5, :cond_4d

    move-object v3, v4

    :cond_4d
    const-string v4, "Accept-Language"

    .line 163
    sget-object v5, Ljava/util/Locale;->ENGLISH:Ljava/util/Locale;

    const-string v6, "%s;q=1.0"

    const/4 v7, 0x1

    new-array v8, v7, [Ljava/lang/Object;

    const/4 v9, 0x0

    aput-object v3, v8, v9

    invoke-static {v5, v6, v8}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    invoke-interface {v1, v4, v3}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 164
    invoke-virtual {v2, v1}, Lcom/helpshift/common/platform/network/RequestData;->setCustomHeaders(Ljava/util/Map;)V

    .line 165
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$3;->this$0:Lcom/helpshift/faq/FaqsDM;

    const/4 v3, 0x0

    invoke-virtual {v1, v2, v3}, Lcom/helpshift/faq/FaqsDM;->setFaqsCustomHeaders(Lcom/helpshift/common/platform/network/RequestData;Ljava/lang/String;)V

    .line 167
    invoke-interface {v0, v2}, Lcom/helpshift/common/domain/network/Network;->makeRequest(Lcom/helpshift/common/platform/network/RequestData;)Lcom/helpshift/common/platform/network/Response;

    move-result-object v0

    .line 169
    iget-object v0, v0, Lcom/helpshift/common/platform/network/Response;->responseString:Ljava/lang/String;

    if-eqz v0, :cond_7e

    .line 173
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$3;->this$0:Lcom/helpshift/faq/FaqsDM;

    iget-object v1, v1, Lcom/helpshift/faq/FaqsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v1}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v1

    invoke-interface {v1, v0}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyToArray(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    goto :goto_7f

    :cond_7e
    const/4 v7, 0x2

    .line 179
    :goto_7f
    new-instance v0, Lcom/helpshift/faq/FaqsResponse;

    invoke-direct {v0, v3, v7}, Lcom/helpshift/faq/FaqsResponse;-><init>(Ljava/lang/Object;I)V

    .line 180
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$3;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onDataFetched(Ljava/lang/Object;)V
    :try_end_89
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_0 .. :try_end_89} :catch_8a

    goto :goto_92

    :catch_8a
    move-exception v0

    .line 183
    iget-object v1, p0, Lcom/helpshift/faq/FaqsDM$3;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    iget-object v0, v0, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onFailure(Ljava/lang/Object;)V

    :goto_92
    return-void
.end method
