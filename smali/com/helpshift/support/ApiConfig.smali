###### Class com.helpshift.support.ApiConfig (com.helpshift.support.ApiConfig)
.class public Lcom/helpshift/support/ApiConfig;
.super Ljava/lang/Object;
.source "ApiConfig.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/ApiConfig$Builder;
    }
.end annotation


# instance fields
.field private final conversationPrefillText:Ljava/lang/String;

.field private final customContactUsFlows:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Lcom/helpshift/support/flows/Flow;",
            ">;"
        }
    .end annotation
.end field

.field private final customIssueFields:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "[",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation
.end field

.field private final customMetadata:Lcom/helpshift/support/Metadata;

.field private final enableContactUs:Ljava/lang/Integer;

.field private final enableFullPrivacy:Z

.field private final enableTypingIndicator:Z

.field private final extras:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;"
        }
    .end annotation
.end field

.field private final gotoConversationAfterContactUs:Z

.field private final hideNameAndEmail:Z

.field private final requireEmail:Z

.field private final showConversationInfoScreen:Z

.field private final showConversationResolutionQuestion:Z

.field private final showSearchOnNewConversation:Z

.field private final toolbarId:I

.field private final withTagsMatching:Lcom/helpshift/support/FaqTagFilter;


# direct methods
.method constructor <init>(Ljava/lang/Integer;ZZZLjava/lang/String;ZZZLjava/util/List;Lcom/helpshift/support/FaqTagFilter;Lcom/helpshift/support/Metadata;IZZLjava/util/Map;Ljava/util/Map;)V
    .registers 19
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/Integer;",
            "ZZZ",
            "Ljava/lang/String;",
            "ZZZ",
            "Ljava/util/List<",
            "Lcom/helpshift/support/flows/Flow;",
            ">;",
            "Lcom/helpshift/support/FaqTagFilter;",
            "Lcom/helpshift/support/Metadata;",
            "IZZ",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "[",
            "Ljava/lang/String;",
            ">;",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;)V"
        }
    .end annotation

    move-object v0, p0

    .line 50
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    move-object v1, p1

    .line 51
    iput-object v1, v0, Lcom/helpshift/support/ApiConfig;->enableContactUs:Ljava/lang/Integer;

    move v1, p2

    .line 52
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->gotoConversationAfterContactUs:Z

    move v1, p3

    .line 53
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->requireEmail:Z

    move v1, p4

    .line 54
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->hideNameAndEmail:Z

    move-object v1, p5

    .line 55
    iput-object v1, v0, Lcom/helpshift/support/ApiConfig;->conversationPrefillText:Ljava/lang/String;

    move v1, p6

    .line 56
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->enableFullPrivacy:Z

    move v1, p7

    .line 57
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->showSearchOnNewConversation:Z

    move v1, p8

    .line 58
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->showConversationResolutionQuestion:Z

    move-object v1, p9

    .line 59
    iput-object v1, v0, Lcom/helpshift/support/ApiConfig;->customContactUsFlows:Ljava/util/List;

    move-object v1, p10

    .line 60
    iput-object v1, v0, Lcom/helpshift/support/ApiConfig;->withTagsMatching:Lcom/helpshift/support/FaqTagFilter;

    move-object v1, p11

    .line 61
    iput-object v1, v0, Lcom/helpshift/support/ApiConfig;->customMetadata:Lcom/helpshift/support/Metadata;

    move v1, p12

    .line 62
    iput v1, v0, Lcom/helpshift/support/ApiConfig;->toolbarId:I

    move v1, p13

    .line 63
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->showConversationInfoScreen:Z

    move/from16 v1, p14

    .line 64
    iput-boolean v1, v0, Lcom/helpshift/support/ApiConfig;->enableTypingIndicator:Z

    move-object/from16 v1, p15

    .line 65
    iput-object v1, v0, Lcom/helpshift/support/ApiConfig;->customIssueFields:Ljava/util/Map;

    move-object/from16 v1, p16

    .line 66
    iput-object v1, v0, Lcom/helpshift/support/ApiConfig;->extras:Ljava/util/Map;

    return-void
.end method


