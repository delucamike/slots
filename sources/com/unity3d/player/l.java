package com.unity3d.player;

/* JADX INFO: loaded from: classes.dex */
final class l {
    private static boolean a = false;
    private boolean b = !h.c;
    private boolean c = false;
    private boolean d = false;
    private boolean e = true;

    l() {
    }

    static void a() {
        a = true;
    }

    static void b() {
        a = false;
    }

    static boolean c() {
        return a;
    }

    final void a(boolean z) {
        this.c = z;
    }

    final void b(boolean z) {
        this.e = z;
    }

    final void c(boolean z) {
        this.d = z;
    }

    final void d() {
        this.b = true;
    }

    final boolean e() {
        return this.e;
    }

    final boolean f() {
        return a && this.c && this.b && !this.e && !this.d;
    }

    final boolean g() {
        return this.d;
    }

    public final String toString() {
        return super.toString();
    }
}
