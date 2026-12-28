###### Class com.helpshift.platform.db.ConversationDBHelper (com.helpshift.platform.db.ConversationDBHelper)
.class public Lcom/helpshift/platform/db/ConversationDBHelper;
.super Landroid/database/sqlite/SQLiteOpenHelper;
.source "ConversationDBHelper.java"


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_ConversationDB"


# instance fields
.field private final dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;


# direct methods
.method public constructor <init>(Landroid/content/Context;Lcom/helpshift/common/conversation/ConversationDBInfo;)V
    .registers 6

    const-string v0, "__hs__db_issues"

    .line 22
    sget-object v1, Lcom/helpshift/common/conversation/ConversationDBInfo;->DATABASE_VERSION:Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v1

    const/4 v2, 0x0

    invoke-direct {p0, p1, v0, v2, v1}, Landroid/database/sqlite/SQLiteOpenHelper;-><init>(Landroid/content/Context;Ljava/lang/String;Landroid/database/sqlite/SQLiteDatabase$CursorFactory;I)V

    .line 23
    iput-object p2, p0, Lcom/helpshift/platform/db/ConversationDBHelper;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    return-void
.end method


# virtual methods
.method public dropAndCreateDatabase(Landroid/database/sqlite/SQLiteDatabase;)V
    .registers 7

    .line 97
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->isOpen()Z

    move-result v0

    if-eqz v0, :cond_78

    const/4 v0, 0x0

    .line 99
    :try_start_7
    iget-object v1, p0, Lcom/helpshift/platform/db/ConversationDBHelper;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Lcom/helpshift/common/conversation/ConversationDBInfo;->getQueriesForDropAndCreate()Ljava/util/List;

    move-result-object v1

    .line 100
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 101
    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_14
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_24

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 102
    invoke-virtual {p1, v2}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;)V

    goto :goto_14

    .line 104
    :cond_24
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_27
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_27} :catch_3e
    .catchall {:try_start_7 .. :try_end_27} :catchall_3c

    .line 112
    :try_start_27
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v1

    if-eqz v1, :cond_78

    .line 113
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_30
    .catch Ljava/lang/Exception; {:try_start_27 .. :try_end_30} :catch_31

    goto :goto_78

    :catch_31
    move-exception p1

    const-string v1, "Helpshift_ConversationDB"

    const-string v2, "Error in dropAndCreateDatabase inside finally block, "

    .line 117
    new-array v0, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v1, v2, p1, v0}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_78

    :catchall_3c
    move-exception v1

    goto :goto_63

    :catch_3e
    move-exception v1

    :try_start_3f
    const-string v2, "Helpshift_ConversationDB"

    .line 107
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Exception while upgrading tables, version: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v4, Lcom/helpshift/common/conversation/ConversationDBInfo;->DATABASE_VERSION:Ljava/lang/Integer;

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    new-array v4, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v2, v3, v1, v4}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V
    :try_end_59
    .catchall {:try_start_3f .. :try_end_59} :catchall_3c

    .line 112
    :try_start_59
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v1

    if-eqz v1, :cond_78

    .line 113
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_62
    .catch Ljava/lang/Exception; {:try_start_59 .. :try_end_62} :catch_31

    goto :goto_78

    .line 112
    :goto_63
    :try_start_63
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v2

    if-eqz v2, :cond_77

    .line 113
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_6c
    .catch Ljava/lang/Exception; {:try_start_63 .. :try_end_6c} :catch_6d

    goto :goto_77

    :catch_6d
    move-exception p1

    .line 117
    new-array v0, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v2, "Helpshift_ConversationDB"

    const-string v3, "Error in dropAndCreateDatabase inside finally block, "

    invoke-static {v2, v3, p1, v0}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 119
    :cond_77
    :goto_77
    throw v1

    :cond_78
    :goto_78
    return-void
.end method

.method public onCreate(Landroid/database/sqlite/SQLiteDatabase;)V
    .registers 7

    .line 28
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->isOpen()Z

    move-result v0

    if-eqz v0, :cond_78

    const/4 v0, 0x0

    .line 30
    :try_start_7
    iget-object v1, p0, Lcom/helpshift/platform/db/ConversationDBHelper;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Lcom/helpshift/common/conversation/ConversationDBInfo;->getQueriesForOnCreate()Ljava/util/List;

    move-result-object v1

    .line 31
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 32
    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_14
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_24

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 33
    invoke-virtual {p1, v2}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;)V

    goto :goto_14

    .line 35
    :cond_24
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_27
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_27} :catch_3e
    .catchall {:try_start_7 .. :try_end_27} :catchall_3c

    .line 43
    :try_start_27
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v1

    if-eqz v1, :cond_78

    .line 44
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_30
    .catch Ljava/lang/Exception; {:try_start_27 .. :try_end_30} :catch_31

    goto :goto_78

    :catch_31
    move-exception p1

    const-string v1, "Helpshift_ConversationDB"

    const-string v2, "Error in onCreate inside finally block, "

    .line 48
    new-array v0, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v1, v2, p1, v0}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_78

    :catchall_3c
    move-exception v1

    goto :goto_63

    :catch_3e
    move-exception v1

    :try_start_3f
    const-string v2, "Helpshift_ConversationDB"

    .line 38
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Exception while creating tables: version: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    sget-object v4, Lcom/helpshift/common/conversation/ConversationDBInfo;->DATABASE_VERSION:Ljava/lang/Integer;

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    new-array v4, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v2, v3, v1, v4}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V
    :try_end_59
    .catchall {:try_start_3f .. :try_end_59} :catchall_3c

    .line 43
    :try_start_59
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v1

    if-eqz v1, :cond_78

    .line 44
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_62
    .catch Ljava/lang/Exception; {:try_start_59 .. :try_end_62} :catch_31

    goto :goto_78

    .line 43
    :goto_63
    :try_start_63
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v2

    if-eqz v2, :cond_77

    .line 44
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_6c
    .catch Ljava/lang/Exception; {:try_start_63 .. :try_end_6c} :catch_6d

    goto :goto_77

    :catch_6d
    move-exception p1

    .line 48
    new-array v0, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v2, "Helpshift_ConversationDB"

    const-string v3, "Error in onCreate inside finally block, "

    invoke-static {v2, v3, p1, v0}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 50
    :cond_77
    :goto_77
    throw v1

    :cond_78
    :goto_78
    return-void
