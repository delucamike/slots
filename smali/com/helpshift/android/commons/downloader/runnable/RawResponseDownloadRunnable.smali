###### Class com.helpshift.android.commons.downloader.runnable.RawResponseDownloadRunnable (com.helpshift.android.commons.downloader.runnable.RawResponseDownloadRunnable)
.class public Lcom/helpshift/android/commons/downloader/runnable/RawResponseDownloadRunnable;
.super Lcom/helpshift/android/commons/downloader/runnable/BaseDownloadRunnable;
.source "RawResponseDownloadRunnable.java"


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_RawDownRun"


# direct methods
.method public constructor <init>(Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V
    .registers 5

    .line 24
    invoke-direct {p0, p1, p2, p3, p4}, Lcom/helpshift/android/commons/downloader/runnable/BaseDownloadRunnable;-><init>(Lcom/helpshift/android/commons/downloader/contracts/DownloadRequestedFileInfo;Lcom/helpshift/android/commons/downloader/contracts/NetworkAuthDataFetcher;Lcom/helpshift/android/commons/downloader/contracts/OnProgressChangedListener;Lcom/helpshift/android/commons/downloader/contracts/OnDownloadFinishListener;)V

    return-void
.end method


# virtual methods
.method protected clearCache()V
    .registers 1

    return-void
.end method

.method protected getAlreadyDownloadedBytes()J
    .registers 3

    const-wide/16 v0, 0x0

    return-wide v0
.end method

.method protected isGzipSupported()Z
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

.method protected processHttpResponse(Ljava/io/InputStream;I)V
    .registers 5

    .line 46
    new-instance p2, Ljava/io/InputStreamReader;

    invoke-direct {p2, p1}, Ljava/io/InputStreamReader;-><init>(Ljava/io/InputStream;)V

    .line 47
    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    .line 49
    new-instance v0, Ljava/io/BufferedReader;

    invoke-direct {v0, p2}, Ljava/io/BufferedReader;-><init>(Ljava/io/Reader;)V

    .line 51
    :goto_f
    :try_start_f
    invoke-virtual {v0}, Ljava/io/BufferedReader;->readLine()Ljava/lang/String;

    move-result-object p2

    if-eqz p2, :cond_21

    .line 52
    invoke-virtual {p1, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;
    :try_end_18
    .catch Ljava/io/IOException; {:try_start_f .. :try_end_18} :catch_19

    goto :goto_f

    :catch_19
    move-exception p2

    const-string v0, "Helpshift_RawDownRun"

    const-string v1, "IO Exception while reading response"

    .line 56
    invoke-static {v0, v1, p2}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :cond_21
    const/4 p2, 0x1

    .line 61
    :try_start_22
    new-instance v0, Lorg/json/JSONObject;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    .line 62
    invoke-virtual {p0, p2, v0}, Lcom/helpshift/android/commons/downloader/runnable/RawResponseDownloadRunnable;->notifyDownloadFinish(ZLjava/lang/Object;)V
    :try_end_2e
    .catch Lorg/json/JSONException; {:try_start_22 .. :try_end_2e} :catch_2f

    goto :goto_3f

    .line 66
    :catch_2f
    :try_start_2f
    new-instance v0, Lorg/json/JSONArray;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-direct {v0, v1}, Lorg/json/JSONArray;-><init>(Ljava/lang/String;)V

    .line 67
    invoke-virtual {p0, p2, v0}, Lcom/helpshift/android/commons/downloader/runnable/RawResponseDownloadRunnable;->notifyDownloadFinish(ZLjava/lang/Object;)V
    :try_end_3b
    .catch Lorg/json/JSONException; {:try_start_2f .. :try_end_3b} :catch_3c

    goto :goto_3f

    .line 70
    :catch_3c
    invoke-virtual {p0, p2, p1}, Lcom/helpshift/android/commons/downloader/runnable/RawResponseDownloadRunnable;->notifyDownloadFinish(ZLjava/lang/Object;)V

    :goto_3f
    return-void
.end method
