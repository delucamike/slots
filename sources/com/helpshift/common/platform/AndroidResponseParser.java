package com.helpshift.common.platform;

import com.facebook.internal.NativeProtocol;
import com.facebook.internal.ServerProtocol;
import com.facebook.share.internal.MessengerShareContentUtility;
import com.facebook.share.internal.ShareConstants;
import com.helpshift.analytics.AnalyticsEventKey;
import com.helpshift.auth.dto.WebSocketAuthData;
import com.helpshift.common.exception.ParseException;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.common.platform.network.ResponseParser;
import com.helpshift.common.util.HSDateFormatSpec;
import com.helpshift.configuration.response.PeriodicReview;
import com.helpshift.configuration.response.RootServerConfig;
import com.helpshift.constants.Tables;
import com.helpshift.conversation.IssueType;
import com.helpshift.conversation.activeconversation.message.AcceptedAppReviewMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminAttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminBotControlMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminImageAttachmentMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminMessageDM;
import com.helpshift.conversation.activeconversation.message.AdminMessageWithOptionInputDM;
import com.helpshift.conversation.activeconversation.message.AdminMessageWithTextInputDM;
import com.helpshift.conversation.activeconversation.message.ConfirmationAcceptedMessageDM;
import com.helpshift.conversation.activeconversation.message.ConfirmationRejectedMessageDM;
import com.helpshift.conversation.activeconversation.message.FAQListMessageDM;
import com.helpshift.conversation.activeconversation.message.FAQListMessageWithOptionInputDM;
import com.helpshift.conversation.activeconversation.message.FollowupAcceptedMessageDM;
import com.helpshift.conversation.activeconversation.message.FollowupRejectedMessageDM;
import com.helpshift.conversation.activeconversation.message.MessageDM;
import com.helpshift.conversation.activeconversation.message.MessageType;
import com.helpshift.conversation.activeconversation.message.RequestAppReviewMessageDM;
import com.helpshift.conversation.activeconversation.message.RequestForReopenMessageDM;
import com.helpshift.conversation.activeconversation.message.RequestScreenshotMessageDM;
import com.helpshift.conversation.activeconversation.message.ScreenshotMessageDM;
import com.helpshift.conversation.activeconversation.message.UnsupportedAdminMessageWithInputDM;
import com.helpshift.conversation.activeconversation.message.UserBotControlMessageDM;
import com.helpshift.conversation.activeconversation.message.UserMessageDM;
import com.helpshift.conversation.activeconversation.message.UserResponseMessageForOptionInput;
import com.helpshift.conversation.activeconversation.message.UserResponseMessageForTextInputDM;
import com.helpshift.conversation.activeconversation.message.input.OptionInput;
import com.helpshift.conversation.activeconversation.model.Conversation;
import com.helpshift.conversation.dto.ConversationHistory;
import com.helpshift.conversation.dto.ConversationInbox;
import com.helpshift.conversation.dto.IssueState;
import com.helpshift.conversation.dto.WSPingMessage;
import com.helpshift.conversation.dto.WSTypingActionMessage;
import com.helpshift.conversation.dto.WebSocketMessage;
import com.helpshift.conversation.states.ConversationCSATState;
import com.helpshift.faq.FaqCore;
import com.helpshift.support.constants.FaqsColumns;
import com.helpshift.support.search.storage.TableSearchToken;
import com.helpshift.util.HSJSONUtils;
import com.helpshift.util.HSLogger;
import com.unity.purchasing.googleplay.Consts;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
class AndroidResponseParser implements ResponseParser {
    private static final int OPTIONS_MAX_LIMIT = 500;
    private static final String TAG = "Helpshift_AResponseParser";

