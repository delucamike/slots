package com.helpshift.conversation;

import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.F;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.conversation.activeconversation.ConversationManager;
import com.helpshift.conversation.activeconversation.ViewableConversation;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.domainmodel.ConversationController;
import com.helpshift.util.HSLogger;
import java.lang.ref.WeakReference;

/* JADX INFO: loaded from: classes.dex */
public class CreatePreIssueDM extends F {
    private static final String TAG = "Helpshift_CrtePreIsue";
    private final ConversationController conversationController;
    private final ConversationManager conversationManager;
    private final String greetingMessage;
    private WeakReference<ConversationController.StartNewConversationListener> listener;
    private final String userMessage;
    private final ViewableConversation viewableConversation;

    public CreatePreIssueDM(ConversationController conversationController, ConversationManager conversationManager, ViewableConversation viewableConversation, ConversationController.StartNewConversationListener startNewConversationListener, String str, String str2) {
        this.viewableConversation = viewableConversation;
        this.conversationController = conversationController;
        this.conversationManager = conversationManager;
        this.listener = new WeakReference<>(startNewConversationListener);
        this.greetingMessage = str;
        this.userMessage = str2;
    }

    @Override // com.helpshift.common.domain.F
    public void f() {
        Conversation activeConversation = this.viewableConversation.getActiveConversation();
        try {
            if (this.conversationManager.isSynced(activeConversation)) {
                return;
            }
            HSLogger.d(TAG, "Filing preissue with backend.");
            this.conversationController.createPreIssueNetwork(activeConversation, this.greetingMessage, this.userMessage);
            this.conversationController.conversationManager.updateLastUserActivityTime(activeConversation, System.currentTimeMillis());
            if (this.listener.get() != null) {
                this.listener.get().onCreateConversationSuccess(activeConversation.localId.longValue());
            }
        } catch (RootAPIException e) {
            HSLogger.e(TAG, "Error filing a pre-issue", e);
            if (this.listener.get() == null || !StringUtils.isEmpty(activeConversation.getPreIssueId())) {
                return;
            }
            this.listener.get().onCreateConversationFailure(e);
        }
    }

    public void setListener(ConversationController.StartNewConversationListener startNewConversationListener) {
        this.listener = new WeakReference<>(startNewConversationListener);
    }
}