# virtual methods
.method public toMap()Ljava/util/Map;
    .registers 5
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;"
        }
    .end annotation

    .line 73
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    const-string v1, "enableContactUs"

    .line 74
    iget-object v2, p0, Lcom/helpshift/support/ApiConfig;->enableContactUs:Ljava/lang/Integer;

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "gotoConversationAfterContactUs"

    .line 75
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->gotoConversationAfterContactUs:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "requireEmail"

    .line 76
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->requireEmail:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "hideNameAndEmail"

    .line 77
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->hideNameAndEmail:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "enableFullPrivacy"

    .line 78
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->enableFullPrivacy:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "showSearchOnNewConversation"

    .line 79
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->showSearchOnNewConversation:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "showConversationResolutionQuestion"

    .line 80
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->showConversationResolutionQuestion:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "showConversationInfoScreen"

    .line 81
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->showConversationInfoScreen:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    const-string v1, "enableTypingIndicator"

    .line 82
    iget-boolean v2, p0, Lcom/helpshift/support/ApiConfig;->enableTypingIndicator:Z

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 84
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->conversationPrefillText:Ljava/lang/String;

    if-eqz v1, :cond_77

    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->conversationPrefillText:Ljava/lang/String;

    .line 85
    invoke-virtual {v1}, Ljava/lang/String;->length()I

    move-result v1

    if-lez v1, :cond_77

    const-string v1, "conversationPrefillText"

    .line 86
    iget-object v2, p0, Lcom/helpshift/support/ApiConfig;->conversationPrefillText:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 89
    :cond_77
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->customContactUsFlows:Ljava/util/List;

    if-eqz v1, :cond_82

    const-string v1, "customContactUsFlows"

    .line 90
    iget-object v2, p0, Lcom/helpshift/support/ApiConfig;->customContactUsFlows:Ljava/util/List;

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 93
    :cond_82
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->withTagsMatching:Lcom/helpshift/support/FaqTagFilter;

    if-eqz v1, :cond_93

    .line 94
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->withTagsMatching:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v1}, Lcom/helpshift/support/FaqTagFilter;->toMap()Ljava/util/Map;

    move-result-object v1

    if-eqz v1, :cond_93

    const-string v2, "withTagsMatching"

    .line 96
    invoke-interface {v0, v2, v1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 100
    :cond_93
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->customMetadata:Lcom/helpshift/support/Metadata;

    if-eqz v1, :cond_a8

    .line 101
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->customMetadata:Lcom/helpshift/support/Metadata;

    invoke-virtual {v1}, Lcom/helpshift/support/Metadata;->toMap()Ljava/util/Map;

    move-result-object v1

    .line 102
    invoke-interface {v1}, Ljava/util/Map;->size()I

    move-result v2

    if-lez v2, :cond_a8

    const-string v2, "hs-custom-metadata"

    .line 103
    invoke-interface {v0, v2, v1}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 107
    :cond_a8
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->customIssueFields:Ljava/util/Map;

    if-eqz v1, :cond_b3

    const-string v1, "hs-custom-issue-field"

    .line 108
    iget-object v2, p0, Lcom/helpshift/support/ApiConfig;->customIssueFields:Ljava/util/Map;

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 111
    :cond_b3
    iget v1, p0, Lcom/helpshift/support/ApiConfig;->toolbarId:I

    if-eqz v1, :cond_c2

    const-string v1, "toolbarId"

    .line 112
    iget v2, p0, Lcom/helpshift/support/ApiConfig;->toolbarId:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v0, v1, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 115
    :cond_c2
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->extras:Ljava/util/Map;

    if-eqz v1, :cond_ee

    .line 116
    iget-object v1, p0, Lcom/helpshift/support/ApiConfig;->extras:Ljava/util/Map;

    invoke-interface {v1}, Ljava/util/Map;->keySet()Ljava/util/Set;

    move-result-object v1

    invoke-interface {v1}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :cond_d0
    :goto_d0
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_ee

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 117
    iget-object v3, p0, Lcom/helpshift/support/ApiConfig;->extras:Ljava/util/Map;

    invoke-interface {v3, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v3

    if-eqz v3, :cond_d0

    .line 118
    iget-object v3, p0, Lcom/helpshift/support/ApiConfig;->extras:Ljava/util/Map;

    invoke-interface {v3, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v3

    invoke-interface {v0, v2, v3}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    goto :goto_d0

    :cond_ee
    return-object v0
.end method

###### Class com.helpshift.support.ApiConfig.Builder (com.helpshift.support.ApiConfig$Builder)
.class public Lcom/helpshift/support/ApiConfig$Builder;
.super Ljava/lang/Object;
.source "ApiConfig.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/ApiConfig;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Builder"
.end annotation


# instance fields
.field private conversationPrefillText:Ljava/lang/String;

.field private customContactUsFlows:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Lcom/helpshift/support/flows/Flow;",
            ">;"
        }
    .end annotation
.end field

.field private customIssueFields:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "[",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation
.end field

.field private customMetadata:Lcom/helpshift/support/Metadata;

.field private enableContactUs:Ljava/lang/Integer;

.field private enableFullPrivacy:Z

.field private enableTypingIndicator:Z

.field private extras:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;"
        }
    .end annotation
.end field

.field private gotoConversationAfterContactUs:Z

.field private hideNameAndEmail:Z

.field private isGotoConversationAfterContactUsSet:Z

.field private requireEmail:Z

.field private showConversationInfoScreen:Z

.field private showConversationResolutionQuestion:Z

.field private showSearchOnNewConversation:Z

.field private toolbarId:I

.field private withTagsMatching:Lcom/helpshift/support/FaqTagFilter;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 154
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 130
    sget-object v0, Lcom/helpshift/support/Support$EnableContactUs;->ALWAYS:Ljava/lang/Integer;

    iput-object v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->enableContactUs:Ljava/lang/Integer;

    const/4 v0, 0x0

    .line 131
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->gotoConversationAfterContactUs:Z

    .line 132
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->requireEmail:Z

    .line 133
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->hideNameAndEmail:Z

    .line 135
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->enableFullPrivacy:Z

    .line 136
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->showSearchOnNewConversation:Z

    .line 137
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->showConversationResolutionQuestion:Z

    .line 142
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->showConversationInfoScreen:Z

    .line 144
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->isGotoConversationAfterContactUsSet:Z

    .line 145
    iput-boolean v0, p0, Lcom/helpshift/support/ApiConfig$Builder;->enableTypingIndicator:Z

    return-void
.end method


# virtual methods
.method public build()Lcom/helpshift/support/ApiConfig;
    .registers 21

    move-object/from16 v0, p0

    .line 420
    new-instance v18, Lcom/helpshift/support/ApiConfig;

    move-object/from16 v1, v18

    iget-object v2, v0, Lcom/helpshift/support/ApiConfig$Builder;->enableContactUs:Ljava/lang/Integer;

    iget-boolean v3, v0, Lcom/helpshift/support/ApiConfig$Builder;->gotoConversationAfterContactUs:Z

    iget-boolean v4, v0, Lcom/helpshift/support/ApiConfig$Builder;->requireEmail:Z

    iget-boolean v5, v0, Lcom/helpshift/support/ApiConfig$Builder;->hideNameAndEmail:Z

    iget-object v6, v0, Lcom/helpshift/support/ApiConfig$Builder;->conversationPrefillText:Ljava/lang/String;

    iget-boolean v7, v0, Lcom/helpshift/support/ApiConfig$Builder;->enableFullPrivacy:Z

    iget-boolean v8, v0, Lcom/helpshift/support/ApiConfig$Builder;->showSearchOnNewConversation:Z

    iget-boolean v9, v0, Lcom/helpshift/support/ApiConfig$Builder;->showConversationResolutionQuestion:Z

    iget-object v10, v0, Lcom/helpshift/support/ApiConfig$Builder;->customContactUsFlows:Ljava/util/List;

    iget-object v11, v0, Lcom/helpshift/support/ApiConfig$Builder;->withTagsMatching:Lcom/helpshift/support/FaqTagFilter;

    iget-object v12, v0, Lcom/helpshift/support/ApiConfig$Builder;->customMetadata:Lcom/helpshift/support/Metadata;

    iget v13, v0, Lcom/helpshift/support/ApiConfig$Builder;->toolbarId:I

    iget-boolean v14, v0, Lcom/helpshift/support/ApiConfig$Builder;->showConversationInfoScreen:Z

    iget-boolean v15, v0, Lcom/helpshift/support/ApiConfig$Builder;->enableTypingIndicator:Z

    move-object/from16 v19, v1

    iget-object v1, v0, Lcom/helpshift/support/ApiConfig$Builder;->customIssueFields:Ljava/util/Map;

    move-object/from16 v16, v1

    iget-object v1, v0, Lcom/helpshift/support/ApiConfig$Builder;->extras:Ljava/util/Map;

    move-object/from16 v17, v1

    move-object/from16 v1, v19

    invoke-direct/range {v1 .. v17}, Lcom/helpshift/support/ApiConfig;-><init>(Ljava/lang/Integer;ZZZLjava/lang/String;ZZZLjava/util/List;Lcom/helpshift/support/FaqTagFilter;Lcom/helpshift/support/Metadata;IZZLjava/util/Map;Ljava/util/Map;)V

    return-object v18
.end method

.method public setConversationPrefillText(Ljava/lang/String;)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2

    .line 241
    iput-object p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->conversationPrefillText:Ljava/lang/String;

    return-object p0
.end method

.method public setCustomContactUsFlows(Ljava/util/List;)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List<",
            "Lcom/helpshift/support/flows/Flow;",
            ">;)",
            "Lcom/helpshift/support/ApiConfig$Builder;"
        }
    .end annotation

    .line 315
    iput-object p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->customContactUsFlows:Ljava/util/List;

    return-object p0
