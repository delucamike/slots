package com.helpshift.common.conversation;

import android.content.ContentValues;
import android.content.Context;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.text.TextUtils;
import com.facebook.appevents.AppEventsConstants;
import com.facebook.internal.ServerProtocol;
import com.helpshift.common.ListUtils;
import com.helpshift.common.StringUtils;
import com.helpshift.common.util.HSDateFormatSpec;
import com.helpshift.constants.Tables;
import com.helpshift.conversation.activeconversation.message.AcceptedAppReviewMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminAttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminBotControlMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminImageAttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminMessageWithOptionInputDM;
import com.helpshift.conversation.activeconversation.message.AdminMessageWithTextInputDM;
import com.helpshift.conversation.activeconversation.message.AttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.AutoRetriableMessageDM;
import com.helpshift.conversation.activeconversation.message.ConfirmationAcceptedMessageDM;
import com.helpshift.conversation.activeconversation.message.ConfirmationRejectedMessageDM;
import com.helpshift.conversation.activeconversation.message.FAQListMessageDM;
import com.helpshift.conversation.activeconversation.message.FAQListMessageWithOptionInputDM;
import com.helpshift.conversation.activeconversation.message.FollowupAcceptedMessageDM;
import com.helpshift.conversation.activeconversation.message.FollowupRejectedMessageDM;
import com.helpshift.conversation.activeconversation.message.ImageAttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.MessageDM;
import com.helpshift.conversation.activeconversation.message.MessageType;
import com.helpshift.conversation.activeconversation.message.RequestAppReviewMessageDM;
import com.helpshift.conversation.activeconversation.message.RequestForReopenMessageDM;
import com.helpshift.conversation.activeconversation.message.RequestScreenshotMessageDM;
import com.helpshift.conversation.activeconversation.message.ScreenshotMessageDM;
import com.helpshift.conversation.activeconversation.message.UserBotControlMessageDM;
import com.helpshift.conversation.activeconversation.message.UserMessageDM;
import com.helpshift.conversation.activeconversation.message.UserResponseMessageForOptionInput;
import com.helpshift.conversation.activeconversation.message.UserResponseMessageForTextInputDM;
import com.helpshift.conversation.activeconversation.message.input.OptionInput;
import com.helpshift.conversation.activeconversation.message.input.TextInput;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dto.ImagePickerFile;
import com.helpshift.conversation.dto.IssueState;
import com.helpshift.conversation.dto.dao.ConversationInboxRecord;
import com.helpshift.conversation.states.ConversationCSATState;
import com.helpshift.platform.db.ConversationDBHelper;
import com.helpshift.support.Faq;
import com.helpshift.support.constants.FaqsColumns;
import com.helpshift.util.DatabaseUtils;
import com.helpshift.util.HSJSONUtils;
import com.helpshift.util.HSLogger;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
public class ConversationDB {
    private static final String TAG = "Helpshift_ConverDB";
    private static ConversationDB instance;
    private final ConversationDBHelper dbHelper;
    private final String KEY_CSAT_RATING = "csat_rating";
    private final String KEY_CSAT_STATE = "csat_state";
    private final String KEY_CSAT_FEEDBACK = "csat_feedback";
    private final String KEY_INCREMENT_MESSAGE_COUNT = "increment_message_count";
    private final String KEY_CONVERSATION_ENDED_DELEGATE_SENT = "ended_delegate_sent";
    private final String KEY_IMAGE_ATTACHMENT_DRAFT_ORIGINAL_NAME = "image_draft_orig_name";
    private final String KEY_IMAGE_ATTACHMENT_DRAFT_ORIGINAL_SIZE = "image_draft_orig_size";
    private final String KEY_IMAGE_ATTACHMENT_DRAFT_FILE_PATH = "image_draft_file_path";
    private final String KEY_IMAGE_ATTACHMENT_COMPRESSION_COPYING_DONE = "image_copy_done";
    private final String KEY_IS_AUTO_FILLED_PREISSUE = "is_autofilled_preissue";
    private final String KEY_REFERRED_MESSAGE_ID = "referredMessageId";
    private final String KEY_FOLLOW_UP_REJECTED_REASON = "rejected_reason";
    private final String KEY_FOLLOW_UP_REJECTED_OPEN_CONVERSATION = "rejected_conv_id";
    private final String KEY_IS_ANSWERED = "is_answered";
    private final String KEY_CONTENT_TYPE = "content_type";
    private final String KEY_FILE_NAME = "file_name";
    private final String KEY_URL = "url";
    private final String KEY_SIZE = "size";
    private final String KEY_THUMBNAIL_URL = "thumbnail_url";
    private final String KEY_THUMBNAIL_FILE_PATH = "thumbnailFilePath";
    private final String KEY_FILE_PATH = "filePath";
    private final String KEY_SEEN_AT_MESSAGE_CURSOR = "seen_cursor";
    private final String KEY_SEEN_SYNC_STATUS = "seen_sync_status";
    private final String KEY_READ_AT = "read_at";
    private final String KEY_INPUT_KEYBOARD = "input_keyboard";
    private final String KEY_INPUT_REQUIRED = "input_required";
    private final String KEY_INPUT_SKIP_LABEL = "input_skip_label";
    private final String KEY_INPUT_PLACEHOLDER = "input_placeholder";
    private final String KEY_INPUT_LABEL = "input_label";
    private final String KEY_INPUT_OPTIONS = "input_options";
    private final String KEY_OPTION_TYPE = "option_type";
    private final String KEY_OPTION_TITLE = "option_title";
    private final String KEY_OPTION_DATA = "option_data";
    private final String KEY_CHATBOT_INFO = "chatbot_info";
    private final String KEY_HAS_NEXT_BOT = "has_next_bot";
    private final String KEY_FAQS = Tables.FAQS;
    private final String KEY_FAQ_TITLE = "faq_title";
    private final String KEY_FAQ_PUBLISH_ID = "faq_publish_id";
    private final String KEY_FAQ_LANGUAGE = "faq_language";
    private final String KEY_IS_RESPONSE_SKIPPED = "is_response_skipped";
    private final String KEY_SELECTED_OPTION_DATA = "selected_option_data";
    private final String KEY_REFERRED_MESSAGE_TYPE = "referred_message_type";
    private final String KEY_BOT_ACTION_TYPE = "bot_action_type";
    private final String KEY_BOT_ENDED_REASON = "bot_ended_reason";
    private final String KEY_MESSAGE_SYNC_STATUS = "message_sync_status";
    private final String KEY_SECURE_ATTACHMENT = "is_secure";
    private final String KEY_IS_MESSAGE_EMPTY = "is_message_empty";
    private final String KEY_IS_SUGGESTION_READ_EVENT_SENT = "is_suggestion_read_event_sent";
    private final String KEY_SUGGESTION_READ_FAQ_PUBLISH_ID = "suggestion_read_faq_publish_id";
    private final String KEY_DATE_TIME = "dt";
    private final String KEY_TIMEZONE_ID = "timezone_id";
    private final ConversationDBInfo dbInfo = new ConversationDBInfo();

    private ConversationDB(Context context) {
        this.dbHelper = new ConversationDBHelper(context, this.dbInfo);
    }

    public static synchronized ConversationDB getInstance(Context context) {
        if (instance == null) {
            instance = new ConversationDB(context);
        }
        return instance;
    }

    private static ContentValues faqToContentValues(Faq faq) {
        ContentValues contentValues = new ContentValues();
        contentValues.put(FaqsColumns.QUESTION_ID, faq.getId());
        contentValues.put("publish_id", faq.publish_id);
        contentValues.put(FaqsColumns.LANGUAGE, faq.language);
        contentValues.put("section_id", faq.section_publish_id);
        contentValues.put("title", faq.title);
        contentValues.put("body", faq.body);
        contentValues.put(FaqsColumns.HELPFUL, Integer.valueOf(faq.is_helpful));
        contentValues.put(FaqsColumns.RTL, faq.is_rtl);
        contentValues.put(FaqsColumns.TAGS, String.valueOf(new JSONArray((Collection) faq.getTags())));
        contentValues.put(FaqsColumns.CATEGORY_TAGS, String.valueOf(new JSONArray((Collection) faq.getCategoryTags())));
        return contentValues;
    }

