package com.helpshift.support.util;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.ImageDecoder;
import android.graphics.Matrix;
import android.media.ExifInterface;
import android.net.Uri;
import android.os.Build;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.RequiresApi;
import android.text.TextUtils;
import android.util.Size;
import com.helpshift.android.commons.downloader.HsUriUtils;
import com.helpshift.common.domain.AttachmentFileManagerDM;
import com.helpshift.conversation.dto.ImagePickerFile;
import com.helpshift.support.HSApiData;
import com.helpshift.util.FileUtil;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;
import com.helpshift.util.IOUtils;
import com.helpshift.util.ImageUtil;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.util.UUID;

/* JADX INFO: loaded from: classes.dex */
public final class AttachmentUtil {
    private static final int IMAGE_MAX_DIMENSION = 1024;
    private static final String TAG = "Helpshift_AttachUtil";

    @RequiresApi(28)
    private static Bitmap loadBitmap(Uri uri, final int i, final boolean z) {
        try {
            return ImageDecoder.decodeBitmap(ImageDecoder.createSource(HelpshiftContext.getApplicationContext().getContentResolver(), uri), new ImageDecoder.OnHeaderDecodedListener() { // from class: com.helpshift.support.util.AttachmentUtil.1
                @Override // android.graphics.ImageDecoder.OnHeaderDecodedListener
                public void onHeaderDecoded(@NonNull ImageDecoder imageDecoder, @NonNull ImageDecoder.ImageInfo imageInfo, @NonNull ImageDecoder.Source source) {
                    Size size = imageInfo.getSize();
                    int width = size.getWidth();
                    int height = size.getHeight();
                    int i2 = 4;
                    if (i > 0 && width > 0 && height > 0) {
                        int iCalculateInSampleSize = ImageUtil.calculateInSampleSize(width, height, i, ImageUtil.calculateReqHeight(width, height, i));
                        if (iCalculateInSampleSize < 4) {
                            iCalculateInSampleSize++;
                        }
                        i2 = iCalculateInSampleSize;
                    }
                    if (!z) {
                        imageDecoder.setAllocator(1);
                    }
                    imageDecoder.setTargetSampleSize(i2);
                }
            });
        } catch (IOException e) {
            HSLogger.e(TAG, "Error while building bitmap from uri", e);
            return null;
        }
    }

    private static Bitmap loadBitmap(String str, int i) {
        int exifRotation;
        if (!doesFilePathExistAndCanRead(str)) {
            return null;
        }
        BitmapFactory.Options options = new BitmapFactory.Options();
        if (i > 0) {
            int iCalculateReqHeight = ImageUtil.calculateReqHeight(options.outWidth, options.outHeight, i);
            options.inJustDecodeBounds = true;
            BitmapFactory.decodeFile(str, options);
            options.inSampleSize = ImageUtil.calculateInSampleSize(options, i, iCalculateReqHeight);
            if (options.inSampleSize < 4) {
                options.inSampleSize++;
            }
        } else {
            options.inSampleSize = 4;
        }
        options.inJustDecodeBounds = false;
        Bitmap bitmapDecodeFile = BitmapFactory.decodeFile(str, options);
        if (bitmapDecodeFile == null || (exifRotation = getExifRotation(str)) == 0) {
            return bitmapDecodeFile;
        }
        Matrix matrix = new Matrix();
        matrix.preRotate(exifRotation);
        return Bitmap.createBitmap(bitmapDecodeFile, 0, 0, bitmapDecodeFile.getWidth(), bitmapDecodeFile.getHeight(), matrix, false);
    }

    public static Bitmap getBitmap(String str, int i, boolean z) {
        Uri uri;
        if (HsUriUtils.isValidUriPath(str)) {
            try {
                uri = Uri.parse(str);
            } catch (Exception e) {
                HSLogger.e(TAG, "Error while converting to uri from file path", e);
                uri = null;
            }
            if (uri == null || Build.VERSION.SDK_INT < 28) {
                return null;
            }
            return loadBitmap(uri, i, z);
        }
        return loadBitmap(str, i);
    }

