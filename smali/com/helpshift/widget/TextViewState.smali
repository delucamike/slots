###### Class com.helpshift.widget.TextViewState (com.helpshift.widget.TextViewState)
.class public Lcom/helpshift/widget/TextViewState;
.super Lcom/helpshift/widget/HSBaseObservable;
.source "TextViewState.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/widget/TextViewState$TextViewStatesError;
    }
.end annotation


# static fields
.field public static final specialCharactersPattern:Ljava/util/regex/Pattern;


# instance fields
.field protected error:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

.field private isRequired:Z

.field protected text:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .registers 1

    const-string v0, "\\W+"

    .line 15
    invoke-static {v0}, Ljava/util/regex/Pattern;->compile(Ljava/lang/String;)Ljava/util/regex/Pattern;

    move-result-object v0

    sput-object v0, Lcom/helpshift/widget/TextViewState;->specialCharactersPattern:Ljava/util/regex/Pattern;

    return-void
.end method

.method protected constructor <init>(Z)V
    .registers 2

    .line 11
    invoke-direct {p0}, Lcom/helpshift/widget/HSBaseObservable;-><init>()V

    .line 12
    iput-boolean p1, p0, Lcom/helpshift/widget/TextViewState;->isRequired:Z

    return-void
.end method


# virtual methods
.method public getError()Lcom/helpshift/widget/TextViewState$TextViewStatesError;
    .registers 2

    .line 18
    iget-object v0, p0, Lcom/helpshift/widget/TextViewState;->error:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0
.end method

.method public getText()Ljava/lang/String;
    .registers 2

    .line 22
    iget-object v0, p0, Lcom/helpshift/widget/TextViewState;->text:Ljava/lang/String;

    if-nez v0, :cond_7

    const-string v0, ""

    goto :goto_d

    :cond_7
    iget-object v0, p0, Lcom/helpshift/widget/TextViewState;->text:Ljava/lang/String;

    invoke-virtual {v0}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object v0

    :goto_d
    return-object v0
.end method

.method public isRequired()Z
    .registers 2

    .line 26
    iget-boolean v0, p0, Lcom/helpshift/widget/TextViewState;->isRequired:Z

    return v0
.end method

.method protected notifyInitialState()V
    .registers 1

    .line 31
    invoke-virtual {p0, p0}, Lcom/helpshift/widget/TextViewState;->notifyChange(Ljava/lang/Object;)V

    return-void
.end method

###### Class com.helpshift.widget.TextViewState.TextViewStatesError (com.helpshift.widget.TextViewState$TextViewStatesError)
.class public final enum Lcom/helpshift/widget/TextViewState$TextViewStatesError;
.super Ljava/lang/Enum;
.source "TextViewState.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/widget/TextViewState;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "TextViewStatesError"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/helpshift/widget/TextViewState$TextViewStatesError;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/helpshift/widget/TextViewState$TextViewStatesError;

.field public static final enum EMPTY:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

.field public static final enum INVALID_EMAIL:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

.field public static final enum LESS_THAN_MINIMUM_LENGTH:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

.field public static final enum ONLY_SPECIAL_CHARACTERS:Lcom/helpshift/widget/TextViewState$TextViewStatesError;


# direct methods
.method static constructor <clinit>()V
    .registers 6

    .line 35
    new-instance v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    const-string v1, "EMPTY"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/helpshift/widget/TextViewState$TextViewStatesError;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->EMPTY:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    .line 36
    new-instance v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    const-string v1, "LESS_THAN_MINIMUM_LENGTH"

    const/4 v3, 0x1

    invoke-direct {v0, v1, v3}, Lcom/helpshift/widget/TextViewState$TextViewStatesError;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->LESS_THAN_MINIMUM_LENGTH:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    .line 37
    new-instance v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    const-string v1, "ONLY_SPECIAL_CHARACTERS"

    const/4 v4, 0x2

    invoke-direct {v0, v1, v4}, Lcom/helpshift/widget/TextViewState$TextViewStatesError;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->ONLY_SPECIAL_CHARACTERS:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    .line 38
    new-instance v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    const-string v1, "INVALID_EMAIL"

    const/4 v5, 0x3

    invoke-direct {v0, v1, v5}, Lcom/helpshift/widget/TextViewState$TextViewStatesError;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->INVALID_EMAIL:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    const/4 v0, 0x4

    .line 34
    new-array v0, v0, [Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    sget-object v1, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->EMPTY:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    aput-object v1, v0, v2

    sget-object v1, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->LESS_THAN_MINIMUM_LENGTH:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    aput-object v1, v0, v3

    sget-object v1, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->ONLY_SPECIAL_CHARACTERS:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    aput-object v1, v0, v4

    sget-object v1, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->INVALID_EMAIL:Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    aput-object v1, v0, v5

    sput-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->$VALUES:[Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 34
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/helpshift/widget/TextViewState$TextViewStatesError;
    .registers 2

    .line 34
    const-class v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object p0
.end method

.method public static values()[Lcom/helpshift/widget/TextViewState$TextViewStatesError;
    .registers 1

    .line 34
    sget-object v0, Lcom/helpshift/widget/TextViewState$TextViewStatesError;->$VALUES:[Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    invoke-virtual {v0}, [Lcom/helpshift/widget/TextViewState$TextViewStatesError;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/helpshift/widget/TextViewState$TextViewStatesError;

    return-object v0
.end method
