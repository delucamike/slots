package com.helpshift.configuration.domainmodel;

import com.facebook.appevents.codeless.internal.Constants;
import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.account.domainmodel.UserManagerDM;
import com.helpshift.common.domain.Domain;
import com.helpshift.common.domain.network.ETagNetwork;
import com.helpshift.common.domain.network.GETNetwork;
import com.helpshift.common.domain.network.GuardOKNetwork;
import com.helpshift.common.domain.network.NetworkConstants;
import com.helpshift.common.domain.network.NetworkDataRequestUtil;
import com.helpshift.common.domain.network.NetworkErrorCodes;
import com.helpshift.common.domain.network.TSCorrectedNetwork;
import com.helpshift.common.exception.NetworkException;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.common.platform.KVStore;
import com.helpshift.common.platform.Platform;
import com.helpshift.common.platform.network.RequestData;
import com.helpshift.common.platform.network.Response;
import com.helpshift.common.platform.network.ResponseParser;
import com.helpshift.configuration.dto.RootApiConfig;
import com.helpshift.configuration.dto.RootInstallConfig;
import com.helpshift.configuration.response.PeriodicReview;
import com.helpshift.configuration.response.RootServerConfig;
import com.helpshift.util.HSLogger;
import java.io.Serializable;
import java.util.HashMap;
import java.util.Iterator;
import java.util.Map;
import java.util.Observable;

/* JADX INFO: loaded from: classes.dex */
public class SDKConfigurationDM extends Observable {
    public static final String ALLOW_USER_ATTACHMENTS = "allowUserAttachments";
    public static final String API_KEY = "apiKey";
    public static final String APP_REVIEWED = "app_reviewed";
    public static final String AUTO_FILL_FIRST_PREISSUE_MESSAGE = "autoFillFirstPreIssueMessage";
    public static final String BREADCRUMB_LIMIT = "breadcrumbLimit";
    public static final String CONVERSATIONAL_ISSUE_FILING = "conversationalIssueFiling";
    public static final String CONVERSATION_GREETING_MESSAGE = "conversationGreetingMessage";
    public static final String CONVERSATION_PRE_FILL_TEXT = "conversationPrefillText";
    public static final String CUSTOMER_SATISFACTION_SURVEY = "customerSatisfactionSurvey";
    public static final String DEBUG_LOG_LIMIT = "debugLogLimit";
    public static final String DEFAULT_FALLBACK_LANGUAGE_ENABLE = "defaultFallbackLanguageEnable";
    public static final String DISABLE_ANIMATION = "disableAnimations";
    public static final String DISABLE_APP_LAUNCH_EVENT = "disableAppLaunchEvent";
    public static final String DISABLE_ERROR_LOGGING = "disableErrorLogging";
    public static final String DISABLE_IN_APP_CONVERSATION = "disableInAppConversation";
    public static final String DOMAIN_NAME = "domainName";
    public static final String ENABLE_CONTACT_US = "enableContactUs";
    public static final String ENABLE_DEFAULT_CONVERSATIONAL_FILING = "enableDefaultConversationalFiling";
    public static final String ENABLE_FULL_PRIVACY = "fullPrivacy";
    public static final String ENABLE_IN_APP_NOTIFICATION = "enableInAppNotification";
    public static final String ENABLE_TYPING_INDICATOR = "enableTypingIndicator";
    public static final String ENABLE_TYPING_INDICATOR_AGENT = "enableTypingIndicatorAgent";
    public static final String FONT_PATH = "fontPath";
    public static final String GOTO_CONVERSATION_AFTER_CONTACT_US = "gotoConversationAfterContactUs";
    public static final String HELPSHIFT_BRANDING_DISABLE_AGENT = "disableHelpshiftBrandingAgent";
    public static final String HELPSHIFT_BRANDING_DISABLE_INSTALL = "disableHelpshiftBranding";
    public static final String HIDE_NAME_AND_EMAIL = "hideNameAndEmail";
    public static final String INBOX_POLLING_ENABLE = "inboxPollingEnable";
    public static final String INITIAL_USER_MESSAGE_TO_AUTOSEND_IN_PREISSUE = "initialUserMessageToAutoSendInPreissue";
    public static final String LAST_SUCCESSFUL_CONFIG_FETCH_TIME = "lastSuccessfulConfigFetchTime";
    private static final Long MINIMUM_PERIODIC_FETCH_INTERVAL = 60L;
    private static final Long MINIMUM_PREISSUE_RESET_INTERVAL = 43200L;
    public static final String NOTIFICATION_ICON_ID = "notificationIconId";
    public static final String NOTIFICATION_LARGE_ICON_ID = "notificationLargeIconId";
    public static final String NOTIFICATION_MUTE_ENABLE = "notificationMute";
    public static final String NOTIFICATION_SOUND_ID = "notificationSoundId";
    public static final String PERIODIC_FETCH_INTERVAL = "periodicFetchInterval";
    public static final String PERIODIC_REVIEW_ENABLED = "periodicReviewEnabled";
    public static final String PERIODIC_REVIEW_INTERVAL = "periodicReviewInterval";
    public static final String PERIODIC_REVIEW_TYPE = "periodicReviewType";
    public static final String PLATFORM_ID = "platformId";
    public static final String PLUGIN_VERSION = "pluginVersion";
    public static final String PREISSUE_RESET_INTERVAL = "preissueResetInterval";
    public static final String PROFILE_FORM_ENABLE = "profileFormEnable";
    public static final String REQUIRE_EMAIL = "requireEmail";
    public static final String REQUIRE_NAME_AND_EMAIL = "requireNameAndEmail";
    public static final String REVIEW_URL = "reviewUrl";
    public static final String RUNTIME_VERSION = "runtimeVersion";
    public static final String SDK_LANGUAGE = "sdkLanguage";
    public static final String SDK_TYPE = "sdkType";
    public static final String SHOULD_SHOW_CONVERSATION_HISTORY_AGENT = "showConversationHistoryAgent";
    public static final String SHOW_AGENT_NAME = "showAgentName";
    public static final String SHOW_CONVERSATION_INFO_SCREEN = "showConversationInfoScreen";
    public static final String SHOW_CONVERSATION_RESOLUTION_QUESTION_AGENT = "showConversationResolutionQuestionAgent";
    public static final String SHOW_CONVERSATION_RESOLUTION_QUESTION_API = "showConversationResolutionQuestion";
    public static final String SHOW_SEARCH_ON_NEW_CONVERSATION = "showSearchOnNewConversation";
    public static final String SUPPORT_NOTIFICATION_CHANNEL_ID = "supportNotificationChannelId";
    private static final String TAG = "Helpshift_SDKConfigDM";
    private final Domain domain;
    private final KVStore kvStore;
    private final Platform platform;
    private final ResponseParser responseParser;

