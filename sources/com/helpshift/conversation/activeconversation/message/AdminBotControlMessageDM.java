package com.helpshift.conversation.activeconversation.message;

/* JADX INFO: loaded from: classes.dex */
public class AdminBotControlMessageDM extends AdminMessageDM {
    public String actionType;
    public String botInfo;
    public boolean hasNextBot;

    @Override // com.helpshift.conversation.activeconversation.message.AdminMessageDM, com.helpshift.conversation.activeconversation.message.MessageDM
    public boolean isUISupportedMessage() {
        return false;
    }

    public AdminBotControlMessageDM(String str, String str2, String str3, long j, String str4, String str5, String str6) {
        super(str, str2, str3, j, str4, MessageType.ADMIN_BOT_CONTROL);
        this.actionType = str5;
        this.botInfo = str6;
    }

    @Override // com.helpshift.conversation.activeconversation.message.MessageDM
    public void merge(MessageDM messageDM) {
        super.merge(messageDM);
        if (messageDM instanceof AdminBotControlMessageDM) {
            AdminBotControlMessageDM adminBotControlMessageDM = (AdminBotControlMessageDM) messageDM;
            this.actionType = adminBotControlMessageDM.actionType;
            this.botInfo = adminBotControlMessageDM.botInfo;
        }
    }
}
