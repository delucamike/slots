###### Class com.helpshift.common.platform.AndroidFAQSearchDM (com.helpshift.common.platform.AndroidFAQSearchDM)
.class public Lcom/helpshift/common/platform/AndroidFAQSearchDM;
.super Ljava/lang/Object;
.source "AndroidFAQSearchDM.java"

# interfaces
.implements Lcom/helpshift/faq/domainmodel/FAQSearchDM;


# instance fields
.field data:Lcom/helpshift/support/HSApiData;


# direct methods
.method public constructor <init>(Lcom/helpshift/support/HSApiData;)V
    .registers 2

    .line 19
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 20
    iput-object p1, p0, Lcom/helpshift/common/platform/AndroidFAQSearchDM;->data:Lcom/helpshift/support/HSApiData;

    return-void
.end method


# virtual methods
.method public getSearchResults(Ljava/lang/String;)Ljava/util/ArrayList;
    .registers 4

    .line 25
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidFAQSearchDM;->data:Lcom/helpshift/support/HSApiData;

    sget-object v1, Lcom/helpshift/support/HSSearch$HS_SEARCH_OPTIONS;->KEYWORD_SEARCH:Lcom/helpshift/support/HSSearch$HS_SEARCH_OPTIONS;

    invoke-virtual {v0, p1, v1}, Lcom/helpshift/support/HSApiData;->localFaqSearch(Ljava/lang/String;Lcom/helpshift/support/HSSearch$HS_SEARCH_OPTIONS;)Ljava/util/ArrayList;

    move-result-object p1

    return-object p1
.end method

.method public startFAQSearchIndexing()V
    .registers 3

    .line 30
    new-instance v0, Landroid/os/HandlerThread;

    const-string v1, "HS-faqdm-index"

    invoke-direct {v0, v1}, Landroid/os/HandlerThread;-><init>(Ljava/lang/String;)V

    .line 31
    invoke-virtual {v0}, Landroid/os/HandlerThread;->start()V

    .line 32
    new-instance v1, Landroid/os/Handler;

    invoke-virtual {v0}, Landroid/os/HandlerThread;->getLooper()Landroid/os/Looper;

    move-result-object v0

    invoke-direct {v1, v0}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    .line 33
    new-instance v0, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;

    invoke-direct {v0, p0}, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;-><init>(Lcom/helpshift/common/platform/AndroidFAQSearchDM;)V

    invoke-virtual {v1, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    return-void
.end method

###### Class com.helpshift.common.platform.AndroidFAQSearchDM.AnonymousClass1 (com.helpshift.common.platform.AndroidFAQSearchDM$1)
.class Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;
.super Ljava/lang/Object;
.source "AndroidFAQSearchDM.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/platform/AndroidFAQSearchDM;->startFAQSearchIndexing()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/platform/AndroidFAQSearchDM;


# direct methods
.method constructor <init>(Lcom/helpshift/common/platform/AndroidFAQSearchDM;)V
    .registers 2

    .line 33
    iput-object p1, p0, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;->this$0:Lcom/helpshift/common/platform/AndroidFAQSearchDM;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 5

    .line 36
    iget-object v0, p0, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;->this$0:Lcom/helpshift/common/platform/AndroidFAQSearchDM;

    iget-object v0, v0, Lcom/helpshift/common/platform/AndroidFAQSearchDM;->data:Lcom/helpshift/support/HSApiData;

    new-instance v1, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1$1;

    invoke-direct {v1, p0}, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1$1;-><init>(Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;)V

    new-instance v2, Landroid/os/Handler;

    invoke-direct {v2}, Landroid/os/Handler;-><init>()V

    const/4 v3, 0x0

    invoke-virtual {v0, v1, v2, v3}, Lcom/helpshift/support/HSApiData;->getSections(Landroid/os/Handler;Landroid/os/Handler;Lcom/helpshift/support/FaqTagFilter;)V

    return-void
.end method

###### Class com.helpshift.common.platform.AndroidFAQSearchDM.AnonymousClass1.HandlerC00101 (com.helpshift.common.platform.AndroidFAQSearchDM$1$1)
.class Lcom/helpshift/common/platform/AndroidFAQSearchDM$1$1;
.super Landroid/os/Handler;
.source "AndroidFAQSearchDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;


# direct methods
.method constructor <init>(Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;)V
    .registers 2

    .line 36
    iput-object p1, p0, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1$1;->this$1:Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;

    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 3

    .line 39
    iget p1, p1, Landroid/os/Message;->what:I

    sget v0, Lcom/helpshift/support/constants/GetSectionsCallBackStatus;->API_SUCCESS_NO_NEW_DATA:I

    if-eq p1, v0, :cond_12

    .line 40
    iget-object p1, p0, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1$1;->this$1:Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;

    iget-object p1, p1, Lcom/helpshift/common/platform/AndroidFAQSearchDM$1;->this$0:Lcom/helpshift/common/platform/AndroidFAQSearchDM;

    iget-object p1, p1, Lcom/helpshift/common/platform/AndroidFAQSearchDM;->data:Lcom/helpshift/support/HSApiData;

    invoke-virtual {p1}, Lcom/helpshift/support/HSApiData;->loadIndex()V

    .line 41
    invoke-static {}, Lcom/helpshift/support/util/HSTransliterator;->init()V

    :cond_12
    return-void
.end method
