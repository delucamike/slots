package com.helpshift.support.widget;

import android.content.ActivityNotFoundException;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.provider.MediaStore;
import android.support.v4.app.Fragment;
import com.helpshift.common.StringUtils;
import com.helpshift.common.platform.Device;
import com.helpshift.conversation.dto.ImagePickerFile;
import com.helpshift.support.widget.ImagePicker.ImagePickerListener;
import com.helpshift.util.FileUtil;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;
import com.helpshift.util.ImageUtil;
import java.lang.ref.WeakReference;
import java.util.Arrays;
import java.util.HashSet;
import java.util.UUID;

/* JADX INFO: loaded from: classes.dex */
public class ImagePicker<T extends Fragment & ImagePickerListener> {
    public static final int IMAGE_FILE_NOT_FOUND = -1;
    public static final int IMAGE_FILE_SIZE_LIMIT_EXCEEDED = -3;
    public static final int INVALID_IMAGE_URI = -2;
    private static final long MAX_IMAGE_FILE_SIZE_LIMIT = 26214400;
    public static final int NO_APPS_TO_OPEN_IMAGES_INTENT = -4;
    public static final int PICK_IMAGE_REQUEST_ID = 1;
    public static final int PICK_IMAGE_WITHOUT_PERMISSIONS_REQUEST_ID = 2;
    private static final String TAG = "Helpshift_ImagePicker";
    private final String KEY_EXTRA_DATA = "key_extra_data";
    private Device device = HelpshiftContext.getPlatform().getDevice();
    private Bundle extraData;
    private WeakReference<T> imagePickerListenerRef;

    public interface ImagePickerListener {
        void askForReadStoragePermission();

        void onImagePickerResultFailure(int i, Long l);

        void onImagePickerResultSuccess(ImagePickerFile imagePickerFile, Bundle bundle);
    }

    public ImagePicker(T t) {
        this.imagePickerListenerRef = new WeakReference<>(t);
    }

    public void checkPermissionAndLaunchImagePicker(Bundle bundle) {
        HSLogger.d(TAG, "Checking permission before launching attachment picker");
        switch (this.device.checkPermission(Device.PermissionType.READ_STORAGE)) {
            case AVAILABLE:
                launchImagePicker(bundle);
                break;
            case UNAVAILABLE:
                HSLogger.d(TAG, "READ_STORAGE permission is not granted and can't be requested, starting alternate flow");
                launchImagePicker(bundle, 2);
                break;
            case REQUESTABLE:
                HSLogger.d(TAG, "READ_STORAGE permission is not granted but can be requested");
                T t = this.imagePickerListenerRef.get();
                if (t != null) {
                    t.askForReadStoragePermission();
                }
                break;
        }
    }

    public void launchImagePicker(Bundle bundle) {
        launchImagePicker(bundle, 1);
    }

    private void launchImagePicker(Bundle bundle, int i) {
        Intent intent;
        this.extraData = bundle;
        HSLogger.d(TAG, "Launching attachment picker now, flowRequestCode: " + i);
        Context applicationContext = HelpshiftContext.getApplicationContext();
        int oSVersionNumber = HelpshiftContext.getPlatform().getDevice().getOSVersionNumber();
        if (i == 2 && oSVersionNumber >= 19) {
            intent = new Intent("android.intent.action.OPEN_DOCUMENT");
            intent.setType("image/*");
            intent.addFlags(1);
            intent.putExtra("android.intent.extra.LOCAL_ONLY", true);
        } else {
            Intent intent2 = new Intent("android.intent.action.PICK", MediaStore.Images.Media.EXTERNAL_CONTENT_URI);
            if (intent2.resolveActivity(applicationContext.getPackageManager()) != null) {
                startActivityForResult(intent2, i);
                return;
            }
            Intent intent3 = new Intent("android.intent.action.GET_CONTENT");
            intent3.setType("image/*");
            if (oSVersionNumber >= 11) {
                intent3.putExtra("android.intent.extra.LOCAL_ONLY", true);
            }
            intent = intent3;
        }
        if (intent.resolveActivity(applicationContext.getPackageManager()) == null) {
            HSLogger.e(TAG, "No app found for handling image pick intent " + intent);
            sendImagePickerResultFailureCallback(-4, null);
            return;
        }
        startActivityForResult(intent, i);
    }

    public void onImagePickRequestResult(int i, Intent intent) {
        Uri data = intent.getData();
        if (i == 1) {
            HSLogger.d(TAG, "Processing image uri with flow when permissions are available");
            processUriForAttachment(data);
        } else if (i == 2) {
            HSLogger.d(TAG, "Processing image uri with flow when permissions are not available");
            int flags = intent.getFlags() & 1;
            if (Build.VERSION.SDK_INT >= 19) {
                HelpshiftContext.getApplicationContext().getContentResolver().takePersistableUriPermission(data, flags);
            }
            processUriForAttachment(data);
        }
    }

