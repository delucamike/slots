###### Class com.helpshift.widget.HSBaseObservable (com.helpshift.widget.HSBaseObservable)
.class public abstract Lcom/helpshift/widget/HSBaseObservable;
.super Ljava/lang/Object;
.source "HSBaseObservable.java"


# instance fields
.field private domain:Lcom/helpshift/common/domain/Domain;

.field private viewObserver:Lcom/helpshift/widget/HSObserver;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 11
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/widget/HSBaseObservable;)Lcom/helpshift/widget/HSObserver;
    .registers 1

    .line 11
    iget-object p0, p0, Lcom/helpshift/widget/HSBaseObservable;->viewObserver:Lcom/helpshift/widget/HSObserver;

    return-object p0
.end method


# virtual methods
.method public notifyChange(Ljava/lang/Object;)V
    .registers 4

    .line 45
    iget-object v0, p0, Lcom/helpshift/widget/HSBaseObservable;->viewObserver:Lcom/helpshift/widget/HSObserver;

    if-eqz v0, :cond_12

    iget-object v0, p0, Lcom/helpshift/widget/HSBaseObservable;->domain:Lcom/helpshift/common/domain/Domain;

    if-eqz v0, :cond_12

    .line 46
    iget-object v0, p0, Lcom/helpshift/widget/HSBaseObservable;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/widget/HSBaseObservable$1;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/widget/HSBaseObservable$1;-><init>(Lcom/helpshift/widget/HSBaseObservable;Ljava/lang/Object;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runOnUI(Lcom/helpshift/common/domain/F;)V

    :cond_12
    return-void
.end method

.method protected abstract notifyInitialState()V
.end method

.method public subscribe(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/widget/HSObserver;)V
    .registers 3

    .line 22
    iput-object p1, p0, Lcom/helpshift/widget/HSBaseObservable;->domain:Lcom/helpshift/common/domain/Domain;

    .line 23
    iput-object p2, p0, Lcom/helpshift/widget/HSBaseObservable;->viewObserver:Lcom/helpshift/widget/HSObserver;

    .line 24
    invoke-virtual {p0}, Lcom/helpshift/widget/HSBaseObservable;->notifyInitialState()V

    return-void
.end method

.method public unsubscribe()V
    .registers 2

    const/4 v0, 0x0

    .line 31
    iput-object v0, p0, Lcom/helpshift/widget/HSBaseObservable;->viewObserver:Lcom/helpshift/widget/HSObserver;

    return-void
.end method

###### Class com.helpshift.widget.HSBaseObservable.AnonymousClass1 (com.helpshift.widget.HSBaseObservable$1)
.class Lcom/helpshift/widget/HSBaseObservable$1;
.super Lcom/helpshift/common/domain/F;
.source "HSBaseObservable.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/widget/HSBaseObservable;->notifyChange(Ljava/lang/Object;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/widget/HSBaseObservable;

.field final synthetic val$viewState:Ljava/lang/Object;


# direct methods
.method constructor <init>(Lcom/helpshift/widget/HSBaseObservable;Ljava/lang/Object;)V
    .registers 3

    .line 46
    iput-object p1, p0, Lcom/helpshift/widget/HSBaseObservable$1;->this$0:Lcom/helpshift/widget/HSBaseObservable;

    iput-object p2, p0, Lcom/helpshift/widget/HSBaseObservable$1;->val$viewState:Ljava/lang/Object;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 49
    iget-object v0, p0, Lcom/helpshift/widget/HSBaseObservable$1;->this$0:Lcom/helpshift/widget/HSBaseObservable;

    invoke-static {v0}, Lcom/helpshift/widget/HSBaseObservable;->access$000(Lcom/helpshift/widget/HSBaseObservable;)Lcom/helpshift/widget/HSObserver;

    move-result-object v0

    if-eqz v0, :cond_13

    .line 50
    iget-object v0, p0, Lcom/helpshift/widget/HSBaseObservable$1;->this$0:Lcom/helpshift/widget/HSBaseObservable;

    invoke-static {v0}, Lcom/helpshift/widget/HSBaseObservable;->access$000(Lcom/helpshift/widget/HSBaseObservable;)Lcom/helpshift/widget/HSObserver;

    move-result-object v0

    iget-object v1, p0, Lcom/helpshift/widget/HSBaseObservable$1;->val$viewState:Ljava/lang/Object;

    invoke-interface {v0, v1}, Lcom/helpshift/widget/HSObserver;->onChanged(Ljava/lang/Object;)V

    :cond_13
    return-void
.end method
