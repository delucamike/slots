package com.helpshift.downloader;

/* JADX INFO: loaded from: classes.dex */
public interface SupportDownloadStateChangeListener {
    void onFailure(String str);

    void onProgressChange(String str, int i);

    void onSuccess(String str, String str2);
}
