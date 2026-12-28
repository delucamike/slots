package com.kochava.base;

import android.support.annotation.NonNull;
import com.helpshift.support.search.storage.TableSearchToken;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class p extends i {

    @NonNull
    private final String b;
    private final boolean c;
    private final boolean d;

    p(@NonNull h hVar, @NonNull String str, boolean z, boolean z2) {
        super(hVar, true);
        this.b = str;
        this.c = z;
        this.d = z2;
    }

    /* JADX WARN: Code duplicated, block: B:11:0x004e  */
    /* JADX WARN: Code duplicated, block: B:13:0x0085  */
    /* JADX WARN: Code duplicated, block: B:14:0x0090  */
    /* JADX WARN: Code duplicated, block: B:21:0x00b3  */
    /* JADX WARN: Code duplicated, block: B:22:0x00b6  */
    /* JADX WARN: Code duplicated, block: B:25:0x00d9  */
    @Override // java.lang.Runnable
    public final void run() {
        int i;
        String str;
        String str2;
        Object[] objArr;
        Tracker.a(4, "TPT", "run", new Object[0]);
        if (this.d) {
            this.a.d.a("push_token", (Object) this.b);
            this.a.d.a("push_token_enable", (Object) Boolean.valueOf(this.c));
            this.a.d.a("push_token_sent", (Object) false);
            if (d.a(this.a.d.c("push"), false)) {
                JSONObject jSONObject = new JSONObject();
                JSONObject jSONObject2 = new JSONObject();
                jSONObject2.put(TableSearchToken.COLUMN_TOKEN, this.b);
                if (this.c) {
                    i = 9;
                } else {
                    i = 10;
                }
                a(i, jSONObject, jSONObject2);
                this.a.d.c(jSONObject);
                this.a.d.a("push_token_sent", (Object) true);
                if (this.a.i.k()) {
                    k();
                }
                str = "TPT";
                str2 = "run";
                objArr = new Object[]{"Complete"};
            } else {
                str = "TPT";
                str2 = "run";
                objArr = new Object[]{"Push Disabled: Skip"};
            }
        } else {
            String strA = d.a(this.a.d.c("push_token"));
            Boolean boolB = d.b(this.a.d.c("push_token_enable"));
            if (d.a((Object) this.b, (Object) strA) && d.a(Boolean.valueOf(this.c), boolB)) {
                str = "TPT";
                str2 = "run";
                objArr = new Object[]{"Skip"};
            } else {
                this.a.d.a("push_token", (Object) this.b);
                this.a.d.a("push_token_enable", (Object) Boolean.valueOf(this.c));
                this.a.d.a("push_token_sent", (Object) false);
                if (d.a(this.a.d.c("push"), false)) {
                    str = "TPT";
                    str2 = "run";
                    objArr = new Object[]{"Push Disabled: Skip"};
                } else {
                    JSONObject jSONObject3 = new JSONObject();
                    JSONObject jSONObject4 = new JSONObject();
                    try {
                        jSONObject4.put(TableSearchToken.COLUMN_TOKEN, this.b);
                    } catch (JSONException e) {
                        Tracker.a(2, "TPT", "run", e);
                    }
                    if (this.c) {
                        i = 9;
                    } else {
                        i = 10;
                    }
                    a(i, jSONObject3, jSONObject4);
                    this.a.d.c(jSONObject3);
                    this.a.d.a("push_token_sent", (Object) true);
                    if (this.a.i.k()) {
                        k();
                    }
                    str = "TPT";
                    str2 = "run";
                    objArr = new Object[]{"Complete"};
                }
            }
        }
        Tracker.a(4, str, str2, objArr);
    }
}
