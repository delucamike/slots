###### Class com.helpshift.delegate.UIThreadDelegateDecorator (com.helpshift.delegate.UIThreadDelegateDecorator)
.class public Lcom/helpshift/delegate/UIThreadDelegateDecorator;
.super Ljava/lang/Object;
.source "UIThreadDelegateDecorator.java"


# instance fields
.field private authenticationFailedCalledList:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Boolean;",
            ">;"
        }
    .end annotation
.end field

.field private delegate:Lcom/helpshift/delegate/RootDelegate;

.field private domain:Lcom/helpshift/common/domain/Domain;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/domain/Domain;)V
    .registers 2

    .line 17
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 18
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    .line 19
    new-instance p1, Ljava/util/HashMap;

    invoke-direct {p1}, Ljava/util/HashMap;-><init>()V

    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->authenticationFailedCalledList:Ljava/util/Map;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;
    .registers 1

    .line 12
    iget-object p0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    return-object p0
.end method


# virtual methods
.method public authenticationFailed(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/delegate/AuthenticationFailureReason;)V
    .registers 6

    .line 112
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_74

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserDM;->isActiveUser()Z

    move-result v0

    if-nez v0, :cond_b

    goto :goto_74

    .line 116
    :cond_b
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserDM;->getLocalId()Ljava/lang/Long;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    const-string v1, "_"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserDM;->getAuthToken()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 120
    iget-object v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->authenticationFailedCalledList:Ljava/util/Map;

    invoke-interface {v1, v0}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_3e

    iget-object v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->authenticationFailedCalledList:Ljava/util/Map;

    invoke-interface {v1, v0}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/Boolean;

    invoke-virtual {v1}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v1

    if-eqz v1, :cond_3e

    return-void

    .line 125
    :cond_3e
    iget-object v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->authenticationFailedCalledList:Ljava/util/Map;

    const/4 v2, 0x1

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v1, v0, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 126
    new-instance v0, Lcom/helpshift/HelpshiftUser$Builder;

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserDM;->getIdentifier()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserDM;->getEmail()Ljava/lang/String;

    move-result-object v2

    invoke-direct {v0, v1, v2}, Lcom/helpshift/HelpshiftUser$Builder;-><init>(Ljava/lang/String;Ljava/lang/String;)V

    .line 127
    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserDM;->getName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/HelpshiftUser$Builder;->setName(Ljava/lang/String;)Lcom/helpshift/HelpshiftUser$Builder;

    move-result-object v0

    .line 128
    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserDM;->getAuthToken()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v0, p1}, Lcom/helpshift/HelpshiftUser$Builder;->setAuthToken(Ljava/lang/String;)Lcom/helpshift/HelpshiftUser$Builder;

    move-result-object p1

    .line 129
    invoke-virtual {p1}, Lcom/helpshift/HelpshiftUser$Builder;->build()Lcom/helpshift/HelpshiftUser;

    move-result-object p1

    .line 130
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;

    invoke-direct {v1, p0, p1, p2}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Lcom/helpshift/HelpshiftUser;Lcom/helpshift/delegate/AuthenticationFailureReason;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void

    :cond_74
    :goto_74
    return-void
.end method

.method public conversationEnded()V
    .registers 3

    .line 56
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 57
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$4;

    invoke-direct {v1, p0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$4;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

.method public didReceiveNotification(I)V
    .registers 4

    .line 100
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 101
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$8;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$8;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;I)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

.method public displayAttachmentFile(Ljava/io/File;)V
    .registers 4

    .line 89
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 90
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$7;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$7;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Ljava/io/File;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

.method public getDelegate()Lcom/helpshift/delegate/RootDelegate;
    .registers 2

    .line 143
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    return-object v0
.end method

.method public isDelegateRegistered()Z
    .registers 2

    .line 139
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_6

    const/4 v0, 0x1

    goto :goto_7

    :cond_6
    const/4 v0, 0x0

    :goto_7
    return v0
.end method

.method public newConversationStarted(Ljava/lang/String;)V
    .registers 4

    .line 45
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 46
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$3;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$3;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Ljava/lang/String;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