.end method

.method public setCustomIssueFields(Ljava/util/Map;)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "[",
            "Ljava/lang/String;",
            ">;)",
            "Lcom/helpshift/support/ApiConfig$Builder;"
        }
    .end annotation

    .line 404
    iput-object p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->customIssueFields:Ljava/util/Map;

    return-object p0
.end method

.method public setCustomMetadata(Lcom/helpshift/support/Metadata;)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2

    .line 349
    iput-object p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->customMetadata:Lcom/helpshift/support/Metadata;

    return-object p0
.end method

.method public setEnableContactUs(Ljava/lang/Integer;)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 3

    if-eqz p1, :cond_c

    .line 167
    sget-object v0, Lcom/helpshift/support/Support$EnableContactUs;->valueSet:Ljava/util/HashSet;

    .line 168
    invoke-virtual {v0, p1}, Ljava/util/HashSet;->contains(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_c

    .line 169
    iput-object p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->enableContactUs:Ljava/lang/Integer;

    :cond_c
    return-object p0
.end method

.method public setEnableFullPrivacy(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2

    .line 256
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->enableFullPrivacy:Z

    return-object p0
.end method

.method public setEnableTypingIndicator(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation runtime Ljava/lang/Deprecated;
    .end annotation

    .line 393
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->enableTypingIndicator:Z

    return-object p0
.end method

.method public setExtras(Ljava/util/Map;)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;)",
            "Lcom/helpshift/support/ApiConfig$Builder;"
        }
    .end annotation

    .line 409
    iput-object p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->extras:Ljava/util/Map;

    return-object p0
.end method

.method public setGotoConversationAfterContactUs(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation runtime Ljava/lang/Deprecated;
    .end annotation

    .line 189
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->gotoConversationAfterContactUs:Z

    const/4 p1, 0x1

    .line 190
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->isGotoConversationAfterContactUsSet:Z

    return-object p0
.end method

.method public setHideNameAndEmail(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation runtime Ljava/lang/Deprecated;
    .end annotation

    .line 227
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->hideNameAndEmail:Z

    return-object p0
.end method

.method public setRequireEmail(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation runtime Ljava/lang/Deprecated;
    .end annotation

    .line 208
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->requireEmail:Z

    return-object p0
.end method

.method public setShowConversationInfoScreen(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2

    .line 375
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->showConversationInfoScreen:Z

    return-object p0
.end method

.method public setShowConversationResolutionQuestion(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation runtime Ljava/lang/Deprecated;
    .end annotation

    .line 296
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->showConversationResolutionQuestion:Z

    return-object p0
.end method

.method public setShowSearchOnNewConversation(Z)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2
    .annotation runtime Ljava/lang/Deprecated;
    .end annotation

    .line 277
    iput-boolean p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->showSearchOnNewConversation:Z

    return-object p0
.end method

.method public setToolbarId(I)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2

    .line 361
    iput p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->toolbarId:I

    return-object p0
.end method

.method public setWithTagsMatching(Lcom/helpshift/support/FaqTagFilter;)Lcom/helpshift/support/ApiConfig$Builder;
    .registers 2

    .line 337
    iput-object p1, p0, Lcom/helpshift/support/ApiConfig$Builder;->withTagsMatching:Lcom/helpshift/support/FaqTagFilter;

    return-object p0
.end method
