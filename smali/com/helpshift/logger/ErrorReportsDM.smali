###### Class com.helpshift.logger.ErrorReportsDM (com.helpshift.logger.ErrorReportsDM)
.class public Lcom/helpshift/logger/ErrorReportsDM;
.super Ljava/lang/Object;
.source "ErrorReportsDM.java"


# instance fields
.field domain:Lcom/helpshift/common/domain/Domain;

.field platform:Lcom/helpshift/common/platform/Platform;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;)V
    .registers 3

    .line 40
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 41
    iput-object p1, p0, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    .line 42
    iput-object p2, p0, Lcom/helpshift/logger/ErrorReportsDM;->domain:Lcom/helpshift/common/domain/Domain;

    return-void
.end method


# virtual methods
.method getAuthDataForErrorReports()Ljava/util/Map;
    .registers 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation

    .line 92
    :try_start_0
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    .line 93
    new-instance v1, Ljava/util/ArrayList;

    invoke-direct {v1}, Ljava/util/ArrayList;-><init>()V

    const-string v2, "platform-id=sdk"

    .line 94
    invoke-interface {v1, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 95
    invoke-static {}, Ljava/util/UUID;->randomUUID()Ljava/util/UUID;

    move-result-object v2

    invoke-virtual {v2}, Ljava/util/UUID;->toString()Ljava/lang/String;

    move-result-object v2

    .line 96
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "token="

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-interface {v1, v3}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    const-string v3, "token"

    .line 97
    invoke-interface {v0, v3, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v2, "sm"

    .line 99
    iget-object v3, p0, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v3}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v3

    invoke-static {}, Lcom/helpshift/common/domain/network/NetworkDataRequestUtil;->getSdkMeta()Ljava/util/Map;

    move-result-object v4

    invoke-interface {v3, v4}, Lcom/helpshift/common/platform/Jsonifier;->jsonify(Ljava/util/Map;)Ljava/lang/String;

    move-result-object v3

    invoke-interface {v0, v2, v3}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 100
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "sm="

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v3, p0, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v3}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v3

    invoke-static {}, Lcom/helpshift/common/domain/network/NetworkDataRequestUtil;->getSdkMeta()Ljava/util/Map;

    move-result-object v4

    invoke-interface {v3, v4}, Lcom/helpshift/common/platform/Jsonifier;->jsonify(Ljava/util/Map;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-interface {v1, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    const-string v2, "signature"

    .line 102
    iget-object v3, p0, Lcom/helpshift/logger/ErrorReportsDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v3}, Lcom/helpshift/common/domain/Domain;->getCryptoDM()Lcom/helpshift/crypto/CryptoDM;

    move-result-object v3

    const-string v4, "&"

    invoke-static {v4, v1}, Lcom/helpshift/common/StringUtils;->join(Ljava/lang/CharSequence;Ljava/lang/Iterable;)Ljava/lang/String;

    move-result-object v1

    const-string v4, "sdk"

    invoke-virtual {v3, v1, v4}, Lcom/helpshift/crypto/CryptoDM;->getSignature(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    invoke-interface {v0, v2, v1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_7c
    .catch Ljava/security/GeneralSecurityException; {:try_start_0 .. :try_end_7c} :catch_7d

    return-object v0

    :catch_7d
    move-exception v0

    const/4 v1, 0x0

    const-string v2, "SecurityException while creating signature"

    .line 105
    invoke-static {v0, v1, v2}, Lcom/helpshift/common/exception/RootAPIException;->wrap(Ljava/lang/Exception;Lcom/helpshift/common/exception/ExceptionType;Ljava/lang/String;)Lcom/helpshift/common/exception/RootAPIException;

    move-result-object v0

    throw v0
.end method

.method public sendErrorReport(Lcom/helpshift/common/FetchDataFromThread;Ljava/util/List;Lcom/helpshift/account/domainmodel/UserDM;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 24
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/common/FetchDataFromThread<",
            "Lcom/helpshift/common/platform/network/Response;",
            "Ljava/lang/Float;",
            ">;",
            "Ljava/util/List<",
            "Lcom/helpshift/logger/model/LogModel;",
            ">;",
            "Lcom/helpshift/account/domainmodel/UserDM;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    move-object v11, p0

    .line 49
    iget-object v12, v11, Lcom/helpshift/logger/ErrorReportsDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v13, Lcom/helpshift/logger/ErrorReportsDM$1;

    move-object v0, v13

    move-object v1, p0

    move-object/from16 v2, p2

    move-object/from16 v3, p4

    move-object/from16 v4, p7

    move-object/from16 v5, p3

    move-object/from16 v6, p8

    move-object/from16 v7, p9

    move-object/from16 v8, p5

    move-object/from16 v9, p6

    move-object v10, p1

    invoke-direct/range {v0 .. v10}, Lcom/helpshift/logger/ErrorReportsDM$1;-><init>(Lcom/helpshift/logger/ErrorReportsDM;Ljava/util/List;Ljava/lang/String;Ljava/lang/String;Lcom/helpshift/account/domainmodel/UserDM;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/helpshift/common/FetchDataFromThread;)V

    invoke-virtual {v12, v13}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

###### Class com.helpshift.logger.ErrorReportsDM.AnonymousClass1 (com.helpshift.logger.ErrorReportsDM$1)
.class Lcom/helpshift/logger/ErrorReportsDM$1;
.super Lcom/helpshift/common/domain/F;
.source "ErrorReportsDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/logger/ErrorReportsDM;->sendErrorReport(Lcom/helpshift/common/FetchDataFromThread;Ljava/util/List;Lcom/helpshift/account/domainmodel/UserDM;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/logger/ErrorReportsDM;

.field final synthetic val$apiVersion:Ljava/lang/String;

.field final synthetic val$buildModel:Ljava/lang/String;

.field final synthetic val$callback:Lcom/helpshift/common/FetchDataFromThread;

.field final synthetic val$campaignDeviceId:Ljava/lang/String;

.field final synthetic val$hsDomain:Ljava/lang/String;

.field final synthetic val$logs:Ljava/util/List;

.field final synthetic val$os:Ljava/lang/String;

.field final synthetic val$sdkVersion:Ljava/lang/String;

.field final synthetic val$userDM:Lcom/helpshift/account/domainmodel/UserDM;


# direct methods
.method constructor <init>(Lcom/helpshift/logger/ErrorReportsDM;Ljava/util/List;Ljava/lang/String;Ljava/lang/String;Lcom/helpshift/account/domainmodel/UserDM;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/helpshift/common/FetchDataFromThread;)V
    .registers 11

    .line 49
    iput-object p1, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iput-object p2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$logs:Ljava/util/List;

    iput-object p3, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$hsDomain:Ljava/lang/String;

    iput-object p4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$buildModel:Ljava/lang/String;

    iput-object p5, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$userDM:Lcom/helpshift/account/domainmodel/UserDM;

    iput-object p6, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$campaignDeviceId:Ljava/lang/String;

    iput-object p7, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$os:Ljava/lang/String;

    iput-object p8, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$apiVersion:Ljava/lang/String;

    iput-object p9, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$sdkVersion:Ljava/lang/String;

    iput-object p10, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 7

    .line 53
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v0, v0, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v0}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$logs:Ljava/util/List;

    invoke-interface {v0, v1}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyLogModelList(Ljava/util/List;)Ljava/lang/Object;

    move-result-object v0

    .line 54
    new-instance v1, Ljava/util/ArrayList;

    const/4 v2, 0x5

    invoke-direct {v1, v2}, Ljava/util/ArrayList;-><init>(I)V

    .line 55
    iget-object v2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v2, v2, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v2

    const-string v3, "domain"

    iget-object v4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$hsDomain:Ljava/lang/String;

    invoke-interface {v2, v3, v4}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyToObject(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 56
    iget-object v2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v2, v2, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v2

    const-string v3, "dm"

    iget-object v4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$buildModel:Ljava/lang/String;

    invoke-interface {v2, v3, v4}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyToObject(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 57
    iget-object v2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v2, v2, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v2

    const-string v3, "did"

    iget-object v4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$userDM:Lcom/helpshift/account/domainmodel/UserDM;

    invoke-virtual {v4}, Lcom/helpshift/account/domainmodel/UserDM;->getDeviceId()Ljava/lang/String;

    move-result-object v4

    invoke-interface {v2, v3, v4}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyToObject(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 58
    iget-object v2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$campaignDeviceId:Ljava/lang/String;

    invoke-static {v2}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_7c

    .line 59
    iget-object v2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v2, v2, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v2

    const-string v3, "cdid"

    iget-object v4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$campaignDeviceId:Ljava/lang/String;

    invoke-interface {v2, v3, v4}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyToObject(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 61
    :cond_7c
    iget-object v2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v2, v2, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v2

    const-string v3, "os"

    iget-object v4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$os:Ljava/lang/String;

    invoke-interface {v2, v3, v4}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyToObject(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-virtual {v2}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    .line 62
    iget-object v2, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v2, v2, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v2}, Lcom/helpshift/common/platform/Platform;->getJsonifier()Lcom/helpshift/common/platform/Jsonifier;

    move-result-object v2

    invoke-interface {v2, v1}, Lcom/helpshift/common/platform/Jsonifier;->jsonifyListToJsonArray(Ljava/util/List;)Ljava/lang/Object;

    move-result-object v1

    .line 63
    new-instance v2, Ljava/util/HashMap;

    invoke-direct {v2}, Ljava/util/HashMap;-><init>()V

    const-string v3, "id"

    .line 64
    invoke-static {}, Ljava/util/UUID;->randomUUID()Ljava/util/UUID;

    move-result-object v4

    invoke-virtual {v4}, Ljava/util/UUID;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v2, v3, v4}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v3, "v"

    .line 65
    iget-object v4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$apiVersion:Ljava/lang/String;

    invoke-virtual {v2, v3, v4}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 67
    iget-object v3, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v3, v3, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-static {v3}, Lcom/helpshift/common/util/HSDateFormatSpec;->getCurrentAdjustedTime(Lcom/helpshift/common/platform/Platform;)Ljava/util/Date;

    move-result-object v3

    const-string v4, "ctime"

    .line 69
    sget-object v5, Lcom/helpshift/util/HSFormat;->errorLogReportingTimeFormat:Lcom/helpshift/common/util/HSSimpleDateFormat;

    invoke-virtual {v5, v3}, Lcom/helpshift/common/util/HSSimpleDateFormat;->format(Ljava/util/Date;)Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v4, v3}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v3, "src"

    .line 70
    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    const-string v5, "sdk.android."

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v5, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$sdkVersion:Ljava/lang/String;

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v2, v3, v4}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v3, "logs"

    .line 71
    invoke-virtual {v0}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {v2, v3, v0}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v0, "md"

    .line 72
    invoke-virtual {v1}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v2, v0, v1}, Ljava/util/HashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 73
    new-instance v0, Lcom/helpshift/common/domain/network/CustomAuthDataPOSTNetwork;

    const-string v1, "/events/crash-log"

    iget-object v3, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v3, v3, Lcom/helpshift/logger/ErrorReportsDM;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v4, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v4, v4, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    iget-object v5, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    invoke-virtual {v5}, Lcom/helpshift/logger/ErrorReportsDM;->getAuthDataForErrorReports()Ljava/util/Map;

    move-result-object v5

    invoke-direct {v0, v1, v3, v4, v5}, Lcom/helpshift/common/domain/network/CustomAuthDataPOSTNetwork;-><init>(Ljava/lang/String;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;Ljava/util/Map;)V

    .line 74
    new-instance v1, Lcom/helpshift/common/domain/network/FailedAPICallNetworkDecorator;

    invoke-direct {v1, v0}, Lcom/helpshift/common/domain/network/FailedAPICallNetworkDecorator;-><init>(Lcom/helpshift/common/domain/network/Network;)V

    .line 75
    new-instance v0, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;

    iget-object v3, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v3, v3, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-direct {v0, v1, v3}, Lcom/helpshift/common/domain/network/TSCorrectedNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;Lcom/helpshift/common/platform/Platform;)V

    .line 76
    new-instance v1, Lcom/helpshift/common/domain/network/GuardOKNetwork;

    invoke-direct {v1, v0}, Lcom/helpshift/common/domain/network/GuardOKNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;)V

    .line 77
    new-instance v0, Lcom/helpshift/common/domain/network/ETagNetwork;

    iget-object v3, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v3, v3, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    const-string v4, "/faqs"

    invoke-direct {v0, v1, v3, v4}, Lcom/helpshift/common/domain/network/ETagNetwork;-><init>(Lcom/helpshift/common/domain/network/Network;Lcom/helpshift/common/platform/Platform;Ljava/lang/String;)V

    .line 79
    new-instance v1, Lcom/helpshift/common/platform/network/RequestData;

    invoke-direct {v1, v2}, Lcom/helpshift/common/platform/network/RequestData;-><init>(Ljava/util/Map;)V

    invoke-interface {v0, v1}, Lcom/helpshift/common/domain/network/Network;->makeRequest(Lcom/helpshift/common/platform/network/RequestData;)Lcom/helpshift/common/platform/network/Response;

    move-result-object v0

    .line 80
    iget-object v1, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onDataFetched(Ljava/lang/Object;)V
    :try_end_136
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_0 .. :try_end_136} :catch_137

    goto :goto_14c

    .line 83
    :catch_137
    iget-object v0, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->this$0:Lcom/helpshift/logger/ErrorReportsDM;

    iget-object v0, v0, Lcom/helpshift/logger/ErrorReportsDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v0}, Lcom/helpshift/common/platform/Platform;->getNetworkRequestDAO()Lcom/helpshift/common/platform/network/NetworkRequestDAO;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/common/platform/network/NetworkRequestDAO;->getServerTimeDelta()F

    move-result v0

    .line 84
    iget-object v1, p0, Lcom/helpshift/logger/ErrorReportsDM$1;->val$callback:Lcom/helpshift/common/FetchDataFromThread;

    invoke-static {v0}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v0

    invoke-interface {v1, v0}, Lcom/helpshift/common/FetchDataFromThread;->onFailure(Ljava/lang/Object;)V

    :goto_14c
    return-void
.end method