    private void processUriForAttachment(Uri uri) {
        if (isImageUriValid(uri)) {
            Context applicationContext = HelpshiftContext.getApplicationContext();
            if (FileUtil.doesFileFromUriExistAndCanRead(uri, applicationContext)) {
                ImagePickerFile imagePickerFileCreateImagePickerFileFromUri = createImagePickerFileFromUri(uri);
                Long l = imagePickerFileCreateImagePickerFileFromUri.originalFileSize;
                if (l == null || l.longValue() <= MAX_IMAGE_FILE_SIZE_LIMIT || ImageUtil.isResizableImage(uri, applicationContext)) {
                    HSLogger.d(TAG, "Image picker result success, path: " + uri);
                    sendImagePickerResultSuccessCallback(imagePickerFileCreateImagePickerFileFromUri, this.extraData);
                    return;
                }
                HSLogger.d(TAG, "Image picker file size limit exceeded (in bytes): " + l + ", returning failure");
                sendImagePickerResultFailureCallback(-3, Long.valueOf(MAX_IMAGE_FILE_SIZE_LIMIT));
                return;
            }
            HSLogger.d(TAG, "Image picker file reading error, returning failure");
            sendImagePickerResultFailureCallback(-1, null);
            return;
        }
        HSLogger.d(TAG, "Image picker file invalid mime type, returning failure");
        sendImagePickerResultFailureCallback(-2, null);
    }

    /* JADX WARN: Code duplicated, block: B:22:0x0069  */
    private ImagePickerFile createImagePickerFileFromUri(Uri uri) {
        String string;
        String string2;
        Cursor cursorQuery = HelpshiftContext.getApplicationContext().getContentResolver().query(uri, null, null, null, null);
        Long lValueOf = null;
        if (cursorQuery != null) {
            try {
                if (cursorQuery.moveToFirst()) {
                    string = cursorQuery.getString(cursorQuery.getColumnIndex("_display_name"));
                    if (StringUtils.isEmpty(string)) {
                        string = UUID.randomUUID().toString();
                    }
                    int columnIndex = cursorQuery.getColumnIndex("_size");
                    if (!cursorQuery.isNull(columnIndex) && (string2 = cursorQuery.getString(columnIndex)) != null) {
                        try {
                            lValueOf = Long.valueOf(string2);
                        } catch (NumberFormatException e) {
                            HSLogger.d(TAG, "Error getting size due to " + e);
                        }
                    }
                } else {
                    string = null;
                }
            } catch (Throwable th) {
                if (cursorQuery != null) {
                    cursorQuery.close();
                }
                throw th;
            }
        } else {
            string = null;
        }
        if (cursorQuery != null) {
            cursorQuery.close();
        }
        return new ImagePickerFile(uri, string, lValueOf);
    }

    private boolean isImageUriValid(Uri uri) {
        return new HashSet(Arrays.asList("image/jpeg", "image/png", "image/gif", "image/x-png", "image/x-citrix-pjpeg", "image/x-citrix-gif", "image/pjpeg")).contains(HelpshiftContext.getApplicationContext().getContentResolver().getType(uri));
    }

    private void sendImagePickerResultSuccessCallback(ImagePickerFile imagePickerFile, Bundle bundle) {
        T t = this.imagePickerListenerRef.get();
        if (t != null) {
            t.onImagePickerResultSuccess(imagePickerFile, bundle);
        }
    }

    private void sendImagePickerResultFailureCallback(int i, Long l) {
        T t = this.imagePickerListenerRef.get();
        if (t != null) {
            t.onImagePickerResultFailure(i, l);
        }
    }

    private void startActivityForResult(Intent intent, int i) {
        try {
            T t = this.imagePickerListenerRef.get();
            if (t == null || t.getActivity() == null) {
                return;
            }
            t.startActivityForResult(intent, i);
        } catch (ActivityNotFoundException e) {
            HSLogger.e(TAG, "Error occurred while starting app for handling image pick intent " + e);
            sendImagePickerResultFailureCallback(-4, null);
        }
    }

    public void onSaveInstanceState(Bundle bundle) {
        bundle.putBundle("key_extra_data", this.extraData);
    }

    public void onViewStateRestored(Bundle bundle) {
        if (bundle.containsKey("key_extra_data")) {
            this.extraData = bundle.getBundle("key_extra_data");
        }
    }
}
