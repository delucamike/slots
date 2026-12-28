package com.helpshift.account.dao;

import android.content.ContentValues;
import android.content.Context;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.support.v4.app.NotificationCompat;
import com.helpshift.account.domainmodel.ClearedUserDM;
import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.account.domainmodel.UserSyncStatus;
import com.helpshift.common.platform.network.KeyValuePair;
import com.helpshift.migration.MigrationState;
import com.helpshift.migration.legacyUser.LegacyProfile;
import com.helpshift.redaction.RedactionDetail;
import com.helpshift.redaction.RedactionState;
import com.helpshift.redaction.RedactionType;
import com.helpshift.util.HSLogger;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class UserDB {
    private static final String TAG = "Helpshift_UserDB";
    private static UserDB instance;
    private final UserDBHelper userDBHelper;
    private final UserDBInfo userDBInfo = new UserDBInfo();

    private UserDB(Context context) {
        this.userDBHelper = new UserDBHelper(context, this.userDBInfo);
    }

    public static synchronized UserDB getInstance(Context context) {
        if (instance == null) {
            instance = new UserDB(context);
        }
        return instance;
    }

    UserDM createUser(UserDM userDM) {
        Long lValueOf;
        try {
            lValueOf = Long.valueOf(this.userDBHelper.getWritableDatabase().insert("user_table", null, userDMToContentValues(userDM)));
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in creating user", e);
            lValueOf = null;
        }
        if (lValueOf == null) {
            return null;
        }
        return getUserDMWithLocalId(userDM, lValueOf.longValue());
    }

    synchronized boolean updateUser(UserDM userDM) {
        if (userDM.getLocalId() == null) {
            return false;
        }
        boolean z = true;
        try {
            this.userDBHelper.getWritableDatabase().update("user_table", userDMToContentValues(userDM), "_id = ?", new String[]{String.valueOf(userDM.getLocalId())});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in updating user", e);
            z = false;
        }
        return z;
    }

    /* JADX WARN: Code duplicated, block: B:25:0x003b A[Catch: all -> 0x003f, TRY_ENTER, TryCatch #4 {all -> 0x003f, blocks: (B:10:0x0021, B:25:0x003b, B:28:0x0041), top: B:34:0x0002 }] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r11v0, types: [java.lang.String] */
    /* JADX WARN: Type inference failed for: r11v2 */
    /* JADX WARN: Type inference failed for: r11v4, types: [android.database.Cursor] */
    private synchronized UserDM getUser(String str, String[] strArr) {
        UserDM userDMCursorToUserDM;
        Cursor cursorQuery;
        userDMCursorToUserDM = null;
        try {
            try {
                try {
                    cursorQuery = this.userDBHelper.getReadableDatabase().query("user_table", null, str, strArr, null, null, null);
                    try {
                        userDMCursorToUserDM = cursorQuery.moveToFirst() ? cursorToUserDM(cursorQuery) : null;
                        if (cursorQuery != null) {
                            cursorQuery.close();
                        }
                    } catch (Exception e) {
                        e = e;
                        HSLogger.e(TAG, "Error in reading user", e);
                        if (cursorQuery != null) {
                        }
                        return userDMCursorToUserDM;
                    }
                } catch (Throwable th) {
                    th = th;
                    if (str != 0) {
                        str.close();
                    }
                    throw th;
                }
            } catch (Exception e2) {
                e = e2;
                cursorQuery = null;
            } catch (Throwable th2) {
                th = th2;
                str = 0;
                if (str != 0) {
                    str.close();
                }
                throw th;
            }
        } catch (Throwable th3) {
            throw th3;
        }
        return userDMCursorToUserDM;
    }

    synchronized UserDM fetchUser(Long l) {
        if (l == null) {
            return null;
        }
        return getUser("_id = ?", new String[]{l.toString()});
    }

    synchronized UserDM fetchUser(String str, String str2) {
        if (str == null && str2 == null) {
            return null;
        }
        if (str == null) {
            str = "";
        }
        if (str2 == null) {
            str2 = "";
        }
        try {
            return getUser("identifier = ? AND email = ?", new String[]{str, str2});
        } catch (Throwable th) {
            throw th;
        }
    }

    synchronized UserDM getActiveUser() {
        return getUser("active = ?", new String[]{UserDBInfo.INT_TRUE.toString()});
    }

    synchronized UserDM getAnonymousUser() {
        return getUser("anonymous = ?", new String[]{UserDBInfo.INT_TRUE.toString()});
    }

    /* JADX WARN: Code duplicated, block: B:26:0x004a A[Catch: all -> 0x004e, TRY_ENTER, TryCatch #4 {, blocks: (B:3:0x0001, B:11:0x002e, B:26:0x004a, B:27:0x004d), top: B:34:0x0001 }] */
    synchronized List<UserDM> fetchUsers() {
        ArrayList arrayList;
        Cursor cursorQuery;
        Exception e;
        arrayList = new ArrayList();
        Cursor cursor = null;
        try {
            try {
                cursorQuery = this.userDBHelper.getReadableDatabase().query("user_table", null, null, null, null, null, null);
                try {
                    if (cursorQuery.moveToFirst()) {
                        do {
                            arrayList.add(cursorToUserDM(cursorQuery));
                        } while (cursorQuery.moveToNext());
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e2) {
                    e = e2;
                    HSLogger.e(TAG, "Error in reading all users", e);
                    if (cursorQuery != null) {
                    }
                    return arrayList;
                }
            } catch (Throwable th) {
                th = th;
                if (0 != 0) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e3) {
            cursorQuery = null;
            e = e3;
        } catch (Throwable th2) {
            th = th2;
            if (0 != 0) {
                cursor.close();
            }
            throw th;
        }
        return arrayList;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v0 */
    /* JADX WARN: Type inference failed for: r1v1 */
    /* JADX WARN: Type inference failed for: r1v11 */
    /* JADX WARN: Type inference failed for: r1v13 */
    /* JADX WARN: Type inference failed for: r1v14 */
    /* JADX WARN: Type inference failed for: r1v15 */
    /* JADX WARN: Type inference failed for: r1v16 */
    /* JADX WARN: Type inference failed for: r1v17 */
    /* JADX WARN: Type inference failed for: r1v18 */
    /* JADX WARN: Type inference failed for: r1v19 */
    /* JADX WARN: Type inference failed for: r1v20 */
    /* JADX WARN: Type inference failed for: r1v21 */
    /* JADX WARN: Type inference failed for: r1v22 */
    /* JADX WARN: Type inference failed for: r1v3, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r1v5 */
    /* JADX WARN: Type inference failed for: r1v6 */
    /* JADX WARN: Type inference failed for: r1v9 */
    /* JADX WARN: Type inference failed for: r3v0 */
    /* JADX WARN: Type inference failed for: r3v1, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r3v4, types: [android.database.sqlite.SQLiteDatabase] */
    synchronized boolean activateUser(Long l) {
        ?? writableDatabase;
        boolean z = false;
        if (l == null) {
            return false;
        }
        ?? r1 = 0;
        ?? r2 = 0;
        try {
            try {
                writableDatabase = this.userDBHelper.getWritableDatabase();
                try {
                    ContentValues contentValues = new ContentValues();
                    contentValues.put("active", (Boolean) true);
                    ContentValues contentValues2 = new ContentValues();
                    contentValues2.put("active", (Boolean) false);
                    writableDatabase.beginTransaction();
                    int iUpdate = writableDatabase.update("user_table", contentValues, "_id = ?", new String[]{l.toString()});
                    ?? r3 = iUpdate;
                    if (iUpdate > 0) {
                        writableDatabase.update("user_table", contentValues2, "_id != ?", new String[]{l.toString()});
                        r3 = "user_table";
                    }
                    writableDatabase.setTransactionSuccessful();
                    ?? r4 = r3;
                    if (writableDatabase != 0) {
                        try {
                            writableDatabase.endTransaction();
                            r4 = r3;
                        } catch (Exception e) {
                            HSLogger.e(TAG, "Error in activating user in finally block", e);
                            r4 = "Error in activating user in finally block";
                        }
                    }
                    z = true;
                    r1 = r4;
                } catch (Exception e2) {
                    e = e2;
                    r2 = writableDatabase;
                    HSLogger.e(TAG, "Error in activating user", e);
                    r1 = r2;
                    if (r2 != 0) {
                        try {
                            r2.endTransaction();
                            r1 = r2;
                        } catch (Exception e3) {
                            HSLogger.e(TAG, "Error in activating user in finally block", e3);
                            r1 = TAG;
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != 0) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in activating user in finally block", e4);
                        }
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                th = th2;
                writableDatabase = r1;
            }
        } catch (Exception e5) {
            e = e5;
        }
        return z;
    }

    synchronized boolean deleteUser(Long l) {
        long jDelete;
        if (l == null) {
            return false;
        }
        try {
            jDelete = this.userDBHelper.getWritableDatabase().delete("user_table", "_id = ?", new String[]{String.valueOf(l)});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in deleting user", e);
            jDelete = 0;
        }
        return jDelete > 0;
    }

    private UserDM cursorToUserDM(Cursor cursor) {
        Long lValueOf = Long.valueOf(cursor.getLong(cursor.getColumnIndex("_id")));
        String string = cursor.getString(cursor.getColumnIndex("identifier"));
        String string2 = cursor.getString(cursor.getColumnIndex("name"));
        String string3 = cursor.getString(cursor.getColumnIndex(NotificationCompat.CATEGORY_EMAIL));
        String string4 = cursor.getString(cursor.getColumnIndex("deviceid"));
        String string5 = cursor.getString(cursor.getColumnIndex("auth_token"));
        return new UserDM(lValueOf, string, string3, string2, string4, cursor.getInt(cursor.getColumnIndex("active")) == UserDBInfo.INT_TRUE.intValue(), cursor.getInt(cursor.getColumnIndex("anonymous")) == UserDBInfo.INT_TRUE.intValue(), cursor.getInt(cursor.getColumnIndex("push_token_synced")) == UserDBInfo.INT_TRUE.intValue(), string5, cursor.getInt(cursor.getColumnIndex("issue_exists")) == UserDBInfo.INT_TRUE.intValue(), intToUserSyncStatus(cursor.getInt(cursor.getColumnIndex("initial_state_synced"))));
    }

    private ClearedUserDM cursorToClearedUserDM(Cursor cursor) {
        return new ClearedUserDM(Long.valueOf(cursor.getLong(cursor.getColumnIndex("_id"))), cursor.getString(cursor.getColumnIndex("identifier")), cursor.getString(cursor.getColumnIndex(NotificationCompat.CATEGORY_EMAIL)), cursor.getString(cursor.getColumnIndex("auth_token")), cursor.getString(cursor.getColumnIndex("deviceid")), intToClearedUserSyncState(cursor.getInt(cursor.getColumnIndex("sync_state"))));
    }

    private LegacyProfile cursorToLegacyProfile(Cursor cursor) {
        return new LegacyProfile(cursor.getString(cursor.getColumnIndex("identifier")), cursor.getString(cursor.getColumnIndex(NotificationCompat.CATEGORY_EMAIL)), cursor.getString(cursor.getColumnIndex("name")), cursor.getString(cursor.getColumnIndex("serverid")), intToMigrationState(cursor.getInt(cursor.getColumnIndex("migration_state"))));
    }

    private ContentValues clearedUserDMtoContentValues(ClearedUserDM clearedUserDM) {
        ContentValues contentValues = new ContentValues();
        contentValues.put("_id", clearedUserDM.localId);
        contentValues.put("identifier", clearedUserDM.identifier);
        contentValues.put(NotificationCompat.CATEGORY_EMAIL, clearedUserDM.email);
        contentValues.put("auth_token", clearedUserDM.authToken);
        contentValues.put("deviceid", clearedUserDM.deviceId);
        contentValues.put("sync_state", Integer.valueOf(clearedUserDM.syncState.ordinal()));
        return contentValues;
    }

    private ContentValues userDMToContentValues(UserDM userDM) {
        ContentValues contentValues = new ContentValues();
        if (userDM.getLocalId() != null) {
            contentValues.put("_id", userDM.getLocalId());
        }
        if (userDM.getIdentifier() != null) {
            contentValues.put("identifier", userDM.getIdentifier());
        } else {
            contentValues.put("identifier", "");
        }
        if (userDM.getName() != null) {
            contentValues.put("name", userDM.getName());
        } else {
            contentValues.put("name", "");
        }
        if (userDM.getEmail() != null) {
            contentValues.put(NotificationCompat.CATEGORY_EMAIL, userDM.getEmail());
        } else {
            contentValues.put(NotificationCompat.CATEGORY_EMAIL, "");
        }
        if (userDM.getDeviceId() != null) {
            contentValues.put("deviceid", userDM.getDeviceId());
        } else {
            contentValues.put("deviceid", "");
        }
        if (userDM.getAuthToken() != null) {
            contentValues.put("auth_token", userDM.getAuthToken());
        } else {
            contentValues.put("auth_token", "");
        }
        contentValues.put("active", Boolean.valueOf(userDM.isActiveUser()));
        contentValues.put("anonymous", Boolean.valueOf(userDM.isAnonymousUser()));
        contentValues.put("issue_exists", Boolean.valueOf(userDM.issueExists()));
        contentValues.put("push_token_synced", Boolean.valueOf(userDM.isPushTokenSynced()));
        contentValues.put("initial_state_synced", Integer.valueOf(userDM.getSyncState().ordinal()));
        return contentValues;
    }

    private ContentValues legacyProfileToContentValues(LegacyProfile legacyProfile) {
        ContentValues contentValues = new ContentValues();
        contentValues.put("identifier", legacyProfile.identifier);
        contentValues.put("name", legacyProfile.name);
        contentValues.put(NotificationCompat.CATEGORY_EMAIL, legacyProfile.email);
        contentValues.put("serverid", legacyProfile.serverId);
        contentValues.put("migration_state", Integer.valueOf(legacyProfile.migrationState.ordinal()));
        return contentValues;
    }

    private ContentValues legacyAnalyticsIDPairToContentValues(KeyValuePair keyValuePair) {
        ContentValues contentValues = new ContentValues();
        contentValues.put("identifier", keyValuePair.key);
        contentValues.put("analytics_event_id", keyValuePair.value);
        return contentValues;
    }

    private UserDM getUserDMWithLocalId(UserDM userDM, long j) {
        return new UserDM(Long.valueOf(j), userDM.getIdentifier(), userDM.getEmail(), userDM.getName(), userDM.getDeviceId(), userDM.isActiveUser(), userDM.isAnonymousUser(), userDM.isPushTokenSynced(), userDM.getAuthToken(), userDM.issueExists(), userDM.getSyncState());
    }

    private ClearedUserDM getClearUserDMWithLocalId(ClearedUserDM clearedUserDM, long j) {
        return new ClearedUserDM(Long.valueOf(j), clearedUserDM.identifier, clearedUserDM.email, clearedUserDM.authToken, clearedUserDM.deviceId, clearedUserDM.syncState);
    }

    synchronized ClearedUserDM insertClearedUser(ClearedUserDM clearedUserDM) {
        Long lValueOf;
        try {
            lValueOf = Long.valueOf(this.userDBHelper.getWritableDatabase().insert("cleared_user_table", null, clearedUserDMtoContentValues(clearedUserDM)));
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in creating cleared user", e);
            lValueOf = null;
        }
        if (lValueOf == null) {
            return null;
        }
        return getClearUserDMWithLocalId(clearedUserDM, lValueOf.longValue());
    }

    /* JADX WARN: Code duplicated, block: B:26:0x004a A[Catch: all -> 0x004e, TRY_ENTER, TryCatch #4 {, blocks: (B:3:0x0001, B:11:0x002e, B:26:0x004a, B:27:0x004d), top: B:34:0x0001 }] */
    synchronized List<ClearedUserDM> fetchClearedUsers() {
        ArrayList arrayList;
        Cursor cursorQuery;
        Exception e;
        arrayList = new ArrayList();
        Cursor cursor = null;
        try {
            try {
                cursorQuery = this.userDBHelper.getReadableDatabase().query("cleared_user_table", null, null, null, null, null, null);
                try {
                    if (cursorQuery.moveToFirst()) {
                        do {
                            arrayList.add(cursorToClearedUserDM(cursorQuery));
                        } while (cursorQuery.moveToNext());
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e2) {
                    e = e2;
                    HSLogger.e(TAG, "Error in reading all cleared users", e);
                    if (cursorQuery != null) {
                    }
                    return arrayList;
                }
            } catch (Throwable th) {
                th = th;
                if (0 != 0) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e3) {
            cursorQuery = null;
            e = e3;
        } catch (Throwable th2) {
            th = th2;
            if (0 != 0) {
                cursor.close();
            }
            throw th;
        }
        return arrayList;
    }

    synchronized boolean updateClearedUserSyncState(Long l, ClearedUserSyncState clearedUserSyncState) {
        boolean z;
        z = true;
        try {
            SQLiteDatabase writableDatabase = this.userDBHelper.getWritableDatabase();
            ContentValues contentValues = new ContentValues();
            contentValues.put("sync_state", Integer.valueOf(clearedUserSyncState.ordinal()));
            writableDatabase.update("cleared_user_table", contentValues, "_id = ?", new String[]{l.toString()});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in updating cleared user sync status", e);
            z = false;
        }
        return z;
    }

    synchronized boolean deleteClearedUser(Long l) {
        long jDelete;
        try {
            jDelete = this.userDBHelper.getWritableDatabase().delete("user_table", "_id = ?", new String[]{String.valueOf(l)});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in deleting cleared user", e);
            jDelete = 0;
        }
        return jDelete > 0;
    }

    synchronized void storeLegacyProfiles(List<LegacyProfile> list) {
        SQLiteDatabase writableDatabase;
        String str;
        String str2;
        SQLiteDatabase sQLiteDatabase = null;
        try {
            try {
                writableDatabase = this.userDBHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    Iterator<LegacyProfile> it = list.iterator();
                    while (it.hasNext()) {
                        writableDatabase.insert("legacy_profile_table", null, legacyProfileToContentValues(it.next()));
                    }
                    writableDatabase.setTransactionSuccessful();
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e) {
                            e = e;
                            str = TAG;
                            str2 = "Error in storing legacy profiles in finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Exception e2) {
                    e = e2;
                    sQLiteDatabase = writableDatabase;
                    HSLogger.e(TAG, "Error in storing legacy profiles", e);
                    if (sQLiteDatabase != null) {
                        try {
                            sQLiteDatabase.endTransaction();
                        } catch (Exception e3) {
                            e = e3;
                            str = TAG;
                            str2 = "Error in storing legacy profiles in finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in storing legacy profiles in finally block", e4);
                        }
                    }
                    throw th;
                }
            } catch (Exception e5) {
                e = e5;
            }
        } catch (Throwable th2) {
            th = th2;
            writableDatabase = sQLiteDatabase;
        }
    }

    synchronized void deleteLegacyProfile(String str) {
        try {
            this.userDBHelper.getWritableDatabase().delete("legacy_profile_table", "identifier = ?", new String[]{str});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in deleting legacy profile", e);
        }
    }

    /* JADX WARN: Code duplicated, block: B:27:0x0043 A[Catch: all -> 0x0047, TRY_ENTER, TryCatch #2 {, blocks: (B:4:0x0002, B:12:0x0027, B:27:0x0043, B:28:0x0046), top: B:35:0x0002 }] */
    synchronized LegacyProfile fetchLegacyProfile(String str) {
        LegacyProfile legacyProfileCursorToLegacyProfile;
        Throwable th;
        Cursor cursorQuery;
        Cursor cursor = null;
        String[] strArr = {str};
        legacyProfileCursorToLegacyProfile = null;
        try {
            try {
                cursorQuery = this.userDBHelper.getReadableDatabase().query("legacy_profile_table", null, "identifier = ?", strArr, null, null, null);
                try {
                    legacyProfileCursorToLegacyProfile = cursorQuery.moveToFirst() ? cursorToLegacyProfile(cursorQuery) : null;
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e(TAG, "Error in reading legacy profile with identifier", e);
                    if (cursorQuery != null) {
                    }
                    return legacyProfileCursorToLegacyProfile;
                }
            } catch (Throwable th2) {
                th = th2;
                if (cursor != null) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e2) {
            e = e2;
            cursorQuery = null;
        } catch (Throwable th3) {
            cursor = null;
            th = th3;
            if (cursor != null) {
                cursor.close();
            }
            throw th;
        }
        return legacyProfileCursorToLegacyProfile;
    }

    synchronized boolean updateUserMigrationState(String str, MigrationState migrationState) {
        boolean z;
        z = true;
        try {
            SQLiteDatabase writableDatabase = this.userDBHelper.getWritableDatabase();
            ContentValues contentValues = new ContentValues();
            contentValues.put("migration_state", Integer.valueOf(migrationState.ordinal()));
            writableDatabase.update("legacy_profile_table", contentValues, "identifier = ?", new String[]{str});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in updating user migration sync status", e);
            z = false;
        }
        return z;
    }

    synchronized void storeLegacyAnalyticsEventIds(List<KeyValuePair> list) {
        SQLiteDatabase writableDatabase;
        String str;
        String str2;
        SQLiteDatabase sQLiteDatabase = null;
        try {
            try {
                writableDatabase = this.userDBHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    Iterator<KeyValuePair> it = list.iterator();
                    while (it.hasNext()) {
                        writableDatabase.insert("legacy_analytics_event_id_table", null, legacyAnalyticsIDPairToContentValues(it.next()));
                    }
                    writableDatabase.setTransactionSuccessful();
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e) {
                            e = e;
                            str = TAG;
                            str2 = "Error in storing legacy analytics events in finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Exception e2) {
                    e = e2;
                    sQLiteDatabase = writableDatabase;
                    HSLogger.e(TAG, "Error in storing legacy analytics events", e);
                    if (sQLiteDatabase != null) {
                        try {
                            sQLiteDatabase.endTransaction();
                        } catch (Exception e3) {
                            e = e3;
                            str = TAG;
                            str2 = "Error in storing legacy analytics events in finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in storing legacy analytics events in finally block", e4);
                        }
                    }
                    throw th;
                }
            } catch (Exception e5) {
                e = e5;
            }
        } catch (Throwable th2) {
            th = th2;
            writableDatabase = sQLiteDatabase;
        }
    }

    /* JADX WARN: Code duplicated, block: B:27:0x0049 A[Catch: all -> 0x004d, TRY_ENTER, TryCatch #3 {, blocks: (B:4:0x0002, B:12:0x002d, B:27:0x0049, B:28:0x004c), top: B:33:0x0002 }] */
    synchronized String fetchLegacyAnalyticsEventId(String str) {
        String string;
        Throwable th;
        Cursor cursorQuery;
        Cursor cursor = null;
        String[] strArr = {str};
        string = null;
        try {
            try {
                cursorQuery = this.userDBHelper.getReadableDatabase().query("legacy_analytics_event_id_table", null, "identifier = ?", strArr, null, null, null);
                try {
                    string = cursorQuery.moveToFirst() ? cursorQuery.getString(cursorQuery.getColumnIndex("analytics_event_id")) : null;
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e(TAG, "Error in reading legacy analytics eventID with identifier", e);
                    if (cursorQuery != null) {
                    }
                    return string;
                }
            } catch (Throwable th2) {
                th = th2;
                if (cursor != null) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e2) {
            e = e2;
            cursorQuery = null;
        } catch (Throwable th3) {
            cursor = null;
            th = th3;
            if (cursor != null) {
                cursor.close();
            }
            throw th;
        }
        return string;
    }

    private UserSyncStatus intToUserSyncStatus(int i) {
        if (i < 0 || i > 3) {
            i = 0;
        }
        return UserSyncStatus.values()[i];
    }

    private MigrationState intToMigrationState(int i) {
        if (i < 0 || i > 3) {
            i = 0;
        }
        return MigrationState.values()[i];
    }

    private ClearedUserSyncState intToClearedUserSyncState(int i) {
        if (i < 0 || i > 3) {
            i = 0;
        }
        return ClearedUserSyncState.values()[i];
    }

    private RedactionState intToRedactionState(int i) {
        RedactionState[] redactionStateArrValues = RedactionState.values();
        if (i < 0 || i > redactionStateArrValues.length) {
            i = 0;
        }
        return redactionStateArrValues[i];
    }

    private RedactionType intToRedactionType(int i) {
        RedactionType[] redactionTypeArrValues = RedactionType.values();
        if (i < 0 || i > redactionTypeArrValues.length) {
            i = 0;
        }
        return redactionTypeArrValues[i];
    }

    private ContentValues redactionDetailToContentValues(RedactionDetail redactionDetail) {
        ContentValues contentValues = new ContentValues();
        contentValues.put("user_local_id", Long.valueOf(redactionDetail.userLocalId));
        contentValues.put("redaction_state", Integer.valueOf(redactionDetail.redactionState.ordinal()));
        contentValues.put("redaction_type", Integer.valueOf(redactionDetail.redactionType.ordinal()));
        return contentValues;
    }

    private RedactionDetail cursorToRedactionDetail(Cursor cursor) {
        return new RedactionDetail(cursor.getLong(cursor.getColumnIndex("user_local_id")), intToRedactionState(cursor.getInt(cursor.getColumnIndex("redaction_state"))), intToRedactionType(cursor.getInt(cursor.getColumnIndex("redaction_type"))));
    }

    synchronized void insertRedactionDetail(RedactionDetail redactionDetail) {
        try {
            this.userDBHelper.getWritableDatabase().insert("redaction_info_table", null, redactionDetailToContentValues(redactionDetail));
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in inserting redaction info of the user", e);
        }
    }

    synchronized void updateRedactionDetail(RedactionDetail redactionDetail) {
        try {
            this.userDBHelper.getWritableDatabase().update("redaction_info_table", redactionDetailToContentValues(redactionDetail), "user_local_id = ?", new String[]{String.valueOf(redactionDetail.userLocalId)});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in updating redaction detail", e);
        }
    }

    /* JADX WARN: Code duplicated, block: B:27:0x0047 A[Catch: all -> 0x004b, TRY_ENTER, TryCatch #4 {, blocks: (B:4:0x0002, B:12:0x002b, B:27:0x0047, B:28:0x004a), top: B:35:0x0002 }] */
    synchronized RedactionDetail fetchRedactionDetail(long j) {
        RedactionDetail redactionDetailCursorToRedactionDetail;
        Cursor cursorQuery;
        Throwable th;
        String[] strArr = {String.valueOf(j)};
        redactionDetailCursorToRedactionDetail = null;
        try {
            cursorQuery = this.userDBHelper.getReadableDatabase().query("redaction_info_table", null, "user_local_id = ?", strArr, null, null, null);
            try {
                try {
                    redactionDetailCursorToRedactionDetail = cursorQuery.moveToFirst() ? cursorToRedactionDetail(cursorQuery) : null;
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e(TAG, "Error in reading redaction detail of the user", e);
                    if (cursorQuery != null) {
                    }
                    return redactionDetailCursorToRedactionDetail;
                }
            } catch (Throwable th2) {
                th = th2;
                if (cursorQuery != null) {
                    cursorQuery.close();
                }
                throw th;
            }
        } catch (Exception e2) {
            e = e2;
            cursorQuery = null;
        } catch (Throwable th3) {
            cursorQuery = null;
            th = th3;
            if (cursorQuery != null) {
                cursorQuery.close();
            }
            throw th;
        }
        return redactionDetailCursorToRedactionDetail;
    }

    synchronized void updateRedactionState(long j, RedactionState redactionState) {
        try {
            SQLiteDatabase writableDatabase = this.userDBHelper.getWritableDatabase();
            ContentValues contentValues = new ContentValues();
            contentValues.put("redaction_state", Integer.valueOf(redactionState.ordinal()));
            writableDatabase.update("redaction_info_table", contentValues, "user_local_id = ?", new String[]{String.valueOf(j)});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in updating redaction status", e);
        }
    }

    synchronized void deleteRedactionDetail(long j) {
        try {
            this.userDBHelper.getWritableDatabase().delete("redaction_info_table", "user_local_id = ?", new String[]{String.valueOf(j)});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in deleting redaction detail", e);
        }
    }
}
