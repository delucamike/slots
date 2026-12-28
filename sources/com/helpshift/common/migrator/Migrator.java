package com.helpshift.common.migrator;

import android.database.sqlite.SQLiteDatabase;

/* JADX INFO: loaded from: classes.dex */
public abstract class Migrator {
    protected SQLiteDatabase db;

    public abstract void migrate();

    public Migrator(SQLiteDatabase sQLiteDatabase) {
        this.db = sQLiteDatabase;
    }
}