    public SDKConfigurationDM(Domain domain, Platform platform) {
        this.domain = domain;
        this.platform = platform;
        this.responseParser = platform.getResponseParser();
        this.kvStore = platform.getKVStore();
    }

    public RootServerConfig fetchServerConfig(UserManagerDM userManagerDM) {
        UserDM activeUser = userManagerDM.getActiveUser();
        String str = NetworkConstants.SUPPORT_CONFIG_ROUTE;
        try {
            Response responseMakeRequest = new GuardOKNetwork(new ETagNetwork(new TSCorrectedNetwork(new GETNetwork(str, this.domain, this.platform), this.platform), this.platform, str)).makeRequest(new RequestData(NetworkDataRequestUtil.getUserRequestData(userManagerDM)));
            if (responseMakeRequest.responseString == null) {
                HSLogger.d(TAG, "SDK config data fetched but nothing to update.");
                updateLastSuccessfulConfigFetchTime();
                return null;
            }
            HSLogger.d(TAG, "SDK config data updated successfully");
            RootServerConfig configResponse = this.responseParser.parseConfigResponse(responseMakeRequest.responseString);
            updateServerConfig(configResponse);
            updateUserConfig(activeUser, configResponse, userManagerDM);
            updateLastSuccessfulConfigFetchTime();
            return configResponse;
        } catch (RootAPIException e) {
            if ((e.exceptionType instanceof NetworkException) && ((NetworkException) e.exceptionType).serverStatusCode == NetworkErrorCodes.CONTENT_UNCHANGED.intValue()) {
                updateLastSuccessfulConfigFetchTime();
            }
            throw e;
        }
    }

