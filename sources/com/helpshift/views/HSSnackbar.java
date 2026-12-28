package com.helpshift.views;

import android.support.annotation.NonNull;
import android.support.design.widget.Snackbar;
import android.view.View;

/* JADX INFO: loaded from: classes.dex */
public class HSSnackbar {
    @NonNull
    public static Snackbar make(View view, CharSequence charSequence, int i) {
        Snackbar snackbarMake = Snackbar.make(view, charSequence, i);
        FontApplier.apply(snackbarMake.getView());
        return snackbarMake;
    }

    @NonNull
    public static Snackbar make(View view, int i, int i2) {
        return make(view, view.getResources().getText(i), i2);
    }
}
