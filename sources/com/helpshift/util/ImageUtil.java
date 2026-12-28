package com.helpshift.util;

import android.content.Context;
import android.content.res.Resources;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.net.Uri;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.util.Arrays;
import java.util.HashSet;
import java.util.Set;

/* JADX INFO: loaded from: classes.dex */
public class ImageUtil {
    private static final String TAG = "Helpshift_ImageUtil";
    private static final Set<String> resizableImageMimeTypes = new HashSet(Arrays.asList("image/jpeg", "image/png", "image/x-png", "image/x-citrix-pjpeg", "image/pjpeg"));
    private static Set<String> supportedImageMimeTypes = new HashSet(Arrays.asList("image/jpeg", "image/png", "image/bmp"));

    public static int calculateReqHeight(int i, int i2, int i3) {
        return (int) ((i2 / i) * i3);
    }

    public static boolean isSupportedImageMimeType(String str) {
        return supportedImageMimeTypes.contains(str);
    }

    public static boolean isImageFileFormatSupported(String str) {
        return isSupportedImageMimeType(FileUtil.getMimeType(str));
    }

    public static boolean isResizableImage(String str) {
        return resizableImageMimeTypes.contains(FileUtil.getMimeType(str));
    }

    public static boolean isResizableImage(Uri uri, Context context) {
        return resizableImageMimeTypes.contains(context.getContentResolver().getType(uri));
    }

    public static Bitmap getBitmap(String str, int i) {
        if (android.text.TextUtils.isEmpty(str)) {
            return null;
        }
        File file = new File(str);
        if (!file.canRead()) {
            return null;
        }
        int i2 = 1;
        int i3 = 0;
        do {
            try {
                BitmapFactory.Options options = new BitmapFactory.Options();
                options.inSampleSize = i2;
                options.inJustDecodeBounds = false;
                return BitmapFactory.decodeFile(file.getAbsolutePath(), options);
            } catch (OutOfMemoryError unused) {
                i2 = i > 0 ? i : i2 * 2;
                i3++;
            }
        } while (i3 != 3);
        return null;
    }

    public static Bitmap getBitmap(Resources resources, int i, int i2) {
        int i3 = 1;
        int i4 = 0;
        do {
            try {
                BitmapFactory.Options options = new BitmapFactory.Options();
                options.inSampleSize = i3;
                options.inJustDecodeBounds = false;
                return BitmapFactory.decodeResource(resources, i, options);
            } catch (OutOfMemoryError unused) {
                i3 = i2 > 0 ? i2 : i3 * 2;
                i4++;
            }
        } while (i4 != 3);
        return null;
    }

    private static Bitmap getBitmapWithMaxDimension(Bitmap bitmap, int i) {
        int width = bitmap.getWidth();
        int height = bitmap.getHeight();
        float fMax = i / Math.max(height, width);
        return fMax >= 1.0f ? bitmap : Bitmap.createScaledBitmap(bitmap, (int) (width * fMax), (int) (height * fMax), true);
    }

    public static void scaleDownAndSave(String str, int i) throws Throwable {
        if (android.text.TextUtils.isEmpty(str) || i <= 0) {
            return;
        }
        File file = new File(str);
        BitmapFactory.Options options = new BitmapFactory.Options();
        options.inJustDecodeBounds = true;
        BitmapFactory.decodeFile(file.getAbsolutePath(), options);
        int i2 = options.outHeight;
        float f = options.outWidth;
        float f2 = i2;
        int iSqrt = ((int) Math.sqrt(i * 25 * (f / f2))) * 100;
        options.inSampleSize = calculateInSampleSize(options, iSqrt, (int) (iSqrt * (f2 / f)));
        if (options.inSampleSize > 1) {
            options.inJustDecodeBounds = false;
            Bitmap bitmapDecodeFile = BitmapFactory.decodeFile(str, options);
            if (bitmapDecodeFile != null) {
                saveBitmapToFile(bitmapDecodeFile, str, FileUtil.getMimeType(str));
            }
        }
    }

    public static void scaleDownAndSaveWithMaxDimension(String str, int i) throws Throwable {
        if (android.text.TextUtils.isEmpty(str)) {
            return;
        }
        File file = new File(str);
        BitmapFactory.Options options = new BitmapFactory.Options();
        options.inJustDecodeBounds = true;
        BitmapFactory.decodeFile(file.getAbsolutePath(), options);
        int i2 = options.outHeight;
        int i3 = options.outWidth;
        float fMax = i / Math.max(i2, i3);
        if (fMax < 1.0f) {
            options.inSampleSize = calculateInSampleSize(options, (int) (i3 * fMax), (int) (i2 * fMax));
            options.inJustDecodeBounds = false;
            Bitmap bitmapDecodeFile = BitmapFactory.decodeFile(str, options);
            if (bitmapDecodeFile != null) {
                saveBitmapToFile(getBitmapWithMaxDimension(bitmapDecodeFile, i), str, FileUtil.getMimeType(str));
            }
        }
    }

    public static int calculateInSampleSize(int i, int i2, int i3, int i4) {
        int i5 = 1;
        if (i2 > i4 || i > i3) {
            int i6 = i2 / 2;
            int i7 = i / 2;
            while (i6 / i5 > i4 && i7 / i5 > i3) {
                i5 *= 2;
            }
        }
        return i5;
    }

    public static int calculateInSampleSize(BitmapFactory.Options options, int i, int i2) {
        return calculateInSampleSize(options.outWidth, options.outHeight, i, i2);
    }

    private static void saveBitmapToFile(Bitmap bitmap, String str, String str2) throws Throwable {
        Bitmap.CompressFormat compressFormat;
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        if (str2.contains("png")) {
            compressFormat = Bitmap.CompressFormat.PNG;
        } else {
            compressFormat = Bitmap.CompressFormat.JPEG;
        }
        if (bitmap.compress(compressFormat, 70, byteArrayOutputStream)) {
            byte[] byteArray = byteArrayOutputStream.toByteArray();
            FileOutputStream fileOutputStream = null;
            try {
                try {
                    FileOutputStream fileOutputStream2 = new FileOutputStream(str, false);
                    try {
                        fileOutputStream2.write(byteArray);
                        fileOutputStream2.flush();
                        IOUtils.closeQuitely(byteArrayOutputStream);
                        IOUtils.closeQuitely(fileOutputStream2);
                    } catch (IOException e) {
                        e = e;
                        fileOutputStream = fileOutputStream2;
                        HSLogger.d(TAG, "saveBitmapToFile : ", e);
                        IOUtils.closeQuitely(byteArrayOutputStream);
                        IOUtils.closeQuitely(fileOutputStream);
                    } catch (Throwable th) {
                        th = th;
                        fileOutputStream = fileOutputStream2;
                        IOUtils.closeQuitely(byteArrayOutputStream);
                        IOUtils.closeQuitely(fileOutputStream);
                        throw th;
                    }
                } catch (IOException e2) {
                    e = e2;
                }
            } catch (Throwable th2) {
                th = th2;
            }
        } else {
            HSLogger.e(TAG, "saveBitmapToFile : Compression Failed");
        }
    }
}
