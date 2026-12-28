package com.helpshift.support.search.storage;

import android.content.ContentValues;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.database.sqlite.SQLiteOpenHelper;
import android.support.annotation.Nullable;
import com.helpshift.support.search.SearchTokenDao;
import com.helpshift.support.search.SearchTokenDto;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class SearchTokenDaoImpl implements SearchTokenDao {
    private static final String TAG = "Helpshift_SearchToknDao";
    private final char scoreMapStringSeparator = '$';
    private final char scoreMapKeyValueStringSeparator = ':';
    private final SQLiteOpenHelper dbHelper = new SearchDBHelper(HelpshiftContext.getApplicationContext());

    SearchTokenDaoImpl() {
    }

    public static SearchTokenDao getInstance() {
        return LazyHolder.INSTANCE;
    }

    @Override // com.helpshift.support.search.SearchTokenDao
    public void save(List<SearchTokenDto> list) {
        SQLiteDatabase writableDatabase;
        String str;
        String str2;
        if (list == null) {
            return;
        }
        ArrayList arrayList = new ArrayList();
        for (SearchTokenDto searchTokenDto : list) {
            String strConvertScoreMapToScoreString = convertScoreMapToScoreString(searchTokenDto.scoreMap);
            ContentValues contentValues = new ContentValues();
            contentValues.put(TableSearchToken.COLUMN_TOKEN, searchTokenDto.wordValue);
            contentValues.put("type", Integer.valueOf(searchTokenDto.wordType));
            contentValues.put(TableSearchToken.COLUMN_SCORE, strConvertScoreMapToScoreString);
            arrayList.add(contentValues);
        }
        synchronized (this.dbHelper) {
            SQLiteDatabase sQLiteDatabase = null;
            try {
                try {
                    writableDatabase = this.dbHelper.getWritableDatabase();
                    try {
                        writableDatabase.beginTransaction();
                        Iterator it = arrayList.iterator();
                        while (it.hasNext()) {
                            writableDatabase.insert(TableSearchToken.TABLE_NAME, null, (ContentValues) it.next());
                        }
                        writableDatabase.setTransactionSuccessful();
                        if (writableDatabase != null) {
                            try {
                                if (writableDatabase.inTransaction()) {
                                    writableDatabase.endTransaction();
                                }
                            } catch (Exception e) {
                                e = e;
                                str = TAG;
                                str2 = "Error occurred when calling save method inside finally block";
                                HSLogger.e(str, str2, e);
                            }
                        }
                    } catch (Exception e2) {
                        e = e2;
                        sQLiteDatabase = writableDatabase;
                        HSLogger.e(TAG, "Error occurred when calling save method", e);
                        if (sQLiteDatabase != null) {
                            try {
                                if (sQLiteDatabase.inTransaction()) {
                                    sQLiteDatabase.endTransaction();
                                }
                            } catch (Exception e3) {
                                e = e3;
                                str = TAG;
                                str2 = "Error occurred when calling save method inside finally block";
                                HSLogger.e(str, str2, e);
                            }
                        }
                    } catch (Throwable th) {
                        th = th;
                        if (writableDatabase != null) {
                            try {
                                if (writableDatabase.inTransaction()) {
                                    writableDatabase.endTransaction();
                                }
                            } catch (Exception e4) {
                                HSLogger.e(TAG, "Error occurred when calling save method inside finally block", e4);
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
    }

    /* JADX WARN: Code duplicated, block: B:26:0x0074 A[Catch: all -> 0x0078, TryCatch #2 {all -> 0x0078, blocks: (B:11:0x0058, B:22:0x006f, B:26:0x0074, B:29:0x007a), top: B:35:0x0004 }] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r13v3 */
    /* JADX WARN: Type inference failed for: r13v5, types: [android.database.Cursor] */
    @Override // com.helpshift.support.search.SearchTokenDao
    @Nullable
    public SearchTokenDto get(String str) {
        SearchTokenDto searchTokenDto;
        Throwable th;
        Cursor cursorQuery;
        synchronized (this.dbHelper) {
            searchTokenDto = null;
            try {
                try {
                    try {
                        cursorQuery = this.dbHelper.getWritableDatabase().query(TableSearchToken.TABLE_NAME, new String[]{TableSearchToken.COLUMN_TOKEN, "type", TableSearchToken.COLUMN_SCORE}, "token=?", new String[]{str}, null, null, null);
                        try {
                            if (cursorQuery.getCount() > 0) {
                                cursorQuery.moveToFirst();
                                searchTokenDto = new SearchTokenDto(cursorQuery.getString(cursorQuery.getColumnIndexOrThrow(TableSearchToken.COLUMN_TOKEN)), cursorQuery.getInt(cursorQuery.getColumnIndexOrThrow("type")), convertScoreStringToScoreMap(cursorQuery.getString(cursorQuery.getColumnIndexOrThrow(TableSearchToken.COLUMN_SCORE))));
                            }
                            if (cursorQuery != null) {
                                cursorQuery.close();
                            }
                        } catch (Exception e) {
                            e = e;
                            HSLogger.e(TAG, "Error occurred when calling get method", e);
                            if (cursorQuery != null) {
                            }
                            return searchTokenDto;
                        }
                    } catch (Throwable th2) {
                        th = th2;
                        if (str != 0) {
                            str.close();
                        }
                        throw th;
                    }
                } catch (Exception e2) {
                    e = e2;
                    cursorQuery = null;
                } catch (Throwable th3) {
                    th = th3;
                    str = 0;
                    if (str != 0) {
                        str.close();
                    }
                    throw th;
                }
            } catch (Throwable th4) {
                throw th4;
            }
        }
        return searchTokenDto;
    }

    @Override // com.helpshift.support.search.SearchTokenDao
    public void clear() {
        synchronized (this.dbHelper) {
            try {
                this.dbHelper.getWritableDatabase().delete(TableSearchToken.TABLE_NAME, null, null);
            } catch (Exception e) {
                HSLogger.e(TAG, "Error occurred when calling clear method", e);
            }
        }
    }

    private String convertScoreMapToScoreString(Map<Integer, Double> map) {
        StringBuilder sb = new StringBuilder();
        boolean z = true;
        for (Map.Entry<Integer, Double> entry : map.entrySet()) {
            if (z) {
                z = false;
            } else {
                sb.append('$');
            }
            sb.append(entry.getKey());
            sb.append(':');
            sb.append(entry.getValue());
        }
        return sb.toString();
    }

    private Map<Integer, Double> convertScoreStringToScoreMap(String str) {
        String[] strArrSplit;
        HashMap map = new HashMap();
        if (str == null) {
            return map;
        }
        for (String str2 : str.split("[$]")) {
            if (str2 != null && str2.length() > 0 && (strArrSplit = str2.split("[:]")) != null && strArrSplit.length == 2) {
                map.put(Integer.valueOf(Integer.valueOf(strArrSplit[0]).intValue()), Double.valueOf(Double.valueOf(strArrSplit[1]).doubleValue()));
            }
        }
        return map;
    }

    private static class LazyHolder {
        static final SearchTokenDao INSTANCE = new SearchTokenDaoImpl();

        private LazyHolder() {
        }
    }
}
