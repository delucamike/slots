###### Class com.helpshift.exceptions.handlers.UncaughtExceptionHandler (com.helpshift.exceptions.handlers.UncaughtExceptionHandler)
.class public Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler;
.super Ljava/lang/Object;
.source "UncaughtExceptionHandler.java"


# static fields
.field private static final HELPSHIFT_BASE_PACKAGE_NAME:Ljava/lang/CharSequence;


# direct methods
.method static constructor <clinit>()V
    .registers 1

    const-string v0, "com.helpshift"

    .line 16
    sput-object v0, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler;->HELPSHIFT_BASE_PACKAGE_NAME:Ljava/lang/CharSequence;

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 14
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static init(Landroid/content/Context;)V
    .registers 3

    .line 27
    invoke-static {}, Ljava/lang/Thread;->getDefaultUncaughtExceptionHandler()Ljava/lang/Thread$UncaughtExceptionHandler;

    move-result-object v0

    .line 30
    new-instance v1, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;

    invoke-direct {v1, p0, v0}, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;-><init>(Landroid/content/Context;Ljava/lang/Thread$UncaughtExceptionHandler;)V

    invoke-static {v1}, Ljava/lang/Thread;->setDefaultUncaughtExceptionHandler(Ljava/lang/Thread$UncaughtExceptionHandler;)V

    return-void
.end method

.method static isCausedByHelpshift(Ljava/lang/Throwable;)Z
    .registers 2

    if-nez p0, :cond_4

    const/4 p0, 0x0

    return p0

    .line 61
    :cond_4
    invoke-static {p0}, Landroid/util/Log;->getStackTraceString(Ljava/lang/Throwable;)Ljava/lang/String;

    move-result-object p0

    .line 63
    sget-object v0, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler;->HELPSHIFT_BASE_PACKAGE_NAME:Ljava/lang/CharSequence;

    invoke-virtual {p0, v0}, Ljava/lang/String;->contains(Ljava/lang/CharSequence;)Z

    move-result p0

    return p0
.end method

###### Class com.helpshift.exceptions.handlers.UncaughtExceptionHandler.AnonymousClass1 (com.helpshift.exceptions.handlers.UncaughtExceptionHandler$1)
.class final Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;
.super Ljava/lang/Object;
.source "UncaughtExceptionHandler.java"

# interfaces
.implements Ljava/lang/Thread$UncaughtExceptionHandler;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler;->init(Landroid/content/Context;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# instance fields
.field final synthetic val$context:Landroid/content/Context;

.field final synthetic val$defaultUncaughtExceptionHandler:Ljava/lang/Thread$UncaughtExceptionHandler;


# direct methods
.method constructor <init>(Landroid/content/Context;Ljava/lang/Thread$UncaughtExceptionHandler;)V
    .registers 3

    .line 30
    iput-object p1, p0, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;->val$context:Landroid/content/Context;

    iput-object p2, p0, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;->val$defaultUncaughtExceptionHandler:Ljava/lang/Thread$UncaughtExceptionHandler;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public uncaughtException(Ljava/lang/Thread;Ljava/lang/Throwable;)V
    .registers 6

    .line 35
    invoke-static {p2}, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler;->isCausedByHelpshift(Ljava/lang/Throwable;)Z

    move-result v0

    if-eqz v0, :cond_1c

    .line 36
    iget-object v0, p0, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;->val$context:Landroid/content/Context;

    .line 37
    invoke-static {v0, p1}, Lcom/helpshift/util/ErrorReportProvider;->getErrorReportExtras(Landroid/content/Context;Ljava/lang/Thread;)Ljava/util/List;

    move-result-object v0

    const/4 v1, 0x0

    new-array v1, v1, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-interface {v0, v1}, Ljava/util/List;->toArray([Ljava/lang/Object;)[Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v1, "UncaughtExceptionHandler"

    const-string v2, "UNCAUGHT EXCEPTION "

    .line 39
    invoke-static {v1, v2, p2, v0}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 43
    :cond_1c
    iget-object v0, p0, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;->val$defaultUncaughtExceptionHandler:Ljava/lang/Thread$UncaughtExceptionHandler;

    if-eqz v0, :cond_25

    .line 44
    iget-object v0, p0, Lcom/helpshift/exceptions/handlers/UncaughtExceptionHandler$1;->val$defaultUncaughtExceptionHandler:Ljava/lang/Thread$UncaughtExceptionHandler;

    invoke-interface {v0, p1, p2}, Ljava/lang/Thread$UncaughtExceptionHandler;->uncaughtException(Ljava/lang/Thread;Ljava/lang/Throwable;)V

    :cond_25
    return-void
.end method
