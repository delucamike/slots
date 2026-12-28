###### Class com.helpshift.android.commons.downloader.DownloadManager (com.helpshift.android.commons.downloader.DownloadManager)
.class public Lcom/helpshift/android/commons/downloader/DownloadManager;
.super Ljava/lang/Object;
.source "DownloadManager.java"


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_DownloadMngr"


# instance fields
.field activeDownloadFinishListeners:Ljava/util/concurrent/ConcurrentHashMap;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/ConcurrentHashMap<",
            "Ljava/lang/String;",
            "Ljava/util/concurrent/ConcurrentLinkedQueue<",
            "Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;",
            ">;>;"
        }
    .end annotation
.end field

.field activeProgressChangeListeners:Ljava/util/concurrent/ConcurrentHashMap;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/ConcurrentHashMap<",
            "Ljava/lang/String;",
            "Ljava/util/concurrent/ConcurrentLinkedQueue<",
            "Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;",
            ">;>;"
        }
    .end annotation
.end field

.field private cacheDbStorage:Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

.field private context:Landroid/content/Context;

.field private downloadExecutor:Ljava/util/concurrent/ThreadPoolExecutor;

.field private storage:Lcom/helpshift/android/commons/downloader/contracts/DownloaderKeyValueStorage;


# direct methods
.method public constructor <init>(Landroid/content/Context;Lcom/helpshift/android/commons/downloader/contracts/DownloaderKeyValueStorage;Ljava/util/concurrent/ThreadPoolExecutor;)V
    .registers 4

    .line 42
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 43
    iput-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    .line 44
    iput-object p2, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->storage:Lcom/helpshift/android/commons/downloader/contracts/DownloaderKeyValueStorage;

    .line 45
    iput-object p3, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->downloadExecutor:Ljava/util/concurrent/ThreadPoolExecutor;

    .line 46
    new-instance p1, Ljava/util/concurrent/ConcurrentHashMap;

    invoke-direct {p1}, Ljava/util/concurrent/ConcurrentHashMap;-><init>()V

    iput-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeDownloadFinishListeners:Ljava/util/concurrent/ConcurrentHashMap;

    .line 47
    new-instance p1, Ljava/util/concurrent/ConcurrentHashMap;

    invoke-direct {p1}, Ljava/util/concurrent/ConcurrentHashMap;-><init>()V

    iput-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeProgressChangeListeners:Ljava/util/concurrent/ConcurrentHashMap;

    .line 49
    new-instance p1, Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

    invoke-direct {p1, p2}, Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;-><init>(Lcom/helpshift/android/commons/downloader/contracts/DownloaderKeyValueStorage;)V

    iput-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->cacheDbStorage:Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/android/commons/downloader/DownloadManager;)Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;
    .registers 1

    .line 30
    iget-object p0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->cacheDbStorage:Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

    return-object p0
.end method

