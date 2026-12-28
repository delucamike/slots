package com.helpshift.common.conversation.migration;

import android.content.ContentValues;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import com.helpshift.common.conversation.ConversationDBInfo;
import com.helpshift.common.migrator.Migrator;
import com.helpshift.common.util.HSDateFormatSpec;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class MigrationFromDb_6_to_7 extends Migrator {
    private String ADD_EPOCH_TIME_CREATE_AT_COLUMN_INTO_CONVERSATIONS_TABLE;
    private String ADD_EPOCH_TIME_CREATE_AT_COLUMN_INTO_MESSAGES_TABLE;
    private String ADD_FULL_PRIVACY_ENABLED_COLUMN_INTO_CONVERSATIONS_TABLE;
    private String ADD_HAS_OLDER_MESSAGES_COLUMN_INTO_INBOX_TABLE;
    private String ADD_IS_REDACTED_COLUMN_INTO_CONVERSATIONS_TABLE;
    private String ADD_IS_REDACTED_COLUMN_INTO_MESSAGES_TABLE;
    private String ADD_LAST_CONVERSATIONS_REDACTED_TIME_COLUMN_INTO_INBOX_TABLE;
    private ConversationDBInfo dbInfo;

    MigrationFromDb_6_to_7(SQLiteDatabase sQLiteDatabase) {
        super(sQLiteDatabase);
        this.dbInfo = new ConversationDBInfo();
        StringBuilder sb = new StringBuilder();
        sb.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb.append("conversation_inbox");
        sb.append(" ADD COLUMN ");
        this.dbInfo.getClass();
        sb.append("has_older_messages");
        sb.append(" INT ;");
        this.ADD_HAS_OLDER_MESSAGES_COLUMN_INTO_INBOX_TABLE = sb.toString();
        StringBuilder sb2 = new StringBuilder();
        sb2.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb2.append("conversation_inbox");
        sb2.append(" ADD COLUMN ");
        this.dbInfo.getClass();
        sb2.append("last_conv_redaction_time");
        sb2.append(" INT ;");
        this.ADD_LAST_CONVERSATIONS_REDACTED_TIME_COLUMN_INTO_INBOX_TABLE = sb2.toString();
        StringBuilder sb3 = new StringBuilder();
        sb3.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb3.append("issues");
        sb3.append(" ADD COLUMN ");
        this.dbInfo.getClass();
        sb3.append("full_privacy_enabled");
        sb3.append(" INTEGER ;");
        this.ADD_FULL_PRIVACY_ENABLED_COLUMN_INTO_CONVERSATIONS_TABLE = sb3.toString();
        StringBuilder sb4 = new StringBuilder();
        sb4.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb4.append("issues");
        sb4.append(" ADD COLUMN ");
        this.dbInfo.getClass();
        sb4.append("is_redacted");
        sb4.append(" INTEGER ;");
        this.ADD_IS_REDACTED_COLUMN_INTO_CONVERSATIONS_TABLE = sb4.toString();
        StringBuilder sb5 = new StringBuilder();
        sb5.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb5.append("issues");
        sb5.append(" ADD COLUMN ");
        this.dbInfo.getClass();
        sb5.append("epoch_time_created_at");
        sb5.append(" INTEGER NOT NULL DEFAULT 0 ;");
        this.ADD_EPOCH_TIME_CREATE_AT_COLUMN_INTO_CONVERSATIONS_TABLE = sb5.toString();
        StringBuilder sb6 = new StringBuilder();
        sb6.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb6.append("messages");
        sb6.append(" ADD COLUMN ");
        this.dbInfo.getClass();
        sb6.append("is_redacted");
        sb6.append(" INTEGER ;");
        this.ADD_IS_REDACTED_COLUMN_INTO_MESSAGES_TABLE = sb6.toString();
        StringBuilder sb7 = new StringBuilder();
        sb7.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb7.append("messages");
        sb7.append(" ADD COLUMN ");
        this.dbInfo.getClass();
        sb7.append("epoch_time_created_at");
        sb7.append(" INTEGER NOT NULL DEFAULT 0 ;");
        this.ADD_EPOCH_TIME_CREATE_AT_COLUMN_INTO_MESSAGES_TABLE = sb7.toString();
    }

    @Override // com.helpshift.common.migrator.Migrator
    public void migrate() {
        migrateTable();
        migrateData();
    }

    private void migrateTable() {
        this.db.execSQL(this.ADD_HAS_OLDER_MESSAGES_COLUMN_INTO_INBOX_TABLE);
        this.db.execSQL(this.ADD_LAST_CONVERSATIONS_REDACTED_TIME_COLUMN_INTO_INBOX_TABLE);
        this.db.execSQL(this.ADD_FULL_PRIVACY_ENABLED_COLUMN_INTO_CONVERSATIONS_TABLE);
        this.db.execSQL(this.ADD_IS_REDACTED_COLUMN_INTO_CONVERSATIONS_TABLE);
        this.db.execSQL(this.ADD_EPOCH_TIME_CREATE_AT_COLUMN_INTO_MESSAGES_TABLE);
        this.db.execSQL(this.ADD_IS_REDACTED_COLUMN_INTO_MESSAGES_TABLE);
        this.db.execSQL(this.ADD_EPOCH_TIME_CREATE_AT_COLUMN_INTO_CONVERSATIONS_TABLE);
    }

    private void migrateData() {
        HashMap map = new HashMap();
        this.dbInfo.getClass();
        this.dbInfo.getClass();
        String[] strArr = {"_id", "created_at"};
        SQLiteDatabase sQLiteDatabase = this.db;
        this.dbInfo.getClass();
        Cursor cursorQuery = sQLiteDatabase.query("issues", strArr, null, null, null, null, null);
        if (cursorQuery.moveToFirst()) {
            do {
                this.dbInfo.getClass();
                long j = cursorQuery.getLong(cursorQuery.getColumnIndex("_id"));
                this.dbInfo.getClass();
                map.put(Long.valueOf(j), cursorQuery.getString(cursorQuery.getColumnIndex("created_at")));
            } while (cursorQuery.moveToNext());
        }
        cursorQuery.close();
        HashMap map2 = new HashMap();
        SQLiteDatabase sQLiteDatabase2 = this.db;
        this.dbInfo.getClass();
        Cursor cursorQuery2 = sQLiteDatabase2.query("messages", strArr, null, null, null, null, null);
        if (cursorQuery2.moveToFirst()) {
            do {
                this.dbInfo.getClass();
                long j2 = cursorQuery2.getLong(cursorQuery2.getColumnIndex("_id"));
                this.dbInfo.getClass();
                map2.put(Long.valueOf(j2), cursorQuery2.getString(cursorQuery2.getColumnIndex("created_at")));
            } while (cursorQuery2.moveToNext());
        }
        cursorQuery2.close();
        HashMap map3 = new HashMap();
        for (Map.Entry entry : map.entrySet()) {
            map3.put(entry.getKey(), Long.valueOf(HSDateFormatSpec.convertToEpochTime((String) entry.getValue())));
        }
        HashMap map4 = new HashMap();
        for (Map.Entry entry2 : map2.entrySet()) {
            map4.put(entry2.getKey(), Long.valueOf(HSDateFormatSpec.convertToEpochTime((String) entry2.getValue())));
        }
        for (Map.Entry entry3 : map3.entrySet()) {
            Long l = (Long) entry3.getKey();
            Long l2 = (Long) entry3.getValue();
            ContentValues contentValues = new ContentValues();
            this.dbInfo.getClass();
            contentValues.put("epoch_time_created_at", l2);
            StringBuilder sb = new StringBuilder();
            this.dbInfo.getClass();
            sb.append("_id");
            sb.append(" = ?");
            String string = sb.toString();
            String[] strArr2 = {String.valueOf(l)};
            SQLiteDatabase sQLiteDatabase3 = this.db;
            this.dbInfo.getClass();
            sQLiteDatabase3.update("issues", contentValues, string, strArr2);
        }
        for (Map.Entry entry4 : map4.entrySet()) {
            Long l3 = (Long) entry4.getKey();
            Long l4 = (Long) entry4.getValue();
            ContentValues contentValues2 = new ContentValues();
            this.dbInfo.getClass();
            contentValues2.put("epoch_time_created_at", l4);
            StringBuilder sb2 = new StringBuilder();
            this.dbInfo.getClass();
            sb2.append("_id");
            sb2.append(" = ?");
            String string2 = sb2.toString();
            String[] strArr3 = {String.valueOf(l3)};
            SQLiteDatabase sQLiteDatabase4 = this.db;
            this.dbInfo.getClass();
            sQLiteDatabase4.update("messages", contentValues2, string2, strArr3);
        }
    }
}
