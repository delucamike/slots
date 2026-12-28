###### Class com.helpshift.account.dao.UserDBHelper (com.helpshift.account.dao.UserDBHelper)
.class public Lcom/helpshift/account/dao/UserDBHelper;
.super Landroid/database/sqlite/SQLiteOpenHelper;
.source "UserDBHelper.java"


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_UserDBDB"


# instance fields
.field private dbInfo:Lcom/helpshift/account/dao/UserDBInfo;


# direct methods
.method constructor <init>(Landroid/content/Context;Lcom/helpshift/account/dao/UserDBInfo;)V
    .registers 6

    const-string v0, "__hs_db_helpshift_users"

    .line 21
    sget-object v1, Lcom/helpshift/account/dao/UserDBInfo;->DATABASE_VERSION:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    const/4 v2, 0x0

    invoke-direct {p0, p1, v0, v2, v1}, Landroid/database/sqlite/SQLiteOpenHelper;-><init>(Landroid/content/Context;Ljava/lang/String;Landroid/database/sqlite/SQLiteDatabase$CursorFactory;I)V

    .line 22
    iput-object p2, p0, Lcom/helpshift/account/dao/UserDBHelper;->dbInfo:Lcom/helpshift/account/dao/UserDBInfo;

    return-void
.end method


# virtual methods
.method public onCreate(Landroid/database/sqlite/SQLiteDatabase;)V
    .registers 7

    .line 27
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->isOpen()Z

    move-result v0

    if-nez v0, :cond_7

    return-void

    .line 30
    :cond_7
    iget-object v0, p0, Lcom/helpshift/account/dao/UserDBHelper;->dbInfo:Lcom/helpshift/account/dao/UserDBInfo;

    invoke-virtual {v0}, Lcom/helpshift/account/dao/UserDBInfo;->getQueriesForOnCreate()Ljava/util/List;

    move-result-object v0

    const/4 v1, 0x0

    .line 32
    :try_start_e
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 33
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_15
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_25

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 34
    invoke-virtual {p1, v2}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;)V

    goto :goto_15

    .line 36
    :cond_25
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_28
    .catch Ljava/lang/Exception; {:try_start_e .. :try_end_28} :catch_3f
    .catchall {:try_start_e .. :try_end_28} :catchall_3d

    .line 44
    :try_start_28
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v0

    if-eqz v0, :cond_63

    .line 45
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_31
    .catch Ljava/lang/Exception; {:try_start_28 .. :try_end_31} :catch_32

    goto :goto_63

    :catch_32
    move-exception p1

    const-string v0, "Helpshift_UserDBDB"

    const-string v2, "Error in onCreate inside finally block, "

    .line 49
    new-array v1, v1, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v0, v2, p1, v1}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_63

    :catchall_3d
    move-exception v0

    goto :goto_64

    :catch_3f
    move-exception v0

    :try_start_40
    const-string v2, "Helpshift_UserDBDB"

    .line 39
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Exception while creating userDB, version: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v4, Lcom/helpshift/account/dao/UserDBInfo;->DATABASE_VERSION:Ljava/lang/Integer;

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    new-array v4, v1, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v2, v3, v0, v4}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V
    :try_end_5a
    .catchall {:try_start_40 .. :try_end_5a} :catchall_3d

    .line 44
    :try_start_5a
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v0

    if-eqz v0, :cond_63

    .line 45
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_63
    .catch Ljava/lang/Exception; {:try_start_5a .. :try_end_63} :catch_32

    :cond_63
    :goto_63
    return-void

    .line 44
    :goto_64
    :try_start_64
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v2

    if-eqz v2, :cond_78

    .line 45
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_6d
    .catch Ljava/lang/Exception; {:try_start_64 .. :try_end_6d} :catch_6e

    goto :goto_78

    :catch_6e
    move-exception p1

    .line 49
    new-array v1, v1, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v2, "Helpshift_UserDBDB"

    const-string v3, "Error in onCreate inside finally block, "

    invoke-static {v2, v3, p1, v1}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 51
    :cond_78
    :goto_78
    throw v0
.end method

