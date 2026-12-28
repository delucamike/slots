package com.helpshift.common;

/* JADX INFO: loaded from: classes.dex */
public interface AutoRetriableDM {
    void sendFailedApiCalls(AutoRetryFailedEventDM.EventType eventType);
}
