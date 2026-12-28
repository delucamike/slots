package com.helpshift.common.conversation.migration;

import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import com.facebook.internal.ServerProtocol;
import com.helpshift.common.conversation.ConversationDBInfo;
import com.helpshift.common.migrator.Migrator;
import com.helpshift.support.search.storage.TableSearchToken;
import com.helpshift.util.HelpshiftContext;

/* JADX INFO: loaded from: classes.dex */
public class MigrationFromDb_7_to_8 extends Migrator {
    private String RENAME_CONVERSATION_TABLE;
    private String TEMP_TABLE_CONVERSATIONS;
    private ConversationDBInfo dbInfo;

    MigrationFromDb_7_to_8(SQLiteDatabase sQLiteDatabase) {
        super(sQLiteDatabase);
        this.dbInfo = new ConversationDBInfo();
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("issues");
        sb.append("_old");
        this.TEMP_TABLE_CONVERSATIONS = sb.toString();
        StringBuilder sb2 = new StringBuilder();
        sb2.append("ALTER TABLE ");
        this.dbInfo.getClass();
        sb2.append("issues");
        sb2.append(" RENAME TO ");
        sb2.append(this.TEMP_TABLE_CONVERSATIONS);
        this.RENAME_CONVERSATION_TABLE = sb2.toString();
    }

    @Override // com.helpshift.common.migrator.Migrator
    public void migrate() {
        migrateTable();
        if (getDuplicacyRecord() == 0) {
            migrateData();
        } else {
            HelpshiftContext.getCoreApi().resetUsersSyncStatusAndStartSetupForActiveUser();
        }
        dropTemporaryTables();
    }

    private void migrateTable() {
        this.db.execSQL(this.RENAME_CONVERSATION_TABLE);
        this.db.execSQL(this.dbInfo.CREATE_CONVERSATION_TABLE);
    }

    private void migrateData() {
        StringBuilder sb = new StringBuilder();
        sb.append("INSERT INTO ");
        this.dbInfo.getClass();
        sb.append("issues");
        sb.append(" (");
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("server_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("pre_conv_server_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("publish_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("uuid");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("user_local_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("title");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("issue_type");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append(ServerProtocol.DIALOG_PARAM_STATE);
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("show_agent_name");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("message_cursor");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("start_new_conversation_action");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("is_redacted");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("meta");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("last_user_activity_time");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("full_privacy_enabled");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("epoch_time_created_at");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("created_at");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("updated_at");
        sb.append(" ) SELECT ");
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("server_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("pre_conv_server_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("publish_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("uuid");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("user_local_id");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("title");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("issue_type");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append(ServerProtocol.DIALOG_PARAM_STATE);
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("show_agent_name");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("message_cursor");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("start_new_conversation_action");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("is_redacted");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("meta");
        sb.append(",");
        this.dbInfo.getClass();
        sb.append("last_user_activity_time");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("full_privacy_enabled");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("epoch_time_created_at");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("created_at");
        sb.append(TableSearchToken.COMMA_SEP);
        this.dbInfo.getClass();
        sb.append("updated_at");
        sb.append(" FROM ");
        sb.append(this.TEMP_TABLE_CONVERSATIONS);
        this.db.execSQL(sb.toString());
    }

    private int getDuplicacyRecord() {
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT Count(");
        this.dbInfo.getClass();
        sb.append("server_id");
        sb.append(") , Count(DISTINCT ");
        this.dbInfo.getClass();
        sb.append("server_id");
        sb.append(") FROM ");
        sb.append(this.TEMP_TABLE_CONVERSATIONS);
        String string = sb.toString();
        StringBuilder sb2 = new StringBuilder();
        sb2.append("SELECT Count(");
        this.dbInfo.getClass();
        sb2.append("pre_conv_server_id");
        sb2.append(") , Count(DISTINCT ");
        this.dbInfo.getClass();
        sb2.append("pre_conv_server_id");
        sb2.append(") FROM ");
        sb2.append(this.TEMP_TABLE_CONVERSATIONS);
        return getDuplicateRecord(string) + getDuplicateRecord(sb2.toString());
    }

    private int getDuplicateRecord(String str) {
        Cursor cursorRawQuery = this.db.rawQuery(str, null);
        try {
            return cursorRawQuery.moveToFirst() ? cursorRawQuery.getInt(0) - cursorRawQuery.getInt(1) : 0;
        } finally {
            if (cursorRawQuery != null) {
                cursorRawQuery.close();
            }
        }
    }

    private void dropTemporaryTables() {
        this.db.execSQL("DROP TABLE IF EXISTS " + this.TEMP_TABLE_CONVERSATIONS);
    }
}