    /* JADX WARN: Code duplicated, block: B:26:0x0040 A[Catch: all -> 0x0044, TRY_ENTER, TryCatch #1 {all -> 0x0044, blocks: (B:10:0x0026, B:26:0x0040, B:29:0x0046), top: B:32:0x0002 }] */
    private synchronized Conversation readConversation(String str, String[] strArr) {
        Cursor cursorQuery;
        Conversation conversationCursorToReadableConversation;
        Cursor cursor = null;
        conversationCursorToReadableConversation = null;
        conversationCursorToReadableConversation = null;
        try {
            try {
                SQLiteDatabase readableDatabase = this.dbHelper.getReadableDatabase();
                this.dbInfo.getClass();
                cursorQuery = readableDatabase.query("issues", null, str, strArr, null, null, null);
                try {
                    try {
                        conversationCursorToReadableConversation = cursorQuery.moveToFirst() ? cursorToReadableConversation(cursorQuery) : null;
                        if (cursorQuery != null) {
                            cursorQuery.close();
                        }
                    } catch (Exception e) {
                        e = e;
                        HSLogger.e(TAG, "Error in read conversations with localId", e);
                        if (cursorQuery != null) {
                        }
                        return conversationCursorToReadableConversation;
                    }
                } catch (Throwable th) {
                    th = th;
                    cursor = cursorQuery;
                    if (cursor != null) {
                        cursor.close();
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                throw th2;
            }
        } catch (Exception e2) {
            e = e2;
            cursorQuery = null;
        } catch (Throwable th3) {
            th = th3;
            if (cursor != null) {
                cursor.close();
            }
            throw th;
        }
        return conversationCursorToReadableConversation;
    }

    public synchronized List<Conversation> readConversationsWithLocalId(long j) {
        ArrayList arrayList;
        arrayList = new ArrayList();
        Cursor cursor = null;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("user_local_id");
        sb.append(" = ?");
        String string = sb.toString();
        String[] strArr = {String.valueOf(j)};
        try {
            try {
                SQLiteDatabase readableDatabase = this.dbHelper.getReadableDatabase();
                this.dbInfo.getClass();
                Cursor cursorQuery = readableDatabase.query("issues", null, string, strArr, null, null, null);
                try {
                    if (cursorQuery.moveToFirst()) {
                        do {
                            arrayList.add(cursorToReadableConversation(cursorQuery));
                        } while (cursorQuery.moveToNext());
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    cursor = cursorQuery;
                    HSLogger.e(TAG, "Error in read conversations with localId", e);
                    if (cursor != null) {
                        cursor.close();
                    }
                } catch (Throwable th) {
                    th = th;
                    cursor = cursorQuery;
                    if (cursor != null) {
                        cursor.close();
                    }
                    throw th;
                }
            } catch (Exception e2) {
                e = e2;
            }
        } catch (Throwable th2) {
            th = th2;
        }
        return arrayList;
    }

    public synchronized Conversation readConversationWithLocalId(Long l) {
        StringBuilder sb;
        sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(" = ?");
        return readConversation(sb.toString(), new String[]{String.valueOf(l)});
    }

    public synchronized void deleteConversationWithLocalId(long j) {
        SQLiteDatabase writableDatabase;
        String str;
        String str2;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(" = ?");
        String string = sb.toString();
        String[] strArr = {String.valueOf(j)};
        StringBuilder sb2 = new StringBuilder();
        this.dbInfo.getClass();
        sb2.append("conversation_id");
        sb2.append(" = ?");
        String string2 = sb2.toString();
        SQLiteDatabase sQLiteDatabase = null;
        try {
            try {
                writableDatabase = this.dbHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    this.dbInfo.getClass();
                    writableDatabase.delete("issues", string, strArr);
                    this.dbInfo.getClass();
                    writableDatabase.delete("messages", string2, strArr);
                    writableDatabase.setTransactionSuccessful();
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e) {
                            e = e;
                            str = TAG;
                            str2 = "Exception in ending transaction deleteConversationWithLocalId : " + j;
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Exception e2) {
                    e = e2;
                    sQLiteDatabase = writableDatabase;
                    HSLogger.e(TAG, "Error in delete conversation with localId", e);
                    if (sQLiteDatabase != null) {
                        try {
                            sQLiteDatabase.endTransaction();
                        } catch (Exception e3) {
                            e = e3;
                            str = TAG;
                            str2 = "Exception in ending transaction deleteConversationWithLocalId : " + j;
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Exception in ending transaction deleteConversationWithLocalId : " + j, e4);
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

    public synchronized Conversation readConversationWithServerId(String str) {
        StringBuilder sb;
        sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("server_id");
        sb.append(" = ?");
        return readConversation(sb.toString(), new String[]{String.valueOf(str)});
    }

    public synchronized Conversation readPreConversationWithServerId(String str) {
        StringBuilder sb;
        sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("pre_conv_server_id");
        sb.append(" = ?");
        return readConversation(sb.toString(), new String[]{String.valueOf(str)});
    }

    public synchronized long insertConversation(Conversation conversation) {
        long jInsert;
        ContentValues contentValues = readableConversationToContentValues(conversation);
        jInsert = -1;
        try {
            SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
            this.dbInfo.getClass();
            jInsert = writableDatabase.insert("issues", null, contentValues);
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in insert conversation", e);
        }
        return jInsert;
    }

    public synchronized List<Long> insertConversations(List<Conversation> list) {
        SQLiteDatabase writableDatabase;
        String str;
        String str2;
        SQLiteDatabase sQLiteDatabase = null;
        if (list.size() == 0) {
            return null;
        }
        ArrayList<ContentValues> arrayList = new ArrayList();
        Iterator<Conversation> it = list.iterator();
        while (it.hasNext()) {
            arrayList.add(readableConversationToContentValues(it.next()));
        }
        ArrayList arrayList2 = new ArrayList();
        try {
            try {
                writableDatabase = this.dbHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    for (ContentValues contentValues : arrayList) {
                        this.dbInfo.getClass();
                        arrayList2.add(Long.valueOf(writableDatabase.insert("issues", null, contentValues)));
                    }
                    writableDatabase.setTransactionSuccessful();
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e) {
                            e = e;
                            str = TAG;
                            str2 = "Error in insert conversations inside finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Exception e2) {
                    e = e2;
                    sQLiteDatabase = writableDatabase;
                    HSLogger.e(TAG, "Error in insert conversations", e);
                    if (sQLiteDatabase != null) {
                        try {
                            sQLiteDatabase.endTransaction();
                        } catch (Exception e3) {
                            e = e3;
                            str = TAG;
                            str2 = "Error in insert conversations inside finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in insert conversations inside finally block", e4);
                        }
                    }
                    throw th;
                }
            } catch (Exception e5) {
                e = e5;
            }
            return arrayList2;
        } catch (Throwable th2) {
            th = th2;
            writableDatabase = sQLiteDatabase;
        }
    }

    public synchronized void updateConversation(Conversation conversation) {
        ArrayList arrayList = new ArrayList();
        arrayList.add(conversation);
        updateConversations(arrayList);
    }

    public synchronized void updateLastUserActivityTimeInConversation(Long l, long j) {
        ContentValues contentValues = new ContentValues();
        this.dbInfo.getClass();
        contentValues.put("last_user_activity_time", Long.valueOf(j));
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(" = ?");
        String string = sb.toString();
        String[] strArr = {String.valueOf(l)};
        try {
            SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
            this.dbInfo.getClass();
            writableDatabase.update("issues", contentValues, string, strArr);
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in updateLastUserActivityTimeInConversation", e);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r2v1 */
    /* JADX WARN: Type inference failed for: r2v10 */
    /* JADX WARN: Type inference failed for: r2v11 */
    /* JADX WARN: Type inference failed for: r2v12 */
    /* JADX WARN: Type inference failed for: r2v13 */
    /* JADX WARN: Type inference failed for: r2v2 */
    /* JADX WARN: Type inference failed for: r2v4, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r2v5 */
    /* JADX WARN: Type inference failed for: r2v6 */
    /* JADX WARN: Type inference failed for: r2v9 */
    /* JADX WARN: Type inference failed for: r5v3 */
    /* JADX WARN: Type inference failed for: r5v4, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r5v6, types: [android.database.sqlite.SQLiteDatabase] */
    public synchronized void updateConversations(List<Conversation> list) {
        int i;
        ?? writableDatabase;
        String str;
        String str2;
        int size;
        if (list.size() == 0) {
            return;
        }
        ArrayList arrayList = new ArrayList();
        ArrayList arrayList2 = new ArrayList();
        Iterator<Conversation> it = list.iterator();
        while (true) {
            i = 0;
            if (!it.hasNext()) {
                break;
            }
            Conversation next = it.next();
            arrayList.add(readableConversationToContentValues(next));
            arrayList2.add(new String[]{String.valueOf(next.localId)});
        }
        ?? r2 = 0;
        ?? r3 = 0;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(" = ?");
        String string = sb.toString();
        try {
            try {
                writableDatabase = this.dbHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    while (true) {
                        size = list.size();
                        if (i >= size) {
                            break;
                        }
                        this.dbInfo.getClass();
                        writableDatabase.update("issues", (ContentValues) arrayList.get(i), string, (String[]) arrayList2.get(i));
                        i++;
                    }
                    writableDatabase.setTransactionSuccessful();
                    r2 = size;
                    if (writableDatabase != 0) {
                        try {
                            writableDatabase.endTransaction();
                            r2 = size;
                        } catch (Exception e) {
                            e = e;
                            str = TAG;
                            str2 = "Error in update conversations inside finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Exception e2) {
                    e = e2;
                    r3 = writableDatabase;
                    HSLogger.e(TAG, "Error in update conversations", e);
                    r2 = r3;
                    if (r3 != 0) {
                        try {
                            r3.endTransaction();
                            r2 = r3;
                        } catch (Exception e3) {
                            e = e3;
                            str = TAG;
                            str2 = "Error in update conversations inside finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != 0) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in update conversations inside finally block", e4);
                        }
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                th = th2;
                writableDatabase = r2;
            }
        } catch (Exception e5) {
            e = e5;
        }
    }

    public synchronized ConversationInboxRecord storeConversationInboxRecord(ConversationInboxRecord conversationInboxRecord) {
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("user_local_id");
        sb.append(" = ?");
        String string = sb.toString();
        String[] strArr = {String.valueOf(conversationInboxRecord.userLocalId)};
        ContentValues contentValuesConversationInboxRecordToContentValues = conversationInboxRecordToContentValues(conversationInboxRecord);
        try {
            SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
            this.dbInfo.getClass();
            if (exists(writableDatabase, "conversation_inbox", string, strArr)) {
                this.dbInfo.getClass();
                writableDatabase.update("conversation_inbox", contentValuesConversationInboxRecordToContentValues, string, strArr);
            } else {
                this.dbInfo.getClass();
                writableDatabase.insert("conversation_inbox", null, contentValuesConversationInboxRecordToContentValues);
            }
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in store conversation inbox record", e);
        }
        return conversationInboxRecord;
    }

    /* JADX WARN: Code duplicated, block: B:27:0x0062 A[Catch: all -> 0x0066, TRY_ENTER, TryCatch #2 {, blocks: (B:3:0x0001, B:11:0x0046, B:27:0x0062, B:28:0x0065), top: B:34:0x0001 }] */
    public synchronized ConversationInboxRecord readConversationInboxRecord(long j) {
        Cursor cursorQuery;
        ConversationInboxRecord conversationInboxRecordCursorToConversationInboxRecord;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("user_local_id");
        sb.append(" = ?");
        String string = sb.toString();
        String[] strArr = {String.valueOf(j)};
        Cursor cursor = null;
        conversationInboxRecordCursorToConversationInboxRecord = null;
        conversationInboxRecordCursorToConversationInboxRecord = null;
        try {
            SQLiteDatabase readableDatabase = this.dbHelper.getReadableDatabase();
            this.dbInfo.getClass();
            cursorQuery = readableDatabase.query("conversation_inbox", null, string, strArr, null, null, null);
            try {
                try {
                    conversationInboxRecordCursorToConversationInboxRecord = cursorQuery.moveToFirst() ? cursorToConversationInboxRecord(cursorQuery) : null;
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e(TAG, "Error in read conversation inbox record", e);
                    if (cursorQuery != null) {
                    }
                    return conversationInboxRecordCursorToConversationInboxRecord;
                }
            } catch (Throwable th) {
                Cursor cursor2 = cursorQuery;
                th = th;
                cursor = cursor2;
                if (cursor != null) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e2) {
            e = e2;
            cursorQuery = null;
        } catch (Throwable th2) {
            th = th2;
            if (cursor != null) {
                cursor.close();
            }
            throw th;
        }
        return conversationInboxRecordCursorToConversationInboxRecord;
    }

    public synchronized long insertMessage(MessageDM messageDM) {
        long jInsert;
        ContentValues contentValues = readableMessageToContentValues(messageDM);
        jInsert = -1;
        try {
            SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
            this.dbInfo.getClass();
            jInsert = writableDatabase.insert("messages", null, contentValues);
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in insert message", e);
        }
        return jInsert;
    }

    public synchronized List<Long> insertMessages(List<MessageDM> list) {
        SQLiteDatabase writableDatabase;
        String str;
        String str2;
        SQLiteDatabase sQLiteDatabase = null;
        if (list.size() == 0) {
            return null;
        }
        ArrayList<ContentValues> arrayList = new ArrayList();
        Iterator<MessageDM> it = list.iterator();
        while (it.hasNext()) {
            arrayList.add(readableMessageToContentValues(it.next()));
        }
        ArrayList arrayList2 = new ArrayList();
        try {
            try {
                writableDatabase = this.dbHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    for (ContentValues contentValues : arrayList) {
                        this.dbInfo.getClass();
                        arrayList2.add(Long.valueOf(writableDatabase.insert("messages", null, contentValues)));
                    }
                    writableDatabase.setTransactionSuccessful();
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e) {
                            e = e;
                            str = TAG;
                            str2 = "Error in insert messages inside finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Exception e2) {
                    e = e2;
                    sQLiteDatabase = writableDatabase;
                    HSLogger.e(TAG, "Error in insert messages", e);
                    if (sQLiteDatabase != null) {
                        try {
                            sQLiteDatabase.endTransaction();
                        } catch (Exception e3) {
                            e = e3;
                            str = TAG;
                            str2 = "Error in insert messages inside finally block";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != null) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in insert messages inside finally block", e4);
                        }
                    }
                    throw th;
                }
            } catch (Exception e5) {
                e = e5;
            }
            return arrayList2;
        } catch (Throwable th2) {
            th = th2;
            writableDatabase = sQLiteDatabase;
        }
    }

    /* JADX WARN: Code duplicated, block: B:37:0x00b4 A[Catch: all -> 0x0123, TRY_ENTER, TryCatch #1 {, blocks: (B:3:0x0001, B:84:0x0115, B:90:0x0122, B:86:0x011b, B:87:0x011e, B:63:0x00eb, B:65:0x00f1, B:66:0x00f4, B:37:0x00b4, B:39:0x00ba, B:40:0x00bd, B:28:0x009e, B:30:0x00a4, B:35:0x00ab, B:75:0x00ff, B:77:0x0105, B:82:0x010c, B:54:0x00d5, B:56:0x00db, B:61:0x00e2), top: B:94:0x0001, inners: #6, #7, #13 }] */
    /* JADX WARN: Code duplicated, block: B:63:0x00eb A[Catch: all -> 0x0123, TRY_ENTER, TryCatch #1 {, blocks: (B:3:0x0001, B:84:0x0115, B:90:0x0122, B:86:0x011b, B:87:0x011e, B:63:0x00eb, B:65:0x00f1, B:66:0x00f4, B:37:0x00b4, B:39:0x00ba, B:40:0x00bd, B:28:0x009e, B:30:0x00a4, B:35:0x00ab, B:75:0x00ff, B:77:0x0105, B:82:0x010c, B:54:0x00d5, B:56:0x00db, B:61:0x00e2), top: B:94:0x0001, inners: #6, #7, #13 }] */
    /* JADX WARN: Code duplicated, block: B:77:0x0105 A[Catch: all -> 0x0109, Exception -> 0x010b, TRY_LEAVE, TryCatch #7 {all -> 0x0109, blocks: (B:75:0x00ff, B:77:0x0105, B:82:0x010c), top: B:95:0x00ff, outer: #1, inners: #2 }] */
    /* JADX WARN: Code duplicated, block: B:88:0x011f A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:89:0x0121  */
    /* JADX WARN: Code duplicated, block: B:95:0x00ff A[EXC_TOP_SPLITTER, SYNTHETIC] */
    public synchronized List<MessageDM> readMessagesForConversations(Collection<Long> collection) {
        ArrayList arrayList;
        SQLiteDatabase readableDatabase;
        Cursor cursorQuery;
        arrayList = new ArrayList();
        Cursor cursor = null;
        cursor = null;
        cursor = null;
        cursor = null;
        SQLiteDatabase sQLiteDatabase = null;
        try {
            List<List> listCreateBatches = DatabaseUtils.createBatches(DatabaseUtils.MAX_WILDCARD_COUNT, new ArrayList(collection));
            readableDatabase = this.dbHelper.getReadableDatabase();
            try {
                readableDatabase.beginTransaction();
                for (List list : listCreateBatches) {
                    String strMakePlaceholders = DatabaseUtils.makePlaceholders(list.size());
                    StringBuilder sb = new StringBuilder();
                    this.dbInfo.getClass();
                    sb.append("conversation_id");
                    sb.append(" IN (");
                    sb.append(strMakePlaceholders);
                    sb.append(")");
                    String string = sb.toString();
                    String[] strArr = new String[list.size()];
                    for (int i = 0; i < list.size(); i++) {
                        strArr[i] = String.valueOf(list.get(i));
                    }
                    this.dbInfo.getClass();
                    cursorQuery = readableDatabase.query("messages", null, string, strArr, null, null, null);
                    try {
                        if (cursorQuery.moveToFirst()) {
                            do {
                                MessageDM messageDMCursorToMessageDM = cursorToMessageDM(cursorQuery);
                                if (messageDMCursorToMessageDM != null) {
                                    arrayList.add(messageDMCursorToMessageDM);
                                }
                            } while (cursorQuery.moveToNext());
                        }
                        cursor = cursorQuery;
                    } catch (Exception e) {
                        e = e;
                        sQLiteDatabase = readableDatabase;
                        try {
                            HSLogger.e(TAG, "Error in read messages", e);
                            if (sQLiteDatabase != null) {
                                try {
                                    try {
                                        if (sQLiteDatabase.inTransaction()) {
                                            sQLiteDatabase.endTransaction();
                                        }
                                        if (cursorQuery != null) {
                                            cursorQuery.close();
                                        }
                                    } catch (Exception e2) {
                                        HSLogger.e(TAG, "Error in read messages inside finally block, ", e2);
                                        if (cursorQuery != null) {
                                            cursorQuery.close();
                                        }
                                    }
                                } catch (Throwable th) {
                                    if (cursorQuery != null) {
                                        cursorQuery.close();
                                    }
                                    throw th;
                                }
                            } else if (cursorQuery != null) {
                                cursorQuery.close();
                            }
                            return arrayList;
                        } catch (Throwable th2) {
                            th = th2;
                            readableDatabase = sQLiteDatabase;
                            cursor = cursorQuery;
                            if (readableDatabase != null) {
                                try {
                                    try {
                                        if (readableDatabase.inTransaction()) {
                                            readableDatabase.endTransaction();
                                        }
                                        if (cursor != null) {
                                            cursor.close();
                                        }
                                    } catch (Exception e3) {
                                        HSLogger.e(TAG, "Error in read messages inside finally block, ", e3);
                                        if (cursor != null) {
                                            cursor.close();
                                        }
                                        throw th;
                                    }
                                } catch (Throwable th3) {
                                    if (cursor != null) {
                                        cursor.close();
                                    }
                                    throw th3;
                                }
                            } else if (cursor != null) {
                                cursor.close();
                            }
                            throw th;
                        }
                    } catch (Throwable th4) {
                        th = th4;
                        cursor = cursorQuery;
                        if (readableDatabase != null) {
                            if (readableDatabase.inTransaction()) {
                                readableDatabase.endTransaction();
                            }
                            if (cursor != null) {
                                cursor.close();
                            }
                        } else if (cursor != null) {
                            cursor.close();
                        }
                        throw th;
                    }
                }
                readableDatabase.setTransactionSuccessful();
                if (readableDatabase != null) {
                    try {
                        try {
                            if (readableDatabase.inTransaction()) {
                                readableDatabase.endTransaction();
                            }
                            if (cursor != null) {
                                cursor.close();
                            }
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in read messages inside finally block, ", e4);
                            if (cursor != null) {
                                cursor.close();
                            }
                        }
                    } catch (Throwable th5) {
                        if (cursor != null) {
                            cursor.close();
                        }
                        throw th5;
                    }
                } else if (cursor != null) {
                    cursor.close();
                }
            } catch (Exception e5) {
                e = e5;
                cursorQuery = cursor;
            } catch (Throwable th6) {
                th = th6;
                if (readableDatabase != null) {
                    if (readableDatabase.inTransaction()) {
                        readableDatabase.endTransaction();
                    }
                    if (cursor != null) {
                        cursor.close();
                    }
                } else if (cursor != null) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e6) {
            e = e6;
            cursorQuery = null;
        } catch (Throwable th7) {
            th = th7;
            readableDatabase = null;
        }
        return arrayList;
    }

    /* JADX WARN: Code duplicated, block: B:40:0x0152 A[Catch: all -> 0x01c1, TRY_ENTER, TryCatch #0 {, blocks: (B:3:0x0001, B:4:0x000a, B:6:0x0011, B:87:0x01b3, B:93:0x01c0, B:89:0x01b9, B:90:0x01bc, B:66:0x0189, B:68:0x018f, B:69:0x0192, B:40:0x0152, B:42:0x0158, B:43:0x015b, B:31:0x013c, B:33:0x0142, B:38:0x0149, B:78:0x019d, B:80:0x01a3, B:85:0x01aa, B:57:0x0173, B:59:0x0179, B:64:0x0180), top: B:97:0x0001, inners: #2, #4, #11 }] */
    /* JADX WARN: Code duplicated, block: B:66:0x0189 A[Catch: all -> 0x01c1, TRY_ENTER, TryCatch #0 {, blocks: (B:3:0x0001, B:4:0x000a, B:6:0x0011, B:87:0x01b3, B:93:0x01c0, B:89:0x01b9, B:90:0x01bc, B:66:0x0189, B:68:0x018f, B:69:0x0192, B:40:0x0152, B:42:0x0158, B:43:0x015b, B:31:0x013c, B:33:0x0142, B:38:0x0149, B:78:0x019d, B:80:0x01a3, B:85:0x01aa, B:57:0x0173, B:59:0x0179, B:64:0x0180), top: B:97:0x0001, inners: #2, #4, #11 }] */
    /* JADX WARN: Code duplicated, block: B:80:0x01a3 A[Catch: all -> 0x01a7, Exception -> 0x01a9, TRY_LEAVE, TryCatch #4 {all -> 0x01a7, blocks: (B:78:0x019d, B:80:0x01a3, B:85:0x01aa), top: B:99:0x019d, outer: #0, inners: #3 }] */
    /* JADX WARN: Code duplicated, block: B:91:0x01bd A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:92:0x01bf  */
    /* JADX WARN: Code duplicated, block: B:99:0x019d A[EXC_TOP_SPLITTER, SYNTHETIC] */
    public synchronized Map<Long, Integer> getMessagesCountForConversations(List<Long> list, String[] strArr) {
        HashMap map;
        SQLiteDatabase readableDatabase;
        Cursor cursorQuery;
        map = new HashMap();
        Iterator<Long> it = list.iterator();
        while (it.hasNext()) {
            map.put(it.next(), 0);
        }
        Cursor cursor = null;
        cursor = null;
        cursor = null;
        cursor = null;
        SQLiteDatabase sQLiteDatabase = null;
        try {
            List<List> listCreateBatches = DatabaseUtils.createBatches(DatabaseUtils.MAX_WILDCARD_COUNT, new ArrayList(list));
            readableDatabase = this.dbHelper.getReadableDatabase();
            try {
                readableDatabase.beginTransaction();
                for (List list2 : listCreateBatches) {
                    String strMakePlaceholders = DatabaseUtils.makePlaceholders(list2.size());
                    StringBuilder sb = new StringBuilder();
                    StringBuilder sb2 = new StringBuilder();
                    this.dbInfo.getClass();
                    sb2.append("conversation_id");
                    sb2.append(" IN (");
                    sb2.append(strMakePlaceholders);
                    sb2.append(")");
                    sb.append(sb2.toString());
                    ArrayList arrayList = new ArrayList();
                    Iterator it2 = list2.iterator();
                    while (it2.hasNext()) {
                        arrayList.add(String.valueOf((Long) it2.next()));
                    }
                    if (strArr != null) {
                        String strMakePlaceholders2 = DatabaseUtils.makePlaceholders(strArr.length);
                        StringBuilder sb3 = new StringBuilder();
                        this.dbInfo.getClass();
                        sb3.append("type");
                        sb3.append(" IN (");
                        sb3.append(strMakePlaceholders2);
                        sb3.append(")");
                        String string = sb3.toString();
                        sb.append(" AND ");
                        sb.append(string);
                        arrayList.addAll(Arrays.asList(strArr));
                    }
                    String[] strArr2 = new String[arrayList.size()];
                    arrayList.toArray(strArr2);
                    this.dbInfo.getClass();
                    this.dbInfo.getClass();
                    String string2 = sb.toString();
                    this.dbInfo.getClass();
                    cursorQuery = readableDatabase.query("messages", new String[]{"COUNT(*) AS COUNT", "conversation_id"}, string2, strArr2, "conversation_id", null, null);
                    try {
                        if (cursorQuery.moveToFirst()) {
                            do {
                                this.dbInfo.getClass();
                                map.put(Long.valueOf(cursorQuery.getLong(cursorQuery.getColumnIndex("conversation_id"))), Integer.valueOf(cursorQuery.getInt(cursorQuery.getColumnIndex("COUNT"))));
                            } while (cursorQuery.moveToNext());
                        }
                        cursor = cursorQuery;
                    } catch (Exception e) {
                        e = e;
                        sQLiteDatabase = readableDatabase;
                        try {
                            HSLogger.e(TAG, "Error in get messages count", e);
                            if (sQLiteDatabase != null) {
                                try {
                                    try {
                                        if (sQLiteDatabase.inTransaction()) {
                                            sQLiteDatabase.endTransaction();
                                        }
                                        if (cursorQuery != null) {
                                            cursorQuery.close();
                                        }
                                    } catch (Exception e2) {
                                        HSLogger.e(TAG, "Error in get messages count inside finally block, ", e2);
                                        if (cursorQuery != null) {
                                            cursorQuery.close();
                                        }
                                    }
                                } catch (Throwable th) {
                                    if (cursorQuery != null) {
                                        cursorQuery.close();
                                    }
                                    throw th;
                                }
                            } else if (cursorQuery != null) {
                                cursorQuery.close();
                            }
                            return map;
                        } catch (Throwable th2) {
                            th = th2;
                            readableDatabase = sQLiteDatabase;
                            cursor = cursorQuery;
                            if (readableDatabase != null) {
                                try {
                                    try {
                                        if (readableDatabase.inTransaction()) {
                                            readableDatabase.endTransaction();
                                        }
                                        if (cursor != null) {
                                            cursor.close();
                                        }
                                    } catch (Exception e3) {
                                        HSLogger.e(TAG, "Error in get messages count inside finally block, ", e3);
                                        if (cursor != null) {
                                            cursor.close();
                                        }
                                        throw th;
                                    }
                                } catch (Throwable th3) {
                                    if (cursor != null) {
                                        cursor.close();
                                    }
                                    throw th3;
                                }
                            } else if (cursor != null) {
                                cursor.close();
                            }
                            throw th;
                        }
                    } catch (Throwable th4) {
                        th = th4;
                        cursor = cursorQuery;
                        if (readableDatabase != null) {
                            if (readableDatabase.inTransaction()) {
                                readableDatabase.endTransaction();
                            }
                            if (cursor != null) {
                                cursor.close();
                            }
                        } else if (cursor != null) {
                            cursor.close();
                        }
                        throw th;
                    }
                }
                readableDatabase.setTransactionSuccessful();
                try {
                    if (readableDatabase != null) {
                        try {
                            if (readableDatabase.inTransaction()) {
                                readableDatabase.endTransaction();
                            }
                            if (cursor != null) {
                                cursor.close();
                            }
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in get messages count inside finally block, ", e4);
                            if (cursor != null) {
                                cursor.close();
                            }
                        }
                    } else if (cursor != null) {
                        cursor.close();
                    }
                } catch (Throwable th5) {
                    if (cursor != null) {
                        cursor.close();
                    }
                    throw th5;
                }
            } catch (Exception e5) {
                e = e5;
                cursorQuery = cursor;
            } catch (Throwable th6) {
                th = th6;
                if (readableDatabase != null) {
                    if (readableDatabase.inTransaction()) {
                        readableDatabase.endTransaction();
                    }
                    if (cursor != null) {
                        cursor.close();
                    }
                } else if (cursor != null) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e6) {
            e = e6;
            cursorQuery = null;
        } catch (Throwable th7) {
            th = th7;
            readableDatabase = null;
        }
        return map;
    }

    public synchronized List<MessageDM> readMessages(long j) {
        StringBuilder sb;
        sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("conversation_id");
        sb.append(" = ?");
        return readMessages(sb.toString(), new String[]{String.valueOf(j)});
    }

    public synchronized List<MessageDM> readMessages(long j, MessageType messageType) {
        StringBuilder sb;
        sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("conversation_id");
        sb.append(" = ? AND ");
        this.dbInfo.getClass();
        sb.append("type");
        sb.append(" = ?");
        return readMessages(sb.toString(), new String[]{String.valueOf(j), messageType.getValue()});
    }

    private List<MessageDM> readMessages(String str, String[] strArr) throws Throwable {
        ArrayList arrayList = new ArrayList();
        Cursor cursor = null;
        try {
            try {
                SQLiteDatabase readableDatabase = this.dbHelper.getReadableDatabase();
                this.dbInfo.getClass();
                Cursor cursorQuery = readableDatabase.query("messages", null, str, strArr, null, null, null);
                try {
                    if (cursorQuery.moveToFirst()) {
                        do {
                            MessageDM messageDMCursorToMessageDM = cursorToMessageDM(cursorQuery);
                            if (messageDMCursorToMessageDM != null) {
                                arrayList.add(messageDMCursorToMessageDM);
                            }
                        } while (cursorQuery.moveToNext());
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    cursor = cursorQuery;
                    HSLogger.e(TAG, "Error in read messages", e);
                    if (cursor != null) {
                        cursor.close();
                    }
                } catch (Throwable th) {
                    th = th;
                    cursor = cursorQuery;
                    if (cursor != null) {
                        cursor.close();
                    }
                    throw th;
                }
            } catch (Exception e2) {
                e = e2;
            }
            return arrayList;
        } catch (Throwable th2) {
            th = th2;
        }
    }

    public synchronized void updateMessage(MessageDM messageDM) {
        ArrayList arrayList = new ArrayList();
        arrayList.add(messageDM);
        updateMessages(arrayList);
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r2v1 */
    /* JADX WARN: Type inference failed for: r2v10 */
    /* JADX WARN: Type inference failed for: r2v11 */
    /* JADX WARN: Type inference failed for: r2v12 */
    /* JADX WARN: Type inference failed for: r2v13 */
    /* JADX WARN: Type inference failed for: r2v2 */
    /* JADX WARN: Type inference failed for: r2v4, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r2v5 */
    /* JADX WARN: Type inference failed for: r2v6 */
    /* JADX WARN: Type inference failed for: r2v9 */
    /* JADX WARN: Type inference failed for: r5v3 */
    /* JADX WARN: Type inference failed for: r5v4, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r5v6, types: [android.database.sqlite.SQLiteDatabase] */
    public synchronized void updateMessages(List<MessageDM> list) {
        int i;
        ?? writableDatabase;
        String str;
        String str2;
        int size;
        if (list.size() == 0) {
            return;
        }
        ArrayList arrayList = new ArrayList();
        ArrayList arrayList2 = new ArrayList();
        Iterator<MessageDM> it = list.iterator();
        while (true) {
            i = 0;
            if (!it.hasNext()) {
                break;
            }
            MessageDM next = it.next();
            arrayList.add(readableMessageToContentValues(next));
            arrayList2.add(new String[]{String.valueOf(next.localId)});
        }
        ?? r2 = 0;
        ?? r3 = 0;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(" = ?");
        String string = sb.toString();
        try {
            try {
                writableDatabase = this.dbHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    while (true) {
                        size = list.size();
                        if (i >= size) {
                            break;
                        }
                        this.dbInfo.getClass();
                        writableDatabase.update("messages", (ContentValues) arrayList.get(i), string, (String[]) arrayList2.get(i));
                        i++;
                    }
                    writableDatabase.setTransactionSuccessful();
                    r2 = size;
                    if (writableDatabase != 0) {
                        try {
                            writableDatabase.endTransaction();
                            r2 = size;
                        } catch (Exception e) {
                            e = e;
                            str = TAG;
                            str2 = "Error in update messages";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Exception e2) {
                    e = e2;
                    r3 = writableDatabase;
                    HSLogger.e(TAG, "Error in update messages", e);
                    r2 = r3;
                    if (r3 != 0) {
                        try {
                            r3.endTransaction();
                            r2 = r3;
                        } catch (Exception e3) {
                            e = e3;
                            str = TAG;
                            str2 = "Error in update messages";
                            HSLogger.e(str, str2, e);
                        }
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != 0) {
                        try {
                            writableDatabase.endTransaction();
                        } catch (Exception e4) {
                            HSLogger.e(TAG, "Error in update messages", e4);
                        }
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                th = th2;
                writableDatabase = r2;
            }
        } catch (Exception e5) {
            e = e5;
        }
    }

    public synchronized boolean deleteMessagesForConversation(long j) {
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("conversation_id");
        sb.append("= ? ");
        String string = sb.toString();
        String[] strArr = {String.valueOf(j)};
        try {
            SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
            this.dbInfo.getClass();
            writableDatabase.delete("messages", string, strArr);
        } catch (Exception e) {
            HSLogger.e(TAG, "Error deleting messages for : " + j, e);
            return false;
        }
        return true;
    }

    private boolean exists(SQLiteDatabase sQLiteDatabase, String str, String str2, String[] strArr) {
        StringBuilder sb = new StringBuilder();
        sb.append("SELECT COUNT(*) FROM ");
        sb.append(str);
        sb.append(" WHERE ");
        sb.append(str2);
        sb.append(" LIMIT 1");
        return android.database.DatabaseUtils.longForQuery(sQLiteDatabase, sb.toString(), strArr) > 0;
    }

    private ConversationInboxRecord cursorToConversationInboxRecord(Cursor cursor) {
        this.dbInfo.getClass();
        long j = cursor.getLong(cursor.getColumnIndex("user_local_id"));
        this.dbInfo.getClass();
        String string = cursor.getString(cursor.getColumnIndex("form_name"));
        this.dbInfo.getClass();
        String string2 = cursor.getString(cursor.getColumnIndex("form_email"));
        this.dbInfo.getClass();
        String string3 = cursor.getString(cursor.getColumnIndex("description_draft"));
        this.dbInfo.getClass();
        long j2 = cursor.getLong(cursor.getColumnIndex("description_draft_timestamp"));
        this.dbInfo.getClass();
        ImagePickerFile andGetImageAttachmentDraft = parseAndGetImageAttachmentDraft(cursor.getString(cursor.getColumnIndex("attachment_draft")));
        this.dbInfo.getClass();
        int i = cursor.getInt(cursor.getColumnIndex("description_type"));
        this.dbInfo.getClass();
        String string4 = cursor.getString(cursor.getColumnIndex("archival_text"));
        this.dbInfo.getClass();
        String string5 = cursor.getString(cursor.getColumnIndex("reply_text"));
        this.dbInfo.getClass();
        boolean z = cursor.getInt(cursor.getColumnIndex("persist_message_box")) == 1;
        this.dbInfo.getClass();
        String string6 = cursor.getString(cursor.getColumnIndex("since"));
        this.dbInfo.getClass();
        Boolean booleanColumnSafe = DatabaseUtils.parseBooleanColumnSafe(cursor, "has_older_messages");
        this.dbInfo.getClass();
        return new ConversationInboxRecord(j, string, string2, string3, j2, andGetImageAttachmentDraft, i, string4, string5, z, string6, booleanColumnSafe, (Long) DatabaseUtils.parseColumnSafe(cursor, "last_conv_redaction_time", Long.class));
    }

    private ContentValues conversationInboxRecordToContentValues(ConversationInboxRecord conversationInboxRecord) {
        ContentValues contentValues = new ContentValues();
        this.dbInfo.getClass();
        contentValues.put("user_local_id", Long.valueOf(conversationInboxRecord.userLocalId));
        this.dbInfo.getClass();
        contentValues.put("form_name", conversationInboxRecord.formName);
        this.dbInfo.getClass();
        contentValues.put("form_email", conversationInboxRecord.formEmail);
        this.dbInfo.getClass();
        contentValues.put("description_draft", conversationInboxRecord.description);
        this.dbInfo.getClass();
        contentValues.put("description_draft_timestamp", Long.valueOf(conversationInboxRecord.descriptionTimeStamp));
        this.dbInfo.getClass();
        contentValues.put("description_type", Integer.valueOf(conversationInboxRecord.descriptionType));
        this.dbInfo.getClass();
        contentValues.put("archival_text", conversationInboxRecord.archivalText);
        this.dbInfo.getClass();
        contentValues.put("reply_text", conversationInboxRecord.replyText);
        this.dbInfo.getClass();
        contentValues.put("persist_message_box", Integer.valueOf(conversationInboxRecord.persistMessageBox ? 1 : 0));
        this.dbInfo.getClass();
        contentValues.put("since", conversationInboxRecord.lastSyncTimestamp);
        if (conversationInboxRecord.hasOlderMessages != null) {
            this.dbInfo.getClass();
            contentValues.put("has_older_messages", Integer.valueOf(conversationInboxRecord.hasOlderMessages.booleanValue() ? 1 : 0));
        }
        this.dbInfo.getClass();
        contentValues.put("last_conv_redaction_time", conversationInboxRecord.lastConversationsRedactionTime);
        try {
            String imageAttachmentDraftMeta = getImageAttachmentDraftMeta(conversationInboxRecord.imageAttachmentDraft);
            this.dbInfo.getClass();
            contentValues.put("attachment_draft", imageAttachmentDraftMeta);
        } catch (JSONException e) {
            HSLogger.e(TAG, "Error in generating meta string for image attachment", e);
        }
        return contentValues;
    }

    private ContentValues readableConversationToContentValues(Conversation conversation) {
        ContentValues contentValues = new ContentValues();
        this.dbInfo.getClass();
        contentValues.put("user_local_id", Long.valueOf(conversation.userLocalId));
        this.dbInfo.getClass();
        contentValues.put("server_id", conversation.serverId);
        this.dbInfo.getClass();
        contentValues.put("pre_conv_server_id", conversation.preConversationServerId);
        this.dbInfo.getClass();
        contentValues.put("publish_id", conversation.publishId);
        this.dbInfo.getClass();
        contentValues.put("uuid", conversation.localUUID);
        this.dbInfo.getClass();
        contentValues.put("title", conversation.title);
        this.dbInfo.getClass();
        contentValues.put("message_cursor", conversation.messageCursor);
        this.dbInfo.getClass();
        contentValues.put("show_agent_name", Integer.valueOf(conversation.showAgentName ? 1 : 0));
        this.dbInfo.getClass();
        contentValues.put("start_new_conversation_action", Integer.valueOf(conversation.isStartNewConversationClicked ? 1 : 0));
        this.dbInfo.getClass();
        contentValues.put("created_at", conversation.getCreatedAt());
        this.dbInfo.getClass();
        contentValues.put("updated_at", conversation.updatedAt);
        this.dbInfo.getClass();
        contentValues.put("epoch_time_created_at", Long.valueOf(conversation.getEpochCreatedAtTime()));
        this.dbInfo.getClass();
        contentValues.put("last_user_activity_time", Long.valueOf(conversation.lastUserActivityTime));
        this.dbInfo.getClass();
        contentValues.put("issue_type", conversation.issueType);
        this.dbInfo.getClass();
        contentValues.put("full_privacy_enabled", Integer.valueOf(conversation.wasFullPrivacyEnabledAtCreation ? 1 : 0));
        this.dbInfo.getClass();
        contentValues.put(ServerProtocol.DIALOG_PARAM_STATE, Integer.valueOf(conversation.state == null ? -1 : conversation.state.getValue()));
        this.dbInfo.getClass();
        contentValues.put("is_redacted", Integer.valueOf(conversation.isRedacted ? 1 : 0));
        try {
            String conversationMeta = getConversationMeta(conversation);
            this.dbInfo.getClass();
            contentValues.put("meta", conversationMeta);
        } catch (JSONException e) {
            HSLogger.e(TAG, "Error in generating meta string for conversation", e);
        }
        return contentValues;
    }

    private String getImageAttachmentDraftMeta(ImagePickerFile imagePickerFile) throws JSONException {
        if (imagePickerFile == null) {
            return null;
        }
        JSONObject jSONObject = new JSONObject();
        jSONObject.put("image_draft_orig_name", imagePickerFile.originalFileName);
        jSONObject.put("image_draft_orig_size", imagePickerFile.originalFileSize);
        jSONObject.put("image_draft_file_path", imagePickerFile.filePath);
        jSONObject.put("image_copy_done", imagePickerFile.isFileCompressionAndCopyingDone);
        return jSONObject.toString();
    }

    private String getConversationMeta(Conversation conversation) throws JSONException {
        ConversationCSATState conversationCSATState = conversation.csatState;
        JSONObject jSONObject = new JSONObject();
        String str = conversation.csatFeedback;
        int i = conversation.csatRating;
        jSONObject.put("csat_feedback", str);
        jSONObject.put("csat_rating", i);
        jSONObject.put("csat_state", conversationCSATState.getValue());
        jSONObject.put("increment_message_count", conversation.shouldIncrementMessageCount);
        jSONObject.put("ended_delegate_sent", conversation.isConversationEndedDelegateSent);
        jSONObject.put("is_autofilled_preissue", conversation.isAutoFilledPreIssue);
        return jSONObject.toString();
    }

    private Conversation cursorToReadableConversation(Cursor cursor) {
        this.dbInfo.getClass();
        Long lValueOf = Long.valueOf(cursor.getLong(cursor.getColumnIndex("_id")));
        this.dbInfo.getClass();
        long j = cursor.getLong(cursor.getColumnIndex("user_local_id"));
        this.dbInfo.getClass();
        String string = cursor.getString(cursor.getColumnIndex("server_id"));
        this.dbInfo.getClass();
        String string2 = cursor.getString(cursor.getColumnIndex("publish_id"));
        this.dbInfo.getClass();
        String string3 = cursor.getString(cursor.getColumnIndex("uuid"));
        this.dbInfo.getClass();
        String string4 = cursor.getString(cursor.getColumnIndex("title"));
        this.dbInfo.getClass();
        boolean z = cursor.getInt(cursor.getColumnIndex("show_agent_name")) == 1;
        this.dbInfo.getClass();
        String string5 = cursor.getString(cursor.getColumnIndex("message_cursor"));
        this.dbInfo.getClass();
        boolean z2 = cursor.getInt(cursor.getColumnIndex("start_new_conversation_action")) == 1;
        this.dbInfo.getClass();
        String string6 = cursor.getString(cursor.getColumnIndex("meta"));
        this.dbInfo.getClass();
        String string7 = cursor.getString(cursor.getColumnIndex("created_at"));
        this.dbInfo.getClass();
        long j2 = cursor.getLong(cursor.getColumnIndex("epoch_time_created_at"));
        this.dbInfo.getClass();
        String string8 = cursor.getString(cursor.getColumnIndex("updated_at"));
        this.dbInfo.getClass();
        String string9 = cursor.getString(cursor.getColumnIndex("pre_conv_server_id"));
        this.dbInfo.getClass();
        long j3 = cursor.getLong(cursor.getColumnIndex("last_user_activity_time"));
        this.dbInfo.getClass();
        String string10 = cursor.getString(cursor.getColumnIndex("issue_type"));
        this.dbInfo.getClass();
        boolean booleanColumnSafe = DatabaseUtils.parseBooleanColumnSafe(cursor, "full_privacy_enabled", false);
        this.dbInfo.getClass();
        IssueState issueStateFromInt = IssueState.fromInt(cursor.getInt(cursor.getColumnIndex(ServerProtocol.DIALOG_PARAM_STATE)));
        this.dbInfo.getClass();
        boolean booleanColumnSafe2 = DatabaseUtils.parseBooleanColumnSafe(cursor, "is_redacted", false);
        Conversation conversation = new Conversation(string4, issueStateFromInt, string7, j2, string8, string2, string5, z, string10);
        conversation.serverId = string;
        conversation.preConversationServerId = string9;
        conversation.setLocalId(lValueOf.longValue());
        conversation.localUUID = string3;
        conversation.state = issueStateFromInt;
        conversation.userLocalId = j;
        conversation.isStartNewConversationClicked = z2;
        conversation.lastUserActivityTime = j3;
        conversation.wasFullPrivacyEnabledAtCreation = booleanColumnSafe;
        conversation.isRedacted = booleanColumnSafe2;
        parseAndSetMetaData(conversation, string6);
        return conversation;
    }

    private ContentValues readableMessageToContentValues(MessageDM messageDM) {
        ContentValues contentValues = new ContentValues();
        this.dbInfo.getClass();
        contentValues.put("server_id", messageDM.serverId);
        this.dbInfo.getClass();
        contentValues.put("conversation_id", messageDM.conversationLocalId);
        this.dbInfo.getClass();
        contentValues.put("body", messageDM.body);
        this.dbInfo.getClass();
        contentValues.put("author_name", messageDM.authorName);
        this.dbInfo.getClass();
        contentValues.put("created_at", messageDM.getCreatedAt());
        this.dbInfo.getClass();
        contentValues.put("epoch_time_created_at", Long.valueOf(messageDM.getEpochCreatedAtTime()));
        this.dbInfo.getClass();
        contentValues.put("type", messageDM.messageType.getValue());
        this.dbInfo.getClass();
        contentValues.put("md_state", Integer.valueOf(messageDM.deliveryState));
        this.dbInfo.getClass();
        contentValues.put("is_redacted", Integer.valueOf(messageDM.isRedacted ? 1 : 0));
        try {
            this.dbInfo.getClass();
            contentValues.put("meta", getMessageMeta(messageDM));
        } catch (JSONException e) {
            HSLogger.e(TAG, "Error in generating meta string for message", e);
        }
        return contentValues;
    }

    private void parseAndSetMetaData(Conversation conversation, String str) {
        if (str == null) {
            return;
        }
        try {
            JSONObject jSONObject = new JSONObject(str);
            int iOptInt = jSONObject.optInt("csat_rating", 0);
            int iOptInt2 = jSONObject.optInt("csat_state", ConversationCSATState.NONE.getValue());
            String strOptString = jSONObject.optString("csat_feedback", null);
            conversation.csatRating = iOptInt;
            conversation.csatState = ConversationCSATState.fromInt(iOptInt2);
            conversation.csatFeedback = strOptString;
            conversation.shouldIncrementMessageCount = jSONObject.optBoolean("increment_message_count", false);
            conversation.isConversationEndedDelegateSent = jSONObject.optBoolean("ended_delegate_sent", false);
            conversation.isAutoFilledPreIssue = jSONObject.optBoolean("is_autofilled_preissue", false);
        } catch (JSONException e) {
            HSLogger.e(TAG, "Error in parseAndSetMetaData", e);
        }
    }

    private ImagePickerFile parseAndGetImageAttachmentDraft(String str) {
        ImagePickerFile imagePickerFile;
        if (str == null) {
            return null;
        }
        try {
            JSONObject jSONObject = new JSONObject(str);
            String strOptString = jSONObject.optString("image_draft_orig_name", null);
            Long lValueOf = Long.valueOf(jSONObject.optLong("image_draft_orig_size", -1L));
            String strOptString2 = jSONObject.optString("image_draft_file_path", null);
            boolean zOptBoolean = jSONObject.optBoolean("image_copy_done", false);
            if (lValueOf.longValue() == -1) {
                lValueOf = null;
            }
            imagePickerFile = new ImagePickerFile(strOptString2, strOptString, lValueOf);
            try {
                imagePickerFile.isFileCompressionAndCopyingDone = zOptBoolean;
            } catch (JSONException e) {
                e = e;
                HSLogger.e(TAG, "Error in parseAndGetImageAttachmentDraft", e);
            }
        } catch (JSONException e2) {
            e = e2;
            imagePickerFile = null;
        }
        return imagePickerFile;
    }

    @Nullable
    private MessageDM cursorToMessageDM(Cursor cursor) {
        MessageDM messageDM;
        MessageDM adminMessageDM;
        ConversationDB conversationDB;
        MessageDM messageDM2;
        ConversationDB conversationDB2 = this;
        conversationDB2.dbInfo.getClass();
        long j = cursor.getLong(cursor.getColumnIndex("_id"));
        conversationDB2.dbInfo.getClass();
        long j2 = cursor.getLong(cursor.getColumnIndex("conversation_id"));
        conversationDB2.dbInfo.getClass();
        String string = cursor.getString(cursor.getColumnIndex("server_id"));
        conversationDB2.dbInfo.getClass();
        String string2 = cursor.getString(cursor.getColumnIndex("body"));
        conversationDB2.dbInfo.getClass();
        String string3 = cursor.getString(cursor.getColumnIndex("author_name"));
        conversationDB2.dbInfo.getClass();
        String string4 = cursor.getString(cursor.getColumnIndex("meta"));
        conversationDB2.dbInfo.getClass();
        String string5 = cursor.getString(cursor.getColumnIndex("type"));
        conversationDB2.dbInfo.getClass();
        String string6 = cursor.getString(cursor.getColumnIndex("created_at"));
        long jConvertToEpochTime = HSDateFormatSpec.convertToEpochTime(string6);
        conversationDB2.dbInfo.getClass();
        int i = cursor.getInt(cursor.getColumnIndex("md_state"));
        conversationDB2.dbInfo.getClass();
        int i2 = i;
        boolean booleanColumnSafe = DatabaseUtils.parseBooleanColumnSafe(cursor, "is_redacted", false);
        MessageType messageTypeFromValue = MessageType.fromValue(string5);
        JSONObject jSONObjectJsonify = conversationDB2.jsonify(string4);
        switch (messageTypeFromValue) {
            case USER_TEXT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                UserMessageDM userMessageDM = new UserMessageDM(string2, string6, jConvertToEpochTime, string3);
                userMessageDM.serverId = string;
                conversationDB = conversationDB2;
                adminMessageDM = userMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case USER_RESP_FOR_TEXT_INPUT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                UserResponseMessageForTextInputDM userResponseMessageForTextInputDM = new UserResponseMessageForTextInputDM(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseInputKeyboardFromMeta(jSONObjectJsonify), conversationDB2.parseBotInfoFromMeta(jSONObjectJsonify), conversationDB2.parseIsResponseSkippedFromMeta(jSONObjectJsonify), conversationDB2.parseReferredMessageIdFromMeta(jSONObjectJsonify), conversationDB2.parseIsMessageEmptyFromMeta(jSONObjectJsonify));
                userResponseMessageForTextInputDM.serverId = string;
                userResponseMessageForTextInputDM.dateInMillis = conversationDB2.parseDateTimeFromMeta(jSONObjectJsonify);
                userResponseMessageForTextInputDM.timeZoneId = conversationDB2.parseTimeZoneIdFromMeta(jSONObjectJsonify);
                conversationDB = conversationDB2;
                adminMessageDM = userResponseMessageForTextInputDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case USER_RESP_FOR_OPTION_INPUT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                UserResponseMessageForOptionInput userResponseMessageForOptionInput = new UserResponseMessageForOptionInput(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseBotInfoFromMeta(jSONObjectJsonify), conversationDB2.parseIsResponseSkippedFromMeta(jSONObjectJsonify), conversationDB2.parseSelectedOptionDataFromMeta(jSONObjectJsonify), conversationDB2.parseReferredMessageIdFromMeta(jSONObjectJsonify), conversationDB2.parseReferredMessageTypeFromMeta(jSONObjectJsonify));
                userResponseMessageForOptionInput.serverId = string;
                conversationDB = conversationDB2;
                adminMessageDM = userResponseMessageForOptionInput;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case ADMIN_TEXT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                conversationDB = conversationDB2;
                adminMessageDM = new AdminMessageDM(string, string2, string6, jConvertToEpochTime, string3);
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case ADMIN_TEXT_WITH_TEXT_INPUT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                AdminMessageWithTextInputDM adminMessageWithTextInputDM = new AdminMessageWithTextInputDM(string, string2, string6, jConvertToEpochTime, string3, conversationDB2.parseBotInfoFromMeta(jSONObjectJsonify), conversationDB2.parseInputPlaceholderFromMeta(jSONObjectJsonify), conversationDB2.parseInputRequiredFromMeta(jSONObjectJsonify), conversationDB2.parseInputLabelFromMeta(jSONObjectJsonify), conversationDB2.parseInputSkipLabelFromMeta(jSONObjectJsonify), conversationDB2.parseInputKeyboardFromMeta(jSONObjectJsonify), conversationDB2.parseIsMessageEmptyFromMeta(jSONObjectJsonify));
                conversationDB = conversationDB2;
                adminMessageDM = adminMessageWithTextInputDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case ADMIN_TEXT_WITH_OPTION_INPUT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                List<OptionInput.Option> inputOptionsFromMeta = conversationDB2.parseInputOptionsFromMeta(jSONObjectJsonify);
                AdminMessageWithOptionInputDM adminMessageWithOptionInputDM = new AdminMessageWithOptionInputDM(string, string2, string6, jConvertToEpochTime, string3, conversationDB2.parseBotInfoFromMeta(jSONObjectJsonify), conversationDB2.parseInputRequiredFromMeta(jSONObjectJsonify), conversationDB2.parseInputLabelFromMeta(jSONObjectJsonify), conversationDB2.parseInputSkipLabelFromMeta(jSONObjectJsonify), inputOptionsFromMeta, conversationDB2.parseInputOptionTypeFromMeta(jSONObjectJsonify, inputOptionsFromMeta.size()));
                conversationDB = conversationDB2;
                adminMessageDM = adminMessageWithOptionInputDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case FAQ_LIST:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                FAQListMessageDM fAQListMessageDM = new FAQListMessageDM(string, string2, string6, jConvertToEpochTime, string3, conversationDB2.parseFAQListFromMeta(jSONObjectJsonify), conversationDB2.parseIsSuggestionsReadEventSent(jSONObjectJsonify), conversationDB2.parseSuggestionReadFAQPublishId(jSONObjectJsonify));
                conversationDB = conversationDB2;
                adminMessageDM = fAQListMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case FAQ_LIST_WITH_OPTION_INPUT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                FAQListMessageWithOptionInputDM fAQListMessageWithOptionInputDM = new FAQListMessageWithOptionInputDM(string, string2, string6, jConvertToEpochTime, string3, conversationDB2.parseFAQListFromMeta(jSONObjectJsonify), conversationDB2.parseBotInfoFromMeta(jSONObjectJsonify), conversationDB2.parseInputRequiredFromMeta(jSONObjectJsonify), conversationDB2.parseInputLabelFromMeta(jSONObjectJsonify), conversationDB2.parseInputSkipLabelFromMeta(jSONObjectJsonify), conversationDB2.parseInputOptionsFromMeta(jSONObjectJsonify), conversationDB2.parseIsSuggestionsReadEventSent(jSONObjectJsonify), conversationDB2.parseSuggestionReadFAQPublishId(jSONObjectJsonify));
                conversationDB = conversationDB2;
                adminMessageDM = fAQListMessageWithOptionInputDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case ACCEPTED_APP_REVIEW:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                AcceptedAppReviewMessageDM acceptedAppReviewMessageDM = new AcceptedAppReviewMessageDM(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseReferredMessageIdFromMeta(jSONObjectJsonify), conversationDB2.parseAndGetMessageSyncState(string, jSONObjectJsonify));
                acceptedAppReviewMessageDM.serverId = string;
                conversationDB = conversationDB2;
                adminMessageDM = acceptedAppReviewMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case REQUESTED_APP_REVIEW:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                RequestAppReviewMessageDM requestAppReviewMessageDM = new RequestAppReviewMessageDM(string, string2, string6, jConvertToEpochTime, string3, conversationDB2.parseIsAnsweredFromMeta(jSONObjectJsonify));
                conversationDB = conversationDB2;
                adminMessageDM = requestAppReviewMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case FOLLOWUP_ACCEPTED:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                FollowupAcceptedMessageDM followupAcceptedMessageDM = new FollowupAcceptedMessageDM(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseReferredMessageIdFromMeta(jSONObjectJsonify), conversationDB2.parseAndGetMessageSyncState(string, jSONObjectJsonify));
                followupAcceptedMessageDM.serverId = string;
                conversationDB = conversationDB2;
                adminMessageDM = followupAcceptedMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case FOLLOWUP_REJECTED:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                FollowupRejectedMessageDM followupRejectedMessageDM = new FollowupRejectedMessageDM(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseReferredMessageIdFromMeta(jSONObjectJsonify), conversationDB2.parseAndGetMessageSyncState(string, jSONObjectJsonify));
                followupRejectedMessageDM.serverId = string;
                conversationDB2.parseAndSetFollowUpRejectedDataFromMeta(followupRejectedMessageDM, jSONObjectJsonify);
                conversationDB = conversationDB2;
                adminMessageDM = followupRejectedMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case CONFIRMATION_ACCEPTED:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                ConfirmationAcceptedMessageDM confirmationAcceptedMessageDM = new ConfirmationAcceptedMessageDM(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseAndGetMessageSyncState(string, jSONObjectJsonify));
                confirmationAcceptedMessageDM.serverId = string;
                conversationDB = conversationDB2;
                adminMessageDM = confirmationAcceptedMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case CONFIRMATION_REJECTED:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                ConfirmationRejectedMessageDM confirmationRejectedMessageDM = new ConfirmationRejectedMessageDM(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseAndGetMessageSyncState(string, jSONObjectJsonify));
                confirmationRejectedMessageDM.serverId = string;
                conversationDB = conversationDB2;
                adminMessageDM = confirmationRejectedMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case SCREENSHOT:
                ImageAttachmentInfo imageAttachmentInfoFromMeta = conversationDB2.parseImageAttachmentInfoFromMeta(jSONObjectJsonify);
                ScreenshotMessageDM screenshotMessageDM = new ScreenshotMessageDM(string2, string6, jConvertToEpochTime, string3, imageAttachmentInfoFromMeta.contentType, imageAttachmentInfoFromMeta.thumbnailUrl, imageAttachmentInfoFromMeta.fileName, imageAttachmentInfoFromMeta.url, imageAttachmentInfoFromMeta.size, imageAttachmentInfoFromMeta.isSecure);
                screenshotMessageDM.filePath = imageAttachmentInfoFromMeta.filePath;
                screenshotMessageDM.serverId = string;
                screenshotMessageDM.setRefersMessageId(conversationDB2.parseReferredMessageIdFromMeta(jSONObjectJsonify));
                messageDM = screenshotMessageDM;
                adminMessageDM = messageDM;
                conversationDB = conversationDB2;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case REQUESTED_SCREENSHOT:
                booleanColumnSafe = booleanColumnSafe;
                j = j;
                j2 = j2;
                i2 = i2;
                RequestScreenshotMessageDM requestScreenshotMessageDM = new RequestScreenshotMessageDM(string, string2, string6, jConvertToEpochTime, string3, conversationDB2.parseIsAnsweredFromMeta(jSONObjectJsonify));
                conversationDB = conversationDB2;
                adminMessageDM = requestScreenshotMessageDM;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case ADMIN_ATTACHMENT:
                AttachmentInfo attachmentInfoFromMeta = conversationDB2.parseAttachmentInfoFromMeta(jSONObjectJsonify);
                AdminAttachmentMessageDM adminAttachmentMessageDM = new AdminAttachmentMessageDM(string, string2, string6, jConvertToEpochTime, string3, attachmentInfoFromMeta.size, attachmentInfoFromMeta.contentType, attachmentInfoFromMeta.url, attachmentInfoFromMeta.fileName, attachmentInfoFromMeta.isSecure);
                adminAttachmentMessageDM.filePath = attachmentInfoFromMeta.filePath;
                adminAttachmentMessageDM.updateState();
                messageDM = adminAttachmentMessageDM;
                adminMessageDM = messageDM;
                conversationDB = conversationDB2;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case ADMIN_IMAGE_ATTACHMENT:
                booleanColumnSafe = booleanColumnSafe;
                i2 = i2;
                ImageAttachmentInfo imageAttachmentInfoFromMeta2 = conversationDB2.parseImageAttachmentInfoFromMeta(jSONObjectJsonify);
                j = j;
                j2 = j2;
                AdminImageAttachmentMessageDM adminImageAttachmentMessageDM = new AdminImageAttachmentMessageDM(string, string2, string6, jConvertToEpochTime, string3, imageAttachmentInfoFromMeta2.url, imageAttachmentInfoFromMeta2.fileName, imageAttachmentInfoFromMeta2.thumbnailUrl, imageAttachmentInfoFromMeta2.contentType, imageAttachmentInfoFromMeta2.isSecure, imageAttachmentInfoFromMeta2.size);
                adminImageAttachmentMessageDM.filePath = imageAttachmentInfoFromMeta2.filePath;
                adminImageAttachmentMessageDM.thumbnailFilePath = imageAttachmentInfoFromMeta2.thumbnailFilePath;
                adminImageAttachmentMessageDM.updateState();
                adminMessageDM = adminImageAttachmentMessageDM;
                conversationDB = this;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case REQUEST_FOR_REOPEN:
                i2 = i2;
                RequestForReopenMessageDM requestForReopenMessageDM = new RequestForReopenMessageDM(string, string2, string6, jConvertToEpochTime, string3);
                requestForReopenMessageDM.setAnswered(conversationDB2.parseIsAnsweredFromMeta(jSONObjectJsonify));
                messageDM2 = requestForReopenMessageDM;
                j = j;
                j2 = j2;
                conversationDB = conversationDB2;
                adminMessageDM = messageDM2;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case ADMIN_BOT_CONTROL:
                String botActionTypeFromMeta = conversationDB2.parseBotActionTypeFromMeta(jSONObjectJsonify);
                String botInfoFromMeta = conversationDB2.parseBotInfoFromMeta(jSONObjectJsonify);
                Boolean hasNextBotFromMeta = conversationDB2.parseHasNextBotFromMeta(jSONObjectJsonify);
                i2 = i2;
                AdminBotControlMessageDM adminBotControlMessageDM = adminBotControlMessageDM;
                AdminBotControlMessageDM adminBotControlMessageDM2 = new AdminBotControlMessageDM(string, string2, string6, jConvertToEpochTime, string3, botActionTypeFromMeta, botInfoFromMeta);
                adminBotControlMessageDM.hasNextBot = hasNextBotFromMeta.booleanValue();
                messageDM2 = adminBotControlMessageDM;
                j = j;
                j2 = j2;
                conversationDB = conversationDB2;
                adminMessageDM = messageDM2;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            case USER_BOT_CONTROL:
                booleanColumnSafe = booleanColumnSafe;
                UserBotControlMessageDM userBotControlMessageDM = new UserBotControlMessageDM(string2, string6, jConvertToEpochTime, string3, conversationDB2.parseBotActionTypeFromMeta(jSONObjectJsonify), conversationDB2.parseBotEndedReasonFromMeta(jSONObjectJsonify), conversationDB2.parseBotInfoFromMeta(jSONObjectJsonify), conversationDB2.parseReferredMessageIdFromMeta(jSONObjectJsonify), conversationDB2.parseAndGetMessageSyncState(string, jSONObjectJsonify));
                userBotControlMessageDM.serverId = string;
                i2 = i2;
                j = j;
                j2 = j2;
                adminMessageDM = userBotControlMessageDM;
                conversationDB = conversationDB2;
                adminMessageDM.conversationLocalId = Long.valueOf(j2);
                adminMessageDM.localId = Long.valueOf(j);
                adminMessageDM.deliveryState = i2;
                adminMessageDM.isRedacted = booleanColumnSafe;
                conversationDB.parseAndSetMessageSeenData(adminMessageDM, jSONObjectJsonify);
                return adminMessageDM;
            default:
                return null;
        }
    }

    private OptionInput.Type parseInputOptionTypeFromMeta(JSONObject jSONObject, int i) {
        return OptionInput.Type.getType(getStringFromJson(jSONObject, "option_type", ""), i);
    }

    private boolean parseIsMessageEmptyFromMeta(JSONObject jSONObject) {
        return getBooleanFromJson(jSONObject, "is_message_empty", false);
    }

    private String parseBotActionTypeFromMeta(JSONObject jSONObject) {
        return jSONObject.optString("bot_action_type", "");
    }

    private String parseBotEndedReasonFromMeta(JSONObject jSONObject) {
        return jSONObject.optString("bot_ended_reason", "");
    }

    private String parseSuggestionReadFAQPublishId(JSONObject jSONObject) {
        return getStringFromJson(jSONObject, "suggestion_read_faq_publish_id", "");
    }

    private boolean parseIsSuggestionsReadEventSent(JSONObject jSONObject) {
        return getBooleanFromJson(jSONObject, "is_suggestion_read_event_sent", false);
    }

    private List<FAQListMessageDM.FAQ> parseFAQListFromMeta(@NonNull JSONObject jSONObject) {
        ArrayList arrayList = new ArrayList();
        try {
            JSONArray jSONArray = jSONObject.getJSONArray(Tables.FAQS);
            for (int i = 0; i < jSONArray.length(); i++) {
                JSONObject jSONObject2 = jSONArray.getJSONObject(i);
                arrayList.add(new FAQListMessageDM.FAQ(jSONObject2.getString("faq_title"), jSONObject2.getString("faq_publish_id"), jSONObject2.getString("faq_language")));
            }
            return arrayList;
        } catch (JSONException unused) {
            return arrayList;
        }
    }

    private List<OptionInput.Option> parseInputOptionsFromMeta(@NonNull JSONObject jSONObject) {
        ArrayList arrayList = new ArrayList();
        try {
            JSONArray jSONArray = jSONObject.getJSONArray("input_options");
            for (int i = 0; i < jSONArray.length(); i++) {
                JSONObject jSONObject2 = jSONArray.getJSONObject(i);
                arrayList.add(new OptionInput.Option(jSONObject2.getString("option_title"), jSONObject2.getString("option_data")));
            }
            return arrayList;
        } catch (JSONException unused) {
            return arrayList;
        }
    }

    private int getIntFromJson(@NonNull JSONObject jSONObject, String str, int i) {
        return jSONObject.optInt(str, i);
    }

    private String getStringFromJson(@NonNull JSONObject jSONObject, String str, String str2) {
        return jSONObject.optString(str, str2);
    }

    private boolean getBooleanFromJson(@NonNull JSONObject jSONObject, String str, boolean z) {
        return jSONObject.optBoolean(str, z);
    }

    private MessageType parseReferredMessageTypeFromMeta(JSONObject jSONObject) {
        return MessageType.fromValue(getStringFromJson(jSONObject, "referred_message_type", ""));
    }

    private String parseSelectedOptionDataFromMeta(JSONObject jSONObject) {
        return getStringFromJson(jSONObject, "selected_option_data", "{}");
    }

    private boolean parseIsResponseSkippedFromMeta(JSONObject jSONObject) {
        return getBooleanFromJson(jSONObject, "is_response_skipped", false);
    }

    private int parseInputKeyboardFromMeta(JSONObject jSONObject) {
        return getIntFromJson(jSONObject, "input_keyboard", 1);
    }

    private String parseInputSkipLabelFromMeta(JSONObject jSONObject) {
        return getStringFromJson(jSONObject, "input_skip_label", "");
    }

    private String parseInputLabelFromMeta(JSONObject jSONObject) {
        return getStringFromJson(jSONObject, "input_label", "");
    }

    private boolean parseInputRequiredFromMeta(JSONObject jSONObject) {
        return getBooleanFromJson(jSONObject, "input_required", false);
    }

    private String parseInputPlaceholderFromMeta(JSONObject jSONObject) {
        return getStringFromJson(jSONObject, "input_placeholder", "");
    }

    private String parseBotInfoFromMeta(@NonNull JSONObject jSONObject) {
        return jSONObject.optString("chatbot_info", "{}");
    }

    private long parseDateTimeFromMeta(@NonNull JSONObject jSONObject) {
        return jSONObject.optLong("dt", 0L);
    }

    private String parseTimeZoneIdFromMeta(@NonNull JSONObject jSONObject) {
        return jSONObject.optString("timezone_id");
    }

    private Boolean parseHasNextBotFromMeta(@NonNull JSONObject jSONObject) {
        return Boolean.valueOf(jSONObject.optBoolean("has_next_bot", false));
    }

    private int parseAndGetMessageSyncState(String str, @NonNull JSONObject jSONObject) {
        if (StringUtils.isEmpty(str)) {
            return jSONObject.optInt("message_sync_status", 1);
        }
        return 2;
    }

    private void parseAndSetMessageSeenData(MessageDM messageDM, @NonNull JSONObject jSONObject) {
        String strOptString = jSONObject.optString("read_at", "");
        String strOptString2 = jSONObject.optString("seen_cursor", null);
        boolean zOptBoolean = jSONObject.optBoolean("seen_sync_status", false);
        messageDM.seenAtMessageCursor = strOptString2;
        messageDM.isMessageSeenSynced = zOptBoolean;
        messageDM.readAt = strOptString;
    }

    private JSONObject jsonify(String str) {
        JSONObject jSONObject = new JSONObject();
        if (StringUtils.isEmpty(str)) {
            return jSONObject;
        }
        try {
            return new JSONObject(str);
        } catch (JSONException e) {
            HSLogger.e(TAG, "Exception in jsonify", e);
            return jSONObject;
        }
    }

    private String parseReferredMessageIdFromMeta(@NonNull JSONObject jSONObject) {
        return jSONObject.optString("referredMessageId", null);
    }

    private boolean parseIsAnsweredFromMeta(@NonNull JSONObject jSONObject) {
        return jSONObject.optBoolean("is_answered", false);
    }

    private AttachmentInfo parseAttachmentInfoFromMeta(@NonNull JSONObject jSONObject) {
        return new AttachmentInfo(jSONObject);
    }

    private ImageAttachmentInfo parseImageAttachmentInfoFromMeta(@NonNull JSONObject jSONObject) {
        return new ImageAttachmentInfo(jSONObject);
    }

    private void parseAndSetFollowUpRejectedDataFromMeta(FollowupRejectedMessageDM followupRejectedMessageDM, @NonNull JSONObject jSONObject) {
        int iOptInt = jSONObject.optInt("rejected_reason");
        String strOptString = jSONObject.optString("rejected_conv_id", null);
        followupRejectedMessageDM.reason = iOptInt;
        followupRejectedMessageDM.openConversationId = strOptString;
    }

    private String getMessageMeta(MessageDM messageDM) throws JSONException {
        JSONObject jSONObject;
        switch (messageDM.messageType) {
            case USER_RESP_FOR_TEXT_INPUT:
                jSONObject = new JSONObject();
                UserResponseMessageForTextInputDM userResponseMessageForTextInputDM = (UserResponseMessageForTextInputDM) messageDM;
                buildMetaForBotInfo(jSONObject, userResponseMessageForTextInputDM.botInfo);
                buildMetaForInputKeyboard(jSONObject, userResponseMessageForTextInputDM.keyboard);
                buildMetaForIsResponseSkipped(jSONObject, userResponseMessageForTextInputDM.skipped);
                buildMetaForReferredMessageId(jSONObject, userResponseMessageForTextInputDM.getReferredMessageId());
                buildMetaForIsMessageEmpty(jSONObject, userResponseMessageForTextInputDM.isMessageEmpty);
                buildMetaForDateTime(jSONObject, userResponseMessageForTextInputDM);
                break;
            case USER_RESP_FOR_OPTION_INPUT:
                jSONObject = new JSONObject();
                UserResponseMessageForOptionInput userResponseMessageForOptionInput = (UserResponseMessageForOptionInput) messageDM;
                buildMetaForBotInfo(jSONObject, userResponseMessageForOptionInput.botInfo);
                buildMetaForIsResponseSkipped(jSONObject, userResponseMessageForOptionInput.skipped);
                buildMetaForReferredMessageId(jSONObject, userResponseMessageForOptionInput.getReferredMessageId());
                buildMetaForReferredMessageType(jSONObject, userResponseMessageForOptionInput.referredMessageType);
                buildMetaForSelectedOptionData(jSONObject, userResponseMessageForOptionInput.optionData);
                break;
            case ADMIN_TEXT:
                jSONObject = new JSONObject();
                buildMetaForMessageSeenData(jSONObject, messageDM);
                break;
            case ADMIN_TEXT_WITH_TEXT_INPUT:
                jSONObject = new JSONObject();
                AdminMessageWithTextInputDM adminMessageWithTextInputDM = (AdminMessageWithTextInputDM) messageDM;
                buildMetaForMessageSeenData(jSONObject, messageDM);
                buildMetaForInput(jSONObject, adminMessageWithTextInputDM.input);
                buildMetaForIsMessageEmpty(jSONObject, adminMessageWithTextInputDM.isMessageEmpty);
                break;
            case ADMIN_TEXT_WITH_OPTION_INPUT:
                jSONObject = new JSONObject();
                buildMetaForMessageSeenData(jSONObject, messageDM);
                buildMetaForInput(jSONObject, ((AdminMessageWithOptionInputDM) messageDM).input);
                break;
            case FAQ_LIST:
                jSONObject = new JSONObject();
                buildMetaForMessageSeenData(jSONObject, messageDM);
                FAQListMessageDM fAQListMessageDM = (FAQListMessageDM) messageDM;
                buildMetaForFAQList(jSONObject, fAQListMessageDM);
                buildMetaForIsSuggestionsReadEvent(jSONObject, fAQListMessageDM);
                break;
            case FAQ_LIST_WITH_OPTION_INPUT:
                jSONObject = new JSONObject();
                buildMetaForMessageSeenData(jSONObject, messageDM);
                buildMetaForFAQList(jSONObject, (FAQListMessageDM) messageDM);
                FAQListMessageWithOptionInputDM fAQListMessageWithOptionInputDM = (FAQListMessageWithOptionInputDM) messageDM;
                buildMetaForInput(jSONObject, fAQListMessageWithOptionInputDM.input);
                buildMetaForIsSuggestionsReadEvent(jSONObject, fAQListMessageWithOptionInputDM);
                break;
            case ACCEPTED_APP_REVIEW:
                jSONObject = new JSONObject();
                AcceptedAppReviewMessageDM acceptedAppReviewMessageDM = (AcceptedAppReviewMessageDM) messageDM;
                buildMetaForReferredMessageId(jSONObject, acceptedAppReviewMessageDM.referredMessageId);
                buildMetaForAutoRetriableMessage(jSONObject, acceptedAppReviewMessageDM);
                break;
            case REQUESTED_APP_REVIEW:
                jSONObject = new JSONObject();
                buildMetaForIsAnswered(jSONObject, ((RequestAppReviewMessageDM) messageDM).isAnswered);
                buildMetaForMessageSeenData(jSONObject, messageDM);
                break;
            case FOLLOWUP_ACCEPTED:
                jSONObject = new JSONObject();
                FollowupAcceptedMessageDM followupAcceptedMessageDM = (FollowupAcceptedMessageDM) messageDM;
                buildMetaForReferredMessageId(jSONObject, followupAcceptedMessageDM.referredMessageId);
                buildMetaForAutoRetriableMessage(jSONObject, followupAcceptedMessageDM);
                break;
            case FOLLOWUP_REJECTED:
                jSONObject = new JSONObject();
                FollowupRejectedMessageDM followupRejectedMessageDM = (FollowupRejectedMessageDM) messageDM;
                buildMetaForFollowUpRejected(jSONObject, followupRejectedMessageDM);
                buildMetaForAutoRetriableMessage(jSONObject, followupRejectedMessageDM);
                break;
            case CONFIRMATION_ACCEPTED:
                jSONObject = new JSONObject();
                buildMetaForAutoRetriableMessage(jSONObject, (ConfirmationAcceptedMessageDM) messageDM);
                break;
            case CONFIRMATION_REJECTED:
                jSONObject = new JSONObject();
                buildMetaForAutoRetriableMessage(jSONObject, (ConfirmationRejectedMessageDM) messageDM);
                break;
            case SCREENSHOT:
                jSONObject = new JSONObject();
                buildMetaForScreenshotAttachmentMessage(jSONObject, (ScreenshotMessageDM) messageDM);
                break;
            case REQUESTED_SCREENSHOT:
                jSONObject = new JSONObject();
                buildMetaForIsAnswered(jSONObject, ((RequestScreenshotMessageDM) messageDM).isAnswered);
                buildMetaForMessageSeenData(jSONObject, messageDM);
                break;
            case ADMIN_ATTACHMENT:
                jSONObject = new JSONObject();
                buildJsonObjectForAttachmentMessage(jSONObject, (AttachmentMessageDM) messageDM);
                buildMetaForMessageSeenData(jSONObject, messageDM);
                break;
            case ADMIN_IMAGE_ATTACHMENT:
                jSONObject = new JSONObject();
                buildMetaForImageAttachmentMessage(jSONObject, (ImageAttachmentMessageDM) messageDM);
                buildMetaForMessageSeenData(jSONObject, messageDM);
                break;
            case REQUEST_FOR_REOPEN:
                jSONObject = new JSONObject();
                buildMetaForIsAnswered(jSONObject, ((RequestForReopenMessageDM) messageDM).isAnswered());
                buildMetaForMessageSeenData(jSONObject, messageDM);
                break;
            case ADMIN_BOT_CONTROL:
                jSONObject = new JSONObject();
                buildMetaForAdminBotControlMessage(jSONObject, (AdminBotControlMessageDM) messageDM);
                break;
            case USER_BOT_CONTROL:
                jSONObject = new JSONObject();
                UserBotControlMessageDM userBotControlMessageDM = (UserBotControlMessageDM) messageDM;
                buildMetaForUserBotControlMessage(jSONObject, userBotControlMessageDM);
                buildMetaForAutoRetriableMessage(jSONObject, userBotControlMessageDM);
                break;
            default:
                jSONObject = null;
                break;
        }
        if (jSONObject == null) {
            return null;
        }
        return jSONObject.toString();
    }

    private void buildMetaForIsSuggestionsReadEvent(JSONObject jSONObject, FAQListMessageDM fAQListMessageDM) throws JSONException {
        jSONObject.put("is_suggestion_read_event_sent", fAQListMessageDM.isSuggestionsReadEventSent);
        jSONObject.put("suggestion_read_faq_publish_id", fAQListMessageDM.suggestionsReadFAQPublishId);
    }

    private void buildMetaForIsMessageEmpty(JSONObject jSONObject, boolean z) throws JSONException {
        jSONObject.put("is_message_empty", z);
    }

    private void buildMetaForAdminBotControlMessage(JSONObject jSONObject, AdminBotControlMessageDM adminBotControlMessageDM) throws JSONException {
        jSONObject.put("bot_action_type", adminBotControlMessageDM.actionType);
        jSONObject.put("has_next_bot", adminBotControlMessageDM.hasNextBot);
    }

    private void buildMetaForUserBotControlMessage(JSONObject jSONObject, UserBotControlMessageDM userBotControlMessageDM) throws JSONException {
        jSONObject.put("bot_action_type", userBotControlMessageDM.actionType);
        jSONObject.put("chatbot_info", userBotControlMessageDM.botInfo);
        jSONObject.put("bot_ended_reason", userBotControlMessageDM.reason);
        jSONObject.put("referredMessageId", userBotControlMessageDM.refersMessageId);
    }

    private void buildMetaForFAQList(JSONObject jSONObject, FAQListMessageDM fAQListMessageDM) throws JSONException {
        if (fAQListMessageDM.faqs != null) {
            JSONArray jSONArray = new JSONArray();
            for (FAQListMessageDM.FAQ faq : fAQListMessageDM.faqs) {
                JSONObject jSONObject2 = new JSONObject();
                jSONObject2.put("faq_title", faq.title);
                jSONObject2.put("faq_publish_id", faq.publishId);
                jSONObject2.put("faq_language", faq.language);
                jSONArray.put(jSONObject2);
            }
            jSONObject.put(Tables.FAQS, jSONArray);
        }
    }

    private void buildMetaForReferredMessageType(JSONObject jSONObject, MessageType messageType) throws JSONException {
        jSONObject.put("referred_message_type", messageType.getValue());
    }

    private void buildMetaForSelectedOptionData(JSONObject jSONObject, String str) throws JSONException {
        jSONObject.put("selected_option_data", str);
    }

    private void buildMetaForIsResponseSkipped(JSONObject jSONObject, boolean z) throws JSONException {
        jSONObject.put("is_response_skipped", z);
    }

    private void buildMetaForInputKeyboard(JSONObject jSONObject, int i) throws JSONException {
        jSONObject.put("input_keyboard", i);
    }

    private void buildMetaForDateTime(JSONObject jSONObject, UserResponseMessageForTextInputDM userResponseMessageForTextInputDM) throws JSONException {
        if (userResponseMessageForTextInputDM.keyboard == 4) {
            jSONObject.put("dt", userResponseMessageForTextInputDM.dateInMillis);
            jSONObject.put("timezone_id", userResponseMessageForTextInputDM.timeZoneId);
        }
    }

    private void buildMetaForBotInfo(JSONObject jSONObject, String str) throws JSONException {
        jSONObject.put("chatbot_info", str);
    }

    private void buildMetaForInput(JSONObject jSONObject, TextInput textInput) throws JSONException {
        buildMetaForBotInfo(jSONObject, textInput.botInfo);
        jSONObject.put("input_required", textInput.required);
        jSONObject.put("input_skip_label", textInput.skipLabel);
        jSONObject.put("input_label", textInput.inputLabel);
        jSONObject.put("input_placeholder", textInput.placeholder);
        buildMetaForInputKeyboard(jSONObject, textInput.keyboard);
    }

    private void buildMetaForInput(JSONObject jSONObject, OptionInput optionInput) throws JSONException {
        buildMetaForBotInfo(jSONObject, optionInput.botInfo);
        jSONObject.put("input_required", optionInput.required);
        jSONObject.put("input_label", optionInput.inputLabel);
        jSONObject.put("input_skip_label", optionInput.skipLabel);
        if (optionInput.options != null) {
            JSONArray jSONArray = new JSONArray();
            for (OptionInput.Option option : optionInput.options) {
                JSONObject jSONObject2 = new JSONObject();
                jSONObject2.put("option_title", option.title);
                jSONObject2.put("option_data", option.jsonData);
                jSONArray.put(jSONObject2);
            }
            jSONObject.put("input_options", jSONArray);
        }
        jSONObject.put("option_type", optionInput.type.toString());
    }

    private void buildMetaForMessageSeenData(JSONObject jSONObject, MessageDM messageDM) throws JSONException {
        jSONObject.put("seen_cursor", messageDM.seenAtMessageCursor);
        jSONObject.put("seen_sync_status", messageDM.isMessageSeenSynced);
        jSONObject.put("read_at", messageDM.readAt);
    }

    private void buildMetaForReferredMessageId(JSONObject jSONObject, String str) throws JSONException {
        jSONObject.put("referredMessageId", str);
    }

    private void buildMetaForFollowUpRejected(JSONObject jSONObject, FollowupRejectedMessageDM followupRejectedMessageDM) throws JSONException {
        jSONObject.put("referredMessageId", followupRejectedMessageDM.referredMessageId);
        jSONObject.put("rejected_reason", followupRejectedMessageDM.reason);
        jSONObject.put("rejected_conv_id", followupRejectedMessageDM.openConversationId);
    }

    private void buildMetaForIsAnswered(JSONObject jSONObject, boolean z) throws JSONException {
        jSONObject.put("is_answered", z);
    }

    private void buildJsonObjectForAttachmentMessage(JSONObject jSONObject, AttachmentMessageDM attachmentMessageDM) throws JSONException {
        jSONObject.put("content_type", attachmentMessageDM.contentType);
        jSONObject.put("file_name", attachmentMessageDM.fileName);
        jSONObject.put("filePath", attachmentMessageDM.filePath);
        jSONObject.put("url", attachmentMessageDM.attachmentUrl);
        jSONObject.put("size", attachmentMessageDM.size);
        jSONObject.put("is_secure", attachmentMessageDM.isSecureAttachment);
    }

    private void buildMetaForScreenshotAttachmentMessage(JSONObject jSONObject, ScreenshotMessageDM screenshotMessageDM) throws JSONException {
        buildJsonObjectForAttachmentMessage(jSONObject, screenshotMessageDM);
        jSONObject.put("thumbnail_url", screenshotMessageDM.thumbnailUrl);
        jSONObject.put("referredMessageId", screenshotMessageDM.refersMessageId);
        jSONObject.put("is_secure", screenshotMessageDM.isSecureAttachment);
    }

    private void buildMetaForImageAttachmentMessage(JSONObject jSONObject, ImageAttachmentMessageDM imageAttachmentMessageDM) throws JSONException {
        buildJsonObjectForAttachmentMessage(jSONObject, imageAttachmentMessageDM);
        jSONObject.put("thumbnail_url", imageAttachmentMessageDM.thumbnailUrl);
        jSONObject.put("thumbnailFilePath", imageAttachmentMessageDM.thumbnailFilePath);
        jSONObject.put("is_secure", imageAttachmentMessageDM.isSecureAttachment);
    }

    private void buildMetaForAutoRetriableMessage(JSONObject jSONObject, AutoRetriableMessageDM autoRetriableMessageDM) throws JSONException {
        jSONObject.put("message_sync_status", autoRetriableMessageDM.getSyncStatus());
    }

    public synchronized MessageDM readMessageWithServerId(String str) {
        List<MessageDM> messages;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("server_id");
        sb.append(" = ?");
        messages = readMessages(sb.toString(), new String[]{String.valueOf(str)});
        return ListUtils.isEmpty(messages) ? null : messages.get(0);
    }

    public synchronized MessageDM readMessageWithLocalId(Long l) {
        List<MessageDM> messages;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("_id");
        sb.append(" = ?");
        messages = readMessages(sb.toString(), new String[]{String.valueOf(l)});
        return ListUtils.isEmpty(messages) ? null : messages.get(0);
    }

    public synchronized void dropAndCreateDatabase() {
        this.dbHelper.dropAndCreateDatabase(this.dbHelper.getWritableDatabase());
    }

    /* JADX WARN: Code duplicated, block: B:30:0x0051 A[Catch: all -> 0x0057, TRY_ENTER, TryCatch #2 {, blocks: (B:3:0x0001, B:5:0x0008, B:14:0x0037, B:30:0x0051, B:31:0x0054), top: B:39:0x0001 }] */
    public synchronized Faq getAdminFAQSuggestion(String str, String str2) {
        Cursor cursorQuery;
        Cursor cursor = null;
        faqCursorToFaq = null;
        Faq faqCursorToFaq = null;
        if (StringUtils.isEmpty(str) || StringUtils.isEmpty(str2)) {
            return null;
        }
        try {
            cursorQuery = this.dbHelper.getReadableDatabase().query("faq_suggestions", null, "publish_id = ? AND language = ?", new String[]{str, str2}, null, null, null);
            try {
                try {
                    faqCursorToFaq = cursorQuery.moveToFirst() ? cursorToFaq(cursorQuery) : null;
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e(TAG, "Error in getAdminFAQSuggestion", e);
                    if (cursorQuery != null) {
                    }
                    return faqCursorToFaq;
                }
            } catch (Throwable th) {
                th = th;
                cursor = cursorQuery;
                if (cursor != null) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e2) {
            e = e2;
            cursorQuery = null;
        } catch (Throwable th2) {
            th = th2;
            if (cursor != null) {
                cursor.close();
            }
            throw th;
        }
        return faqCursorToFaq;
    }

    public synchronized void insertOrUpdateAdminFAQSuggestion(Faq faq) {
        ContentValues contentValuesFaqToContentValues = faqToContentValues(faq);
        String[] strArr = {faq.publish_id, faq.language};
        try {
            SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
            if (!exists(writableDatabase, "faq_suggestions", "publish_id = ? AND language = ?", strArr)) {
                writableDatabase.insert("faq_suggestions", null, contentValuesFaqToContentValues);
            } else {
                writableDatabase.update("faq_suggestions", contentValuesFaqToContentValues, "publish_id = ? AND language = ?", strArr);
            }
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in insertOrUpdateAdminFAQSuggestion", e);
        }
    }

    private Faq cursorToFaq(Cursor cursor) {
        return new Faq(cursor.getLong(cursor.getColumnIndex("_id")), cursor.getString(cursor.getColumnIndex(FaqsColumns.QUESTION_ID)), cursor.getString(cursor.getColumnIndex("publish_id")), cursor.getString(cursor.getColumnIndex(FaqsColumns.LANGUAGE)), cursor.getString(cursor.getColumnIndex("section_id")), cursor.getString(cursor.getColumnIndex("title")), cursor.getString(cursor.getColumnIndex("body")), cursor.getInt(cursor.getColumnIndex(FaqsColumns.HELPFUL)), Boolean.valueOf(cursor.getInt(cursor.getColumnIndex(FaqsColumns.RTL)) == 1), HSJSONUtils.jsonToStringArrayList(cursor.getString(cursor.getColumnIndex(FaqsColumns.TAGS))), HSJSONUtils.jsonToStringArrayList(cursor.getString(cursor.getColumnIndex(FaqsColumns.CATEGORY_TAGS))));
    }

    public synchronized void removeAdminFAQSuggestion(String str, String str2) {
        if (!TextUtils.isEmpty(str) && !TextUtils.isEmpty(str2)) {
            try {
                this.dbHelper.getWritableDatabase().delete("faq_suggestions", "publish_id = ? AND language = ?", new String[]{str, str2});
            } catch (Exception e) {
                HSLogger.e(TAG, "Error in removeAdminFAQSuggestion", e);
            }
        }
    }

    public synchronized void deleteConversationInboxData(long j) {
        StringBuilder sb = new StringBuilder();
        sb.append("delete from ");
        this.dbInfo.getClass();
        sb.append("conversation_inbox");
        sb.append(" where ");
        this.dbInfo.getClass();
        sb.append("user_local_id");
        sb.append(" = ?");
        try {
            this.dbHelper.getWritableDatabase().execSQL(sb.toString(), new String[]{String.valueOf(j)});
        } catch (Exception e) {
            HSLogger.e(TAG, "Error in delete conversationInboxData with UserLocalId", e);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r2v14 */
    /* JADX WARN: Type inference failed for: r2v15 */
    /* JADX WARN: Type inference failed for: r2v16, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r2v17 */
    /* JADX WARN: Type inference failed for: r2v18 */
    /* JADX WARN: Type inference failed for: r2v19 */
    /* JADX WARN: Type inference failed for: r2v20 */
    /* JADX WARN: Type inference failed for: r2v21 */
    /* JADX WARN: Type inference failed for: r2v22 */
    /* JADX WARN: Type inference failed for: r2v23 */
    /* JADX WARN: Type inference failed for: r3v10 */
    /* JADX WARN: Type inference failed for: r3v11, types: [android.database.sqlite.SQLiteDatabase] */
    /* JADX WARN: Type inference failed for: r3v13, types: [android.database.sqlite.SQLiteDatabase] */
    public synchronized void deleteConversations(long j) {
        ?? writableDatabase;
        this.dbInfo.getClass();
        this.dbInfo.getClass();
        StringBuilder sb = new StringBuilder();
        sb.append("issues");
        sb.append(".");
        this.dbInfo.getClass();
        sb.append("_id");
        String string = sb.toString();
        StringBuilder sb2 = new StringBuilder();
        sb2.append("issues");
        sb2.append(".");
        this.dbInfo.getClass();
        sb2.append("user_local_id");
        String string2 = sb2.toString();
        StringBuilder sb3 = new StringBuilder();
        sb3.append("messages");
        sb3.append(".");
        this.dbInfo.getClass();
        sb3.append("conversation_id");
        String string3 = sb3.toString();
        StringBuilder sb4 = new StringBuilder();
        sb4.append("select ");
        sb4.append(string);
        sb4.append(" from  ");
        this.dbInfo.getClass();
        sb4.append("issues");
        sb4.append("  where ");
        sb4.append(string2);
        sb4.append(" = ?");
        String string4 = sb4.toString();
        StringBuilder sb5 = new StringBuilder();
        sb5.append("delete from ");
        this.dbInfo.getClass();
        sb5.append("messages");
        sb5.append(" where ");
        sb5.append(string3);
        sb5.append(" IN  ( ");
        sb5.append(string4);
        sb5.append(" )");
        String string5 = sb5.toString();
        StringBuilder sb6 = new StringBuilder();
        sb6.append("delete from ");
        this.dbInfo.getClass();
        sb6.append("issues");
        sb6.append(" where ");
        this.dbInfo.getClass();
        sb6.append("user_local_id");
        sb6.append(" = ?");
        String string6 = sb6.toString();
        ?? r2 = 0;
        ?? r3 = 0;
        try {
            try {
                writableDatabase = this.dbHelper.getWritableDatabase();
                try {
                    writableDatabase.beginTransaction();
                    r2 = 1;
                    r2 = 1;
                    writableDatabase.execSQL(string5, new String[]{String.valueOf(j)});
                    writableDatabase.execSQL(string6, new String[]{String.valueOf(j)});
                    writableDatabase.setTransactionSuccessful();
                    if (writableDatabase != 0) {
                        writableDatabase.endTransaction();
                    }
                } catch (Exception e) {
                    e = e;
                    r3 = writableDatabase;
                    HSLogger.e(TAG, "Error in delete conversations with UserLocalId", e);
                    r2 = r3;
                    if (r3 != 0) {
                        r3.endTransaction();
                        r2 = r3;
                    }
                } catch (Throwable th) {
                    th = th;
                    if (writableDatabase != 0) {
                        writableDatabase.endTransaction();
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                th = th2;
                writableDatabase = r2;
            }
        } catch (Exception e2) {
            e = e2;
        }
    }

    /* JADX WARN: Code duplicated, block: B:26:0x014b A[Catch: all -> 0x014f, TRY_ENTER, TryCatch #4 {, blocks: (B:3:0x0001, B:11:0x012f, B:26:0x014b, B:27:0x014e), top: B:34:0x0001 }] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r10v10 */
    /* JADX WARN: Type inference failed for: r10v11 */
    /* JADX WARN: Type inference failed for: r10v12 */
    /* JADX WARN: Type inference failed for: r10v3, types: [android.database.Cursor] */
    /* JADX WARN: Type inference failed for: r10v8 */
    /* JADX WARN: Type inference failed for: r10v9 */
    public synchronized String getOldestMessageCursor(long j) {
        String string;
        Throwable th;
        Cursor cursorRawQuery;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("issues");
        sb.append(".");
        this.dbInfo.getClass();
        sb.append("user_local_id");
        String string2 = sb.toString();
        StringBuilder sb2 = new StringBuilder();
        this.dbInfo.getClass();
        sb2.append("issues");
        sb2.append(".");
        this.dbInfo.getClass();
        sb2.append("_id");
        String string3 = sb2.toString();
        StringBuilder sb3 = new StringBuilder();
        this.dbInfo.getClass();
        sb3.append("messages");
        sb3.append(".");
        this.dbInfo.getClass();
        sb3.append("conversation_id");
        String string4 = sb3.toString();
        StringBuilder sb4 = new StringBuilder();
        this.dbInfo.getClass();
        sb4.append("messages");
        sb4.append(".");
        this.dbInfo.getClass();
        sb4.append("created_at");
        String string5 = sb4.toString();
        StringBuilder sb5 = new StringBuilder();
        this.dbInfo.getClass();
        sb5.append("messages");
        sb5.append(".");
        this.dbInfo.getClass();
        sb5.append("epoch_time_created_at");
        String string6 = sb5.toString();
        StringBuilder sb6 = new StringBuilder();
        sb6.append("SELECT ");
        sb6.append(string5);
        sb6.append(" AS ");
        sb6.append("message_create_at");
        sb6.append(" FROM ");
        this.dbInfo.getClass();
        sb6.append("issues");
        sb6.append(" INNER JOIN ");
        this.dbInfo.getClass();
        sb6.append("messages");
        sb6.append(" ON ");
        sb6.append(string3);
        sb6.append(" = ");
        sb6.append(string4);
        sb6.append(" WHERE ");
        sb6.append(string2);
        sb6.append(" = ? ORDER BY ");
        sb6.append(string6);
        sb6.append("  ASC LIMIT 1");
        String string7 = sb6.toString();
        String[] strArr = {String.valueOf(j)};
        string = 0;
        string = 0;
        try {
            try {
                cursorRawQuery = this.dbHelper.getReadableDatabase().rawQuery(string7, strArr);
                try {
                    string = cursorRawQuery.moveToFirst() ? cursorRawQuery.getString(cursorRawQuery.getColumnIndex("message_create_at")) : 0;
                    if (cursorRawQuery != null) {
                        cursorRawQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e(TAG, "Error in read messages", e);
                    if (cursorRawQuery != null) {
                    }
                    return string;
                }
            } catch (Throwable th2) {
                th = th2;
                if (0 != 0) {
                    string.close();
                }
                throw th;
            }
        } catch (Exception e2) {
            e = e2;
            cursorRawQuery = null;
        } catch (Throwable th3) {
            th = th3;
            if (0 != 0) {
                string.close();
            }
            throw th;
        }
        return string;
    }

    /* JADX WARN: Code duplicated, block: B:27:0x0090 A[Catch: all -> 0x0094, TRY_ENTER, TryCatch #1 {, blocks: (B:3:0x0001, B:11:0x0074, B:27:0x0090, B:28:0x0093), top: B:32:0x0001 }] */
    public synchronized Long getOldestConversationEpochCreatedAtTime(long j) {
        Cursor cursorQuery;
        Long l;
        StringBuilder sb = new StringBuilder();
        this.dbInfo.getClass();
        sb.append("user_local_id");
        sb.append(" = ?");
        String string = sb.toString();
        String[] strArr = {String.valueOf(j)};
        Cursor cursor = null;
        l = null;
        l = null;
        l = null;
        try {
            SQLiteDatabase readableDatabase = this.dbHelper.getReadableDatabase();
            this.dbInfo.getClass();
            this.dbInfo.getClass();
            StringBuilder sb2 = new StringBuilder();
            this.dbInfo.getClass();
            sb2.append("epoch_time_created_at");
            sb2.append(" ASC");
            cursorQuery = readableDatabase.query("issues", new String[]{"epoch_time_created_at"}, string, strArr, null, null, sb2.toString(), AppEventsConstants.EVENT_PARAM_VALUE_YES);
            try {
                try {
                    if (cursorQuery.moveToFirst()) {
                        this.dbInfo.getClass();
                        l = (Long) DatabaseUtils.parseColumnSafe(cursorQuery, "epoch_time_created_at", Long.class);
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e(TAG, "Error in getting latest conversation created_at time", e);
                    if (cursorQuery != null) {
                    }
                    return l;
                }
            } catch (Throwable th) {
                Cursor cursor2 = cursorQuery;
                th = th;
                cursor = cursor2;
                if (cursor != null) {
                    cursor.close();
                }
                throw th;
            }
        } catch (Exception e2) {
            e = e2;
            cursorQuery = null;
        } catch (Throwable th2) {
            th = th2;
            if (cursor != null) {
                cursor.close();
            }
            throw th;
        }
        return l;
    }

    private class ImageAttachmentInfo extends AttachmentInfo {
        final String thumbnailFilePath;
        final String thumbnailUrl;

        ImageAttachmentInfo(JSONObject jSONObject) {
            super(jSONObject);
            this.thumbnailUrl = jSONObject.optString("thumbnail_url", null);
            this.thumbnailFilePath = jSONObject.optString("thumbnailFilePath", null);
        }
    }

    private class AttachmentInfo {
        final String contentType;
        final String fileName;
        final String filePath;
        final boolean isSecure;
        final int size;
        final String url;

        AttachmentInfo(JSONObject jSONObject) {
            this.fileName = jSONObject.optString("file_name", null);
            this.contentType = jSONObject.optString("content_type", null);
            this.url = jSONObject.optString("url", null);
            this.size = jSONObject.optInt("size", 0);
            this.filePath = jSONObject.optString("filePath", null);
            this.isSecure = jSONObject.optBoolean("is_secure", false);
        }
    }
}