    private static boolean doesFilePathExistAndCanRead(String str) {
        if (TextUtils.isEmpty(str)) {
            return false;
        }
        File file = new File(str);
        return file.exists() && file.canRead();
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v0, types: [com.helpshift.support.HSApiData] */
    /* JADX WARN: Type inference failed for: r1v1 */
    /* JADX WARN: Type inference failed for: r1v2 */
    /* JADX WARN: Type inference failed for: r1v3, types: [java.io.Closeable] */
    /* JADX WARN: Type inference failed for: r1v4, types: [java.io.Closeable] */
    /* JADX WARN: Type inference failed for: r1v5 */
    /* JADX WARN: Type inference failed for: r1v6, types: [java.io.Closeable] */
    /* JADX WARN: Type inference failed for: r1v7, types: [java.io.FileInputStream, java.io.InputStream] */
    /* JADX WARN: Type inference failed for: r1v8 */
    /* JADX WARN: Type inference failed for: r1v9 */
    /* JADX WARN: Type inference failed for: r3v0 */
    /* JADX WARN: Type inference failed for: r3v1 */
    /* JADX WARN: Type inference failed for: r3v2, types: [java.io.Closeable] */
    /* JADX WARN: Type inference failed for: r3v3 */
    public static String copyAttachment(String str, String str2) throws Throwable {
        FileOutputStream fileOutputStreamOpenFileOutput;
        ?? r1;
        Context applicationContext = HelpshiftContext.getApplicationContext();
        ?? hSApiData = new HSApiData(applicationContext);
        ?? r3 = 0;
        r3 = 0;
        try {
            try {
                String strBuildLocalAttachmentCopyFileName = buildLocalAttachmentCopyFileName(str2, FileUtil.getFileExtension(str));
                File file = new File(applicationContext.getFilesDir(), strBuildLocalAttachmentCopyFileName);
                String absolutePath = file.getAbsolutePath();
                if (file.exists()) {
                    fileOutputStreamOpenFileOutput = null;
                    r1 = 0;
                } else {
                    hSApiData.storeFile(strBuildLocalAttachmentCopyFileName);
                    hSApiData = new FileInputStream(new File(str));
                    try {
                        fileOutputStreamOpenFileOutput = applicationContext.openFileOutput(strBuildLocalAttachmentCopyFileName, 0);
                        try {
                            byte[] bArr = new byte[1024];
                            while (true) {
                                int i = hSApiData.read(bArr);
                                if (i == -1) {
                                    break;
                                }
                                fileOutputStreamOpenFileOutput.write(bArr, 0, i);
                            }
                            r1 = hSApiData;
                            if (ImageUtil.isResizableImage(absolutePath)) {
                                ImageUtil.scaleDownAndSaveWithMaxDimension(absolutePath, 1024);
                                r1 = hSApiData;
                            }
                        } catch (NullPointerException e) {
                            e = e;
                            HSLogger.d(TAG, "NPE", e);
                            IOUtils.closeQuitely(fileOutputStreamOpenFileOutput);
                            IOUtils.closeQuitely(hSApiData);
                            return null;
                        }
                    } catch (NullPointerException e2) {
                        e = e2;
                        fileOutputStreamOpenFileOutput = null;
                    } catch (Throwable th) {
                        th = th;
                        IOUtils.closeQuitely(r3);
                        IOUtils.closeQuitely(hSApiData);
                        throw th;
                    }
                }
                IOUtils.closeQuitely(fileOutputStreamOpenFileOutput);
                IOUtils.closeQuitely(r1);
                return absolutePath;
            } catch (Throwable th2) {
                th = th2;
                r3 = str2;
            }
        } catch (NullPointerException e3) {
            e = e3;
            fileOutputStreamOpenFileOutput = null;
            hSApiData = 0;
        } catch (Throwable th3) {
            th = th3;
            hSApiData = 0;
        }
    }

    public static void copyAttachment(@NonNull ImagePickerFile imagePickerFile, @Nullable String str) throws IOException {
        InputStream inputStreamOpenInputStream;
        FileOutputStream fileOutputStreamOpenFileOutput;
        Uri uri = (Uri) imagePickerFile.transientUri;
        if (uri == null) {
            HSLogger.d(TAG, "Can't proceed if uri is null");
            return;
        }
        Context applicationContext = HelpshiftContext.getApplicationContext();
        HSApiData hSApiData = new HSApiData(applicationContext);
        FileOutputStream fileOutputStream = null;
        try {
            String strBuildLocalAttachmentCopyFileName = buildLocalAttachmentCopyFileName(str, FileUtil.getFileExtensionFromMimeType(applicationContext, uri));
            File file = new File(applicationContext.getFilesDir(), strBuildLocalAttachmentCopyFileName);
            String absolutePath = file.getAbsolutePath();
            if (!file.exists()) {
                hSApiData.storeFile(strBuildLocalAttachmentCopyFileName);
                inputStreamOpenInputStream = applicationContext.getContentResolver().openInputStream(uri);
                try {
                    fileOutputStreamOpenFileOutput = applicationContext.openFileOutput(strBuildLocalAttachmentCopyFileName, 0);
                    try {
                        byte[] bArr = new byte[8192];
                        while (true) {
                            int i = inputStreamOpenInputStream.read(bArr);
                            if (i == -1) {
                                break;
                            } else {
                                fileOutputStreamOpenFileOutput.write(bArr, 0, i);
                            }
                        }
                        imagePickerFile.filePath = absolutePath;
                        imagePickerFile.isFileCompressionAndCopyingDone = true;
                        if (ImageUtil.isResizableImage(absolutePath)) {
                            ImageUtil.scaleDownAndSaveWithMaxDimension(absolutePath, 1024);
                        }
                    } catch (Throwable th) {
                        th = th;
                        fileOutputStream = fileOutputStreamOpenFileOutput;
                        IOUtils.closeQuitely(fileOutputStream);
                        IOUtils.closeQuitely(inputStreamOpenInputStream);
                        throw th;
                    }
                } catch (Throwable th2) {
                    th = th2;
                }
            } else {
                imagePickerFile.filePath = absolutePath;
                imagePickerFile.isFileCompressionAndCopyingDone = true;
                fileOutputStreamOpenFileOutput = null;
                inputStreamOpenInputStream = null;
            }
            IOUtils.closeQuitely(fileOutputStreamOpenFileOutput);
            IOUtils.closeQuitely(inputStreamOpenInputStream);
        } catch (Throwable th3) {
            th = th3;
            inputStreamOpenInputStream = null;
        }
    }

    private static String buildLocalAttachmentCopyFileName(@Nullable String str, String str2) {
        if (str == null) {
            str = AttachmentFileManagerDM.LOCAL_RSC_MESSAGE_PREFIX + UUID.randomUUID().toString();
        }
        String str3 = str + "0-thumbnail";
        if (str2 == null) {
            return str3;
        }
        return str3 + "." + str2;
    }

    public static String getFileName(String str) {
        return str != null ? new File(str).getName() : "";
    }

    private static int getExifRotation(String str) {
        try {
            String mimeType = FileUtil.getMimeType(str);
            if (mimeType != null && mimeType.contains("jpeg")) {
                int attributeInt = new ExifInterface(str).getAttributeInt("Orientation", 1);
                if (attributeInt == 6) {
                    return 90;
                }
                if (attributeInt == 3) {
                    return 180;
                }
                return attributeInt == 8 ? 270 : 0;
            }
        } catch (Exception e) {
            HSLogger.e(TAG, "Exception in getting exif rotation", e);
        }
        return 0;
    }
}
