package com.helpshift.conversation.activeconversation.message;

/* JADX INFO: loaded from: classes.dex */
public class SystemPublishIdMessageDM extends SystemMessageDM {
    public boolean isFirstMessageInList;

    public SystemPublishIdMessageDM(String str, String str2, long j, boolean z) {
        super(str, str2, j, MessageType.SYSTEM_PUBLISH_ID);
        this.isFirstMessageInList = z;
    }
}