.end method

.method public onUpgrade(Landroid/database/sqlite/SQLiteDatabase;II)V
    .registers 9

    .line 56
    iget-object v0, p0, Lcom/helpshift/platform/db/ConversationDBHelper;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Lcom/helpshift/common/conversation/ConversationDBInfo;->getMinimumDBVersionSupportedForMigration()I

    move-result v0

    if-ge p2, v0, :cond_d

    .line 57
    invoke-virtual {p0, p1}, Lcom/helpshift/platform/db/ConversationDBHelper;->dropAndCreateDatabase(Landroid/database/sqlite/SQLiteDatabase;)V

    goto/16 :goto_96

    .line 60
    :cond_d
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->isOpen()Z

    move-result v0

    if-eqz v0, :cond_96

    const/4 v0, 0x0

    .line 63
    :try_start_14
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    move v1, p2

    :goto_18
    if-ge v1, p3, :cond_24

    .line 65
    invoke-static {v1, p1}, Lcom/helpshift/common/conversation/migration/ConversationMigrationFactory;->getMigrationForDbVersion(ILandroid/database/sqlite/SQLiteDatabase;)Lcom/helpshift/common/migrator/Migrator;

    move-result-object v2

    .line 66
    invoke-virtual {v2}, Lcom/helpshift/common/migrator/Migrator;->migrate()V

    add-int/lit8 v1, v1, 0x1

    goto :goto_18

    .line 68
    :cond_24
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_27
    .catch Ljava/lang/Exception; {:try_start_14 .. :try_end_27} :catch_3e
    .catchall {:try_start_14 .. :try_end_27} :catchall_3c

    .line 78
    :try_start_27
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p2

    if-eqz p2, :cond_74

    .line 79
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_30
    .catch Ljava/lang/Exception; {:try_start_27 .. :try_end_30} :catch_31

    goto :goto_74

    :catch_31
    move-exception p2

    const-string p3, "Helpshift_ConversationDB"

    const-string v1, "Exception while migrating conversationDB inside finally block, "

    .line 83
    new-array v2, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {p3, v1, p2, v2}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    goto :goto_74

    :catchall_3c
    move-exception p2

    goto :goto_81

    :catch_3e
    move-exception v1

    :try_start_3f
    const-string v2, "Helpshift_ConversationDB"

    .line 73
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Exception while migrating conversationDB, old: "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, p2}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string p2, ", new: "

    invoke-virtual {v3, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, p3}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    new-array p3, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {v2, p2, v1, p3}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V
    :try_end_5f
    .catchall {:try_start_3f .. :try_end_5f} :catchall_3c

    .line 78
    :try_start_5f
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p2

    if-eqz p2, :cond_73

    .line 79
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_68
    .catch Ljava/lang/Exception; {:try_start_5f .. :try_end_68} :catch_69

    goto :goto_73

    :catch_69
    move-exception p2

    const-string p3, "Helpshift_ConversationDB"

    const-string v1, "Exception while migrating conversationDB inside finally block, "

    .line 83
    new-array v0, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    invoke-static {p3, v1, p2, v0}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    :cond_73
    :goto_73
    const/4 v0, 0x1

    :cond_74
    :goto_74
    if-eqz v0, :cond_96

    .line 87
    invoke-virtual {p0, p1}, Lcom/helpshift/platform/db/ConversationDBHelper;->dropAndCreateDatabase(Landroid/database/sqlite/SQLiteDatabase;)V

    .line 88
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object p1

    invoke-interface {p1}, Lcom/helpshift/CoreApi;->resetUsersSyncStatusAndStartSetupForActiveUser()V

    goto :goto_96

    .line 78
    :goto_81
    :try_start_81
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p3

    if-eqz p3, :cond_95

    .line 79
    invoke-virtual {p1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_8a
    .catch Ljava/lang/Exception; {:try_start_81 .. :try_end_8a} :catch_8b

    goto :goto_95

    :catch_8b
    move-exception p1

    .line 83
    new-array p3, v0, [Lcom/helpshift/logger/logmodels/ILogExtrasModel;

    const-string v0, "Helpshift_ConversationDB"

    const-string v1, "Exception while migrating conversationDB inside finally block, "

    invoke-static {v0, v1, p1, p3}, Lcom/helpshift/util/HSLogger;->f(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;[Lcom/helpshift/logger/logmodels/ILogExtrasModel;)V

    .line 85
    :cond_95
    :goto_95
    throw p2

    :cond_96
    :goto_96
    return-void
.end method