.method public sessionBegan()V
    .registers 3

    .line 23
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 24
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$1;

    invoke-direct {v1, p0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$1;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

.method public sessionEnded()V
    .registers 3

    .line 34
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 35
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$2;

    invoke-direct {v1, p0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$2;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

.method public setDelegate(Lcom/helpshift/delegate/RootDelegate;)V
    .registers 2

    .line 147
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    return-void
.end method

.method public userCompletedCustomerSatisfactionSurvey(ILjava/lang/String;)V
    .registers 5

    .line 78
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 79
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;

    invoke-direct {v1, p0, p1, p2}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;ILjava/lang/String;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

.method public userRepliedToConversation(Ljava/lang/String;)V
    .registers 4

    .line 67
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->delegate:Lcom/helpshift/delegate/RootDelegate;

    if-eqz v0, :cond_e

    .line 68
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/delegate/UIThreadDelegateDecorator$5;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/delegate/UIThreadDelegateDecorator$5;-><init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Ljava/lang/String;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_e
    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass1 (com.helpshift.delegate.UIThreadDelegateDecorator$1)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$1;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->sessionBegan()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)V
    .registers 2

    .line 24
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$1;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 27
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$1;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/delegate/RootDelegate;->sessionBegan()V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass2 (com.helpshift.delegate.UIThreadDelegateDecorator$2)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$2;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->sessionEnded()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)V
    .registers 2

    .line 35
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$2;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 38
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$2;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/delegate/RootDelegate;->sessionEnded()V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass3 (com.helpshift.delegate.UIThreadDelegateDecorator$3)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$3;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->newConversationStarted(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

.field final synthetic val$newConversationMessage:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Ljava/lang/String;)V
    .registers 3

    .line 46
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$3;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    iput-object p2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$3;->val$newConversationMessage:Ljava/lang/String;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 49
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$3;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$3;->val$newConversationMessage:Ljava/lang/String;

    invoke-interface {v0, v1}, Lcom/helpshift/delegate/RootDelegate;->newConversationStarted(Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass4 (com.helpshift.delegate.UIThreadDelegateDecorator$4)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$4;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->conversationEnded()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)V
    .registers 2

    .line 57
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$4;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 60
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$4;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/delegate/RootDelegate;->conversationEnded()V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass5 (com.helpshift.delegate.UIThreadDelegateDecorator$5)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$5;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->userRepliedToConversation(Ljava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

.field final synthetic val$newMessage:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Ljava/lang/String;)V
    .registers 3

    .line 68
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$5;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    iput-object p2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$5;->val$newMessage:Ljava/lang/String;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 71
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$5;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$5;->val$newMessage:Ljava/lang/String;

    invoke-interface {v0, v1}, Lcom/helpshift/delegate/RootDelegate;->userRepliedToConversation(Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass6 (com.helpshift.delegate.UIThreadDelegateDecorator$6)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->userCompletedCustomerSatisfactionSurvey(ILjava/lang/String;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

.field final synthetic val$feedback:Ljava/lang/String;

.field final synthetic val$rating:I


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;ILjava/lang/String;)V
    .registers 4

    .line 79
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    iput p2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;->val$rating:I

    iput-object p3, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;->val$feedback:Ljava/lang/String;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 82
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    iget v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;->val$rating:I

    iget-object v2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$6;->val$feedback:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/delegate/RootDelegate;->userCompletedCustomerSatisfactionSurvey(ILjava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass7 (com.helpshift.delegate.UIThreadDelegateDecorator$7)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$7;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->displayAttachmentFile(Ljava/io/File;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

.field final synthetic val$attachmentFile:Ljava/io/File;


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Ljava/io/File;)V
    .registers 3

    .line 90
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$7;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    iput-object p2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$7;->val$attachmentFile:Ljava/io/File;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 93
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$7;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$7;->val$attachmentFile:Ljava/io/File;

    invoke-interface {v0, v1}, Lcom/helpshift/delegate/RootDelegate;->displayAttachmentFile(Ljava/io/File;)V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass8 (com.helpshift.delegate.UIThreadDelegateDecorator$8)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$8;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->didReceiveNotification(I)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

.field final synthetic val$newMessagesCount:I


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;I)V
    .registers 3

    .line 101
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$8;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    iput p2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$8;->val$newMessagesCount:I

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 104
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$8;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    iget v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$8;->val$newMessagesCount:I

    invoke-interface {v0, v1}, Lcom/helpshift/delegate/RootDelegate;->didReceiveNotification(I)V

    return-void
.end method

###### Class com.helpshift.delegate.UIThreadDelegateDecorator.AnonymousClass9 (com.helpshift.delegate.UIThreadDelegateDecorator$9)
.class Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;
.super Lcom/helpshift/common/domain/F;
.source "UIThreadDelegateDecorator.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/delegate/UIThreadDelegateDecorator;->authenticationFailed(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/delegate/AuthenticationFailureReason;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

.field final synthetic val$reason:Lcom/helpshift/delegate/AuthenticationFailureReason;

.field final synthetic val$user:Lcom/helpshift/HelpshiftUser;


# direct methods
.method constructor <init>(Lcom/helpshift/delegate/UIThreadDelegateDecorator;Lcom/helpshift/HelpshiftUser;Lcom/helpshift/delegate/AuthenticationFailureReason;)V
    .registers 4

    .line 130
    iput-object p1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    iput-object p2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;->val$user:Lcom/helpshift/HelpshiftUser;

    iput-object p3, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;->val$reason:Lcom/helpshift/delegate/AuthenticationFailureReason;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 133
    iget-object v0, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;->this$0:Lcom/helpshift/delegate/UIThreadDelegateDecorator;

    invoke-static {v0}, Lcom/helpshift/delegate/UIThreadDelegateDecorator;->access$000(Lcom/helpshift/delegate/UIThreadDelegateDecorator;)Lcom/helpshift/delegate/RootDelegate;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;->val$user:Lcom/helpshift/HelpshiftUser;

    iget-object v2, p0, Lcom/helpshift/delegate/UIThreadDelegateDecorator$9;->val$reason:Lcom/helpshift/delegate/AuthenticationFailureReason;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/delegate/RootDelegate;->authenticationFailed(Lcom/helpshift/HelpshiftUser;Lcom/helpshift/delegate/AuthenticationFailureReason;)V

    return-void
.end method