    AndroidResponseParser() {
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public UserMessageDM parseReadableUserMessage(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            String string = jSONObject.getString("created_at");
            UserMessageDM userMessageDM = new UserMessageDM(jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"));
            userMessageDM.serverId = jSONObject.getString("id");
            userMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            userMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            parseAndSetDataForUserSentMessages(userMessageDM, jSONObject);
            return userMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading user text message");
        }
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:29:0x0060 A[Catch: JSONException -> 0x00d1, TryCatch #0 {JSONException -> 0x00d1, blocks: (B:2:0x0000, B:3:0x0017, B:20:0x004c, B:29:0x0060, B:33:0x006a, B:36:0x00a9, B:37:0x00b9, B:5:0x001b, B:8:0x0025, B:11:0x002f, B:14:0x0039, B:17:0x0043), top: B:47:0x0000 }] */
    /* JADX WARN: Code duplicated, block: B:32:0x0069  */
    /* JADX WARN: Code duplicated, block: B:35:0x00a7 A[ADDED_TO_REGION] */
    @Override // com.helpshift.common.platform.network.ResponseParser
    public UserResponseMessageForTextInputDM parseResponseMessageForTextInput(String str) {
        boolean z;
        JSONObject jSONObject;
        UserResponseMessageForTextInputDM userResponseMessageForTextInputDM;
        try {
            JSONObject jSONObject2 = new JSONObject(str);
            int i = 3;
            boolean z2 = true;
            switch (jSONObject2.getString("type")) {
                case "rsp_empty_msg_with_txt_input":
                    i = 1;
                    z = true;
                    if (z || !jSONObject2.getBoolean("skipped")) {
                        z2 = false;
                    }
                    jSONObject = jSONObject2.getJSONObject("meta");
                    String string = jSONObject2.getString("created_at");
                    userResponseMessageForTextInputDM = new UserResponseMessageForTextInputDM(jSONObject2.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject2.getJSONObject("author").getString("name"), i, jSONObject2.getJSONObject("chatbot_info").toString(), z2, jSONObject.getString("refers"), z);
                    if (i == 4 && !z2) {
                        userResponseMessageForTextInputDM.dateInMillis = jSONObject.getLong("dt");
                        userResponseMessageForTextInputDM.timeZoneId = jSONObject.optString("timezone");
                    }
                    userResponseMessageForTextInputDM.serverId = jSONObject2.getString("id");
                    userResponseMessageForTextInputDM.isRedacted = jSONObject2.optBoolean("redacted", false);
                    try {
                        parseAndSetDataForUserSentMessages(userResponseMessageForTextInputDM, jSONObject2);
                        return userResponseMessageForTextInputDM;
                    } catch (JSONException e) {
                        e = e;
                        throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading user response for text input");
                    }
                case "rsp_txt_msg_with_txt_input":
                    i = 1;
                    z = false;
                    if (z) {
                        z2 = false;
                    } else {
                        z2 = false;
                    }
                    jSONObject = jSONObject2.getJSONObject("meta");
                    String string2 = jSONObject2.getString("created_at");
                    userResponseMessageForTextInputDM = new UserResponseMessageForTextInputDM(jSONObject2.getString("body"), string2, HSDateFormatSpec.convertToEpochTime(string2), jSONObject2.getJSONObject("author").getString("name"), i, jSONObject2.getJSONObject("chatbot_info").toString(), z2, jSONObject.getString("refers"), z);
                    if (i == 4) {
                        userResponseMessageForTextInputDM.dateInMillis = jSONObject.getLong("dt");
                        userResponseMessageForTextInputDM.timeZoneId = jSONObject.optString("timezone");
                    }
                    userResponseMessageForTextInputDM.serverId = jSONObject2.getString("id");
                    userResponseMessageForTextInputDM.isRedacted = jSONObject2.optBoolean("redacted", false);
                    parseAndSetDataForUserSentMessages(userResponseMessageForTextInputDM, jSONObject2);
                    return userResponseMessageForTextInputDM;
                case "rsp_txt_msg_with_email_input":
                    i = 2;
                    z = false;
                    if (z) {
                        z2 = false;
                    } else {
                        z2 = false;
                    }
                    jSONObject = jSONObject2.getJSONObject("meta");
                    String string3 = jSONObject2.getString("created_at");
                    userResponseMessageForTextInputDM = new UserResponseMessageForTextInputDM(jSONObject2.getString("body"), string3, HSDateFormatSpec.convertToEpochTime(string3), jSONObject2.getJSONObject("author").getString("name"), i, jSONObject2.getJSONObject("chatbot_info").toString(), z2, jSONObject.getString("refers"), z);
                    if (i == 4) {
                        userResponseMessageForTextInputDM.dateInMillis = jSONObject.getLong("dt");
                        userResponseMessageForTextInputDM.timeZoneId = jSONObject.optString("timezone");
                    }
                    userResponseMessageForTextInputDM.serverId = jSONObject2.getString("id");
                    userResponseMessageForTextInputDM.isRedacted = jSONObject2.optBoolean("redacted", false);
                    parseAndSetDataForUserSentMessages(userResponseMessageForTextInputDM, jSONObject2);
                    return userResponseMessageForTextInputDM;
                case "rsp_txt_msg_with_numeric_input":
                    z = false;
                    if (z) {
                        z2 = false;
                    } else {
                        z2 = false;
                    }
                    jSONObject = jSONObject2.getJSONObject("meta");
                    String string4 = jSONObject2.getString("created_at");
                    userResponseMessageForTextInputDM = new UserResponseMessageForTextInputDM(jSONObject2.getString("body"), string4, HSDateFormatSpec.convertToEpochTime(string4), jSONObject2.getJSONObject("author").getString("name"), i, jSONObject2.getJSONObject("chatbot_info").toString(), z2, jSONObject.getString("refers"), z);
                    if (i == 4) {
                        userResponseMessageForTextInputDM.dateInMillis = jSONObject.getLong("dt");
                        userResponseMessageForTextInputDM.timeZoneId = jSONObject.optString("timezone");
                    }
                    userResponseMessageForTextInputDM.serverId = jSONObject2.getString("id");
                    userResponseMessageForTextInputDM.isRedacted = jSONObject2.optBoolean("redacted", false);
                    parseAndSetDataForUserSentMessages(userResponseMessageForTextInputDM, jSONObject2);
                    return userResponseMessageForTextInputDM;
                case "rsp_txt_msg_with_dt_input":
                    i = 4;
                    z = false;
                    if (z) {
                        z2 = false;
                    } else {
                        z2 = false;
                    }
                    jSONObject = jSONObject2.getJSONObject("meta");
                    String string5 = jSONObject2.getString("created_at");
                    userResponseMessageForTextInputDM = new UserResponseMessageForTextInputDM(jSONObject2.getString("body"), string5, HSDateFormatSpec.convertToEpochTime(string5), jSONObject2.getJSONObject("author").getString("name"), i, jSONObject2.getJSONObject("chatbot_info").toString(), z2, jSONObject.getString("refers"), z);
                    if (i == 4) {
                        userResponseMessageForTextInputDM.dateInMillis = jSONObject.getLong("dt");
                        userResponseMessageForTextInputDM.timeZoneId = jSONObject.optString("timezone");
                    }
                    userResponseMessageForTextInputDM.serverId = jSONObject2.getString("id");
                    userResponseMessageForTextInputDM.isRedacted = jSONObject2.optBoolean("redacted", false);
                    parseAndSetDataForUserSentMessages(userResponseMessageForTextInputDM, jSONObject2);
                    return userResponseMessageForTextInputDM;
                default:
                    return null;
            }
        } catch (JSONException e2) {
            e = e2;
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public ScreenshotMessageDM parseScreenshotMessageDM(String str) {
        try {
            return parseScreenshotMessageDM(new JSONObject(str));
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading reopen message");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public AcceptedAppReviewMessageDM parseAcceptedAppReviewMessageDM(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            String string = jSONObject.getString("created_at");
            AcceptedAppReviewMessageDM acceptedAppReviewMessageDM = new AcceptedAppReviewMessageDM(jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject.getJSONObject("meta").getString("refers"), 2);
            acceptedAppReviewMessageDM.serverId = jSONObject.getString("id");
            acceptedAppReviewMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            acceptedAppReviewMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            parseAndSetDataForUserSentMessages(acceptedAppReviewMessageDM, jSONObject);
            return acceptedAppReviewMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading accepted review message");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public ConfirmationAcceptedMessageDM parseConfirmationAcceptedMessageDM(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            String string = jSONObject.getString("created_at");
            ConfirmationAcceptedMessageDM confirmationAcceptedMessageDM = new ConfirmationAcceptedMessageDM(jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), 2);
            confirmationAcceptedMessageDM.serverId = jSONObject.getString("id");
            confirmationAcceptedMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            confirmationAcceptedMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            parseAndSetDataForUserSentMessages(confirmationAcceptedMessageDM, jSONObject);
            return confirmationAcceptedMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading confirmation accepted message");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public ConfirmationRejectedMessageDM parseConfirmationRejectedMessageDM(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            String string = jSONObject.getString("created_at");
            ConfirmationRejectedMessageDM confirmationRejectedMessageDM = new ConfirmationRejectedMessageDM(jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), 2);
            confirmationRejectedMessageDM.serverId = jSONObject.getString("id");
            confirmationRejectedMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            confirmationRejectedMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            parseAndSetDataForUserSentMessages(confirmationRejectedMessageDM, jSONObject);
            return confirmationRejectedMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading confirmation rejected message");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public ConversationInbox parseConversationInbox(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            ArrayList arrayList = new ArrayList();
            JSONArray jSONArray = jSONObject.getJSONArray("issues");
            for (int i = 0; i < jSONArray.length(); i++) {
                arrayList.add(parseReadableConversation(jSONArray.getJSONObject(i).toString()));
            }
            return new ConversationInbox(jSONObject.getString("cursor"), arrayList, jSONObject.getBoolean("issue_exists"), jSONObject.has("has_older_messages") ? Boolean.valueOf(jSONObject.getBoolean("has_older_messages")) : null);
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading conversation inbox");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public ConversationHistory parseConversationHistory(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            ArrayList arrayList = new ArrayList();
            JSONArray jSONArray = jSONObject.getJSONArray("issues");
            for (int i = 0; i < jSONArray.length(); i++) {
                arrayList.add(parseReadableConversation(jSONArray.getJSONObject(i).toString()));
            }
            return new ConversationHistory(arrayList, jSONObject.getBoolean("has_older_messages"));
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading conversation history");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public FollowupRejectedMessageDM parseFollowupRejectedMessage(String str) {
        try {
            return parseFollowupRejectedMessageDM(new JSONObject(str));
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading follow-up rejected message");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public FollowupAcceptedMessageDM parseFollowupAcceptedMessage(String str) {
        try {
            return parseFollowupAcceptedMessageDM(new JSONObject(str));
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading follow-up accepted message");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public WebSocketAuthData parseAuthToken(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            return new WebSocketAuthData(jSONObject.getString(TableSearchToken.COLUMN_TOKEN), jSONObject.getString("endpoint"));
        } catch (JSONException e) {
            HSLogger.e(TAG, "Exception in parsing auth token", e);
            return null;
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public WebSocketMessage parseWebSocketMessage(String str) {
        WSTypingActionMessage wSTypingActionMessage;
        WSTypingActionMessage wSTypingActionMessage2;
        try {
            JSONArray jSONArray = new JSONArray(str);
            int i = jSONArray.getInt(0);
            if (i != 100) {
                if (i != 107) {
                    return null;
                }
                return new WSPingMessage(TimeUnit.SECONDS.toMillis(jSONArray.getLong(1)));
            }
            JSONArray jSONArray2 = jSONArray.getJSONArray(2);
            wSTypingActionMessage = null;
            for (int i2 = 0; i2 < jSONArray2.length(); i2++) {
                try {
                    JSONObject jSONObject = new JSONObject(jSONArray2.getJSONObject(i2).getString("m"));
                    if ("agent_type_activity".equals(jSONObject.getString("stream"))) {
                        String string = jSONObject.getString(NativeProtocol.WEB_DIALOG_ACTION);
                        if ("start".equals(string)) {
                            wSTypingActionMessage2 = new WSTypingActionMessage(true, TimeUnit.SECONDS.toMillis(jSONObject.getLong("ttl")));
                        } else if ("stop".equals(string)) {
                            wSTypingActionMessage2 = new WSTypingActionMessage(false, 0L);
                        }
                        wSTypingActionMessage = wSTypingActionMessage2;
                    }
                } catch (JSONException e) {
                    e = e;
                    HSLogger.e(TAG, "Exception in parsing web-socket message", e);
                }
            }
            return wSTypingActionMessage;
        } catch (JSONException e2) {
            e = e2;
            wSTypingActionMessage = null;
        }
    }

    private boolean parseDisableHelpshiftBrandingValue(JSONObject jSONObject) {
        if (jSONObject != null) {
            return !jSONObject.optString("hl", ServerProtocol.DIALOG_RETURN_SCOPES_TRUE).equals(ServerProtocol.DIALOG_RETURN_SCOPES_TRUE);
        }
        return false;
    }

    private List<MessageDM> parseMessageDMs(JSONArray jSONArray) {
        ArrayList arrayList = new ArrayList();
        int length = jSONArray.length();
        for (int i = 0; i < length; i++) {
            try {
                JSONObject jSONObject = jSONArray.getJSONObject(i);
                String string = jSONObject.getString("type");
                String string2 = jSONObject.getString("origin");
                if ("admin".equals(string2)) {
                    parseAdminMessage(string, jSONObject, arrayList);
                } else if ("mobile".equals(string2)) {
                    parseMobileMessage(string, jSONObject, arrayList);
                } else {
                    HSLogger.e(TAG, "Unknown message type received.");
                }
            } catch (RootAPIException | JSONException e) {
                HSLogger.e(TAG, "Exception while parsing messages: ", e);
            }
        }
        return arrayList;
    }

    private void parseAdminMessage(String str, JSONObject jSONObject, List<MessageDM> list) {
        try {
            switch (str) {
                case "txt":
                    list.addAll(parseAdminMessageDM(jSONObject));
                    break;
                case "txt_msg_with_txt_input":
                    list.add(parseAdminMessageWithTextInputDM(jSONObject, 1));
                    break;
                case "txt_msg_with_email_input":
                    list.add(parseAdminMessageWithTextInputDM(jSONObject, 2));
                    break;
                case "txt_msg_with_numeric_input":
                    list.add(parseAdminMessageWithTextInputDM(jSONObject, 3));
                    break;
                case "txt_msg_with_dt_input":
                    list.add(parseAdminMessageWithTextInputDM(jSONObject, 4));
                    break;
                case "empty_msg_with_txt_input":
                    list.add(parseAdminEmptyMessageWithTextInputDM(jSONObject));
                    break;
                case "txt_msg_with_option_input":
                    list.add(parseAdminMessageWithOptionInputDM(jSONObject));
                    break;
                case "rar":
                    list.add(parseRequestAppReviewMessageDM(jSONObject));
                    break;
                case "rsc":
                    list.addAll(parseRequestScreenshotMessageDM(jSONObject));
                    break;
                case "rfr":
                    list.add(parseRequestForReopenMessageDM(jSONObject));
                    break;
                case "faq_list":
                    list.add(parseFAQListMessageDM(jSONObject));
                    break;
                case "faq_list_msg_with_option_input":
                    list.add(parseFAQListMessageWitOptionInputDM(jSONObject));
                    break;
                case "bot_started":
                case "bot_ended":
                    list.add(parseBotControlMessage(jSONObject.toString(), true));
                    break;
                default:
                    if (jSONObject.has("input")) {
                        list.add(parseUnsupportedAdminMessageWithInput(jSONObject.toString()));
                        break;
                    }
                    break;
            }
        } catch (RootAPIException e) {
            HSLogger.e(TAG, "Exception while parsing messages: ", e);
        }
    }

    private void parseMobileMessage(String str, JSONObject jSONObject, List<MessageDM> list) {
        try {
            switch (str) {
                case "txt":
                    list.add(parseReadableUserMessage(jSONObject.toString()));
                    break;
                case "ar":
                    list.add(parseAcceptedAppReviewMessageDM(jSONObject.toString()));
                    break;
                case "ncr":
                    list.add(parseConfirmationRejectedMessageDM(jSONObject.toString()));
                    break;
                case "ca":
                    list.add(parseConfirmationAcceptedMessageDM(jSONObject.toString()));
                    break;
                case "sc":
                    list.add(parseScreenshotMessageDM(jSONObject));
                    break;
                case "ra":
                    list.add(parseFollowupAcceptedMessageDM(jSONObject));
                    break;
                case "rj":
                    list.add(parseFollowupRejectedMessageDM(jSONObject));
                    break;
                case "rsp_empty_msg_with_txt_input":
                case "rsp_txt_msg_with_txt_input":
                case "rsp_txt_msg_with_email_input":
                case "rsp_txt_msg_with_numeric_input":
                case "rsp_txt_msg_with_dt_input":
                    list.add(parseResponseMessageForTextInput(jSONObject.toString()));
                    break;
                case "rsp_txt_msg_with_option_input":
                case "rsp_faq_list_msg_with_option_input":
                    list.add(parseResponseMessageForOptionInput(jSONObject.toString()));
                    break;
                case "bot_cancelled":
                    list.add(parseBotControlMessage(jSONObject.toString(), false));
                    break;
                default:
                    break;
            }
        } catch (RootAPIException e) {
            HSLogger.e(TAG, "Exception while parsing messages: ", e);
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public MessageDM parseBotControlMessage(String str, boolean z) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            String string = jSONObject.getString("type");
            String string2 = jSONObject.getString("id");
            String string3 = jSONObject.getJSONObject("chatbot_info").toString();
            boolean zOptBoolean = jSONObject.optBoolean("redacted", false);
            String string4 = jSONObject.getString("created_at");
            long jConvertToEpochTime = HSDateFormatSpec.convertToEpochTime(string4);
            if (z) {
                AdminBotControlMessageDM adminBotControlMessageDM = new AdminBotControlMessageDM(string2, jSONObject.getString("body"), string4, jConvertToEpochTime, jSONObject.getJSONObject("author").getString("name"), string, string3);
                adminBotControlMessageDM.hasNextBot = jSONObject.optBoolean("has_next_bot", false);
                adminBotControlMessageDM.isRedacted = zOptBoolean;
                return adminBotControlMessageDM;
            }
            JSONObject jSONObject2 = jSONObject.getJSONObject("meta");
            UserBotControlMessageDM userBotControlMessageDM = new UserBotControlMessageDM(jSONObject.getString("body"), string4, jConvertToEpochTime, jSONObject.getJSONObject("author").getString("name"), string, jSONObject2.getString("chatbot_cancelled_reason"), string3, jSONObject2.getString("refers"), 2);
            userBotControlMessageDM.serverId = string2;
            userBotControlMessageDM.isRedacted = zOptBoolean;
            try {
                parseAndSetDataForUserSentMessages(userBotControlMessageDM, jSONObject);
                return userBotControlMessageDM;
            } catch (JSONException e) {
                e = e;
                throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading bot control messages.");
            }
        } catch (JSONException e2) {
            e = e2;
        }
    }

    private List<FAQListMessageDM.FAQ> parseFAQList(JSONArray jSONArray) throws JSONException {
        ArrayList arrayList = new ArrayList();
        for (int i = 0; i < jSONArray.length(); i++) {
            JSONObject jSONObject = jSONArray.getJSONObject(i);
            JSONObject jSONObject2 = jSONObject.getJSONObject(ShareConstants.WEB_DIALOG_PARAM_DATA);
            arrayList.add(new FAQListMessageDM.FAQ(jSONObject.getString("title"), jSONObject2.getString("publish_id"), jSONObject2.getString(FaqsColumns.LANGUAGE)));
        }
        return arrayList;
    }

    private MessageDM parseFAQListMessageWitOptionInputDM(JSONObject jSONObject) {
        try {
            JSONObject jSONObject2 = jSONObject.getJSONObject("input");
            String string = jSONObject.getString("created_at");
            FAQListMessageWithOptionInputDM fAQListMessageWithOptionInputDM = new FAQListMessageWithOptionInputDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), parseFAQList(jSONObject.getJSONArray(Tables.FAQS)), jSONObject.getJSONObject("chatbot_info").toString(), jSONObject2.getBoolean("required"), jSONObject2.getString("label"), jSONObject2.optString("skip_label"), parseOptions(jSONObject2));
            fAQListMessageWithOptionInputDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            fAQListMessageWithOptionInputDM.isRedacted = jSONObject.optBoolean("redacted", false);
            return fAQListMessageWithOptionInputDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading list message with option input");
        }
    }

    private FAQListMessageDM parseFAQListMessageDM(JSONObject jSONObject) {
        try {
            String string = jSONObject.getString("created_at");
            FAQListMessageDM fAQListMessageDM = new FAQListMessageDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), parseFAQList(jSONObject.getJSONArray(Tables.FAQS)));
            fAQListMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            fAQListMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            return fAQListMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading faq list message");
        }
    }

    private FollowupRejectedMessageDM parseFollowupRejectedMessageDM(JSONObject jSONObject) {
        try {
            String string = jSONObject.getString("created_at");
            FollowupRejectedMessageDM followupRejectedMessageDM = new FollowupRejectedMessageDM(jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject.getJSONObject("meta").getString("refers"), 2);
            followupRejectedMessageDM.serverId = jSONObject.getString("id");
            followupRejectedMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            followupRejectedMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            parseAndSetDataForUserSentMessages(followupRejectedMessageDM, jSONObject);
            return followupRejectedMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading follow-up rejected message");
        }
    }

    private FollowupAcceptedMessageDM parseFollowupAcceptedMessageDM(JSONObject jSONObject) {
        try {
            String string = jSONObject.getString("created_at");
            FollowupAcceptedMessageDM followupAcceptedMessageDM = new FollowupAcceptedMessageDM(jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject.getJSONObject("meta").getString("refers"), 2);
            followupAcceptedMessageDM.serverId = jSONObject.getString("id");
            followupAcceptedMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            followupAcceptedMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            parseAndSetDataForUserSentMessages(followupAcceptedMessageDM, jSONObject);
            return followupAcceptedMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading follow-up accepted message");
        }
    }

    private RequestForReopenMessageDM parseRequestForReopenMessageDM(JSONObject jSONObject) {
        try {
            String string = jSONObject.getString("created_at");
            RequestForReopenMessageDM requestForReopenMessageDM = new RequestForReopenMessageDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"));
            requestForReopenMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            requestForReopenMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            return requestForReopenMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading reopen message");
        }
    }

    private List<OptionInput.Option> parseOptions(JSONObject jSONObject) throws JSONException {
        ArrayList arrayList = new ArrayList();
        JSONArray jSONArray = jSONObject.getJSONArray("options");
        int iMin = Math.min(jSONArray.length(), OPTIONS_MAX_LIMIT);
        for (int i = 0; i < iMin; i++) {
            JSONObject jSONObject2 = jSONArray.getJSONObject(i);
            arrayList.add(new OptionInput.Option(jSONObject2.getString("title"), jSONObject2.getJSONObject(ShareConstants.WEB_DIALOG_PARAM_DATA).toString()));
        }
        return arrayList;
    }

    private OptionInput.Type parseOptionType(JSONObject jSONObject) throws JSONException {
        return OptionInput.Type.getType(jSONObject.optString("type"), jSONObject.getJSONArray("options").length());
    }

    private MessageDM parseAdminMessageWithOptionInputDM(JSONObject jSONObject) {
        try {
            JSONObject jSONObject2 = jSONObject.getJSONObject("input");
            String string = jSONObject.getString("created_at");
            AdminMessageWithOptionInputDM adminMessageWithOptionInputDM = new AdminMessageWithOptionInputDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject.getJSONObject("chatbot_info").toString(), jSONObject2.getBoolean("required"), jSONObject2.getString("label"), jSONObject2.optString("skip_label"), parseOptions(jSONObject2), parseOptionType(jSONObject2));
            adminMessageWithOptionInputDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            adminMessageWithOptionInputDM.isRedacted = jSONObject.optBoolean("redacted", false);
            return adminMessageWithOptionInputDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading admin text message with option input");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public UserResponseMessageForOptionInput parseResponseMessageForOptionInput(String str) {
        MessageType messageType;
        try {
            JSONObject jSONObject = new JSONObject(str);
            switch (jSONObject.getString("type")) {
                case "rsp_txt_msg_with_option_input":
                    messageType = MessageType.ADMIN_TEXT_WITH_OPTION_INPUT;
                    break;
                case "rsp_faq_list_msg_with_option_input":
                    messageType = MessageType.FAQ_LIST_WITH_OPTION_INPUT;
                    break;
                default:
                    return null;
            }
            MessageType messageType2 = messageType;
            boolean z = jSONObject.getBoolean("skipped");
            String string = z ? "{}" : jSONObject.getJSONObject("option_data").toString();
            String string2 = jSONObject.getString("created_at");
            UserResponseMessageForOptionInput userResponseMessageForOptionInput = new UserResponseMessageForOptionInput(jSONObject.getString("body"), string2, HSDateFormatSpec.convertToEpochTime(string2), jSONObject.getJSONObject("author").getString("name"), jSONObject.getJSONObject("chatbot_info").toString(), z, string, jSONObject.getJSONObject("meta").getString("refers"), messageType2);
            userResponseMessageForOptionInput.serverId = jSONObject.getString("id");
            userResponseMessageForOptionInput.isRedacted = jSONObject.optBoolean("redacted", false);
            try {
                parseAndSetDataForUserSentMessages(userResponseMessageForOptionInput, jSONObject);
                return userResponseMessageForOptionInput;
            } catch (JSONException e) {
                e = e;
                throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading user response for option input");
            }
        } catch (JSONException e2) {
            e = e2;
        }
    }

    private AdminMessageWithTextInputDM parseAdminEmptyMessageWithTextInputDM(JSONObject jSONObject) {
        try {
            JSONObject jSONObject2 = jSONObject.getJSONObject("input");
            String string = jSONObject.getString("created_at");
            AdminMessageWithTextInputDM adminMessageWithTextInputDM = new AdminMessageWithTextInputDM(jSONObject.getString("id"), "", string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject.getJSONObject("chatbot_info").toString(), jSONObject2.getString("placeholder"), jSONObject2.getBoolean("required"), jSONObject2.getString("label"), jSONObject2.optString("skip_label"), 1, true);
            try {
                adminMessageWithTextInputDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
                adminMessageWithTextInputDM.isRedacted = jSONObject.optBoolean("redacted", false);
                return adminMessageWithTextInputDM;
            } catch (JSONException e) {
                e = e;
                throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading admin empty message with text input");
            }
        } catch (JSONException e2) {
            e = e2;
        }
    }

    private AdminMessageWithTextInputDM parseAdminMessageWithTextInputDM(JSONObject jSONObject, int i) {
        try {
            JSONObject jSONObject2 = jSONObject.getJSONObject("input");
            String string = jSONObject.getString("created_at");
            AdminMessageWithTextInputDM adminMessageWithTextInputDM = new AdminMessageWithTextInputDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject.getJSONObject("chatbot_info").toString(), jSONObject2.getString("placeholder"), jSONObject2.getBoolean("required"), jSONObject2.getString("label"), jSONObject2.optString("skip_label"), i, false);
            try {
                adminMessageWithTextInputDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
                adminMessageWithTextInputDM.isRedacted = jSONObject.optBoolean("redacted", false);
                return adminMessageWithTextInputDM;
            } catch (JSONException e) {
                e = e;
                throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading admin message with text input");
            }
        } catch (JSONException e2) {
            e = e2;
        }
    }

    private List<MessageDM> parseAdminMessageDM(JSONObject jSONObject) {
        try {
            ArrayList arrayList = new ArrayList();
            JSONArray jSONArrayOptJSONArray = jSONObject.getJSONObject("meta").optJSONArray("attachments");
            String string = jSONObject.getString("created_at");
            AdminMessageDM adminMessageDM = new AdminMessageDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"));
            adminMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            adminMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            arrayList.add(adminMessageDM);
            if (jSONArrayOptJSONArray != null) {
                arrayList.addAll(parseAdminAttachmentEntities(jSONObject, jSONArrayOptJSONArray));
            }
            return arrayList;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading admin text message");
        }
    }

    private UnsupportedAdminMessageWithInputDM parseUnsupportedAdminMessageWithInput(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            String string = jSONObject.getString("created_at");
            return new UnsupportedAdminMessageWithInputDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject.getString("type"), jSONObject.getJSONObject("chatbot_info").toString(), jSONObject.getJSONObject("input").toString());
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading unsupported admin message with input");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public RootServerConfig parseConfigResponse(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            return new RootServerConfig(jSONObject.optBoolean("rne", false), jSONObject.optBoolean("pfe", true), jSONObject.optBoolean("san", true), jSONObject.optBoolean("csat", false), jSONObject.optBoolean("dia", false), parseDisableHelpshiftBrandingValue(jSONObject.optJSONObject("t")), jSONObject.optBoolean("issue_exists", true), jSONObject.optInt("dbgl", 100), jSONObject.optInt("bcl", 100), jSONObject.optString("rurl", ""), parsePeriodicReview(jSONObject.getJSONObject("pr")), jSONObject.optBoolean("ic", false), jSONObject.optString("gm", ""), jSONObject.optBoolean("tyi", true), jSONObject.optBoolean("rq", true), jSONObject.optBoolean("conversation_history_enabled", false), jSONObject.has("last_redaction_at") ? Long.valueOf(jSONObject.getLong("last_redaction_at")) : null, jSONObject.has("profile_created_at") ? Long.valueOf(jSONObject.getLong("profile_created_at")) : null, jSONObject.optBoolean("allow_user_attachments", true), jSONObject.optLong("pfi", 0L) / 1000, jSONObject.optLong("pri", 0L) / 1000, jSONObject.optBoolean("afp", false));
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while fetching config");
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public Conversation parseReadableConversation(String str) {
        String createdAt;
        try {
            JSONObject jSONObject = new JSONObject(str);
            try {
                List<MessageDM> messageDMs = parseMessageDMs(jSONObject.getJSONArray("messages"));
                int size = messageDMs.size() - 1;
                while (true) {
                    if (size < 0) {
                        createdAt = null;
                        break;
                    }
                    MessageDM messageDM = messageDMs.get(size);
                    if (!(messageDM instanceof AdminAttachmentMessageDM) && !(messageDM instanceof AdminImageAttachmentMessageDM)) {
                        createdAt = messageDM.getCreatedAt();
                        break;
                    }
                    size--;
                }
                IssueState issueStateFromInt = IssueState.fromInt(jSONObject.getInt(ServerProtocol.DIALOG_PARAM_STATE));
                String string = jSONObject.getString("created_at");
                long jConvertToEpochTime = HSDateFormatSpec.convertToEpochTime(string);
                String string2 = jSONObject.getString("type");
                Conversation conversation = new Conversation(jSONObject.optString("title", ""), issueStateFromInt, string, jConvertToEpochTime, jSONObject.getString("updated_at"), jSONObject.getString("publish_id"), createdAt, jSONObject.optBoolean("show-agent-name", true), string2);
                conversation.isRedacted = jSONObject.optBoolean("redacted", false);
                conversation.serverId = jSONObject.isNull(AnalyticsEventKey.ISSUE_ID) ? null : jSONObject.getString(AnalyticsEventKey.ISSUE_ID);
                conversation.preConversationServerId = jSONObject.isNull(AnalyticsEventKey.PREISSUE_ID) ? null : jSONObject.getString(AnalyticsEventKey.PREISSUE_ID);
                conversation.issueType = string2;
                conversation.createdRequestId = jSONObject.optString(Consts.INAPP_REQUEST_ID);
                if (IssueType.ISSUE.equals(string2)) {
                    conversation.csatState = jSONObject.optBoolean("csat_received") ? ConversationCSATState.SUBMITTED_SYNCED : ConversationCSATState.NONE;
                }
                conversation.setMessageDMs(messageDMs);
                return conversation;
            } catch (JSONException e) {
                e = e;
                throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception in reading conversation");
            }
        } catch (JSONException e2) {
            e = e2;
        }
    }

    @Override // com.helpshift.common.platform.network.ResponseParser
    public FaqCore parseSingleFAQ(String str) {
        try {
            JSONObject jSONObject = new JSONObject(str);
            return new FaqCore(jSONObject.getString("id"), jSONObject.getString("publish_id"), jSONObject.getString(FaqsColumns.LANGUAGE), jSONObject.getString("section_id"), jSONObject.getString("title"), jSONObject.getString("body"), 0, Boolean.valueOf(jSONObject.getString("is_rtl").equals(ServerProtocol.DIALOG_RETURN_SCOPES_TRUE)), jSONObject.has("stags") ? HSJSONUtils.jsonToStringArrayList(jSONObject.getString("stags")) : new ArrayList<>(), jSONObject.has("issue_tags") ? HSJSONUtils.jsonToStringArrayList(jSONObject.getString("issue_tags")) : new ArrayList<>());
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading single faq");
        }
    }

    private List<MessageDM> parseAdminAttachmentEntities(JSONObject jSONObject, JSONArray jSONArray) {
        MessageDM adminAttachmentMessageDM;
        try {
            ArrayList arrayList = new ArrayList();
            boolean z = false;
            int i = 0;
            while (i < jSONArray.length()) {
                JSONObject jSONObject2 = jSONArray.getJSONObject(i);
                String str = jSONObject.getString("id") + "_" + i;
                int i2 = i + 1;
                String strAddMilliSeconds = HSDateFormatSpec.addMilliSeconds(HSDateFormatSpec.STORAGE_TIME_FORMAT, jSONObject.getString("created_at"), i2);
                long jConvertToEpochTime = HSDateFormatSpec.convertToEpochTime(strAddMilliSeconds);
                String string = jSONObject2.has("body") ? jSONObject2.getString("body") : jSONObject.getString("body");
                String string2 = jSONObject.getJSONObject("author").getString("name");
                String string3 = jSONObject2.getString("url");
                String string4 = jSONObject2.getString("content-type");
                int i3 = jSONObject2.getInt("size");
                String string5 = jSONObject2.getString("file-name");
                boolean zOptBoolean = jSONObject2.optBoolean("secure?", z);
                boolean z2 = jSONObject.optBoolean("redacted", z) || jSONObject2.optBoolean("redacted", z);
                int iConvertDeliveryStateToInt = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
                if (jSONObject2.optBoolean(MessengerShareContentUtility.MEDIA_IMAGE)) {
                    adminAttachmentMessageDM = new AdminImageAttachmentMessageDM(str, string, strAddMilliSeconds, jConvertToEpochTime, string2, string3, string5, jSONObject2.getString("thumbnail"), string4, zOptBoolean, i3);
                } else {
                    adminAttachmentMessageDM = new AdminAttachmentMessageDM(str, string, strAddMilliSeconds, jConvertToEpochTime, string2, i3, string4, string3, string5, zOptBoolean);
                }
                adminAttachmentMessageDM.deliveryState = iConvertDeliveryStateToInt;
                adminAttachmentMessageDM.isRedacted = z2;
                arrayList.add(adminAttachmentMessageDM);
                i = i2;
                z = false;
            }
            return arrayList;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading admin attachment message");
        }
    }

    private RequestAppReviewMessageDM parseRequestAppReviewMessageDM(JSONObject jSONObject) {
        try {
            JSONObject jSONObjectOptJSONObject = jSONObject.getJSONObject("meta").optJSONObject(AnalyticsEventKey.RESPONSE);
            boolean z = jSONObject.optBoolean("invisible") || (jSONObjectOptJSONObject != null ? jSONObjectOptJSONObject.optBoolean(ServerProtocol.DIALOG_PARAM_STATE) : false);
            String string = jSONObject.getString("created_at");
            RequestAppReviewMessageDM requestAppReviewMessageDM = new RequestAppReviewMessageDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), z);
            requestAppReviewMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            requestAppReviewMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            return requestAppReviewMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading request review message");
        }
    }