.method public onDowngrade(Landroid/database/sqlite/SQLiteDatabase;II)V
    .registers 8

    .line 85
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->isOpen()Z

    move-result p2

    if-nez p2, :cond_7

    return-void

    .line 88
    :cond_7
    iget-object p2, p0, Lcom/helpshift/account/dao/UserDBHelper;->dbInfo:Lcom/helpshift/account/dao/UserDBInfo;

    invoke-virtual {p2}, Lcom/helpshift/account/dao/UserDBInfo;->getQueriesForDropAndCreate()Ljava/util/List;

    move-result-object p2

    const/4 v0, 0x0

    .line 90
    :try_start_e
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 91
    invoke-interface {p2}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p2

    :goto_15
    invoke-interface {p2}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_25

    invoke-interface {p2}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    .line 92
    invoke-virtual {p1, v1}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;)V

    goto :goto_15

    .line 94
    :cond_25
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_28
    .catch Ljava/lang/Exception; {:try_start_e .. :try_end_28} :catch_3f
    .catchall {:try_start_e .. :try_end_28} :catchall_3d

    .line 102
    :try_start_28
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p2

    if-eqz p2, :cond_61

    .line 103
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_31
    .catch Ljava/lang/Exception; {:try_start_28 .. :try_end_31} :catch_32

    goto :goto_61

    :catch_32
    move-exception p1

    const-string p2, "Helpshift_UserDBDB"

    const-string p3, "Exception while downgrading userDB inside finally block, "

    .line 107
    new-array v0, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {p2, p3, p1, v0}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_61

    :catchall_3d
    move-exception p2

    goto :goto_62

    :catch_3f
    move-exception p2

    :try_start_40
    const-string v1, "Helpshift_UserDBDB"

    .line 97
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Exception while downgrading userDB, version: "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p3

    new-array v2, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v1, p3, p2, v2}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V
    :try_end_58
    .catchall {:try_start_40 .. :try_end_58} :catchall_3d

    .line 102
    :try_start_58
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p2

    if-eqz p2, :cond_61

    .line 103
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_61
    .catch Ljava/lang/Exception; {:try_start_58 .. :try_end_61} :catch_32

    :cond_61
    :goto_61
    return-void

    .line 102
    :goto_62
    :try_start_62
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p3

    if-eqz p3, :cond_76

    .line 103
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_6b
    .catch Ljava/lang/Exception; {:try_start_62 .. :try_end_6b} :catch_6c

    goto :goto_76

    :catch_6c
    move-exception p1

    .line 107
    new-array p3, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v0, "Helpshift_UserDBDB"

    const-string v1, "Exception while downgrading userDB inside finally block, "

    invoke-static {v0, v1, p1, p3}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 109
    :cond_76
    :goto_76
    throw p2
.end method

.method public onUpgrade(Landroid/database/sqlite/SQLiteDatabase;II)V
    .registers 7

    .line 56
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->isOpen()Z

    move-result p3

    if-nez p3, :cond_7

    return-void

    .line 59
    :cond_7
    iget-object p3, p0, Lcom/helpshift/account/dao/UserDBHelper;->dbInfo:Lcom/helpshift/account/dao/UserDBInfo;

    invoke-virtual {p3, p2}, Lcom/helpshift/account/dao/UserDBInfo;->getQueriesForOnUpgrade(I)Ljava/util/List;

    move-result-object p2

    const/4 p3, 0x0

    .line 61
    :try_start_e
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 62
    invoke-interface {p2}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p2

    :goto_15
    invoke-interface {p2}, Ljava/util/Iterator;->hasNext()Z

    move-result v0

    if-eqz v0, :cond_25

    invoke-interface {p2}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/String;

    .line 63
    invoke-virtual {p1, v0}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;)V

    goto :goto_15

    .line 65
    :cond_25
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_28
    .catch Ljava/lang/Exception; {:try_start_e .. :try_end_28} :catch_3f
    .catchall {:try_start_e .. :try_end_28} :catchall_3d

    .line 73
    :try_start_28
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p2

    if-eqz p2, :cond_63

    .line 74
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_31
    .catch Ljava/lang/Exception; {:try_start_28 .. :try_end_31} :catch_32

    goto :goto_63

    :catch_32
    move-exception p1

    const-string p2, "Helpshift_UserDBDB"

    const-string v0, "Exception while migrating userDB inside finally block, "

    .line 78
    new-array p3, p3, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {p2, v0, p1, p3}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_63

    :catchall_3d
    move-exception p2

    goto :goto_64

    :catch_3f
    move-exception p2

    :try_start_40
    const-string v0, "Helpshift_UserDBDB"

    .line 68
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Exception while migrating userDB, version: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v2, Lcom/helpshift/account/dao/UserDBInfo;->DATABASE_VERSION:Ljava/lang/Integer;

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    new-array v2, p3, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v0, v1, p2, v2}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V
    :try_end_5a
    .catchall {:try_start_40 .. :try_end_5a} :catchall_3d

    .line 73
    :try_start_5a
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p2

    if-eqz p2, :cond_63

    .line 74
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_63
    .catch Ljava/lang/Exception; {:try_start_5a .. :try_end_63} :catch_32

    :cond_63
    :goto_63
    return-void

    .line 73
    :goto_64
    :try_start_64
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v0

    if-eqz v0, :cond_78

    .line 74
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_6d
    .catch Ljava/lang/Exception; {:try_start_64 .. :try_end_6d} :catch_6e

    goto :goto_78

    :catch_6e
    move-exception p1

    .line 78
    new-array p3, p3, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v0, "Helpshift_UserDBDB"

    const-string v1, "Exception while migrating userDB inside finally block, "

    invoke-static {v0, v1, p1, p3}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 80
    :cond_78
    :goto_78
    throw p2
.end method
