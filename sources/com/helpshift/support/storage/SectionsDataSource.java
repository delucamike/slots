package com.helpshift.support.storage;

import android.content.ContentValues;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import com.helpshift.constants.Tables;
import com.helpshift.support.FaqTagFilter;
import com.helpshift.support.Section;
import com.helpshift.util.HSLogger;
import java.util.ArrayList;
import java.util.List;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
public class SectionsDataSource implements SectionDAO {
    private static final String TAG = "HelpShiftDebug";
    private final FaqsDBHelper dbHelper;
    private FaqDAO faqDAO;

    private SectionsDataSource() {
        this.dbHelper = FaqsDBHelper.getInstance();
        this.faqDAO = FaqsDataSource.getInstance();
    }

    private static Section cursorToSection(Cursor cursor) {
        return new Section(cursor.getLong(0), cursor.getString(1), cursor.getString(3), cursor.getString(2));
    }

    private static ContentValues sectionToContentValues(JSONObject jSONObject) throws JSONException {
        ContentValues contentValues = new ContentValues();
        contentValues.put("title", jSONObject.getString("title"));
        contentValues.put("publish_id", jSONObject.getString("publish_id"));
        contentValues.put("section_id", jSONObject.getString("id"));
        return contentValues;
    }

    public static SectionsDataSource getInstance() {
        return LazyHolder.INSTANCE;
    }

    @Override // com.helpshift.support.storage.SectionDAO
    public synchronized void storeSections(JSONArray jSONArray) {
        String str;
        String str2;
        SQLiteDatabase writableDatabase = this.dbHelper.getWritableDatabase();
        try {
            try {
                writableDatabase.beginTransaction();
                for (int i = 0; i < jSONArray.length(); i++) {
                    JSONObject jSONObject = jSONArray.getJSONObject(i);
                    writableDatabase.insert(Tables.SECTIONS, null, sectionToContentValues(jSONObject));
                    JSONArray jSONArrayOptJSONArray = jSONObject.optJSONArray(Tables.FAQS);
                    if (jSONArrayOptJSONArray != null) {
                        FaqsDataSource.addFaqsUnsafe(writableDatabase, jSONObject.getString("publish_id"), jSONArrayOptJSONArray);
                    }
                }
                writableDatabase.setTransactionSuccessful();
                if (writableDatabase != null) {
                    try {
                        if (writableDatabase.inTransaction()) {
                            writableDatabase.endTransaction();
                        }
                    } catch (Exception e) {
                        e = e;
                        str = "HelpShiftDebug";
                        str2 = "Error in storeSections inside finally block";
                        HSLogger.e(str, str2, e);
                    }
                }
            } catch (JSONException e2) {
                HSLogger.e("HelpShiftDebug", "Error in storeSections", e2);
                if (writableDatabase != null) {
                    try {
                        if (writableDatabase.inTransaction()) {
                            writableDatabase.endTransaction();
                        }
                    } catch (Exception e3) {
                        e = e3;
                        str = "HelpShiftDebug";
                        str2 = "Error in storeSections inside finally block";
                        HSLogger.e(str, str2, e);
                    }
                }
            }
        } catch (Throwable th) {
            if (writableDatabase != null) {
                try {
                    if (writableDatabase.inTransaction()) {
                        writableDatabase.endTransaction();
                    }
                } catch (Exception e4) {
                    HSLogger.e("HelpShiftDebug", "Error in storeSections inside finally block", e4);
                }
            }
            throw th;
        }
    }

    /* JADX WARN: Code duplicated, block: B:30:0x0051 A[Catch: all -> 0x0055, TRY_ENTER, TryCatch #1 {all -> 0x0055, blocks: (B:4:0x0003, B:14:0x0035, B:30:0x0051, B:31:0x0054, B:34:0x0057), top: B:39:0x0003 }] */
    @Override // com.helpshift.support.storage.SectionDAO
    public synchronized Section getSection(String str) {
        Cursor cursorQuery;
        if (str != null) {
            try {
                if (!str.equals("")) {
                    Cursor cursor = null;
                    sectionCursorToSection = null;
                    Section sectionCursorToSection = null;
                    try {
                        cursorQuery = this.dbHelper.getReadableDatabase().query(Tables.SECTIONS, null, "publish_id = ?", new String[]{str}, null, null, null);
                        try {
                            try {
                                cursorQuery.moveToFirst();
                                sectionCursorToSection = cursorQuery.isAfterLast() ? null : cursorToSection(cursorQuery);
                                if (cursorQuery != null) {
                                    cursorQuery.close();
                                }
                            } catch (Exception e) {
                                e = e;
                                HSLogger.e("HelpShiftDebug", "Error in getSection", e);
                                if (cursorQuery != null) {
                                }
                                return sectionCursorToSection;
                            }
                        } catch (Throwable th) {
                            cursor = cursorQuery;
                            th = th;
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
                    return sectionCursorToSection;
                }
            } catch (Throwable th3) {
                throw th3;
            }
        }
        return new Section();
    }

    /* JADX WARN: Code duplicated, block: B:27:0x004b A[Catch: all -> 0x004f, TRY_ENTER, TryCatch #4 {, blocks: (B:3:0x0001, B:12:0x002f, B:27:0x004b, B:28:0x004e), top: B:35:0x0001 }] */
    @Override // com.helpshift.support.storage.SectionDAO
    public synchronized List<Section> getAllSections() {
        ArrayList arrayList;
        Cursor cursorQuery;
        Exception e;
        arrayList = new ArrayList();
        Cursor cursor = null;
        try {
            try {
                cursorQuery = this.dbHelper.getReadableDatabase().query(Tables.SECTIONS, null, null, null, null, null, null);
                try {
                    cursorQuery.moveToFirst();
                    while (!cursorQuery.isAfterLast()) {
                        arrayList.add(cursorToSection(cursorQuery));
                        cursorQuery.moveToNext();
                    }
                    if (cursorQuery != null) {
                        cursorQuery.close();
                    }
                } catch (Exception e2) {
                    e = e2;
                    HSLogger.e("HelpShiftDebug", "Error in getAllSections", e);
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

    @Override // com.helpshift.support.storage.SectionDAO
    public List<Section> getAllSections(FaqTagFilter faqTagFilter) {
        List<Section> allSections = getAllSections();
        if (faqTagFilter == null) {
            return allSections;
        }
        ArrayList arrayList = new ArrayList();
        for (Section section : allSections) {
            if (!this.faqDAO.getFaqsForSection(section.getPublishId(), faqTagFilter).isEmpty()) {
                arrayList.add(section);
            }
        }
        return arrayList;
    }

    @Override // com.helpshift.support.storage.SectionDAO
    public synchronized void clearSectionsData() {
        try {
            this.dbHelper.clearDatabase(this.dbHelper.getWritableDatabase());
        } catch (Exception e) {
            HSLogger.e("HelpShiftDebug", "Error in clearSectionsData", e);
        }
    }

    private static final class LazyHolder {
        static final SectionsDataSource INSTANCE = new SectionsDataSource();

        private LazyHolder() {
        }
    }
}
