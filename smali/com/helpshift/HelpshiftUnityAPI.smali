###### Class com.helpshift.HelpshiftUnityAPI (com.helpshift.HelpshiftUnityAPI)
.class public Lcom/helpshift/HelpshiftUnityAPI;
.super Ljava/lang/Object;
.source "HelpshiftUnityAPI.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/HelpshiftUnityAPI$HelpshiftDelegate;
    }
.end annotation


# static fields
.field public static final TAG:Ljava/lang/String; = "Helpshift_UnityAPI"

.field private static fileFormats:Ljava/util/ArrayList;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/ArrayList<",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation
.end field

.field private static storage:Lcom/helpshift/storage/HelpshiftUnityStorage;


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 44
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method static synthetic access$000()Ljava/lang/String;
    .registers 1

    .line 44
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->getUnityMessageHandler()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method static synthetic access$200()Ljava/util/ArrayList;
    .registers 1

    .line 44
    sget-object v0, Lcom/helpshift/HelpshiftUnityAPI;->fileFormats:Ljava/util/ArrayList;

    return-object v0
.end method

.method public static checkIfConversationActive()V
    .registers 3

    const-string v0, "Helpshift_UnityAPI"

    const-string v1, "checkIfConversationActive"

    .line 303
    invoke-static {v0, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    .line 304
    invoke-static {}, Lcom/helpshift/support/Support;->isConversationActive()Z

    move-result v0

    if-eqz v0, :cond_10

    const-string v0, "true"

    goto :goto_12

    :cond_10
    const-string v0, "false"

    .line 306
    :goto_12
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->getUnityMessageHandler()Ljava/lang/String;

    move-result-object v1

    const-string v2, "didCheckIfConversationActive"

    .line 307
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public static clearAnonymousUser()V
    .registers 0

    .line 108
    invoke-static {}, Lcom/helpshift/Core;->clearAnonymousUser()V

    return-void
.end method

.method public static clearBreadCrumbs()V
    .registers 0

    .line 124
    invoke-static {}, Lcom/helpshift/support/Support;->clearBreadCrumbs()V

    return-void
.end method

.method public static getNotificationCount(Z)I
    .registers 4

    const-string v0, "Helpshift_UnityAPI"

    .line 238
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "getNotificationCount : isAsync : "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    if-eqz p0, :cond_26

    .line 240
    invoke-static {}, Lcom/helpshift/util/concurrent/ApiExecutorFactory;->getHandlerExecutor()Lcom/helpshift/util/concurrent/ApiExecutor;

    move-result-object p0

    .line 241
    new-instance v0, Lcom/helpshift/HelpshiftUnityAPI$2;

    invoke-direct {v0}, Lcom/helpshift/HelpshiftUnityAPI$2;-><init>()V

    invoke-interface {p0, v0}, Lcom/helpshift/util/concurrent/ApiExecutor;->runSync(Ljava/lang/Runnable;)V

    const/4 p0, -0x1

    goto :goto_2e

    .line 259
    :cond_26
    invoke-static {}, Lcom/helpshift/support/Support;->getNotificationCount()Ljava/lang/Integer;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/Integer;->intValue()I

    move-result p0

    :goto_2e
    return p0
.end method

.method public static getNotificationCount()Ljava/lang/Integer;
    .registers 1

    .line 233
    invoke-static {}, Lcom/helpshift/support/Support;->getNotificationCount()Ljava/lang/Integer;

    move-result-object v0

    return-object v0
.end method

.method private static getSanitisedApiConfig(Landroid/content/Context;Ljava/lang/String;)Ljava/util/Map;
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/content/Context;",
            "Ljava/lang/String;",
            ")",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 149
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    .line 150
    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_f

    .line 151
    invoke-static {p0, p1}, Lcom/helpshift/util/ConfigParserUtil;->parseConfigDictionary(Landroid/content/Context;Ljava/lang/String;)Ljava/util/Map;

    move-result-object v0

    :cond_f
    return-object v0
.end method

.method private static getUnityMessageHandler()Ljava/lang/String;
    .registers 2

    .line 391
    sget-object v0, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    const-string v1, "unityMessageHandler"

    invoke-virtual {v0, v1}, Lcom/helpshift/storage/HelpshiftUnityStorage;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

.method public static handlePush(Landroid/content/Context;Landroid/content/Intent;)V
    .registers 2

    .line 354
    invoke-static {p0, p1}, Lcom/helpshift/Core;->handlePush(Landroid/content/Context;Landroid/content/Intent;)V

    return-void
.end method

.method public static handlePush(Landroid/content/Context;Landroid/os/Bundle;)V
    .registers 2

    .line 358
    invoke-static {p0, p1}, Lcom/helpshift/Core;->handlePush(Landroid/content/Context;Landroid/os/Bundle;)V

    return-void
.end method

.method public static handlePush(Landroid/content/Context;Ljava/lang/String;)V
    .registers 6

    .line 363
    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-eqz v0, :cond_7

    return-void

    .line 369
    :cond_7
    :try_start_7
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0, p1}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    .line 370
    new-instance p1, Landroid/os/Bundle;

    invoke-direct {p1}, Landroid/os/Bundle;-><init>()V

    .line 371
    invoke-virtual {v0}, Lorg/json/JSONObject;->keys()Ljava/util/Iterator;

    move-result-object v1

    .line 372
    :goto_15
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_29

    .line 373
    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 374
    invoke-virtual {v0, v2}, Lorg/json/JSONObject;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    .line 375
    invoke-virtual {p1, v2, v3}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_15

    .line 379
    :cond_29
    new-instance v0, Landroid/content/Intent;

    invoke-direct {v0}, Landroid/content/Intent;-><init>()V

    .line 380
    invoke-virtual {v0, p1}, Landroid/content/Intent;->putExtras(Landroid/os/Bundle;)Landroid/content/Intent;

    .line 383
    invoke-static {p0, v0}, Lcom/helpshift/HelpshiftUnityAPI;->handlePush(Landroid/content/Context;Landroid/content/Intent;)V
    :try_end_34
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_34} :catch_35

    goto :goto_50

    :catch_35
    move-exception p0

    const-string p1, "Helpshift_UnityAPI"

    .line 386
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "Error handling push : "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p0}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, p0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {p1, p0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;)V

    :goto_50
    return-void
