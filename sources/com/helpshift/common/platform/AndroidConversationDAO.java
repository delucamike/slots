package com.helpshift.common.platform;

import android.content.Context;
import com.helpshift.common.conversation.ConversationDB;
import com.helpshift.conversation.activeconversation.ConversationUpdate;
import com.helpshift.conversation.activeconversation.message.MessageDM;
import com.helpshift.conversation.activeconversation.message.MessageType;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dao.ConversationDAO;
import com.helpshift.conversation.dao.FAQSuggestionsDAO;
import com.helpshift.support.Faq;
import com.helpshift.util.HSLogger;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.UUID;

/* JADX INFO: loaded from: classes.dex */
class AndroidConversationDAO implements ConversationDAO, FAQSuggestionsDAO {
    private final String TAG = "Helpshift_CnDAO";
    private final ConversationDB conversationDB;

    AndroidConversationDAO(Context context) {
        this.conversationDB = ConversationDB.getInstance(context);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void dropAndCreateDatabase() {
        this.conversationDB.dropAndCreateDatabase();
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized Conversation readConversationWithoutMessages(String str) {
        return this.conversationDB.readConversationWithServerId(str);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized Conversation readPreConversationWithoutMessages(String str) {
        return this.conversationDB.readPreConversationWithServerId(str);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public Conversation readConversationWithoutMessages(Long l) {
        return this.conversationDB.readConversationWithLocalId(l);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized Conversation readConversation(long j) {
        Conversation conversationWithLocalId = this.conversationDB.readConversationWithLocalId(Long.valueOf(j));
        if (conversationWithLocalId == null) {
            return null;
        }
        conversationWithLocalId.setMessageDMs(this.conversationDB.readMessages(j));
        return conversationWithLocalId;
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized void deleteConversation(long j) {
        if (j != 0) {
            this.conversationDB.deleteConversationWithLocalId(j);
        }
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized List<Conversation> readConversationsWithoutMessages(long j) {
        return this.conversationDB.readConversationsWithLocalId(j);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized void insertPreIssueConversation(Conversation conversation) {
        if (conversation.localUUID == null) {
            conversation.localUUID = UUID.randomUUID().toString();
        }
        long jInsertConversation = this.conversationDB.insertConversation(conversation);
        if (jInsertConversation != -1) {
            conversation.setLocalId(jInsertConversation);
        }
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized Map<Long, Integer> getMessagesCountForConversations(List<Long> list) {
        return this.conversationDB.getMessagesCountForConversations(list, null);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized Map<Long, Integer> getMessagesCountForConversations(List<Long> list, String[] strArr) {
        return this.conversationDB.getMessagesCountForConversations(list, strArr);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized List<MessageDM> readMessages(long j) {
        return this.conversationDB.readMessages(j);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public List<MessageDM> readMessages(long j, MessageType messageType) {
        return this.conversationDB.readMessages(j, messageType);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public List<MessageDM> readMessagesForConversations(List<Long> list) {
        return this.conversationDB.readMessagesForConversations(list);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public MessageDM readMessage(String str) {
        return this.conversationDB.readMessageWithServerId(str);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized void insertOrUpdateMessage(MessageDM messageDM) {
        Long l = messageDM.localId;
        String str = messageDM.serverId;
        if (l == null && str == null) {
            long jInsertMessage = this.conversationDB.insertMessage(messageDM);
            if (jInsertMessage != -1) {
                messageDM.localId = Long.valueOf(jInsertMessage);
            }
        } else if (l == null && str != null) {
            MessageDM messageWithServerId = this.conversationDB.readMessageWithServerId(str);
            if (messageWithServerId == null) {
                long jInsertMessage2 = this.conversationDB.insertMessage(messageDM);
                if (jInsertMessage2 != -1) {
                    messageDM.localId = Long.valueOf(jInsertMessage2);
                }
            } else {
                messageDM.localId = messageWithServerId.localId;
                this.conversationDB.updateMessage(messageDM);
            }
        } else if (this.conversationDB.readMessageWithLocalId(l) == null) {
            long jInsertMessage3 = this.conversationDB.insertMessage(messageDM);
            if (jInsertMessage3 != -1) {
                messageDM.localId = Long.valueOf(jInsertMessage3);
            }
        } else {
            this.conversationDB.updateMessage(messageDM);
        }
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public synchronized void insertOrUpdateMessages(List<MessageDM> list) {
        if (list.size() == 0) {
            return;
        }
        ArrayList arrayList = new ArrayList();
        ArrayList arrayList2 = new ArrayList();
        for (MessageDM messageDM : list) {
            Long l = messageDM.localId;
            String str = messageDM.serverId;
            if (l == null && str == null) {
                arrayList.add(messageDM);
            } else if (l == null && str != null) {
                MessageDM messageWithServerId = this.conversationDB.readMessageWithServerId(str);
                if (messageWithServerId == null) {
                    arrayList.add(messageDM);
                } else {
                    messageDM.localId = messageWithServerId.localId;
                    arrayList2.add(messageDM);
                }
            } else if (this.conversationDB.readMessageWithLocalId(l) == null) {
                arrayList.add(messageDM);
            } else {
                arrayList2.add(messageDM);
            }
        }
        List<Long> listInsertMessages = this.conversationDB.insertMessages(arrayList);
        for (int i = 0; i < arrayList.size(); i++) {
            long jLongValue = listInsertMessages.get(i).longValue();
            if (jLongValue != -1) {
                ((MessageDM) arrayList.get(i)).localId = Long.valueOf(jLongValue);
            }
        }
        this.conversationDB.updateMessages(arrayList2);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void insertConversation(Conversation conversation) {
        String str = conversation.serverId;
        String str2 = conversation.preConversationServerId;
        if (str == null && str2 == null) {
            return;
        }
        if (conversation.localUUID == null) {
            conversation.localUUID = UUID.randomUUID().toString();
        }
        long jInsertConversation = this.conversationDB.insertConversation(conversation);
        if (jInsertConversation != -1) {
            conversation.setLocalId(jInsertConversation);
        }
        insertOrUpdateMessages(conversation.messageDMs);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void updateConversation(Conversation conversation) {
        String str = conversation.serverId;
        String str2 = conversation.preConversationServerId;
        if (str == null && str2 == null) {
            return;
        }
        this.conversationDB.updateConversation(conversation);
        insertOrUpdateMessages(conversation.messageDMs);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void updateLastUserActivityTimeInConversation(Long l, long j) {
        if (l == null) {
            HSLogger.e("Helpshift_CnDAO", "Trying to update last user activity time but localId is null");
        } else {
            this.conversationDB.updateLastUserActivityTimeInConversation(l, j);
        }
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void updateConversationWithoutMessages(Conversation conversation) {
        this.conversationDB.updateConversation(conversation);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void insertConversations(List<Conversation> list) {
        if (list.size() == 0) {
            return;
        }
        for (Conversation conversation : list) {
            if (conversation.localUUID == null) {
                conversation.localUUID = UUID.randomUUID().toString();
            }
        }
        List<Long> listInsertConversations = this.conversationDB.insertConversations(list);
        HashSet hashSet = new HashSet();
        for (int i = 0; i < list.size(); i++) {
            long jLongValue = listInsertConversations.get(i).longValue();
            Conversation conversation2 = list.get(i);
            if (jLongValue == -1) {
                hashSet.add(conversation2);
            } else {
                conversation2.setLocalId(jLongValue);
            }
        }
        ArrayList arrayList = new ArrayList();
        for (Conversation conversation3 : list) {
            if (!hashSet.contains(conversation3)) {
                arrayList.addAll(conversation3.messageDMs);
            }
        }
        insertOrUpdateMessages(arrayList);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void updateConversations(List<Conversation> list, Map<Long, ConversationUpdate> map) {
        if (list.size() == 0) {
            return;
        }
        this.conversationDB.updateConversations(list);
        ArrayList arrayList = new ArrayList();
        ArrayList arrayList2 = new ArrayList();
        for (Conversation conversation : list) {
            if (map.containsKey(conversation.localId)) {
                ConversationUpdate conversationUpdate = map.get(conversation.localId);
                arrayList.addAll(conversationUpdate.newMessageDMs);
                arrayList2.addAll(conversationUpdate.updatedMessageDMs);
            }
        }
        List<Long> listInsertMessages = this.conversationDB.insertMessages(arrayList);
        for (int i = 0; i < arrayList.size(); i++) {
            long jLongValue = listInsertMessages.get(i).longValue();
            if (jLongValue != -1) {
                ((MessageDM) arrayList.get(i)).localId = Long.valueOf(jLongValue);
            }
        }
        this.conversationDB.updateMessages(arrayList2);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public void deleteConversations(long j) {
        if (j > 0) {
            this.conversationDB.deleteConversations(j);
        }
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public String getOldestMessageCursor(long j) {
        return this.conversationDB.getOldestMessageCursor(j);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public Long getOldestConversationCreatedAtTime(long j) {
        return this.conversationDB.getOldestConversationEpochCreatedAtTime(j);
    }

    @Override // com.helpshift.conversation.dao.ConversationDAO
    public boolean deleteMessagesForConversation(long j) {
        return this.conversationDB.deleteMessagesForConversation(j);
    }

    @Override // com.helpshift.conversation.dao.FAQSuggestionsDAO
    public Object getFAQ(String str, String str2) {
        return this.conversationDB.getAdminFAQSuggestion(str, str2);
    }

    @Override // com.helpshift.conversation.dao.FAQSuggestionsDAO
    public void insertOrUpdateFAQ(Object obj) {
        this.conversationDB.insertOrUpdateAdminFAQSuggestion((Faq) obj);
    }

    @Override // com.helpshift.conversation.dao.FAQSuggestionsDAO
    public void removeFAQ(String str, String str2) {
        this.conversationDB.removeAdminFAQSuggestion(str, str2);
    }
}
