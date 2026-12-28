package com.helpshift.support.conversations;

import com.helpshift.conversation.dto.ImagePickerFile;
import com.helpshift.support.Faq;
import java.util.ArrayList;

/* JADX INFO: loaded from: classes.dex */
public interface NewConversationRouter {
    void exitNewConversationView();

    void onAuthenticationFailure();

    void showAttachmentPreviewScreenFromDraft(ImagePickerFile imagePickerFile);

    void showConversationScreen();

    void showSearchResultFragment(ArrayList<Faq> arrayList);
}
