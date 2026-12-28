package com.helpshift.support.storage;

import android.content.ContentValues;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.text.TextUtils;
import com.facebook.internal.ServerProtocol;
import com.helpshift.constants.Tables;
import com.helpshift.support.Faq;
import com.helpshift.support.FaqTagFilter;
import com.helpshift.support.constants.FaqsColumns;
import com.helpshift.util.DatabaseUtils;
import com.helpshift.util.HSJSONUtils;
import com.helpshift.util.HSLogger;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.List;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
public class FaqsDataSource implements FaqDAO {
    private static final String TAG = "HelpShiftDebug";
    private final FaqsDBHelper dbHelper;

    private FaqsDataSource() {
        this.dbHelper = FaqsDBHelper.getInstance();
    }

    public static void addFaqsUnsafe(SQLiteDatabase sQLiteDatabase, String str, JSONArray jSONArray) {
        for (int i = 0; i < jSONArray.length(); i++) {
            try {
                sQLiteDatabase.insert(Tables.FAQS, null, faqToContentValues(str, jSONArray.getJSONObject(i)));
            } catch (JSONException e) {
                HSLogger.d("HelpShiftDebug", "addFaqsUnsafe", e);
                return;
            }
        }
    }

    private static Faq cursorToFaq(Cursor cursor) {
        return new Faq(cursor.getLong(cursor.getColumnIndex("_id")), cursor.getString(cursor.getColumnIndex(FaqsColumns.QUESTION_ID)), cursor.getString(cursor.getColumnIndex("publish_id")), cursor.getString(cursor.getColumnIndex(FaqsColumns.LANGUAGE)), cursor.getString(cursor.getColumnIndex("section_id")), cursor.getString(cursor.getColumnIndex("title")), cursor.getString(cursor.getColumnIndex("body")), cursor.getInt(cursor.getColumnIndex(FaqsColumns.HELPFUL)), Boolean.valueOf(cursor.getInt(cursor.getColumnIndex(FaqsColumns.RTL)) == 1), HSJSONUtils.jsonToStringArrayList(cursor.getString(cursor.getColumnIndex(FaqsColumns.TAGS))), HSJSONUtils.jsonToStringArrayList(cursor.getString(cursor.getColumnIndex(FaqsColumns.CATEGORY_TAGS))));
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

    private static ContentValues faqToContentValues(String str, JSONObject jSONObject) throws JSONException {
        ContentValues contentValues = new ContentValues();
        contentValues.put(FaqsColumns.QUESTION_ID, jSONObject.getString("id"));
        contentValues.put("publish_id", jSONObject.getString("publish_id"));
        contentValues.put(FaqsColumns.LANGUAGE, jSONObject.getString(FaqsColumns.LANGUAGE));
        contentValues.put("section_id", str);
        contentValues.put("title", jSONObject.getString("title"));
        contentValues.put("body", jSONObject.getString("body"));
        contentValues.put(FaqsColumns.HELPFUL, (Integer) 0);
        contentValues.put(FaqsColumns.RTL, Boolean.valueOf(jSONObject.getString("is_rtl").equals(ServerProtocol.DIALOG_RETURN_SCOPES_TRUE)));
        contentValues.put(FaqsColumns.TAGS, (jSONObject.has("stags") ? jSONObject.optJSONArray("stags") : new JSONArray()).toString());
        contentValues.put(FaqsColumns.CATEGORY_TAGS, (jSONObject.has("issue_tags") ? jSONObject.optJSONArray("issue_tags") : new JSONArray()).toString());
        return contentValues;
    }

    public static FaqsDataSource getInstance() {
        return LazyHolder.INSTANCE;
    }

    public synchronized void clearDB() {
        try {
            this.dbHelper.clearDatabase(this.dbHelper.getWritableDatabase());
        } catch (Exception e) {
            HSLogger.e("HelpShiftDebug", "Error in clearDB", e);
        }
    }

    @Override // com.helpshift.support.storage.FaqDAO
    public synchronized void addFaq(Faq faq) {
        ContentValues contentValuesFaqToContentValues = faqToContentValues(faq);
        String[] strArr = {faq.getId()};
        try {
            SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
            if (!DatabaseUtils.exists(writableDatabase, Tables.FAQS, "question_id=?", strArr)) {
                writableDatabase.insert(Tables.FAQS, null, contentValuesFaqToContentValues);
            } else {
                writableDatabase.update(Tables.FAQS, contentValuesFaqToContentValues, "question_id=?", strArr);
            }
        } catch (Exception e) {
            HSLogger.e("HelpShiftDebug", "Error in addFaq", e);
        }
    }

    @Override // com.helpshift.support.storage.FaqDAO
    public synchronized void removeFaq(String str) {
        if (!TextUtils.isEmpty(str)) {
            try {
                this.dbHelper.getWritableDatabase().delete(Tables.FAQS, "publish_id=?", new String[]{str});
            } catch (Exception e) {
                HSLogger.e("HelpShiftDebug", "Error in removeFaq", e);
            }
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v0 */
    /* JADX WARN: Type inference failed for: r1v1 */
    /* JADX WARN: Type inference failed for: r1v2, types: [android.database.Cursor] */
    @Override // com.helpshift.support.storage.FaqDAO
    public synchronized Faq getFaq(String str) {
        Cursor cursorQuery;
        ?? r1 = 0;
        faqCursorToFaq = null;
        Faq faqCursorToFaq = null;
        try {
            if (TextUtils.isEmpty(str)) {
                return null;
            }
            try {
                cursorQuery = this.dbHelper.getReadableDatabase().query(Tables.FAQS, null, "publish_id = ?", new String[]{str}, null, null, null);
                try {
                    faqCursorToFaq = cursorQuery.moveToFirst() ? cursorToFaq(cursorQuery) : null;
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e("HelpShiftDebug", "Error in getFaq", e);
                    if (cursorQuery != null) {
                    }
                    return faqCursorToFaq;
                }
            } catch (Exception e2) {
                e = e2;
                cursorQuery = null;
            } catch (Throwable th) {
                th = th;
                if (r1 != 0) {
                    r1.close();
                }
                throw th;
            }
            return faqCursorToFaq;
        } catch (Throwable th2) {
            th = th2;
            r1 = str;
        }
    }

    /* JADX WARN: Code duplicated, block: B:30:0x0051 A[Catch: all -> 0x0057, TRY_ENTER, TryCatch #2 {, blocks: (B:3:0x0001, B:5:0x0008, B:14:0x0037, B:30:0x0051, B:31:0x0054), top: B:39:0x0001 }] */
    @Override // com.helpshift.support.storage.FaqDAO
    public synchronized Faq getFaq(String str, String str2) {
        Cursor cursorQuery;
        Cursor cursor = null;
        faqCursorToFaq = null;
        Faq faqCursorToFaq = null;
        if (TextUtils.isEmpty(str) || TextUtils.isEmpty(str2)) {
            return null;
        }
        try {
            cursorQuery = this.dbHelper.getReadableDatabase().query(Tables.FAQS, null, "publish_id = ? AND language = ?", new String[]{str, str2}, null, null, null);
            try {
                try {
                    faqCursorToFaq = cursorQuery.moveToFirst() ? cursorToFaq(cursorQuery) : null;
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    e = e;
                    HSLogger.e("HelpShiftDebug", "Error in getFaq", e);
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

    @Override // com.helpshift.support.storage.FaqDAO
    public List<Faq> getFilteredFaqs(List<Faq> list, FaqTagFilter faqTagFilter) {
        if (faqTagFilter == null) {
            return list;
        }
        switch (faqTagFilter.getOperator()) {
            case "and":
                return getANDFilteredFaqs(list, faqTagFilter);
            case "or":
                return getORFilteredFaqs(list, faqTagFilter);
            case "not":
                return getNOTFilteredFaqs(list, faqTagFilter);
            case "undefined":
                return list;
            default:
                return list;
        }
    }

    @Override // com.helpshift.support.storage.FaqDAO
    public List<Faq> getFaqsForSection(String str, FaqTagFilter faqTagFilter) {
        return getFilteredFaqs(getFaqsDataForSection(str), faqTagFilter);
    }

    @Override // com.helpshift.support.storage.FaqDAO
    public synchronized int setIsHelpful(String str, Boolean bool) {
        int iUpdate;
        if (TextUtils.isEmpty(str)) {
            return 0;
        }
        ContentValues contentValues = new ContentValues();
        contentValues.put(FaqsColumns.HELPFUL, Integer.valueOf(bool.booleanValue() ? 1 : -1));
        try {
            iUpdate = this.dbHelper.getWritableDatabase().update(Tables.FAQS, contentValues, "question_id = ?", new String[]{str});
        } catch (Exception e) {
            HSLogger.e("HelpShiftDebug", "Error in setIsHelpful", e);
            iUpdate = 0;
        }
        return iUpdate;
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v0 */
    /* JADX WARN: Type inference failed for: r1v1 */
    /* JADX WARN: Type inference failed for: r1v10, types: [boolean] */
    /* JADX WARN: Type inference failed for: r1v12 */
    /* JADX WARN: Type inference failed for: r1v2, types: [android.database.Cursor] */
    /* JADX WARN: Type inference failed for: r1v3, types: [android.database.Cursor] */
    /* JADX WARN: Type inference failed for: r1v4 */
    /* JADX WARN: Type inference failed for: r1v5 */
    /* JADX WARN: Type inference failed for: r1v7 */
    /* JADX WARN: Type inference failed for: r1v8, types: [boolean] */
    /* JADX WARN: Type inference failed for: r1v9 */
    @Override // com.helpshift.support.storage.FaqDAO
    public synchronized List<Faq> getFaqsDataForSection(String str) {
        if (TextUtils.isEmpty(str)) {
            return new ArrayList();
        }
        ArrayList arrayList = new ArrayList();
        ?? MoveToFirst = 0;
        MoveToFirst = 0;
        try {
            try {
                Cursor cursorQuery = this.dbHelper.getReadableDatabase().query(Tables.FAQS, null, "section_id = ?", new String[]{str}, null, null, null);
                try {
                    MoveToFirst = cursorQuery.moveToFirst();
                    if (MoveToFirst != 0) {
                        while (true) {
                            MoveToFirst = cursorQuery.isAfterLast();
                            if (MoveToFirst != 0) {
                                break;
                            }
                            arrayList.add(cursorToFaq(cursorQuery));
                            cursorQuery.moveToNext();
                        }
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e) {
                    MoveToFirst = cursorQuery;
                    e = e;
                    HSLogger.e("HelpShiftDebug", "Error in getFaqsDataForSection", e);
                    if (MoveToFirst != 0) {
                        MoveToFirst.close();
                    }
                } catch (Throwable th) {
                    th = th;
                    MoveToFirst = cursorQuery;
                    if (MoveToFirst != 0) {
                        MoveToFirst.close();
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                th = th2;
            }
        } catch (Exception e2) {
            e = e2;
        }
        return arrayList;
    }

    /* JADX WARN: Code duplicated, block: B:28:0x0059 A[Catch: all -> 0x005d, TRY_ENTER, TryCatch #3 {, blocks: (B:3:0x0001, B:13:0x003d, B:28:0x0059, B:29:0x005c), top: B:34:0x0001 }] */
    @Override // com.helpshift.support.storage.FaqDAO
    public synchronized List<String> getAllFaqPublishIds() {
        ArrayList arrayList;
        Cursor cursorQuery;
        Exception e;
        arrayList = new ArrayList();
        Cursor cursor = null;
        try {
            try {
                cursorQuery = this.dbHelper.getReadableDatabase().query(Tables.FAQS, new String[]{"publish_id"}, null, null, null, null, null);
                try {
                    if (cursorQuery.moveToFirst()) {
                        while (!cursorQuery.isAfterLast()) {
                            arrayList.add(cursorQuery.getString(cursorQuery.getColumnIndex("publish_id")));
                            cursorQuery.moveToNext();
                        }
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e2) {
                    e = e2;
                    HSLogger.e("HelpShiftDebug", "Error in getFaqsDataForSection", e);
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

    private List<Faq> getANDFilteredFaqs(List<Faq> list, FaqTagFilter faqTagFilter) {
        ArrayList arrayList = new ArrayList();
        for (Faq faq : list) {
            ArrayList arrayList2 = new ArrayList(Arrays.asList(faqTagFilter.getTags()));
            arrayList2.removeAll(faq.getCategoryTags());
            if (arrayList2.isEmpty()) {
                arrayList.add(faq);
            }
        }
        return arrayList;
    }

    private List<Faq> getORFilteredFaqs(List<Faq> list, FaqTagFilter faqTagFilter) {
        ArrayList arrayList = new ArrayList();
        for (Faq faq : list) {
            if (new ArrayList(Arrays.asList(faqTagFilter.getTags())).removeAll(faq.getCategoryTags())) {
                arrayList.add(faq);
            }
        }
        return arrayList;
    }

    private List<Faq> getNOTFilteredFaqs(List<Faq> list, FaqTagFilter faqTagFilter) {
        ArrayList arrayList = new ArrayList();
        for (Faq faq : list) {
            if (!new ArrayList(Arrays.asList(faqTagFilter.getTags())).removeAll(faq.getCategoryTags())) {
                arrayList.add(faq);
            }
        }
        return arrayList;
    }

    private static final class LazyHolder {
        static final FaqsDataSource INSTANCE = new FaqsDataSource();

        private LazyHolder() {
        }
    }
}
