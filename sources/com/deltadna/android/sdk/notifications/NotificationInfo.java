package com.deltadna.android.sdk.notifications;

import java.io.Serializable;
import java.util.Locale;

/* JADX INFO: loaded from: classes.dex */
public class NotificationInfo implements Serializable {
    public final int id;
    public final PushMessage message;

    NotificationInfo(int i, PushMessage pushMessage) {
        this.id = i;
        this.message = pushMessage;
    }

    public String toString() {
        return String.format(Locale.US, "%s{id: %d, message: %s}", getClass().getSimpleName(), Integer.valueOf(this.id), this.message);
    }
}
