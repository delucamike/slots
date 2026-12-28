package com.helpshift.conversation.activeconversation.message;

/* JADX INFO: loaded from: classes.dex */
public class SystemMessageDM extends MessageDM {
    @Override // com.helpshift.conversation.activeconversation.message.MessageDM
    public boolean isUISupportedMessage() {
        return true;
    }

    SystemMessageDM(String str, String str2, long j, MessageType messageType) {
        super(str, str2, j, "mobile", false, messageType);
    }
}
