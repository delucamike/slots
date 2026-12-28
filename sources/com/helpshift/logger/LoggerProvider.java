package com.helpshift.logger;

import android.content.Context;
import java.util.HashMap;

/* JADX INFO: loaded from: classes.dex */
public class LoggerProvider {
    private static HashMap<String, ILogger> hsLoggerInstances = new HashMap<>();
    private static final Object loggerInstanceLock = new Object();

    public static ILogger getLoggerInstance(Context context, String str, String str2) {
        ILogger logger;
        if (context == null) {
            return null;
        }
        synchronized (loggerInstanceLock) {
            logger = hsLoggerInstances.get(str);
            if (logger == null) {
                logger = new Logger(context, str, str2);
                hsLoggerInstances.put(str, logger);
            }
        }
        return logger;
    }
}
