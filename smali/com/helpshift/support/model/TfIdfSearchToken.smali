###### Class com.helpshift.support.model.TfIdfSearchToken (com.helpshift.support.model.TfIdfSearchToken)
.class public Lcom/helpshift/support/model/TfIdfSearchToken;
.super Ljava/lang/Object;
.source "TfIdfSearchToken.java"

# interfaces
.implements Ljava/io/Serializable;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/model/TfIdfSearchToken$Type;
    }
.end annotation


# static fields
.field private static final serialVersionUID:J = 0x1L


# instance fields
.field public final type:I

.field public final value:Ljava/lang/String;


# direct methods
.method public constructor <init>(Ljava/lang/String;I)V
    .registers 3

    .line 13
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 14
    iput-object p1, p0, Lcom/helpshift/support/model/TfIdfSearchToken;->value:Ljava/lang/String;

    .line 15
    iput p2, p0, Lcom/helpshift/support/model/TfIdfSearchToken;->type:I

    return-void
.end method


# virtual methods
.method public toString()Ljava/lang/String;
    .registers 3

    .line 20
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "value: "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/helpshift/support/model/TfIdfSearchToken;->value:Ljava/lang/String;

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, ", type: "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v1, p0, Lcom/helpshift/support/model/TfIdfSearchToken;->type:I

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method

###### Class com.helpshift.support.model.TfIdfSearchToken.Type (com.helpshift.support.model.TfIdfSearchToken$Type)
.class public Lcom/helpshift/support/model/TfIdfSearchToken$Type;
.super Ljava/lang/Object;
.source "TfIdfSearchToken.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/model/TfIdfSearchToken;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Type"
.end annotation


# static fields
.field public static final IMPORTANT_WORD:I = 0x14

.field public static final METAPHONE:I = 0x32

.field public static final NGRAM:I = 0x28

.field public static final TAG_WORD:I = 0x1e

.field public static final WORD:I = 0xa


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 23
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method
