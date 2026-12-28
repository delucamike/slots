package com.helpshift.common;

/* JADX INFO: loaded from: classes.dex */
public interface FetchDataFromThread<T, R> {
    void onDataFetched(T t);

    void onFailure(R r);
}
