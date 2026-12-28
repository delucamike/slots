###### Class com.helpshift.conversation.activeconversation.message.input.OptionInput (com.helpshift.conversation.activeconversation.message.input.OptionInput)
.class public Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;
.super Lcom/helpshift/conversation/activeconversation/message/input/Input;
.source "OptionInput.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;,
        Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;
    }
.end annotation


# instance fields
.field public final options:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;",
            ">;"
        }
    .end annotation
.end field

.field public final type:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;


# direct methods
.method public constructor <init>(Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;Ljava/util/List;Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;)V
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/String;",
            "Z",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;",
            ">;",
            "Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;",
            ")V"
        }
    .end annotation

    .line 14
    invoke-direct {p0, p1, p2, p3, p4}, Lcom/helpshift/conversation/activeconversation/message/input/Input;-><init>(Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;)V

    .line 15
    iput-object p5, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->options:Ljava/util/List;

    .line 16
    iput-object p6, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->type:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-void
.end method

###### Class com.helpshift.conversation.activeconversation.message.input.OptionInput.Option (com.helpshift.conversation.activeconversation.message.input.OptionInput$Option)
.class public Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;
.super Ljava/lang/Object;
.source "OptionInput.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Option"
.end annotation


# instance fields
.field public final jsonData:Ljava/lang/String;

.field public final title:Ljava/lang/String;


# direct methods
.method public constructor <init>(Ljava/lang/String;Ljava/lang/String;)V
    .registers 3

    .line 24
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 25
    iput-object p1, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->title:Ljava/lang/String;

    .line 26
    iput-object p2, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->jsonData:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .registers 5

    .line 37
    instance-of v0, p1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;

    const/4 v1, 0x0

    if-nez v0, :cond_6

    return v1

    .line 41
    :cond_6
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;

    .line 43
    iget-object v0, p1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->title:Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->title:Ljava/lang/String;

    invoke-virtual {v0, v2}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1d

    iget-object p1, p1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->jsonData:Ljava/lang/String;

    iget-object v0, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->jsonData:Ljava/lang/String;

    invoke-virtual {p1, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_1d

    const/4 v1, 0x1

    :cond_1d
    return v1
.end method

###### Class com.helpshift.conversation.activeconversation.message.input.OptionInput.Type (com.helpshift.conversation.activeconversation.message.input.OptionInput$Type)
.class public final enum Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;
.super Ljava/lang/Enum;
.source "OptionInput.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "Type"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

.field public static final enum PICKER:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

.field public static final enum PILL:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;


# instance fields
.field private final optionInputType:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .registers 5

    .line 48
    new-instance v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    const-string v1, "PILL"

    const-string v2, "pill"

    const/4 v3, 0x0

    invoke-direct {v0, v1, v3, v2}, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;-><init>(Ljava/lang/String;ILjava/lang/String;)V

    sput-object v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PILL:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    .line 49
    new-instance v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    const-string v1, "PICKER"

    const-string v2, "picker"

    const/4 v4, 0x1

    invoke-direct {v0, v1, v4, v2}, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;-><init>(Ljava/lang/String;ILjava/lang/String;)V

    sput-object v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PICKER:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    const/4 v0, 0x2

    .line 47
    new-array v0, v0, [Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PILL:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    aput-object v1, v0, v3

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PICKER:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    aput-object v1, v0, v4

    sput-object v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->$VALUES:[Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;ILjava/lang/String;)V
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/String;",
            ")V"
        }
    .end annotation

    .line 52
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    .line 53
    iput-object p3, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->optionInputType:Ljava/lang/String;

    return-void
.end method

.method public static getType(Ljava/lang/String;I)Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;
    .registers 3

    const-string v0, "pill"

    .line 66
    invoke-virtual {v0, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_b

    .line 67
    sget-object p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PILL:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-object p0

    :cond_b
    const-string v0, "picker"

    .line 69
    invoke-virtual {v0, p0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result p0

    if-eqz p0, :cond_16

    .line 70
    sget-object p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PICKER:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-object p0

    :cond_16
    const/4 p0, 0x5

    if-gt p1, p0, :cond_1c

    .line 74
    sget-object p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PILL:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-object p0

    .line 77
    :cond_1c
    sget-object p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->PICKER:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-object p0
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;
    .registers 2

    .line 47
    const-class v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-object p0
.end method

.method public static values()[Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;
    .registers 1

    .line 47
    sget-object v0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->$VALUES:[Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    invoke-virtual {v0}, [Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    return-object v0
.end method


# virtual methods
.method public toString()Ljava/lang/String;
    .registers 2
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    .line 59
    iget-object v0, p0, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->optionInputType:Ljava/lang/String;

    return-object v0
.end method
