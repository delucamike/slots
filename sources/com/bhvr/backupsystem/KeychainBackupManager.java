package com.bhvr.backupsystem;

import android.app.Activity;
import android.app.backup.BackupManager;
import android.app.backup.RestoreObserver;
import android.util.Log;
import java.io.BufferedReader;
import java.io.File;
import java.io.FileInputStream;
import java.io.InputStreamReader;

/* JADX INFO: loaded from: classes.dex */
public class KeychainBackupManager {
    private Activity _activity;
    private BackupManager _backupManager;
    private IRestoreCompleteCallback _restoreCallback;

    interface IRestoreCompleteCallback {
        void OnRestoreCompleted(int i);
    }

    public void InitBackupManager(Activity activity) {
        Log.v("KeychainBackupManager", "Initializing BackupManager");
        this._activity = activity;
        this._backupManager = new BackupManager(this._activity);
    }

    /* JADX WARN: Code restructure failed: missing block: B:22:0x0078, code lost:
    
        if (r5 != null) goto L37;
     */
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public void SetData(java.lang.String r12) throws java.lang.Throwable {
        /*
            r11 = this;
            java.lang.String r0 = "KeychainBackupManager"
            java.lang.String r1 = "Setting %s to keychain"
            r2 = 1
            java.lang.Object[] r3 = new java.lang.Object[r2]
            r4 = 0
            r3[r4] = r12
            java.lang.String r1 = java.lang.String.format(r1, r3)
            android.util.Log.v(r0, r1)
            android.app.Activity r0 = r11._activity
            java.io.File r0 = com.bhvr.backupsystem.KeychainBackupAgent.GetKeychainFile(r0)
            r1 = 2
            r3 = 0
            java.io.FileOutputStream r5 = new java.io.FileOutputStream     // Catch: java.lang.Throwable -> L53 java.lang.Exception -> L57
            java.lang.String r6 = r0.getPath()     // Catch: java.lang.Throwable -> L53 java.lang.Exception -> L57
            r5.<init>(r6)     // Catch: java.lang.Throwable -> L53 java.lang.Exception -> L57
            java.io.OutputStreamWriter r6 = new java.io.OutputStreamWriter     // Catch: java.lang.Throwable -> L4b java.lang.Exception -> L4e
            r6.<init>(r5)     // Catch: java.lang.Throwable -> L4b java.lang.Exception -> L4e
            r6.write(r12)     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            r6.flush()     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            java.lang.String r3 = "KeychainBackupManager"
            java.lang.String r7 = "Done writing %s to %s"
            java.lang.Object[] r8 = new java.lang.Object[r1]     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            r8[r4] = r12     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            java.lang.String r9 = r0.getPath()     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            r8[r2] = r9     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            java.lang.String r7 = java.lang.String.format(r7, r8)     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            android.util.Log.v(r3, r7)     // Catch: java.lang.Exception -> L49 java.lang.Throwable -> L81
            r6.close()     // Catch: java.lang.Exception -> L45
        L45:
            r5.close()     // Catch: java.lang.Exception -> L7b
            goto L7b
        L49:
            r3 = move-exception
            goto L5b
        L4b:
            r12 = move-exception
            r6 = r3
            goto L82
        L4e:
            r6 = move-exception
            r10 = r6
            r6 = r3
            r3 = r10
            goto L5b
        L53:
            r12 = move-exception
            r5 = r3
            r6 = r5
            goto L82
        L57:
            r5 = move-exception
            r6 = r3
            r3 = r5
            r5 = r6
        L5b:
            java.lang.String r7 = "KeychainBackupManager"
            java.lang.String r8 = "Failed to write %s to %s"
            java.lang.Object[] r1 = new java.lang.Object[r1]     // Catch: java.lang.Throwable -> L81
            r1[r4] = r12     // Catch: java.lang.Throwable -> L81
            java.lang.String r12 = r0.getPath()     // Catch: java.lang.Throwable -> L81
            r1[r2] = r12     // Catch: java.lang.Throwable -> L81
            java.lang.String r12 = java.lang.String.format(r8, r1)     // Catch: java.lang.Throwable -> L81
            android.util.Log.v(r7, r12)     // Catch: java.lang.Throwable -> L81
            r3.printStackTrace()     // Catch: java.lang.Throwable -> L81
            if (r6 == 0) goto L78
            r6.close()     // Catch: java.lang.Exception -> L78
        L78:
            if (r5 == 0) goto L7b
            goto L45
        L7b:
            android.app.backup.BackupManager r12 = r11._backupManager
            r12.dataChanged()
            return
        L81:
            r12 = move-exception
        L82:
            if (r6 == 0) goto L87
            r6.close()     // Catch: java.lang.Exception -> L87
        L87:
            if (r5 == 0) goto L8c
            r5.close()     // Catch: java.lang.Exception -> L8c
        L8c:
            throw r12
        */
        throw new UnsupportedOperationException("Method not decompiled: com.bhvr.backupsystem.KeychainBackupManager.SetData(java.lang.String):void");
    }

