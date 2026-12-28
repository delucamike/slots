package com.helpshift.network.response;

/* JADX INFO: loaded from: classes.dex */
public interface ResponseParser<T> {
    Response<T> parseResponse(NetworkResponse networkResponse);
}
