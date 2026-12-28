package com.helpshift.conversation.activeconversation.message;

import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.analytics.AnalyticsEventType;
import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.network.NetworkDataRequestUtil;
import com.helpshift.common.exception.NetworkException;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.common.platform.network.RequestData;
import com.helpshift.common.platform.network.Response;
import com.helpshift.conversation.activeconversation.ConversationServerInfo;
import java.text.ParseException;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class UserMessageDM extends MessageDM {
    private UserMessageState state;

    protected String getMessageTypeForRequest() {
        return "txt";
    }

    public String getReferredMessageId() {
        return "";
    }

    @Override // com.helpshift.conversation.activeconversation.message.MessageDM
    public boolean isUISupportedMessage() {
        return true;
    }

    public UserMessageDM(String str, String str2, long j, String str3) {
        super(str, str2, j, str3, false, MessageType.USER_TEXT);
    }

    public UserMessageDM(String str, String str2, long j, String str3, MessageType messageType) {
        super(str, str2, j, str3, false, messageType);
    }

    protected Map<String, String> getData() throws ParseException {
        return new HashMap();
    }

    public void send(UserDM userDM, ConversationServerInfo conversationServerInfo) {
        String issueSendMessageRoute;
        if (this.state == UserMessageState.SENDING || this.state == UserMessageState.SENT || this.state == UserMessageState.UNSENT_NOT_RETRYABLE) {
            return;
        }
        setState(UserMessageState.SENDING);
        if (conversationServerInfo.isInPreIssueMode()) {
            issueSendMessageRoute = getPreIssueSendMessageRoute(conversationServerInfo);
        } else {
            issueSendMessageRoute = getIssueSendMessageRoute(conversationServerInfo);
        }
        try {
            try {
                try {
                    Map<String, String> data = getData();
                    data.putAll(NetworkDataRequestUtil.getUserRequestData(userDM));
                    data.put("body", this.body);
                    data.put("type", getMessageTypeForRequest());
                    data.put("refers", getReferredMessageId());
                    UserMessageDM response = parseResponse(getSendMessageNetwork(issueSendMessageRoute).makeRequest(new RequestData(data)));
                    this.state = UserMessageState.SENT;
                    merge(response);
                    this.serverId = response.serverId;
                    this.platform.getConversationDAO().insertOrUpdateMessage(this);
                    this.authorId = response.authorId;
                    notifyUpdated();
                    this.domain.getDelegate().userRepliedToConversation(this.body);
                    if (conversationServerInfo.isInPreIssueMode()) {
                        return;
                    }
                    HashMap map = new HashMap();
                    map.put("id", conversationServerInfo.getIssueId());
                    map.put("body", this.body);
                    map.put("type", "txt");
                    this.domain.getAnalyticsEventDM().pushEvent(AnalyticsEventType.MESSAGE_ADDED, map);
                } catch (ParseException e) {
                    setStateAsUnsentRetryable();
                    throw RootAPIException.wrap(e);
                }
            } catch (RootAPIException e2) {
                if (e2.exceptionType == NetworkException.INVALID_AUTH_TOKEN || e2.exceptionType == NetworkException.AUTH_TOKEN_NOT_PROVIDED) {
                    setStateAsUnsentRetryable();
                    this.domain.getAuthenticationFailureDM().notifyAuthenticationFailure(userDM, e2.exceptionType);
                } else if (e2.exceptionType != NetworkException.CONVERSATION_ARCHIVED && e2.exceptionType != NetworkException.USER_PRE_CONDITION_FAILED) {
                    setStateAsUnsentRetryable();
                }
                throw RootAPIException.wrap(e2);
            }
        } catch (Throwable th) {
            if (!conversationServerInfo.isInPreIssueMode()) {
                HashMap map2 = new HashMap();
                map2.put("id", conversationServerInfo.getIssueId());
                map2.put("body", this.body);
                map2.put("type", "txt");
                this.domain.getAnalyticsEventDM().pushEvent(AnalyticsEventType.MESSAGE_ADDED, map2);
            }
            throw th;
        }
    }

    protected UserMessageDM parseResponse(Response response) {
        return this.platform.getResponseParser().parseReadableUserMessage(response.responseString);
    }

    private void setStateAsUnsentRetryable() {
        if (StringUtils.isEmpty(this.serverId)) {
            setState(UserMessageState.UNSENT_RETRYABLE);
        }
    }

    public void updateState(boolean z) {
        if (StringUtils.isEmpty(this.serverId)) {
            if (this.state == UserMessageState.SENDING) {
                return;
            }
            if (z) {
                setState(UserMessageState.UNSENT_RETRYABLE);
                return;
            } else {
                setState(UserMessageState.UNSENT_NOT_RETRYABLE);
                return;
            }
        }
        setState(UserMessageState.SENT);
    }

    public UserMessageState getState() {
        return this.state;
    }

    public void setState(UserMessageState userMessageState) {
        UserMessageState userMessageState2 = this.state;
        this.state = userMessageState;
        if (userMessageState2 != this.state) {
            notifyUpdated();
        }
    }
}