    /* JADX WARN: Code duplicated, block: B:59:0x00b5 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:65:0x00b0 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:72:0x00ba A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:83:? A[SYNTHETIC] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r8v0 */
    /* JADX WARN: Type inference failed for: r8v1 */
    /* JADX WARN: Type inference failed for: r8v2, types: [java.io.BufferedReader] */
    /* JADX WARN: Type inference failed for: r8v3 */
    /* JADX WARN: Type inference failed for: r8v4, types: [java.io.BufferedReader] */
    /* JADX WARN: Type inference failed for: r8v5 */
    /* JADX WARN: Type inference failed for: r8v6 */
    /* JADX WARN: Type inference failed for: r8v8 */
    /* JADX WARN: Type inference failed for: r8v9, types: [java.io.BufferedReader] */
    public String GetData() throws Throwable {
        FileInputStream fileInputStream;
        InputStreamReader inputStreamReader;
        ?? bufferedReader;
        Exception e;
        File fileGetKeychainFile = KeychainBackupAgent.GetKeychainFile(this._activity);
        Log.v("KeychainBackupManager", String.format("Trying to read %s", fileGetKeychainFile.getPath()));
        if (!fileGetKeychainFile.exists()) {
            Log.v("KeychainBackupManager", String.format("%s Doesn't exist.", fileGetKeychainFile.getPath()));
            return "";
        }
        StringBuilder sb = new StringBuilder("");
        try {
            fileInputStream = new FileInputStream(fileGetKeychainFile.getPath());
            try {
                inputStreamReader = new InputStreamReader(fileInputStream);
                try {
                    bufferedReader = new BufferedReader(inputStreamReader);
                    try {
                        try {
                            for (String line = bufferedReader.readLine(); line != null; line = bufferedReader.readLine()) {
                                sb.append(line);
                            }
                            try {
                                bufferedReader.close();
                            } catch (Exception unused) {
                            }
                            try {
                                inputStreamReader.close();
                            } catch (Exception unused2) {
                            }
                        } catch (Exception e2) {
                            e = e2;
                            Log.v("KeychainBackupManager", String.format("Failed to read %s to %s", "", fileGetKeychainFile.getPath()));
                            e.printStackTrace();
                            if (bufferedReader != 0) {
                                try {
                                    bufferedReader.close();
                                } catch (Exception unused3) {
                                }
                            }
                            if (inputStreamReader != null) {
                                try {
                                    inputStreamReader.close();
                                } catch (Exception unused4) {
                                }
                            }
                            if (fileInputStream != null) {
                            }
                            String string = sb.toString();
                            Log.v("KeychainBackupManager", String.format("Read this : %s", string));
                            return string;
                        }
                    } catch (Throwable th) {
                        th = th;
                        if (bufferedReader != 0) {
                            try {
                                bufferedReader.close();
                            } catch (Exception unused5) {
                            }
                        }
                        if (inputStreamReader != null) {
                            try {
                                inputStreamReader.close();
                            } catch (Exception unused6) {
                            }
                        }
                        if (fileInputStream == null) {
                            throw th;
                        }
                        try {
                            fileInputStream.close();
                            throw th;
                        } catch (Exception unused7) {
                            throw th;
                        }
                    }
                } catch (Exception e3) {
                    bufferedReader = 0;
                    e = e3;
                } catch (Throwable th2) {
                    th = th2;
                    bufferedReader = 0;
                    if (bufferedReader != 0) {
                        bufferedReader.close();
                    }
                    if (inputStreamReader != null) {
                        inputStreamReader.close();
                    }
                    if (fileInputStream == null) {
                        throw th;
                    }
                    fileInputStream.close();
                    throw th;
                }
            } catch (Exception e4) {
                bufferedReader = 0;
                e = e4;
                inputStreamReader = null;
            } catch (Throwable th3) {
                th = th3;
                inputStreamReader = null;
                bufferedReader = inputStreamReader;
                if (bufferedReader != 0) {
                    bufferedReader.close();
                }
                if (inputStreamReader != null) {
                    inputStreamReader.close();
                }
                if (fileInputStream == null) {
                    throw th;
                }
                fileInputStream.close();
                throw th;
            }
        } catch (Exception e5) {
            inputStreamReader = null;
            bufferedReader = 0;
            e = e5;
            fileInputStream = null;
        } catch (Throwable th4) {
            th = th4;
            fileInputStream = null;
            inputStreamReader = null;
        }
        try {
            fileInputStream.close();
        } catch (Exception unused8) {
        }
        String string2 = sb.toString();
        Log.v("KeychainBackupManager", String.format("Read this : %s", string2));
        return string2;
    }

    public void RequestRestore(IRestoreCompleteCallback iRestoreCompleteCallback) {
        Log.v("KeychainBackupManager", "Starting restore process.");
        this._restoreCallback = iRestoreCompleteCallback;
        int iRequestRestore = this._backupManager.requestRestore(new RestoreObserver() { // from class: com.bhvr.backupsystem.KeychainBackupManager.1
            @Override // android.app.backup.RestoreObserver
            public void restoreFinished(int i) {
                Log.v("KeychainBackupManager", String.format("Restore Complete. Error code %d.", Integer.valueOf(i)));
                KeychainBackupManager.this._restoreCallback.OnRestoreCompleted(i);
            }
        });
        if (iRequestRestore != 0) {
            Log.v("KeychainBackupManager", String.format("Restore failed. Error code %d.", Integer.valueOf(iRequestRestore)));
            this._restoreCallback.OnRestoreCompleted(iRequestRestore);
        } else {
            Log.v("KeychainBackupManager", "Restore in progress...");
        }
    }
}
