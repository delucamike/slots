package com.helpshift.conversation.activeconversation.message;

/* JADX INFO: loaded from: classes.dex */
public class SystemRedactedConversationMessageDM extends SystemMessageDM {
    public int contiguousRedactedConversationsCount;

    public SystemRedactedConversationMessageDM(String str, long j, int i) {
        super("", str, j, MessageType.SYSTEM_CONVERSATION_REDACTED);
        this.contiguousRedactedConversationsCount = i;
    }
}
