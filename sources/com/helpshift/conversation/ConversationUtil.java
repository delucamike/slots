package com.helpshift.conversation;

import com.helpshift.common.ListUtils;
import com.helpshift.conversation.activeconversation.message.MessageDM;
import com.helpshift.conversation.activeconversation.message.MessageType;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dao.ConversationDAO;
import com.helpshift.conversation.dto.IssueState;
import java.util.Collection;
import java.util.Collections;
import java.util.Comparator;
import java.util.Iterator;
import java.util.List;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class ConversationUtil {
    private static Comparator<Conversation> conversationComparator;
    private static Comparator<MessageDM> messageDMComparator;

    /* JADX INFO: Access modifiers changed from: private */
    public static int compareEpochTime(long j, long j2) {
        if (j > j2) {
            return 1;
        }
        return j < j2 ? -1 : 0;
    }

    private static void checkAndUpdateCachedConversationComparator() {
        if (conversationComparator == null) {
            conversationComparator = new Comparator<Conversation>() { // from class: com.helpshift.conversation.ConversationUtil.1
                @Override // java.util.Comparator
                public int compare(Conversation conversation, Conversation conversation2) {
                    return ConversationUtil.compareEpochTime(conversation.getEpochCreatedAtTime(), conversation2.getEpochCreatedAtTime());
                }
            };
        }
    }

    public static void sortConversationsBasedOnCreatedAt(List<Conversation> list) {
        checkAndUpdateCachedConversationComparator();
        Collections.sort(list, conversationComparator);
    }

    public static Conversation getLastConversationBasedOnCreatedAt(Collection<Conversation> collection) {
        checkAndUpdateCachedConversationComparator();
        return (Conversation) Collections.max(collection, conversationComparator);
    }

    public static void sortMessagesBasedOnCreatedAt(List<MessageDM> list) {
        if (messageDMComparator == null) {
            messageDMComparator = new Comparator<MessageDM>() { // from class: com.helpshift.conversation.ConversationUtil.2
                @Override // java.util.Comparator
                public int compare(MessageDM messageDM, MessageDM messageDM2) {
                    return ConversationUtil.compareEpochTime(messageDM.getEpochCreatedAtTime(), messageDM2.getEpochCreatedAtTime());
                }
            };
        }
        Collections.sort(list, messageDMComparator);
    }

    public static int getUserMessageCountForConversationLocalId(ConversationDAO conversationDAO, Long l) {
        Integer num;
        if (l == null || (num = getUserMessageCountForConversationLocalIds(conversationDAO, Collections.singletonList(l)).get(l)) == null) {
            return 0;
        }
        return num.intValue();
    }

    public static Map<Long, Integer> getUserMessageCountForConversationLocalIds(ConversationDAO conversationDAO, List<Long> list) {
        return conversationDAO.getMessagesCountForConversations(list, new String[]{MessageType.USER_TEXT.getValue(), MessageType.ACCEPTED_APP_REVIEW.getValue(), MessageType.SCREENSHOT.getValue(), MessageType.USER_RESP_FOR_TEXT_INPUT.getValue(), MessageType.USER_RESP_FOR_OPTION_INPUT.getValue()});
    }

    public static boolean isInProgressState(IssueState issueState) {
        return issueState == IssueState.NEW || issueState == IssueState.NEW_FOR_AGENT || issueState == IssueState.AGENT_REPLIED || issueState == IssueState.WAITING_FOR_AGENT || issueState == IssueState.PENDING_REASSIGNMENT || issueState == IssueState.COMPLETED_ISSUE_CREATED;
    }

    public static boolean shouldPollActivelyForConversations(List<Conversation> list) {
        if (ListUtils.isEmpty(list)) {
            return false;
        }
        Iterator<Conversation> it = list.iterator();
        while (it.hasNext()) {
            if (it.next().isIssueInProgress()) {
                return true;
            }
        }
        return false;
    }
}
