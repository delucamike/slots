package com.bhvr.backupsystem;

import android.app.backup.BackupAgentHelper;
import android.app.backup.FileBackupHelper;
import android.content.Context;
import android.util.Log;
import java.io.File;

/* JADX INFO: loaded from: classes.dex */
public class KeychainBackupAgent extends BackupAgentHelper {
    public static final String kBackupKey = "keychainFile";
    public static final String kKeychainFileSuffix = "keychain.dat";

    public static String GetKeychainFileName(String str) {
        return String.format("%s.%s", str, kKeychainFileSuffix);
    }

    public static File GetKeychainFile(Context context) {
        return new File(context.getFilesDir(), GetKeychainFileName(context.getPackageName()));
    }

    @Override // android.app.backup.BackupAgent
    public void onCreate() {
        String strGetKeychainFileName = GetKeychainFileName(getPackageName());
        FileBackupHelper fileBackupHelper = new FileBackupHelper(this, strGetKeychainFileName);
        Log.v("KeychainBackupAgent", String.format("Creating helper for %s/%s", getFilesDir(), strGetKeychainFileName));
        addHelper(kBackupKey, fileBackupHelper);
    }
}
