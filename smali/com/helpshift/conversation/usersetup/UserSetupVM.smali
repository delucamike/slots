###### Class com.helpshift.conversation.usersetup.UserSetupVM (com.helpshift.conversation.usersetup.UserSetupVM)
.class public Lcom/helpshift/conversation/usersetup/UserSetupVM;
.super Ljava/lang/Object;
.source "UserSetupVM.java"

# interfaces
.implements Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;
.implements Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;


# instance fields
.field private domain:Lcom/helpshift/common/domain/Domain;

.field private final errorViewState:Lcom/helpshift/widget/MutableBaseViewState;

.field private platform:Lcom/helpshift/common/platform/Platform;

.field private final progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

.field private final progressDescriptionViewState:Lcom/helpshift/widget/MutableBaseViewState;

.field private renderer:Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

.field private userSetupDM:Lcom/helpshift/account/domainmodel/UserSetupDM;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/account/domainmodel/UserSetupDM;Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;)V
    .registers 5

    .line 34
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 35
    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->platform:Lcom/helpshift/common/platform/Platform;

    .line 36
    iput-object p3, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->userSetupDM:Lcom/helpshift/account/domainmodel/UserSetupDM;

    .line 37
    iput-object p4, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->renderer:Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

    .line 38
    iput-object p2, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 39
    invoke-direct {p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->buildProgressBarWidget()Lcom/helpshift/widget/MutableBaseViewState;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    .line 40
    new-instance p1, Lcom/helpshift/widget/MutableBaseViewState;

    invoke-direct {p1}, Lcom/helpshift/widget/MutableBaseViewState;-><init>()V

    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressDescriptionViewState:Lcom/helpshift/widget/MutableBaseViewState;

    .line 41
    new-instance p1, Lcom/helpshift/widget/MutableBaseViewState;

    invoke-direct {p1}, Lcom/helpshift/widget/MutableBaseViewState;-><init>()V

    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->errorViewState:Lcom/helpshift/widget/MutableBaseViewState;

    .line 42
    iget-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->userSetupDM:Lcom/helpshift/account/domainmodel/UserSetupDM;

    invoke-virtual {p1, p0}, Lcom/helpshift/account/domainmodel/UserSetupDM;->registerUserSetupListener(Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;)V

    .line 44
    iget-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {p1}, Lcom/helpshift/common/domain/Domain;->getAuthenticationFailureDM()Lcom/helpshift/account/AuthenticationFailureDM;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/helpshift/account/AuthenticationFailureDM;->registerListener(Lcom/helpshift/account/AuthenticationFailureDM$AuthenticationFailureObserver;)V

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;
    .registers 1

    .line 20
    iget-object p0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->renderer:Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

    return-object p0
.end method

.method static synthetic access$100(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/widget/MutableBaseViewState;
    .registers 1

    .line 20
    iget-object p0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object p0
.end method

.method static synthetic access$200(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/widget/MutableBaseViewState;
    .registers 1

    .line 20
    iget-object p0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->errorViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object p0
.end method

.method static synthetic access$300(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V
    .registers 1

    .line 20
    invoke-direct {p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->showOfflineError()V

    return-void
.end method

.method private buildProgressBarWidget()Lcom/helpshift/widget/MutableBaseViewState;
    .registers 4

    .line 48
    new-instance v0, Lcom/helpshift/widget/MutableBaseViewState;

    invoke-direct {v0}, Lcom/helpshift/widget/MutableBaseViewState;-><init>()V

    .line 49
    iget-object v1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->userSetupDM:Lcom/helpshift/account/domainmodel/UserSetupDM;

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->getState()Lcom/helpshift/account/domainmodel/UserSetupState;

    move-result-object v1

    .line 51
    sget-object v2, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    if-ne v1, v2, :cond_11

    const/4 v1, 0x1

    goto :goto_12

    :cond_11
    const/4 v1, 0x0

    :goto_12
    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    return-object v0
.end method

.method private handleUserSetupComplete()V
    .registers 3

    .line 94
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/usersetup/UserSetupVM$1;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM$1;-><init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method private handleUserSetupState(Lcom/helpshift/account/domainmodel/UserSetupState;)V
    .registers 3

    .line 71
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v0}, Lcom/helpshift/common/platform/Platform;->isOnline()Z

    move-result v0

    if-nez v0, :cond_c

    .line 72
    invoke-virtual {p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->onNetworkUnavailable()V

    return-void

    .line 75
    :cond_c
    sget-object v0, Lcom/helpshift/conversation/usersetup/UserSetupVM$5;->$SwitchMap$com$helpshift$account$domainmodel$UserSetupState:[I

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserSetupState;->ordinal()I

    move-result p1

    aget p1, v0, p1

    const/4 v0, 0x1

    packed-switch p1, :pswitch_data_34

    goto :goto_33

    .line 88
    :pswitch_19
    invoke-direct {p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->handleUserSetupComplete()V

    goto :goto_33

    .line 83
    :pswitch_1d
    iget-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {p1, v0}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 84
    iget-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->errorViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v0, 0x0

    invoke-virtual {p1, v0}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    goto :goto_33

    .line 78
    :pswitch_29
    iget-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressDescriptionViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {p1, v0}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 80
    iget-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {p1, v0}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    :goto_33
    return-void

    :pswitch_data_34
    .packed-switch 0x1
        :pswitch_29
        :pswitch_29
        :pswitch_1d
        :pswitch_19
    .end packed-switch
.end method

.method private showOfflineError()V
    .registers 3

    .line 145
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 146
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressDescriptionViewState:Lcom/helpshift/widget/MutableBaseViewState;

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 147
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->errorViewState:Lcom/helpshift/widget/MutableBaseViewState;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    return-void
.end method


# virtual methods
.method public getDescriptionProgressViewState()Lcom/helpshift/widget/BaseViewState;
    .registers 2

    .line 155
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressDescriptionViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object v0
.end method

.method public getProgressBarViewState()Lcom/helpshift/widget/BaseViewState;
    .registers 2

    .line 151
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->progressBarViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object v0
.end method

.method public getUserOfflineErrorViewState()Lcom/helpshift/widget/BaseViewState;
    .registers 2

    .line 159
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->errorViewState:Lcom/helpshift/widget/MutableBaseViewState;

    return-object v0
.end method

.method public onAuthenticationFailure()V
    .registers 3

    .line 111
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/usersetup/UserSetupVM$2;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM$2;-><init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public onDestroyView()V
    .registers 2

    const/4 v0, 0x0

    .line 66
    iput-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->renderer:Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

    return-void
.end method

.method public onNetworkAvailable()V
    .registers 3

    .line 123
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/usersetup/UserSetupVM$3;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM$3;-><init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public onNetworkUnavailable()V
    .registers 3

    .line 135
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/conversation/usersetup/UserSetupVM$4;

    invoke-direct {v1, p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM$4;-><init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public onResume()V
    .registers 3

    .line 56
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->userSetupDM:Lcom/helpshift/account/domainmodel/UserSetupDM;

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserSetupDM;->getState()Lcom/helpshift/account/domainmodel/UserSetupState;

    move-result-object v0

    .line 57
    sget-object v1, Lcom/helpshift/account/domainmodel/UserSetupState;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSetupState;

    if-ne v0, v1, :cond_e

    .line 58
    invoke-direct {p0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->handleUserSetupComplete()V

    goto :goto_13

    .line 61
    :cond_e
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM;->userSetupDM:Lcom/helpshift/account/domainmodel/UserSetupDM;

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserSetupDM;->startSetup()V

    :goto_13
    return-void
.end method

.method public userSetupStateChanged(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/account/domainmodel/UserSetupState;)V
    .registers 3

    .line 106
    invoke-direct {p0, p2}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->handleUserSetupState(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    return-void
.end method

###### Class com.helpshift.conversation.usersetup.UserSetupVM.AnonymousClass1 (com.helpshift.conversation.usersetup.UserSetupVM$1)
.class Lcom/helpshift/conversation/usersetup/UserSetupVM$1;
.super Lcom/helpshift/common/domain/F;
.source "UserSetupVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/usersetup/UserSetupVM;->handleUserSetupComplete()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V
    .registers 2

    .line 94
    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$1;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 97
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$1;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-static {v0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->access$000(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

    move-result-object v0

    if-eqz v0, :cond_11

    .line 98
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$1;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-static {v0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->access$000(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;->onUserSetupComplete()V

    :cond_11
    return-void
.end method

###### Class com.helpshift.conversation.usersetup.UserSetupVM.AnonymousClass2 (com.helpshift.conversation.usersetup.UserSetupVM$2)
.class Lcom/helpshift/conversation/usersetup/UserSetupVM$2;
.super Lcom/helpshift/common/domain/F;
.source "UserSetupVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/usersetup/UserSetupVM;->onAuthenticationFailure()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V
    .registers 2

    .line 111
    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$2;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 114
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$2;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-static {v0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->access$000(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

    move-result-object v0

    if-eqz v0, :cond_11

    .line 115
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$2;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-static {v0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->access$000(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/conversation/activeconversation/usersetup/UserSetupRenderer;->onAuthenticationFailure()V

    :cond_11
    return-void
.end method

###### Class com.helpshift.conversation.usersetup.UserSetupVM.AnonymousClass3 (com.helpshift.conversation.usersetup.UserSetupVM$3)
.class Lcom/helpshift/conversation/usersetup/UserSetupVM$3;
.super Lcom/helpshift/common/domain/F;
.source "UserSetupVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/usersetup/UserSetupVM;->onNetworkAvailable()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V
    .registers 2

    .line 123
    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$3;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 127
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$3;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-static {v0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->access$100(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/widget/MutableBaseViewState;

    move-result-object v0

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    .line 128
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$3;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-static {v0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->access$200(Lcom/helpshift/conversation/usersetup/UserSetupVM;)Lcom/helpshift/widget/MutableBaseViewState;

    move-result-object v0

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/widget/MutableBaseViewState;->setVisible(Z)V

    return-void
.end method

###### Class com.helpshift.conversation.usersetup.UserSetupVM.AnonymousClass4 (com.helpshift.conversation.usersetup.UserSetupVM$4)
.class Lcom/helpshift/conversation/usersetup/UserSetupVM$4;
.super Lcom/helpshift/common/domain/F;
.source "UserSetupVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/usersetup/UserSetupVM;->onNetworkUnavailable()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V
    .registers 2

    .line 135
    iput-object p1, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$4;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 2

    .line 139
    iget-object v0, p0, Lcom/helpshift/conversation/usersetup/UserSetupVM$4;->this$0:Lcom/helpshift/conversation/usersetup/UserSetupVM;

    invoke-static {v0}, Lcom/helpshift/conversation/usersetup/UserSetupVM;->access$300(Lcom/helpshift/conversation/usersetup/UserSetupVM;)V

    return-void
.end method

###### Class com.helpshift.conversation.usersetup.UserSetupVM.AnonymousClass5 (com.helpshift.conversation.usersetup.UserSetupVM$5)
.class synthetic Lcom/helpshift/conversation/usersetup/UserSetupVM$5;
.super Ljava/lang/Object;
.source "UserSetupVM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/conversation/usersetup/UserSetupVM;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$account$domainmodel$UserSetupState:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 75
    invoke-static {}, Lcom/helpshift/account/domainmodel/UserSetupState;->values()[Lcom/helpshift/account/domainmodel/UserSetupState;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/conversation/usersetup/UserSetupVM$5;->$SwitchMap$com$helpshift$account$domainmodel$UserSetupState:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/conversation/usersetup/UserSetupVM$5;->$SwitchMap$com$helpshift$account$domainmodel$UserSetupState:[I

    sget-object v1, Lcom/helpshift/account/domainmodel/UserSetupState;->NON_STARTED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserSetupState;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/conversation/usersetup/UserSetupVM$5;->$SwitchMap$com$helpshift$account$domainmodel$UserSetupState:[I

    sget-object v1, Lcom/helpshift/account/domainmodel/UserSetupState;->FAILED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserSetupState;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/conversation/usersetup/UserSetupVM$5;->$SwitchMap$com$helpshift$account$domainmodel$UserSetupState:[I

    sget-object v1, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserSetupState;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    :try_start_2a
    sget-object v0, Lcom/helpshift/conversation/usersetup/UserSetupVM$5;->$SwitchMap$com$helpshift$account$domainmodel$UserSetupState:[I

    sget-object v1, Lcom/helpshift/account/domainmodel/UserSetupState;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserSetupState;->ordinal()I

    move-result v1

    const/4 v2, 0x4

    aput v2, v0, v1
    :try_end_35
    .catch Ljava/lang/NoSuchFieldError; {:try_start_2a .. :try_end_35} :catch_35

    :catch_35
    return-void
.end method
