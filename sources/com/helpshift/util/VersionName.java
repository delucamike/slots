package com.helpshift.util;

import android.support.annotation.NonNull;

/* JADX INFO: loaded from: classes.dex */
public class VersionName implements Comparable<VersionName> {

    @NonNull
    public final int[] numbers;

    public VersionName(@NonNull String str) {
        String[] strArrSplit = str.split("-")[0].split("\\.");
        this.numbers = new int[strArrSplit.length];
        for (int i = 0; i < strArrSplit.length; i++) {
            this.numbers[i] = Integer.valueOf(strArrSplit[i]).intValue();
        }
    }

    @Override // java.lang.Comparable
    public int compareTo(@NonNull VersionName versionName) {
        int iMax = Math.max(this.numbers.length, versionName.numbers.length);
        int i = 0;
        while (i < iMax) {
            int i2 = i < this.numbers.length ? this.numbers[i] : 0;
            int i3 = i < versionName.numbers.length ? versionName.numbers[i] : 0;
            if (i2 != i3) {
                return i2 < i3 ? -1 : 1;
            }
            i++;
        }
        return 0;
    }

    public boolean isGreaterThanOrEqualTo(VersionName versionName) {
        int iCompareTo = compareTo(versionName);
        return iCompareTo == 1 || iCompareTo == 0;
    }

    public boolean isLessThanOrEqualTo(VersionName versionName) {
        int iCompareTo = compareTo(versionName);
        return iCompareTo == -1 || iCompareTo == 0;
    }
}
