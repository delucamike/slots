package com.helpshift.views;

import android.R;
import android.app.Dialog;
import android.content.Context;
import android.graphics.Typeface;
import android.support.annotation.Nullable;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewTreeObserver;
import android.widget.TextView;
import com.helpshift.model.InfoModelFactory;
import com.helpshift.util.HSLogger;
import java.lang.ref.WeakReference;

/* JADX INFO: loaded from: classes.dex */
public final class FontApplier {
    public static final String TAG = "HS_FontApplier";
    private static Typeface typeface = null;
    private static boolean typefaceInitialisationTried = false;
    private static HSTypefaceSpan typefaceSpan;

    private FontApplier() {
    }

    public static void apply(TextView textView) {
        initTypeface(textView.getContext());
        if (typeface == null) {
            return;
        }
        textView.setTypeface(typeface);
    }

    public static void apply(Dialog dialog) {
        apply(dialog.findViewById(R.id.content));
    }

    public static void apply(View view) {
        initTypeface(view.getContext());
        if (typeface == null) {
            return;
        }
        view.getViewTreeObserver().addOnGlobalLayoutListener(new FontLayoutListener(view));
    }

    static void applyInternal(View view) {
        if (view instanceof TextView) {
            apply((TextView) view);
            return;
        }
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i = 0; i < viewGroup.getChildCount(); i++) {
                applyInternal(viewGroup.getChildAt(i));
            }
        }
    }

    @Nullable
    public static HSTypefaceSpan getTypefaceSpan() {
        if (typeface != null && typefaceSpan == null) {
            typefaceSpan = new HSTypefaceSpan(typeface);
        }
        return typefaceSpan;
    }

    @Nullable
    public static String getFontPath() {
        return InfoModelFactory.getInstance().appInfoModel.getFontPath();
    }

    private static void initTypeface(Context context) {
        String fontPath = getFontPath();
        if (fontPath == null || typeface != null || typefaceInitialisationTried) {
            return;
        }
        try {
            try {
                typeface = Typeface.createFromAsset(context.getAssets(), fontPath);
            } catch (Exception e) {
                HSLogger.e(TAG, "Typeface initialisation failed. Using default typeface. " + e.getMessage());
            }
        } finally {
            typefaceInitialisationTried = true;
        }
    }

    private static class FontLayoutListener implements ViewTreeObserver.OnGlobalLayoutListener {
        private final WeakReference<View> viewRef;

        public FontLayoutListener(View view) {
            this.viewRef = new WeakReference<>(view);
        }

        @Override // android.view.ViewTreeObserver.OnGlobalLayoutListener
        public void onGlobalLayout() {
            View view = this.viewRef.get();
            if (view == null) {
                return;
            }
            FontApplier.applyInternal(view);
        }
    }
}
