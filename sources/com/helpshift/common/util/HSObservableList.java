package com.helpshift.common.util;

import java.util.ArrayList;
import java.util.Collection;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class HSObservableList<T> extends ArrayList<T> {
    private HSListObserver<T> observer;

    public HSObservableList() {
    }

    public HSObservableList(List<T> list) {
        super(list);
    }

    public void setObserver(HSListObserver<T> hSListObserver) {
        this.observer = hSListObserver;
    }

    @Override // java.util.ArrayList, java.util.AbstractList, java.util.AbstractCollection, java.util.Collection, java.util.List
    public boolean add(T t) {
        boolean zAdd = super.add(t);
        if (zAdd && this.observer != null) {
            this.observer.add(t);
        }
        return zAdd;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // java.util.ArrayList, java.util.AbstractCollection, java.util.Collection, java.util.List
    public boolean addAll(Collection<? extends T> collection) {
        boolean zAddAll = super.addAll(collection);
        if (zAddAll && this.observer != null) {
            this.observer.addAll(collection);
        }
        return zAddAll;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void prependItems(Collection<? extends T> collection) {
        super.addAll(0, collection);
    }

    public T setAndNotifyObserver(int i, T t) {
        T t2 = (T) super.set(i, t);
        if (t2 != null && this.observer != null) {
            this.observer.update(t);
        }
        return t2;
    }
}
