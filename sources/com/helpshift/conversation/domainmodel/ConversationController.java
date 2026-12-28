package com.helpshift.conversation.domainmodel;

import android.support.annotation.Nullable;
import android.support.v4.app.NotificationCompat;
import com.facebook.internal.ServerProtocol;
import com.helpshift.account.domainmodel.IUserSyncExecutor;
import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.account.domainmodel.UserSyncStatus;
import com.helpshift.analytics.AnalyticsEventKey;
import com.helpshift.common.AutoRetriableDM;
import com.helpshift.common.AutoRetryFailedEventDM;
import com.helpshift.common.FetchDataFromThread;
import com.helpshift.common.ListUtils;
import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.Domain;
import com.helpshift.common.domain.F;
import com.helpshift.common.domain.One;
import com.helpshift.common.domain.Poller;
import com.helpshift.common.domain.idempotent.SuccessOrNonRetriableStatusCodeIdempotentPolicy;
import com.helpshift.common.domain.network.AuthenticationFailureNetwork;
import com.helpshift.common.domain.network.FailedAPICallNetworkDecorator;
import com.helpshift.common.domain.network.GuardOKNetwork;
import com.helpshift.common.domain.network.IdempotentNetwork;
import com.helpshift.common.domain.network.MetaCorrectedNetwork;
import com.helpshift.common.domain.network.Network;
import com.helpshift.common.domain.network.NetworkDataRequestUtil;
import com.helpshift.common.domain.network.POSTNetwork;
import com.helpshift.common.domain.network.PUTNetwork;
import com.helpshift.common.domain.network.TSCorrectedNetwork;
import com.helpshift.common.exception.NetworkException;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.common.platform.Platform;
import com.helpshift.common.platform.network.RequestData;
import com.helpshift.common.util.HSDateFormatSpec;
import com.helpshift.configuration.domainmodel.SDKConfigurationDM;
import com.helpshift.conversation.ConversationInboxPoller;
import com.helpshift.conversation.ConversationUtil;
import com.helpshift.conversation.CreatePreIssueDM;
import com.helpshift.conversation.IssueType;
import com.helpshift.conversation.activeconversation.ConversationManager;
import com.helpshift.conversation.activeconversation.ConversationUpdate;
import com.helpshift.conversation.activeconversation.LiveUpdateDM;
import com.helpshift.conversation.activeconversation.ViewableConversation;
import com.helpshift.conversation.activeconversation.ViewableConversationHistory;
import com.helpshift.conversation.activeconversation.ViewableSingleConversation;
import com.helpshift.conversation.activeconversation.message.AdminMessageDM;
import com.helpshift.conversation.activeconversation.message.MessageDM;
import com.helpshift.conversation.activeconversation.message.UserMessageDM;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dao.ConversationDAO;
import com.helpshift.conversation.dao.ConversationInboxDAO;
import com.helpshift.conversation.dao.PushNotificationData;
import com.helpshift.conversation.dto.ConversationDetailDTO;
import com.helpshift.conversation.dto.ConversationInbox;
import com.helpshift.conversation.dto.ImagePickerFile;
import com.helpshift.conversation.dto.IssueState;
import com.helpshift.conversation.loaders.ConversationHistoryLoader;
import com.helpshift.conversation.loaders.RemoteConversationLoader;
import com.helpshift.conversation.loaders.SingleConversationLoader;
import com.helpshift.conversation.states.ConversationCSATState;
import com.helpshift.conversation.util.predicate.ConversationPredicates;
import com.helpshift.conversation.viewmodel.ConversationVMCallback;
import com.helpshift.faq.domainmodel.FAQSearchDM;
import com.helpshift.providers.ICampaignsModuleAPIs;
import com.helpshift.util.Filters;
import com.helpshift.util.HSLogger;
import com.helpshift.util.ValuePair;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.atomic.AtomicReference;

/* JADX INFO: loaded from: classes.dex */
public class ConversationController implements AutoRetriableDM, IUserSyncExecutor {
    private static final long ACTIVE_ISSUE_NOTIFICATION_COUNT_TIMEOUT = 60000;
    private static final String CREATE_ISSUE_ROUTE = "/issues/";
    private static final String CREATE_ISSUE_UNIQUE_MAPPING_KEY = "issue_default_unique_key";
    private static final String CREATE_PRE_ISSUE_ROUTE = "/preissues/";
    private static final String CREATE_PRE_ISSUE_UNIQUE_MAPPING_KEY = "preissue_default_unique_key";
    private static final long INACTIVE_ISSUES_NOTIFICATION_COUNT_TIMEOUT = 300000;
    public static final long MESSAGES_PAGE_SIZE = 100;
    private static final String TAG = "Helpshift_ConvInboxDM";
    static final Object fetchConversationUpdatesLock = new Object();
    private WeakReference<ViewableConversation> aliveViewableConversation;
    final ConversationDAO conversationDAO;
    private final ConversationInboxDAO conversationInboxDAO;
    private final ConversationInboxPoller conversationInboxPoller;
    public final ConversationManager conversationManager;
    final Domain domain;
    private final FAQSearchDM faqSearchDM;
    private boolean isCreateConversationInProgress;
    private final LiveUpdateDM liveUpdateDM;
    final Platform platform;
    private RemoteConversationLoader remoteConversationLoader;
    private final SDKConfigurationDM sdkConfigurationDM;
    private boolean shouldDropCustomMetadata;
    private WeakReference<StartNewConversationListener> startNewConversationListenerRef;
    private boolean userCanReadMessages;
    final UserDM userDM;
    private long lastNotifCountFetchTime = 0;
    public AtomicReference<FetchDataFromThread<Integer, Integer>> fetchConversationUpdatesListenerReference = null;
    HashMap<Long, One> inProgressPreIssueCreators = new HashMap<>();
    private int conversationViewState = -1;
    private Map<String, Integer> inAppNotificationMessageCountMap = new ConcurrentHashMap();

    public interface StartNewConversationListener {
        void onCreateConversationFailure(Exception exc);

        void onCreateConversationSuccess(long j);
    }

    public ConversationController(Platform platform, Domain domain, UserDM userDM) {
        this.platform = platform;
        this.domain = domain;
        this.userDM = userDM;
        this.conversationInboxDAO = platform.getConversationInboxDAO();
        this.conversationDAO = platform.getConversationDAO();
        this.faqSearchDM = platform.getFAQSearchDM();
        this.sdkConfigurationDM = domain.getSDKConfigurationDM();
        this.conversationInboxPoller = new ConversationInboxPoller(userDM, this.sdkConfigurationDM, getPoller(), this.conversationDAO);
        this.liveUpdateDM = new LiveUpdateDM(domain, platform);
        this.conversationManager = new ConversationManager(platform, domain, userDM);
        this.remoteConversationLoader = new RemoteConversationLoader(platform, domain, userDM, this.conversationManager);
    }

    public void initialize() {
        this.domain.getAutoRetryFailedEventDM().register(AutoRetryFailedEventDM.EventType.CONVERSATION, this);
        if (this.userDM.getSyncState() == UserSyncStatus.COMPLETED) {
            this.userDM.addObserver(getConversationInboxPoller());
        }
    }

    public ConversationInboxPoller getConversationInboxPoller() {
        return this.conversationInboxPoller;
    }

    void deleteAllConversationsData() {
        deleteConversationsAndMessages();
        this.conversationInboxDAO.deleteUserData(this.userDM.getLocalId().longValue());
    }

    private void deleteConversationsAndMessages() {
        long jLongValue = this.userDM.getLocalId().longValue();
        for (Conversation conversation : this.conversationDAO.readConversationsWithoutMessages(jLongValue)) {
            conversation.userLocalId = this.userDM.getLocalId().longValue();
            this.conversationManager.deleteCachedScreenshotFiles(conversation);
        }
        this.conversationDAO.deleteConversations(jLongValue);
    }