    private List<MessageDM> parseRequestScreenshotMessageDM(JSONObject jSONObject) {
        try {
            ArrayList arrayList = new ArrayList();
            JSONObject jSONObject2 = jSONObject.getJSONObject("meta");
            JSONObject jSONObjectOptJSONObject = jSONObject2.optJSONObject(AnalyticsEventKey.RESPONSE);
            JSONArray jSONArrayOptJSONArray = jSONObject2.optJSONArray("attachments");
            boolean z = jSONObjectOptJSONObject != null ? jSONObjectOptJSONObject.getBoolean(ServerProtocol.DIALOG_PARAM_STATE) : false;
            String string = jSONObject.getString("created_at");
            RequestScreenshotMessageDM requestScreenshotMessageDM = new RequestScreenshotMessageDM(jSONObject.getString("id"), jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), z);
            requestScreenshotMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            requestScreenshotMessageDM.isRedacted = jSONObject.optBoolean("redacted", false);
            arrayList.add(requestScreenshotMessageDM);
            if (jSONArrayOptJSONArray != null) {
                arrayList.addAll(parseAdminAttachmentEntities(jSONObject, jSONArrayOptJSONArray));
            }
            return arrayList;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading request screenshot message");
        }
    }

    private ScreenshotMessageDM parseScreenshotMessageDM(JSONObject jSONObject) {
        try {
            JSONObject jSONObject2 = jSONObject.getJSONObject("meta").getJSONArray("attachments").getJSONObject(0);
            String string = jSONObject.getString("created_at");
            ScreenshotMessageDM screenshotMessageDM = new ScreenshotMessageDM(jSONObject2.has("body") ? jSONObject2.getString("body") : jSONObject.getString("body"), string, HSDateFormatSpec.convertToEpochTime(string), jSONObject.getJSONObject("author").getString("name"), jSONObject2.getString("content-type"), jSONObject2.optString("thumbnail", ""), jSONObject2.getString("file-name"), jSONObject2.getString("url"), jSONObject2.getInt("size"), jSONObject2.optBoolean("secure?", false));
            screenshotMessageDM.serverId = jSONObject.getString("id");
            screenshotMessageDM.deliveryState = convertDeliveryStateToInt(jSONObject.optString("md_state", ""));
            screenshotMessageDM.isRedacted = jSONObject.optBoolean("redacted", false) || jSONObject2.optBoolean("redacted", false);
            parseAndSetDataForUserSentMessages(screenshotMessageDM, jSONObject);
            return screenshotMessageDM;
        } catch (JSONException e) {
            throw RootAPIException.wrap(e, ParseException.GENERIC, "Parsing exception while reading screenshot message");
        }
    }

    private PeriodicReview parsePeriodicReview(JSONObject jSONObject) throws JSONException {
        return new PeriodicReview(jSONObject.optBoolean(AnalyticsEventKey.SEARCH_QUERY), jSONObject.optInt("i"), jSONObject.optString("t", ""));
    }

    /* JADX WARN: Code duplicated, block: B:18:0x0035  */
    private int convertDeliveryStateToInt(String str) {
        switch (str) {
            case "unread":
                return 0;
            case "read":
                return 1;
            case "sent":
                return 2;
            default:
                return 0;
        }
    }

    private void parseAndSetDataForUserSentMessages(MessageDM messageDM, JSONObject jSONObject) throws JSONException {
        messageDM.authorId = jSONObject.getJSONObject("author").optString("id");
        messageDM.createdRequestId = jSONObject.optString(Consts.INAPP_REQUEST_ID);
    }
}
