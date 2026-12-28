###### Class com.helpshift.configuration.dto.RootApiConfig (com.helpshift.configuration.dto.RootApiConfig)
.class public Lcom/helpshift/configuration/dto/RootApiConfig;
.super Ljava/lang/Object;
.source "RootApiConfig.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;,
        Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;
    }
.end annotation


# instance fields
.field public final conversationPrefillText:Ljava/lang/String;

.field public final enableContactUs:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

.field public final enableDefaultConversationalFiling:Ljava/lang/Boolean;

.field public final enableFullPrivacy:Ljava/lang/Boolean;

.field public final enableTypingIndicator:Ljava/lang/Boolean;

.field public final gotoConversationAfterContactUs:Ljava/lang/Boolean;

.field public final hideNameAndEmail:Ljava/lang/Boolean;

.field public final initialUserMessageToAutoSend:Ljava/lang/String;

.field public final requireEmail:Ljava/lang/Boolean;

.field public final showConversationInfoScreen:Ljava/lang/Boolean;

.field public final showConversationResolutionQuestion:Ljava/lang/Boolean;

.field public final showSearchOnNewConversation:Ljava/lang/Boolean;


# direct methods
.method public constructor <init>(Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;Ljava/lang/String;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/String;)V
    .registers 13

    .line 34
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 35
    iput-object p7, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->enableContactUs:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    .line 36
    iput-object p1, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->gotoConversationAfterContactUs:Ljava/lang/Boolean;

    .line 37
    iput-object p2, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->requireEmail:Ljava/lang/Boolean;

    .line 38
    iput-object p3, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->hideNameAndEmail:Ljava/lang/Boolean;

    .line 39
    iput-object p8, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->conversationPrefillText:Ljava/lang/String;

    .line 40
    iput-object p4, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->enableFullPrivacy:Ljava/lang/Boolean;

    .line 41
    iput-object p5, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->showSearchOnNewConversation:Ljava/lang/Boolean;

    .line 42
    iput-object p6, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->showConversationResolutionQuestion:Ljava/lang/Boolean;

    .line 43
    iput-object p9, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->showConversationInfoScreen:Ljava/lang/Boolean;

    .line 44
    iput-object p10, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->enableTypingIndicator:Ljava/lang/Boolean;

    .line 45
    iput-object p11, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->enableDefaultConversationalFiling:Ljava/lang/Boolean;

    .line 46
    iput-object p12, p0, Lcom/helpshift/configuration/dto/RootApiConfig;->initialUserMessageToAutoSend:Ljava/lang/String;

    return-void
.end method

###### Class com.helpshift.configuration.dto.RootApiConfig.EnableContactUs (com.helpshift.configuration.dto.RootApiConfig$EnableContactUs)
.class public final enum Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;
.super Ljava/lang/Enum;
.source "RootApiConfig.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/configuration/dto/RootApiConfig;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "EnableContactUs"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

.field public static final enum AFTER_MARKING_ANSWER_UNHELPFUL:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

.field public static final enum AFTER_VIEWING_FAQS:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

.field public static final enum ALWAYS:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

.field public static final enum NEVER:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;


# instance fields
.field private final value:I


# direct methods
.method static constructor <clinit>()V
    .registers 6

    .line 50
    new-instance v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    const-string v1, "ALWAYS"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2, v2}, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->ALWAYS:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    .line 51
    new-instance v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    const-string v1, "NEVER"

    const/4 v3, 0x1

    invoke-direct {v0, v1, v3, v3}, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->NEVER:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    .line 52
    new-instance v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    const-string v1, "AFTER_VIEWING_FAQS"

    const/4 v4, 0x2

    invoke-direct {v0, v1, v4, v4}, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->AFTER_VIEWING_FAQS:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    .line 53
    new-instance v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    const-string v1, "AFTER_MARKING_ANSWER_UNHELPFUL"

    const/4 v5, 0x3

    invoke-direct {v0, v1, v5, v5}, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;-><init>(Ljava/lang/String;II)V

    sput-object v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->AFTER_MARKING_ANSWER_UNHELPFUL:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    const/4 v0, 0x4

    .line 49
    new-array v0, v0, [Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    sget-object v1, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->ALWAYS:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    aput-object v1, v0, v2

    sget-object v1, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->NEVER:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    aput-object v1, v0, v3

    sget-object v1, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->AFTER_VIEWING_FAQS:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    aput-object v1, v0, v4

    sget-object v1, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->AFTER_MARKING_ANSWER_UNHELPFUL:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    aput-object v1, v0, v5

    sput-object v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->$VALUES:[Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;II)V
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(I)V"
        }
    .end annotation

    .line 57
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 58
    iput p3, p0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->value:I

    return-void
