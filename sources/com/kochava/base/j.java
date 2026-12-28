package com.kochava.base;

import android.support.annotation.NonNull;

/* JADX INFO: loaded from: classes.dex */
final class j extends i {
    private final boolean b;

    j(@NonNull h hVar, boolean z) {
        super(hVar, true);
        this.b = z;
    }

    @Override // java.lang.Runnable
    public final void run() {
        String str;
        String str2;
        Object[] objArr;
        Tracker.a(4, "TAL", "run", new Object[0]);
        Boolean boolB = d.b(this.a.d.c("app_limit_tracking"));
        boolean zA = d.a(Boolean.valueOf(this.b), boolB);
        Tracker.a(5, "TAL", "run", "cachedAppLimitAdTracking: " + boolB, "isEqual: " + zA);
        if (boolB == null || !zA) {
            this.a.d.a("app_limit_tracking", (Object) Boolean.valueOf(this.b));
            this.a.d.a("app_limit_trackingupd", (Object) true);
            if (s.a((i) this, false) && this.a.i.k()) {
                k();
            }
            str = "TAL";
            str2 = "run";
            objArr = new Object[]{"Complete"};
        } else {
            str = "TAL";
            str2 = "run";
            objArr = new Object[]{"Skip"};
        }
        Tracker.a(4, str, str2, objArr);
    }
}
