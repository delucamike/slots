package com.helpshift.logger.database;

import com.helpshift.logger.model.LogModel;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public interface LogStorage {
    void deleteAll();

    List<LogModel> getAll();

    int getCount(List<String> list);

    void insert(LogModel logModel);
}