.end method

.method public static fromInt(I)Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;
    .registers 6

    .line 62
    invoke-static {}, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->values()[Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    move-result-object v0

    array-length v1, v0

    const/4 v2, 0x0

    :goto_6
    if-ge v2, v1, :cond_14

    aget-object v3, v0, v2

    .line 63
    invoke-virtual {v3}, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->getValue()I

    move-result v4

    if-ne v4, p0, :cond_11

    return-object v3

    :cond_11
    add-int/lit8 v2, v2, 0x1

    goto :goto_6

    :cond_14
    const/4 p0, 0x0

    return-object p0
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;
    .registers 2

    .line 49
    const-class v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    return-object p0
.end method

.method public static values()[Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;
    .registers 1

    .line 49
    sget-object v0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->$VALUES:[Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    invoke-virtual {v0}, [Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    return-object v0
.end method


# virtual methods
.method public getValue()I
    .registers 2

    .line 71
    iget v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->value:I

    return v0
.end method

###### Class com.helpshift.configuration.dto.RootApiConfig.RootApiConfigBuilder (com.helpshift.configuration.dto.RootApiConfig$RootApiConfigBuilder)
.class public Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;
.super Ljava/lang/Object;
.source "RootApiConfig.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/configuration/dto/RootApiConfig;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "RootApiConfigBuilder"
.end annotation


# instance fields
.field private conversationPrefillText:Ljava/lang/String;

.field private enableContactUs:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

.field private enableDefaultConversationalFiling:Ljava/lang/Boolean;

.field private enableFullPrivacy:Ljava/lang/Boolean;

.field private enableTypingIndicator:Ljava/lang/Boolean;

.field private gotoConversationAfterContactUs:Ljava/lang/Boolean;

.field private hideNameAndEmail:Ljava/lang/Boolean;

.field private initialUserMessageToAutoSend:Ljava/lang/String;

.field private requireEmail:Ljava/lang/Boolean;

.field private showConversationInfoScreen:Ljava/lang/Boolean;

.field private showConversationResolutionQuestion:Ljava/lang/Boolean;

.field private showSearchOnNewConversation:Ljava/lang/Boolean;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 75
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const-string v0, ""

    .line 83
    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->conversationPrefillText:Ljava/lang/String;

    const-string v0, ""

    .line 87
    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public applyMap(Ljava/util/Map;)Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;
    .registers 5
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/Object;",
            ">;)",
            "Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;"
        }
    .end annotation

    const-string v0, "enableContactUs"

    .line 92
    const-class v1, Ljava/lang/Integer;

    const/4 v2, 0x0

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Integer;

    if-eqz v0, :cond_17

    .line 94
    invoke-virtual {v0}, Ljava/lang/Integer;->intValue()I

    move-result v0

    invoke-static {v0}, Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;->fromInt(I)Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableContactUs:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    :cond_17
    const-string v0, ""

    const-string v1, "gotoConversationAfterContactUs"

    .line 98
    invoke-interface {p1, v1}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_24

    const-string v0, "gotoConversationAfterContactUs"

    goto :goto_2e

    :cond_24
    const-string v1, "gotoCoversationAfterContactUs"

    .line 101
    invoke-interface {p1, v1}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_2e

    const-string v0, "gotoCoversationAfterContactUs"

    .line 105
    :cond_2e
    :goto_2e
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->gotoConversationAfterContactUs:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->gotoConversationAfterContactUs:Ljava/lang/Boolean;

    const-string v0, "requireEmail"

    .line 109
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->requireEmail:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->requireEmail:Ljava/lang/Boolean;

    const-string v0, "hideNameAndEmail"

    .line 111
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->hideNameAndEmail:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->hideNameAndEmail:Ljava/lang/Boolean;

    const-string v0, "enableFullPrivacy"

    .line 113
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableFullPrivacy:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableFullPrivacy:Ljava/lang/Boolean;

    const-string v0, "showSearchOnNewConversation"

    .line 115
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showSearchOnNewConversation:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showSearchOnNewConversation:Ljava/lang/Boolean;

    const-string v0, "showConversationResolutionQuestion"

    .line 118
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showConversationResolutionQuestion:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showConversationResolutionQuestion:Ljava/lang/Boolean;

    const-string v0, "conversationPrefillText"

    .line 121
    const-class v1, Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->conversationPrefillText:Ljava/lang/String;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->conversationPrefillText:Ljava/lang/String;

    .line 124
    iget-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->conversationPrefillText:Ljava/lang/String;

    invoke-static {v0}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_9a

    const-string v0, ""

    .line 125
    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->conversationPrefillText:Ljava/lang/String;

    :cond_9a
    const-string v0, "showConversationInfoScreen"

    .line 128
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showConversationInfoScreen:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showConversationInfoScreen:Ljava/lang/Boolean;

    const-string v0, "enableTypingIndicator"

    .line 131
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableTypingIndicator:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableTypingIndicator:Ljava/lang/Boolean;

    const-string v0, "enableDefaultConversationalFiling"

    .line 134
    const-class v1, Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableDefaultConversationalFiling:Ljava/lang/Boolean;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Boolean;

    iput-object v0, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableDefaultConversationalFiling:Ljava/lang/Boolean;

    const-string v0, "initialUserMessage"

    .line 138
    const-class v1, Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    invoke-static {p1, v0, v1, v2}, Lcom/helpshift/common/util/MapUtil;->getValue(Ljava/util/Map;Ljava/lang/String;Ljava/lang/Class;Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Ljava/lang/String;

    iput-object p1, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    .line 141
    iget-object p1, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    invoke-virtual {p1}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    .line 142
    iget-object p1, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    invoke-static {p1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result p1

    if-eqz p1, :cond_e6

    const-string p1, ""

    .line 143
    iput-object p1, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    :cond_e6
    return-object p0
.end method

.method public build()Lcom/helpshift/configuration/dto/RootApiConfig;
    .registers 15

    .line 150
    new-instance v13, Lcom/helpshift/configuration/dto/RootApiConfig;

    iget-object v1, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->gotoConversationAfterContactUs:Ljava/lang/Boolean;

    iget-object v2, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->requireEmail:Ljava/lang/Boolean;

    iget-object v3, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->hideNameAndEmail:Ljava/lang/Boolean;

    iget-object v4, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableFullPrivacy:Ljava/lang/Boolean;

    iget-object v5, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showSearchOnNewConversation:Ljava/lang/Boolean;

    iget-object v6, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showConversationResolutionQuestion:Ljava/lang/Boolean;

    iget-object v7, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableContactUs:Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;

    iget-object v8, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->conversationPrefillText:Ljava/lang/String;

    iget-object v9, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->showConversationInfoScreen:Ljava/lang/Boolean;

    iget-object v10, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableTypingIndicator:Ljava/lang/Boolean;

    iget-object v11, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->enableDefaultConversationalFiling:Ljava/lang/Boolean;

    iget-object v12, p0, Lcom/helpshift/configuration/dto/RootApiConfig$RootApiConfigBuilder;->initialUserMessageToAutoSend:Ljava/lang/String;

    move-object v0, v13

    invoke-direct/range {v0 .. v12}, Lcom/helpshift/configuration/dto/RootApiConfig;-><init>(Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Lcom/helpshift/configuration/dto/RootApiConfig$EnableContactUs;Ljava/lang/String;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/Boolean;Ljava/lang/String;)V

    return-object v13
.end method
