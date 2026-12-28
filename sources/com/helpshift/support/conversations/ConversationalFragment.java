package com.helpshift.support.conversations;

import android.app.Dialog;
import android.app.DownloadManager;
import android.content.Context;
import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.support.annotation.Nullable;
import android.support.v4.app.DialogFragment;
import android.support.v4.app.Fragment;
import android.support.v4.content.ContextCompat;
import android.support.v7.widget.RecyclerView;
import android.view.ContextMenu;
import android.view.LayoutInflater;
import android.view.MenuItem;
import android.view.View;
import android.view.ViewGroup;
import android.view.Window;
import android.widget.ImageButton;
import com.helpshift.R;
import com.helpshift.analytics.AnalyticsEventKey;
import com.helpshift.analytics.AnalyticsEventType;
import com.helpshift.common.AutoRetryFailedEventDM;
import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.Domain;
import com.helpshift.common.platform.Device;
import com.helpshift.conversation.activeconversation.message.AdminAttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminImageAttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.AttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.MessageDM;
import com.helpshift.conversation.activeconversation.message.OptionInputMessageDM;
import com.helpshift.conversation.activeconversation.message.RequestAppReviewMessageDM;
import com.helpshift.conversation.activeconversation.message.RequestScreenshotMessageDM;
import com.helpshift.conversation.activeconversation.message.ScreenshotMessageDM;
import com.helpshift.conversation.activeconversation.message.input.OptionInput;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dto.ImagePickerFile;
import com.helpshift.conversation.viewmodel.ConversationalVM;
import com.helpshift.conversation.viewmodel.OptionUIModel;
import com.helpshift.network.connectivity.HSConnectivityManager;
import com.helpshift.network.connectivity.HSNetworkConnectivityCallback;
import com.helpshift.support.conversations.messages.MessagesAdapterClickListener;
import com.helpshift.support.fragments.HSMenuItemType;
import com.helpshift.support.fragments.IMenuItemEventListener;
import com.helpshift.support.fragments.ScreenshotPreviewFragment;
import com.helpshift.support.fragments.SingleQuestionFragment;
import com.helpshift.support.fragments.SupportFragment;
import com.helpshift.support.util.AppSessionConstants;
import com.helpshift.support.util.SnackbarUtil;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;
import com.helpshift.util.Styles;
import com.helpshift.widget.BaseViewState;
import com.helpshift.widget.ConversationFooterViewState;
import com.helpshift.widget.HSObserver;
import com.helpshift.widget.HistoryLoadingViewState;
import com.helpshift.widget.ReplyBoxViewState;
import com.helpshift.widget.ReplyFieldViewState;
import com.helpshift.widget.ScrollJumperViewState;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class ConversationalFragment extends BaseConversationFragment implements MessagesAdapterClickListener, ConversationalFragmentRouter, IMenuItemEventListener, HSRecyclerViewScrollListener.RecyclerViewScrollCallback, HSNetworkConnectivityCallback {
    public static final String BUNDLE_ARG_CONVERSATION_LOCAL_ID = "issueId";
    public static final String BUNDLE_ARG_SHOW_CONVERSATION_HISTORY = "show_conv_history";
    public static final String FRAGMENT_TAG = "HSConversationFragment";
    private static final String TAG = "Helpshift_ConvalFrag";
    protected Long conversationId;
    ConversationalVM conversationalVM;
    private HSRecyclerViewScrollListener hsRecyclerViewScrollListener;
    private String imageRefersId;
    private int lastSoftInputMode;
    private int lastWindowFlags;
    private RecyclerView messagesRecyclerView;
    private AttachmentMessageDM readableAttachmentMessage;
    protected ConversationalFragmentRenderer renderer;
    protected boolean retainMessageBoxOnUI;
    private ImagePickerFile selectedImageFile;
    private String selectedImageRefersId;
    private boolean shouldShowConversationHistory;
    private boolean shouldUpdateAttachment;
    private final String SHOULD_SHOW_UNREAD_MESSAGE_INDICATOR = "should_show_unread_message_indicator";
    private boolean isConversationVMInitialized = false;

    @Override // com.helpshift.support.conversations.BaseConversationFragment
    protected int getScreenshotMode() {
        return 3;
    }

    public static ConversationalFragment newInstance(Bundle bundle) {
        ConversationalFragment conversationalFragment = new ConversationalFragment();
        conversationalFragment.setArguments(bundle);
        return conversationalFragment;
    }

    @Override // com.helpshift.support.fragments.MainFragment, android.support.v4.app.Fragment
    public void onAttach(Context context) {
        super.onAttach(context);
        if (!isChangingConfigurations() || this.renderer == null) {
            return;
        }
        this.retainMessageBoxOnUI = this.renderer.isReplyBoxVisible();
    }

    @Override // android.support.v4.app.Fragment
    public View onCreateView(LayoutInflater layoutInflater, ViewGroup viewGroup, Bundle bundle) {
        this.lastWindowFlags = getActivity().getWindow().getAttributes().flags;
        getActivity().getWindow().addFlags(2048);
        getActivity().getWindow().clearFlags(1024);
        return layoutInflater.inflate(R.layout.hs__conversation_fragment, viewGroup, false);
    }

    @Override // com.helpshift.support.conversations.BaseConversationFragment, android.support.v4.app.Fragment
    public void onViewCreated(View view, Bundle bundle) {
        boolean z;
        Bundle arguments = getArguments();
        if (arguments != null) {
            this.conversationId = Long.valueOf(arguments.getLong(BUNDLE_ARG_CONVERSATION_LOCAL_ID));
            this.shouldShowConversationHistory = arguments.getBoolean(BUNDLE_ARG_SHOW_CONVERSATION_HISTORY);
            z = arguments.getBoolean(ConversationalVM.CREATE_NEW_PRE_ISSUE);
        } else {
            z = false;
        }
        initialize(view);
        super.onViewCreated(view, bundle);
        if (bundle != null) {
            this.conversationalVM.updateUnreadMessageCountIndicator(bundle.getBoolean("should_show_unread_message_indicator"));
        }
        if (z && bundle == null) {
            this.conversationalVM.forceClickOnNewConversationButton();
        }
        HSLogger.d(TAG, "Now showing conversation screen");
    }

    protected void initialize(View view) {
        this.messagesRecyclerView = (RecyclerView) view.findViewById(R.id.hs__messagesList);
        View viewFindViewById = view.findViewById(R.id.hs__confirmation);
        View viewFindViewById2 = view.findViewById(R.id.scroll_indicator);
        View viewFindViewById3 = view.findViewById(R.id.unread_indicator_red_dot);
        View viewFindViewById4 = view.findViewById(R.id.unread_indicator_red_dot_image_view);
        if (Build.VERSION.SDK_INT < 21) {
            Drawable drawable = ContextCompat.getDrawable(getContext(), R.drawable.hs__ring);
            viewFindViewById2.setBackgroundDrawable(drawable);
            viewFindViewById3.setBackgroundDrawable(drawable);
        }
        Styles.setDrawable(getContext(), viewFindViewById4, R.drawable.hs__circle, R.attr.colorAccent);
        initRenderer(this.messagesRecyclerView, viewFindViewById, viewFindViewById2, viewFindViewById3);
        initConversationVM();
        this.renderer.setReplyboxListeners();
        this.retainMessageBoxOnUI = false;
        this.conversationalVM.startLiveUpdates();
        this.isConversationVMInitialized = true;
        if (this.shouldUpdateAttachment) {
            this.conversationalVM.sendScreenShot(this.selectedImageFile, this.selectedImageRefersId);
            this.shouldUpdateAttachment = false;
        }
        view.findViewById(R.id.resolution_accepted_button).setOnClickListener(new View.OnClickListener() { // from class: com.helpshift.support.conversations.ConversationalFragment.1
            @Override // android.view.View.OnClickListener
            public void onClick(View view2) {
                ConversationalFragment.this.conversationalVM.markConversationResolutionStatus(true);
            }
        });
        view.findViewById(R.id.resolution_rejected_button).setOnClickListener(new View.OnClickListener() { // from class: com.helpshift.support.conversations.ConversationalFragment.2
            @Override // android.view.View.OnClickListener
            public void onClick(View view2) {
                ConversationalFragment.this.renderer.requestReplyFieldFocus();
                ConversationalFragment.this.renderer.showKeyboard();
                ConversationalFragment.this.conversationalVM.markConversationResolutionStatus(false);
            }
        });
        ImageButton imageButton = (ImageButton) view.findViewById(R.id.scroll_jump_button);
        Styles.setDrawable(getContext(), imageButton, R.drawable.hs__circle_shape_scroll_jump, R.attr.hs__composeBackgroundColor);
        Styles.setColorFilter(getContext(), imageButton.getDrawable(), R.attr.hs__selectableOptionColor);
        imageButton.setOnClickListener(new View.OnClickListener() { // from class: com.helpshift.support.conversations.ConversationalFragment.3
            @Override // android.view.View.OnClickListener
            public void onClick(View view2) {
                ConversationalFragment.this.conversationalVM.onScrollJumperViewClicked();
            }
        });
        this.hsRecyclerViewScrollListener = new HSRecyclerViewScrollListener(new Handler(), this);
        this.messagesRecyclerView.addOnScrollListener(this.hsRecyclerViewScrollListener);
    }

    private void addViewStateObservers() {
        Domain domain = HelpshiftContext.getCoreApi().getDomain();
        this.conversationalVM.getReplyFieldViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.4
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ConversationalFragment.this.renderer.setReply(((ReplyFieldViewState) obj).getReplyText());
            }
        });
        this.conversationalVM.getHistoryLoadingViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.5
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ConversationalFragment.this.renderer.updateHistoryLoadingState(((HistoryLoadingViewState) obj).getState());
            }
        });
        this.conversationalVM.getScrollJumperViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.6
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ScrollJumperViewState scrollJumperViewState = (ScrollJumperViewState) obj;
                ConversationalFragment.this.renderer.updateScrollJumperView(scrollJumperViewState.isVisible(), scrollJumperViewState.shouldShowUnreadMessagesIndicator());
            }
        });
        this.conversationalVM.getConversationFooterViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.7
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ConversationalFragment.this.renderer.updateConversationFooterState(((ConversationFooterViewState) obj).getState());
            }
        });
        this.conversationalVM.getReplyBoxViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.8
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ReplyBoxViewState replyBoxViewState = (ReplyBoxViewState) obj;
                ConversationalFragment.this.renderer.updateSendReplyUI(replyBoxViewState.isVisible(), replyBoxViewState.getInput());
            }
        });
        this.conversationalVM.getReplyButtonViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.9
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ConversationalFragment.this.renderer.updateSendReplyButton(((BaseViewState) obj).isEnabled());
            }
        });
        this.conversationalVM.getAttachImageButtonViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.10
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ConversationalFragment.this.renderer.updateImageAttachmentButtonView(((BaseViewState) obj).isVisible());
            }
        });
        this.conversationalVM.getConfirmationBoxViewState().subscribe(domain, new HSObserver() { // from class: com.helpshift.support.conversations.ConversationalFragment.11
            @Override // com.helpshift.widget.HSObserver
            public void onChanged(Object obj) {
                ConversationalFragment.this.renderer.updateConversationResolutionQuestionUI(((BaseViewState) obj).isVisible());
            }
        });
    }

    private void removeViewStateObservers() {
        this.conversationalVM.getReplyFieldViewState().unsubscribe();
        this.conversationalVM.getHistoryLoadingViewState().unsubscribe();
        this.conversationalVM.getScrollJumperViewState().unsubscribe();
        this.conversationalVM.getConversationFooterViewState().unsubscribe();
        this.conversationalVM.getAttachImageButtonViewState().unsubscribe();
        this.conversationalVM.getReplyBoxViewState().unsubscribe();
        this.conversationalVM.getReplyButtonViewState().unsubscribe();
        this.conversationalVM.getConfirmationBoxViewState().unsubscribe();
    }

    protected void initConversationVM() {
        this.conversationalVM = HelpshiftContext.getCoreApi().getConversationalViewModel(this.shouldShowConversationHistory, this.conversationId, this.renderer, this.retainMessageBoxOnUI);
    }

    protected void initRenderer(RecyclerView recyclerView, View view, View view2, View view3) {
        this.renderer = new ConversationalFragmentRenderer(getContext(), getParentWindow(), recyclerView, getView(), view, view2, view3, getSupportFragment(), this);
    }

    private Window getParentWindow() {
        Dialog dialog;
        Fragment parentFragment = getParentFragment();
        int i = 5;
        while (true) {
            int i2 = i - 1;
            if (i <= 0 || parentFragment == null) {
                break;
            }
            if ((parentFragment instanceof DialogFragment) && (dialog = ((DialogFragment) parentFragment).getDialog()) != null) {
                return dialog.getWindow();
            }
            parentFragment = parentFragment.getParentFragment();
            i = i2;
        }
        return getActivity().getWindow();
    }

    @Override // com.helpshift.support.conversations.BaseConversationFragment, android.support.v4.app.Fragment
    public void onResume() {
        super.onResume();
        addViewStateObservers();
        this.conversationalVM.onResume();
        this.lastSoftInputMode = getActivity().getWindow().getAttributes().softInputMode;
        getActivity().getWindow().setSoftInputMode(16);
        if (!isChangingConfigurations()) {
            Conversation activeConversation = this.conversationalVM.viewableConversation.getActiveConversation();
            String str = activeConversation.serverId;
            String str2 = activeConversation.preConversationServerId;
            HashMap map = new HashMap();
            if (!StringUtils.isEmpty(str)) {
                map.put("id", str);
                this.conversationalVM.pushAnalyticsEvent(AnalyticsEventType.OPEN_ISSUE, map);
            } else if (!StringUtils.isEmpty(str2)) {
                map.put(AnalyticsEventKey.PREISSUE_ID, str2);
                this.conversationalVM.pushAnalyticsEvent(AnalyticsEventType.REPORTED_ISSUE, map);
            }
        }
        HSConnectivityManager.getInstance().registerNetworkConnectivityListener(this);
        HelpshiftContext.getCoreApi().getAutoRetryFailedEventDM().resetBackoff();
        HelpshiftContext.getCoreApi().getAutoRetryFailedEventDM().sendEventForcefully(AutoRetryFailedEventDM.EventType.CONVERSATION);
    }

    @Override // com.helpshift.support.conversations.BaseConversationFragment, com.helpshift.support.fragments.MainFragment, android.support.v4.app.Fragment
    public void onPause() {
        HSConnectivityManager.getInstance().unregisterNetworkConnectivityListener(this);
        getActivity().getWindow().setSoftInputMode(this.lastSoftInputMode);
        this.renderer.hideKeyboard();
        removeViewStateObservers();
        this.conversationalVM.onPause();
        super.onPause();
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void handleOptionSelected(OptionInputMessageDM optionInputMessageDM, OptionInput.Option option, boolean z) {
        this.conversationalVM.handleOptionSelected(optionInputMessageDM, option, z);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void onAdminSuggestedQuestionSelected(final MessageDM messageDM, final String str, String str2) {
        getSupportController().onAdminSuggestedQuestionSelected(str, str2, new SingleQuestionFragment.QuestionReadListener() { // from class: com.helpshift.support.conversations.ConversationalFragment.12
            @Override // com.helpshift.support.fragments.SingleQuestionFragment.QuestionReadListener
            public void onQuestionRead(String str3) {
                ConversationalFragment.this.conversationalVM.handleAdminSuggestedQuestionRead(messageDM, str3, str);
            }
        });
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void onTextChanged(CharSequence charSequence, int i, int i2, int i3) {
        this.renderer.hideReplyValidationFailedError();
        this.conversationalVM.toggleReplySendButton((charSequence == null || StringUtils.isEmpty(charSequence.toString())) ? false : true);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void onStartNewConversationButtonClick() {
        this.conversationalVM.onNewConversationButtonClicked();
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void onListPickerSearchQueryChange(String str) {
        this.conversationalVM.onListPickerSearchQueryChange(str);
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void handleOptionSelectedForPicker(OptionUIModel optionUIModel, boolean z) {
        this.conversationalVM.handleOptionSelectedForPicker(optionUIModel, z);
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void setToolbarImportanceForAccessibility(int i) {
        SupportFragment supportFragment = getSupportFragment();
        if (supportFragment != null) {
            supportFragment.setToolbarImportanceForAccessibility(i);
        }
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void resetToolbarImportanceForAccessibility() {
        SupportFragment supportFragment = getSupportFragment();
        if (supportFragment != null) {
            supportFragment.resetToolbarImportanceForAccessibility();
        }
    }

    public boolean onBackPressed() {
        return this.renderer.onBackPressed();
    }

    public void onFocusChanged(boolean z) {
        if (this.renderer != null) {
            this.renderer.onFocusChanged(z);
        }
    }

    @Override // com.helpshift.network.connectivity.HSNetworkConnectivityCallback
    public void onNetworkAvailable() {
        this.conversationalVM.onNetworkAvailable();
    }

    @Override // com.helpshift.network.connectivity.HSNetworkConnectivityCallback
    public void onNetworkUnavailable() {
        this.conversationalVM.onNetworkUnAvailable();
    }

    @Override // com.helpshift.support.conversations.BaseConversationFragment
    protected AppSessionConstants.Screen getViewName() {
        return AppSessionConstants.Screen.CONVERSATION;
    }

    public boolean handleScreenshotAction(ScreenshotPreviewFragment.ScreenshotAction screenshotAction, ImagePickerFile imagePickerFile, @Nullable String str) {
        if (AnonymousClass14.$SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction[screenshotAction.ordinal()] != 1) {
            return false;
        }
        if (this.isConversationVMInitialized && this.conversationalVM != null) {
            this.conversationalVM.sendScreenShot(imagePickerFile, str);
        } else {
            this.selectedImageFile = imagePickerFile;
            this.selectedImageRefersId = str;
            this.shouldUpdateAttachment = true;
        }
        return true;
    }

    @Override // com.helpshift.support.conversations.BaseConversationFragment
    protected String getToolbarTitle() {
        return getString(R.string.hs__conversation_header);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void onAdminMessageLinkClicked(String str, MessageDM messageDM) {
        this.conversationalVM.onAdminMessageLinkClicked(str, messageDM);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void onCreateContextMenu(ContextMenu contextMenu, final String str) {
        if (StringUtils.isEmpty(str)) {
            return;
        }
        contextMenu.add(0, 0, 0, R.string.hs__copy).setOnMenuItemClickListener(new MenuItem.OnMenuItemClickListener() { // from class: com.helpshift.support.conversations.ConversationalFragment.13
            @Override // android.view.MenuItem.OnMenuItemClickListener
            public boolean onMenuItemClick(MenuItem menuItem) {
                ConversationalFragment.this.copyToClipboard(str);
                return true;
            }
        });
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void retryMessage(MessageDM messageDM) {
        this.conversationalVM.retryMessage(messageDM);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void launchImagePicker(RequestScreenshotMessageDM requestScreenshotMessageDM) {
        this.imageRefersId = requestScreenshotMessageDM.serverId;
        this.conversationalVM.onImageAttachmentButtonClick();
        Bundle bundle = new Bundle();
        bundle.putInt(ScreenshotPreviewFragment.KEY_SCREENSHOT_MODE, getScreenshotMode());
        bundle.putString(ScreenshotPreviewFragment.KEY_MESSAGE_REFERS_ID, this.imageRefersId);
        getSupportFragment().launchImagePicker(true, bundle);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void handleReplyReviewButtonClick(RequestAppReviewMessageDM requestAppReviewMessageDM) {
        this.conversationalVM.handleAppReviewRequestClick(requestAppReviewMessageDM);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void onScreenshotMessageClicked(ScreenshotMessageDM screenshotMessageDM) {
        this.conversationalVM.handleScreenshotMessageClick(screenshotMessageDM);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void handleGenericAttachmentMessageClick(AdminAttachmentMessageDM adminAttachmentMessageDM) {
        checkWriteStoragePermissionAndDelegateToVM(adminAttachmentMessageDM.isWriteStoragePermissionRequired(), adminAttachmentMessageDM);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void handleAdminImageAttachmentMessageClick(AdminImageAttachmentMessageDM adminImageAttachmentMessageDM) {
        checkWriteStoragePermissionAndDelegateToVM(true, adminImageAttachmentMessageDM);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void onCSATSurveySubmitted(int i, String str) {
        this.conversationalVM.onCSATSurveySubmitted(i, str);
    }

    @Override // com.helpshift.support.conversations.messages.MessagesAdapterClickListener
    public void onHistoryLoadingRetryClicked() {
        this.conversationalVM.retryHistoryLoadingMessages();
    }

    private void checkWriteStoragePermissionAndDelegateToVM(boolean z, AttachmentMessageDM attachmentMessageDM) {
        this.readableAttachmentMessage = null;
        if (z) {
            switch (HelpshiftContext.getPlatform().getDevice().checkPermission(Device.PermissionType.WRITE_STORAGE)) {
                case AVAILABLE:
                    this.conversationalVM.handleAdminAttachmentMessageClick(attachmentMessageDM);
                    break;
                case UNAVAILABLE:
                    startDownloadWithSystemService(attachmentMessageDM.attachmentUrl);
                    break;
                case REQUESTABLE:
                    this.readableAttachmentMessage = attachmentMessageDM;
                    requestWriteExternalStoragePermission(true);
                    break;
            }
        }
        this.conversationalVM.handleAdminAttachmentMessageClick(attachmentMessageDM);
    }

    @Override // com.helpshift.support.conversations.BaseConversationFragment
    protected void onPermissionGranted(int i) {
        switch (i) {
            case 2:
                Bundle bundle = new Bundle();
                bundle.putInt(ScreenshotPreviewFragment.KEY_SCREENSHOT_MODE, getScreenshotMode());
                bundle.putString(ScreenshotPreviewFragment.KEY_MESSAGE_REFERS_ID, this.imageRefersId);
                getSupportFragment().launchImagePicker(false, bundle);
                break;
            case 3:
                if (this.readableAttachmentMessage != null) {
                    this.conversationalVM.handleAdminAttachmentMessageClick(this.readableAttachmentMessage);
                    this.readableAttachmentMessage = null;
                }
                break;
        }
    }

    private void startDownloadWithSystemService(String str) {
        DownloadManager downloadManager = (DownloadManager) getContext().getSystemService("download");
        if (downloadManager == null) {
            return;
        }
        DownloadManager.Request request = new DownloadManager.Request(Uri.parse(str));
        request.setNotificationVisibility(1);
        downloadManager.enqueue(request);
        if (isDetached()) {
            return;
        }
        SnackbarUtil.showSnackbar(getView(), R.string.hs__starting_download, -1);
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void openFreshConversationScreen(Map<String, Boolean> map) {
        getSupportFragment().getSupportController().startConversationFlow(map);
    }

    @Override // android.support.v4.app.Fragment
    public void onDetach() {
        if (!isChangingConfigurations()) {
            HelpshiftContext.getCoreApi().getConversationInboxPoller().startAppPoller(true);
        }
        super.onDetach();
    }

    @Override // com.helpshift.support.conversations.BaseConversationFragment, android.support.v4.app.Fragment
    public void onDestroyView() {
        if (getActivity() != null) {
            getActivity().getWindow().clearFlags(2048);
            getActivity().getWindow().setFlags(this.lastWindowFlags, this.lastWindowFlags);
        }
        this.isConversationVMInitialized = false;
        this.conversationalVM.setConversationViewState(-1);
        this.renderer.unregisterFragmentRenderer();
        this.conversationalVM.unregisterRenderer();
        this.renderer.destroy();
        this.messagesRecyclerView.removeOnScrollListener(this.hsRecyclerViewScrollListener);
        this.messagesRecyclerView = null;
        super.onDestroyView();
    }

    @Override // android.support.v4.app.Fragment
    public void onSaveInstanceState(Bundle bundle) {
        bundle.putBoolean("should_show_unread_message_indicator", this.conversationalVM.shouldShowUnreadMessagesIndicator());
        super.onSaveInstanceState(bundle);
    }

    public void startLiveUpdates() {
        if (this.conversationalVM != null) {
            this.conversationalVM.startLiveUpdates();
        }
    }

    public void stopLiveUpdates() {
        if (this.conversationalVM != null) {
            this.conversationalVM.stopLiveUpdates();
        }
    }

    @Override // com.helpshift.support.fragments.IMenuItemEventListener
    public void onCreateOptionMenuCalled() {
        this.conversationalVM.renderMenuItems();
        this.renderer.updateImageAttachmentButtonView(this.conversationalVM.getAttachImageButtonViewState().isVisible());
    }

    /* JADX INFO: renamed from: com.helpshift.support.conversations.ConversationalFragment$14, reason: invalid class name */
    static /* synthetic */ class AnonymousClass14 {
        static final /* synthetic */ int[] $SwitchMap$com$helpshift$support$fragments$HSMenuItemType = new int[HSMenuItemType.values().length];
        static final /* synthetic */ int[] $SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction;

        static {
            try {
                $SwitchMap$com$helpshift$support$fragments$HSMenuItemType[HSMenuItemType.SCREENSHOT_ATTACHMENT.ordinal()] = 1;
            } catch (NoSuchFieldError unused) {
            }
            $SwitchMap$com$helpshift$common$platform$Device$PermissionState = new int[Device.PermissionState.values().length];
            try {
                $SwitchMap$com$helpshift$common$platform$Device$PermissionState[Device.PermissionState.AVAILABLE.ordinal()] = 1;
            } catch (NoSuchFieldError unused2) {
            }
            try {
                $SwitchMap$com$helpshift$common$platform$Device$PermissionState[Device.PermissionState.UNAVAILABLE.ordinal()] = 2;
            } catch (NoSuchFieldError unused3) {
            }
            try {
                $SwitchMap$com$helpshift$common$platform$Device$PermissionState[Device.PermissionState.REQUESTABLE.ordinal()] = 3;
            } catch (NoSuchFieldError unused4) {
            }
            $SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction = new int[ScreenshotPreviewFragment.ScreenshotAction.values().length];
            try {
                $SwitchMap$com$helpshift$support$fragments$ScreenshotPreviewFragment$ScreenshotAction[ScreenshotPreviewFragment.ScreenshotAction.SEND.ordinal()] = 1;
            } catch (NoSuchFieldError unused5) {
            }
        }
    }

    @Override // com.helpshift.support.fragments.IMenuItemEventListener
    public void onMenuItemClicked(HSMenuItemType hSMenuItemType) {
        if (AnonymousClass14.$SwitchMap$com$helpshift$support$fragments$HSMenuItemType[hSMenuItemType.ordinal()] != 1) {
            return;
        }
        this.imageRefersId = null;
        this.conversationalVM.onImageAttachmentButtonClick();
        Bundle bundle = new Bundle();
        bundle.putInt(ScreenshotPreviewFragment.KEY_SCREENSHOT_MODE, getScreenshotMode());
        bundle.putString(ScreenshotPreviewFragment.KEY_MESSAGE_REFERS_ID, null);
        getSupportFragment().launchImagePicker(true, bundle);
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void onSendButtonClick() {
        this.conversationalVM.sendTextMessage();
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void onSkipClick() {
        this.conversationalVM.onSkipClick();
    }

    @Override // com.helpshift.support.conversations.ConversationalFragmentRouter
    public void onAuthenticationFailure() {
        getSupportController().onAuthenticationFailure();
    }

    @Override // com.helpshift.support.conversations.HSRecyclerViewScrollListener.RecyclerViewScrollCallback
    public void onScrolledToTop() {
        this.conversationalVM.onScrolledToTop();
    }

    @Override // com.helpshift.support.conversations.HSRecyclerViewScrollListener.RecyclerViewScrollCallback
    public void onScrolledToBottom() {
        this.conversationalVM.onScrolledToBottom();
    }

    @Override // com.helpshift.support.conversations.HSRecyclerViewScrollListener.RecyclerViewScrollCallback
    public void onScrolling() {
        this.conversationalVM.onScrolling();
    }

    @Override // android.support.v4.app.Fragment
    public void onDestroy() {
        this.conversationalVM.onDestroy();
        super.onDestroy();
    }
}
