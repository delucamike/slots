###### Class com.helpshift.support.conversations.HSRecyclerViewScrollListener (com.helpshift.support.conversations.HSRecyclerViewScrollListener)
.class public Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;
.super Landroid/support/v7/widget/RecyclerView$OnScrollListener;
.source "HSRecyclerViewScrollListener.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;
    }
.end annotation


# instance fields
.field private final callback:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;

.field private isScrollStateChangeHandled:Z

.field private final uiHandler:Landroid/os/Handler;


# direct methods
.method public constructor <init>(Landroid/os/Handler;Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;)V
    .registers 4

    .line 33
    invoke-direct {p0}, Landroid/support/v7/widget/RecyclerView$OnScrollListener;-><init>()V

    const/4 v0, 0x0

    .line 30
    iput-boolean v0, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->isScrollStateChangeHandled:Z

    .line 34
    iput-object p1, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->uiHandler:Landroid/os/Handler;

    .line 35
    iput-object p2, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->callback:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;
    .registers 1

    .line 16
    iget-object p0, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->callback:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;

    return-object p0
.end method

.method private computeAndNotifyCallback(Landroid/support/v7/widget/RecyclerView;)V
    .registers 7

    .line 86
    invoke-virtual {p1}, Landroid/support/v7/widget/RecyclerView;->getLayoutManager()Landroid/support/v7/widget/RecyclerView$LayoutManager;

    move-result-object v0

    const/4 v1, -0x1

    const/4 v2, 0x1

    if-eqz v0, :cond_24

    .line 95
    invoke-virtual {v0}, Landroid/support/v7/widget/RecyclerView$LayoutManager;->getItemCount()I

    move-result v3

    .line 96
    invoke-virtual {v0}, Landroid/support/v7/widget/RecyclerView$LayoutManager;->getChildCount()I

    move-result v4

    if-lez v4, :cond_24

    sub-int/2addr v4, v2

    .line 100
    invoke-virtual {v0, v4}, Landroid/support/v7/widget/RecyclerView$LayoutManager;->getChildAt(I)Landroid/view/View;

    move-result-object v4

    if-eqz v4, :cond_24

    .line 103
    invoke-virtual {v0, v4}, Landroid/support/v7/widget/RecyclerView$LayoutManager;->getPosition(Landroid/view/View;)I

    move-result v0

    add-int/lit8 v4, v0, 0x1

    if-eq v0, v1, :cond_24

    if-eq v3, v4, :cond_24

    const/4 v2, 0x0

    .line 117
    :cond_24
    invoke-virtual {p1, v1}, Landroid/support/v7/widget/RecyclerView;->canScrollVertically(I)Z

    move-result p1

    if-nez p1, :cond_34

    .line 129
    iget-object p1, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->uiHandler:Landroid/os/Handler;

    new-instance v0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$1;

    invoke-direct {v0, p0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$1;-><init>(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)V

    invoke-virtual {p1, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    :cond_34
    if-eqz v2, :cond_40

    .line 142
    iget-object p1, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->uiHandler:Landroid/os/Handler;

    new-instance v0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$2;

    invoke-direct {v0, p0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$2;-><init>(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)V

    invoke-virtual {p1, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    :cond_40
    if-nez v2, :cond_4c

    .line 154
    iget-object p1, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->uiHandler:Landroid/os/Handler;

    new-instance v0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$3;

    invoke-direct {v0, p0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$3;-><init>(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)V

    invoke-virtual {p1, v0}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    :cond_4c
    return-void
.end method


# virtual methods
.method public onScrollStateChanged(Landroid/support/v7/widget/RecyclerView;I)V
    .registers 4

    const/4 v0, 0x0

    .line 50
    iput-boolean v0, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->isScrollStateChangeHandled:Z

    if-nez p2, :cond_8

    .line 57
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->computeAndNotifyCallback(Landroid/support/v7/widget/RecyclerView;)V

    :cond_8
    return-void
.end method

.method public onScrolled(Landroid/support/v7/widget/RecyclerView;II)V
    .registers 4

    .line 77
    iget-boolean p2, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->isScrollStateChangeHandled:Z

    if-eqz p2, :cond_b

    invoke-virtual {p1}, Landroid/support/v7/widget/RecyclerView;->getScrollState()I

    move-result p2

    if-eqz p2, :cond_b

    return-void

    :cond_b
    const/4 p2, 0x1

    .line 81
    iput-boolean p2, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->isScrollStateChangeHandled:Z

    .line 82
    invoke-direct {p0, p1}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->computeAndNotifyCallback(Landroid/support/v7/widget/RecyclerView;)V

    return-void
.end method

###### Class com.helpshift.support.conversations.HSRecyclerViewScrollListener.AnonymousClass1 (com.helpshift.support.conversations.HSRecyclerViewScrollListener$1)
.class Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$1;
.super Ljava/lang/Object;
.source "HSRecyclerViewScrollListener.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->computeAndNotifyCallback(Landroid/support/v7/widget/RecyclerView;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)V
    .registers 2

    .line 129
    iput-object p1, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$1;->this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 2

    .line 132
    iget-object v0, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$1;->this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;

    invoke-static {v0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->access$000(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;->onScrolledToTop()V

    return-void
.end method

###### Class com.helpshift.support.conversations.HSRecyclerViewScrollListener.AnonymousClass2 (com.helpshift.support.conversations.HSRecyclerViewScrollListener$2)
.class Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$2;
.super Ljava/lang/Object;
.source "HSRecyclerViewScrollListener.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->computeAndNotifyCallback(Landroid/support/v7/widget/RecyclerView;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)V
    .registers 2

    .line 142
    iput-object p1, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$2;->this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 2

    .line 145
    iget-object v0, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$2;->this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;

    invoke-static {v0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->access$000(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;->onScrolledToBottom()V

    return-void
.end method

###### Class com.helpshift.support.conversations.HSRecyclerViewScrollListener.AnonymousClass3 (com.helpshift.support.conversations.HSRecyclerViewScrollListener$3)
.class Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$3;
.super Ljava/lang/Object;
.source "HSRecyclerViewScrollListener.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->computeAndNotifyCallback(Landroid/support/v7/widget/RecyclerView;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)V
    .registers 2

    .line 154
    iput-object p1, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$3;->this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 2

    .line 157
    iget-object v0, p0, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$3;->this$0:Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;

    invoke-static {v0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;->access$000(Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;)Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;->onScrolling()V

    return-void
.end method

###### Class com.helpshift.support.conversations.HSRecyclerViewScrollListener.RecyclerViewScrollCallback (com.helpshift.support.conversations.HSRecyclerViewScrollListener$RecyclerViewScrollCallback)
.class interface abstract Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener$RecyclerViewScrollCallback;
.super Ljava/lang/Object;
.source "HSRecyclerViewScrollListener.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/conversations/HSRecyclerViewScrollListener;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x608
    name = "RecyclerViewScrollCallback"
.end annotation


# virtual methods
.method public abstract onScrolledToBottom()V
.end method

.method public abstract onScrolledToTop()V
.end method

.method public abstract onScrolling()V
.end method
