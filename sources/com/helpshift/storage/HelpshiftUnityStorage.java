package com.helpshift.storage;

import android.content.Context;
import android.content.SharedPreferences;
import android.util.Log;
import com.helpshift.support.search.storage.TableSearchToken;
import com.helpshift.util.TextUtils;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.ObjectInputStream;
import java.io.ObjectOutputStream;
import java.util.Arrays;
import java.util.HashMap;

/* JADX INFO: loaded from: classes.dex */
public class HelpshiftUnityStorage {
    public static final String API_KEY = "apiKey";
    public static final String APP_ID = "appId";
    public static final String DOMAIN_NAME = "domainName";
    public static final String INSTALL_CONFIG = "installConfig";
    private static final String TAG = "Helpshift_UnityStore";
    public static final String UNITY_MESSAGE_HANDLER_KEY = "unityMessageHandler";
    private static HelpshiftUnityStorage storage;
    private final SharedPreferences sharedPreferences;

    private HelpshiftUnityStorage(Context context) {
        this.sharedPreferences = context.getSharedPreferences("__helpshift_unity_prefs", 0);
    }

    public static HelpshiftUnityStorage getInstance(Context context) {
        if (storage == null) {
            synchronized (HelpshiftUnityStorage.class) {
                if (storage == null) {
                    storage = new HelpshiftUnityStorage(context);
                }
            }
        }
        return storage;
    }

    public void put(String str, String str2) {
        if (TextUtils.isEmpty(str)) {
            return;
        }
        SharedPreferences.Editor editorEdit = this.sharedPreferences.edit();
        editorEdit.putString(str, str2);
        editorEdit.commit();
    }

    public String getString(String str) {
        return TextUtils.isEmpty(str) ? "" : this.sharedPreferences.getString(str, "");
    }

    /* JADX WARN: Code duplicated, block: B:32:0x0064 A[Catch: Exception -> 0x0067, TRY_LEAVE, TryCatch #4 {Exception -> 0x0067, blocks: (B:30:0x005f, B:32:0x0064), top: B:38:0x005f }] */
    public void putMap(String str, HashMap<String, Object> map) throws Throwable {
        ByteArrayOutputStream byteArrayOutputStream;
        if (TextUtils.isEmpty(str)) {
            return;
        }
        ObjectOutputStream objectOutputStream = null;
        try {
            try {
                byteArrayOutputStream = new ByteArrayOutputStream();
                try {
                    try {
                        ObjectOutputStream objectOutputStream2 = new ObjectOutputStream(byteArrayOutputStream);
                        try {
                            objectOutputStream2.writeObject(map);
                            String string = Arrays.toString(byteArrayOutputStream.toByteArray());
                            SharedPreferences.Editor editorEdit = this.sharedPreferences.edit();
                            editorEdit.putString(str, string);
                            editorEdit.commit();
                            objectOutputStream2.close();
                        } catch (Exception e) {
                            e = e;
                            objectOutputStream = objectOutputStream2;
                            Log.e(TAG, "Error storing value: " + str, e);
                            if (objectOutputStream != null) {
                                objectOutputStream.close();
                            }
                            if (byteArrayOutputStream == null) {
                                return;
                            }
                        } catch (Throwable th) {
                            th = th;
                            objectOutputStream = objectOutputStream2;
                            if (objectOutputStream != null) {
                                try {
                                    objectOutputStream.close();
                                    if (byteArrayOutputStream != null) {
                                        byteArrayOutputStream.close();
                                    }
                                } catch (Exception unused) {
                                    throw th;
                                }
                            } else if (byteArrayOutputStream != null) {
                                byteArrayOutputStream.close();
                            }
                            throw th;
                        }
                    } catch (Exception e2) {
                        e = e2;
                    }
                } catch (Throwable th2) {
                    th = th2;
                }
            } catch (Exception unused2) {
                return;
            }
        } catch (Exception e3) {
            e = e3;
            byteArrayOutputStream = null;
        } catch (Throwable th3) {
            th = th3;
            byteArrayOutputStream = null;
        }
        byteArrayOutputStream.close();
    }

    /* JADX WARN: Code duplicated, block: B:39:0x0093 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:40:0x0095 A[Catch: Exception -> 0x0098, TRY_LEAVE, TryCatch #5 {Exception -> 0x0098, blocks: (B:38:0x0090, B:40:0x0095), top: B:47:0x0090 }] */
    /* JADX WARN: Code duplicated, block: B:47:0x0090 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    public HashMap<String, Object> getMap(String str) throws Throwable {
        ByteArrayInputStream byteArrayInputStream;
        HashMap<String, Object> map = new HashMap<>();
        if (TextUtils.isEmpty(str)) {
            return map;
        }
        ObjectInputStream objectInputStream = null;
        try {
            String string = this.sharedPreferences.getString(str, "");
            if (TextUtils.isEmpty(string)) {
                return map;
            }
            String[] strArrSplit = string.substring(1, string.length() - 1).split(TableSearchToken.COMMA_SEP);
            byte[] bArr = new byte[strArrSplit.length];
            for (int i = 0; i < bArr.length; i++) {
                bArr[i] = Byte.parseByte(strArrSplit[i]);
            }
            ByteArrayInputStream byteArrayInputStream2 = new ByteArrayInputStream(bArr);
            try {
                ObjectInputStream objectInputStream2 = new ObjectInputStream(byteArrayInputStream2);
                try {
                    HashMap<String, Object> map2 = (HashMap) objectInputStream2.readObject();
                    try {
                        objectInputStream2.close();
                        byteArrayInputStream2.close();
                    } catch (Exception unused) {
                    }
                    return map2;
                } catch (Exception e) {
                    e = e;
                    objectInputStream = objectInputStream2;
                    byteArrayInputStream = byteArrayInputStream2;
                } catch (Throwable th) {
                    th = th;
                    objectInputStream = objectInputStream2;
                    byteArrayInputStream = byteArrayInputStream2;
                    if (objectInputStream != null) {
                        try {
                            objectInputStream.close();
                            if (byteArrayInputStream != null) {
                                byteArrayInputStream.close();
                            }
                        } catch (Exception unused2) {
                            throw th;
                        }
                    } else if (byteArrayInputStream != null) {
                        byteArrayInputStream.close();
                    }
                    throw th;
                }
            } catch (Exception e2) {
                byteArrayInputStream = byteArrayInputStream2;
                e = e2;
            } catch (Throwable th2) {
                th = th2;
            }
        } catch (Exception e3) {
            e = e3;
            byteArrayInputStream = null;
        } catch (Throwable th3) {
            th = th3;
            byteArrayInputStream = null;
        }
        try {
            Log.e(TAG, "Error getting value: " + str, e);
            if (objectInputStream != null) {
                try {
                    objectInputStream.close();
                } catch (Exception unused3) {
                    return map;
                }
            }
            if (byteArrayInputStream == null) {
                return map;
            }
            byteArrayInputStream.close();
            return map;
        } catch (Throwable th4) {
            th = th4;
            if (objectInputStream != null) {
                objectInputStream.close();
                if (byteArrayInputStream != null) {
                    byteArrayInputStream.close();
                }
            } else if (byteArrayInputStream != null) {
                byteArrayInputStream.close();
            }
            throw th;
        }
    }
}
