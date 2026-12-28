package com.helpshift.logger.database;

import android.content.Context;
import android.database.Cursor;
import android.database.sqlite.SQLiteDatabase;
import android.util.Log;
import com.helpshift.logger.adapters.LogStorageModelAdapter;
import com.helpshift.logger.model.LogDatabaseTable;
import com.helpshift.logger.model.LogModel;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class LogSQLiteStorage implements LogStorage {
    private static final int MAX_ROWS = 100;
    private static final String TAG = "LogSqliteStorage";
    private static final Object syncLock = new Object();
    private LogStorageSQLiteHelper logStorageSQLiteHelper;

    public LogSQLiteStorage(Context context, String str) {
        this.logStorageSQLiteHelper = new LogStorageSQLiteHelper(context, str);
    }

    /* JADX WARN: Code duplicated, block: B:60:0x00b8 A[Catch: all -> 0x00ac, TryCatch #7 {, blocks: (B:20:0x0067, B:25:0x0075, B:48:0x00a2, B:23:0x006c, B:42:0x0093, B:45:0x0098, B:53:0x00a8, B:60:0x00b8, B:61:0x00bb, B:58:0x00af), top: B:76:0x0004, inners: #0, #3, #5 }] */
    /* JADX WARN: Code duplicated, block: B:64:0x00a8 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Code duplicated, block: B:82:? A[Catch: all -> 0x00ac, SYNTHETIC, TryCatch #7 {, blocks: (B:20:0x0067, B:25:0x0075, B:48:0x00a2, B:23:0x006c, B:42:0x0093, B:45:0x0098, B:53:0x00a8, B:60:0x00b8, B:61:0x00bb, B:58:0x00af), top: B:76:0x0004, inners: #0, #3, #5 }] */
    @Override // com.helpshift.logger.database.LogStorage
    public void insert(LogModel logModel) {
        SQLiteDatabase writableDatabase;
        Cursor cursorRawQuery;
        synchronized (syncLock) {
            SQLiteDatabase sQLiteDatabase = null;
            try {
                writableDatabase = this.logStorageSQLiteHelper.getWritableDatabase();
                try {
                    try {
                        writableDatabase.beginTransaction();
                        try {
                            cursorRawQuery = writableDatabase.rawQuery("SELECT rowid FROM LOG_MESSAGES", null);
                            if (cursorRawQuery != null) {
                                try {
                                    try {
                                        if (cursorRawQuery.getCount() >= 100) {
                                            cursorRawQuery.moveToFirst();
                                            writableDatabase.delete(LogDatabaseTable.TABLE_NAME, "rowid = ?", new String[]{String.valueOf(cursorRawQuery.getInt(0))});
                                        }
                                    } catch (Exception e) {
                                        e = e;
                                        try {
                                            Log.w(TAG, "Error in rotation of logs + " + e.getMessage());
                                            writableDatabase.delete(LogDatabaseTable.TABLE_NAME, null, null);
                                        } catch (Exception e2) {
                                            e = e2;
                                            sQLiteDatabase = writableDatabase;
                                            try {
                                                Log.e(TAG, "Error inserting log : ", e);
                                                if (sQLiteDatabase != null) {
                                                    try {
                                                        sQLiteDatabase.endTransaction();
                                                    } catch (Exception e3) {
                                                        Log.e(TAG, "Error inserting log inside finally block: ", e3);
                                                    }
                                                }
                                                if (cursorRawQuery != null) {
                                                }
                                            } catch (Throwable th) {
                                                th = th;
                                                writableDatabase = sQLiteDatabase;
                                                if (writableDatabase != null) {
                                                    try {
                                                        writableDatabase.endTransaction();
                                                    } catch (Exception e4) {
                                                        Log.e(TAG, "Error inserting log inside finally block: ", e4);
                                                    }
                                                }
                                                if (cursorRawQuery != null) {
                                                    cursorRawQuery.close();
                                                    throw th;
                                                }
                                                throw th;
                                            }
                                        }
                                    }
                                } catch (Throwable th2) {
                                    th = th2;
                                    if (writableDatabase != null) {
                                        writableDatabase.endTransaction();
                                    }
                                    if (cursorRawQuery != null) {
                                        cursorRawQuery.close();
                                        throw th;
                                    }
                                    throw th;
                                }
                            }
                        } catch (Exception e5) {
                            e = e5;
                            cursorRawQuery = null;
                        }
                        writableDatabase.insert(LogDatabaseTable.TABLE_NAME, null, LogStorageModelAdapter.toContentValues(logModel));
                        writableDatabase.setTransactionSuccessful();
                        if (writableDatabase != null) {
                            try {
                                writableDatabase.endTransaction();
                            } catch (Exception e6) {
                                Log.e(TAG, "Error inserting log inside finally block: ", e6);
                            }
                        }
                        if (cursorRawQuery != null) {
                            cursorRawQuery.close();
                        }
                    } catch (Exception e7) {
                        e = e7;
                        cursorRawQuery = null;
                    }
                } catch (Throwable th3) {
                    th = th3;
                    cursorRawQuery = null;
                }
            } catch (Exception e8) {
                e = e8;
                cursorRawQuery = null;
            } catch (Throwable th4) {
                th = th4;
                writableDatabase = null;
                cursorRawQuery = null;
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:23:0x0035 A[Catch: all -> 0x0039, TryCatch #2 {all -> 0x0039, blocks: (B:8:0x0016, B:19:0x0030, B:18:0x002d, B:23:0x0035, B:26:0x003b), top: B:33:0x0004 }] */
    @Override // com.helpshift.logger.database.LogStorage
    public List<LogModel> getAll() {
        List<LogModel> list;
        Cursor cursorRawQuery;
        Throwable th;
        synchronized (syncLock) {
            list = null;
            try {
                try {
                    try {
                        cursorRawQuery = this.logStorageSQLiteHelper.getReadableDatabase().rawQuery("SELECT * FROM LOG_MESSAGES", null);
                        try {
                            List<LogModel> listFromCursor = LogStorageModelAdapter.fromCursor(cursorRawQuery);
                            if (cursorRawQuery != null) {
                                cursorRawQuery.close();
                            }
                            list = listFromCursor;
                        } catch (Exception e) {
                            e = e;
                            Log.e(TAG, "Error getting all log messages : ", e);
                            if (cursorRawQuery != null) {
                                cursorRawQuery.close();
                            }
                        }
                    } catch (Throwable th2) {
                        th = th2;
                        if (cursorRawQuery != null) {
                            cursorRawQuery.close();
                        }
                        throw th;
                    }
                } catch (Exception e2) {
                    e = e2;
                    cursorRawQuery = null;
                } catch (Throwable th3) {
                    cursorRawQuery = null;
                    th = th3;
                    if (cursorRawQuery != null) {
                        cursorRawQuery.close();
                    }
                    throw th;
                }
            } catch (Throwable th4) {
                throw th4;
            }
        }
        return list;
    }

    @Override // com.helpshift.logger.database.LogStorage
    public void deleteAll() {
        synchronized (syncLock) {
            try {
                this.logStorageSQLiteHelper.getWritableDatabase().execSQL("DELETE FROM LOG_MESSAGES");
            } catch (Exception e) {
                Log.e(TAG, "Error deleting all logs from db", e);
            }
        }
    }

    @Override // com.helpshift.logger.database.LogStorage
    public int getCount(List<String> list) throws Throwable {
        int i = 0;
        if (list == null || list.isEmpty()) {
            return 0;
        }
        String strMakeINQueryPlaceHolders = makeINQueryPlaceHolders(list.size());
        Cursor cursor = null;
        try {
            try {
                Cursor cursorRawQuery = this.logStorageSQLiteHelper.getReadableDatabase().rawQuery("SELECT COUNT(*) FROM LOG_MESSAGES WHERE LEVEL IN " + strMakeINQueryPlaceHolders, (String[]) list.toArray(new String[0]));
                if (cursorRawQuery != null) {
                    try {
                        if (cursorRawQuery.moveToFirst()) {
                            i = cursorRawQuery.getInt(0);
                        }
                    } catch (Exception e) {
                        e = e;
                        cursor = cursorRawQuery;
                        Log.e(TAG, "Error getting logs count : " + e.getMessage());
                        if (cursor != null) {
                            cursor.close();
                        }
                    } catch (Throwable th) {
                        th = th;
                        cursor = cursorRawQuery;
                        if (cursor != null) {
                            cursor.close();
                        }
                        throw th;
                    }
                }
                if (cursorRawQuery != null) {
                    cursorRawQuery.close();
                }
            } catch (Throwable th2) {
                th = th2;
            }
        } catch (Exception e2) {
            e = e2;
        }
        return i;
    }

    private String makeINQueryPlaceHolders(int i) {
        if (i == 0) {
            return null;
        }
        StringBuilder sb = new StringBuilder("(");
        for (int i2 = 0; i2 < i - 1; i2++) {
            sb.append("?,");
        }
        sb.append("?)");
        return sb.toString();
    }
}
