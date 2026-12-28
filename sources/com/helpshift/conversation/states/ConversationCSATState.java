package com.helpshift.conversation.states;

/* JADX INFO: loaded from: classes.dex */
public enum ConversationCSATState {
    NONE(0),
    SUBMITTED_NOT_SYNCED(1),
    SUBMITTED_SYNCED(2);

    private final int value;

    ConversationCSATState(int i) {
        this.value = i;
    }

    /* JADX WARN: Code duplicated, block: B:10:0x0015  */
    /* JADX WARN: Code duplicated, block: B:14:? A[RETURN, SYNTHETIC] */
    public static ConversationCSATState fromInt(int i) {
        for (ConversationCSATState conversationCSATState : values()) {
            if (conversationCSATState.value == i) {
                if (conversationCSATState == null) {
                    return NONE;
                }
                return conversationCSATState;
            }
        }
        conversationCSATState = null;
        if (conversationCSATState == null) {
            return NONE;
        }
        return conversationCSATState;
    }

    public int getValue() {
        return this.value;
    }
}
