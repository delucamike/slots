###### Class com.helpshift.conversation.activeconversation.message.input.TextInput (com.helpshift.conversation.activeconversation.message.input.TextInput)
.class public Lcom/helpshift/conversation/activeconversation/message/input/TextInput;
.super Lcom/helpshift/conversation/activeconversation/message/input/Input;
.source "TextInput.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/conversation/activeconversation/message/input/TextInput$Keyboard;
    }
.end annotation


# instance fields
.field private domain:Lcom/helpshift/common/domain/Domain;

.field public final keyboard:I

.field public final placeholder:Ljava/lang/String;


# direct methods
.method public constructor <init>(Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;Ljava/lang/String;I)V
    .registers 7

    .line 21
    invoke-direct {p0, p1, p2, p3, p4}, Lcom/helpshift/conversation/activeconversation/message/input/Input;-><init>(Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;)V

    .line 22
    iput-object p5, p0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->placeholder:Ljava/lang/String;

    .line 23
    iput p6, p0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->keyboard:I

    return-void
.end method


# virtual methods
.method public equals(Ljava/lang/Object;)Z
    .registers 6

    .line 65
    instance-of v0, p1, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;

    const/4 v1, 0x0

    if-nez v0, :cond_6

    return v1

    .line 69
    :cond_6
    move-object v0, p1

    check-cast v0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;

    .line 71
    iget v2, v0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->keyboard:I

    iget v3, p0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->keyboard:I

    if-ne v2, v3, :cond_20

    iget-object v0, v0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->placeholder:Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->placeholder:Ljava/lang/String;

    .line 72
    invoke-static {v0, v2}, Lcom/helpshift/common/StringUtils;->isEqual(Ljava/lang/String;Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_20

    .line 73
    invoke-super {p0, p1}, Lcom/helpshift/conversation/activeconversation/message/input/Input;->equals(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_20

    const/4 v1, 0x1

    :cond_20
    return v1
.end method

.method public setDependencies(Lcom/helpshift/common/domain/Domain;)V
    .registers 2

    .line 27
    iput-object p1, p0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->domain:Lcom/helpshift/common/domain/Domain;

    return-void
.end method

.method public validate(Ljava/lang/String;)Z
    .registers 5

    .line 38
    iget v0, p0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->keyboard:I

    const/4 v1, 0x1

    packed-switch v0, :pswitch_data_2c

    return v1

    .line 48
    :pswitch_7
    :try_start_7
    iget-object v0, p0, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getLocaleProviderDM()Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/localeprovider/domainmodel/LocaleProviderDM;->getCurrentLocale()Ljava/util/Locale;

    move-result-object v0

    const-string v2, "EEEE, MMMM dd, yyyy"

    .line 50
    invoke-static {v2, v0}, Lcom/helpshift/common/util/HSDateFormatSpec;->getDateFormatter(Ljava/lang/String;Ljava/util/Locale;)Lcom/helpshift/common/util/HSSimpleDateFormat;

    move-result-object v0

    .line 51
    invoke-virtual {p1}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v0, p1}, Lcom/helpshift/common/util/HSSimpleDateFormat;->parse(Ljava/lang/String;)Ljava/util/Date;
    :try_end_1e
    .catch Ljava/text/ParseException; {:try_start_7 .. :try_end_1e} :catch_1f

    return v1

    :catch_1f
    const/4 p1, 0x0

    return p1

    .line 42
    :pswitch_21
    invoke-static {p1}, Lcom/helpshift/util/HSPattern;->isPositiveNumber(Ljava/lang/String;)Z

    move-result p1

    return p1

    .line 40
    :pswitch_26
    invoke-static {p1}, Lcom/helpshift/util/HSPattern;->isValidEmail(Ljava/lang/String;)Z

    move-result p1

    return p1

    nop

    :pswitch_data_2c
    .packed-switch 0x2
        :pswitch_26
        :pswitch_21
        :pswitch_7
    .end packed-switch
.end method

###### Class com.helpshift.conversation.activeconversation.message.input.TextInput.Keyboard (com.helpshift.conversation.activeconversation.message.input.TextInput$Keyboard)
.class public interface abstract Lcom/helpshift/conversation/activeconversation/message/input/TextInput$Keyboard;
.super Ljava/lang/Object;
.source "TextInput.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/conversation/activeconversation/message/input/TextInput;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "Keyboard"
.end annotation


# static fields
.field public static final DATE:I = 0x4

.field public static final EMAIL:I = 0x2

.field public static final NUMERIC:I = 0x3

.field public static final TEXT:I = 0x1
