package com.helpshift.conversation.loaders;

import com.helpshift.common.ListUtils;
import com.helpshift.common.StringUtils;
import com.helpshift.common.util.HSDateFormatSpec;
import com.helpshift.conversation.ConversationUtil;
import com.helpshift.conversation.activeconversation.message.MessageDM;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dao.ConversationDAO;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public abstract class ConversationDBLoader {
    protected ConversationDAO conversationDAO;
    private boolean hasMoreMessages = true;

    int compareEpochTime(long j, long j2) {
        if (j > j2) {
            return 1;
        }
        return j < j2 ? -1 : 0;
    }

    public abstract List<Conversation> fetchMessages(String str, String str2, long j);

    protected ConversationDBLoader(ConversationDAO conversationDAO) {
        this.conversationDAO = conversationDAO;
    }

    public boolean hasMoreMessages() {
        return this.hasMoreMessages;
    }

    public void setHasMoreMessages(boolean z) {
        this.hasMoreMessages = z;
    }

    List<MessageDM> filterMessages(String str, long j, List<MessageDM> list) {
        List<MessageDM> arrayList;
        if (ListUtils.isEmpty(list) || j < 1) {
            return new ArrayList();
        }
        ConversationUtil.sortMessagesBasedOnCreatedAt(list);
        if (StringUtils.isEmpty(str)) {
            arrayList = list;
        } else {
            long jConvertToEpochTime = HSDateFormatSpec.convertToEpochTime(str);
            arrayList = new ArrayList<>();
            for (MessageDM messageDM : list) {
                if (jConvertToEpochTime <= messageDM.getEpochCreatedAtTime()) {
                    break;
                }
                arrayList.add(messageDM);
            }
            if (ListUtils.isEmpty(arrayList)) {
                return new ArrayList();
            }
        }
        int size = arrayList.size();
        return arrayList.subList(Math.max(0, (int) (((long) size) - j)), size);
    }
}
