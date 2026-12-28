###### Class com.helpshift.conversation.util.predicate.ConversationPredicates (com.helpshift.conversation.util.predicate.ConversationPredicates)
.class public Lcom/helpshift/conversation/util/predicate/ConversationPredicates;
.super Ljava/lang/Object;
.source "ConversationPredicates.java"


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 10
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static allMessagesAfterLastMessageInDbPredicate(Lcom/helpshift/conversation/activeconversation/ConversationManager;)Lcom/helpshift/util/Predicate;
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/conversation/activeconversation/ConversationManager;",
            ")",
            "Lcom/helpshift/util/Predicate<",
            "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
            ">;"
        }
    .end annotation

    .line 31
    new-instance v0, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$3;

    invoke-direct {v0, p0}, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$3;-><init>(Lcom/helpshift/conversation/activeconversation/ConversationManager;)V

    return-object v0
.end method

.method public static newInProgressConversationPredicate()Lcom/helpshift/util/Predicate;
    .registers 1
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Lcom/helpshift/util/Predicate<",
            "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
            ">;"
        }
    .end annotation

    .line 22
    new-instance v0, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$2;

    invoke-direct {v0}, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$2;-><init>()V

    return-object v0
.end method

.method public static newSyncedConversationPredicate(Lcom/helpshift/conversation/activeconversation/ConversationManager;)Lcom/helpshift/util/Predicate;
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/conversation/activeconversation/ConversationManager;",
            ")",
            "Lcom/helpshift/util/Predicate<",
            "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
            ">;"
        }
    .end annotation

    .line 13
    new-instance v0, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$1;

    invoke-direct {v0, p0}, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$1;-><init>(Lcom/helpshift/conversation/activeconversation/ConversationManager;)V

    return-object v0
.end method

###### Class com.helpshift.conversation.util.predicate.ConversationPredicates.AnonymousClass1 (com.helpshift.conversation.util.predicate.ConversationPredicates$1)
.class final Lcom/helpshift/conversation/util/predicate/ConversationPredicates$1;
.super Ljava/lang/Object;
.source "ConversationPredicates.java"

# interfaces
.implements Lcom/helpshift/util/Predicate;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/util/predicate/ConversationPredicates;->newSyncedConversationPredicate(Lcom/helpshift/conversation/activeconversation/ConversationManager;)Lcom/helpshift/util/Predicate;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Lcom/helpshift/util/Predicate<",
        "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
        ">;"
    }
.end annotation


# instance fields
.field final synthetic val$conversationManager:Lcom/helpshift/conversation/activeconversation/ConversationManager;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/activeconversation/ConversationManager;)V
    .registers 2

    .line 13
    iput-object p1, p0, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$1;->val$conversationManager:Lcom/helpshift/conversation/activeconversation/ConversationManager;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public matches(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z
    .registers 3

    .line 16
    iget-object v0, p0, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$1;->val$conversationManager:Lcom/helpshift/conversation/activeconversation/ConversationManager;

    invoke-virtual {v0, p1}, Lcom/helpshift/conversation/activeconversation/ConversationManager;->isSynced(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z

    move-result p1

    return p1
.end method

.method public bridge synthetic matches(Ljava/lang/Object;)Z
    .registers 2

    .line 13
    check-cast p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;

    invoke-virtual {p0, p1}, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$1;->matches(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z

    move-result p1

    return p1
.end method

###### Class com.helpshift.conversation.util.predicate.ConversationPredicates.AnonymousClass2 (com.helpshift.conversation.util.predicate.ConversationPredicates$2)
.class final Lcom/helpshift/conversation/util/predicate/ConversationPredicates$2;
.super Ljava/lang/Object;
.source "ConversationPredicates.java"

# interfaces
.implements Lcom/helpshift/util/Predicate;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/util/predicate/ConversationPredicates;->newInProgressConversationPredicate()Lcom/helpshift/util/Predicate;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Lcom/helpshift/util/Predicate<",
        "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
        ">;"
    }
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 22
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public matches(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z
    .registers 2

    .line 25
    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isIssueInProgress()Z

    move-result p1

    return p1
.end method

.method public bridge synthetic matches(Ljava/lang/Object;)Z
    .registers 2

    .line 22
    check-cast p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;

    invoke-virtual {p0, p1}, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$2;->matches(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z

    move-result p1

    return p1
.end method

###### Class com.helpshift.conversation.util.predicate.ConversationPredicates.AnonymousClass3 (com.helpshift.conversation.util.predicate.ConversationPredicates$3)
.class final Lcom/helpshift/conversation/util/predicate/ConversationPredicates$3;
.super Ljava/lang/Object;
.source "ConversationPredicates.java"

# interfaces
.implements Lcom/helpshift/util/Predicate;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/conversation/util/predicate/ConversationPredicates;->allMessagesAfterLastMessageInDbPredicate(Lcom/helpshift/conversation/activeconversation/ConversationManager;)Lcom/helpshift/util/Predicate;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Lcom/helpshift/util/Predicate<",
        "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
        ">;"
    }
.end annotation


# instance fields
.field final synthetic val$conversationManager:Lcom/helpshift/conversation/activeconversation/ConversationManager;


# direct methods
.method constructor <init>(Lcom/helpshift/conversation/activeconversation/ConversationManager;)V
    .registers 2

    .line 31
    iput-object p1, p0, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$3;->val$conversationManager:Lcom/helpshift/conversation/activeconversation/ConversationManager;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public matches(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z
    .registers 3

    .line 34
    iget-object v0, p0, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$3;->val$conversationManager:Lcom/helpshift/conversation/activeconversation/ConversationManager;

    invoke-virtual {v0, p1}, Lcom/helpshift/conversation/activeconversation/ConversationManager;->filterMessagesOlderThanLastMessageInDb(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z

    move-result p1

    xor-int/lit8 p1, p1, 0x1

    return p1
.end method

.method public bridge synthetic matches(Ljava/lang/Object;)Z
    .registers 2

    .line 31
    check-cast p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;

    invoke-virtual {p0, p1}, Lcom/helpshift/conversation/util/predicate/ConversationPredicates$3;->matches(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Z

    move-result p1

    return p1
.end method