    private Poller getPoller() {
        return new Poller(this.domain, new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.1
            @Override // com.helpshift.common.domain.F
            public synchronized void f() {
                ConversationController.this.fetchConversationUpdates();
            }
        });
    }

    @Override // com.helpshift.common.AutoRetriableDM
    public void sendFailedApiCalls(AutoRetryFailedEventDM.EventType eventType) {
        for (Conversation conversation : this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue())) {
            ViewableConversation aliveViewableConversation = getAliveViewableConversation(conversation.localId);
            if (aliveViewableConversation != null) {
                retryCallsForConversation(aliveViewableConversation.getActiveConversation(), true);
            } else {
                retryCallsForConversation(conversation, false);
            }
        }
    }

    private void retryCallsForConversation(Conversation conversation, boolean z) {
        conversation.userLocalId = this.userDM.getLocalId().longValue();
        this.conversationManager.retryMessages(conversation, z);
        if (conversation.csatState == ConversationCSATState.SUBMITTED_NOT_SYNCED) {
            try {
                this.conversationManager.sendCSATSurveyInternal(conversation);
            } catch (RootAPIException e) {
                if (e.exceptionType != NetworkException.NON_RETRIABLE) {
                    throw e;
                }
            }
        }
    }

    public void setUserCanReadMessages(boolean z) {
        this.userCanReadMessages = z;
    }

    public ConversationDetailDTO getConversationDetail() {
        return this.conversationInboxDAO.getDescriptionDetail(this.userDM.getLocalId().longValue());
    }

    public String getConversationArchivalPrefillText() {
        return this.conversationInboxDAO.getConversationArchivalPrefillText(this.userDM.getLocalId().longValue());
    }

    public void saveDescriptionDetail(String str, int i) {
        this.conversationInboxDAO.saveDescriptionDetail(this.userDM.getLocalId().longValue(), new ConversationDetailDTO(str, System.nanoTime(), i));
    }

    public void saveName(String str) {
        this.conversationInboxDAO.saveName(this.userDM.getLocalId().longValue(), str);
    }

    public void saveEmail(String str) {
        this.conversationInboxDAO.saveEmail(this.userDM.getLocalId().longValue(), str);
    }

    public String getName() {
        String name = this.conversationInboxDAO.getName(this.userDM.getLocalId().longValue());
        return StringUtils.isEmpty(name) ? this.userDM.getName() : name;
    }

    public String getEmail() {
        String email = this.conversationInboxDAO.getEmail(this.userDM.getLocalId().longValue());
        return StringUtils.isEmpty(email) ? this.userDM.getEmail() : email;
    }

    public void saveImageAttachmentDraft(ImagePickerFile imagePickerFile) {
        this.conversationInboxDAO.saveImageAttachment(this.userDM.getLocalId().longValue(), imagePickerFile);
    }

    public void saveLastConversationsRedactionTime(long j) {
        this.conversationInboxDAO.saveLastConversationsRedactionTime(this.userDM.getLocalId().longValue(), j);
    }

    public Long getLastConversationsRedactionTime() {
        return this.conversationInboxDAO.getLastConversationsRedactionTime(this.userDM.getLocalId().longValue());
    }

    public ImagePickerFile getImageAttachmentDraft() {
        return this.conversationInboxDAO.getImageAttachment(this.userDM.getLocalId().longValue());
    }

    public void saveUserReplyText(String str) {
        this.conversationInboxDAO.saveUserReplyDraft(this.userDM.getLocalId().longValue(), str);
    }

    public String getUserReplyText() {
        return this.conversationInboxDAO.getUserReplyDraft(this.userDM.getLocalId().longValue());
    }

    public ArrayList getFAQSearchResults(String str) {
        return this.faqSearchDM.getSearchResults(str);
    }

    public void triggerFAQSearchIndexing() {
        this.faqSearchDM.startFAQSearchIndexing();
    }

    public void setShouldDropCustomMetadata(boolean z) {
        this.shouldDropCustomMetadata = z;
    }

    public void registerStartNewConversationListener(StartNewConversationListener startNewConversationListener) {
        this.startNewConversationListenerRef = new WeakReference<>(startNewConversationListener);
    }

    public void unregisterStartNewConversationListener(StartNewConversationListener startNewConversationListener) {
        if (this.startNewConversationListenerRef == null || this.startNewConversationListenerRef.get() != startNewConversationListener) {
            return;
        }
        this.startNewConversationListenerRef = new WeakReference<>(null);
    }

    public void startNewConversation(String str, String str2, String str3, ImagePickerFile imagePickerFile) {
        this.domain.runParallel(new CreateConversationStateHolder(str, str2, str3, imagePickerFile).getStartNewConversationInternalF());
    }

    void startNewConversationInternal(String str, String str2, String str3, ImagePickerFile imagePickerFile) throws Exception {
        this.isCreateConversationInProgress = true;
        Conversation conversationTryToStartNewConversation = tryToStartNewConversation(str, str2, str3);
        ViewableSingleConversation viewableSingleConversation = new ViewableSingleConversation(this.platform, this.domain, this.userDM, new SingleConversationLoader(this.platform, this.userDM, conversationTryToStartNewConversation.localId, this.remoteConversationLoader, 100L), this.conversationManager);
        viewableSingleConversation.init();
        viewableSingleConversation.setLiveUpdateDM(this.liveUpdateDM);
        setAliveConversation(viewableSingleConversation);
        checkAndTryToUploadImage(viewableSingleConversation.getActiveConversation(), imagePickerFile);
        this.isCreateConversationInProgress = false;
        if (this.startNewConversationListenerRef == null || this.startNewConversationListenerRef.get() == null) {
            return;
        }
        this.startNewConversationListenerRef.get().onCreateConversationSuccess(conversationTryToStartNewConversation.localId.longValue());
    }

    private synchronized void setAliveConversation(ViewableConversation viewableConversation) {
        this.aliveViewableConversation = new WeakReference<>(viewableConversation);
    }

    private synchronized void removeInMemoryConversation() {
        this.aliveViewableConversation = null;
    }

    public Conversation tryToStartNewConversation(String str, String str2, String str3) throws Exception {
        Conversation conversationCreateConversation;
        try {
            synchronized (fetchConversationUpdatesLock) {
                conversationCreateConversation = createConversation(str, str2, str3);
            }
            saveDescriptionDetail("", 0);
            if (!this.sdkConfigurationDM.shouldCreateConversationAnonymously()) {
                saveName(str2);
                saveEmail(str3);
            }
            this.conversationInboxDAO.saveConversationArchivalPrefillText(this.userDM.getLocalId().longValue(), null);
            checkAndDropCustomMeta(conversationCreateConversation);
            this.conversationManager.sendConversationPostedEvent(conversationCreateConversation);
            this.domain.getDelegate().newConversationStarted(str);
            return conversationCreateConversation;
        } catch (Exception e) {
            this.isCreateConversationInProgress = false;
            if (this.startNewConversationListenerRef.get() != null) {
                this.startNewConversationListenerRef.get().onCreateConversationFailure(e);
            }
            throw e;
        }
    }

    public void checkAndDropCustomMeta(Conversation conversation) {
        if (this.shouldDropCustomMetadata) {
            this.conversationManager.dropCustomMetaData();
        }
    }

    private void checkAndTryToUploadImage(Conversation conversation, ImagePickerFile imagePickerFile) {
        if (imagePickerFile == null || imagePickerFile.filePath == null) {
            return;
        }
        try {
            this.conversationManager.sendScreenshot(conversation, imagePickerFile, null);
        } catch (Exception unused) {
        }
        saveImageAttachmentDraft(null);
    }

    public Conversation createConversation(String str, String str2, String str3) {
        this.domain.getUserManagerDM().registerUserWithServer(this.userDM);
        HashMap<String, String> userRequestData = NetworkDataRequestUtil.getUserRequestData(this.userDM);
        userRequestData.put("user_provided_emails", this.platform.getJsonifier().jsonify(Collections.singletonList(str3)).toString());
        userRequestData.put("user_provided_name", str2);
        userRequestData.put("body", str);
        userRequestData.put("cuid", getCampaignUID());
        userRequestData.put("cdid", getCampaignDID());
        userRequestData.put("device_language", this.domain.getLocaleProviderDM().getDefaultLanguage());
        String sDKLanguage = this.domain.getLocaleProviderDM().getSDKLanguage();
        if (!StringUtils.isEmpty(sDKLanguage)) {
            userRequestData.put("developer_set_language", sDKLanguage);
        }
        userRequestData.put("meta", this.domain.getMetaDataDM().getMetaInfo().toString());
        boolean z = this.sdkConfigurationDM.getBoolean(SDKConfigurationDM.ENABLE_FULL_PRIVACY);
        Object customIssueFieldData = this.domain.getCustomIssueFieldDM().getCustomIssueFieldData();
        if (customIssueFieldData != null) {
            userRequestData.put("custom_fields", customIssueFieldData.toString());
        }
        try {
            Conversation readableConversation = this.platform.getResponseParser().parseReadableConversation(new GuardOKNetwork(new MetaCorrectedNetwork(new TSCorrectedNetwork(new AuthenticationFailureNetwork(new IdempotentNetwork(new POSTNetwork(CREATE_ISSUE_ROUTE, this.domain, this.platform), this.platform, new SuccessOrNonRetriableStatusCodeIdempotentPolicy(), CREATE_ISSUE_ROUTE, CREATE_ISSUE_UNIQUE_MAPPING_KEY)), this.platform), this.platform)).makeRequest(new RequestData(userRequestData)).responseString);
            readableConversation.wasFullPrivacyEnabledAtCreation = z;
            readableConversation.userLocalId = this.userDM.getLocalId().longValue();
            if (this.conversationDAO.readConversationWithoutMessages(readableConversation.serverId) == null) {
                this.conversationDAO.insertConversation(readableConversation);
            }
            this.domain.getUserManagerDM().updateIssueExists(this.userDM, true);
            this.domain.getUserManagerDM().sendPushToken();
            this.conversationInboxPoller.startAppPoller(true);
            return readableConversation;
        } catch (RootAPIException e) {
            if (e.exceptionType == NetworkException.INVALID_AUTH_TOKEN || e.exceptionType == NetworkException.AUTH_TOKEN_NOT_PROVIDED) {
                this.domain.getAuthenticationFailureDM().notifyAuthenticationFailure(this.userDM, e.exceptionType);
            }
            throw e;
        }
    }

    public void createPreIssue(ViewableConversation viewableConversation, String str, String str2, StartNewConversationListener startNewConversationListener) {
        final Conversation activeConversation = viewableConversation.getActiveConversation();
        One one = this.inProgressPreIssueCreators.get(activeConversation.localId);
        if (one != null) {
            HSLogger.d(TAG, "Pre issue creation already in progress: " + activeConversation.localId);
            ((CreatePreIssueDM) one.getF()).setListener(startNewConversationListener);
            return;
        }
        final One one2 = new One(new CreatePreIssueDM(this, this.conversationManager, viewableConversation, startNewConversationListener, str, str2));
        this.inProgressPreIssueCreators.put(activeConversation.localId, one2);
        this.domain.runParallel(new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.2
            @Override // com.helpshift.common.domain.F
            public void f() {
                try {
                    synchronized (ConversationController.fetchConversationUpdatesLock) {
                        one2.f();
                    }
                    ConversationController.this.inProgressPreIssueCreators.remove(activeConversation.localId);
                } catch (Throwable th) {
                    ConversationController.this.inProgressPreIssueCreators.remove(activeConversation.localId);
                    throw th;
                }
            }
        });
    }

    public boolean isPreissueCreationInProgress(long j) {
        return this.inProgressPreIssueCreators.containsKey(Long.valueOf(j));
    }

    public void createPreIssueNetwork(Conversation conversation, String str, String str2) {
        HashMap<String, String> userRequestData = NetworkDataRequestUtil.getUserRequestData(this.userDM);
        String name = this.userDM.getName();
        String email = this.userDM.getEmail();
        if (!StringUtils.isEmpty(name)) {
            userRequestData.put("name", name);
        }
        if (!StringUtils.isEmpty(email)) {
            userRequestData.put(NotificationCompat.CATEGORY_EMAIL, email);
        }
        userRequestData.put("cuid", getCampaignUID());
        userRequestData.put("cdid", getCampaignDID());
        userRequestData.put("device_language", this.domain.getLocaleProviderDM().getDefaultLanguage());
        String sDKLanguage = this.domain.getLocaleProviderDM().getSDKLanguage();
        if (!StringUtils.isEmpty(sDKLanguage)) {
            userRequestData.put("developer_set_language", sDKLanguage);
        }
        userRequestData.put("meta", this.domain.getMetaDataDM().getMetaInfo().toString());
        boolean z = this.sdkConfigurationDM.getBoolean(SDKConfigurationDM.ENABLE_FULL_PRIVACY);
        Object customIssueFieldData = this.domain.getCustomIssueFieldDM().getCustomIssueFieldData();
        if (customIssueFieldData != null) {
            userRequestData.put("custom_fields", customIssueFieldData.toString());
        }
        if (!StringUtils.isEmpty(str)) {
            userRequestData.put("greeting", str);
        }
        if (!StringUtils.isEmpty(str2)) {
            userRequestData.put("user_message", str2);
        }
        userRequestData.put("is_prefilled", String.valueOf(conversation.isAutoFilledPreIssue));
        try {
            Conversation readableConversation = this.platform.getResponseParser().parseReadableConversation(new GuardOKNetwork(new MetaCorrectedNetwork(new TSCorrectedNetwork(new AuthenticationFailureNetwork(new IdempotentNetwork(new POSTNetwork(CREATE_PRE_ISSUE_ROUTE, this.domain, this.platform), this.platform, new SuccessOrNonRetriableStatusCodeIdempotentPolicy(), CREATE_PRE_ISSUE_ROUTE, CREATE_PRE_ISSUE_UNIQUE_MAPPING_KEY)), this.platform), this.platform)).makeRequest(new RequestData(userRequestData)).responseString);
            if (conversation.serverId == null) {
                conversation.serverId = readableConversation.serverId;
            }
            conversation.issueType = readableConversation.issueType;
            conversation.title = readableConversation.title;
            conversation.setCreatedAt(readableConversation.getCreatedAt());
            conversation.setEpochCreatedAtTime(readableConversation.getEpochCreatedAtTime());
            conversation.updatedAt = readableConversation.updatedAt;
            conversation.publishId = readableConversation.publishId;
            conversation.showAgentName = readableConversation.showAgentName;
            conversation.state = readableConversation.state;
            conversation.wasFullPrivacyEnabledAtCreation = z;
            conversation.userLocalId = this.userDM.getLocalId().longValue();
            this.conversationDAO.deleteMessagesForConversation(conversation.localId.longValue());
            conversation.messageDMs = readableConversation.messageDMs;
            for (MessageDM messageDM : conversation.messageDMs) {
                messageDM.conversationLocalId = conversation.localId;
                if (messageDM instanceof AdminMessageDM) {
                    messageDM.deliveryState = 1;
                } else if (messageDM instanceof UserMessageDM) {
                    messageDM.deliveryState = 2;
                }
            }
            conversation.preConversationServerId = readableConversation.preConversationServerId;
            this.domain.getUserManagerDM().updateIssueExists(this.userDM, true);
            this.domain.getUserManagerDM().sendPushToken();
            this.conversationDAO.updateConversation(conversation);
            if (StringUtils.isEmpty(str2)) {
                str2 = "";
            }
            this.domain.getDelegate().newConversationStarted(str2);
            if (IssueType.ISSUE.equals(readableConversation.issueType)) {
                HSLogger.d(TAG, "Preissue creation skipped, issue created directly.");
                this.conversationManager.sendConversationPostedEvent(readableConversation);
            }
        } catch (RootAPIException e) {
            if (e.exceptionType == NetworkException.INVALID_AUTH_TOKEN || e.exceptionType == NetworkException.AUTH_TOKEN_NOT_PROVIDED) {
                this.domain.getAuthenticationFailureDM().notifyAuthenticationFailure(this.userDM, e.exceptionType);
            }
            throw e;
        }
    }

    private String getCampaignUID() {
        ICampaignsModuleAPIs campaignModuleAPIs = this.platform.getCampaignModuleAPIs();
        if (campaignModuleAPIs == null) {
            return null;
        }
        return campaignModuleAPIs.getUserIdentifier();
    }

    private String getCampaignDID() {
        ICampaignsModuleAPIs campaignModuleAPIs = this.platform.getCampaignModuleAPIs();
        if (campaignModuleAPIs == null) {
            return null;
        }
        return campaignModuleAPIs.getDeviceIdentifier();
    }

    public boolean isCreateConversationInProgress() {
        return this.isCreateConversationInProgress;
    }

    public ConversationInbox fetchConversationUpdates() {
        ConversationInbox conversationInboxFetchConversationUpdatesInternal;
        synchronized (fetchConversationUpdatesLock) {
            conversationInboxFetchConversationUpdatesInternal = fetchConversationUpdatesInternal(this.conversationInboxDAO.getConversationInboxTimestamp(this.userDM.getLocalId().longValue()));
        }
        return conversationInboxFetchConversationUpdatesInternal;
    }

    public ConversationInbox fetchInitialConversationUpdates() {
        ConversationInbox conversationInboxFetchConversationUpdatesInternal;
        synchronized (fetchConversationUpdatesLock) {
            conversationInboxFetchConversationUpdatesInternal = fetchConversationUpdatesInternal(null);
        }
        return conversationInboxFetchConversationUpdatesInternal;
    }

    private Network buildForwardPollerNetwork() {
        return new GuardOKNetwork(new TSCorrectedNetwork(new FailedAPICallNetworkDecorator(new AuthenticationFailureNetwork(new POSTNetwork("/conversations/updates/", this.domain, this.platform))), this.platform));
    }

    private RequestData buildForwardPollerRequestData(String str) {
        HashMap<String, String> userRequestData = NetworkDataRequestUtil.getUserRequestData(this.userDM);
        if (!StringUtils.isEmpty(str)) {
            userRequestData.put("cursor", str);
        }
        Conversation lastViewableSyncedConversation = getLastViewableSyncedConversation();
        if (lastViewableSyncedConversation != null) {
            if (!StringUtils.isEmpty(lastViewableSyncedConversation.serverId)) {
                userRequestData.put(AnalyticsEventKey.ISSUE_ID, lastViewableSyncedConversation.serverId);
            } else if (!StringUtils.isEmpty(lastViewableSyncedConversation.preConversationServerId)) {
                userRequestData.put(AnalyticsEventKey.PREISSUE_ID, lastViewableSyncedConversation.preConversationServerId);
            }
        }
        userRequestData.put("ucrm", String.valueOf(this.userCanReadMessages));
        return new RequestData(userRequestData);
    }

    private ConversationInbox fetchConversationUpdatesInternal(String str) {
        ViewableConversation aliveViewableConversation;
        Network networkBuildForwardPollerNetwork = buildForwardPollerNetwork();
        RequestData requestDataBuildForwardPollerRequestData = buildForwardPollerRequestData(str);
        try {
            ConversationInbox conversationInbox = this.platform.getResponseParser().parseConversationInbox(networkBuildForwardPollerNetwork.makeRequest(requestDataBuildForwardPollerRequestData).responseString);
            this.domain.getUserManagerDM().updateIssueExists(this.userDM, conversationInbox.issueExists);
            if (!requestDataBuildForwardPollerRequestData.body.containsKey("cursor") && conversationInbox.hasOlderMessages != null) {
                this.conversationInboxDAO.saveHasOlderMessages(this.userDM.getLocalId().longValue(), conversationInbox.hasOlderMessages.booleanValue());
            }
            merge(conversationInbox.conversations);
            this.conversationInboxDAO.saveConversationInboxTimestamp(this.userDM.getLocalId().longValue(), conversationInbox.cursor);
            return conversationInbox;
        } catch (RootAPIException e) {
            if (e.exceptionType == NetworkException.INVALID_AUTH_TOKEN || e.exceptionType == NetworkException.AUTH_TOKEN_NOT_PROVIDED) {
                this.domain.getAuthenticationFailureDM().notifyAuthenticationFailure(this.userDM, e.exceptionType);
            } else if ((e.exceptionType instanceof NetworkException) && (aliveViewableConversation = getAliveViewableConversation()) != null && aliveViewableConversation.isVisibleOnUI()) {
                aliveViewableConversation.getConversationVMCallback().onConversationInboxPollFailure();
            }
            throw e;
        }
    }

    private void merge(List<Conversation> list) {
        if (ListUtils.isEmpty(list)) {
            return;
        }
        List<Conversation> conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue());
        Set<Conversation> hashSet = new HashSet<>();
        Map<Long, ConversationUpdate> map = new HashMap<>();
        Set<Conversation> hashSet2 = new HashSet<>();
        if (list.size() > 1) {
            ConversationUtil.sortConversationsBasedOnCreatedAt(list);
        }
        merge(conversationsWithoutMessages, Filters.filter(list, ConversationPredicates.allMessagesAfterLastMessageInDbPredicate(this.conversationManager)), hashSet, hashSet2, map);
        for (Conversation conversation : hashSet) {
            this.conversationManager.clearMessageUpdates(conversation, map.get(conversation.localId));
        }
        List<Conversation> arrayList = new ArrayList<>();
        arrayList.addAll(hashSet);
        arrayList.addAll(hashSet2);
        checkForReOpen(arrayList);
        markStatusAsResolutionAcceptedIfResolved(hashSet);
        if (!this.userDM.isPushTokenSynced() && this.sdkConfigurationDM.getBoolean(SDKConfigurationDM.ENABLE_IN_APP_NOTIFICATION)) {
            checkAndGenerateNotification(arrayList);
        }
        sendUnreadCountUpdate();
    }

    private void sendUnreadCountUpdate() {
        final FetchDataFromThread<Integer, Integer> fetchDataFromThread;
        if (this.fetchConversationUpdatesListenerReference == null || (fetchDataFromThread = this.fetchConversationUpdatesListenerReference.get()) == null) {
            return;
        }
        this.domain.runOnUI(new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.3
            @Override // com.helpshift.common.domain.F
            public void f() {
                fetchDataFromThread.onDataFetched(Integer.valueOf(ConversationController.this.getNotificationCountSync()));
            }
        });
    }

    private void markStatusAsResolutionAcceptedIfResolved(Collection<Conversation> collection) {
        for (Conversation conversation : collection) {
            if (conversation.state == IssueState.RESOLUTION_REQUESTED && !conversation.isInPreIssueMode() && !this.sdkConfigurationDM.shouldShowConversationResolutionQuestion()) {
                this.conversationManager.markConversationResolutionStatus(conversation, true);
            }
        }
    }

    private void clearRequestIdForPendingCreateConversationCall(List<Conversation> list) {
        String pendingRequestId = this.platform.getNetworkRequestDAO().getPendingRequestId(CREATE_ISSUE_ROUTE, CREATE_ISSUE_UNIQUE_MAPPING_KEY);
        String pendingRequestId2 = this.platform.getNetworkRequestDAO().getPendingRequestId(CREATE_PRE_ISSUE_ROUTE, CREATE_PRE_ISSUE_UNIQUE_MAPPING_KEY);
        if (pendingRequestId == null && pendingRequestId2 == null) {
            return;
        }
        for (Conversation conversation : list) {
            if (conversation.createdRequestId != null) {
                if (conversation.createdRequestId.equals(pendingRequestId)) {
                    this.platform.getNetworkRequestDAO().deletePendingRequestId(CREATE_ISSUE_ROUTE, CREATE_ISSUE_UNIQUE_MAPPING_KEY);
                } else if (conversation.createdRequestId.equals(pendingRequestId2)) {
                    this.platform.getNetworkRequestDAO().deletePendingRequestId(CREATE_PRE_ISSUE_ROUTE, CREATE_PRE_ISSUE_UNIQUE_MAPPING_KEY);
                }
            }
        }
    }

    private ViewableConversation getAliveViewableConversation() {
        if (this.aliveViewableConversation == null || this.aliveViewableConversation.get() == null) {
            return null;
        }
        return this.aliveViewableConversation.get();
    }

    private void checkAndGenerateNotification(List<Conversation> list) {
        for (Conversation conversation : list) {
            if (shouldShowInAppNotification(conversation)) {
                conversation.userLocalId = this.userDM.getLocalId().longValue();
                showInAppNotification(conversation, getMessageCountForShowingInAppNotification(conversation));
            }
        }
    }

    private void showInAppNotification(Conversation conversation, int i) {
        if (i > 0) {
            showNotificationOnUI(conversation.localId, conversation.localUUID, i, this.platform.getDevice().getAppName(), true);
            updateInAppNotificationCountCache(conversation.localUUID, i);
        }
    }

    private int getInAppNotificationCountCache(String str) {
        Integer num = this.inAppNotificationMessageCountMap.get(str);
        if (num == null) {
            return -1;
        }
        return num.intValue();
    }

    private void updateInAppNotificationCountCache(String str, int i) {
        this.inAppNotificationMessageCountMap.put(str, Integer.valueOf(i));
    }

    private void clearInAppNotificationCountCache() {
        this.inAppNotificationMessageCountMap.clear();
    }

    private boolean shouldShowInAppNotification(Conversation conversation) {
        if (this.sdkConfigurationDM.getBoolean(SDKConfigurationDM.ENABLE_IN_APP_NOTIFICATION)) {
            return canShowNotificationForConversation(conversation);
        }
        return false;
    }

    private int getMessageCountForShowingInAppNotification(Conversation conversation) {
        int inAppNotificationCountCache = getInAppNotificationCountCache(conversation.localUUID);
        int unSeenMessageCount = this.conversationManager.getUnSeenMessageCount(conversation);
        if (unSeenMessageCount > 0 && unSeenMessageCount != inAppNotificationCountCache) {
            return unSeenMessageCount;
        }
        return 0;
    }

    private boolean canShowNotificationForConversation(Conversation conversation) {
        Conversation activeConversation;
        if (conversation == null || this.userDM.getLocalId().longValue() != conversation.userLocalId || StringUtils.isEmpty(conversation.localUUID)) {
            return false;
        }
        ViewableConversation aliveViewableConversation = getAliveViewableConversation();
        if (aliveViewableConversation != null && aliveViewableConversation.isVisibleOnUI()) {
            return false;
        }
        if (aliveViewableConversation == null) {
            activeConversation = getActiveConversationFromStorage();
        } else {
            activeConversation = aliveViewableConversation.getActiveConversation();
        }
        if (activeConversation != null) {
            return conversation.localUUID.equals(activeConversation.localUUID);
        }
        return true;
    }

    private void showNotificationOnUI(final Long l, final String str, final int i, final String str2, final boolean z) {
        if (i > 0) {
            this.domain.runOnUI(new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.4
                @Override // com.helpshift.common.domain.F
                public void f() {
                    ConversationController.this.platform.showNotification(l, str, i, str2, z);
                }
            });
        }
    }

    private void checkForReOpen(List<Conversation> list) {
        boolean zCheckForReOpen;
        Conversation activeConversationFromUIOrStorage = getActiveConversationFromUIOrStorage();
        String str = null;
        boolean z = false;
        if (activeConversationFromUIOrStorage != null) {
            if (activeConversationFromUIOrStorage.isInPreIssueMode()) {
                z = true;
            } else {
                str = activeConversationFromUIOrStorage.serverId;
            }
        }
        ViewableConversation aliveViewableConversation = getAliveViewableConversation();
        for (Conversation conversation : list) {
            conversation.userLocalId = this.userDM.getLocalId().longValue();
            if (aliveViewableConversation != null && aliveViewableConversation.isActiveConversationEqual(conversation)) {
                zCheckForReOpen = aliveViewableConversation.checkForReopen(this.conversationViewState, str, z);
            } else {
                zCheckForReOpen = this.conversationManager.checkForReOpen(conversation, this.conversationViewState, str, z);
            }
            if (zCheckForReOpen && shouldShowInAppNotification(activeConversationFromUIOrStorage)) {
                showInAppNotification(activeConversationFromUIOrStorage, getMessageCountForShowingInAppNotification(activeConversationFromUIOrStorage));
            }
        }
    }

    void putConversations(Set<Conversation> set, Set<Conversation> set2, Map<Long, ConversationUpdate> map) {
        Iterator<Conversation> it = set.iterator();
        while (it.hasNext()) {
            it.next().userLocalId = this.userDM.getLocalId().longValue();
        }
        Iterator<Conversation> it2 = set2.iterator();
        while (it2.hasNext()) {
            it2.next().userLocalId = this.userDM.getLocalId().longValue();
        }
        this.conversationDAO.updateConversations(new ArrayList(set), map);
        this.conversationDAO.insertConversations(new ArrayList(set2));
    }

    /* JADX WARN: Code duplicated, block: B:38:0x00ec  */
    /* JADX WARN: Code duplicated, block: B:40:0x0100  */
    /* JADX WARN: Code duplicated, block: B:41:0x0109  */
    /* JADX WARN: Code duplicated, block: B:44:0x0114  */
    /* JADX WARN: Code duplicated, block: B:45:0x0118  */
    /* JADX WARN: Code duplicated, block: B:47:0x0121  */
    /* JADX WARN: Code duplicated, block: B:49:0x0127  */
    /* JADX WARN: Code duplicated, block: B:51:0x0133  */
    private void merge(List<Conversation> list, List<Conversation> list2, Set<Conversation> set, Set<Conversation> set2, Map<Long, ConversationUpdate> map) {
        ViewableConversation aliveViewableConversation;
        Conversation conversation;
        boolean z;
        IssueState issueState;
        ConversationUpdate conversationUpdate;
        String pendingRequestId;
        ArrayList arrayList = new ArrayList();
        HashMap map2 = new HashMap();
        HashMap map3 = new HashMap();
        HashMap map4 = new HashMap();
        for (Conversation conversation2 : list) {
            conversation2.userLocalId = this.userDM.getLocalId().longValue();
            if (!StringUtils.isEmpty(conversation2.serverId)) {
                map2.put(conversation2.serverId, conversation2);
            } else if (!StringUtils.isEmpty(conversation2.preConversationServerId)) {
                map3.put(conversation2.preConversationServerId, conversation2);
            } else if (conversation2.isInPreIssueMode() && (pendingRequestId = this.platform.getNetworkRequestDAO().getPendingRequestId(CREATE_PRE_ISSUE_ROUTE, CREATE_PRE_ISSUE_UNIQUE_MAPPING_KEY)) != null) {
                map4.put(pendingRequestId, conversation2);
            }
        }
        int i = 0;
        boolean z2 = false;
        while (i < list2.size()) {
            Conversation conversation3 = list2.get(i);
            conversation3.userLocalId = this.userDM.getLocalId().longValue();
            String str = conversation3.serverId;
            String str2 = conversation3.preConversationServerId;
            String str3 = conversation3.createdRequestId;
            Conversation conversation4 = null;
            if (map2.containsKey(str)) {
                conversation4 = (Conversation) map2.get(str);
            } else if (map3.containsKey(str2)) {
                conversation4 = (Conversation) map3.get(str2);
            } else {
                if (!StringUtils.isEmpty(str3) && map4.containsKey(str3)) {
                    conversation = (Conversation) map4.get(str3);
                    if (conversation != null) {
                        this.conversationDAO.deleteMessagesForConversation(conversation.localId.longValue());
                    }
                    if (IssueType.ISSUE.equals(conversation3.issueType)) {
                        HSLogger.d(TAG, "Preissue creation was skipped, issue created directly. Handling idempotent case for it.");
                        this.conversationManager.sendConversationPostedEvent(conversation3);
                    }
                    z = true;
                }
                if (conversation != null) {
                    conversation.userLocalId = this.userDM.getLocalId().longValue();
                    if (map.containsKey(conversation.localId)) {
                        conversationUpdate = map.get(conversation.localId);
                    } else {
                        conversationUpdate = new ConversationUpdate();
                    }
                    if (conversation3.isInPreIssueMode()) {
                        mergePreIssue(conversation, conversation3, set, conversationUpdate);
                    } else {
                        mergeIssue(conversation, conversation3, set, conversationUpdate);
                    }
                    map.put(conversation.localId, conversationUpdate);
                } else {
                    if (conversation3.isInPreIssueMode()) {
                        conversation3.lastUserActivityTime = System.currentTimeMillis();
                        if (conversation3.state == IssueState.RESOLUTION_REQUESTED) {
                            conversation3.state = IssueState.RESOLUTION_ACCEPTED;
                        }
                    }
                    issueState = conversation3.state;
                    if (issueState != null && ((issueState == IssueState.RESOLUTION_ACCEPTED || issueState == IssueState.RESOLUTION_REJECTED || issueState == IssueState.REJECTED || issueState == IssueState.ARCHIVED) && i != list2.size() - 1)) {
                        conversation3.isStartNewConversationClicked = true;
                    }
                    if (issueState != null && conversation3.isRedacted && conversation3.state == IssueState.RESOLUTION_REQUESTED) {
                        conversation3.isStartNewConversationClicked = true;
                        conversation3.state = IssueState.RESOLUTION_ACCEPTED;
                    }
                    arrayList.add(conversation3);
                }
                i++;
                z2 = z;
            }
            z = z2;
            conversation = conversation4;
            if (conversation != null) {
                conversation.userLocalId = this.userDM.getLocalId().longValue();
                if (map.containsKey(conversation.localId)) {
                    conversationUpdate = map.get(conversation.localId);
                } else {
                    conversationUpdate = new ConversationUpdate();
                }
                if (conversation3.isInPreIssueMode()) {
                    mergePreIssue(conversation, conversation3, set, conversationUpdate);
                } else {
                    mergeIssue(conversation, conversation3, set, conversationUpdate);
                }
                map.put(conversation.localId, conversationUpdate);
            } else {
                if (conversation3.isInPreIssueMode()) {
                    conversation3.lastUserActivityTime = System.currentTimeMillis();
                    if (conversation3.state == IssueState.RESOLUTION_REQUESTED) {
                        conversation3.state = IssueState.RESOLUTION_ACCEPTED;
                    }
                }
                issueState = conversation3.state;
                if (issueState != null) {
                    conversation3.isStartNewConversationClicked = true;
                }
                if (issueState != null) {
                    conversation3.isStartNewConversationClicked = true;
                    conversation3.state = IssueState.RESOLUTION_ACCEPTED;
                }
                arrayList.add(conversation3);
            }
            i++;
            z2 = z;
        }
        if (arrayList.size() <= 1) {
            set2.addAll(arrayList);
        } else {
            ArrayList arrayList2 = new ArrayList(arrayList);
            for (int size = arrayList2.size() - 1; size >= 0; size--) {
                Conversation conversation5 = (Conversation) arrayList2.get(size);
                if (!conversation5.isInPreIssueMode()) {
                    for (int i2 = size - 1; i2 >= 0; i2--) {
                        Conversation conversation6 = (Conversation) arrayList2.get(i2);
                        if (!StringUtils.isEmpty(conversation5.preConversationServerId) && conversation5.preConversationServerId.equals(conversation6.preConversationServerId) && conversation5.serverId.equals(conversation6.serverId)) {
                            conversation5.messageDMs.addAll(conversation6.messageDMs);
                            arrayList.remove(conversation6);
                            break;
                        }
                    }
                }
            }
            set2.addAll(arrayList);
        }
        clearRequestIdForPendingCreateConversationCall(list2);
        putConversations(set, set2, map);
        if (!z2 || (aliveViewableConversation = getAliveViewableConversation()) == null) {
            return;
        }
        aliveViewableConversation.handleIdempotentPreIssueCreationSuccess();
    }

    public ViewableConversation getViewableConversation(boolean z, Long l) {
        ViewableConversation aliveViewableConversation;
        ViewableConversation viewableSingleConversation;
        if (z) {
            aliveViewableConversation = getAliveViewableConversation();
            if (aliveViewableConversation != null && aliveViewableConversation.getType() == ViewableConversation.ConversationType.SINGLE) {
                removeInMemoryConversation();
                aliveViewableConversation = null;
            }
            if (aliveViewableConversation == null) {
                viewableSingleConversation = new ViewableConversationHistory(this.platform, this.domain, this.userDM, new ConversationHistoryLoader(this.platform, this.userDM, this.remoteConversationLoader, 100L), this.conversationManager);
                viewableSingleConversation.init();
                if (ListUtils.isEmpty(viewableSingleConversation.getAllConversations())) {
                    viewableSingleConversation.onNewConversationStarted(createLocalPreIssueConversation());
                }
                aliveViewableConversation = viewableSingleConversation;
            }
        } else {
            aliveViewableConversation = getAliveViewableConversation(l);
            if (aliveViewableConversation != null && aliveViewableConversation.getType() == ViewableConversation.ConversationType.HISTORY) {
                removeInMemoryConversation();
                aliveViewableConversation = null;
            }
            if (aliveViewableConversation == null) {
                viewableSingleConversation = new ViewableSingleConversation(this.platform, this.domain, this.userDM, new SingleConversationLoader(this.platform, this.userDM, l, this.remoteConversationLoader, 100L), this.conversationManager);
                viewableSingleConversation.init();
                aliveViewableConversation = viewableSingleConversation;
            }
        }
        aliveViewableConversation.setLiveUpdateDM(this.liveUpdateDM);
        setAliveConversation(aliveViewableConversation);
        return aliveViewableConversation;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public ViewableConversation getAliveViewableConversation(Long l) {
        if (this.aliveViewableConversation == null || this.aliveViewableConversation.get() == null) {
            return null;
        }
        ViewableConversation viewableConversation = this.aliveViewableConversation.get();
        if (l.equals(viewableConversation.getActiveConversation().localId)) {
            return viewableConversation;
        }
        return null;
    }

    public boolean shouldOpenConversationFromNotification(long j) {
        Conversation conversationWithoutMessages;
        ViewableConversation aliveViewableConversation = getAliveViewableConversation(Long.valueOf(j));
        if ((aliveViewableConversation != null && aliveViewableConversation.getActiveConversation() != null) || (conversationWithoutMessages = this.conversationDAO.readConversationWithoutMessages(Long.valueOf(j))) == null) {
            return aliveViewableConversation != null && aliveViewableConversation.shouldOpen();
        }
        conversationWithoutMessages.userLocalId = this.userDM.getLocalId().longValue();
        return this.conversationManager.shouldOpen(conversationWithoutMessages);
    }

    public Conversation getActiveConversationOrPreIssue() {
        Conversation activeConversationFromStorage = getActiveConversationFromStorage();
        return (activeConversationFromStorage == null && this.sdkConfigurationDM.getBoolean(SDKConfigurationDM.CONVERSATIONAL_ISSUE_FILING)) ? createLocalPreIssueConversation() : activeConversationFromStorage;
    }

    public Conversation getActiveConversationFromStorage() {
        if (!this.sdkConfigurationDM.getBoolean(SDKConfigurationDM.DISABLE_IN_APP_CONVERSATION)) {
            List<Conversation> conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue());
            ArrayList arrayList = new ArrayList();
            for (Conversation conversation : conversationsWithoutMessages) {
                conversation.userLocalId = this.userDM.getLocalId().longValue();
                if (this.conversationManager.shouldOpen(conversation)) {
                    arrayList.add(conversation);
                }
            }
            if (arrayList.size() > 0) {
                return ConversationUtil.getLastConversationBasedOnCreatedAt(arrayList);
            }
        }
        return null;
    }

    public Conversation getOpenConversationWithMessages() {
        List<Conversation> conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue());
        ArrayList arrayList = new ArrayList();
        if (conversationsWithoutMessages.isEmpty()) {
            return null;
        }
        for (Conversation conversation : conversationsWithoutMessages) {
            conversation.userLocalId = this.userDM.getLocalId().longValue();
            if (conversation.isIssueInProgress()) {
                arrayList.add(conversation);
            }
        }
        if (arrayList.isEmpty()) {
            return null;
        }
        Conversation lastConversationBasedOnCreatedAt = ConversationUtil.getLastConversationBasedOnCreatedAt(arrayList);
        lastConversationBasedOnCreatedAt.setMessageDMs(this.conversationDAO.readMessages(lastConversationBasedOnCreatedAt.localId.longValue()));
        return lastConversationBasedOnCreatedAt;
    }

    public Conversation createLocalPreIssueConversation() {
        ValuePair<String, Long> currentAdjustedTimeForStorage = HSDateFormatSpec.getCurrentAdjustedTimeForStorage(this.platform);
        String str = currentAdjustedTimeForStorage.first;
        long jLongValue = currentAdjustedTimeForStorage.second.longValue();
        Conversation conversation = new Conversation("Pre Issue Conversation", IssueState.NEW, str, jLongValue, str, null, null, false, IssueType.PRE_ISSUE);
        conversation.userLocalId = this.userDM.getLocalId().longValue();
        conversation.lastUserActivityTime = System.currentTimeMillis();
        this.conversationDAO.insertPreIssueConversation(conversation);
        String string = this.sdkConfigurationDM.getString(SDKConfigurationDM.CONVERSATION_GREETING_MESSAGE);
        if (!StringUtils.isEmpty(string)) {
            AdminMessageDM adminMessageDM = new AdminMessageDM(null, string, str, jLongValue, "");
            adminMessageDM.conversationLocalId = conversation.localId;
            adminMessageDM.deliveryState = 1;
            adminMessageDM.setDependencies(this.domain, this.platform);
            this.conversationDAO.insertOrUpdateMessage(adminMessageDM);
            conversation.messageDMs.add(adminMessageDM);
        }
        return conversation;
    }

    public boolean isActiveConversationActionable() {
        boolean z;
        boolean zIsMessageBoxVisible;
        ConversationVMCallback conversationVMCallback;
        ViewableConversation aliveViewableConversation = getAliveViewableConversation();
        Conversation activeConversation = aliveViewableConversation != null ? aliveViewableConversation.getActiveConversation() : null;
        if (activeConversation == null) {
            activeConversation = getActiveConversationFromStorage();
        }
        if (activeConversation == null || !this.conversationManager.isSynced(activeConversation)) {
            return false;
        }
        if ((activeConversation.isInPreIssueMode() && !StringUtils.isEmpty(activeConversation.preConversationServerId) && activeConversation.isIssueInProgress()) || activeConversation.isIssueInProgress() || activeConversation.state == IssueState.RESOLUTION_REQUESTED) {
            return true;
        }
        if (activeConversation.state == IssueState.RESOLUTION_REJECTED) {
            if (aliveViewableConversation == null || (conversationVMCallback = aliveViewableConversation.getConversationVMCallback()) == null) {
                z = false;
                zIsMessageBoxVisible = false;
            } else {
                zIsMessageBoxVisible = conversationVMCallback.isMessageBoxVisible();
                z = true;
            }
            if (z) {
                return zIsMessageBoxVisible;
            }
            boolean persistMessageBox = this.conversationInboxDAO.getPersistMessageBox(this.userDM.getLocalId().longValue());
            String userReplyDraft = this.conversationInboxDAO.getUserReplyDraft(this.userDM.getLocalId().longValue());
            if (persistMessageBox || !StringUtils.isEmpty(userReplyDraft)) {
                return true;
            }
        }
        return false;
    }

    public boolean shouldPersistMessageBox() {
        return this.conversationInboxDAO.getPersistMessageBox(this.userDM.getLocalId().longValue());
    }

    public void setPersistMessageBox(boolean z) {
        this.conversationInboxDAO.savePersistMessageBox(this.userDM.getLocalId().longValue(), z);
    }

    public void setConversationViewState(int i) {
        this.conversationViewState = i;
    }

    public void handlePushNotification(String str, String str2, String str3) {
        Conversation preConversationWithoutMessages;
        String str4;
        int i;
        if (IssueType.ISSUE.equals(str)) {
            preConversationWithoutMessages = this.conversationDAO.readConversationWithoutMessages(str2);
        } else if (IssueType.PRE_ISSUE.equals(str)) {
            preConversationWithoutMessages = this.conversationDAO.readPreConversationWithoutMessages(str2);
        } else {
            HSLogger.e(TAG, "Cannot handle push for unknown issue type. " + str);
            return;
        }
        if (preConversationWithoutMessages == null) {
            return;
        }
        if (StringUtils.isEmpty(str3)) {
            str3 = this.platform.getDevice().getAppName();
        }
        String str5 = str3;
        PushNotificationData pushNotificationData = this.conversationInboxDAO.getPushNotificationData(preConversationWithoutMessages.localUUID);
        if (pushNotificationData == null) {
            str4 = str5;
            i = 1;
        } else {
            int i2 = pushNotificationData.count + 1;
            str4 = pushNotificationData.title;
            i = i2;
        }
        this.conversationInboxDAO.setPushNotificationData(preConversationWithoutMessages.localUUID, new PushNotificationData(i, str4));
        if (i > 0 && canShowNotificationForConversation(preConversationWithoutMessages)) {
            showNotificationOnUI(preConversationWithoutMessages.localId, preConversationWithoutMessages.localUUID, i, str5, false);
        }
        sendUnreadCountUpdate();
    }

    public void resetPushNotificationCount(Conversation conversation) {
        this.conversationInboxDAO.setPushNotificationData(conversation.localUUID, null);
        this.domain.getDelegate().didReceiveNotification(0);
    }

    public void clearPushNotifications() {
        Iterator<Conversation> it = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue()).iterator();
        while (it.hasNext()) {
            clearNotification(it.next());
        }
    }

    public void showPushNotifications() {
        for (Conversation conversation : this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue())) {
            PushNotificationData pushNotificationData = this.conversationInboxDAO.getPushNotificationData(conversation.localUUID);
            if (pushNotificationData != null && pushNotificationData.count > 0) {
                showNotificationOnUI(conversation.localId, conversation.localUUID, pushNotificationData.count, pushNotificationData.title, false);
            }
        }
    }

    public void clearNotification(final Conversation conversation) {
        this.domain.runOnUI(new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.5
            @Override // com.helpshift.common.domain.F
            public void f() {
                ConversationController.this.platform.clearNotifications(conversation.localUUID);
            }
        });
        clearInAppNotificationCountCache();
    }

    public int getNotificationCountSync() {
        Conversation activeConversationFromUIOrStorage;
        if (this.userCanReadMessages || (activeConversationFromUIOrStorage = getActiveConversationFromUIOrStorage()) == null) {
            return 0;
        }
        int unSeenMessageCount = this.conversationManager.getUnSeenMessageCount(activeConversationFromUIOrStorage);
        PushNotificationData pushNotificationData = this.conversationInboxDAO.getPushNotificationData(activeConversationFromUIOrStorage.localUUID);
        return Math.max(unSeenMessageCount, pushNotificationData != null ? pushNotificationData.count : 0);
    }

    public ValuePair<Integer, Boolean> fetchConversationsAndGetNotificationCount() {
        if (this.userDM == null || !this.userDM.issueExists()) {
            return new ValuePair<>(-1, true);
        }
        if (this.userCanReadMessages) {
            return new ValuePair<>(0, true);
        }
        List<Conversation> conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue());
        if (ListUtils.isEmpty(conversationsWithoutMessages)) {
            return new ValuePair<>(0, true);
        }
        if (System.currentTimeMillis() - this.lastNotifCountFetchTime < (ConversationUtil.shouldPollActivelyForConversations(conversationsWithoutMessages) ? ACTIVE_ISSUE_NOTIFICATION_COUNT_TIMEOUT : INACTIVE_ISSUES_NOTIFICATION_COUNT_TIMEOUT)) {
            return new ValuePair<>(Integer.valueOf(getNotificationCountSync()), true);
        }
        this.lastNotifCountFetchTime = System.currentTimeMillis();
        fetchConversationUpdates();
        Conversation activeConversationFromUIOrStorage = getActiveConversationFromUIOrStorage();
        return new ValuePair<>(Integer.valueOf(activeConversationFromUIOrStorage != null ? this.conversationManager.getUnSeenMessageCount(activeConversationFromUIOrStorage) : 0), false);
    }

    public void resetLastNotificationCountFetchTime() {
        this.lastNotifCountFetchTime = 0L;
    }

    private Conversation getActiveConversationFromUIOrStorage() {
        ViewableConversation aliveViewableConversation = getAliveViewableConversation();
        if (aliveViewableConversation == null) {
            Conversation activeConversationFromStorage = getActiveConversationFromStorage();
            if (activeConversationFromStorage == null) {
                return null;
            }
            activeConversationFromStorage.userLocalId = this.userDM.getLocalId().longValue();
            return activeConversationFromStorage;
        }
        return aliveViewableConversation.getActiveConversation();
    }

    private Conversation getLastViewableSyncedConversation() {
        ViewableConversation aliveViewableConversation = getAliveViewableConversation();
        if (aliveViewableConversation != null) {
            Conversation activeConversation = aliveViewableConversation.getActiveConversation();
            return this.conversationManager.isSynced(activeConversation) ? activeConversation : getLastViewableSyncedConversationFromStorage();
        }
        return getLastViewableSyncedConversationFromStorage();
    }

    private Conversation getLastViewableSyncedConversationFromStorage() {
        List<Conversation> conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue());
        if (conversationsWithoutMessages.isEmpty()) {
            return null;
        }
        List listFilter = Filters.filter(conversationsWithoutMessages, ConversationPredicates.newSyncedConversationPredicate(this.conversationManager));
        List listFilter2 = Filters.filter(listFilter, ConversationPredicates.newInProgressConversationPredicate());
        if (ListUtils.isEmpty(listFilter)) {
            return null;
        }
        if (listFilter2.isEmpty()) {
            return ConversationUtil.getLastConversationBasedOnCreatedAt(listFilter);
        }
        return ConversationUtil.getLastConversationBasedOnCreatedAt(listFilter2);
    }

    public void deleteCachedFilesForResolvedConversations() {
        this.domain.runParallel(new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.6
            @Override // com.helpshift.common.domain.F
            public void f() {
                for (Conversation conversation : ConversationController.this.conversationDAO.readConversationsWithoutMessages(ConversationController.this.userDM.getLocalId().longValue())) {
                    conversation.userLocalId = ConversationController.this.userDM.getLocalId().longValue();
                    if (!ConversationController.this.conversationManager.shouldOpen(conversation)) {
                        ConversationController.this.conversationManager.deleteCachedScreenshotFiles(conversation);
                    }
                }
            }
        });
    }

    void resetPreIssueConversationsForUser(final UserDM userDM) {
        HSLogger.d(TAG, "Starting preissues reset.");
        List<Conversation> conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(userDM.getLocalId().longValue());
        if (conversationsWithoutMessages == null || conversationsWithoutMessages.size() == 0) {
            return;
        }
        long preissueResetInterval = this.sdkConfigurationDM.getPreissueResetInterval() * 1000;
        for (final Conversation conversation : conversationsWithoutMessages) {
            if (conversation.isInPreIssueMode()) {
                if (System.currentTimeMillis() - conversation.lastUserActivityTime >= preissueResetInterval) {
                    if (StringUtils.isEmpty(conversation.preConversationServerId) && StringUtils.isEmpty(conversation.serverId)) {
                        HSLogger.d(TAG, "Deleting offline preissue : " + conversation.localId);
                        this.conversationDAO.deleteConversation(conversation.localId.longValue());
                        removeInMemoryConversation();
                    } else if (conversation.isIssueInProgress() || conversation.state == IssueState.UNKNOWN) {
                        clearNotification(conversation);
                        this.domain.runParallel(new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.7
                            @Override // com.helpshift.common.domain.F
                            public void f() {
                                Conversation activeConversation;
                                try {
                                    HSLogger.d(ConversationController.TAG, "Reseting preissue on backend: " + conversation.preConversationServerId);
                                    HashMap<String, String> userRequestData = NetworkDataRequestUtil.getUserRequestData(userDM);
                                    userRequestData.put(ServerProtocol.DIALOG_PARAM_STATE, String.valueOf(IssueState.REJECTED.getValue()));
                                    new GuardOKNetwork(new TSCorrectedNetwork(new PUTNetwork(ConversationController.CREATE_PRE_ISSUE_ROUTE + conversation.preConversationServerId + "/", ConversationController.this.domain, ConversationController.this.platform), ConversationController.this.platform)).makeRequest(new RequestData(userRequestData));
                                    ViewableConversation aliveViewableConversation = ConversationController.this.getAliveViewableConversation(conversation.localId);
                                    if (aliveViewableConversation == null) {
                                        activeConversation = conversation;
                                    } else {
                                        activeConversation = aliveViewableConversation.getActiveConversation();
                                    }
                                    ConversationController.this.conversationManager.updateIssueStatus(activeConversation, IssueState.REJECTED);
                                } catch (RootAPIException e) {
                                    HSLogger.e(ConversationController.TAG, "Error resetting preissue : " + conversation.preConversationServerId, e);
                                    throw e;
                                }
                            }
                        });
                    }
                }
            }
        }
    }

    private void mergePreIssue(Conversation conversation, Conversation conversation2, Set<Conversation> set, ConversationUpdate conversationUpdate) {
        boolean zEquals;
        boolean zIsVisibleOnUI;
        String str = conversation2.preConversationServerId;
        ViewableConversation aliveViewableConversation = getAliveViewableConversation();
        if (aliveViewableConversation != null) {
            Conversation conversationFindMatchingPreIssueTypeConversation = findMatchingPreIssueTypeConversation(aliveViewableConversation, str);
            if (conversationFindMatchingPreIssueTypeConversation != null) {
                conversation = conversationFindMatchingPreIssueTypeConversation;
            }
            zEquals = str.equals(aliveViewableConversation.getActiveConversation().preConversationServerId);
            zIsVisibleOnUI = aliveViewableConversation.isVisibleOnUI();
        } else {
            zEquals = false;
            zIsVisibleOnUI = false;
        }
        this.conversationManager.sendConversationPostedEventOnPreIssueUpdate(conversation, conversation2);
        if (StringUtils.isEmpty(conversation.preConversationServerId) && conversation.isInPreIssueMode() && !StringUtils.isEmpty(str)) {
            if (zEquals) {
                aliveViewableConversation.handlePreIssueCreationSuccess();
            } else {
                this.conversationManager.handlePreIssueCreationSuccess(conversation);
            }
        }
        IssueState issueState = conversation.state;
        if (conversation.isInPreIssueMode()) {
            if (zEquals) {
                aliveViewableConversation.mergePreIssueForActiveConversation(conversation2, conversationUpdate);
            } else {
                this.conversationManager.mergePreIssue(conversation, conversation2, false, conversationUpdate);
            }
        } else if (!ListUtils.isEmpty(conversation2.messageDMs)) {
            this.conversationManager.updateMessageDMs(conversation, zEquals, conversation2.messageDMs, conversationUpdate);
        }
        if (!zIsVisibleOnUI) {
            this.conversationManager.checkAndIncrementMessageCount(conversation, issueState);
        }
        this.conversationManager.sendConversationEndedDelegateForPreIssue(conversation);
        set.add(conversation);
    }

    @Nullable
    private Conversation findMatchingPreIssueTypeConversation(ViewableConversation viewableConversation, String str) {
        for (Conversation conversation : viewableConversation.getAllConversations()) {
            if (!StringUtils.isEmpty(str) && str.equals(conversation.preConversationServerId)) {
                return conversation;
            }
        }
        return null;
    }

    @Nullable
    private Conversation findMatchingIssueTypeConversation(ViewableConversation viewableConversation, String str) {
        for (Conversation conversation : viewableConversation.getAllConversations()) {
            if (!StringUtils.isEmpty(str) && str.equals(conversation.serverId)) {
                return conversation;
            }
        }
        return null;
    }

    private void mergeIssue(Conversation conversation, Conversation conversation2, Set<Conversation> set, ConversationUpdate conversationUpdate) {
        boolean zEquals;
        boolean zIsVisibleOnUI;
        Conversation activeConversationFromStorage;
        ViewableConversation aliveViewableConversation = getAliveViewableConversation();
        if (aliveViewableConversation != null) {
            Conversation conversationFindMatchingIssueTypeConversation = findMatchingIssueTypeConversation(aliveViewableConversation, conversation2.serverId);
            if (conversationFindMatchingIssueTypeConversation != null) {
                conversation = conversationFindMatchingIssueTypeConversation;
            }
            zEquals = conversation2.serverId.equals(aliveViewableConversation.getActiveConversation().serverId);
            zIsVisibleOnUI = aliveViewableConversation.isVisibleOnUI();
        } else {
            zEquals = false;
            zIsVisibleOnUI = false;
        }
        IssueState issueState = conversation.state;
        if (zEquals) {
            aliveViewableConversation.mergeIssueForActiveConversation(conversation2, conversationUpdate);
        } else {
            this.conversationManager.mergeIssue(conversation, conversation2, false, conversationUpdate);
        }
        if ((aliveViewableConversation == null || !aliveViewableConversation.isVisibleOnUI()) && conversation.state == IssueState.REJECTED && (activeConversationFromStorage = getActiveConversationFromStorage()) != null && activeConversationFromStorage.localId.equals(conversation.localId)) {
            this.conversationManager.handleConversationEnded(conversation);
        }
        if (!zIsVisibleOnUI) {
            this.conversationManager.checkAndIncrementMessageCount(conversation, issueState);
        }
        set.add(conversation);
    }

    private void fetchConversationHistory() {
        synchronized (fetchConversationUpdatesLock) {
            this.remoteConversationLoader.loadMoreMessages();
        }
    }

    @Override // com.helpshift.account.domainmodel.IUserSyncExecutor
    public void executeUserSync() {
        fetchInitialConversationUpdates();
        List<Conversation> conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue());
        if (isAtLeastOneConversationNonActionable(conversationsWithoutMessages)) {
            return;
        }
        boolean zHasMoreMessage = this.remoteConversationLoader.hasMoreMessage();
        for (int i = 0; !isAtLeastOneConversationNonActionable(conversationsWithoutMessages) && zHasMoreMessage && i < 3; i++) {
            fetchConversationHistory();
            conversationsWithoutMessages = this.conversationDAO.readConversationsWithoutMessages(this.userDM.getLocalId().longValue());
            zHasMoreMessage = this.remoteConversationLoader.hasMoreMessage();
        }
    }

    private boolean isAtLeastOneConversationNonActionable(List<Conversation> list) {
        if (ListUtils.isEmpty(list)) {
            return false;
        }
        for (Conversation conversation : list) {
            conversation.userLocalId = this.userDM.getLocalId().longValue();
            if (!conversation.isIssueInProgress()) {
                return true;
            }
        }
        return false;
    }

    public Long getOldestConversationCreatedAtTime() {
        return this.conversationDAO.getOldestConversationCreatedAtTime(this.userDM.getLocalId().longValue());
    }

    public void redactConversations() {
        synchronized (fetchConversationUpdatesLock) {
            deleteConversationsAndMessages();
            if (this.aliveViewableConversation != null) {
                this.aliveViewableConversation.clear();
            }
            this.conversationInboxDAO.resetDataAfterConversationsDeletion(this.userDM.getLocalId().longValue());
        }
    }

    private class CreateConversationStateHolder {
        final String description;
        final ImagePickerFile imagePickerFile;
        private final F startNewConversationInternalF = new One(new F() { // from class: com.helpshift.conversation.domainmodel.ConversationController.CreateConversationStateHolder.1
            @Override // com.helpshift.common.domain.F
            public void f() throws Exception {
                ConversationController.this.startNewConversationInternal(CreateConversationStateHolder.this.description, CreateConversationStateHolder.this.userProvidedName, CreateConversationStateHolder.this.userProvidedEmail, CreateConversationStateHolder.this.imagePickerFile);
            }
        });
        final String userProvidedEmail;
        final String userProvidedName;

        CreateConversationStateHolder(String str, String str2, String str3, ImagePickerFile imagePickerFile) {
            this.description = str;
            this.userProvidedName = str2;
            this.userProvidedEmail = str3;
            this.imagePickerFile = imagePickerFile;
        }

        F getStartNewConversationInternalF() {
            return this.startNewConversationInternalF;
        }
    }
}
