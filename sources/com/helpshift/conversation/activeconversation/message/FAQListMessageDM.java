package com.helpshift.conversation.activeconversation.message;

import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.analytics.AnalyticsEventKey;
import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.network.FailedAPICallNetworkDecorator;
import com.helpshift.common.domain.network.GuardOKNetwork;
import com.helpshift.common.domain.network.IdempotentNetwork;
import com.helpshift.common.domain.network.NetworkDataRequestUtil;
import com.helpshift.common.domain.network.POSTNetwork;
import com.helpshift.common.domain.network.TSCorrectedNetwork;
import com.helpshift.common.exception.NetworkException;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.common.platform.network.RequestData;
import com.helpshift.conversation.activeconversation.ConversationServerInfo;
import java.util.HashMap;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class FAQListMessageDM extends AdminMessageDM {
    public List<FAQ> faqs;
    public boolean isSuggestionsReadEventSent;
    public String suggestionsReadFAQPublishId;

    FAQListMessageDM(String str, String str2, String str3, long j, String str4, List<FAQ> list, MessageType messageType) {
        super(str, str2, str3, j, str4, messageType);
        this.isSuggestionsReadEventSent = false;
        this.suggestionsReadFAQPublishId = "";
        this.faqs = list;
    }

    public FAQListMessageDM(String str, String str2, String str3, long j, String str4, List<FAQ> list) {
        super(str, str2, str3, j, str4, MessageType.FAQ_LIST);
        this.isSuggestionsReadEventSent = false;
        this.suggestionsReadFAQPublishId = "";
        this.faqs = list;
    }

    public FAQListMessageDM(String str, String str2, String str3, long j, String str4, List<FAQ> list, boolean z, String str5) {
        super(str, str2, str3, j, str4, MessageType.FAQ_LIST);
        this.isSuggestionsReadEventSent = false;
        this.suggestionsReadFAQPublishId = "";
        this.faqs = list;
        this.isSuggestionsReadEventSent = z;
        this.suggestionsReadFAQPublishId = str5;
    }

    public FAQListMessageDM(FAQListMessageWithOptionInputDM fAQListMessageWithOptionInputDM) {
        super(fAQListMessageWithOptionInputDM.serverId, fAQListMessageWithOptionInputDM.body, fAQListMessageWithOptionInputDM.getCreatedAt(), fAQListMessageWithOptionInputDM.getEpochCreatedAtTime(), fAQListMessageWithOptionInputDM.authorName, MessageType.FAQ_LIST);
        this.isSuggestionsReadEventSent = false;
        this.suggestionsReadFAQPublishId = "";
        this.faqs = fAQListMessageWithOptionInputDM.faqs;
        this.shouldShowAgentNameForConversation = fAQListMessageWithOptionInputDM.shouldShowAgentNameForConversation;
        this.conversationLocalId = fAQListMessageWithOptionInputDM.conversationLocalId;
    }

    @Override // com.helpshift.conversation.activeconversation.message.MessageDM
    public void merge(MessageDM messageDM) {
        super.merge(messageDM);
        if (messageDM instanceof FAQListMessageDM) {
            this.faqs = ((FAQListMessageDM) messageDM).faqs;
        }
    }

    public void handleSuggestionClick(ConversationServerInfo conversationServerInfo, UserDM userDM, String str, String str2) {
        if (StringUtils.isEmpty(this.suggestionsReadFAQPublishId)) {
            if (StringUtils.isEmpty(this.suggestionsReadFAQPublishId)) {
                this.suggestionsReadFAQPublishId = str2;
                this.platform.getConversationDAO().insertOrUpdateMessage(this);
            }
            if (isSuggestionsReadEventPending()) {
                sendSuggestionReadEvent(conversationServerInfo, userDM);
            }
        }
    }

    public void sendSuggestionReadEvent(ConversationServerInfo conversationServerInfo, UserDM userDM) {
        if (StringUtils.isEmpty(this.suggestionsReadFAQPublishId)) {
            return;
        }
        HashMap<String, String> userRequestData = NetworkDataRequestUtil.getUserRequestData(userDM);
        if (conversationServerInfo.isInPreIssueMode()) {
            userRequestData.put(AnalyticsEventKey.PREISSUE_ID, conversationServerInfo.getPreIssueId());
        } else {
            userRequestData.put(AnalyticsEventKey.ISSUE_ID, conversationServerInfo.getIssueId());
        }
        userRequestData.put("message_id", this.serverId);
        userRequestData.put("faq_publish_id", this.suggestionsReadFAQPublishId);
        try {
            new GuardOKNetwork(new FailedAPICallNetworkDecorator(new TSCorrectedNetwork(new IdempotentNetwork(new POSTNetwork("/faqs_suggestion_read/", this.domain, this.platform), this.platform, getIdempotentPolicy(), "/faqs_suggestion_read/", this.serverId), this.platform))).makeRequest(new RequestData(userRequestData));
            markSuggestionsReadEventAsSent();
        } catch (RootAPIException e) {
            if (e.exceptionType == NetworkException.NON_RETRIABLE) {
                markSuggestionsReadEventAsSent();
                return;
            }
            throw e;
        }
    }

    public boolean isSuggestionsReadEventPending() {
        return !this.isSuggestionsReadEventSent;
    }

    private void markSuggestionsReadEventAsSent() {
        this.isSuggestionsReadEventSent = true;
        this.platform.getConversationDAO().insertOrUpdateMessage(this);
    }

    public static final class FAQ {
        public final String language;
        public final String publishId;
        public final String title;

        public FAQ(String str, String str2, String str3) {
            this.title = str;
            this.publishId = str2;
            this.language = str3;
        }
    }
}
