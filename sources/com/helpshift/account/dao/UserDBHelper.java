package com.helpshift.account.dao;

import android.content.Context;
import android.database.sqlite.SQLiteDatabase;
import android.database.sqlite.SQLiteOpenHelper;
import com.helpshift.logger.logmodels.ILogExtrasModel;
import com.helpshift.util.HSLogger;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class UserDBHelper extends SQLiteOpenHelper {
    private static final String TAG = "Helpshift_UserDBDB";
    private UserDBInfo dbInfo;

    UserDBHelper(Context context, UserDBInfo userDBInfo) {
        super(context, "__hs_db_helpshift_users", (SQLiteDatabase.CursorFactory) null, UserDBInfo.DATABASE_VERSION.intValue());
        this.dbInfo = userDBInfo;
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public void onCreate(SQLiteDatabase sQLiteDatabase) {
        if (sQLiteDatabase.isOpen()) {
            List<String> queriesForOnCreate = this.dbInfo.getQueriesForOnCreate();
            try {
                try {
                    try {
                        sQLiteDatabase.beginTransaction();
                        Iterator<String> it = queriesForOnCreate.iterator();
                        while (it.hasNext()) {
                            sQLiteDatabase.execSQL(it.next());
                        }
                        sQLiteDatabase.setTransactionSuccessful();
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    } catch (Exception e) {
                        HSLogger.f(TAG, "Exception while creating userDB, version: " + UserDBInfo.DATABASE_VERSION, e, new ILogExtrasModel[0]);
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    }
                } catch (Throwable th) {
                    try {
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    } catch (Exception e2) {
                        HSLogger.f(TAG, "Error in onCreate inside finally block, ", e2, new ILogExtrasModel[0]);
                    }
                    throw th;
                }
            } catch (Exception e3) {
                HSLogger.f(TAG, "Error in onCreate inside finally block, ", e3, new ILogExtrasModel[0]);
            }
        }
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public void onUpgrade(SQLiteDatabase sQLiteDatabase, int i, int i2) {
        if (sQLiteDatabase.isOpen()) {
            List<String> queriesForOnUpgrade = this.dbInfo.getQueriesForOnUpgrade(i);
            try {
                try {
                    try {
                        sQLiteDatabase.beginTransaction();
                        Iterator<String> it = queriesForOnUpgrade.iterator();
                        while (it.hasNext()) {
                            sQLiteDatabase.execSQL(it.next());
                        }
                        sQLiteDatabase.setTransactionSuccessful();
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    } catch (Exception e) {
                        HSLogger.f(TAG, "Exception while migrating userDB, version: " + UserDBInfo.DATABASE_VERSION, e, new ILogExtrasModel[0]);
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    }
                } catch (Throwable th) {
                    try {
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    } catch (Exception e2) {
                        HSLogger.f(TAG, "Exception while migrating userDB inside finally block, ", e2, new ILogExtrasModel[0]);
                    }
                    throw th;
                }
            } catch (Exception e3) {
                HSLogger.f(TAG, "Exception while migrating userDB inside finally block, ", e3, new ILogExtrasModel[0]);
            }
        }
    }

    @Override // android.database.sqlite.SQLiteOpenHelper
    public void onDowngrade(SQLiteDatabase sQLiteDatabase, int i, int i2) {
        if (sQLiteDatabase.isOpen()) {
            List<String> queriesForDropAndCreate = this.dbInfo.getQueriesForDropAndCreate();
            try {
                try {
                    try {
                        sQLiteDatabase.beginTransaction();
                        Iterator<String> it = queriesForDropAndCreate.iterator();
                        while (it.hasNext()) {
                            sQLiteDatabase.execSQL(it.next());
                        }
                        sQLiteDatabase.setTransactionSuccessful();
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    } catch (Exception e) {
                        HSLogger.f(TAG, "Exception while downgrading userDB, version: " + i2, e, new ILogExtrasModel[0]);
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    }
                } catch (Throwable th) {
                    try {
                        if (sQLiteDatabase.inTransaction()) {
                            sQLiteDatabase.endTransaction();
                        }
                    } catch (Exception e2) {
                        HSLogger.f(TAG, "Exception while downgrading userDB inside finally block, ", e2, new ILogExtrasModel[0]);
                    }
                    throw th;
                }
            } catch (Exception e3) {
                HSLogger.f(TAG, "Exception while downgrading userDB inside finally block, ", e3, new ILogExtrasModel[0]);
            }
        }
    }
}
