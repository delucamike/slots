###### Class com.helpshift.network.BasicNetwork (com.helpshift.network.BasicNetwork)
.class public Lcom/helpshift/network/BasicNetwork;
.super Ljava/lang/Object;
.source "BasicNetwork.java"

# interfaces
.implements Lcom/helpshift/network/Network;


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_BasicNetwork"


# instance fields
.field protected final httpStack:Lcom/helpshift/network/HttpStack;


# direct methods
.method public constructor <init>(Lcom/helpshift/network/HttpStack;)V
    .registers 2

    .line 52
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 53
    iput-object p1, p0, Lcom/helpshift/network/BasicNetwork;->httpStack:Lcom/helpshift/network/HttpStack;

    return-void
.end method

.method protected static convertHeaders([Lcom/helpshift/network/Header;)Ljava/util/Map;
    .registers 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "([",
            "Lcom/helpshift/network/Header;",
            ")",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation

    .line 57
    new-instance v0, Ljava/util/TreeMap;

    sget-object v1, Ljava/lang/String;->CASE_INSENSITIVE_ORDER:Ljava/util/Comparator;

    invoke-direct {v0, v1}, Ljava/util/TreeMap;-><init>(Ljava/util/Comparator;)V

    .line 58
    array-length v1, p0

    const/4 v2, 0x0

    :goto_9
    if-ge v2, v1, :cond_17

    aget-object v3, p0, v2

    .line 59
    iget-object v4, v3, Lcom/helpshift/network/Header;->name:Ljava/lang/String;

    iget-object v3, v3, Lcom/helpshift/network/Header;->value:Ljava/lang/String;

    invoke-interface {v0, v4, v3}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    add-int/lit8 v2, v2, 0x1

    goto :goto_9

    :cond_17
    return-object v0
.end method


# virtual methods
.method protected entityToBytes(Lcom/helpshift/network/HttpEntity;)[B
    .registers 7
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;,
            Lcom/helpshift/network/errors/NetworkError;
        }
    .end annotation

    .line 154
    new-instance v0, Ljava/io/ByteArrayOutputStream;

    invoke-direct {v0}, Ljava/io/ByteArrayOutputStream;-><init>()V

    .line 157
    :try_start_5
    iget-object v1, p1, Lcom/helpshift/network/HttpEntity;->content:Ljava/io/InputStream;

    if-eqz v1, :cond_2d

    const/16 v2, 0x2000

    .line 161
    new-array v2, v2, [B

    .line 163
    :goto_d
    invoke-virtual {v1, v2}, Ljava/io/InputStream;->read([B)I

    move-result v3

    const/4 v4, -0x1

    if-eq v3, v4, :cond_19

    const/4 v4, 0x0

    .line 164
    invoke-virtual {v0, v2, v4, v3}, Ljava/io/ByteArrayOutputStream;->write([BII)V

    goto :goto_d

    .line 166
    :cond_19
    invoke-virtual {v0}, Ljava/io/ByteArrayOutputStream;->toByteArray()[B

    move-result-object v1
    :try_end_1d
    .catchall {:try_start_5 .. :try_end_1d} :catchall_35

    .line 171
    :try_start_1d
    invoke-virtual {p1}, Lcom/helpshift/network/HttpEntity;->consumeContent()V
    :try_end_20
    .catch Ljava/io/IOException; {:try_start_1d .. :try_end_20} :catch_21

    goto :goto_29

    :catch_21
    move-exception p1

    const-string v2, "Helpshift_BasicNetwork"

    const-string v3, "Error occurred when calling consumingContent"

    .line 176
    invoke-static {v2, v3, p1}, Lcom/helpshift/util/HSLogger;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 178
    :goto_29
    invoke-virtual {v0}, Ljava/io/ByteArrayOutputStream;->close()V

    return-object v1

    .line 159
    :cond_2d
    :try_start_2d
    new-instance v1, Lcom/helpshift/network/errors/NetworkError;

    sget-object v2, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->SERVER_ERROR:Ljava/lang/Integer;

    invoke-direct {v1, v2}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v1
    :try_end_35
    .catchall {:try_start_2d .. :try_end_35} :catchall_35

    :catchall_35
    move-exception v1

    .line 171
    :try_start_36
    invoke-virtual {p1}, Lcom/helpshift/network/HttpEntity;->consumeContent()V
    :try_end_39
    .catch Ljava/io/IOException; {:try_start_36 .. :try_end_39} :catch_3a

    goto :goto_42

    :catch_3a
    move-exception p1

    const-string v2, "Helpshift_BasicNetwork"

    const-string v3, "Error occurred when calling consumingContent"

    .line 176
    invoke-static {v2, v3, p1}, Lcom/helpshift/util/HSLogger;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 178
    :goto_42
    invoke-virtual {v0}, Ljava/io/ByteArrayOutputStream;->close()V

    .line 179
    throw v1
.end method

.method public performRequest(Lcom/helpshift/network/request/Request;)Lcom/helpshift/network/response/NetworkResponse;
    .registers 13
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/helpshift/network/errors/NetworkError;
        }
    .end annotation

    :cond_0
    :goto_0
    const/4 v0, 0x0

    .line 71
    :try_start_1
    iget-object v1, p0, Lcom/helpshift/network/BasicNetwork;->httpStack:Lcom/helpshift/network/HttpStack;

    invoke-interface {v1, p1}, Lcom/helpshift/network/HttpStack;->performRequest(Lcom/helpshift/network/request/Request;)Lcom/helpshift/network/HttpResponse;

    move-result-object v1
    :try_end_7
    .catch Ljava/net/SocketTimeoutException; {:try_start_1 .. :try_end_7} :catch_185
    .catch Ljava/net/MalformedURLException; {:try_start_1 .. :try_end_7} :catch_166
    .catch Lcom/helpshift/exceptions/InstallException; {:try_start_1 .. :try_end_7} :catch_15f
    .catch Ljava/lang/SecurityException; {:try_start_1 .. :try_end_7} :catch_157
    .catch Ljava/io/IOException; {:try_start_1 .. :try_end_7} :catch_142
    .catchall {:try_start_1 .. :try_end_7} :catchall_13f

    .line 72
    :try_start_7
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getStatusLine()Lcom/helpshift/network/StatusLine;

    move-result-object v0

    .line 73
    invoke-virtual {v0}, Lcom/helpshift/network/StatusLine;->getStatusCode()I

    move-result v3

    .line 75
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getAllHeaders()[Lcom/helpshift/network/Header;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/network/BasicNetwork;->convertHeaders([Lcom/helpshift/network/Header;)Ljava/util/Map;

    move-result-object v7

    if-eqz v7, :cond_34

    const-string v0, "ETag"

    .line 77
    invoke-interface {v7, v0}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_34

    .line 78
    invoke-static {}, Lcom/helpshift/model/InfoModelFactory;->getInstance()Lcom/helpshift/model/InfoModelFactory;

    move-result-object v0

    iget-object v0, v0, Lcom/helpshift/model/InfoModelFactory;->sdkInfoModel:Lcom/helpshift/model/SdkInfoModel;

    const-string v2, "ETag"

    invoke-interface {v7, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    iget-object v4, p1, Lcom/helpshift/network/request/Request;->url:Ljava/lang/String;

    invoke-virtual {v0, v2, v4}, Lcom/helpshift/model/SdkInfoModel;->addEtag(Ljava/lang/String;Ljava/lang/String;)V

    :cond_34
    const/16 v0, 0x130

    if-ne v3, v0, :cond_5a

    .line 82
    new-instance v0, Lcom/helpshift/network/response/NetworkResponse;

    const/16 v5, 0x130

    const/4 v6, 0x0

    const/4 v8, 0x1

    .line 83
    invoke-virtual {p1}, Lcom/helpshift/network/request/Request;->getSequence()I

    move-result v2

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v9

    move-object v4, v0

    invoke-direct/range {v4 .. v9}, Lcom/helpshift/network/response/NetworkResponse;-><init>(I[BLjava/util/Map;ZLjava/lang/Integer;)V
    :try_end_4a
    .catch Ljava/net/SocketTimeoutException; {:try_start_7 .. :try_end_4a} :catch_13d
    .catch Ljava/net/MalformedURLException; {:try_start_7 .. :try_end_4a} :catch_13b
    .catch Lcom/helpshift/exceptions/InstallException; {:try_start_7 .. :try_end_4a} :catch_138
    .catch Ljava/lang/SecurityException; {:try_start_7 .. :try_end_4a} :catch_136
    .catch Ljava/io/IOException; {:try_start_7 .. :try_end_4a} :catch_133
    .catchall {:try_start_7 .. :try_end_4a} :catchall_183

    if-eqz v1, :cond_59

    .line 146
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object p1

    if-eqz p1, :cond_59

    .line 147
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object p1

    invoke-virtual {p1}, Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;->closeSockets()V

    :cond_59
    return-object v0

    .line 86
    :cond_5a
    :try_start_5a
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getEntity()Lcom/helpshift/network/HttpEntity;

    move-result-object v0

    if-eqz v0, :cond_6a

    .line 87
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getEntity()Lcom/helpshift/network/HttpEntity;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/network/BasicNetwork;->entityToBytes(Lcom/helpshift/network/HttpEntity;)[B

    move-result-object v0

    :goto_68
    move-object v4, v0

    goto :goto_72

    .line 89
    :cond_6a
    iget v0, p1, Lcom/helpshift/network/request/Request;->method:I

    if-nez v0, :cond_12b

    const/4 v0, 0x0

    .line 90
    new-array v0, v0, [B

    goto :goto_68

    :goto_72
    const/16 v0, 0xc8

    if-lt v3, v0, :cond_9b

    const/16 v0, 0x12c

    if-gt v3, v0, :cond_9b

    .line 96
    new-instance v0, Lcom/helpshift/network/response/NetworkResponse;

    const/4 v6, 0x0

    invoke-virtual {p1}, Lcom/helpshift/network/request/Request;->getSequence()I

    move-result v2

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v8

    move-object v2, v0

    move-object v5, v7

    move-object v7, v8

    invoke-direct/range {v2 .. v7}, Lcom/helpshift/network/response/NetworkResponse;-><init>(I[BLjava/util/Map;ZLjava/lang/Integer;)V
    :try_end_8b
    .catch Ljava/net/SocketTimeoutException; {:try_start_5a .. :try_end_8b} :catch_13d
    .catch Ljava/net/MalformedURLException; {:try_start_5a .. :try_end_8b} :catch_13b
    .catch Lcom/helpshift/exceptions/InstallException; {:try_start_5a .. :try_end_8b} :catch_138
    .catch Ljava/lang/SecurityException; {:try_start_5a .. :try_end_8b} :catch_136
    .catch Ljava/io/IOException; {:try_start_5a .. :try_end_8b} :catch_133
    .catchall {:try_start_5a .. :try_end_8b} :catchall_183

    if-eqz v1, :cond_9a

    .line 146
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object p1

    if-eqz p1, :cond_9a

    .line 147
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object p1

    invoke-virtual {p1}, Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;->closeSockets()V

    :cond_9a
    return-object v0

    :cond_9b
    const/16 v0, 0x1a6

    if-ne v3, v0, :cond_e1

    if-eqz v7, :cond_d9

    .line 100
    :try_start_a1
    invoke-interface {v7}, Ljava/util/Map;->entrySet()Ljava/util/Set;

    move-result-object v0

    .line 101
    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_a9
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_d9

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/util/Map$Entry;

    .line 102
    invoke-interface {v2}, Ljava/util/Map$Entry;->getKey()Ljava/lang/Object;

    move-result-object v3

    const-string v4, "HS-UEpoch"

    invoke-virtual {v3, v4}, Ljava/lang/Object;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-nez v3, :cond_c2

    goto :goto_a9

    .line 103
    :cond_c2
    invoke-static {}, Lcom/helpshift/model/InfoModelFactory;->getInstance()Lcom/helpshift/model/InfoModelFactory;

    move-result-object v0

    iget-object v0, v0, Lcom/helpshift/model/InfoModelFactory;->sdkInfoModel:Lcom/helpshift/model/SdkInfoModel;

    .line 104
    invoke-interface {v2}, Ljava/util/Map$Entry;->getValue()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    invoke-static {v2}, Lcom/helpshift/common/util/HSDateFormatSpec;->calculateTimeDelta(Ljava/lang/String;)F

    move-result v2

    invoke-static {v2}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object v2

    invoke-virtual {v0, v2}, Lcom/helpshift/model/SdkInfoModel;->setServerTimeDelta(Ljava/lang/Float;)V

    .line 109
    :cond_d9
    new-instance v0, Lcom/helpshift/network/errors/NetworkError;

    sget-object v2, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->TIMESTAMP_MISMATCH:Ljava/lang/Integer;

    invoke-direct {v0, v2}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v0

    :cond_e1
    const/16 v0, 0x19d

    if-eq v3, v0, :cond_123

    const/16 v0, 0x193

    if-eq v3, v0, :cond_11b

    const/16 v0, 0x191

    if-eq v3, v0, :cond_11b

    const/16 v0, 0x190

    const/16 v2, 0x1f4

    if-lt v3, v0, :cond_100

    if-lt v3, v2, :cond_f6

    goto :goto_100

    .line 118
    :cond_f6
    new-instance v0, Lcom/helpshift/network/errors/NetworkError;

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-direct {v0, v2}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v0
    :try_end_100
    .catch Ljava/net/SocketTimeoutException; {:try_start_a1 .. :try_end_100} :catch_13d
    .catch Ljava/net/MalformedURLException; {:try_start_a1 .. :try_end_100} :catch_13b
    .catch Lcom/helpshift/exceptions/InstallException; {:try_start_a1 .. :try_end_100} :catch_138
    .catch Ljava/lang/SecurityException; {:try_start_a1 .. :try_end_100} :catch_136
    .catch Ljava/io/IOException; {:try_start_a1 .. :try_end_100} :catch_133
    .catchall {:try_start_a1 .. :try_end_100} :catchall_183

    :cond_100
    :goto_100
    if-ge v3, v2, :cond_113

    if-eqz v1, :cond_0

    .line 146
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object v0

    if-eqz v0, :cond_0

    .line 147
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;->closeSockets()V

    goto/16 :goto_0

    .line 121
    :cond_113
    :try_start_113
    new-instance v0, Lcom/helpshift/network/errors/NetworkError;

    sget-object v2, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->SERVER_ERROR:Ljava/lang/Integer;

    invoke-direct {v0, v2}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v0

    .line 115
    :cond_11b
    new-instance v0, Lcom/helpshift/network/errors/NetworkError;

    sget-object v2, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->UNAUTHORIZED_ACCESS:Ljava/lang/Integer;

    invoke-direct {v0, v2}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v0

    .line 112
    :cond_123
    new-instance v0, Lcom/helpshift/network/errors/NetworkError;

    sget-object v2, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->ENTITY_TOO_LARGE:Ljava/lang/Integer;

    invoke-direct {v0, v2}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v0

    .line 93
    :cond_12b
    new-instance v0, Lcom/helpshift/network/errors/NetworkError;

    sget-object v2, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->CONTENT_NOT_FOUND:Ljava/lang/Integer;

    invoke-direct {v0, v2}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw v0
    :try_end_133
    .catch Ljava/net/SocketTimeoutException; {:try_start_113 .. :try_end_133} :catch_13d
    .catch Ljava/net/MalformedURLException; {:try_start_113 .. :try_end_133} :catch_13b
    .catch Lcom/helpshift/exceptions/InstallException; {:try_start_113 .. :try_end_133} :catch_138
    .catch Ljava/lang/SecurityException; {:try_start_113 .. :try_end_133} :catch_136
    .catch Ljava/io/IOException; {:try_start_113 .. :try_end_133} :catch_133
    .catchall {:try_start_113 .. :try_end_133} :catchall_183

    :catch_133
    move-exception p1

    move-object v0, v1

    goto :goto_143

    :catch_136
    move-object v0, v1

    goto :goto_157

    :catch_138
    move-exception p1

    move-object v0, v1

    goto :goto_160

    :catch_13b
    move-exception v0

    goto :goto_16a

    :catch_13d
    move-object v0, v1

    goto :goto_185

    :catchall_13f
    move-exception p1

    move-object v1, v0

    goto :goto_18d

    :catch_142
    move-exception p1

    :goto_143
    if-nez v0, :cond_151

    .line 139
    :try_start_145
    new-instance v1, Lcom/helpshift/network/errors/NetworkError;

    sget-object v2, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->NO_CONNECTION:Ljava/lang/Integer;

    invoke-virtual {p1}, Ljava/io/IOException;->getMessage()Ljava/lang/String;

    move-result-object p1

    invoke-direct {v1, v2, p1}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;Ljava/lang/String;)V

    throw v1

    .line 142
    :cond_151
    new-instance v1, Lcom/helpshift/network/errors/NetworkError;

    invoke-direct {v1, p1}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Throwable;)V

    throw v1

    .line 135
    :catch_157
    :goto_157
    new-instance p1, Lcom/helpshift/network/errors/NetworkError;

    sget-object v1, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->NO_CONNECTION:Ljava/lang/Integer;

    invoke-direct {p1, v1}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw p1

    :catch_15f
    move-exception p1

    .line 132
    :goto_160
    new-instance v1, Lcom/helpshift/network/errors/NetworkError;

    invoke-direct {v1, p1}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Throwable;)V

    throw v1
    :try_end_166
    .catchall {:try_start_145 .. :try_end_166} :catchall_13f

    :catch_166
    move-exception v1

    move-object v10, v1

    move-object v1, v0

    move-object v0, v10

    .line 129
    :goto_16a
    :try_start_16a
    new-instance v2, Lcom/helpshift/network/errors/NetworkError;

    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Bad URL "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object p1, p1, Lcom/helpshift/network/request/Request;->url:Ljava/lang/String;

    invoke-virtual {v3, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-direct {v2, p1, v0}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/String;Ljava/lang/Throwable;)V

    throw v2
    :try_end_183
    .catchall {:try_start_16a .. :try_end_183} :catchall_183

    :catchall_183
    move-exception p1

    goto :goto_18d

    .line 126
    :catch_185
    :goto_185
    :try_start_185
    new-instance p1, Lcom/helpshift/network/errors/NetworkError;

    sget-object v1, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->REQUEST_TIMEOUT:Ljava/lang/Integer;

    invoke-direct {p1, v1}, Lcom/helpshift/network/errors/NetworkError;-><init>(Ljava/lang/Integer;)V

    throw p1
    :try_end_18d
    .catchall {:try_start_185 .. :try_end_18d} :catchall_13f

    :goto_18d
    if-eqz v1, :cond_19c

    .line 146
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object v0

    if-eqz v0, :cond_19c

    .line 147
    invoke-virtual {v1}, Lcom/helpshift/network/HttpResponse;->getHelpshiftSSLSocketFactory()Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/android/commons/downloader/HelpshiftSSLSocketFactory;->closeSockets()V

    .line 149
    :cond_19c
    throw p1
.end method