.method private buildDownloadRunnable(Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/DownloadConfig;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;)Lcom/helpshift/android/commons/downloader/runnable/BaseDownloadRunnable;
    .registers 14

    .line 136
    invoke-direct {p0}, Lcom/helpshift/android/commons/downloader/DownloadManager;->getOnProgressChangedListener()Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;

    move-result-object v7

    .line 137
    invoke-direct {p0, p2}, Lcom/helpshift/android/commons/downloader/DownloadManager;->getOnDownloadFinishListener(Lcom/helpshift/android/commons/downloader/DownloadConfig;)Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;

    move-result-object v8

    .line 139
    iget-boolean v0, p2, Lcom/helpshift/android/commons/downloader/DownloadConfig;->writeToFile:Z

    if-nez v0, :cond_12

    .line 140
    new-instance p2, Lcom/helpshift/android/commons/downloader/runnable/RawResponseDownloadRunnable;

    invoke-direct {p2, p1, p3, v7, v8}, Lcom/helpshift/android/commons/downloader/runnable/RawResponseDownloadRunnable;-><init>(Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-object p2

    .line 146
    :cond_12
    new-instance v5, Lcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;

    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->storage:Lcom/helpshift/android/commons/downloader/contracts/DownloaderKeyValueStorage;

    invoke-direct {v5, p1, v0}, Lcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;-><init>(Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/contracts/DownloaderKeyValueStorage;)V

    .line 148
    sget-object v0, Lcom/helpshift/android/commons/downloader/DownloadManager$3;->$SwitchMap$com$helpshift$android$commons$downloader$contracts$DownloadDirType:[I

    iget-object v1, p2, Lcom/helpshift/android/commons/downloader/DownloadConfig;->downloadDirType:Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;

    invoke-virtual {v1}, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->ordinal()I

    move-result v1

    aget v0, v0, v1

    packed-switch v0, :pswitch_data_a4

    .line 220
    new-instance p1, Ljava/lang/IllegalStateException;

    const-string p2, "Unsupported download Dir type"

    invoke-direct {p1, p2}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw p1

    .line 189
    :pswitch_2e
    invoke-direct {p0}, Lcom/helpshift/android/commons/downloader/DownloadManager;->isScopedStorageEnabled()Z

    move-result v0

    if-eqz v0, :cond_42

    .line 190
    new-instance p2, Lcom/helpshift/android/commons/downloader/runnable/FilteredViewExternalStorageDownloadRunnable;

    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    move-object v0, p2

    move-object v2, p1

    move-object v3, v5

    move-object v4, p3

    move-object v5, v7

    move-object v6, v8

    invoke-direct/range {v0 .. v6}, Lcom/helpshift/android/commons/downloader/runnable/FilteredViewExternalStorageDownloadRunnable;-><init>(Landroid/content/Context;Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-object p2

    .line 198
    :cond_42
    invoke-direct {p0}, Lcom/helpshift/android/commons/downloader/DownloadManager;->isExternalStoragePermissionGranted()Z

    move-result v0

    if-eqz v0, :cond_57

    .line 200
    new-instance v9, Lcom/helpshift/android/commons/downloader/runnable/ExternalStorageDownloadRunnable;

    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    iget-object v3, p2, Lcom/helpshift/android/commons/downloader/DownloadConfig;->externalStorageDirectoryPath:Ljava/lang/String;

    iget-boolean v4, p2, Lcom/helpshift/android/commons/downloader/DownloadConfig;->isNoMedia:Z

    move-object v0, v9

    move-object v2, p1

    move-object v6, p3

    invoke-direct/range {v0 .. v8}, Lcom/helpshift/android/commons/downloader/runnable/ExternalStorageDownloadRunnable;-><init>(Landroid/content/Context;Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Ljava/lang/String;ZLcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-object v9

    .line 211
    :cond_57
    new-instance p2, Lcom/helpshift/android/commons/downloader/runnable/InternalStorageDownloadRunnable;

    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    move-object v0, p2

    move-object v2, p1

    move-object v3, v5

    move-object v4, p3

    move-object v5, v7

    move-object v6, v8

    invoke-direct/range {v0 .. v6}, Lcom/helpshift/android/commons/downloader/runnable/InternalStorageDownloadRunnable;-><init>(Landroid/content/Context;Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-object p2

    .line 161
    :pswitch_65
    invoke-direct {p0}, Lcom/helpshift/android/commons/downloader/DownloadManager;->isScopedStorageEnabled()Z

    move-result v0

    if-eqz v0, :cond_79

    .line 162
    new-instance p2, Lcom/helpshift/android/commons/downloader/runnable/MediaStoreDownloadRunnable;

    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    move-object v0, p2

    move-object v2, p1

    move-object v3, v5

    move-object v4, p3

    move-object v5, v7

    move-object v6, v8

    invoke-direct/range {v0 .. v6}, Lcom/helpshift/android/commons/downloader/runnable/MediaStoreDownloadRunnable;-><init>(Landroid/content/Context;Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-object p2

    .line 170
    :cond_79
    invoke-direct {p0}, Lcom/helpshift/android/commons/downloader/DownloadManager;->isExternalStoragePermissionGranted()Z

    move-result v0

    if-eqz v0, :cond_8e

    .line 175
    new-instance v9, Lcom/helpshift/android/commons/downloader/runnable/ExternalStorageDownloadRunnable;

    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    iget-object v3, p2, Lcom/helpshift/android/commons/downloader/DownloadConfig;->externalStorageDirectoryPath:Ljava/lang/String;

    iget-boolean v4, p2, Lcom/helpshift/android/commons/downloader/DownloadConfig;->isNoMedia:Z

    move-object v0, v9

    move-object v2, p1

    move-object v6, p3

    invoke-direct/range {v0 .. v8}, Lcom/helpshift/android/commons/downloader/runnable/ExternalStorageDownloadRunnable;-><init>(Landroid/content/Context;Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Ljava/lang/String;ZLcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-object v9

    .line 185
    :cond_8e
    new-instance p1, Ljava/lang/IllegalStateException;

    const-string p2, "External storage permission is not granted on below Android-Q device"

    invoke-direct {p1, p2}, Ljava/lang/IllegalStateException;-><init>(Ljava/lang/String;)V

    throw p1

    .line 154
    :pswitch_96
    new-instance p2, Lcom/helpshift/android/commons/downloader/runnable/InternalStorageDownloadRunnable;

    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    move-object v0, p2

    move-object v2, p1

    move-object v3, v5

    move-object v4, p3

    move-object v5, v7

    move-object v6, v8

    invoke-direct/range {v0 .. v6}, Lcom/helpshift/android/commons/downloader/runnable/InternalStorageDownloadRunnable;-><init>(Landroid/content/Context;Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/storage/DownloadInProgressCacheDbStorage;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-object p2

    :pswitch_data_a4
    .packed-switch 0x1
        :pswitch_96
        :pswitch_65
        :pswitch_2e
    .end packed-switch
.end method

.method private getAvailableCacheFile(Ljava/lang/String;)Ljava/lang/String;
    .registers 6

    .line 106
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->cacheDbStorage:Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

    invoke-virtual {v0, p1}, Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;->getFilePath(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 107
    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    const/4 v2, 0x0

    if-eqz v1, :cond_e

    return-object v2

    .line 111
    :cond_e
    invoke-static {v0}, Lcom/helpshift/android/commons/downloader/HsUriUtils;->isValidUriPath(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_22

    .line 114
    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    invoke-static {v1, v0}, Lcom/helpshift/android/commons/downloader/HsUriUtils;->canReadFileAtUri(Landroid/content/Context;Ljava/lang/String;)Z

    move-result v1

    if-nez v1, :cond_34

    .line 116
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->cacheDbStorage:Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

    invoke-virtual {v0, p1}, Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;->removeFilePath(Ljava/lang/String;)V

    goto :goto_3b

    .line 121
    :cond_22
    new-instance v1, Ljava/io/File;

    invoke-direct {v1, v0}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    .line 123
    invoke-virtual {v1}, Ljava/io/File;->exists()Z

    move-result v3

    if-eqz v3, :cond_36

    invoke-virtual {v1}, Ljava/io/File;->canRead()Z

    move-result v1

    if-nez v1, :cond_34

    goto :goto_36

    :cond_34
    move-object v2, v0

    goto :goto_3b

    .line 125
    :cond_36
    :goto_36
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->cacheDbStorage:Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

    invoke-virtual {v0, p1}, Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;->removeFilePath(Ljava/lang/String;)V

    :goto_3b
    return-object v2
.end method

.method private getOnDownloadFinishListener(Lcom/helpshift/android/commons/downloader/DownloadConfig;)Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;
    .registers 3

    .line 225
    new-instance v0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/android/commons/downloader/DownloadManager$1;-><init>(Lcom/helpshift/android/commons/downloader/DownloadManager;Lcom/helpshift/android/commons/downloader/DownloadConfig;)V

    return-object v0
.end method

.method private getOnProgressChangedListener()Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;
    .registers 2

    .line 250
    new-instance v0, Lcom/helpshift/android/commons/downloader/DownloadManager$2;

    invoke-direct {v0, p0}, Lcom/helpshift/android/commons/downloader/DownloadManager$2;-><init>(Lcom/helpshift/android/commons/downloader/DownloadManager;)V

    return-object v0
.end method

.method private isExternalStoragePermissionGranted()Z
    .registers 7

    const-string v0, "android.permission.WRITE_EXTERNAL_STORAGE"

    const/4 v1, 0x0

    .line 273
    :try_start_3
    iget-object v2, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    invoke-virtual {v2}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v2

    .line 274
    iget-object v3, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->context:Landroid/content/Context;

    invoke-virtual {v3}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v3

    .line 275
    invoke-virtual {v3, v0, v2}, Landroid/content/pm/PackageManager;->checkPermission(Ljava/lang/String;Ljava/lang/String;)I

    move-result v2
    :try_end_13
    .catch Ljava/lang/Exception; {:try_start_3 .. :try_end_13} :catch_17

    if-nez v2, :cond_16

    const/4 v1, 0x1

    :cond_16
    return v1

    :catch_17
    move-exception v2

    const-string v3, "Helpshift_DownloadMngr"

    .line 278
    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    const-string v5, "Error checking for permission : "

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {v3, v0, v2}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    return v1
.end method

.method private isScopedStorageEnabled()Z
    .registers 3

    .line 285
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x1d

    if-lt v0, v1, :cond_d

    .line 286
    invoke-static {}, Landroid/os/Environment;->isExternalStorageLegacy()Z

    move-result v0

    xor-int/lit8 v0, v0, 0x1

    goto :goto_e

    :cond_d
    const/4 v0, 0x0

    :goto_e
    return v0
.end method


# virtual methods
.method public startDownload(Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/DownloadConfig;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V
    .registers 9

    .line 59
    iget-boolean v0, p2, Lcom/helpshift/android/commons/downloader/DownloadConfig;->useCache:Z

    if-eqz v0, :cond_17

    .line 60
    iget-object v0, p1, Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;->url:Ljava/lang/String;

    invoke-direct {p0, v0}, Lcom/helpshift/android/commons/downloader/DownloadManager;->getAvailableCacheFile(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 62
    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_17

    const/4 p2, 0x1

    .line 63
    iget-object p1, p1, Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;->url:Ljava/lang/String;

    invoke-interface {p5, p2, p1, v0}, Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;->onDownloadFinish(ZLjava/lang/String;Ljava/lang/Object;)V

    return-void

    .line 68
    :cond_17
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeDownloadFinishListeners:Ljava/util/concurrent/ConcurrentHashMap;

    iget-object v1, p1, Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;->url:Ljava/lang/String;

    .line 69
    invoke-virtual {v0, v1}, Ljava/util/concurrent/ConcurrentHashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/concurrent/ConcurrentLinkedQueue;

    .line 70
    iget-object v1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeProgressChangeListeners:Ljava/util/concurrent/ConcurrentHashMap;

    iget-object v2, p1, Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;->url:Ljava/lang/String;

    .line 71
    invoke-virtual {v1, v2}, Ljava/util/concurrent/ConcurrentHashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/util/concurrent/ConcurrentLinkedQueue;

    if-eqz v0, :cond_3a

    if-eqz v1, :cond_3a

    if-eqz p5, :cond_34

    .line 77
    invoke-virtual {v0, p5}, Ljava/util/concurrent/ConcurrentLinkedQueue;->add(Ljava/lang/Object;)Z

    :cond_34
    if-eqz p4, :cond_39

    .line 80
    invoke-virtual {v1, p4}, Ljava/util/concurrent/ConcurrentLinkedQueue;->add(Ljava/lang/Object;)Z

    :cond_39
    return-void

    .line 86
    :cond_3a
    new-instance v0, Ljava/util/concurrent/ConcurrentLinkedQueue;

    invoke-direct {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;-><init>()V

    .line 87
    new-instance v1, Ljava/util/concurrent/ConcurrentLinkedQueue;

    invoke-direct {v1}, Ljava/util/concurrent/ConcurrentLinkedQueue;-><init>()V

    if-eqz p5, :cond_49

    .line 89
    invoke-virtual {v0, p5}, Ljava/util/concurrent/ConcurrentLinkedQueue;->add(Ljava/lang/Object;)Z

    :cond_49
    if-eqz p4, :cond_4e

    .line 92
    invoke-virtual {v1, p4}, Ljava/util/concurrent/ConcurrentLinkedQueue;->add(Ljava/lang/Object;)Z

    .line 94
    :cond_4e
    iget-object p4, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeDownloadFinishListeners:Ljava/util/concurrent/ConcurrentHashMap;

    iget-object p5, p1, Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;->url:Ljava/lang/String;

    invoke-virtual {p4, p5, v0}, Ljava/util/concurrent/ConcurrentHashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 95
    iget-object p4, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeProgressChangeListeners:Ljava/util/concurrent/ConcurrentHashMap;

    iget-object p5, p1, Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;->url:Ljava/lang/String;

    invoke-virtual {p4, p5, v1}, Ljava/util/concurrent/ConcurrentHashMap;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 99
    invoke-direct {p0, p1, p2, p3}, Lcom/helpshift/android/commons/downloader/DownloadManager;->buildDownloadRunnable(Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/DownloadConfig;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;)Lcom/helpshift/android/commons/downloader/runnable/BaseDownloadRunnable;

    move-result-object p1

    .line 102
    iget-object p2, p0, Lcom/helpshift/android/commons/downloader/DownloadManager;->downloadExecutor:Ljava/util/concurrent/ThreadPoolExecutor;

    invoke-virtual {p2, p1}, Ljava/util/concurrent/ThreadPoolExecutor;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

###### Class com.helpshift.android.commons.downloader.DownloadManager.AnonymousClass1 (com.helpshift.android.commons.downloader.DownloadManager$1)
.class Lcom/helpshift/android/commons/downloader/DownloadManager$1;
.super Ljava/lang/Object;
.source "DownloadManager.java"

# interfaces
.implements Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/android/commons/downloader/DownloadManager;->getOnDownloadFinishListener(Lcom/helpshift/android/commons/downloader/DownloadConfig;)Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

.field final synthetic val$downloadConfig:Lcom/helpshift/android/commons/downloader/DownloadConfig;


# direct methods
.method constructor <init>(Lcom/helpshift/android/commons/downloader/DownloadManager;Lcom/helpshift/android/commons/downloader/DownloadConfig;)V
    .registers 3

    .line 225
    iput-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;->this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

    iput-object p2, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;->val$downloadConfig:Lcom/helpshift/android/commons/downloader/DownloadConfig;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onDownloadFinish(ZLjava/lang/String;Ljava/lang/Object;)V
    .registers 6

    if-eqz p1, :cond_15

    .line 228
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;->val$downloadConfig:Lcom/helpshift/android/commons/downloader/DownloadConfig;

    iget-boolean v0, v0, Lcom/helpshift/android/commons/downloader/DownloadConfig;->writeToFile:Z

    if-eqz v0, :cond_15

    .line 229
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;->this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

    invoke-static {v0}, Lcom/helpshift/android/commons/downloader/DownloadManager;->access$000(Lcom/helpshift/android/commons/downloader/DownloadManager;)Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;

    move-result-object v0

    invoke-virtual {p3}, Ljava/lang/Object;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, p2, v1}, Lcom/helpshift/android/commons/downloader/storage/DownloadManagerCacheDbStorage;->insertFilePath(Ljava/lang/String;Ljava/lang/String;)V

    .line 231
    :cond_15
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;->this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

    iget-object v0, v0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeDownloadFinishListeners:Ljava/util/concurrent/ConcurrentHashMap;

    .line 232
    invoke-virtual {v0, p2}, Ljava/util/concurrent/ConcurrentHashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/concurrent/ConcurrentLinkedQueue;

    if-eqz v0, :cond_45

    .line 234
    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;->iterator()Ljava/util/Iterator;

    move-result-object v0

    .line 236
    :cond_25
    :goto_25
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_37

    .line 237
    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;

    if-eqz v1, :cond_25

    .line 239
    invoke-interface {v1, p1, p2, p3}, Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;->onDownloadFinish(ZLjava/lang/String;Ljava/lang/Object;)V

    goto :goto_25

    .line 242
    :cond_37
    iget-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;->this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

    iget-object p1, p1, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeDownloadFinishListeners:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-virtual {p1, p2}, Ljava/util/concurrent/ConcurrentHashMap;->remove(Ljava/lang/Object;)Ljava/lang/Object;

    .line 243
    iget-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$1;->this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

    iget-object p1, p1, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeProgressChangeListeners:Ljava/util/concurrent/ConcurrentHashMap;

    invoke-virtual {p1, p2}, Ljava/util/concurrent/ConcurrentHashMap;->remove(Ljava/lang/Object;)Ljava/lang/Object;

    :cond_45
    return-void
.end method

###### Class com.helpshift.android.commons.downloader.DownloadManager.AnonymousClass2 (com.helpshift.android.commons.downloader.DownloadManager$2)
.class Lcom/helpshift/android/commons/downloader/DownloadManager$2;
.super Ljava/lang/Object;
.source "DownloadManager.java"

# interfaces
.implements Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/android/commons/downloader/DownloadManager;->getOnProgressChangedListener()Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;


# direct methods
.method constructor <init>(Lcom/helpshift/android/commons/downloader/DownloadManager;)V
    .registers 2

    .line 250
    iput-object p1, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$2;->this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onProgressChanged(Ljava/lang/String;I)V
    .registers 5

    .line 253
    iget-object v0, p0, Lcom/helpshift/android/commons/downloader/DownloadManager$2;->this$0:Lcom/helpshift/android/commons/downloader/DownloadManager;

    iget-object v0, v0, Lcom/helpshift/android/commons/downloader/DownloadManager;->activeProgressChangeListeners:Ljava/util/concurrent/ConcurrentHashMap;

    .line 254
    invoke-virtual {v0, p1}, Ljava/util/concurrent/ConcurrentHashMap;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/util/concurrent/ConcurrentLinkedQueue;

    if-eqz v0, :cond_22

    .line 257
    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;->iterator()Ljava/util/Iterator;

    move-result-object v0

    .line 259
    :cond_10
    :goto_10
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_22

    .line 260
    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;

    if-eqz v1, :cond_10

    .line 262
    invoke-interface {v1, p1, p2}, Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;->onProgressChanged(Ljava/lang/String;I)V

    goto :goto_10

    :cond_22
    return-void
.end method

###### Class com.helpshift.android.commons.downloader.DownloadManager.AnonymousClass3 (com.helpshift.android.commons.downloader.DownloadManager$3)
.class synthetic Lcom/helpshift/android/commons/downloader/DownloadManager$3;
.super Ljava/lang/Object;
.source "DownloadManager.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/android/commons/downloader/DownloadManager;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$android$commons$downloader$contracts$DownloadDirType:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 148
    invoke-static {}, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->values()[Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/android/commons/downloader/DownloadManager$3;->$SwitchMap$com$helpshift$android$commons$downloader$contracts$DownloadDirType:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/android/commons/downloader/DownloadManager$3;->$SwitchMap$com$helpshift$android$commons$downloader$contracts$DownloadDirType:[I

    sget-object v1, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->INTERNAL_ONLY:Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;

    invoke-virtual {v1}, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/android/commons/downloader/DownloadManager$3;->$SwitchMap$com$helpshift$android$commons$downloader$contracts$DownloadDirType:[I

    sget-object v1, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->EXTERNAL_ONLY:Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;

    invoke-virtual {v1}, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/android/commons/downloader/DownloadManager$3;->$SwitchMap$com$helpshift$android$commons$downloader$contracts$DownloadDirType:[I

    sget-object v1, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->EXTERNAL_OR_INTERNAL:Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;

    invoke-virtual {v1}, Lcom/helpshift/android/commons/downloader/contracts/DownloadDirType;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    return-void
.end method
