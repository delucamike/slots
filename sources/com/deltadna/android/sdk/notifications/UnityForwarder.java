package com.deltadna.android.sdk.notifications;

import android.util.Log;
import java.lang.reflect.InvocationTargetException;
import java.util.LinkedList;
import java.util.Queue;

/* JADX INFO: loaded from: classes.dex */
final class UnityForwarder {
    private static final Class<?> PLAYER;
    private static final Class<?> PLAYER_ACTIVITY;
    private static final String TAG = "deltaDNA " + UnityForwarder.class.getSimpleName();
    private static UnityForwarder instance;
    private final Queue<Message> deferred = new LinkedList();
    private boolean loaded;

    static {
        Class<?> cls;
        Class<?> cls2 = null;
        try {
            cls = Class.forName("com.unity3d.player.UnityPlayerActivity");
        } catch (ClassNotFoundException unused) {
            cls = null;
        }
        PLAYER_ACTIVITY = cls;
        try {
            cls2 = Class.forName("com.unity3d.player.UnityPlayer");
        } catch (ClassNotFoundException unused2) {
        }
        PLAYER = cls2;
    }

    static boolean isPresent() {
        return PLAYER_ACTIVITY != null;
    }

    static synchronized UnityForwarder getInstance() {
        if (instance == null) {
            instance = new UnityForwarder();
        }
        return instance;
    }

    private UnityForwarder() {
    }

    void markLoaded() {
        Log.d(TAG, "Marked as loaded");
        this.loaded = true;
        if (this.deferred.isEmpty()) {
            return;
        }
        Message messageRemove = this.deferred.remove();
        sendMessage(messageRemove.gameObject, messageRemove.methodName, messageRemove.message);
    }

    void forward(String str, String str2, String str3) {
        if (this.loaded) {
            sendMessage(str, str2, str3);
        } else {
            Log.d(TAG, "Deferring message due to not loaded");
            this.deferred.add(new Message(str, str2, str3));
        }
    }

    private static void sendMessage(String str, String str2, String str3) {
        try {
            PLAYER.getDeclaredMethod("UnitySendMessage", String.class, String.class, String.class).invoke(PLAYER, str, str2, str3);
        } catch (IllegalAccessException e) {
            Log.e(TAG, "Failed sending message to Unity", e);
        } catch (NoSuchMethodException e2) {
            Log.e(TAG, "Failed sending message to Unity", e2);
        } catch (InvocationTargetException e3) {
            Log.e(TAG, "Failed sending message to Unity", e3);
        }
    }

    private static final class Message {
        final String gameObject;
        final String message;
        final String methodName;

        Message(String str, String str2, String str3) {
            this.gameObject = str;
            this.methodName = str2;
            this.message = str3;
        }
    }
}
