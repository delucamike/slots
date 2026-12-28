package com.helpshift.support.search;

import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public interface SearchTokenDao {
    void clear();

    SearchTokenDto get(String str);

    void save(List<SearchTokenDto> list);
}
