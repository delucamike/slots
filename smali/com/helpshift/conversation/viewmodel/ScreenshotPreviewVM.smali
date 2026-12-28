###### Class com.helpshift.conversation.viewmodel.ScreenshotPreviewVM (com.helpshift.conversation.viewmodel.ScreenshotPreviewVM)
.class public Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;
.super Ljava/lang/Object;
.source "ScreenshotPreviewVM.java"

# interfaces
.implements Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;


# instance fields
.field private final domain:Lcom/helpshift/common/domain/Domain;

.field private renderer:Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;)V
    .registers 3

    .line 14
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 15
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 16
    iput-object p2, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->renderer:Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;

    .line 17
    iget-object p1, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getAuthenticationFailureDM()Lcom/helpshift/account/AuthenticationFailureDM;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/helpshift/account/AuthenticationFailureDM;->registerListener(Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;)V

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;)Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;
    .registers 1

    .line 9
    iget-object p0, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->renderer:Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;

    return-object p0
.end method


# virtual methods
.method public onAuthenticationFailure()V
    .registers 3

    .line 22
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM$1;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM$1;-><init>(Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public unregisterRenderer()V
    .registers 2

    const/4 v0, 0x0

    .line 33
    iput-object v0, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->renderer:Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;

    .line 34
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getAuthenticationFailureDM()Lcom/helpshift/account/AuthenticationFailureDM;

    move-result-object v0

    invoke-virtual {v0, p0}, Lcom/helpshift/account/AuthenticationFailureDM;->unregisterListener(Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;)V

    return-void
.end method

###### Class com.helpshift.conversation.viewmodel.ScreenshotPreviewVM.AnonymousClass1 (com.helpshift.conversation.viewmodel.ScreenshotPreviewVM$1)
.class Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM$1;
.super Lcom/helpshift/common/domain/F;
.source "ScreenshotPreviewVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->onAuthenticationFailure()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;)V
    .registers 2

    .line 22
    iput-object p1, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 25
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;

    invoke-static {v0}, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->access$000(Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;)Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;

    move-result-object v0

    if-eqz v0, :cond_11

    .line 26
    iget-object v0, p0, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM$1;->this$0:Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;

    invoke-static {v0}, Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;->access$000(Lcom/helpshift/conversation/viewmodel/ScreenshotPreviewVM;)Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/conversation/activeconversation/ScreenshotPreviewRenderer;->onAuthenticationFailure()V

    :cond_11
    return-void
.end method
