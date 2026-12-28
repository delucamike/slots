package com.helpshift.views;

import android.content.Context;
import android.support.v7.widget.SearchView;
import android.util.AttributeSet;

/* JADX INFO: loaded from: classes.dex */
public class HSSearchView extends SearchView {
    public HSSearchView(Context context) {
        super(context);
        init();
    }

    public HSSearchView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        init();
    }

    public HSSearchView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        init();
    }

    private void init() {
        FontApplier.apply(this);
    }
}
