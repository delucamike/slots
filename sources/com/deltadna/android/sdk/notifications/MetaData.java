package com.deltadna.android.sdk.notifications;

import android.content.Context;
import android.content.pm.PackageManager;
import android.os.Bundle;

/* JADX INFO: loaded from: classes.dex */
class MetaData {
    static final String APPLICATION_ID = "ddna_application_id";
    static final String NOTIFICATION_ICON = "ddna_notification_icon";
    static final String NOTIFICATION_LARGE_ICON = "ddna_notification_large_icon";
    static final String NOTIFICATION_TITLE = "ddna_notification_title";
    static final String SENDER_ID = "ddna_sender_id";

    @Deprecated
    static final String START_LAUNCH_INTENT = "ddna_start_launch_intent";
    static Bundle values;

    static synchronized Bundle get(Context context) {
        if (values == null) {
            try {
                values = context.getPackageManager().getApplicationInfo(context.getPackageName(), 128).metaData;
                if (values == null) {
                    values = Bundle.EMPTY;
                }
            } catch (PackageManager.NameNotFoundException e) {
                throw new RuntimeException(e);
            }
        }
        return values;
    }

    private MetaData() {
    }
}
