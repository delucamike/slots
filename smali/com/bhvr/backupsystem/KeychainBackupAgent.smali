###### Class com.bhvr.backupsystem.KeychainBackupAgent (com.bhvr.backupsystem.KeychainBackupAgent)
.class public Lcom/bhvr/backupsystem/KeychainBackupAgent;
.super Landroid/app/backup/BackupAgentHelper;
.source "KeychainBackupAgent.java"


# static fields
.field public static final kBackupKey:Ljava/lang/String; = "keychainFile"

.field public static final kKeychainFileSuffix:Ljava/lang/String; = "keychain.dat"


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 10
    invoke-direct {p0}, Landroid/app/backup/BackupAgentHelper;-><init>()V

    return-void
.end method

.method public static GetKeychainFile(Landroid/content/Context;)Ljava/io/File;
    .registers 3

    .line 22
    new-instance v0, Ljava/io/File;

    invoke-virtual {p0}, Landroid/content/Context;->getFilesDir()Ljava/io/File;

    move-result-object v1

    invoke-virtual {p0}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p0

    invoke-static {p0}, Lcom/bhvr/backupsystem/KeychainBackupAgent;->GetKeychainFileName(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p0

    invoke-direct {v0, v1, p0}, Ljava/io/File;-><init>(Ljava/io/File;Ljava/lang/String;)V

    return-object v0
.end method

.method public static GetKeychainFileName(Ljava/lang/String;)Ljava/lang/String;
    .registers 4

    const-string v0, "%s.%s"

    const/4 v1, 0x2

    .line 17
    new-array v1, v1, [Ljava/lang/Object;

    const/4 v2, 0x0

    aput-object p0, v1, v2

    const-string p0, "keychain.dat"

    const/4 v2, 0x1

    aput-object p0, v1, v2

    invoke-static {v0, v1}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p0

    return-object p0
.end method


# virtual methods
.method public onCreate()V
    .registers 9

    .line 28
    invoke-virtual {p0}, Lcom/bhvr/backupsystem/KeychainBackupAgent;->getPackageName()Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lcom/bhvr/backupsystem/KeychainBackupAgent;->GetKeychainFileName(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 30
    new-instance v1, Landroid/app/backup/FileBackupHelper;

    const/4 v2, 0x1

    new-array v3, v2, [Ljava/lang/String;

    const/4 v4, 0x0

    aput-object v0, v3, v4

    invoke-direct {v1, p0, v3}, Landroid/app/backup/FileBackupHelper;-><init>(Landroid/content/Context;[Ljava/lang/String;)V

    const-string v3, "KeychainBackupAgent"

    const-string v5, "Creating helper for %s/%s"

    const/4 v6, 0x2

    .line 31
    new-array v6, v6, [Ljava/lang/Object;

    invoke-virtual {p0}, Lcom/bhvr/backupsystem/KeychainBackupAgent;->getFilesDir()Ljava/io/File;

    move-result-object v7

    aput-object v7, v6, v4

    aput-object v0, v6, v2

    invoke-static {v5, v6}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    invoke-static {v3, v0}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    const-string v0, "keychainFile"

    .line 32
    invoke-virtual {p0, v0, v1}, Lcom/bhvr/backupsystem/KeychainBackupAgent;->addHelper(Ljava/lang/String;Landroid/app/backup/BackupHelper;)V

    return-void
.end method