    private void updateUserConfig(UserDM userDM, RootServerConfig rootServerConfig, UserManagerDM userManagerDM) {
        userManagerDM.updateIssueExists(userDM, rootServerConfig.issueExists);
    }

    public void updateServerConfig(RootServerConfig rootServerConfig) {
        HashMap map = new HashMap();
        map.put(REQUIRE_NAME_AND_EMAIL, Boolean.valueOf(rootServerConfig.requireNameAndEmail));
        map.put(PROFILE_FORM_ENABLE, Boolean.valueOf(rootServerConfig.profileFormEnable));
        map.put(SHOW_AGENT_NAME, Boolean.valueOf(rootServerConfig.showAgentName));
        map.put(CUSTOMER_SATISFACTION_SURVEY, Boolean.valueOf(rootServerConfig.customerSatisfactionSurvey));
        map.put(DISABLE_IN_APP_CONVERSATION, Boolean.valueOf(rootServerConfig.disableInAppConversation));
        map.put(HELPSHIFT_BRANDING_DISABLE_AGENT, Boolean.valueOf(rootServerConfig.disableHelpshiftBranding));
        map.put(DEBUG_LOG_LIMIT, Integer.valueOf(rootServerConfig.debugLogLimit));
        map.put(BREADCRUMB_LIMIT, Integer.valueOf(rootServerConfig.breadcrumbLimit));
        map.put(REVIEW_URL, rootServerConfig.reviewUrl);
        PeriodicReview periodicReview = rootServerConfig.periodicReview;
        if (periodicReview == null) {
            periodicReview = new PeriodicReview(false, 0, null);
        }
        map.put(PERIODIC_REVIEW_ENABLED, Boolean.valueOf(periodicReview.isEnabled));
        map.put(PERIODIC_REVIEW_INTERVAL, Integer.valueOf(periodicReview.interval));
        map.put(PERIODIC_REVIEW_TYPE, periodicReview.type);
        map.put(CONVERSATION_GREETING_MESSAGE, rootServerConfig.conversationGreetingMessage);
        map.put(CONVERSATIONAL_ISSUE_FILING, Boolean.valueOf(rootServerConfig.conversationalIssueFiling));
        map.put(ENABLE_TYPING_INDICATOR_AGENT, Boolean.valueOf(rootServerConfig.enableTypingIndicator));
        map.put(SHOW_CONVERSATION_RESOLUTION_QUESTION_AGENT, Boolean.valueOf(rootServerConfig.showConversationResolutionQuestion));
        map.put(SHOULD_SHOW_CONVERSATION_HISTORY_AGENT, Boolean.valueOf(rootServerConfig.shouldShowConversationHistory));
        map.put(ALLOW_USER_ATTACHMENTS, Boolean.valueOf(rootServerConfig.allowUserAttachments));
        map.put(PERIODIC_FETCH_INTERVAL, Long.valueOf(rootServerConfig.periodicFetchInterval));
        map.put(PREISSUE_RESET_INTERVAL, Long.valueOf(rootServerConfig.preissueResetInterval));
        map.put(AUTO_FILL_FIRST_PREISSUE_MESSAGE, Boolean.valueOf(rootServerConfig.autoFillFirstPreissueMessage));
        this.kvStore.setKeyValues(map);
        setChanged();
        notifyObservers();
    }

    private void updateLastSuccessfulConfigFetchTime() {
        this.kvStore.setLong(LAST_SUCCESSFUL_CONFIG_FETCH_TIME, Long.valueOf(System.currentTimeMillis() / 1000));
    }

