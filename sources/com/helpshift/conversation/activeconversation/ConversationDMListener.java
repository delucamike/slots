package com.helpshift.conversation.activeconversation;

import com.helpshift.conversation.dto.IssueState;

/* JADX INFO: loaded from: classes.dex */
public interface ConversationDMListener {
    void onIssueStatusChange(IssueState issueState);
}
