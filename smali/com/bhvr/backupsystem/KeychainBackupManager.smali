###### Class com.bhvr.backupsystem.KeychainBackupManager (com.bhvr.backupsystem.KeychainBackupManager)
.class public Lcom/bhvr/backupsystem/KeychainBackupManager;
.super Ljava/lang/Object;
.source "KeychainBackupManager.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;
    }
.end annotation


# instance fields
.field private _activity:Landroid/app/Activity;

.field private _backupManager:Landroid/app/backup/BackupManager;

.field private _restoreCallback:Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 15
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method static synthetic access$000(Lcom/bhvr/backupsystem/KeychainBackupManager;)Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;
    .registers 1

    .line 15
    iget-object p0, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_restoreCallback:Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;

    return-object p0
.end method


# virtual methods
.method public GetData()Ljava/lang/String;
    .registers 14

    .line 72
    iget-object v0, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_activity:Landroid/app/Activity;

    invoke-static {v0}, Lcom/bhvr/backupsystem/KeychainBackupAgent;->GetKeychainFile(Landroid/content/Context;)Ljava/io/File;

    move-result-object v0

    const-string v1, "KeychainBackupManager"

    const-string v2, "Trying to read %s"

    const/4 v3, 0x1

    .line 73
    new-array v4, v3, [Ljava/lang/Object;

    invoke-virtual {v0}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v5

    const/4 v6, 0x0

    aput-object v5, v4, v6

    invoke-static {v2, v4}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-static {v1, v2}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    const-string v1, ""

    .line 76
    invoke-virtual {v0}, Ljava/io/File;->exists()Z

    move-result v2

    if-eqz v2, :cond_be

    .line 81
    new-instance v2, Ljava/lang/StringBuilder;

    const-string v4, ""

    invoke-direct {v2, v4}, Ljava/lang/StringBuilder;-><init>(Ljava/lang/String;)V

    const/4 v4, 0x0

    .line 84
    :try_start_2b
    new-instance v5, Ljava/io/FileInputStream;

    invoke-virtual {v0}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v7

    invoke-direct {v5, v7}, Ljava/io/FileInputStream;-><init>(Ljava/lang/String;)V
    :try_end_34
    .catch Ljava/lang/Exception; {:try_start_2b .. :try_end_34} :catch_6e
    .catchall {:try_start_2b .. :try_end_34} :catchall_69

    .line 85
    :try_start_34
    new-instance v7, Ljava/io/InputStreamReader;

    invoke-direct {v7, v5}, Ljava/io/InputStreamReader;-><init>(Ljava/io/InputStream;)V
    :try_end_39
    .catch Ljava/lang/Exception; {:try_start_34 .. :try_end_39} :catch_64
    .catchall {:try_start_34 .. :try_end_39} :catchall_61

    .line 86
    :try_start_39
    new-instance v8, Ljava/io/BufferedReader;

    invoke-direct {v8, v7}, Ljava/io/BufferedReader;-><init>(Ljava/io/Reader;)V
    :try_end_3e
    .catch Ljava/lang/Exception; {:try_start_39 .. :try_end_3e} :catch_5c
    .catchall {:try_start_39 .. :try_end_3e} :catchall_58

    .line 88
    :try_start_3e
    invoke-virtual {v8}, Ljava/io/BufferedReader;->readLine()Ljava/lang/String;

    move-result-object v4

    :goto_42
    if-eqz v4, :cond_4c

    .line 91
    invoke-virtual {v2, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 92
    invoke-virtual {v8}, Ljava/io/BufferedReader;->readLine()Ljava/lang/String;

    move-result-object v4
    :try_end_4b
    .catch Ljava/lang/Exception; {:try_start_3e .. :try_end_4b} :catch_56
    .catchall {:try_start_3e .. :try_end_4b} :catchall_ad

    goto :goto_42

    .line 105
    :cond_4c
    :try_start_4c
    invoke-virtual {v8}, Ljava/io/BufferedReader;->close()V
    :try_end_4f
    .catch Ljava/lang/Exception; {:try_start_4c .. :try_end_4f} :catch_4f

    .line 110
    :catch_4f
    :try_start_4f
    invoke-virtual {v7}, Ljava/io/InputStreamReader;->close()V
    :try_end_52
    .catch Ljava/lang/Exception; {:try_start_4f .. :try_end_52} :catch_52

    .line 114
    :catch_52
    :goto_52
    :try_start_52
    invoke-virtual {v5}, Ljava/io/FileInputStream;->close()V
    :try_end_55
    .catch Ljava/lang/Exception; {:try_start_52 .. :try_end_55} :catch_99

    goto :goto_99

    :catch_56
    move-exception v4

    goto :goto_73

    :catchall_58
    move-exception v0

    move-object v8, v4

    goto/16 :goto_ae

    :catch_5c
    move-exception v8

    move-object v12, v8

    move-object v8, v4

    move-object v4, v12

    goto :goto_73

    :catchall_61
    move-exception v0

    move-object v7, v4

    goto :goto_6c

    :catch_64
    move-exception v7

    move-object v8, v4

    move-object v4, v7

    move-object v7, v8

    goto :goto_73

    :catchall_69
    move-exception v0

    move-object v5, v4

    move-object v7, v5

    :goto_6c
    move-object v8, v7

    goto :goto_ae

    :catch_6e
    move-exception v5

    move-object v7, v4

    move-object v8, v7

    move-object v4, v5

    move-object v5, v8

    :goto_73
    :try_start_73
    const-string v9, "KeychainBackupManager"

    const-string v10, "Failed to read %s to %s"

    const/4 v11, 0x2

    .line 98
    new-array v11, v11, [Ljava/lang/Object;

    aput-object v1, v11, v6

    invoke-virtual {v0}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v0

    aput-object v0, v11, v3

    invoke-static {v10, v11}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v9, v0}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 99
    invoke-virtual {v4}, Ljava/lang/Exception;->printStackTrace()V
    :try_end_8c
    .catchall {:try_start_73 .. :try_end_8c} :catchall_ad

    if-eqz v8, :cond_91

    .line 105
    :try_start_8e
    invoke-virtual {v8}, Ljava/io/BufferedReader;->close()V
    :try_end_91
    .catch Ljava/lang/Exception; {:try_start_8e .. :try_end_91} :catch_91

    :catch_91
    :cond_91
    if-eqz v7, :cond_96

    .line 110
    :try_start_93
    invoke-virtual {v7}, Ljava/io/InputStreamReader;->close()V
    :try_end_96
    .catch Ljava/lang/Exception; {:try_start_93 .. :try_end_96} :catch_96

    :catch_96
    :cond_96
    if-eqz v5, :cond_99

    goto :goto_52

    .line 118
    :catch_99
    :cond_99
    :goto_99
    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    const-string v0, "KeychainBackupManager"

    const-string v2, "Read this : %s"

    .line 119
    new-array v3, v3, [Ljava/lang/Object;

    aput-object v1, v3, v6

    invoke-static {v2, v3}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-static {v0, v2}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    goto :goto_d1

    :catchall_ad
    move-exception v0

    :goto_ae
    if-eqz v8, :cond_b3

    .line 105
    :try_start_b0
    invoke-virtual {v8}, Ljava/io/BufferedReader;->close()V
    :try_end_b3
    .catch Ljava/lang/Exception; {:try_start_b0 .. :try_end_b3} :catch_b3

    :catch_b3
    :cond_b3
    if-eqz v7, :cond_b8

    .line 110
    :try_start_b5
    invoke-virtual {v7}, Ljava/io/InputStreamReader;->close()V
    :try_end_b8
    .catch Ljava/lang/Exception; {:try_start_b5 .. :try_end_b8} :catch_b8

    :catch_b8
    :cond_b8
    if-eqz v5, :cond_bd

    .line 114
    :try_start_ba
    invoke-virtual {v5}, Ljava/io/FileInputStream;->close()V
    :try_end_bd
    .catch Ljava/lang/Exception; {:try_start_ba .. :try_end_bd} :catch_bd

    :catch_bd
    :cond_bd
    throw v0

    :cond_be
    const-string v2, "KeychainBackupManager"

    const-string v4, "%s Doesn\'t exist."

    .line 123
    new-array v3, v3, [Ljava/lang/Object;

    invoke-virtual {v0}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v0

    aput-object v0, v3, v6

    invoke-static {v4, v3}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v2, v0}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    :goto_d1
    return-object v1
.end method

.method public InitBackupManager(Landroid/app/Activity;)V
    .registers 4

    const-string v0, "KeychainBackupManager"

    const-string v1, "Initializing BackupManager"

    .line 27
    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 28
    iput-object p1, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_activity:Landroid/app/Activity;

    .line 29
    new-instance p1, Landroid/app/backup/BackupManager;

    iget-object v0, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_activity:Landroid/app/Activity;

    invoke-direct {p1, v0}, Landroid/app/backup/BackupManager;-><init>(Landroid/content/Context;)V

    iput-object p1, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_backupManager:Landroid/app/backup/BackupManager;

    return-void
.end method

.method public RequestRestore(Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;)V
    .registers 7

    const-string v0, "KeychainBackupManager"

    const-string v1, "Starting restore process."

    .line 131
    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 133
    iput-object p1, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_restoreCallback:Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;

    .line 134
    iget-object p1, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_backupManager:Landroid/app/backup/BackupManager;

    new-instance v0, Lcom/bhvr/backupsystem/KeychainBackupManager$1;

    invoke-direct {v0, p0}, Lcom/bhvr/backupsystem/KeychainBackupManager$1;-><init>(Lcom/bhvr/backupsystem/KeychainBackupManager;)V

    invoke-virtual {p1, v0}, Landroid/app/backup/BackupManager;->requestRestore(Landroid/app/backup/RestoreObserver;)I

    move-result p1

    if-eqz p1, :cond_31

    const-string v0, "KeychainBackupManager"

    const-string v1, "Restore failed. Error code %d."

    const/4 v2, 0x1

    .line 146
    new-array v2, v2, [Ljava/lang/Object;

    const/4 v3, 0x0

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    aput-object v4, v2, v3

    invoke-static {v1, v2}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 147
    iget-object v0, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_restoreCallback:Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;

    invoke-interface {v0, p1}, Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;->OnRestoreCompleted(I)V

    goto :goto_38

    :cond_31
    const-string p1, "KeychainBackupManager"

    const-string v0, "Restore in progress..."

    .line 151
    invoke-static {p1, v0}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    :goto_38
    return-void
.end method

.method public SetData(Ljava/lang/String;)V
    .registers 13

    const-string v0, "KeychainBackupManager"

    const-string v1, "Setting %s to keychain"

    const/4 v2, 0x1

    .line 34
    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x0

    aput-object p1, v3, v4

    invoke-static {v1, v3}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 36
    iget-object v0, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_activity:Landroid/app/Activity;

    invoke-static {v0}, Lcom/bhvr/backupsystem/KeychainBackupAgent;->GetKeychainFile(Landroid/content/Context;)Ljava/io/File;

    move-result-object v0

    const/4 v1, 0x2

    const/4 v3, 0x0

    .line 42
    :try_start_19
    new-instance v5, Ljava/io/FileOutputStream;

    invoke-virtual {v0}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v6

    invoke-direct {v5, v6}, Ljava/io/FileOutputStream;-><init>(Ljava/lang/String;)V
    :try_end_22
    .catch Ljava/lang/Exception; {:try_start_19 .. :try_end_22} :catch_57
    .catchall {:try_start_19 .. :try_end_22} :catchall_53

    .line 43
    :try_start_22
    new-instance v6, Ljava/io/OutputStreamWriter;

    invoke-direct {v6, v5}, Ljava/io/OutputStreamWriter;-><init>(Ljava/io/OutputStream;)V
    :try_end_27
    .catch Ljava/lang/Exception; {:try_start_22 .. :try_end_27} :catch_4e
    .catchall {:try_start_22 .. :try_end_27} :catchall_4b

    .line 44
    :try_start_27
    invoke-virtual {v6, p1}, Ljava/io/OutputStreamWriter;->write(Ljava/lang/String;)V

    .line 45
    invoke-virtual {v6}, Ljava/io/OutputStreamWriter;->flush()V

    const-string v3, "KeychainBackupManager"

    const-string v7, "Done writing %s to %s"

    .line 47
    new-array v8, v1, [Ljava/lang/Object;

    aput-object p1, v8, v4

    invoke-virtual {v0}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v9

    aput-object v9, v8, v2

    invoke-static {v7, v8}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v7

    invoke-static {v3, v7}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_42
    .catch Ljava/lang/Exception; {:try_start_27 .. :try_end_42} :catch_49
    .catchall {:try_start_27 .. :try_end_42} :catchall_81

    .line 58
    :try_start_42
    invoke-virtual {v6}, Ljava/io/OutputStreamWriter;->close()V
    :try_end_45
    .catch Ljava/lang/Exception; {:try_start_42 .. :try_end_45} :catch_45

    .line 63
    :catch_45
    :goto_45
    :try_start_45
    invoke-virtual {v5}, Ljava/io/FileOutputStream;->close()V
    :try_end_48
    .catch Ljava/lang/Exception; {:try_start_45 .. :try_end_48} :catch_7b

    goto :goto_7b

    :catch_49
    move-exception v3

    goto :goto_5b

    :catchall_4b
    move-exception p1

    move-object v6, v3

    goto :goto_82

    :catch_4e
    move-exception v6

    move-object v10, v6

    move-object v6, v3

    move-object v3, v10

    goto :goto_5b

    :catchall_53
    move-exception p1

    move-object v5, v3

    move-object v6, v5

    goto :goto_82

    :catch_57
    move-exception v5

    move-object v6, v3

    move-object v3, v5

    move-object v5, v6

    :goto_5b
    :try_start_5b
    const-string v7, "KeychainBackupManager"

    const-string v8, "Failed to write %s to %s"

    .line 51
    new-array v1, v1, [Ljava/lang/Object;

    aput-object p1, v1, v4

    invoke-virtual {v0}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object p1

    aput-object p1, v1, v2

    invoke-static {v8, v1}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    invoke-static {v7, p1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 52
    invoke-virtual {v3}, Ljava/lang/Exception;->printStackTrace()V
    :try_end_73
    .catchall {:try_start_5b .. :try_end_73} :catchall_81

    if-eqz v6, :cond_78

    .line 58
    :try_start_75
    invoke-virtual {v6}, Ljava/io/OutputStreamWriter;->close()V
    :try_end_78
    .catch Ljava/lang/Exception; {:try_start_75 .. :try_end_78} :catch_78

    :catch_78
    :cond_78
    if-eqz v5, :cond_7b

    goto :goto_45

    .line 67
    :catch_7b
    :cond_7b
    :goto_7b
    iget-object p1, p0, Lcom/bhvr/backupsystem/KeychainBackupManager;->_backupManager:Landroid/app/backup/BackupManager;

    invoke-virtual {p1}, Landroid/app/backup/BackupManager;->dataChanged()V

    return-void

    :catchall_81
    move-exception p1

    :goto_82
    if-eqz v6, :cond_87

    .line 58
    :try_start_84
    invoke-virtual {v6}, Ljava/io/OutputStreamWriter;->close()V
    :try_end_87
    .catch Ljava/lang/Exception; {:try_start_84 .. :try_end_87} :catch_87

    :catch_87
    :cond_87
    if-eqz v5, :cond_8c

    .line 63
    :try_start_89
    invoke-virtual {v5}, Ljava/io/FileOutputStream;->close()V
    :try_end_8c
    .catch Ljava/lang/Exception; {:try_start_89 .. :try_end_8c} :catch_8c

    :catch_8c
    :cond_8c
    throw p1
.end method

###### Class com.bhvr.backupsystem.KeychainBackupManager.AnonymousClass1 (com.bhvr.backupsystem.KeychainBackupManager$1)
.class Lcom/bhvr/backupsystem/KeychainBackupManager$1;
.super Landroid/app/backup/RestoreObserver;
.source "KeychainBackupManager.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/bhvr/backupsystem/KeychainBackupManager;->RequestRestore(Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/bhvr/backupsystem/KeychainBackupManager;


# direct methods
.method constructor <init>(Lcom/bhvr/backupsystem/KeychainBackupManager;)V
    .registers 2

    .line 135
    iput-object p1, p0, Lcom/bhvr/backupsystem/KeychainBackupManager$1;->this$0:Lcom/bhvr/backupsystem/KeychainBackupManager;

    invoke-direct {p0}, Landroid/app/backup/RestoreObserver;-><init>()V

    return-void
.end method


# virtual methods
.method public restoreFinished(I)V
    .registers 7

    const-string v0, "KeychainBackupManager"

    const-string v1, "Restore Complete. Error code %d."

    const/4 v2, 0x1

    .line 137
    new-array v2, v2, [Ljava/lang/Object;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    invoke-static {v1, v2}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 138
    iget-object v0, p0, Lcom/bhvr/backupsystem/KeychainBackupManager$1;->this$0:Lcom/bhvr/backupsystem/KeychainBackupManager;

    invoke-static {v0}, Lcom/bhvr/backupsystem/KeychainBackupManager;->access$000(Lcom/bhvr/backupsystem/KeychainBackupManager;)Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;

    move-result-object v0

    invoke-interface {v0, p1}, Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;->OnRestoreCompleted(I)V

    return-void
.end method

###### Class com.bhvr.backupsystem.KeychainBackupManager.IRestoreCompleteCallback (com.bhvr.backupsystem.KeychainBackupManager$IRestoreCompleteCallback)
.class interface abstract Lcom/bhvr/backupsystem/KeychainBackupManager$IRestoreCompleteCallback;
.super Ljava/lang/Object;
.source "KeychainBackupManager.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/bhvr/backupsystem/KeychainBackupManager;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x608
    name = "IRestoreCompleteCallback"
.end annotation


# virtual methods
.method public abstract OnRestoreCompleted(I)V
.end method