    public Long getLastSuccessfulConfigFetchTime() {
        return this.kvStore.getLong(LAST_SUCCESSFUL_CONFIG_FETCH_TIME, 0L);
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:29:0x005a  */
    public boolean getBoolean(String str) {
        boolean zBooleanValue = true;
        switch (str) {
            case "profileFormEnable":
            case "showAgentName":
            case "enableInAppNotification":
            case "defaultFallbackLanguageEnable":
            case "showConversationResolutionQuestionAgent":
            case "enableTypingIndicatorAgent":
            case "allowUserAttachments":
                break;
            case "conversationalIssueFiling":
                zBooleanValue = this.kvStore.getBoolean(ENABLE_DEFAULT_CONVERSATIONAL_FILING, false).booleanValue();
                break;
            default:
                zBooleanValue = false;
                break;
        }
        return this.kvStore.getBoolean(str, Boolean.valueOf(zBooleanValue)).booleanValue();
    }

    /* JADX WARN: Code duplicated, block: B:13:0x0023  */
    public Integer getInt(String str) {
        Integer num;
        switch (str) {
            case "debugLogLimit":
            case "breadcrumbLimit":
                num = 100;
                break;
            default:
                num = null;
                break;
        }
        return this.kvStore.getInt(str, num);
    }

    /* JADX WARN: Code duplicated, block: B:18:0x0032  */
    public String getString(String str) {
        String str2;
        switch (str) {
            case "reviewUrl":
            case "sdkLanguage":
                str2 = "";
                break;
            case "sdkType":
                str2 = Constants.PLATFORM;
                break;
            default:
                str2 = null;
                break;
        }
        return this.kvStore.getString(str, str2);
    }

    public PeriodicReview getPeriodicReview() {
        return new PeriodicReview(this.kvStore.getBoolean(PERIODIC_REVIEW_ENABLED, false).booleanValue(), this.kvStore.getInt(PERIODIC_REVIEW_INTERVAL, 0).intValue(), this.kvStore.getString(PERIODIC_REVIEW_TYPE, ""));
    }

    public void updateInstallConfig(RootInstallConfig rootInstallConfig) {
        HashMap map = new HashMap();
        map.put(SUPPORT_NOTIFICATION_CHANNEL_ID, rootInstallConfig.supportNotificationChannelId);
        map.put(FONT_PATH, rootInstallConfig.fontPath);
        HashMap map2 = new HashMap();
        map2.put(ENABLE_IN_APP_NOTIFICATION, rootInstallConfig.enableInAppNotification);
        map2.put(DEFAULT_FALLBACK_LANGUAGE_ENABLE, rootInstallConfig.enableDefaultFallbackLanguage);
        map2.put(INBOX_POLLING_ENABLE, rootInstallConfig.enableInboxPolling);
        map2.put(NOTIFICATION_MUTE_ENABLE, rootInstallConfig.enableNotificationMute);
        map2.put(DISABLE_ANIMATION, rootInstallConfig.disableAnimations);
        map2.put("disableHelpshiftBranding", rootInstallConfig.disableHelpshiftBranding);
        map2.put(DISABLE_ERROR_LOGGING, rootInstallConfig.disableErrorLogging);
        map2.put(DISABLE_APP_LAUNCH_EVENT, rootInstallConfig.disableAppLaunchEvent);
        map2.put(NOTIFICATION_SOUND_ID, rootInstallConfig.notificationSound);
        map2.put(NOTIFICATION_ICON_ID, rootInstallConfig.notificationIcon);
        map2.put(NOTIFICATION_LARGE_ICON_ID, rootInstallConfig.largeNotificationIcon);
        map2.put(SDK_TYPE, rootInstallConfig.sdkType);
        map2.put(PLUGIN_VERSION, rootInstallConfig.pluginVersion);
        map2.put(RUNTIME_VERSION, rootInstallConfig.runtimeVersion);
        removeNullValues(map2);
        map2.putAll(map);
        this.kvStore.setKeyValues(map2);
    }

    public boolean isHelpshiftBrandingDisabled() {
        return this.kvStore.getBoolean("disableHelpshiftBranding", false).booleanValue() || this.kvStore.getBoolean(HELPSHIFT_BRANDING_DISABLE_AGENT, false).booleanValue();
    }

    public boolean shouldShowConversationResolutionQuestion() {
        return getBoolean(SHOW_CONVERSATION_RESOLUTION_QUESTION_AGENT) || getBoolean(SHOW_CONVERSATION_RESOLUTION_QUESTION_API);
    }

    public void updateApiConfig(RootApiConfig rootApiConfig) {
        HashMap map = new HashMap();
        map.put(CONVERSATION_PRE_FILL_TEXT, rootApiConfig.conversationPrefillText);
        map.put(INITIAL_USER_MESSAGE_TO_AUTOSEND_IN_PREISSUE, rootApiConfig.initialUserMessageToAutoSend);
        HashMap map2 = new HashMap();
        map2.put(ENABLE_FULL_PRIVACY, rootApiConfig.enableFullPrivacy);
        map2.put(HIDE_NAME_AND_EMAIL, rootApiConfig.hideNameAndEmail);
        map2.put(REQUIRE_EMAIL, rootApiConfig.requireEmail);
        map2.put(SHOW_SEARCH_ON_NEW_CONVERSATION, rootApiConfig.showSearchOnNewConversation);
        map2.put(GOTO_CONVERSATION_AFTER_CONTACT_US, rootApiConfig.gotoConversationAfterContactUs);
        map2.put(SHOW_CONVERSATION_RESOLUTION_QUESTION_API, rootApiConfig.showConversationResolutionQuestion);
        map2.put(SHOW_CONVERSATION_INFO_SCREEN, rootApiConfig.showConversationInfoScreen);
        map2.put(ENABLE_TYPING_INDICATOR, rootApiConfig.enableTypingIndicator);
        if (rootApiConfig.enableContactUs != null) {
            map2.put(ENABLE_CONTACT_US, Integer.valueOf(rootApiConfig.enableContactUs.getValue()));
        }
        map2.put(ENABLE_DEFAULT_CONVERSATIONAL_FILING, rootApiConfig.enableDefaultConversationalFiling);
        removeNullValues(map2);
        map2.putAll(map);
        this.kvStore.setKeyValues(map2);
    }

    public RootApiConfig.EnableContactUs getEnableContactUs() {
        return RootApiConfig.EnableContactUs.fromInt(this.kvStore.getInt(ENABLE_CONTACT_US, 0).intValue());
    }

    public void setAppReviewed(boolean z) {
        this.kvStore.setBoolean(APP_REVIEWED, Boolean.valueOf(z));
    }

    public void setSdkLanguage(String str) {
        this.kvStore.setString(SDK_LANGUAGE, str);
    }

    public boolean shouldEnableTypingIndicator() {
        return getBoolean(ENABLE_TYPING_INDICATOR_AGENT) || getBoolean(ENABLE_TYPING_INDICATOR);
    }

    public boolean shouldCreateConversationAnonymously() {
        return getBoolean(ENABLE_FULL_PRIVACY) || !((getBoolean(REQUIRE_NAME_AND_EMAIL) && getBoolean(HIDE_NAME_AND_EMAIL)) || getBoolean(PROFILE_FORM_ENABLE));
    }

    public int getMinimumConversationDescriptionLength() {
        return this.platform.getMinimumConversationDescriptionLength();
    }

    private void removeNullValues(Map<String, Serializable> map) {
        Iterator<Map.Entry<String, Serializable>> it = map.entrySet().iterator();
        while (it.hasNext()) {
            if (it.next().getValue() == null) {
                it.remove();
            }
        }
    }

    public boolean shouldShowConversationHistory() {
        if (getBoolean(SHOULD_SHOW_CONVERSATION_HISTORY_AGENT) && getBoolean(CONVERSATIONAL_ISSUE_FILING)) {
            return !getBoolean(ENABLE_FULL_PRIVACY);
        }
        return false;
    }

    public long getPeriodicFetchInterval() {
        return Math.max(this.kvStore.getLong(PERIODIC_FETCH_INTERVAL, 0L).longValue(), MINIMUM_PERIODIC_FETCH_INTERVAL.longValue());
    }

    public long getPreissueResetInterval() {
        return Math.max(this.kvStore.getLong(PREISSUE_RESET_INTERVAL, 0L).longValue(), MINIMUM_PREISSUE_RESET_INTERVAL.longValue());
    }

    public boolean shouldAutoFillPreissueFirstMessage() {
        return this.kvStore.getBoolean(AUTO_FILL_FIRST_PREISSUE_MESSAGE, false).booleanValue();
    }
}