.end method

.method public static handlePush(Landroid/content/Context;Ljava/util/Map;)V
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/content/Context;",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;)V"
        }
    .end annotation

    .line 201
    invoke-static {p0, p1}, Lcom/helpshift/Core;->handlePush(Landroid/content/Context;Ljava/util/Map;)V

    return-void
.end method

.method public static install(Landroid/app/Application;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/helpshift/exceptions/InstallException;
        }
    .end annotation

    .line 52
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    invoke-static {p0, p1, p2, p3, v0}, Lcom/helpshift/HelpshiftUnityAPI;->install(Landroid/app/Application;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/util/Map;)V

    return-void
.end method

.method public static install(Landroid/app/Application;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/helpshift/exceptions/InstallException;,
            Lorg/json/JSONException;
        }
    .end annotation

    .line 81
    invoke-static {p0, p4}, Lcom/helpshift/util/ConfigParserUtil;->parseConfigDictionary(Landroid/content/Context;Ljava/lang/String;)Ljava/util/Map;

    move-result-object p4

    .line 82
    invoke-static {p0, p1, p2, p3, p4}, Lcom/helpshift/HelpshiftUnityAPI;->install(Landroid/app/Application;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/util/Map;)V

    return-void
.end method

.method public static install(Landroid/app/Application;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/util/Map;)V
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/app/Application;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;)V"
        }
    .end annotation

    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/helpshift/exceptions/InstallException;
        }
    .end annotation

    const-string v0, "supportedFileFormats"

    .line 58
    invoke-interface {p4, v0}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    .line 59
    instance-of v1, v0, Ljava/util/ArrayList;

    if-eqz v1, :cond_e

    .line 60
    check-cast v0, Ljava/util/ArrayList;

    sput-object v0, Lcom/helpshift/HelpshiftUnityAPI;->fileFormats:Ljava/util/ArrayList;

    .line 63
    :cond_e
    invoke-virtual {p0}, Landroid/app/Application;->getApplicationContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/storage/HelpshiftUnityStorage;->getInstance(Landroid/content/Context;)Lcom/helpshift/storage/HelpshiftUnityStorage;

    move-result-object v0

    sput-object v0, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    .line 64
    new-instance v0, Lcom/helpshift/UnityPluginAPIEventsBridge;

    sget-object v1, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    invoke-direct {v0, v1}, Lcom/helpshift/UnityPluginAPIEventsBridge;-><init>(Lcom/helpshift/storage/HelpshiftUnityStorage;)V

    invoke-static {v0}, Lcom/helpshift/PluginEventBridge;->setPluginEventsAPI(Lcom/helpshift/PluginEventBridge$PluginEventsAPI;)V

    .line 65
    invoke-static {}, Lcom/helpshift/support/Support;->getInstance()Lcom/helpshift/support/Support;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/Core;->init(Lcom/helpshift/Core$ApiProvider;)V

    .line 66
    invoke-static {p0, p1, p2, p3, p4}, Lcom/helpshift/Core;->install(Landroid/app/Application;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/util/Map;)V

    .line 68
    sget-object p0, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    const-string v0, "installConfig"

    new-instance v1, Ljava/util/HashMap;

    invoke-direct {v1, p4}, Ljava/util/HashMap;-><init>(Ljava/util/Map;)V

    invoke-virtual {p0, v0, v1}, Lcom/helpshift/storage/HelpshiftUnityStorage;->putMap(Ljava/lang/String;Ljava/util/HashMap;)V

    .line 69
    sget-object p0, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    const-string v0, "apiKey"

    invoke-virtual {p0, v0, p1}, Lcom/helpshift/storage/HelpshiftUnityStorage;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 70
    sget-object p0, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    const-string p1, "domainName"

    invoke-virtual {p0, p1, p2}, Lcom/helpshift/storage/HelpshiftUnityStorage;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 71
    sget-object p0, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    const-string p1, "appId"

    invoke-virtual {p0, p1, p3}, Lcom/helpshift/storage/HelpshiftUnityStorage;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string p0, "unityGameObject"

    .line 73
    invoke-interface {p4, p0}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/String;

    .line 74
    sget-object p1, Lcom/helpshift/HelpshiftUnityAPI;->storage:Lcom/helpshift/storage/HelpshiftUnityStorage;

    const-string p2, "unityMessageHandler"

    invoke-virtual {p1, p2, p0}, Lcom/helpshift/storage/HelpshiftUnityStorage;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string p0, "Helpshift_UnityAPI"

    const-string p1, "Install called."

    .line 76
    invoke-static {p0, p1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public static leaveBreadCrumb(Ljava/lang/String;)V
    .registers 1

    .line 120
    invoke-static {p0}, Lcom/helpshift/support/Support;->leaveBreadCrumb(Ljava/lang/String;)V

    return-void
.end method

.method public static login(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 3

    .line 94
    invoke-static {p0, p1, p2}, Lcom/helpshift/Core;->login(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public static loginHelpshiftUser(Ljava/lang/String;)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 98
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0, p0}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    invoke-static {v0}, Lcom/helpshift/util/HSJSONUtils;->toMap(Lorg/json/JSONObject;)Ljava/util/HashMap;

    move-result-object p0

    .line 99
    new-instance v0, Lcom/helpshift/HelpshiftUser$Builder;

    const-string v1, "identifier"

    .line 100
    invoke-interface {p0, v1}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    const-string v2, "email"

    invoke-interface {p0, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    invoke-direct {v0, v1, v2}, Lcom/helpshift/HelpshiftUser$Builder;-><init>(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "authToken"

    .line 101
    invoke-interface {p0, v1}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    invoke-virtual {v0, v1}, Lcom/helpshift/HelpshiftUser$Builder;->setAuthToken(Ljava/lang/String;)Lcom/helpshift/HelpshiftUser$Builder;

    const-string v1, "name"

    .line 102
    invoke-interface {p0, v1}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p0

    check-cast p0, Ljava/lang/String;

    invoke-virtual {v0, p0}, Lcom/helpshift/HelpshiftUser$Builder;->setName(Ljava/lang/String;)Lcom/helpshift/HelpshiftUser$Builder;

    .line 103
    invoke-virtual {v0}, Lcom/helpshift/HelpshiftUser$Builder;->build()Lcom/helpshift/HelpshiftUser;

    move-result-object p0

    .line 104
    invoke-static {p0}, Lcom/helpshift/Core;->login(Lcom/helpshift/HelpshiftUser;)V

    return-void
.end method

.method public static logout()V
    .registers 0

    .line 112
    invoke-static {}, Lcom/helpshift/Core;->logout()V

    return-void
.end method

.method public static registerDelegates()V
    .registers 2

    .line 311
    new-instance v0, Lcom/helpshift/HelpshiftUnityAPI$HelpshiftDelegate;

    const/4 v1, 0x0

    invoke-direct {v0, v1}, Lcom/helpshift/HelpshiftUnityAPI$HelpshiftDelegate;-><init>(Lcom/helpshift/HelpshiftUnityAPI$1;)V

    .line 312
    invoke-static {v0}, Lcom/helpshift/support/Support;->setDelegate(Lcom/helpshift/support/Support$Delegate;)V

    return-void
.end method

.method public static registerDeviceToken(Landroid/content/Context;Ljava/lang/String;)V
    .registers 2

    .line 90
    invoke-static {p0, p1}, Lcom/helpshift/Core;->registerDeviceToken(Landroid/content/Context;Ljava/lang/String;)V

    return-void
.end method

.method public static requestUnreadMessagesCount(Z)V
    .registers 5

    const-string v0, "Helpshift_UnityAPI"

    .line 265
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "requestUnreadMessagesCount : isAsync : "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p0}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    if-eqz p0, :cond_25

    .line 267
    invoke-static {}, Lcom/helpshift/util/concurrent/ApiExecutorFactory;->getHandlerExecutor()Lcom/helpshift/util/concurrent/ApiExecutor;

    move-result-object p0

    .line 268
    new-instance v0, Lcom/helpshift/HelpshiftUnityAPI$3;

    invoke-direct {v0}, Lcom/helpshift/HelpshiftUnityAPI$3;-><init>()V

    invoke-interface {p0, v0}, Lcom/helpshift/util/concurrent/ApiExecutor;->runSync(Ljava/lang/Runnable;)V

    goto :goto_47

    .line 296
    :cond_25
    invoke-static {}, Lcom/helpshift/support/Support;->getNotificationCount()Ljava/lang/Integer;

    move-result-object p0

    invoke-virtual {p0}, Ljava/lang/Integer;->intValue()I

    move-result p0

    .line 297
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->getUnityMessageHandler()Ljava/lang/String;

    move-result-object v0

    const-string v1, "didReceiveUnreadMessagesCount"

    .line 298
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, ""

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p0

    invoke-static {v0, v1, p0}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    :goto_47
    return-void
.end method

.method public static setMetaData(Ljava/lang/String;)V
    .registers 2

    .line 322
    new-instance v0, Lcom/helpshift/HelpshiftUnityAPI$4;

    invoke-direct {v0, p0}, Lcom/helpshift/HelpshiftUnityAPI$4;-><init>(Ljava/lang/String;)V

    .line 350
    invoke-static {v0}, Lcom/helpshift/support/Support;->setMetadataCallback(Lcom/helpshift/support/Callable;)V

    return-void
.end method

.method public static setNameAndEmail(Ljava/lang/String;Ljava/lang/String;)V
    .registers 2

    .line 86
    invoke-static {p0, p1}, Lcom/helpshift/Core;->setNameAndEmail(Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public static setSDKLanguage(Ljava/lang/String;)V
    .registers 1

    .line 128
    invoke-static {p0}, Lcom/helpshift/Core;->setSDKLanguage(Ljava/lang/String;)V

    return-void
.end method

.method public static setTheme(Ljava/lang/String;)V
    .registers 4

    .line 132
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getApplicationContext()Landroid/content/Context;

    move-result-object v0

    if-nez v0, :cond_e

    const-string p0, "Helpshift_UnityAPI"

    const-string v0, "setTheme API called before Helpshift install call"

    .line 134
    invoke-static {p0, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;)V

    return-void

    :cond_e
    const/4 v1, 0x0

    if-eqz p0, :cond_1b

    const-string v1, "style"

    .line 143
    invoke-virtual {v0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v2

    .line 140
    invoke-static {v0, p0, v1, v2}, Lcom/helpshift/util/ApplicationUtil;->getResourceIdFromName(Landroid/content/Context;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result v1

    .line 145
    :cond_1b
    invoke-static {v1}, Lcom/helpshift/Core;->setTheme(I)V

    return-void
.end method

.method public static setUserIdentifier(Ljava/lang/String;)V
    .registers 1

    .line 116
    invoke-static {p0}, Lcom/helpshift/support/Support;->setUserIdentifier(Ljava/lang/String;)V

    return-void
.end method

.method public static showAlertToRateApp(Ljava/lang/String;)V
    .registers 2

    .line 206
    new-instance v0, Lcom/helpshift/HelpshiftUnityAPI$1;

    invoke-direct {v0}, Lcom/helpshift/HelpshiftUnityAPI$1;-><init>()V

    .line 229
    invoke-static {p0, v0}, Lcom/helpshift/support/Support;->showAlertToRateApp(Ljava/lang/String;Lcom/helpshift/support/AlertToRateAppListener;)V

    return-void
.end method

.method public static showConversationUnity(Landroid/app/Activity;Ljava/lang/String;)V
    .registers 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 162
    invoke-static {p0, p1}, Lcom/helpshift/HelpshiftUnityAPI;->getSanitisedApiConfig(Landroid/content/Context;Ljava/lang/String;)Ljava/util/Map;

    move-result-object p1

    invoke-static {p0, p1}, Lcom/helpshift/support/Support;->showConversation(Landroid/app/Activity;Ljava/util/Map;)V

    return-void
.end method

.method public static showDynamicFormFromDataJson(Landroid/app/Activity;Ljava/lang/String;Ljava/lang/String;)V
    .registers 6

    :try_start_0
    const-string v0, "Helpshift_UnityAPI"

    .line 184
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "showDynamicFormFromDataJson : flows : "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    .line 185
    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0, p2}, Lorg/json/JSONArray;-><init>(Ljava/lang/String;)V

    .line 186
    new-instance p2, Ljava/util/ArrayList;

    invoke-direct {p2}, Ljava/util/ArrayList;-><init>()V

    const/4 v1, 0x0

    .line 187
    :goto_21
    invoke-virtual {v0}, Lorg/json/JSONArray;->length()I

    move-result v2

    if-ge v1, v2, :cond_35

    .line 188
    invoke-virtual {v0, v1}, Lorg/json/JSONArray;->getJSONObject(I)Lorg/json/JSONObject;

    move-result-object v2

    .line 189
    invoke-static {v2}, Lcom/helpshift/util/HSJSONUtils;->toMap(Lorg/json/JSONObject;)Ljava/util/HashMap;

    move-result-object v2

    .line 190
    invoke-interface {p2, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    add-int/lit8 v1, v1, 0x1

    goto :goto_21

    .line 193
    :cond_35
    invoke-virtual {p0}, Landroid/app/Activity;->getApplicationContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0, p2}, Lcom/helpshift/util/ConfigParserUtil;->parseFlowList(Landroid/content/Context;Ljava/util/List;)Ljava/util/List;

    move-result-object p2

    .line 192
    invoke-static {p0, p1, p2}, Lcom/helpshift/support/Support;->showDynamicForm(Landroid/app/Activity;Ljava/lang/String;Ljava/util/List;)V
    :try_end_40
    .catch Lorg/json/JSONException; {:try_start_0 .. :try_end_40} :catch_41

    goto :goto_49

    :catch_41
    move-exception p0

    const-string p1, "Helpshift_UnityAPI"

    const-string p2, "JSON Exception in parsing dynamic form data : "

    .line 196
    invoke-static {p1, p2, p0}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_49
    return-void
.end method

.method public static showFAQSectionUnity(Landroid/app/Activity;Ljava/lang/String;Ljava/lang/String;)V
    .registers 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 168
    invoke-static {p0, p2}, Lcom/helpshift/HelpshiftUnityAPI;->getSanitisedApiConfig(Landroid/content/Context;Ljava/lang/String;)Ljava/util/Map;

    move-result-object p2

    invoke-static {p0, p1, p2}, Lcom/helpshift/support/Support;->showFAQSection(Landroid/app/Activity;Ljava/lang/String;Ljava/util/Map;)V

    return-void
.end method

.method public static showFAQsUnity(Landroid/app/Activity;Ljava/lang/String;)V
    .registers 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 179
    invoke-static {p0, p1}, Lcom/helpshift/HelpshiftUnityAPI;->getSanitisedApiConfig(Landroid/content/Context;Ljava/lang/String;)Ljava/util/Map;

    move-result-object p1

    invoke-static {p0, p1}, Lcom/helpshift/support/Support;->showFAQs(Landroid/app/Activity;Ljava/util/Map;)V

    return-void
.end method

.method public static showSingleFAQUnity(Landroid/app/Activity;Ljava/lang/String;Ljava/lang/String;)V
    .registers 3
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 174
    invoke-static {p0, p2}, Lcom/helpshift/HelpshiftUnityAPI;->getSanitisedApiConfig(Landroid/content/Context;Ljava/lang/String;)Ljava/util/Map;

    move-result-object p2

    invoke-static {p0, p1, p2}, Lcom/helpshift/support/Support;->showSingleFAQ(Landroid/app/Activity;Ljava/lang/String;Ljava/util/Map;)V

    return-void
.end method

###### Class com.helpshift.HelpshiftUnityAPI.AnonymousClass1 (com.helpshift.HelpshiftUnityAPI$1)
.class final Lcom/helpshift/HelpshiftUnityAPI$1;
.super Ljava/lang/Object;
.source "HelpshiftUnityAPI.java"

# interfaces
.implements Lcom/helpshift/support/AlertToRateAppListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/HelpshiftUnityAPI;->showAlertToRateApp(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 206
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onAction(I)V
    .registers 4

    const-string v0, ""

    packed-switch p1, :pswitch_data_1c

    goto :goto_11

    :pswitch_6
    const-string v0, "HS_RATE_ALERT_FAIL"

    goto :goto_11

    :pswitch_9
    const-string v0, "HS_RATE_ALERT_CLOSE"

    goto :goto_11

    :pswitch_c
    const-string v0, "HS_RATE_ALERT_FEEDBACK"

    goto :goto_11

    :pswitch_f
    const-string v0, "HS_RATE_ALERT_SUCCESS"

    .line 224
    :goto_11
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object p1

    const-string v1, "alertToRateAppAction"

    .line 225
    invoke-static {p1, v1, v0}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void

    nop

    :pswitch_data_1c
    .packed-switch 0x0
        :pswitch_f
        :pswitch_c
        :pswitch_9
        :pswitch_6
    .end packed-switch
.end method

###### Class com.helpshift.HelpshiftUnityAPI.AnonymousClass2 (com.helpshift.HelpshiftUnityAPI$2)
.class final Lcom/helpshift/HelpshiftUnityAPI$2;
.super Ljava/lang/Object;
.source "HelpshiftUnityAPI.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/HelpshiftUnityAPI;->getNotificationCount(Z)I
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 241
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 244
    new-instance v0, Lcom/helpshift/HelpshiftUnityAPI$2$1;

    invoke-direct {v0, p0}, Lcom/helpshift/HelpshiftUnityAPI$2$1;-><init>(Lcom/helpshift/HelpshiftUnityAPI$2;)V

    .line 254
    new-instance v1, Landroid/os/Handler;

    invoke-direct {v1}, Landroid/os/Handler;-><init>()V

    invoke-static {v0, v1}, Lcom/helpshift/support/Support;->getNotificationCount(Landroid/os/Handler;Landroid/os/Handler;)V

    return-void
.end method

###### Class com.helpshift.HelpshiftUnityAPI.AnonymousClass2.AnonymousClass1 (com.helpshift.HelpshiftUnityAPI$2$1)
.class Lcom/helpshift/HelpshiftUnityAPI$2$1;
.super Landroid/os/Handler;
.source "HelpshiftUnityAPI.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/HelpshiftUnityAPI$2;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/HelpshiftUnityAPI$2;


# direct methods
.method constructor <init>(Lcom/helpshift/HelpshiftUnityAPI$2;)V
    .registers 2

    .line 244
    iput-object p1, p0, Lcom/helpshift/HelpshiftUnityAPI$2$1;->this$0:Lcom/helpshift/HelpshiftUnityAPI$2;

    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 6

    .line 246
    invoke-super {p0, p1}, Landroid/os/Handler;->handleMessage(Landroid/os/Message;)V

    .line 247
    iget-object p1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast p1, Landroid/os/Bundle;

    const-string v0, "value"

    .line 248
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    const-string v1, "cache"

    .line 249
    invoke-virtual {p1, v1}, Landroid/os/Bundle;->getBoolean(Ljava/lang/String;)Z

    move-result p1

    invoke-static {p1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    .line 250
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object p1

    const-string v1, "didReceiveNotificationCount"

    .line 251
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, ""

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {p1, v1, v0}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.HelpshiftUnityAPI.AnonymousClass3 (com.helpshift.HelpshiftUnityAPI$3)
.class final Lcom/helpshift/HelpshiftUnityAPI$3;
.super Ljava/lang/Object;
.source "HelpshiftUnityAPI.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/HelpshiftUnityAPI;->requestUnreadMessagesCount(Z)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 268
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 271
    new-instance v0, Lcom/helpshift/HelpshiftUnityAPI$3$1;

    invoke-direct {v0, p0}, Lcom/helpshift/HelpshiftUnityAPI$3$1;-><init>(Lcom/helpshift/HelpshiftUnityAPI$3;)V

    .line 280
    new-instance v1, Lcom/helpshift/HelpshiftUnityAPI$3$2;

    invoke-direct {v1, p0}, Lcom/helpshift/HelpshiftUnityAPI$3$2;-><init>(Lcom/helpshift/HelpshiftUnityAPI$3;)V

    .line 291
    invoke-static {v0, v1}, Lcom/helpshift/support/Support;->getNotificationCount(Landroid/os/Handler;Landroid/os/Handler;)V

    return-void
.end method

###### Class com.helpshift.HelpshiftUnityAPI.AnonymousClass3.AnonymousClass1 (com.helpshift.HelpshiftUnityAPI$3$1)
.class Lcom/helpshift/HelpshiftUnityAPI$3$1;
.super Landroid/os/Handler;
.source "HelpshiftUnityAPI.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/HelpshiftUnityAPI$3;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/HelpshiftUnityAPI$3;


# direct methods
.method constructor <init>(Lcom/helpshift/HelpshiftUnityAPI$3;)V
    .registers 2

    .line 271
    iput-object p1, p0, Lcom/helpshift/HelpshiftUnityAPI$3$1;->this$0:Lcom/helpshift/HelpshiftUnityAPI$3;

    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 6

    .line 273
    invoke-super {p0, p1}, Landroid/os/Handler;->handleMessage(Landroid/os/Message;)V

    .line 274
    iget-object p1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast p1, Landroid/os/Bundle;

    const-string v0, "value"

    .line 275
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result p1

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    .line 276
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "didReceiveUnreadMessagesCount"

    .line 277
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, ""

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {v0, v1, p1}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.HelpshiftUnityAPI.AnonymousClass3.AnonymousClass2 (com.helpshift.HelpshiftUnityAPI$3$2)
.class Lcom/helpshift/HelpshiftUnityAPI$3$2;
.super Landroid/os/Handler;
.source "HelpshiftUnityAPI.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/HelpshiftUnityAPI$3;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/HelpshiftUnityAPI$3;


# direct methods
.method constructor <init>(Lcom/helpshift/HelpshiftUnityAPI$3;)V
    .registers 2

    .line 280
    iput-object p1, p0, Lcom/helpshift/HelpshiftUnityAPI$3$2;->this$0:Lcom/helpshift/HelpshiftUnityAPI$3;

    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 6

    .line 283
    invoke-super {p0, p1}, Landroid/os/Handler;->handleMessage(Landroid/os/Message;)V

    .line 284
    iget-object p1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast p1, Landroid/os/Bundle;

    const-string v0, "value"

    .line 285
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result p1

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    .line 286
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "didReceiveUnreadMessagesCount"

    .line 287
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, ""

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {v0, v1, p1}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.HelpshiftUnityAPI.AnonymousClass4 (com.helpshift.HelpshiftUnityAPI$4)
.class final Lcom/helpshift/HelpshiftUnityAPI$4;
.super Ljava/lang/Object;
.source "HelpshiftUnityAPI.java"

# interfaces
.implements Lcom/helpshift/support/Callable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/HelpshiftUnityAPI;->setMetaData(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$metaDataString:Ljava/lang/String;


# direct methods
.method constructor <init>(Ljava/lang/String;)V
    .registers 2

    .line 322
    iput-object p1, p0, Lcom/helpshift/HelpshiftUnityAPI$4;->val$metaDataString:Ljava/lang/String;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public call()Ljava/util/Map;
    .registers 5
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/io/Serializable;",
            ">;"
        }
    .end annotation

    .line 326
    :try_start_0
    new-instance v0, Lorg/json/JSONObject;

    iget-object v1, p0, Lcom/helpshift/HelpshiftUnityAPI$4;->val$metaDataString:Ljava/lang/String;

    invoke-direct {v0, v1}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    .line 327
    invoke-static {v0}, Lcom/helpshift/util/HSJSONUtils;->toMap(Lorg/json/JSONObject;)Ljava/util/HashMap;

    move-result-object v0

    const-string v1, "hs-tags"

    .line 328
    invoke-interface {v0, v1}, Ljava/util/Map;->remove(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    .line 329
    instance-of v2, v1, Ljava/util/ArrayList;

    if-eqz v2, :cond_25

    .line 330
    check-cast v1, Ljava/util/ArrayList;

    const/4 v2, 0x0

    new-array v2, v2, [Ljava/lang/String;

    invoke-virtual {v1, v2}, Ljava/util/ArrayList;->toArray([Ljava/lang/Object;)[Ljava/lang/Object;

    move-result-object v1

    check-cast v1, [Ljava/lang/String;

    const-string v2, "hs-tags"

    .line 331
    invoke-interface {v0, v2, v1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 334
    :cond_25
    new-instance v1, Ljava/util/HashMap;

    invoke-direct {v1}, Ljava/util/HashMap;-><init>()V

    .line 335
    invoke-interface {v0}, Ljava/util/Map;->entrySet()Ljava/util/Set;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_32
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_4c

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/util/Map$Entry;

    .line 336
    invoke-interface {v2}, Ljava/util/Map$Entry;->getKey()Ljava/lang/Object;

    move-result-object v3

    invoke-interface {v2}, Ljava/util/Map$Entry;->getValue()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/io/Serializable;

    invoke-interface {v1, v3, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_4b
    .catch Lorg/json/JSONException; {:try_start_0 .. :try_end_4b} :catch_56
    .catch Ljava/lang/ClassCastException; {:try_start_0 .. :try_end_4b} :catch_4d

    goto :goto_32

    :cond_4c
    return-object v1

    :catch_4d
    move-exception v0

    const-string v1, "Helpshift_UnityAPI"

    const-string v2, "Error setting metaData "

    .line 344
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    goto :goto_5e

    :catch_56
    move-exception v0

    const-string v1, "Helpshift_UnityAPI"

    const-string v2, "Error setting metaData "

    .line 341
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_5e
    const/4 v0, 0x0

    return-object v0
.end method

###### Class com.helpshift.HelpshiftUnityAPI.HelpshiftDelegate (com.helpshift.HelpshiftUnityAPI$HelpshiftDelegate)
.class Lcom/helpshift/HelpshiftUnityAPI$HelpshiftDelegate;
.super Ljava/lang/Object;
.source "HelpshiftUnityAPI.java"

# interfaces
.implements Lcom/helpshift/support/Support$Delegate;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/HelpshiftUnityAPI;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "HelpshiftDelegate"
.end annotation


# direct methods
.method private constructor <init>()V
    .registers 1

    .line 394
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method synthetic constructor <init>(Lcom/helpshift/HelpshiftUnityAPI$1;)V
    .registers 2

    .line 394
    invoke-direct {p0}, Lcom/helpshift/HelpshiftUnityAPI$HelpshiftDelegate;-><init>()V

    return-void
.end method

.method private convertHelpshiftUserModelToMap(Lcom/helpshift/HelpshiftUser;)Ljava/util/Map;
    .registers 5
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/HelpshiftUser;",
            ")",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation

    .line 479
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    const-string v1, "identifier"

    .line 480
    invoke-virtual {p1}, Lcom/helpshift/HelpshiftUser;->getIdentifier()Ljava/lang/String;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "email"

    .line 481
    invoke-virtual {p1}, Lcom/helpshift/HelpshiftUser;->getEmail()Ljava/lang/String;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "name"

    .line 482
    invoke-virtual {p1}, Lcom/helpshift/HelpshiftUser;->getName()Ljava/lang/String;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "authToken"

    .line 483
    invoke-virtual {p1}, Lcom/helpshift/HelpshiftUser;->getAuthToken()Ljava/lang/String;

    move-result-object p1

    invoke-interface {v0, v1, p1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    return-object v0
.end method


# virtual methods
.method public authenticationFailed(Lcom/helpshift/HelpshiftUser;Lcom/helpshift/delegate/AuthenticationFailureReason;)V
    .registers 5

    .line 470
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    .line 472
    invoke-direct {p0, p1}, Lcom/helpshift/HelpshiftUnityAPI$HelpshiftDelegate;->convertHelpshiftUserModelToMap(Lcom/helpshift/HelpshiftUser;)Ljava/util/Map;

    move-result-object p1

    const-string v1, "authFailureReason"

    .line 473
    invoke-virtual {p2}, Lcom/helpshift/delegate/AuthenticationFailureReason;->getValue()I

    move-result p2

    invoke-static {p2}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object p2

    invoke-interface {p1, v1, p2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string p2, "authenticationFailed"

    .line 475
    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1, p1}, Lorg/json/JSONObject;-><init>(Ljava/util/Map;)V

    invoke-virtual {v1}, Lorg/json/JSONObject;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {v0, p2, p1}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public conversationEnded()V
    .registers 4

    .line 489
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "conversationEnded"

    const-string v2, ""

    .line 490
    invoke-static {v0, v1, v2}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public didReceiveNotification(I)V
    .registers 4

    .line 464
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "didReceiveNotificationCount"

    .line 465
    invoke-static {p1}, Ljava/lang/Integer;->toString(I)Ljava/lang/String;

    move-result-object p1

    invoke-static {v0, v1, p1}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public displayAttachmentFile(Landroid/net/Uri;)V
    .registers 4

    .line 451
    invoke-virtual {p1}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v0

    .line 452
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getApplicationContext()Landroid/content/Context;

    move-result-object v1

    invoke-static {v1, p1}, Lcom/helpshift/util/FileUtil;->getFileExtension(Landroid/content/Context;Landroid/net/Uri;)Ljava/lang/String;

    move-result-object p1

    if-eqz p1, :cond_28

    .line 453
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$200()Ljava/util/ArrayList;

    move-result-object v1

    if-eqz v1, :cond_28

    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$200()Ljava/util/ArrayList;

    move-result-object v1

    invoke-virtual {v1, p1}, Ljava/util/ArrayList;->contains(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_28

    .line 454
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object p1

    const-string v1, "displayAttachmentFile"

    .line 455
    invoke-static {p1, v1, v0}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_2e

    .line 458
    :cond_28
    sget-object p1, Lcom/helpshift/common/exception/PlatformException;->NO_APPS_FOR_OPENING_ATTACHMENT:Lcom/helpshift/common/exception/PlatformException;

    const/4 v0, 0x0

    invoke-static {p1, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Lcom/helpshift/common/exception/ExceptionType;Landroid/view/View;)V

    :goto_2e
    return-void
.end method

.method public displayAttachmentFile(Ljava/io/File;)V
    .registers 4

    .line 437
    invoke-virtual {p1}, Ljava/io/File;->getAbsolutePath()Ljava/lang/String;

    move-result-object v0

    .line 438
    invoke-virtual {p1}, Ljava/io/File;->getName()Ljava/lang/String;

    move-result-object p1

    .line 439
    invoke-static {p1}, Lcom/helpshift/util/FileUtil;->getFileExtensionFromFileName(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    if-eqz p1, :cond_28

    .line 440
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$200()Ljava/util/ArrayList;

    move-result-object v1

    if-eqz v1, :cond_28

    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$200()Ljava/util/ArrayList;

    move-result-object v1

    invoke-virtual {v1, p1}, Ljava/util/ArrayList;->contains(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_28

    .line 441
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object p1

    const-string v1, "displayAttachmentFile"

    .line 442
    invoke-static {p1, v1, v0}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_2e

    .line 445
    :cond_28
    sget-object p1, Lcom/helpshift/common/exception/PlatformException;->NO_APPS_FOR_OPENING_ATTACHMENT:Lcom/helpshift/common/exception/PlatformException;

    const/4 v0, 0x0

    invoke-static {p1, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Lcom/helpshift/common/exception/ExceptionType;Landroid/view/View;)V

    :goto_2e
    return-void
.end method

.method public newConversationStarted(Ljava/lang/String;)V
    .registers 4

    .line 409
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "newConversationStarted"

    .line 410
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public sessionBegan()V
    .registers 4

    .line 397
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "helpshiftSessionBegan"

    const-string v2, ""

    .line 398
    invoke-static {v0, v1, v2}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public sessionEnded()V
    .registers 4

    .line 403
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "helpshiftSessionEnded"

    const-string v2, ""

    .line 404
    invoke-static {v0, v1, v2}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public userCompletedCustomerSatisfactionSurvey(ILjava/lang/String;)V
    .registers 6

    .line 421
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    .line 422
    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_2b

    .line 424
    :try_start_a
    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    const-string v2, "rating"

    .line 425
    invoke-virtual {v1, v2, p1}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    const-string p1, "feedback"

    .line 426
    invoke-virtual {v1, p1, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string p1, "userCompletedCustomerSatisfactionSurvey"

    .line 427
    invoke-virtual {v1}, Lorg/json/JSONObject;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-static {v0, p1, p2}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    :try_end_22
    .catch Lorg/json/JSONException; {:try_start_a .. :try_end_22} :catch_23

    goto :goto_2b

    :catch_23
    move-exception p1

    const-string p2, "Helpshift_UnityAPI"

    const-string v0, "Error in userCompletedCustomerSatisfactionSurvey"

    .line 430
    invoke-static {p2, v0, p1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :cond_2b
    :goto_2b
    return-void
.end method

.method public userRepliedToConversation(Ljava/lang/String;)V
    .registers 4

    .line 415
    invoke-static {}, Lcom/helpshift/HelpshiftUnityAPI;->access$000()Ljava/lang/String;

    move-result-object v0

    const-string v1, "userRepliedToConversation"

    .line 416
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/UnityUtils;->sendUnityMessage(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method
