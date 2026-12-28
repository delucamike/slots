package com.helpshift.widget;

/* JADX INFO: loaded from: classes.dex */
public class MutableReplyFieldViewState extends ReplyFieldViewState {
    MutableReplyFieldViewState() {
    }

    public void clearReplyText() {
        this.replyText = "";
        notifyChange(this);
    }

    public void setReplyText(String str) {
        if (str == null || str.equals(this.replyText)) {
            return;
        }
        this.replyText = str;
        notifyChange(this);
    }
}
