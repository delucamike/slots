package com.helpshift.conversation.activeconversation.message;

import com.helpshift.common.platform.network.Response;
import com.helpshift.conversation.activeconversation.message.input.OptionInput;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class UserResponseMessageForOptionInput extends UserMessageDM {
    public String botInfo;
    public String optionData;
    private String referredMessageId;
    public MessageType referredMessageType;
    public boolean skipped;

    public UserResponseMessageForOptionInput(String str, String str2, long j, String str3, String str4, boolean z, String str5, String str6, MessageType messageType) {
        super(str, str2, j, str3, MessageType.USER_RESP_FOR_OPTION_INPUT);
        this.botInfo = str4;
        this.skipped = z;
        this.optionData = str5;
        this.referredMessageId = str6;
        this.referredMessageType = messageType;
    }

    public UserResponseMessageForOptionInput(String str, String str2, long j, String str3, OptionInputMessageDM optionInputMessageDM, boolean z) {
        super(str, str2, j, str3, MessageType.USER_RESP_FOR_OPTION_INPUT);
        this.botInfo = optionInputMessageDM.input.botInfo;
        this.skipped = z;
        this.optionData = getSelectedOptionData(optionInputMessageDM.input.options);
        this.referredMessageId = optionInputMessageDM.serverId;
        this.referredMessageType = optionInputMessageDM.referredMessageType;
    }

    @Override // com.helpshift.conversation.activeconversation.message.MessageDM
    public void merge(MessageDM messageDM) {
        super.merge(messageDM);
        if (messageDM instanceof UserResponseMessageForOptionInput) {
            UserResponseMessageForOptionInput userResponseMessageForOptionInput = (UserResponseMessageForOptionInput) messageDM;
            this.botInfo = userResponseMessageForOptionInput.botInfo;
            this.skipped = userResponseMessageForOptionInput.skipped;
            this.optionData = userResponseMessageForOptionInput.optionData;
            this.referredMessageId = userResponseMessageForOptionInput.referredMessageId;
            this.referredMessageType = userResponseMessageForOptionInput.referredMessageType;
        }
    }

    @Override // com.helpshift.conversation.activeconversation.message.UserMessageDM
    protected Map<String, String> getData() {
        HashMap map = new HashMap();
        map.put("chatbot_info", this.botInfo);
        map.put("skipped", String.valueOf(this.skipped));
        if (!this.skipped) {
            map.put("option_data", this.optionData);
        }
        if (this.referredMessageType == MessageType.FAQ_LIST_WITH_OPTION_INPUT) {
            List<String> arrayList = new ArrayList<>();
            Object serializable = this.platform.getKVStore().getSerializable(FAQListMessageWithOptionInputDM.KEY_SUGGESTIONS_READ_FAQ_PREFIX + this.referredMessageId);
            if (serializable instanceof ArrayList) {
                arrayList = (List) serializable;
            }
            map.put("read_faqs", this.platform.getJsonifier().jsonifyListToJsonArray(arrayList).toString());
        }
        return map;
    }

    @Override // com.helpshift.conversation.activeconversation.message.UserMessageDM
    protected String getMessageTypeForRequest() {
        switch (this.referredMessageType) {
            case ADMIN_TEXT_WITH_OPTION_INPUT:
                return "rsp_txt_msg_with_option_input";
            case FAQ_LIST_WITH_OPTION_INPUT:
                return "rsp_faq_list_msg_with_option_input";
            default:
                return super.getMessageTypeForRequest();
        }
    }

    @Override // com.helpshift.conversation.activeconversation.message.UserMessageDM
    public String getReferredMessageId() {
        return this.referredMessageId;
    }

    private String getSelectedOptionData(List<OptionInput.Option> list) {
        for (OptionInput.Option option : list) {
            if (option.title.equals(this.body)) {
                return option.jsonData;
            }
        }
        return "{}";
    }

    @Override // com.helpshift.conversation.activeconversation.message.UserMessageDM
    protected UserMessageDM parseResponse(Response response) {
        return this.platform.getResponseParser().parseResponseMessageForOptionInput(response.responseString);
    }
}
