package com.helpshift.common.platform;

import android.os.Environment;
import android.text.TextUtils;
import com.helpshift.common.dao.BackupDAO;
import com.helpshift.util.HelpshiftContext;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.ObjectInputStream;
import java.io.ObjectOutputStream;
import java.io.Serializable;
import java.util.HashMap;

/* JADX INFO: loaded from: classes.dex */
public class AndroidBackupDAO implements BackupDAO {
    private final String BACKUP_FILE_NAME = "__hs__backup_dao_storage";
    private String externalDirectoryPath;

    @Override // com.helpshift.common.dao.BackupDAO
    public synchronized void storeValue(String str, Serializable serializable) {
        if (!TextUtils.isEmpty(str) && serializable != null) {
            HashMap<String, Serializable> mapRestoreHashMap = restoreHashMap();
            if (mapRestoreHashMap == null) {
                mapRestoreHashMap = new HashMap<>();
            }
            if (serializable.equals(mapRestoreHashMap.get(str))) {
                return;
            }
            mapRestoreHashMap.put(str, serializable);
            backupHashMap(mapRestoreHashMap);
        }
    }

    @Override // com.helpshift.common.dao.BackupDAO
    public synchronized Serializable getValue(String str) {
        if (TextUtils.isEmpty(str)) {
            return null;
        }
        HashMap<String, Serializable> mapRestoreHashMap = restoreHashMap();
        if (mapRestoreHashMap == null) {
            return null;
        }
        return mapRestoreHashMap.get(str);
    }

    @Override // com.helpshift.common.dao.BackupDAO
    public synchronized void removeKey(String str) {
        if (TextUtils.isEmpty(str)) {
            return;
        }
        HashMap<String, Serializable> mapRestoreHashMap = restoreHashMap();
        if (mapRestoreHashMap != null && mapRestoreHashMap.containsKey(str)) {
            mapRestoreHashMap.remove(str);
            backupHashMap(mapRestoreHashMap);
        }
    }

    @Override // com.helpshift.common.dao.BackupDAO
    public synchronized void delete() {
        if (backupExists()) {
            try {
                File externalStoragePublicDirectory = Environment.getExternalStoragePublicDirectory(getExternalDirectoryPath());
                if (externalStoragePublicDirectory != null && externalStoragePublicDirectory.exists()) {
                    File file = new File(externalStoragePublicDirectory, "__hs__backup_dao_storage");
                    if (file.canWrite()) {
                        file.delete();
                    }
                }
            } catch (Exception unused) {
            }
        }
    }

    private void backupHashMap(HashMap<String, Serializable> map) throws Throwable {
        if (map == null) {
            return;
        }
        ObjectOutputStream objectOutputStream = null;
        try {
            File externalStoragePublicDirectory = Environment.getExternalStoragePublicDirectory(getExternalDirectoryPath());
            if (!externalStoragePublicDirectory.exists()) {
                externalStoragePublicDirectory.mkdirs();
            }
            if (externalStoragePublicDirectory.canWrite()) {
                ObjectOutputStream objectOutputStream2 = new ObjectOutputStream(new FileOutputStream(new File(externalStoragePublicDirectory, "__hs__backup_dao_storage")));
                try {
                    objectOutputStream2.writeObject(map);
                    objectOutputStream = objectOutputStream2;
                } catch (Exception unused) {
                    objectOutputStream = objectOutputStream2;
                    if (objectOutputStream == null) {
                        return;
                    }
                } catch (Throwable th) {
                    th = th;
                    objectOutputStream = objectOutputStream2;
                    if (objectOutputStream != null) {
                        try {
                            objectOutputStream.close();
                        } catch (Exception unused2) {
                        }
                    }
                    throw th;
                }
            }
            if (objectOutputStream == null) {
                return;
            }
        } catch (Exception unused3) {
        } catch (Throwable th2) {
            th = th2;
        }
        try {
            objectOutputStream.close();
        } catch (Exception unused4) {
        }
    }

    /* JADX WARN: Code duplicated, block: B:27:0x0037 A[EXC_TOP_SPLITTER, PHI: r0 r1
      0x0037: PHI (r0v5 java.io.ObjectInputStream) = (r0v4 java.io.ObjectInputStream), (r0v9 java.io.ObjectInputStream) binds: [B:21:0x0043, B:13:0x0035] A[DONT_GENERATE, DONT_INLINE]
      0x0037: PHI (r1v2 java.util.HashMap<java.lang.String, java.io.Serializable>) = 
      (r1v9 java.util.HashMap<java.lang.String, java.io.Serializable>)
      (r1v4 java.util.HashMap<java.lang.String, java.io.Serializable>)
     binds: [B:21:0x0043, B:13:0x0035] A[DONT_GENERATE, DONT_INLINE], SYNTHETIC] */
    private HashMap<String, Serializable> restoreHashMap() throws Throwable {
        ObjectInputStream objectInputStream;
        ObjectInputStream objectInputStream2 = null;
        map = null;
        map = null;
        HashMap<String, Serializable> map = null;
        if (!backupExists()) {
            return null;
        }
        try {
            File externalStoragePublicDirectory = Environment.getExternalStoragePublicDirectory(getExternalDirectoryPath());
            if (externalStoragePublicDirectory.canRead()) {
                objectInputStream = new ObjectInputStream(new FileInputStream(new File(externalStoragePublicDirectory, "__hs__backup_dao_storage")));
                try {
                    map = (HashMap) objectInputStream.readObject();
                } catch (Exception unused) {
                    if (objectInputStream != null) {
                        try {
                            objectInputStream.close();
                        } catch (IOException unused2) {
                        }
                    }
                } catch (Throwable th) {
                    objectInputStream2 = objectInputStream;
                    th = th;
                    if (objectInputStream2 != null) {
                        try {
                            objectInputStream2.close();
                        } catch (IOException unused3) {
                        }
                    }
                    throw th;
                }
            } else {
                objectInputStream = null;
            }
            if (objectInputStream != null) {
                objectInputStream.close();
            }
        } catch (Exception unused4) {
            objectInputStream = null;
        } catch (Throwable th2) {
            th = th2;
        }
        return map;
    }

    private boolean backupExists() {
        try {
            return new File(Environment.getExternalStoragePublicDirectory(getExternalDirectoryPath()), "__hs__backup_dao_storage").exists();
        } catch (Exception unused) {
            return false;
        }
    }

    private String getExternalDirectoryPath() {
        if (this.externalDirectoryPath == null) {
            this.externalDirectoryPath = ".backups/" + HelpshiftContext.getApplicationContext().getPackageName() + "/helpshift/databases/";
        }
        return this.externalDirectoryPath;
    }
}
