package com.helpshift.common.util;

import java.util.Collection;

/* JADX INFO: loaded from: classes.dex */
public interface HSListObserver<T> {
    void add(T t);

    void addAll(Collection<? extends T> collection);

    void update(T t);
}
