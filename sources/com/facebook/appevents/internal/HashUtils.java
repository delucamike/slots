package com.facebook.appevents.internal;

import android.support.annotation.Nullable;
import java.io.BufferedInputStream;
import java.io.File;
import java.io.FileInputStream;
import java.math.BigInteger;
import java.security.MessageDigest;

/* JADX INFO: loaded from: classes.dex */
final class HashUtils {
    private static final String MD5 = "MD5";

    HashUtils() {
    }

    @Nullable
    public static final String computeChecksum(String str) throws Exception {
        return computeFileMd5(new File(str));
    }

    @Nullable
    private static String computeFileMd5(File file) throws Exception {
        int i;
        BufferedInputStream bufferedInputStream = new BufferedInputStream(new FileInputStream(file), 1024);
        Throwable th = null;
        try {
            MessageDigest messageDigest = MessageDigest.getInstance(MD5);
            byte[] bArr = new byte[1024];
            do {
                i = bufferedInputStream.read(bArr);
                if (i > 0) {
                    messageDigest.update(bArr, 0, i);
                }
            } while (i != -1);
            String string = new BigInteger(1, messageDigest.digest()).toString(16);
            bufferedInputStream.close();
            return string;
        } catch (Throwable th2) {
            if (0 != 0) {
                try {
                    bufferedInputStream.close();
                } catch (Throwable th3) {
                    th.addSuppressed(th3);
                }
            } else {
                bufferedInputStream.close();
            }
            throw th2;
        }
    }
}
