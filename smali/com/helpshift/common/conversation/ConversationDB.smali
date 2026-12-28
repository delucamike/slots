###### Class com.helpshift.common.conversation.ConversationDB (com.helpshift.common.conversation.ConversationDB)
.class public Lcom/helpshift/common/conversation/ConversationDB;
.super Ljava/lang/Object;
.source "ConversationDB.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;,
        Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_ConverDB"

.field private static instance:Lcom/helpshift/common/conversation/ConversationDB;


# instance fields
.field private final KEY_BOT_ACTION_TYPE:Ljava/lang/String;

.field private final KEY_BOT_ENDED_REASON:Ljava/lang/String;

.field private final KEY_CHATBOT_INFO:Ljava/lang/String;

.field private final KEY_CONTENT_TYPE:Ljava/lang/String;

.field private final KEY_CONVERSATION_ENDED_DELEGATE_SENT:Ljava/lang/String;

.field private final KEY_CSAT_FEEDBACK:Ljava/lang/String;

.field private final KEY_CSAT_RATING:Ljava/lang/String;

.field private final KEY_CSAT_STATE:Ljava/lang/String;

.field private final KEY_DATE_TIME:Ljava/lang/String;

.field private final KEY_FAQS:Ljava/lang/String;

.field private final KEY_FAQ_LANGUAGE:Ljava/lang/String;

.field private final KEY_FAQ_PUBLISH_ID:Ljava/lang/String;

.field private final KEY_FAQ_TITLE:Ljava/lang/String;

.field private final KEY_FILE_NAME:Ljava/lang/String;

.field private final KEY_FILE_PATH:Ljava/lang/String;

.field private final KEY_FOLLOW_UP_REJECTED_OPEN_CONVERSATION:Ljava/lang/String;

.field private final KEY_FOLLOW_UP_REJECTED_REASON:Ljava/lang/String;

.field private final KEY_HAS_NEXT_BOT:Ljava/lang/String;

.field private final KEY_IMAGE_ATTACHMENT_COMPRESSION_COPYING_DONE:Ljava/lang/String;

.field private final KEY_IMAGE_ATTACHMENT_DRAFT_FILE_PATH:Ljava/lang/String;

.field private final KEY_IMAGE_ATTACHMENT_DRAFT_ORIGINAL_NAME:Ljava/lang/String;

.field private final KEY_IMAGE_ATTACHMENT_DRAFT_ORIGINAL_SIZE:Ljava/lang/String;

.field private final KEY_INCREMENT_MESSAGE_COUNT:Ljava/lang/String;

.field private final KEY_INPUT_KEYBOARD:Ljava/lang/String;

.field private final KEY_INPUT_LABEL:Ljava/lang/String;

.field private final KEY_INPUT_OPTIONS:Ljava/lang/String;

.field private final KEY_INPUT_PLACEHOLDER:Ljava/lang/String;

.field private final KEY_INPUT_REQUIRED:Ljava/lang/String;

.field private final KEY_INPUT_SKIP_LABEL:Ljava/lang/String;

.field private final KEY_IS_ANSWERED:Ljava/lang/String;

.field private final KEY_IS_AUTO_FILLED_PREISSUE:Ljava/lang/String;

.field private final KEY_IS_MESSAGE_EMPTY:Ljava/lang/String;

.field private final KEY_IS_RESPONSE_SKIPPED:Ljava/lang/String;

.field private final KEY_IS_SUGGESTION_READ_EVENT_SENT:Ljava/lang/String;

.field private final KEY_MESSAGE_SYNC_STATUS:Ljava/lang/String;

.field private final KEY_OPTION_DATA:Ljava/lang/String;

.field private final KEY_OPTION_TITLE:Ljava/lang/String;

.field private final KEY_OPTION_TYPE:Ljava/lang/String;

.field private final KEY_READ_AT:Ljava/lang/String;

.field private final KEY_REFERRED_MESSAGE_ID:Ljava/lang/String;

.field private final KEY_REFERRED_MESSAGE_TYPE:Ljava/lang/String;

.field private final KEY_SECURE_ATTACHMENT:Ljava/lang/String;

.field private final KEY_SEEN_AT_MESSAGE_CURSOR:Ljava/lang/String;

.field private final KEY_SEEN_SYNC_STATUS:Ljava/lang/String;

.field private final KEY_SELECTED_OPTION_DATA:Ljava/lang/String;

.field private final KEY_SIZE:Ljava/lang/String;

.field private final KEY_SUGGESTION_READ_FAQ_PUBLISH_ID:Ljava/lang/String;

.field private final KEY_THUMBNAIL_FILE_PATH:Ljava/lang/String;

.field private final KEY_THUMBNAIL_URL:Ljava/lang/String;

.field private final KEY_TIMEZONE_ID:Ljava/lang/String;

.field private final KEY_URL:Ljava/lang/String;

.field private final dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

.field private final dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;


# direct methods
.method private constructor <init>(Landroid/content/Context;)V
    .registers 4

    .line 133
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const-string v0, "csat_rating"

    .line 76
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_CSAT_RATING:Ljava/lang/String;

    const-string v0, "csat_state"

    .line 77
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_CSAT_STATE:Ljava/lang/String;

    const-string v0, "csat_feedback"

    .line 78
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_CSAT_FEEDBACK:Ljava/lang/String;

    const-string v0, "increment_message_count"

    .line 79
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_INCREMENT_MESSAGE_COUNT:Ljava/lang/String;

    const-string v0, "ended_delegate_sent"

    .line 80
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_CONVERSATION_ENDED_DELEGATE_SENT:Ljava/lang/String;

    const-string v0, "image_draft_orig_name"

    .line 81
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IMAGE_ATTACHMENT_DRAFT_ORIGINAL_NAME:Ljava/lang/String;

    const-string v0, "image_draft_orig_size"

    .line 82
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IMAGE_ATTACHMENT_DRAFT_ORIGINAL_SIZE:Ljava/lang/String;

    const-string v0, "image_draft_file_path"

    .line 83
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IMAGE_ATTACHMENT_DRAFT_FILE_PATH:Ljava/lang/String;

    const-string v0, "image_copy_done"

    .line 84
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IMAGE_ATTACHMENT_COMPRESSION_COPYING_DONE:Ljava/lang/String;

    const-string v0, "is_autofilled_preissue"

    .line 85
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IS_AUTO_FILLED_PREISSUE:Ljava/lang/String;

    const-string v0, "referredMessageId"

    .line 88
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_REFERRED_MESSAGE_ID:Ljava/lang/String;

    const-string v0, "rejected_reason"

    .line 89
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FOLLOW_UP_REJECTED_REASON:Ljava/lang/String;

    const-string v0, "rejected_conv_id"

    .line 90
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FOLLOW_UP_REJECTED_OPEN_CONVERSATION:Ljava/lang/String;

    const-string v0, "is_answered"

    .line 91
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IS_ANSWERED:Ljava/lang/String;

    const-string v0, "content_type"

    .line 92
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_CONTENT_TYPE:Ljava/lang/String;

    const-string v0, "file_name"

    .line 93
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FILE_NAME:Ljava/lang/String;

    const-string v0, "url"

    .line 94
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_URL:Ljava/lang/String;

    const-string v0, "size"

    .line 95
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_SIZE:Ljava/lang/String;

    const-string v0, "thumbnail_url"

    .line 96
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_THUMBNAIL_URL:Ljava/lang/String;

    const-string v0, "thumbnailFilePath"

    .line 97
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_THUMBNAIL_FILE_PATH:Ljava/lang/String;

    const-string v0, "filePath"

    .line 98
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FILE_PATH:Ljava/lang/String;

    const-string v0, "seen_cursor"

    .line 99
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_SEEN_AT_MESSAGE_CURSOR:Ljava/lang/String;

    const-string v0, "seen_sync_status"

    .line 100
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_SEEN_SYNC_STATUS:Ljava/lang/String;

    const-string v0, "read_at"

    .line 101
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_READ_AT:Ljava/lang/String;

    const-string v0, "input_keyboard"

    .line 102
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_INPUT_KEYBOARD:Ljava/lang/String;

    const-string v0, "input_required"

    .line 103
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_INPUT_REQUIRED:Ljava/lang/String;

    const-string v0, "input_skip_label"

    .line 104
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_INPUT_SKIP_LABEL:Ljava/lang/String;

    const-string v0, "input_placeholder"

    .line 105
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_INPUT_PLACEHOLDER:Ljava/lang/String;

    const-string v0, "input_label"

    .line 106
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_INPUT_LABEL:Ljava/lang/String;

    const-string v0, "input_options"

    .line 107
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_INPUT_OPTIONS:Ljava/lang/String;

    const-string v0, "option_type"

    .line 108
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_OPTION_TYPE:Ljava/lang/String;

    const-string v0, "option_title"

    .line 109
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_OPTION_TITLE:Ljava/lang/String;

    const-string v0, "option_data"

    .line 110
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_OPTION_DATA:Ljava/lang/String;

    const-string v0, "chatbot_info"

    .line 111
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_CHATBOT_INFO:Ljava/lang/String;

    const-string v0, "has_next_bot"

    .line 112
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_HAS_NEXT_BOT:Ljava/lang/String;

    const-string v0, "faqs"

    .line 113
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FAQS:Ljava/lang/String;

    const-string v0, "faq_title"

    .line 114
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FAQ_TITLE:Ljava/lang/String;

    const-string v0, "faq_publish_id"

    .line 115
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FAQ_PUBLISH_ID:Ljava/lang/String;

    const-string v0, "faq_language"

    .line 116
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_FAQ_LANGUAGE:Ljava/lang/String;

    const-string v0, "is_response_skipped"

    .line 117
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IS_RESPONSE_SKIPPED:Ljava/lang/String;

    const-string v0, "selected_option_data"

    .line 118
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_SELECTED_OPTION_DATA:Ljava/lang/String;

    const-string v0, "referred_message_type"

    .line 119
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_REFERRED_MESSAGE_TYPE:Ljava/lang/String;

    const-string v0, "bot_action_type"

    .line 120
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_BOT_ACTION_TYPE:Ljava/lang/String;

    const-string v0, "bot_ended_reason"

    .line 121
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_BOT_ENDED_REASON:Ljava/lang/String;

    const-string v0, "message_sync_status"

    .line 122
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_MESSAGE_SYNC_STATUS:Ljava/lang/String;

    const-string v0, "is_secure"

    .line 123
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_SECURE_ATTACHMENT:Ljava/lang/String;

    const-string v0, "is_message_empty"

    .line 124
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IS_MESSAGE_EMPTY:Ljava/lang/String;

    const-string v0, "is_suggestion_read_event_sent"

    .line 125
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_IS_SUGGESTION_READ_EVENT_SENT:Ljava/lang/String;

    const-string v0, "suggestion_read_faq_publish_id"

    .line 126
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_SUGGESTION_READ_FAQ_PUBLISH_ID:Ljava/lang/String;

    const-string v0, "dt"

    .line 127
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_DATE_TIME:Ljava/lang/String;

    const-string v0, "timezone_id"

    .line 128
    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->KEY_TIMEZONE_ID:Ljava/lang/String;

    .line 134
    new-instance v0, Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-direct {v0}, Lcom/helpshift/common/conversation/ConversationDBInfo;-><init>()V

    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    .line 135
    new-instance v0, Lcom/helpshift/platform/db/ConversationDBHelper;

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-direct {v0, p1, v1}, Lcom/helpshift/platform/db/ConversationDBHelper;-><init>(Landroid/content/Context;Lcom/helpshift/common/conversation/ConversationDBInfo;)V

    iput-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    return-void
.end method

.method private buildJsonObjectForAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "content_type"

    .line 1651
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;->contentType:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "file_name"

    .line 1652
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;->fileName:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "filePath"

    .line 1653
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;->filePath:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "url"

    .line 1654
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;->attachmentUrl:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "size"

    .line 1655
    iget v1, p2, Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;->size:I

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    const-string v0, "is_secure"

    .line 1656
    iget-boolean p2, p2, Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;->isSecureAttachment:Z

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForAdminBotControlMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "bot_action_type"

    .line 1540
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;->actionType:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "has_next_bot"

    .line 1541
    iget-boolean p2, p2, Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;->hasNextBot:Z

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForAutoRetriableMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "message_sync_status"

    .line 1680
    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;->getSyncStatus()I

    move-result p2

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForBotInfo(Lorg/json/JSONObject;Ljava/lang/String;)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "chatbot_info"

    .line 1593
    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForDateTime(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;)V
    .registers 6
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 1586
    iget v0, p2, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->keyboard:I

    const/4 v1, 0x4

    if-ne v0, v1, :cond_13

    const-string v0, "dt"

    .line 1587
    iget-wide v1, p2, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->dateInMillis:J

    invoke-virtual {p1, v0, v1, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;J)Lorg/json/JSONObject;

    const-string v0, "timezone_id"

    .line 1588
    iget-object p2, p2, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->timeZoneId:Ljava/lang/String;

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    :cond_13
    return-void
.end method

.method private buildMetaForFAQList(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;)V
    .registers 8
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 1554
    iget-object v0, p2, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;->faqs:Ljava/util/List;

    if-eqz v0, :cond_3e

    .line 1555
    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    .line 1556
    iget-object p2, p2, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;->faqs:Ljava/util/List;

    invoke-interface {p2}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p2

    :goto_f
    invoke-interface {p2}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_39

    invoke-interface {p2}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM$FAQ;

    .line 1557
    new-instance v2, Lorg/json/JSONObject;

    invoke-direct {v2}, Lorg/json/JSONObject;-><init>()V

    const-string v3, "faq_title"

    .line 1558
    iget-object v4, v1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM$FAQ;->title:Ljava/lang/String;

    invoke-virtual {v2, v3, v4}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v3, "faq_publish_id"

    .line 1559
    iget-object v4, v1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM$FAQ;->publishId:Ljava/lang/String;

    invoke-virtual {v2, v3, v4}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v3, "faq_language"

    .line 1560
    iget-object v1, v1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM$FAQ;->language:Ljava/lang/String;

    invoke-virtual {v2, v3, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    .line 1561
    invoke-virtual {v0, v2}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    goto :goto_f

    :cond_39
    const-string p2, "faqs"

    .line 1563
    invoke-virtual {p1, p2, v0}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    :cond_3e
    return-void
.end method

.method private buildMetaForFollowUpRejected(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "referredMessageId"

    .line 1639
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;->referredMessageId:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "rejected_reason"

    .line 1640
    iget v1, p2, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;->reason:I

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    const-string v0, "rejected_conv_id"

    .line 1641
    iget-object p2, p2, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;->openConversationId:Ljava/lang/String;

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForImageAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/ImageAttachmentMessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 1671
    invoke-direct {p0, p1, p2}, Lcom/helpshift/common/conversation/ConversationDB;->buildJsonObjectForAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;)V

    const-string v0, "thumbnail_url"

    .line 1672
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/ImageAttachmentMessageDM;->thumbnailUrl:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "thumbnailFilePath"

    .line 1673
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/ImageAttachmentMessageDM;->thumbnailFilePath:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "is_secure"

    .line 1674
    iget-boolean p2, p2, Lcom/helpshift/conversation/activeconversation/message/ImageAttachmentMessageDM;->isSecureAttachment:Z

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForInput(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;)V
    .registers 9
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 1607
    iget-object v0, p2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->botInfo:Ljava/lang/String;

    invoke-direct {p0, p1, v0}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForBotInfo(Lorg/json/JSONObject;Ljava/lang/String;)V

    const-string v0, "input_required"

    .line 1608
    iget-boolean v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->required:Z

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    const-string v0, "input_label"

    .line 1609
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->inputLabel:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "input_skip_label"

    .line 1610
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->skipLabel:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    .line 1611
    iget-object v0, p2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->options:Ljava/util/List;

    if-eqz v0, :cond_51

    .line 1612
    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    .line 1613
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->options:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_29
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_4c

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;

    .line 1614
    new-instance v3, Lorg/json/JSONObject;

    invoke-direct {v3}, Lorg/json/JSONObject;-><init>()V

    const-string v4, "option_title"

    .line 1615
    iget-object v5, v2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->title:Ljava/lang/String;

    invoke-virtual {v3, v4, v5}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v4, "option_data"

    .line 1616
    iget-object v2, v2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;->jsonData:Ljava/lang/String;

    invoke-virtual {v3, v4, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    .line 1617
    invoke-virtual {v0, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    goto :goto_29

    :cond_4c
    const-string v1, "input_options"

    .line 1619
    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    :cond_51
    const-string v0, "option_type"

    .line 1621
    iget-object p2, p2, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;->type:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForInput(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/input/TextInput;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 1597
    iget-object v0, p2, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->botInfo:Ljava/lang/String;

    invoke-direct {p0, p1, v0}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForBotInfo(Lorg/json/JSONObject;Ljava/lang/String;)V

    const-string v0, "input_required"

    .line 1598
    iget-boolean v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->required:Z

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    const-string v0, "input_skip_label"

    .line 1599
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->skipLabel:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "input_label"

    .line 1600
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->inputLabel:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "input_placeholder"

    .line 1601
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->placeholder:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    .line 1602
    iget p2, p2, Lcom/helpshift/conversation/activeconversation/message/input/TextInput;->keyboard:I

    invoke-direct {p0, p1, p2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForInputKeyboard(Lorg/json/JSONObject;I)V

    return-void
.end method

.method private buildMetaForInputKeyboard(Lorg/json/JSONObject;I)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "input_keyboard"

    .line 1581
    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForIsAnswered(Lorg/json/JSONObject;Z)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "is_answered"

    .line 1646
    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForIsMessageEmpty(Lorg/json/JSONObject;Z)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "is_message_empty"

    .line 1535
    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForIsResponseSkipped(Lorg/json/JSONObject;Z)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "is_response_skipped"

    .line 1577
    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForIsSuggestionsReadEvent(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "is_suggestion_read_event_sent"

    .line 1530
    iget-boolean v1, p2, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;->isSuggestionsReadEventSent:Z

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    const-string v0, "suggestion_read_faq_publish_id"

    .line 1531
    iget-object p2, p2, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;->suggestionsReadFAQPublishId:Ljava/lang/String;

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "seen_cursor"

    .line 1626
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->seenAtMessageCursor:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "seen_sync_status"

    .line 1627
    iget-boolean v1, p2, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->isMessageSeenSynced:Z

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    const-string v0, "read_at"

    .line 1628
    iget-object p2, p2, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->readAt:Ljava/lang/String;

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForReferredMessageId(Lorg/json/JSONObject;Ljava/lang/String;)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "referredMessageId"

    .line 1633
    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForReferredMessageType(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageType;)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "referred_message_type"

    .line 1569
    invoke-virtual {p2}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->getValue()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForScreenshotAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 1662
    invoke-direct {p0, p1, p2}, Lcom/helpshift/common/conversation/ConversationDB;->buildJsonObjectForAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;)V

    const-string v0, "thumbnail_url"

    .line 1663
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;->thumbnailUrl:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "referredMessageId"

    .line 1664
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;->refersMessageId:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "is_secure"

    .line 1665
    iget-boolean p2, p2, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;->isSecureAttachment:Z

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForSelectedOptionData(Lorg/json/JSONObject;Ljava/lang/String;)V
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "selected_option_data"

    .line 1573
    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private buildMetaForUserBotControlMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;)V
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    const-string v0, "bot_action_type"

    .line 1546
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;->actionType:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "chatbot_info"

    .line 1547
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;->botInfo:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "bot_ended_reason"

    .line 1548
    iget-object v1, p2, Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;->reason:Ljava/lang/String;

    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v0, "referredMessageId"

    .line 1550
    iget-object p2, p2, Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;->refersMessageId:Ljava/lang/String;

    invoke-virtual {p1, v0, p2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    return-void
.end method

.method private conversationInboxRecordToContentValues(Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;)Landroid/content/ContentValues;
    .registers 6

    .line 776
    new-instance v0, Landroid/content/ContentValues;

    invoke-direct {v0}, Landroid/content/ContentValues;-><init>()V

    .line 777
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "user_local_id"

    iget-wide v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->userLocalId:J

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 778
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "form_name"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->formName:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 779
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "form_email"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->formEmail:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 780
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "description_draft"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->description:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 781
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "description_draft_timestamp"

    iget-wide v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->descriptionTimeStamp:J

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 782
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "description_type"

    iget v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->descriptionType:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 783
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "archival_text"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->archivalText:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 784
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "reply_text"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->replyText:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 785
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "persist_message_box"

    iget-boolean v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->persistMessageBox:Z

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 786
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "since"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->lastSyncTimestamp:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 788
    iget-object v1, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->hasOlderMessages:Ljava/lang/Boolean;

    if-eqz v1, :cond_a5

    .line 789
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "has_older_messages"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->hasOlderMessages:Ljava/lang/Boolean;

    invoke-virtual {v2}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v2

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 791
    :cond_a5
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "last_conv_redaction_time"

    iget-object v2, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->lastConversationsRedactionTime:Ljava/lang/Long;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 794
    :try_start_b1
    iget-object p1, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->imageAttachmentDraft:Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->getImageAttachmentDraftMeta(Lcom/helpshift/conversation/dto/ImagePickerFile;)Ljava/lang/String;

    move-result-object p1

    .line 795
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "attachment_draft"

    invoke-virtual {v0, v1, p1}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V
    :try_end_c1
    .catch Lorg/json/JSONException; {:try_start_b1 .. :try_end_c1} :catch_c2

    goto :goto_ca

    :catch_c2
    move-exception p1

    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in generating meta string for image attachment"

    .line 798
    invoke-static {v1, v2, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_ca
    return-object v0
.end method

.method private cursorToConversationInboxRecord(Landroid/database/Cursor;)Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;
    .registers 21

    move-object/from16 v0, p0

    move-object/from16 v1, p1

    .line 746
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "user_local_id"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v4

    .line 747
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "form_name"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v6

    .line 748
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "form_email"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v7

    .line 749
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "description_draft"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v8

    .line 750
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "description_draft_timestamp"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v9

    .line 751
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "attachment_draft"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v2

    .line 752
    invoke-direct {v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndGetImageAttachmentDraft(Ljava/lang/String;)Lcom/helpshift/conversation/dto/ImagePickerFile;

    move-result-object v11

    .line 753
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "description_type"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getInt(I)I

    move-result v12

    .line 754
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "archival_text"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v13

    .line 755
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "reply_text"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v14

    .line 756
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "persist_message_box"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getInt(I)I

    move-result v2

    const/4 v3, 0x1

    if-ne v2, v3, :cond_a3

    const/4 v15, 0x1

    goto :goto_a5

    :cond_a3
    const/4 v2, 0x0

    const/4 v15, 0x0

    .line 757
    :goto_a5
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "since"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v16

    .line 758
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "has_older_messages"

    invoke-static {v1, v2}, Lcom/helpshift/util/DatabaseUtils;->parseBooleanColumnSafe(Landroid/database/Cursor;Ljava/lang/String;)Ljava/lang/Boolean;

    move-result-object v17

    .line 759
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "last_conv_redaction_time"

    const-class v3, Ljava/lang/Long;

    invoke-static {v1, v2, v3}, Lcom/helpshift/util/DatabaseUtils;->parseColumnSafe(Landroid/database/Cursor;Ljava/lang/String;Ljava/lang/Class;)Ljava/lang/Object;

    move-result-object v1

    move-object/from16 v18, v1

    check-cast v18, Ljava/lang/Long;

    .line 760
    new-instance v1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;

    move-object v3, v1

    invoke-direct/range {v3 .. v18}, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;-><init>(JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;JLcom/helpshift/conversation/dto/ImagePickerFile;ILjava/lang/String;Ljava/lang/String;ZLjava/lang/String;Ljava/lang/Boolean;Ljava/lang/Long;)V

    return-object v1
.end method

.method private cursorToFaq(Landroid/database/Cursor;)Lcom/helpshift/support/Faq;
    .registers 16

    .line 1753
    new-instance v13, Lcom/helpshift/support/Faq;

    const-string v0, "_id"

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v1

    const-string v0, "question_id"

    .line 1754
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v3

    const-string v0, "publish_id"

    .line 1755
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v4

    const-string v0, "language"

    .line 1756
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v5

    const-string v0, "section_id"

    .line 1757
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v6

    const-string v0, "title"

    .line 1758
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v7

    const-string v0, "body"

    .line 1759
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v8

    const-string v0, "helpful"

    .line 1760
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getInt(I)I

    move-result v9

    const-string v0, "rtl"

    .line 1761
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getInt(I)I

    move-result v0

    const/4 v10, 0x1

    if-ne v0, v10, :cond_60

    goto :goto_61

    :cond_60
    const/4 v10, 0x0

    :goto_61
    invoke-static {v10}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v10

    const-string v0, "tags"

    .line 1762
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/util/HSJSONUtils;->jsonToStringArrayList(Ljava/lang/String;)Ljava/util/ArrayList;

    move-result-object v11

    const-string v0, "c_tags"

    .line 1764
    invoke-interface {p1, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p1, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/helpshift/util/HSJSONUtils;->jsonToStringArrayList(Ljava/lang/String;)Ljava/util/ArrayList;

    move-result-object v12

    move-object v0, v13

    invoke-direct/range {v0 .. v12}, Lcom/helpshift/support/Faq;-><init>(JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;ILjava/lang/Boolean;Ljava/util/List;Ljava/util/List;)V

    return-object v13
.end method

.method private cursorToMessageDM(Landroid/database/Cursor;)Lcom/helpshift/conversation/activeconversation/message/MessageDM;
    .registers 31
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    move-object/from16 v0, p0

    move-object/from16 v1, p1

    .line 973
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "_id"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v2

    .line 974
    iget-object v4, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "conversation_id"

    invoke-interface {v1, v4}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v4

    invoke-interface {v1, v4}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v4

    .line 975
    iget-object v6, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "server_id"

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v6

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v8

    .line 976
    iget-object v6, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "body"

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v6

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v10

    .line 977
    iget-object v6, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "author_name"

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v6

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v14

    .line 978
    iget-object v6, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "meta"

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v6

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v6

    .line 979
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "type"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v7

    .line 980
    iget-object v9, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v9}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v9, "created_at"

    invoke-interface {v1, v9}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v9

    invoke-interface {v1, v9}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v11

    .line 981
    invoke-static {v11}, Lcom/helpshift/common/util/HSDateFormatSpec;->convertToEpochTime(Ljava/lang/String;)J

    move-result-wide v12

    .line 982
    iget-object v9, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v9}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v9, "md_state"

    invoke-interface {v1, v9}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v9

    invoke-interface {v1, v9}, Landroid/database/Cursor;->getInt(I)I

    move-result v15

    .line 983
    iget-object v9, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v9}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v9, "is_redacted"

    move/from16 v22, v15

    const/4 v15, 0x0

    invoke-static {v1, v9, v15}, Lcom/helpshift/util/DatabaseUtils;->parseBooleanColumnSafe(Landroid/database/Cursor;Ljava/lang/String;Z)Z

    move-result v1

    .line 984
    invoke-static {v7}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->fromValue(Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/message/MessageType;

    move-result-object v7

    .line 986
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->jsonify(Ljava/lang/String;)Lorg/json/JSONObject;

    move-result-object v6

    .line 987
    sget-object v9, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    invoke-virtual {v7}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v7

    aget v7, v9, v7

    packed-switch v7, :pswitch_data_3c2

    const/4 v1, 0x0

    return-object v1

    .line 1189
    :pswitch_b2
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotActionTypeFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1190
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v17

    .line 1191
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotEndedReasonFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v16

    .line 1192
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v18

    .line 1193
    invoke-direct {v0, v8, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndGetMessageSyncState(Ljava/lang/String;Lorg/json/JSONObject;)I

    move-result v19

    .line 1195
    new-instance v7, Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;

    move-object v9, v7

    move/from16 v23, v1

    move/from16 v1, v22

    invoke-direct/range {v9 .. v19}, Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;I)V

    .line 1197
    iput-object v8, v7, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    move/from16 v24, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move-object v1, v7

    goto/16 :goto_3aa

    :pswitch_db
    move/from16 v23, v1

    move/from16 v1, v22

    .line 1179
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotActionTypeFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1180
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v16

    .line 1181
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseHasNextBotFromMeta(Lorg/json/JSONObject;)Ljava/lang/Boolean;

    move-result-object v17

    .line 1182
    new-instance v9, Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;

    move-object v7, v9

    move/from16 v24, v1

    move-object v1, v9

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move-object v14, v15

    move-object/from16 v15, v16

    invoke-direct/range {v7 .. v15}, Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    .line 1185
    invoke-virtual/range {v17 .. v17}, Ljava/lang/Boolean;->booleanValue()Z

    move-result v7

    iput-boolean v7, v1, Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;->hasNextBot:Z

    goto :goto_117

    :pswitch_102
    move/from16 v23, v1

    move/from16 v24, v22

    .line 1169
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/RequestForReopenMessageDM;

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    invoke-direct/range {v7 .. v13}, Lcom/helpshift/conversation/activeconversation/message/RequestForReopenMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;)V

    .line 1175
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsAnsweredFromMeta(Lorg/json/JSONObject;)Z

    move-result v7

    invoke-virtual {v1, v7}, Lcom/helpshift/conversation/activeconversation/message/RequestForReopenMessageDM;->setAnswered(Z)V

    :goto_117
    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    goto/16 :goto_3aa

    :pswitch_11d
    move/from16 v23, v1

    move/from16 v24, v22

    .line 1150
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseImageAttachmentInfoFromMeta(Lorg/json/JSONObject;)Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;

    move-result-object v1

    .line 1151
    new-instance v15, Lcom/helpshift/conversation/activeconversation/message/AdminImageAttachmentMessageDM;

    iget-object v9, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->url:Ljava/lang/String;

    iget-object v7, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->fileName:Ljava/lang/String;

    move-wide/from16 v25, v2

    iget-object v2, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->thumbnailUrl:Ljava/lang/String;

    iget-object v3, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->contentType:Ljava/lang/String;

    move-wide/from16 v27, v4

    iget-boolean v4, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->isSecure:Z

    iget v5, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->size:I

    move-object/from16 v16, v7

    move-object v7, v15

    move-object/from16 v17, v9

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move-object/from16 v14, v17

    move-object v0, v15

    move-object/from16 v15, v16

    move-object/from16 v16, v2

    move-object/from16 v17, v3

    move/from16 v18, v4

    move/from16 v19, v5

    invoke-direct/range {v7 .. v19}, Lcom/helpshift/conversation/activeconversation/message/AdminImageAttachmentMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;ZI)V

    .line 1163
    iget-object v2, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->filePath:Ljava/lang/String;

    iput-object v2, v0, Lcom/helpshift/conversation/activeconversation/message/AdminImageAttachmentMessageDM;->filePath:Ljava/lang/String;

    .line 1164
    iget-object v1, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->thumbnailFilePath:Ljava/lang/String;

    iput-object v1, v0, Lcom/helpshift/conversation/activeconversation/message/AdminImageAttachmentMessageDM;->thumbnailFilePath:Ljava/lang/String;

    .line 1165
    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/AdminImageAttachmentMessageDM;->updateState()V

    move-object v1, v0

    move-object/from16 v0, p0

    goto/16 :goto_3aa

    :pswitch_160
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1134
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAttachmentInfoFromMeta(Lorg/json/JSONObject;)Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;

    move-result-object v1

    .line 1135
    new-instance v2, Lcom/helpshift/conversation/activeconversation/message/AdminAttachmentMessageDM;

    iget v3, v1, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->size:I

    iget-object v15, v1, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->contentType:Ljava/lang/String;

    iget-object v4, v1, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->url:Ljava/lang/String;

    iget-object v5, v1, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->fileName:Ljava/lang/String;

    iget-boolean v9, v1, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->isSecure:Z

    move-object v7, v2

    move/from16 v18, v9

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move v14, v3

    move-object/from16 v16, v4

    move-object/from16 v17, v5

    invoke-direct/range {v7 .. v18}, Lcom/helpshift/conversation/activeconversation/message/AdminAttachmentMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Z)V

    .line 1145
    iget-object v1, v1, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->filePath:Ljava/lang/String;

    iput-object v1, v2, Lcom/helpshift/conversation/activeconversation/message/AdminAttachmentMessageDM;->filePath:Ljava/lang/String;

    .line 1146
    invoke-virtual {v2}, Lcom/helpshift/conversation/activeconversation/message/AdminAttachmentMessageDM;->updateState()V

    goto :goto_1dd

    :pswitch_18f
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1126
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    .line 1131
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsAnsweredFromMeta(Lorg/json/JSONObject;)Z

    move-result v2

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move v14, v2

    invoke-direct/range {v7 .. v14}, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Z)V

    goto/16 :goto_3aa

    :pswitch_1a8
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1109
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseImageAttachmentInfoFromMeta(Lorg/json/JSONObject;)Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;

    move-result-object v1

    .line 1110
    new-instance v2, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;

    iget-object v15, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->contentType:Ljava/lang/String;

    iget-object v3, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->thumbnailUrl:Ljava/lang/String;

    iget-object v4, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->fileName:Ljava/lang/String;

    iget-object v5, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->url:Ljava/lang/String;

    iget v7, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->size:I

    iget-boolean v9, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->isSecure:Z

    move/from16 v20, v9

    move-object v9, v2

    move-object/from16 v16, v3

    move-object/from16 v17, v4

    move-object/from16 v18, v5

    move/from16 v19, v7

    invoke-direct/range {v9 .. v20}, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;IZ)V

    .line 1120
    iget-object v1, v1, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->filePath:Ljava/lang/String;

    iput-object v1, v2, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;->filePath:Ljava/lang/String;

    .line 1121
    iput-object v8, v2, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;->serverId:Ljava/lang/String;

    .line 1122
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v2, v1}, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;->setRefersMessageId(Ljava/lang/String;)V

    :goto_1dd
    move-object v1, v2

    goto/16 :goto_3aa

    :pswitch_1e0
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1101
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/ConfirmationRejectedMessageDM;

    .line 1105
    invoke-direct {v0, v8, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndGetMessageSyncState(Ljava/lang/String;Lorg/json/JSONObject;)I

    move-result v15

    move-object v9, v1

    invoke-direct/range {v9 .. v15}, Lcom/helpshift/conversation/activeconversation/message/ConfirmationRejectedMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;I)V

    .line 1106
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    goto/16 :goto_3aa

    :pswitch_1f6
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1093
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/ConfirmationAcceptedMessageDM;

    .line 1097
    invoke-direct {v0, v8, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndGetMessageSyncState(Ljava/lang/String;Lorg/json/JSONObject;)I

    move-result v15

    move-object v9, v1

    invoke-direct/range {v9 .. v15}, Lcom/helpshift/conversation/activeconversation/message/ConfirmationAcceptedMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;I)V

    .line 1098
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    goto/16 :goto_3aa

    :pswitch_20c
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1083
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;

    .line 1087
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1088
    invoke-direct {v0, v8, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndGetMessageSyncState(Ljava/lang/String;Lorg/json/JSONObject;)I

    move-result v16

    move-object v9, v1

    invoke-direct/range {v9 .. v16}, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;I)V

    .line 1089
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    .line 1090
    move-object v2, v1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;

    invoke-direct {v0, v2, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndSetFollowUpRejectedDataFromMeta(Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;Lorg/json/JSONObject;)V

    goto/16 :goto_3aa

    :pswitch_22c
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1074
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/FollowupAcceptedMessageDM;

    .line 1078
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1079
    invoke-direct {v0, v8, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndGetMessageSyncState(Ljava/lang/String;Lorg/json/JSONObject;)I

    move-result v16

    move-object v9, v1

    invoke-direct/range {v9 .. v16}, Lcom/helpshift/conversation/activeconversation/message/FollowupAcceptedMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;I)V

    .line 1080
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    goto/16 :goto_3aa

    :pswitch_246
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1066
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;

    .line 1071
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsAnsweredFromMeta(Lorg/json/JSONObject;)Z

    move-result v2

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move v14, v2

    invoke-direct/range {v7 .. v14}, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Z)V

    goto/16 :goto_3aa

    :pswitch_25f
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1057
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/AcceptedAppReviewMessageDM;

    .line 1061
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1062
    invoke-direct {v0, v8, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndGetMessageSyncState(Ljava/lang/String;Lorg/json/JSONObject;)I

    move-result v16

    move-object v9, v1

    invoke-direct/range {v9 .. v16}, Lcom/helpshift/conversation/activeconversation/message/AcceptedAppReviewMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;I)V

    .line 1063
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    goto/16 :goto_3aa

    :pswitch_279
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1046
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageWithOptionInputDM;

    .line 1047
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseFAQListFromMeta(Lorg/json/JSONObject;)Ljava/util/List;

    move-result-object v2

    .line 1048
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1049
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputRequiredFromMeta(Lorg/json/JSONObject;)Z

    move-result v16

    .line 1050
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v17

    .line 1051
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputSkipLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v18

    .line 1052
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputOptionsFromMeta(Lorg/json/JSONObject;)Ljava/util/List;

    move-result-object v19

    .line 1053
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsSuggestionsReadEventSent(Lorg/json/JSONObject;)Z

    move-result v20

    .line 1054
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseSuggestionReadFAQPublishId(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v21

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move-object v14, v2

    invoke-direct/range {v7 .. v21}, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageWithOptionInputDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/util/List;Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;Ljava/util/List;ZLjava/lang/String;)V

    goto/16 :goto_3aa

    :pswitch_2ae
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1040
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;

    .line 1041
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseFAQListFromMeta(Lorg/json/JSONObject;)Ljava/util/List;

    move-result-object v2

    .line 1042
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsSuggestionsReadEventSent(Lorg/json/JSONObject;)Z

    move-result v15

    .line 1043
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseSuggestionReadFAQPublishId(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v16

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move-object v14, v2

    invoke-direct/range {v7 .. v16}, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/util/List;ZLjava/lang/String;)V

    goto/16 :goto_3aa

    :pswitch_2cf
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1029
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputOptionsFromMeta(Lorg/json/JSONObject;)Ljava/util/List;

    move-result-object v18

    .line 1030
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithOptionInputDM;

    .line 1032
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v2

    .line 1033
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputRequiredFromMeta(Lorg/json/JSONObject;)Z

    move-result v15

    .line 1034
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v16

    .line 1035
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputSkipLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v17

    .line 1037
    invoke-interface/range {v18 .. v18}, Ljava/util/List;->size()I

    move-result v3

    invoke-direct {v0, v6, v3}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputOptionTypeFromMeta(Lorg/json/JSONObject;I)Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    move-result-object v19

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move-object v14, v2

    invoke-direct/range {v7 .. v19}, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithOptionInputDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;Ljava/util/List;Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;)V

    goto/16 :goto_3aa

    :pswitch_300
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1019
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithTextInputDM;

    .line 1020
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v2

    .line 1021
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputPlaceholderFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1022
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputRequiredFromMeta(Lorg/json/JSONObject;)Z

    move-result v16

    .line 1023
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v17

    .line 1024
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputSkipLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v18

    .line 1025
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputKeyboardFromMeta(Lorg/json/JSONObject;)I

    move-result v19

    .line 1026
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsMessageEmptyFromMeta(Lorg/json/JSONObject;)Z

    move-result v20

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    move-object v14, v2

    invoke-direct/range {v7 .. v20}, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithTextInputDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;IZ)V

    goto/16 :goto_3aa

    :pswitch_331
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1016
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/AdminMessageDM;

    move-object v7, v1

    move-object v9, v10

    move-object v10, v11

    move-wide v11, v12

    move-object v13, v14

    invoke-direct/range {v7 .. v13}, Lcom/helpshift/conversation/activeconversation/message/AdminMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;)V

    goto :goto_3aa

    :pswitch_344
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 1007
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;

    .line 1008
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v15

    .line 1009
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsResponseSkippedFromMeta(Lorg/json/JSONObject;)Z

    move-result v16

    .line 1010
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseSelectedOptionDataFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v17

    .line 1011
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v18

    .line 1012
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageTypeFromMeta(Lorg/json/JSONObject;)Lcom/helpshift/conversation/activeconversation/message/MessageType;

    move-result-object v19

    move-object v9, v1

    invoke-direct/range {v9 .. v19}, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;ZLjava/lang/String;Ljava/lang/String;Lcom/helpshift/conversation/activeconversation/message/MessageType;)V

    .line 1013
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    goto :goto_3aa

    :pswitch_369
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 993
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;

    .line 995
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseInputKeyboardFromMeta(Lorg/json/JSONObject;)I

    move-result v15

    .line 996
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v16

    .line 997
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsResponseSkippedFromMeta(Lorg/json/JSONObject;)Z

    move-result v17

    .line 998
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v18

    .line 999
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseIsMessageEmptyFromMeta(Lorg/json/JSONObject;)Z

    move-result v19

    move-object v9, v1

    invoke-direct/range {v9 .. v19}, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;ILjava/lang/String;ZLjava/lang/String;Z)V

    .line 1001
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->serverId:Ljava/lang/String;

    .line 1002
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseDateTimeFromMeta(Lorg/json/JSONObject;)J

    move-result-wide v2

    iput-wide v2, v1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->dateInMillis:J

    .line 1003
    invoke-direct {v0, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseTimeZoneIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;

    move-result-object v2

    iput-object v2, v1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->timeZoneId:Ljava/lang/String;

    goto :goto_3aa

    :pswitch_39a
    move/from16 v23, v1

    move-wide/from16 v25, v2

    move-wide/from16 v27, v4

    move/from16 v24, v22

    .line 989
    new-instance v1, Lcom/helpshift/conversation/activeconversation/message/UserMessageDM;

    move-object v9, v1

    invoke-direct/range {v9 .. v14}, Lcom/helpshift/conversation/activeconversation/message/UserMessageDM;-><init>(Ljava/lang/String;Ljava/lang/String;JLjava/lang/String;)V

    .line 990
    iput-object v8, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    .line 1206
    :goto_3aa
    invoke-static/range {v27 .. v28}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    iput-object v2, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->conversationLocalId:Ljava/lang/Long;

    .line 1207
    invoke-static/range {v25 .. v26}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    iput-object v2, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->localId:Ljava/lang/Long;

    move/from16 v2, v24

    .line 1208
    iput v2, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->deliveryState:I

    move/from16 v2, v23

    .line 1209
    iput-boolean v2, v1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->isRedacted:Z

    .line 1210
    invoke-direct {v0, v1, v6}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndSetMessageSeenData(Lcom/helpshift/conversation/activeconversation/message/MessageDM;Lorg/json/JSONObject;)V

    return-object v1

    :pswitch_data_3c2
    .packed-switch 0x1
        :pswitch_39a
        :pswitch_369
        :pswitch_344
        :pswitch_331
        :pswitch_300
        :pswitch_2cf
        :pswitch_2ae
        :pswitch_279
        :pswitch_25f
        :pswitch_246
        :pswitch_22c
        :pswitch_20c
        :pswitch_1f6
        :pswitch_1e0
        :pswitch_1a8
        :pswitch_18f
        :pswitch_160
        :pswitch_11d
        :pswitch_102
        :pswitch_db
        :pswitch_b2
    .end packed-switch
.end method

.method private cursorToReadableConversation(Landroid/database/Cursor;)Lcom/helpshift/conversation/activeconversation/model/Conversation;
    .registers 34

    move-object/from16 v0, p0

    move-object/from16 v1, p1

    .line 861
    iget-object v2, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "_id"

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v1, v2}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    .line 862
    iget-object v3, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "user_local_id"

    invoke-interface {v1, v3}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v3

    invoke-interface {v1, v3}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v3

    .line 863
    iget-object v5, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v5}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "server_id"

    invoke-interface {v1, v5}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v5

    invoke-interface {v1, v5}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v5

    .line 864
    iget-object v6, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "publish_id"

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v6

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v14

    .line 865
    iget-object v6, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "uuid"

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v6

    invoke-interface {v1, v6}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v6

    .line 866
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "title"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v8

    .line 867
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "show_agent_name"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getInt(I)I

    move-result v7

    const/4 v10, 0x1

    if-ne v7, v10, :cond_77

    const/16 v16, 0x1

    goto :goto_79

    :cond_77
    const/16 v16, 0x0

    .line 869
    :goto_79
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "message_cursor"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v15

    .line 870
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "start_new_conversation_action"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getInt(I)I

    move-result v7

    if-ne v7, v10, :cond_9b

    const/4 v13, 0x1

    goto :goto_9c

    :cond_9b
    const/4 v13, 0x0

    .line 872
    :goto_9c
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "meta"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v11

    .line 873
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "created_at"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v10

    .line 874
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "epoch_time_created_at"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v17

    .line 875
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "updated_at"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v19

    .line 876
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "pre_conv_server_id"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v12

    .line 877
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "last_user_activity_time"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    move-object/from16 v20, v10

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v9

    .line 878
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "issue_type"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v21

    .line 879
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "full_privacy_enabled"

    move-wide/from16 v22, v9

    const/4 v9, 0x0

    invoke-static {v1, v7, v9}, Lcom/helpshift/util/DatabaseUtils;->parseBooleanColumnSafe(Landroid/database/Cursor;Ljava/lang/String;Z)Z

    move-result v10

    .line 880
    iget-object v7, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v7}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v7, "state"

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v7

    invoke-interface {v1, v7}, Landroid/database/Cursor;->getInt(I)I

    move-result v7

    .line 881
    invoke-static {v7}, Lcom/helpshift/conversation/dto/IssueState;->fromInt(I)Lcom/helpshift/conversation/dto/IssueState;

    move-result-object v7

    .line 882
    iget-object v9, v0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v9}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v9, "is_redacted"

    move-object/from16 v24, v7

    const/4 v7, 0x0

    invoke-static {v1, v9, v7}, Lcom/helpshift/util/DatabaseUtils;->parseBooleanColumnSafe(Landroid/database/Cursor;Ljava/lang/String;Z)Z

    move-result v1

    .line 884
    new-instance v9, Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-object/from16 v25, v24

    move-object v7, v9

    move/from16 v26, v1

    move-object v0, v9

    move-wide/from16 v27, v22

    move-object/from16 v9, v25

    move v1, v10

    move-object/from16 v10, v20

    move/from16 v30, v1

    move-object/from16 v29, v11

    move-object v1, v12

    move-wide/from16 v11, v17

    move/from16 v31, v13

    move-object/from16 v13, v19

    move-object/from16 v17, v21

    invoke-direct/range {v7 .. v17}, Lcom/helpshift/conversation/activeconversation/model/Conversation;-><init>(Ljava/lang/String;Lcom/helpshift/conversation/dto/IssueState;Ljava/lang/String;JLjava/lang/String;Ljava/lang/String;Ljava/lang/String;ZLjava/lang/String;)V

    .line 893
    iput-object v5, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->serverId:Ljava/lang/String;

    .line 894
    iput-object v1, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->preConversationServerId:Ljava/lang/String;

    .line 895
    invoke-virtual {v2}, Ljava/lang/Long;->longValue()J

    move-result-wide v1

    invoke-virtual {v0, v1, v2}, Lcom/helpshift/conversation/activeconversation/model/Conversation;->setLocalId(J)V

    .line 896
    iput-object v6, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->localUUID:Ljava/lang/String;

    move-object/from16 v1, v25

    .line 897
    iput-object v1, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->state:Lcom/helpshift/conversation/dto/IssueState;

    .line 898
    iput-wide v3, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->userLocalId:J

    move/from16 v9, v31

    .line 899
    iput-boolean v9, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isStartNewConversationClicked:Z

    move-wide/from16 v1, v27

    .line 900
    iput-wide v1, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->lastUserActivityTime:J

    move/from16 v1, v30

    .line 901
    iput-boolean v1, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->wasFullPrivacyEnabledAtCreation:Z

    move/from16 v1, v26

    .line 902
    iput-boolean v1, v0, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isRedacted:Z

    move-object/from16 v2, v29

    move-object/from16 v1, p0

    .line 903
    invoke-direct {v1, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->parseAndSetMetaData(Lcom/helpshift/conversation/activeconversation/model/Conversation;Ljava/lang/String;)V

    return-object v0
.end method

.method private exists(Landroid/database/sqlite/SQLiteDatabase;Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)Z
    .registers 7

    .line 740
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "SELECT COUNT(*) FROM "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p2, " WHERE "

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p2, " LIMIT 1"

    invoke-virtual {v0, p2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-static {p1, p2, p4}, Landroid/database/DatabaseUtils;->longForQuery(Landroid/database/sqlite/SQLiteDatabase;Ljava/lang/String;[Ljava/lang/String;)J

    move-result-wide p1

    const-wide/16 p3, 0x0

    cmp-long v0, p1, p3

    if-lez v0, :cond_2a

    const/4 p1, 0x1

    goto :goto_2b

    :cond_2a
    const/4 p1, 0x0

    :goto_2b
    return p1
.end method

.method private static faqToContentValues(Lcom/helpshift/support/Faq;)Landroid/content/ContentValues;
    .registers 5

    .line 146
    new-instance v0, Landroid/content/ContentValues;

    invoke-direct {v0}, Landroid/content/ContentValues;-><init>()V

    const-string v1, "question_id"

    .line 147
    invoke-virtual {p0}, Lcom/helpshift/support/Faq;->getId()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "publish_id"

    .line 148
    iget-object v2, p0, Lcom/helpshift/support/Faq;->publish_id:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "language"

    .line 149
    iget-object v2, p0, Lcom/helpshift/support/Faq;->language:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "section_id"

    .line 150
    iget-object v2, p0, Lcom/helpshift/support/Faq;->section_publish_id:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "title"

    .line 151
    iget-object v2, p0, Lcom/helpshift/support/Faq;->title:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "body"

    .line 152
    iget-object v2, p0, Lcom/helpshift/support/Faq;->body:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "helpful"

    .line 153
    iget v2, p0, Lcom/helpshift/support/Faq;->is_helpful:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    const-string v1, "rtl"

    .line 154
    iget-object v2, p0, Lcom/helpshift/support/Faq;->is_rtl:Ljava/lang/Boolean;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Boolean;)V

    const-string v1, "tags"

    .line 155
    new-instance v2, Lorg/json/JSONArray;

    invoke-virtual {p0}, Lcom/helpshift/support/Faq;->getTags()Ljava/util/List;

    move-result-object v3

    invoke-direct {v2, v3}, Lorg/json/JSONArray;-><init>(Ljava/util/Collection;)V

    invoke-static {v2}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    const-string v1, "c_tags"

    .line 156
    new-instance v2, Lorg/json/JSONArray;

    invoke-virtual {p0}, Lcom/helpshift/support/Faq;->getCategoryTags()Ljava/util/List;

    move-result-object p0

    invoke-direct {v2, p0}, Lorg/json/JSONArray;-><init>(Ljava/util/Collection;)V

    invoke-static {v2}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p0

    invoke-virtual {v0, v1, p0}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    return-object v0
.end method

.method private getBooleanFromJson(Lorg/json/JSONObject;Ljava/lang/String;Z)Z
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 1281
    invoke-virtual {p1, p2, p3}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p1

    return p1
.end method

.method private getConversationMeta(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Ljava/lang/String;
    .registers 7
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 847
    iget-object v0, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->csatState:Lcom/helpshift/conversation/states/ConversationCSATState;

    .line 848
    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    .line 849
    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->csatFeedback:Ljava/lang/String;

    .line 850
    iget v3, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->csatRating:I

    const-string v4, "csat_feedback"

    .line 851
    invoke-virtual {v1, v4, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v2, "csat_rating"

    .line 852
    invoke-virtual {v1, v2, v3}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    const-string v2, "csat_state"

    .line 853
    invoke-virtual {v0}, Lcom/helpshift/conversation/states/ConversationCSATState;->getValue()I

    move-result v0

    invoke-virtual {v1, v2, v0}, Lorg/json/JSONObject;->put(Ljava/lang/String;I)Lorg/json/JSONObject;

    const-string v0, "increment_message_count"

    .line 854
    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->shouldIncrementMessageCount:Z

    invoke-virtual {v1, v0, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    const-string v0, "ended_delegate_sent"

    .line 855
    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isConversationEndedDelegateSent:Z

    invoke-virtual {v1, v0, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    const-string v0, "is_autofilled_preissue"

    .line 856
    iget-boolean p1, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isAutoFilledPreIssue:Z

    invoke-virtual {v1, v0, p1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    .line 857
    invoke-virtual {v1}, Lorg/json/JSONObject;->toString()Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private getImageAttachmentDraftMeta(Lcom/helpshift/conversation/dto/ImagePickerFile;)Ljava/lang/String;
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    if-nez p1, :cond_4

    const/4 p1, 0x0

    return-object p1

    .line 838
    :cond_4
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    const-string v1, "image_draft_orig_name"

    .line 839
    iget-object v2, p1, Lcom/helpshift/conversation/dto/ImagePickerFile;->originalFileName:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v1, "image_draft_orig_size"

    .line 840
    iget-object v2, p1, Lcom/helpshift/conversation/dto/ImagePickerFile;->originalFileSize:Ljava/lang/Long;

    invoke-virtual {v0, v1, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v1, "image_draft_file_path"

    .line 841
    iget-object v2, p1, Lcom/helpshift/conversation/dto/ImagePickerFile;->filePath:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;

    const-string v1, "image_copy_done"

    .line 842
    iget-boolean p1, p1, Lcom/helpshift/conversation/dto/ImagePickerFile;->isFileCompressionAndCopyingDone:Z

    invoke-virtual {v0, v1, p1}, Lorg/json/JSONObject;->put(Ljava/lang/String;Z)Lorg/json/JSONObject;

    .line 843
    invoke-virtual {v0}, Lorg/json/JSONObject;->toString()Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method public static declared-synchronized getInstance(Landroid/content/Context;)Lcom/helpshift/common/conversation/ConversationDB;
    .registers 3

    const-class v0, Lcom/helpshift/common/conversation/ConversationDB;

    monitor-enter v0

    .line 139
    :try_start_3
    sget-object v1, Lcom/helpshift/common/conversation/ConversationDB;->instance:Lcom/helpshift/common/conversation/ConversationDB;

    if-nez v1, :cond_e

    .line 140
    new-instance v1, Lcom/helpshift/common/conversation/ConversationDB;

    invoke-direct {v1, p0}, Lcom/helpshift/common/conversation/ConversationDB;-><init>(Landroid/content/Context;)V

    sput-object v1, Lcom/helpshift/common/conversation/ConversationDB;->instance:Lcom/helpshift/common/conversation/ConversationDB;

    .line 142
    :cond_e
    sget-object p0, Lcom/helpshift/common/conversation/ConversationDB;->instance:Lcom/helpshift/common/conversation/ConversationDB;
    :try_end_10
    .catchall {:try_start_3 .. :try_end_10} :catchall_12

    monitor-exit v0

    return-object p0

    :catchall_12
    move-exception p0

    .line 138
    monitor-exit v0

    throw p0
.end method

.method private getIntFromJson(Lorg/json/JSONObject;Ljava/lang/String;I)I
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 1273
    invoke-virtual {p1, p2, p3}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;I)I

    move-result p1

    return p1
.end method

.method private getMessageMeta(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Ljava/lang/String;
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lorg/json/JSONException;
        }
    .end annotation

    .line 1398
    iget-object v0, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->messageType:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    .line 1400
    sget-object v1, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    invoke-virtual {v0}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v0

    aget v0, v1, v0

    const/4 v1, 0x0

    packed-switch v0, :pswitch_data_184

    move-object v0, v1

    goto/16 :goto_17c

    .line 1507
    :pswitch_11
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1508
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;

    .line 1509
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForUserBotControlMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/UserBotControlMessageDM;)V

    .line 1510
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForAutoRetriableMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;)V

    goto/16 :goto_17c

    .line 1503
    :pswitch_20
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1504
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;

    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForAdminBotControlMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AdminBotControlMessageDM;)V

    goto/16 :goto_17c

    .line 1464
    :pswitch_2c
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1465
    move-object v2, p1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/RequestForReopenMessageDM;

    .line 1466
    invoke-virtual {v2}, Lcom/helpshift/conversation/activeconversation/message/RequestForReopenMessageDM;->isAnswered()Z

    move-result v2

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsAnswered(Lorg/json/JSONObject;Z)V

    .line 1467
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    goto/16 :goto_17c

    .line 1494
    :pswitch_40
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1495
    move-object v2, p1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/ImageAttachmentMessageDM;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForImageAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/ImageAttachmentMessageDM;)V

    .line 1496
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    goto/16 :goto_17c

    .line 1488
    :pswitch_50
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1489
    move-object v2, p1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;

    .line 1490
    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildJsonObjectForAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AttachmentMessageDM;)V

    .line 1491
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    goto/16 :goto_17c

    .line 1458
    :pswitch_60
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1459
    move-object v2, p1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;

    .line 1460
    iget-boolean v2, v2, Lcom/helpshift/conversation/activeconversation/message/RequestScreenshotMessageDM;->isAnswered:Z

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsAnswered(Lorg/json/JSONObject;Z)V

    .line 1461
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    goto/16 :goto_17c

    .line 1499
    :pswitch_72
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1500
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;

    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForScreenshotAttachmentMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/ScreenshotMessageDM;)V

    goto/16 :goto_17c

    .line 1518
    :pswitch_7e
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1519
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/ConfirmationRejectedMessageDM;

    .line 1520
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForAutoRetriableMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;)V

    goto/16 :goto_17c

    .line 1513
    :pswitch_8a
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1514
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/ConfirmationAcceptedMessageDM;

    .line 1515
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForAutoRetriableMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;)V

    goto/16 :goto_17c

    .line 1476
    :pswitch_96
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1477
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;

    .line 1478
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForFollowUpRejected(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;)V

    .line 1479
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForAutoRetriableMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;)V

    goto/16 :goto_17c

    .line 1470
    :pswitch_a5
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1471
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/FollowupAcceptedMessageDM;

    .line 1472
    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/FollowupAcceptedMessageDM;->referredMessageId:Ljava/lang/String;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForReferredMessageId(Lorg/json/JSONObject;Ljava/lang/String;)V

    .line 1473
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForAutoRetriableMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;)V

    goto/16 :goto_17c

    .line 1482
    :pswitch_b6
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1483
    move-object v2, p1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;

    .line 1484
    iget-boolean v2, v2, Lcom/helpshift/conversation/activeconversation/message/RequestAppReviewMessageDM;->isAnswered:Z

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsAnswered(Lorg/json/JSONObject;Z)V

    .line 1485
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    goto/16 :goto_17c

    .line 1452
    :pswitch_c8
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1453
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/AcceptedAppReviewMessageDM;

    .line 1454
    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/AcceptedAppReviewMessageDM;->referredMessageId:Ljava/lang/String;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForReferredMessageId(Lorg/json/JSONObject;Ljava/lang/String;)V

    .line 1455
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForAutoRetriableMessage(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/AutoRetriableMessageDM;)V

    goto/16 :goto_17c

    .line 1445
    :pswitch_d9
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1446
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    .line 1447
    move-object v2, p1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForFAQList(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;)V

    .line 1448
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageWithOptionInputDM;

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageWithOptionInputDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForInput(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;)V

    .line 1449
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsSuggestionsReadEvent(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;)V

    goto/16 :goto_17c

    .line 1439
    :pswitch_f3
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1440
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    .line 1441
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;

    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForFAQList(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;)V

    .line 1442
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsSuggestionsReadEvent(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM;)V

    goto/16 :goto_17c

    .line 1434
    :pswitch_105
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1435
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    .line 1436
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithOptionInputDM;

    iget-object p1, p1, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithOptionInputDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;

    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForInput(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/input/OptionInput;)V

    goto :goto_17c

    .line 1427
    :pswitch_115
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1428
    move-object v2, p1

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithTextInputDM;

    .line 1429
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    .line 1430
    iget-object p1, v2, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithTextInputDM;->input:Lcom/helpshift/conversation/activeconversation/message/input/TextInput;

    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForInput(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/input/TextInput;)V

    .line 1431
    iget-boolean p1, v2, Lcom/helpshift/conversation/activeconversation/message/AdminMessageWithTextInputDM;->isMessageEmpty:Z

    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsMessageEmpty(Lorg/json/JSONObject;Z)V

    goto :goto_17c

    .line 1423
    :pswitch_12b
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1424
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForMessageSeenData(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V

    goto :goto_17c

    .line 1413
    :pswitch_134
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1414
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;

    .line 1416
    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;->botInfo:Ljava/lang/String;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForBotInfo(Lorg/json/JSONObject;Ljava/lang/String;)V

    .line 1417
    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;->skipped:Z

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsResponseSkipped(Lorg/json/JSONObject;Z)V

    .line 1418
    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;->getReferredMessageId()Ljava/lang/String;

    move-result-object v2

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForReferredMessageId(Lorg/json/JSONObject;Ljava/lang/String;)V

    .line 1419
    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;->referredMessageType:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForReferredMessageType(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/MessageType;)V

    .line 1420
    iget-object p1, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForOptionInput;->optionData:Ljava/lang/String;

    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForSelectedOptionData(Lorg/json/JSONObject;Ljava/lang/String;)V

    goto :goto_17c

    .line 1402
    :pswitch_157
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1403
    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;

    .line 1405
    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->botInfo:Ljava/lang/String;

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForBotInfo(Lorg/json/JSONObject;Ljava/lang/String;)V

    .line 1406
    iget v2, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->keyboard:I

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForInputKeyboard(Lorg/json/JSONObject;I)V

    .line 1407
    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->skipped:Z

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsResponseSkipped(Lorg/json/JSONObject;Z)V

    .line 1408
    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->getReferredMessageId()Ljava/lang/String;

    move-result-object v2

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForReferredMessageId(Lorg/json/JSONObject;Ljava/lang/String;)V

    .line 1409
    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;->isMessageEmpty:Z

    invoke-direct {p0, v0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForIsMessageEmpty(Lorg/json/JSONObject;Z)V

    .line 1410
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->buildMetaForDateTime(Lorg/json/JSONObject;Lcom/helpshift/conversation/activeconversation/message/UserResponseMessageForTextInputDM;)V

    :goto_17c
    if-nez v0, :cond_17f

    return-object v1

    .line 1526
    :cond_17f
    invoke-virtual {v0}, Lorg/json/JSONObject;->toString()Ljava/lang/String;

    move-result-object p1

    return-object p1

    :pswitch_data_184
    .packed-switch 0x2
        :pswitch_157
        :pswitch_134
        :pswitch_12b
        :pswitch_115
        :pswitch_105
        :pswitch_f3
        :pswitch_d9
        :pswitch_c8
        :pswitch_b6
        :pswitch_a5
        :pswitch_96
        :pswitch_8a
        :pswitch_7e
        :pswitch_72
        :pswitch_60
        :pswitch_50
        :pswitch_40
        :pswitch_2c
        :pswitch_20
        :pswitch_11
    .end packed-switch
.end method

.method private getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 1277
    invoke-virtual {p1, p2, p3}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private jsonify(Ljava/lang/String;)Lorg/json/JSONObject;
    .registers 5

    .line 1355
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    .line 1357
    invoke-static {p1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_c

    return-object v0

    .line 1362
    :cond_c
    :try_start_c
    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1, p1}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V
    :try_end_11
    .catch Lorg/json/JSONException; {:try_start_c .. :try_end_11} :catch_13

    move-object v0, v1

    goto :goto_1b

    :catch_13
    move-exception p1

    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Exception in jsonify"

    .line 1365
    invoke-static {v1, v2, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_1b
    return-object v0
.end method

.method private parseAndGetImageAttachmentDraft(Ljava/lang/String;)Lcom/helpshift/conversation/dto/ImagePickerFile;
    .registers 12

    const/4 v0, 0x0

    if-nez p1, :cond_4

    return-object v0

    .line 957
    :cond_4
    :try_start_4
    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1, p1}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    const-string p1, "image_draft_orig_name"

    .line 958
    invoke-virtual {v1, p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    const-string v2, "image_draft_orig_size"

    const-wide/16 v3, -0x1

    .line 959
    invoke-virtual {v1, v2, v3, v4}, Lorg/json/JSONObject;->optLong(Ljava/lang/String;J)J

    move-result-wide v5

    invoke-static {v5, v6}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    const-string v5, "image_draft_file_path"

    .line 960
    invoke-virtual {v1, v5, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v5

    const-string v6, "image_copy_done"

    const/4 v7, 0x0

    .line 961
    invoke-virtual {v1, v6, v7}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result v1

    .line 962
    new-instance v6, Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-virtual {v2}, Ljava/lang/Long;->longValue()J

    move-result-wide v7

    cmp-long v9, v7, v3

    if-nez v9, :cond_33

    move-object v2, v0

    :cond_33
    invoke-direct {v6, v5, p1, v2}, Lcom/helpshift/conversation/dto/ImagePickerFile;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Long;)V
    :try_end_36
    .catch Lorg/json/JSONException; {:try_start_4 .. :try_end_36} :catch_3b

    .line 963
    :try_start_36
    iput-boolean v1, v6, Lcom/helpshift/conversation/dto/ImagePickerFile;->isFileCompressionAndCopyingDone:Z
    :try_end_38
    .catch Lorg/json/JSONException; {:try_start_36 .. :try_end_38} :catch_39

    goto :goto_44

    :catch_39
    move-exception p1

    goto :goto_3d

    :catch_3b
    move-exception p1

    move-object v6, v0

    :goto_3d
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in parseAndGetImageAttachmentDraft"

    .line 966
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_44
    return-object v6
.end method

.method private parseAndGetMessageSyncState(Ljava/lang/String;Lorg/json/JSONObject;)I
    .registers 4
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 1336
    invoke-static {p1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result p1

    if-nez p1, :cond_8

    const/4 p1, 0x2

    return p1

    :cond_8
    const-string p1, "message_sync_status"

    const/4 v0, 0x1

    .line 1340
    invoke-virtual {p2, p1, v0}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;I)I

    move-result p1

    return p1
.end method

.method private parseAndSetFollowUpRejectedDataFromMeta(Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;Lorg/json/JSONObject;)V
    .registers 6
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "rejected_reason"

    .line 1389
    invoke-virtual {p2, v0}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;)I

    move-result v0

    const-string v1, "rejected_conv_id"

    const/4 v2, 0x0

    .line 1390
    invoke-virtual {p2, v1, v2}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p2

    .line 1392
    iput v0, p1, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;->reason:I

    .line 1393
    iput-object p2, p1, Lcom/helpshift/conversation/activeconversation/message/FollowupRejectedMessageDM;->openConversationId:Ljava/lang/String;

    return-void
.end method

.method private parseAndSetMessageSeenData(Lcom/helpshift/conversation/activeconversation/message/MessageDM;Lorg/json/JSONObject;)V
    .registers 7
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "read_at"

    const-string v1, ""

    .line 1345
    invoke-virtual {p2, v0, v1}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    const-string v1, "seen_cursor"

    const/4 v2, 0x0

    .line 1346
    invoke-virtual {p2, v1, v2}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    const-string v2, "seen_sync_status"

    const/4 v3, 0x0

    .line 1347
    invoke-virtual {p2, v2, v3}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p2

    .line 1348
    iput-object v1, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->seenAtMessageCursor:Ljava/lang/String;

    .line 1349
    iput-boolean p2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->isMessageSeenSynced:Z

    .line 1350
    iput-object v0, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->readAt:Ljava/lang/String;

    return-void
.end method

.method private parseAndSetMetaData(Lcom/helpshift/conversation/activeconversation/model/Conversation;Ljava/lang/String;)V
    .registers 8

    if-nez p2, :cond_3

    return-void

    .line 932
    :cond_3
    :try_start_3
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0, p2}, Lorg/json/JSONObject;-><init>(Ljava/lang/String;)V

    const-string p2, "csat_rating"

    const/4 v1, 0x0

    .line 933
    invoke-virtual {v0, p2, v1}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;I)I

    move-result p2

    const-string v2, "csat_state"

    .line 934
    sget-object v3, Lcom/helpshift/conversation/states/ConversationCSATState;->NONE:Lcom/helpshift/conversation/states/ConversationCSATState;

    invoke-virtual {v3}, Lcom/helpshift/conversation/states/ConversationCSATState;->getValue()I

    move-result v3

    invoke-virtual {v0, v2, v3}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;I)I

    move-result v2

    const-string v3, "csat_feedback"

    const/4 v4, 0x0

    .line 935
    invoke-virtual {v0, v3, v4}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    .line 936
    iput p2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->csatRating:I

    .line 937
    invoke-static {v2}, Lcom/helpshift/conversation/states/ConversationCSATState;->fromInt(I)Lcom/helpshift/conversation/states/ConversationCSATState;

    move-result-object p2

    iput-object p2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->csatState:Lcom/helpshift/conversation/states/ConversationCSATState;

    .line 938
    iput-object v3, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->csatFeedback:Ljava/lang/String;

    const-string p2, "increment_message_count"

    .line 940
    invoke-virtual {v0, p2, v1}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p2

    iput-boolean p2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->shouldIncrementMessageCount:Z

    const-string p2, "ended_delegate_sent"

    .line 942
    invoke-virtual {v0, p2, v1}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p2

    iput-boolean p2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isConversationEndedDelegateSent:Z

    const-string p2, "is_autofilled_preissue"

    .line 944
    invoke-virtual {v0, p2, v1}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p2

    iput-boolean p2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isAutoFilledPreIssue:Z
    :try_end_44
    .catch Lorg/json/JSONException; {:try_start_3 .. :try_end_44} :catch_45

    goto :goto_4d

    :catch_45
    move-exception p1

    const-string p2, "Helpshift_ConverDB"

    const-string v0, "Error in parseAndSetMetaData"

    .line 947
    invoke-static {p2, v0, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_4d
    return-void
.end method

.method private parseAttachmentInfoFromMeta(Lorg/json/JSONObject;)Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;
    .registers 3
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 1379
    new-instance v0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;-><init>(Lcom/helpshift/common/conversation/ConversationDB;Lorg/json/JSONObject;)V

    return-object v0
.end method

.method private parseBotActionTypeFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4

    const-string v0, "bot_action_type"

    const-string v1, ""

    .line 1223
    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseBotEndedReasonFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4

    const-string v0, "bot_ended_reason"

    const-string v1, ""

    .line 1228
    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseBotInfoFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "{}"

    const-string v1, "chatbot_info"

    .line 1319
    invoke-virtual {p1, v1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseDateTimeFromMeta(Lorg/json/JSONObject;)J
    .registers 5
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "dt"

    const-wide/16 v1, 0x0

    .line 1324
    invoke-virtual {p1, v0, v1, v2}, Lorg/json/JSONObject;->optLong(Ljava/lang/String;J)J

    move-result-wide v0

    return-wide v0
.end method

.method private parseFAQListFromMeta(Lorg/json/JSONObject;)Ljava/util/List;
    .registers 9
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lorg/json/JSONObject;",
            ")",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM$FAQ;",
            ">;"
        }
    .end annotation

    .line 1240
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    :try_start_5
    const-string v1, "faqs"

    .line 1242
    invoke-virtual {p1, v1}, Lorg/json/JSONObject;->getJSONArray(Ljava/lang/String;)Lorg/json/JSONArray;

    move-result-object p1

    const/4 v1, 0x0

    .line 1243
    :goto_c
    invoke-virtual {p1}, Lorg/json/JSONArray;->length()I

    move-result v2

    if-ge v1, v2, :cond_33

    .line 1244
    invoke-virtual {p1, v1}, Lorg/json/JSONArray;->getJSONObject(I)Lorg/json/JSONObject;

    move-result-object v2

    .line 1245
    new-instance v3, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM$FAQ;

    const-string v4, "faq_title"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v4

    const-string v5, "faq_publish_id"

    .line 1246
    invoke-virtual {v2, v5}, Lorg/json/JSONObject;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v5

    const-string v6, "faq_language"

    .line 1247
    invoke-virtual {v2, v6}, Lorg/json/JSONObject;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-direct {v3, v4, v5, v2}, Lcom/helpshift/conversation/activeconversation/message/FAQListMessageDM$FAQ;-><init>(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V

    .line 1245
    invoke-interface {v0, v3}, Ljava/util/List;->add(Ljava/lang/Object;)Z
    :try_end_30
    .catch Lorg/json/JSONException; {:try_start_5 .. :try_end_30} :catch_34

    add-int/lit8 v1, v1, 0x1

    goto :goto_c

    :cond_33
    return-object v0

    :catch_34
    return-object v0
.end method

.method private parseHasNextBotFromMeta(Lorg/json/JSONObject;)Ljava/lang/Boolean;
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "has_next_bot"

    const/4 v1, 0x0

    .line 1332
    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p1

    invoke-static {p1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object p1

    return-object p1
.end method

.method private parseImageAttachmentInfoFromMeta(Lorg/json/JSONObject;)Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;
    .registers 3
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 1383
    new-instance v0, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;

    invoke-direct {v0, p0, p1}, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;-><init>(Lcom/helpshift/common/conversation/ConversationDB;Lorg/json/JSONObject;)V

    return-object v0
.end method

.method private parseInputKeyboardFromMeta(Lorg/json/JSONObject;)I
    .registers 4

    const-string v0, "input_keyboard"

    const/4 v1, 0x1

    .line 1297
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getIntFromJson(Lorg/json/JSONObject;Ljava/lang/String;I)I

    move-result p1

    return p1
.end method

.method private parseInputLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4

    const-string v0, "input_label"

    const-string v1, ""

    .line 1305
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseInputOptionTypeFromMeta(Lorg/json/JSONObject;I)Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;
    .registers 5

    const-string v0, "option_type"

    const-string v1, ""

    .line 1215
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    invoke-static {p1, p2}, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;->getType(Ljava/lang/String;I)Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Type;

    move-result-object p1

    return-object p1
.end method

.method private parseInputOptionsFromMeta(Lorg/json/JSONObject;)Ljava/util/List;
    .registers 8
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lorg/json/JSONObject;",
            ")",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;",
            ">;"
        }
    .end annotation

    .line 1257
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    :try_start_5
    const-string v1, "input_options"

    .line 1259
    invoke-virtual {p1, v1}, Lorg/json/JSONObject;->getJSONArray(Ljava/lang/String;)Lorg/json/JSONArray;

    move-result-object p1

    const/4 v1, 0x0

    .line 1260
    :goto_c
    invoke-virtual {p1}, Lorg/json/JSONArray;->length()I

    move-result v2

    if-ge v1, v2, :cond_2d

    .line 1261
    invoke-virtual {p1, v1}, Lorg/json/JSONArray;->getJSONObject(I)Lorg/json/JSONObject;

    move-result-object v2

    .line 1262
    new-instance v3, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;

    const-string v4, "option_title"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v4

    const-string v5, "option_data"

    .line 1263
    invoke-virtual {v2, v5}, Lorg/json/JSONObject;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-direct {v3, v4, v2}, Lcom/helpshift/conversation/activeconversation/message/input/OptionInput$Option;-><init>(Ljava/lang/String;Ljava/lang/String;)V

    .line 1262
    invoke-interface {v0, v3}, Ljava/util/List;->add(Ljava/lang/Object;)Z
    :try_end_2a
    .catch Lorg/json/JSONException; {:try_start_5 .. :try_end_2a} :catch_2e

    add-int/lit8 v1, v1, 0x1

    goto :goto_c

    :cond_2d
    return-object v0

    :catch_2e
    return-object v0
.end method

.method private parseInputPlaceholderFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4

    const-string v0, "input_placeholder"

    const-string v1, ""

    .line 1313
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseInputRequiredFromMeta(Lorg/json/JSONObject;)Z
    .registers 4

    const-string v0, "input_required"

    const/4 v1, 0x0

    .line 1309
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getBooleanFromJson(Lorg/json/JSONObject;Ljava/lang/String;Z)Z

    move-result p1

    return p1
.end method

.method private parseInputSkipLabelFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4

    const-string v0, "input_skip_label"

    const-string v1, ""

    .line 1301
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseIsAnsweredFromMeta(Lorg/json/JSONObject;)Z
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "is_answered"

    const/4 v1, 0x0

    .line 1375
    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p1

    return p1
.end method

.method private parseIsMessageEmptyFromMeta(Lorg/json/JSONObject;)Z
    .registers 4

    const-string v0, "is_message_empty"

    const/4 v1, 0x0

    .line 1219
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getBooleanFromJson(Lorg/json/JSONObject;Ljava/lang/String;Z)Z

    move-result p1

    return p1
.end method

.method private parseIsResponseSkippedFromMeta(Lorg/json/JSONObject;)Z
    .registers 4

    const-string v0, "is_response_skipped"

    const/4 v1, 0x0

    .line 1293
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getBooleanFromJson(Lorg/json/JSONObject;Ljava/lang/String;Z)Z

    move-result p1

    return p1
.end method

.method private parseIsSuggestionsReadEventSent(Lorg/json/JSONObject;)Z
    .registers 4

    const-string v0, "is_suggestion_read_event_sent"

    const/4 v1, 0x0

    .line 1236
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getBooleanFromJson(Lorg/json/JSONObject;Ljava/lang/String;Z)Z

    move-result p1

    return p1
.end method

.method private parseReferredMessageIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "referredMessageId"

    const/4 v1, 0x0

    .line 1371
    invoke-virtual {p1, v0, v1}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseReferredMessageTypeFromMeta(Lorg/json/JSONObject;)Lcom/helpshift/conversation/activeconversation/message/MessageType;
    .registers 4

    const-string v0, "referred_message_type"

    const-string v1, ""

    .line 1285
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    invoke-static {p1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->fromValue(Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/message/MessageType;

    move-result-object p1

    return-object p1
.end method

.method private parseSelectedOptionDataFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4

    const-string v0, "selected_option_data"

    const-string v1, "{}"

    .line 1289
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseSuggestionReadFAQPublishId(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 4

    const-string v0, "suggestion_read_faq_publish_id"

    const-string v1, ""

    .line 1232
    invoke-direct {p0, p1, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->getStringFromJson(Lorg/json/JSONObject;Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private parseTimeZoneIdFromMeta(Lorg/json/JSONObject;)Ljava/lang/String;
    .registers 3
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "timezone_id"

    .line 1328
    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method private declared-synchronized readConversation(Ljava/lang/String;[Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/model/Conversation;
    .registers 13

    monitor-enter p0

    const/4 v0, 0x0

    .line 164
    :try_start_2
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2

    .line 165
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "issues"

    const/4 v4, 0x0

    const/4 v7, 0x0

    const/4 v8, 0x0

    const/4 v9, 0x0

    move-object v5, p1

    move-object v6, p2

    invoke-virtual/range {v2 .. v9}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p1
    :try_end_19
    .catch Ljava/lang/Exception; {:try_start_2 .. :try_end_19} :catch_2e
    .catchall {:try_start_2 .. :try_end_19} :catchall_2c

    .line 172
    :try_start_19
    invoke-interface {p1}, Landroid/database/Cursor;->moveToFirst()Z

    move-result p2

    if-eqz p2, :cond_24

    .line 173
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->cursorToReadableConversation(Landroid/database/Cursor;)Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object p2
    :try_end_23
    .catch Ljava/lang/Exception; {:try_start_19 .. :try_end_23} :catch_2a
    .catchall {:try_start_19 .. :try_end_23} :catchall_3c

    move-object v0, p2

    :cond_24
    if-eqz p1, :cond_3a

    .line 181
    :goto_26
    :try_start_26
    invoke-interface {p1}, Landroid/database/Cursor;->close()V
    :try_end_29
    .catchall {:try_start_26 .. :try_end_29} :catchall_44

    goto :goto_3a

    :catch_2a
    move-exception p2

    goto :goto_30

    :catchall_2c
    move-exception p2

    goto :goto_3e

    :catch_2e
    move-exception p2

    move-object p1, v0

    :goto_30
    :try_start_30
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in read conversations with localId"

    .line 177
    invoke-static {v1, v2, p2}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_37
    .catchall {:try_start_30 .. :try_end_37} :catchall_3c

    if-eqz p1, :cond_3a

    goto :goto_26

    .line 184
    :cond_3a
    :goto_3a
    monitor-exit p0

    return-object v0

    :catchall_3c
    move-exception p2

    move-object v0, p1

    :goto_3e
    if-eqz v0, :cond_46

    .line 181
    :try_start_40
    invoke-interface {v0}, Landroid/database/Cursor;->close()V

    goto :goto_46

    :catchall_44
    move-exception p1

    goto :goto_47

    .line 183
    :cond_46
    :goto_46
    throw p2
    :try_end_47
    .catchall {:try_start_40 .. :try_end_47} :catchall_44

    .line 160
    :goto_47
    monitor-exit p0

    throw p1
.end method

.method private readMessages(Ljava/lang/String;[Ljava/lang/String;)Ljava/util/List;
    .registers 14
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/lang/String;",
            "[",
            "Ljava/lang/String;",
            ")",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
            ">;"
        }
    .end annotation

    .line 644
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    const/4 v1, 0x0

    .line 647
    :try_start_6
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v2}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v3

    .line 648
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "messages"

    const/4 v5, 0x0

    const/4 v8, 0x0

    const/4 v9, 0x0

    const/4 v10, 0x0

    move-object v6, p1

    move-object v7, p2

    invoke-virtual/range {v3 .. v10}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p1
    :try_end_1d
    .catch Ljava/lang/Exception; {:try_start_6 .. :try_end_1d} :catch_40
    .catchall {:try_start_6 .. :try_end_1d} :catchall_3e

    .line 656
    :try_start_1d
    invoke-interface {p1}, Landroid/database/Cursor;->moveToFirst()Z

    move-result p2

    if-eqz p2, :cond_32

    .line 658
    :cond_23
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->cursorToMessageDM(Landroid/database/Cursor;)Lcom/helpshift/conversation/activeconversation/message/MessageDM;

    move-result-object p2

    if-eqz p2, :cond_2c

    .line 662
    invoke-interface {v0, p2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 664
    :cond_2c
    invoke-interface {p1}, Landroid/database/Cursor;->moveToNext()Z

    move-result p2
    :try_end_30
    .catch Ljava/lang/Exception; {:try_start_1d .. :try_end_30} :catch_3b
    .catchall {:try_start_1d .. :try_end_30} :catchall_38

    if-nez p2, :cond_23

    :cond_32
    if-eqz p1, :cond_4d

    .line 672
    invoke-interface {p1}, Landroid/database/Cursor;->close()V

    goto :goto_4d

    :catchall_38
    move-exception p2

    move-object v1, p1

    goto :goto_4e

    :catch_3b
    move-exception p2

    move-object v1, p1

    goto :goto_41

    :catchall_3e
    move-exception p2

    goto :goto_4e

    :catch_40
    move-exception p2

    :goto_41
    :try_start_41
    const-string p1, "Helpshift_ConverDB"

    const-string v2, "Error in read messages"

    .line 668
    invoke-static {p1, v2, p2}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_48
    .catchall {:try_start_41 .. :try_end_48} :catchall_3e

    if-eqz v1, :cond_4d

    .line 672
    invoke-interface {v1}, Landroid/database/Cursor;->close()V

    :cond_4d
    :goto_4d
    return-object v0

    :goto_4e
    if-eqz v1, :cond_53

    invoke-interface {v1}, Landroid/database/Cursor;->close()V

    .line 674
    :cond_53
    throw p2
.end method

.method private readableConversationToContentValues(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Landroid/content/ContentValues;
    .registers 6

    .line 804
    new-instance v0, Landroid/content/ContentValues;

    invoke-direct {v0}, Landroid/content/ContentValues;-><init>()V

    .line 805
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "user_local_id"

    iget-wide v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->userLocalId:J

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 806
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "server_id"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->serverId:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 807
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "pre_conv_server_id"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->preConversationServerId:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 808
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "publish_id"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->publishId:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 809
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "uuid"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->localUUID:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 810
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "title"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->title:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 811
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "message_cursor"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->messageCursor:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 812
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "show_agent_name"

    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->showAgentName:Z

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 813
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "start_new_conversation_action"

    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isStartNewConversationClicked:Z

    .line 814
    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    .line 813
    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 815
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "created_at"

    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/model/Conversation;->getCreatedAt()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 816
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "updated_at"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->updatedAt:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 817
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "epoch_time_created_at"

    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/model/Conversation;->getEpochCreatedAtTime()J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 818
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "last_user_activity_time"

    iget-wide v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->lastUserActivityTime:J

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 819
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "issue_type"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->issueType:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 820
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "full_privacy_enabled"

    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->wasFullPrivacyEnabledAtCreation:Z

    .line 821
    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    .line 820
    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 822
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "state"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->state:Lcom/helpshift/conversation/dto/IssueState;

    if-nez v2, :cond_e2

    const/4 v2, -0x1

    goto :goto_e8

    :cond_e2
    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->state:Lcom/helpshift/conversation/dto/IssueState;

    invoke-virtual {v2}, Lcom/helpshift/conversation/dto/IssueState;->getValue()I

    move-result v2

    :goto_e8
    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 823
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "is_redacted"

    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/model/Conversation;->isRedacted:Z

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 825
    :try_start_ff
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->getConversationMeta(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Ljava/lang/String;

    move-result-object p1

    .line 826
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "meta"

    invoke-virtual {v0, v1, p1}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V
    :try_end_10d
    .catch Lorg/json/JSONException; {:try_start_ff .. :try_end_10d} :catch_10e

    goto :goto_116

    :catch_10e
    move-exception p1

    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in generating meta string for conversation"

    .line 829
    invoke-static {v1, v2, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_116
    return-object v0
.end method

.method private readableMessageToContentValues(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Landroid/content/ContentValues;
    .registers 6

    .line 908
    new-instance v0, Landroid/content/ContentValues;

    invoke-direct {v0}, Landroid/content/ContentValues;-><init>()V

    .line 909
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "server_id"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->serverId:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 910
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "conversation_id"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->conversationLocalId:Ljava/lang/Long;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 911
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "body"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->body:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 912
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "author_name"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->authorName:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 913
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "created_at"

    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->getCreatedAt()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 914
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "epoch_time_created_at"

    invoke-virtual {p1}, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->getEpochCreatedAtTime()J

    move-result-wide v2

    invoke-static {v2, v3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 915
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "type"

    iget-object v2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->messageType:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v2}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->getValue()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V

    .line 916
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "md_state"

    iget v2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->deliveryState:I

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 917
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "is_redacted"

    iget-boolean v2, p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->isRedacted:Z

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Integer;)V

    .line 919
    :try_start_85
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "meta"

    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->getMessageMeta(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v0, v1, p1}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/String;)V
    :try_end_93
    .catch Lorg/json/JSONException; {:try_start_85 .. :try_end_93} :catch_94

    goto :goto_9c

    :catch_94
    move-exception p1

    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in generating meta string for message"

    .line 922
    invoke-static {v1, v2, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    :goto_9c
    return-object v0
.end method


# virtual methods
.method public declared-synchronized deleteConversationInboxData(J)V
    .registers 7

    monitor-enter p0

    .line 1784
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "delete from "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "conversation_inbox"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " where "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "user_local_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0
    :try_end_2d
    .catchall {:try_start_1 .. :try_end_2d} :catchall_4b

    .line 1787
    :try_start_2d
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v1

    const/4 v2, 0x1

    .line 1788
    new-array v2, v2, [Ljava/lang/String;

    const/4 v3, 0x0

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v2, v3

    invoke-virtual {v1, v0, v2}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;[Ljava/lang/Object;)V
    :try_end_40
    .catch Ljava/lang/Exception; {:try_start_2d .. :try_end_40} :catch_41
    .catchall {:try_start_2d .. :try_end_40} :catchall_4b

    goto :goto_49

    :catch_41
    move-exception p1

    :try_start_42
    const-string p2, "Helpshift_ConverDB"

    const-string v0, "Error in delete conversationInboxData with UserLocalId"

    .line 1791
    invoke-static {p2, v0, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_49
    .catchall {:try_start_42 .. :try_end_49} :catchall_4b

    .line 1793
    :goto_49
    monitor-exit p0

    return-void

    :catchall_4b
    move-exception p1

    .line 1783
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized deleteConversationWithLocalId(J)V
    .registers 8

    monitor-enter p0

    .line 227
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 228
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object v3

    aput-object v3, v1, v2

    .line 229
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "conversation_id"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " = ?"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2
    :try_end_3b
    .catchall {:try_start_1 .. :try_end_3b} :catchall_c5

    const/4 v3, 0x0

    .line 233
    :try_start_3c
    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v4}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v4
    :try_end_42
    .catch Ljava/lang/Exception; {:try_start_3c .. :try_end_42} :catch_82
    .catchall {:try_start_3c .. :try_end_42} :catchall_7f

    .line 234
    :try_start_42
    invoke-virtual {v4}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 235
    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "issues"

    invoke-virtual {v4, v3, v0, v1}, Landroid/database/sqlite/SQLiteDatabase;->delete(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)I

    .line 236
    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v0, "messages"

    invoke-virtual {v4, v0, v2, v1}, Landroid/database/sqlite/SQLiteDatabase;->delete(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)I

    .line 237
    invoke-virtual {v4}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_5c
    .catch Ljava/lang/Exception; {:try_start_42 .. :try_end_5c} :catch_7c
    .catchall {:try_start_42 .. :try_end_5c} :catchall_7a

    if-eqz v4, :cond_a5

    .line 245
    :try_start_5e
    invoke-virtual {v4}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_61
    .catch Ljava/lang/Exception; {:try_start_5e .. :try_end_61} :catch_62
    .catchall {:try_start_5e .. :try_end_61} :catchall_c5

    goto :goto_a5

    :catch_62
    move-exception v0

    :try_start_63
    const-string v1, "Helpshift_ConverDB"

    .line 249
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Exception in ending transaction deleteConversationWithLocalId : "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    :goto_76
    invoke-static {v1, p1, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_79
    .catchall {:try_start_63 .. :try_end_79} :catchall_c5

    goto :goto_a5

    :catchall_7a
    move-exception v0

    goto :goto_a7

    :catch_7c
    move-exception v0

    move-object v3, v4

    goto :goto_83

    :catchall_7f
    move-exception v0

    move-object v4, v3

    goto :goto_a7

    :catch_82
    move-exception v0

    :goto_83
    :try_start_83
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in delete conversation with localId"

    .line 240
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_8a
    .catchall {:try_start_83 .. :try_end_8a} :catchall_7f

    if-eqz v3, :cond_a5

    .line 245
    :try_start_8c
    invoke-virtual {v3}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_8f
    .catch Ljava/lang/Exception; {:try_start_8c .. :try_end_8f} :catch_90
    .catchall {:try_start_8c .. :try_end_8f} :catchall_c5

    goto :goto_a5

    :catch_90
    move-exception v0

    :try_start_91
    const-string v1, "Helpshift_ConverDB"

    .line 249
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Exception in ending transaction deleteConversationWithLocalId : "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1
    :try_end_a4
    .catchall {:try_start_91 .. :try_end_a4} :catchall_c5

    goto :goto_76

    .line 252
    :cond_a5
    :goto_a5
    monitor-exit p0

    return-void

    :goto_a7
    if-eqz v4, :cond_c4

    .line 245
    :try_start_a9
    invoke-virtual {v4}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_ac
    .catch Ljava/lang/Exception; {:try_start_a9 .. :try_end_ac} :catch_ad
    .catchall {:try_start_a9 .. :try_end_ac} :catchall_c5

    goto :goto_c4

    :catch_ad
    move-exception v1

    :try_start_ae
    const-string v2, "Helpshift_ConverDB"

    .line 249
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "Exception in ending transaction deleteConversationWithLocalId : "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {v2, p1, v1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 251
    :cond_c4
    :goto_c4
    throw v0
    :try_end_c5
    .catchall {:try_start_ae .. :try_end_c5} :catchall_c5

    :catchall_c5
    move-exception p1

    .line 226
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized deleteConversations(J)V
    .registers 10

    monitor-enter p0

    .line 1796
    :try_start_1
    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v0, "issues"

    .line 1797
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "messages"

    .line 1798
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, "."

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "_id"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    .line 1799
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, "."

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v0, "user_local_id"

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 1800
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, "."

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "conversation_id"

    invoke-virtual {v3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 1802
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v4, "select "

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, " from  "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "issues"

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "  where "

    invoke-virtual {v3, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, " = ?"

    invoke-virtual {v3, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 1804
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "delete from "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "messages"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " where "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " IN  ( "

    invoke-virtual {v2, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, " )"

    invoke-virtual {v2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 1806
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "delete from "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "issues"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, " where "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "user_local_id"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, " = ?"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1
    :try_end_e6
    .catchall {:try_start_1 .. :try_end_e6} :catchall_12e

    const/4 v2, 0x0

    .line 1810
    :try_start_e7
    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v3}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v3
    :try_end_ed
    .catch Ljava/lang/Exception; {:try_start_e7 .. :try_end_ed} :catch_119
    .catchall {:try_start_e7 .. :try_end_ed} :catchall_116

    .line 1811
    :try_start_ed
    invoke-virtual {v3}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    const/4 v2, 0x1

    .line 1812
    new-array v4, v2, [Ljava/lang/String;

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object v5

    const/4 v6, 0x0

    aput-object v5, v4, v6

    invoke-virtual {v3, v0, v4}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;[Ljava/lang/Object;)V

    .line 1813
    new-array v0, v2, [Ljava/lang/String;

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v0, v6

    invoke-virtual {v3, v1, v0}, Landroid/database/sqlite/SQLiteDatabase;->execSQL(Ljava/lang/String;[Ljava/lang/Object;)V

    .line 1814
    invoke-virtual {v3}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_10b
    .catch Ljava/lang/Exception; {:try_start_ed .. :try_end_10b} :catch_113
    .catchall {:try_start_ed .. :try_end_10b} :catchall_111

    if-eqz v3, :cond_126

    .line 1821
    :try_start_10d
    invoke-virtual {v3}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_110
    .catchall {:try_start_10d .. :try_end_110} :catchall_12e

    goto :goto_126

    :catchall_111
    move-exception p1

    goto :goto_128

    :catch_113
    move-exception p1

    move-object v2, v3

    goto :goto_11a

    :catchall_116
    move-exception p1

    move-object v3, v2

    goto :goto_128

    :catch_119
    move-exception p1

    :goto_11a
    :try_start_11a
    const-string p2, "Helpshift_ConverDB"

    const-string v0, "Error in delete conversations with UserLocalId"

    .line 1817
    invoke-static {p2, v0, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_121
    .catchall {:try_start_11a .. :try_end_121} :catchall_116

    if-eqz v2, :cond_126

    .line 1821
    :try_start_123
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_126
    .catchall {:try_start_123 .. :try_end_126} :catchall_12e

    .line 1824
    :cond_126
    :goto_126
    monitor-exit p0

    return-void

    :goto_128
    if-eqz v3, :cond_12d

    .line 1821
    :try_start_12a
    invoke-virtual {v3}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V

    .line 1823
    :cond_12d
    throw p1
    :try_end_12e
    .catchall {:try_start_12a .. :try_end_12e} :catchall_12e

    :catchall_12e
    move-exception p1

    .line 1795
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized deleteMessagesForConversation(J)Z
    .registers 9

    monitor-enter p0

    .line 725
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "conversation_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, "= ? "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 726
    new-array v2, v1, [Ljava/lang/String;

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4
    :try_end_23
    .catchall {:try_start_1 .. :try_end_23} :catchall_4e

    .line 729
    :try_start_23
    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v3}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v3

    .line 730
    iget-object v5, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v5}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "messages"

    invoke-virtual {v3, v5, v0, v2}, Landroid/database/sqlite/SQLiteDatabase;->delete(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)I
    :try_end_33
    .catch Ljava/lang/Exception; {:try_start_23 .. :try_end_33} :catch_35
    .catchall {:try_start_23 .. :try_end_33} :catchall_4e

    .line 731
    monitor-exit p0

    return v1

    :catch_35
    move-exception v0

    :try_start_36
    const-string v1, "Helpshift_ConverDB"

    .line 734
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v3, "Error deleting messages for : "

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2, p1, p2}, Ljava/lang/StringBuilder;->append(J)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {v1, p1, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_4c
    .catchall {:try_start_36 .. :try_end_4c} :catchall_4e

    .line 735
    monitor-exit p0

    return v4

    :catchall_4e
    move-exception p1

    .line 724
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized dropAndCreateDatabase()V
    .registers 3

    monitor-enter p0

    .line 1698
    :try_start_1
    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/platform/db/ConversationDBHelper;->dropAndCreateDatabase(Landroid/database/sqlite/SQLiteDatabase;)V
    :try_end_c
    .catchall {:try_start_1 .. :try_end_c} :catchall_e

    .line 1699
    monitor-exit p0

    return-void

    :catchall_e
    move-exception v0

    .line 1697
    monitor-exit p0

    throw v0
.end method

.method public declared-synchronized getAdminFAQSuggestion(Ljava/lang/String;Ljava/lang/String;)Lcom/helpshift/support/Faq;
    .registers 13

    monitor-enter p0

    .line 1702
    :try_start_1
    invoke-static {p1}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x0

    if-nez v0, :cond_55

    invoke-static {p2}, Lcom/helpshift/common/StringUtils;->isEmpty(Ljava/lang/String;)Z

    move-result v0
    :try_end_c
    .catchall {:try_start_1 .. :try_end_c} :catchall_57

    if-eqz v0, :cond_f

    goto :goto_55

    .line 1709
    :cond_f
    :try_start_f
    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v0}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2

    const-string v3, "faq_suggestions"

    const/4 v4, 0x0

    const-string v5, "publish_id = ? AND language = ?"

    const/4 v0, 0x2

    .line 1710
    new-array v6, v0, [Ljava/lang/String;

    const/4 v0, 0x0

    aput-object p1, v6, v0

    const/4 p1, 0x1

    aput-object p2, v6, p1

    const/4 v7, 0x0

    const/4 v8, 0x0

    const/4 v9, 0x0

    invoke-virtual/range {v2 .. v9}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p1
    :try_end_2a
    .catch Ljava/lang/Exception; {:try_start_f .. :try_end_2a} :catch_3f
    .catchall {:try_start_f .. :try_end_2a} :catchall_3d

    .line 1716
    :try_start_2a
    invoke-interface {p1}, Landroid/database/Cursor;->moveToFirst()Z

    move-result p2

    if-eqz p2, :cond_35

    .line 1717
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->cursorToFaq(Landroid/database/Cursor;)Lcom/helpshift/support/Faq;

    move-result-object p2
    :try_end_34
    .catch Ljava/lang/Exception; {:try_start_2a .. :try_end_34} :catch_3b
    .catchall {:try_start_2a .. :try_end_34} :catchall_4d

    move-object v1, p2

    :cond_35
    if-eqz p1, :cond_4b

    .line 1725
    :goto_37
    :try_start_37
    invoke-interface {p1}, Landroid/database/Cursor;->close()V
    :try_end_3a
    .catchall {:try_start_37 .. :try_end_3a} :catchall_57

    goto :goto_4b

    :catch_3b
    move-exception p2

    goto :goto_41

    :catchall_3d
    move-exception p2

    goto :goto_4f

    :catch_3f
    move-exception p2

    move-object p1, v1

    :goto_41
    :try_start_41
    const-string v0, "Helpshift_ConverDB"

    const-string v2, "Error in getAdminFAQSuggestion"

    .line 1721
    invoke-static {v0, v2, p2}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_48
    .catchall {:try_start_41 .. :try_end_48} :catchall_4d

    if-eqz p1, :cond_4b

    goto :goto_37

    .line 1728
    :cond_4b
    :goto_4b
    monitor-exit p0

    return-object v1

    :catchall_4d
    move-exception p2

    move-object v1, p1

    :goto_4f
    if-eqz v1, :cond_54

    .line 1725
    :try_start_51
    invoke-interface {v1}, Landroid/database/Cursor;->close()V

    .line 1727
    :cond_54
    throw p2
    :try_end_55
    .catchall {:try_start_51 .. :try_end_55} :catchall_57

    .line 1703
    :cond_55
    :goto_55
    monitor-exit p0

    return-object v1

    :catchall_57
    move-exception p1

    .line 1701
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized getMessagesCountForConversations(Ljava/util/List;[Ljava/lang/String;)Ljava/util/Map;
    .registers 16
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List<",
            "Ljava/lang/Long;",
            ">;[",
            "Ljava/lang/String;",
            ")",
            "Ljava/util/Map<",
            "Ljava/lang/Long;",
            "Ljava/lang/Integer;",
            ">;"
        }
    .end annotation

    monitor-enter p0

    .line 551
    :try_start_1
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    .line 552
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_a
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    const/4 v3, 0x0

    if-eqz v2, :cond_1f

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/Long;

    .line 554
    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-interface {v0, v2, v3}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;
    :try_end_1e
    .catchall {:try_start_1 .. :try_end_1e} :catchall_1c1

    goto :goto_a

    :cond_1f
    const/16 v1, 0x384

    const/4 v2, 0x0

    .line 560
    :try_start_22
    new-instance v4, Ljava/util/ArrayList;

    invoke-direct {v4, p1}, Ljava/util/ArrayList;-><init>(Ljava/util/Collection;)V

    invoke-static {v1, v4}, Lcom/helpshift/util/DatabaseUtils;->createBatches(ILjava/util/List;)Ljava/util/List;

    move-result-object p1

    .line 562
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v1
    :try_end_31
    .catch Ljava/lang/Exception; {:try_start_22 .. :try_end_31} :catch_168
    .catchall {:try_start_22 .. :try_end_31} :catchall_165

    .line 563
    :try_start_31
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 564
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p1

    :goto_38
    invoke-interface {p1}, Ljava/util/Iterator;->hasNext()Z

    move-result v4

    if-eqz v4, :cond_137

    invoke-interface {p1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v4

    check-cast v4, Ljava/util/List;

    .line 565
    invoke-interface {v4}, Ljava/util/List;->size()I

    move-result v5

    invoke-static {v5}, Lcom/helpshift/util/DatabaseUtils;->makePlaceholders(I)Ljava/lang/String;

    move-result-object v5

    .line 566
    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    .line 568
    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v8, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v8}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v8, "conversation_id"

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v8, " IN ("

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v5, ")"

    invoke-virtual {v7, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    .line 569
    invoke-virtual {v6, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 571
    new-instance v5, Ljava/util/ArrayList;

    invoke-direct {v5}, Ljava/util/ArrayList;-><init>()V

    .line 573
    invoke-interface {v4}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v4

    :goto_7d
    invoke-interface {v4}, Ljava/util/Iterator;->hasNext()Z

    move-result v7

    if-eqz v7, :cond_91

    invoke-interface {v4}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v7

    check-cast v7, Ljava/lang/Long;

    .line 574
    invoke-static {v7}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v7

    invoke-interface {v5, v7}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_7d

    :cond_91
    if-eqz p2, :cond_c7

    .line 578
    array-length v4, p2

    invoke-static {v4}, Lcom/helpshift/util/DatabaseUtils;->makePlaceholders(I)Ljava/lang/String;

    move-result-object v4

    .line 579
    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v8, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v8}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v8, "type"

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v8, " IN ("

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, ")"

    invoke-virtual {v7, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    const-string v7, " AND "

    .line 581
    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 582
    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 584
    invoke-static {p2}, Ljava/util/Arrays;->asList([Ljava/lang/Object;)Ljava/util/List;

    move-result-object v4

    invoke-interface {v5, v4}, Ljava/util/List;->addAll(Ljava/util/Collection;)Z

    .line 588
    :cond_c7
    invoke-interface {v5}, Ljava/util/List;->size()I

    move-result v4

    new-array v8, v4, [Ljava/lang/String;

    .line 589
    invoke-interface {v5, v8}, Ljava/util/List;->toArray([Ljava/lang/Object;)[Ljava/lang/Object;

    .line 591
    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "messages"

    const/4 v4, 0x2

    new-array v7, v4, [Ljava/lang/String;

    const-string v4, "COUNT(*) AS COUNT"

    aput-object v4, v7, v3

    const/4 v4, 0x1

    iget-object v9, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v9}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v9, "conversation_id"

    aput-object v9, v7, v4

    .line 594
    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v10, "conversation_id"

    const/4 v11, 0x0

    const/4 v12, 0x0

    move-object v4, v1

    move-object v6, v7

    move-object v7, v9

    move-object v9, v10

    move-object v10, v11

    move-object v11, v12

    .line 591
    invoke-virtual/range {v4 .. v11}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object v4
    :try_end_ff
    .catch Ljava/lang/Exception; {:try_start_31 .. :try_end_ff} :catch_161
    .catchall {:try_start_31 .. :try_end_ff} :catchall_15f

    .line 600
    :try_start_ff
    invoke-interface {v4}, Landroid/database/Cursor;->moveToFirst()Z

    move-result v2

    if-eqz v2, :cond_12f

    .line 602
    :cond_105
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "conversation_id"

    invoke-interface {v4, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v4, v2}, Landroid/database/Cursor;->getLong(I)J

    move-result-wide v5

    const-string v2, "COUNT"

    .line 603
    invoke-interface {v4, v2}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v2

    invoke-interface {v4, v2}, Landroid/database/Cursor;->getInt(I)I

    move-result v2

    .line 604
    invoke-static {v5, v6}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v5

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {v0, v5, v2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    .line 605
    invoke-interface {v4}, Landroid/database/Cursor;->moveToNext()Z

    move-result v2
    :try_end_12d
    .catch Ljava/lang/Exception; {:try_start_ff .. :try_end_12d} :catch_135
    .catchall {:try_start_ff .. :try_end_12d} :catchall_132

    if-nez v2, :cond_105

    :cond_12f
    move-object v2, v4

    goto/16 :goto_38

    :catchall_132
    move-exception p1

    goto/16 :goto_19a

    :catch_135
    move-exception p1

    goto :goto_163

    .line 608
    :cond_137
    :try_start_137
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_13a
    .catch Ljava/lang/Exception; {:try_start_137 .. :try_end_13a} :catch_161
    .catchall {:try_start_137 .. :try_end_13a} :catchall_15f

    if-eqz v1, :cond_15c

    .line 615
    :try_start_13c
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p1

    if-eqz p1, :cond_15c

    .line 616
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_145
    .catch Ljava/lang/Exception; {:try_start_13c .. :try_end_145} :catch_148
    .catchall {:try_start_13c .. :try_end_145} :catchall_146

    goto :goto_15c

    :catchall_146
    move-exception p1

    goto :goto_156

    :catch_148
    move-exception p1

    :try_start_149
    const-string p2, "Helpshift_ConverDB"

    const-string v1, "Error in get messages count inside finally block, "

    .line 620
    invoke-static {p2, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_150
    .catchall {:try_start_149 .. :try_end_150} :catchall_146

    if-eqz v2, :cond_196

    .line 624
    :goto_152
    :try_start_152
    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    goto :goto_196

    :goto_156
    if-eqz v2, :cond_15b

    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    .line 626
    :cond_15b
    throw p1
    :try_end_15c
    .catchall {:try_start_152 .. :try_end_15c} :catchall_1c1

    :cond_15c
    :goto_15c
    if-eqz v2, :cond_196

    goto :goto_152

    :catchall_15f
    move-exception p1

    goto :goto_19b

    :catch_161
    move-exception p1

    move-object v4, v2

    :goto_163
    move-object v2, v1

    goto :goto_16a

    :catchall_165
    move-exception p1

    move-object v1, v2

    goto :goto_19b

    :catch_168
    move-exception p1

    move-object v4, v2

    :goto_16a
    :try_start_16a
    const-string p2, "Helpshift_ConverDB"

    const-string v1, "Error in get messages count"

    .line 611
    invoke-static {p2, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_171
    .catchall {:try_start_16a .. :try_end_171} :catchall_198

    if-eqz v2, :cond_193

    .line 615
    :try_start_173
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p1

    if-eqz p1, :cond_193

    .line 616
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_17c
    .catch Ljava/lang/Exception; {:try_start_173 .. :try_end_17c} :catch_17f
    .catchall {:try_start_173 .. :try_end_17c} :catchall_17d

    goto :goto_193

    :catchall_17d
    move-exception p1

    goto :goto_18d

    :catch_17f
    move-exception p1

    :try_start_180
    const-string p2, "Helpshift_ConverDB"

    const-string v1, "Error in get messages count inside finally block, "

    .line 620
    invoke-static {p2, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_187
    .catchall {:try_start_180 .. :try_end_187} :catchall_17d

    if-eqz v4, :cond_196

    .line 624
    :goto_189
    :try_start_189
    invoke-interface {v4}, Landroid/database/Cursor;->close()V

    goto :goto_196

    :goto_18d
    if-eqz v4, :cond_192

    invoke-interface {v4}, Landroid/database/Cursor;->close()V

    .line 626
    :cond_192
    throw p1
    :try_end_193
    .catchall {:try_start_189 .. :try_end_193} :catchall_1c1

    :cond_193
    :goto_193
    if-eqz v4, :cond_196

    goto :goto_189

    .line 628
    :cond_196
    :goto_196
    monitor-exit p0

    return-object v0

    :catchall_198
    move-exception p1

    move-object v1, v2

    :goto_19a
    move-object v2, v4

    :goto_19b
    if-eqz v1, :cond_1bd

    .line 615
    :try_start_19d
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p2

    if-eqz p2, :cond_1bd

    .line 616
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_1a6
    .catch Ljava/lang/Exception; {:try_start_19d .. :try_end_1a6} :catch_1a9
    .catchall {:try_start_19d .. :try_end_1a6} :catchall_1a7

    goto :goto_1bd

    :catchall_1a7
    move-exception p1

    goto :goto_1b7

    :catch_1a9
    move-exception p2

    :try_start_1aa
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in get messages count inside finally block, "

    .line 620
    invoke-static {v0, v1, p2}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_1b1
    .catchall {:try_start_1aa .. :try_end_1b1} :catchall_1a7

    if-eqz v2, :cond_1c0

    .line 624
    :goto_1b3
    :try_start_1b3
    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    goto :goto_1c0

    :goto_1b7
    if-eqz v2, :cond_1bc

    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    .line 626
    :cond_1bc
    throw p1

    :cond_1bd
    :goto_1bd
    if-eqz v2, :cond_1c0

    goto :goto_1b3

    .line 627
    :cond_1c0
    :goto_1c0
    throw p1
    :try_end_1c1
    .catchall {:try_start_1b3 .. :try_end_1c1} :catchall_1c1

    :catchall_1c1
    move-exception p1

    .line 550
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized getOldestConversationEpochCreatedAtTime(J)Ljava/lang/Long;
    .registers 15

    monitor-enter p0

    .line 1867
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "user_local_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    const/4 v0, 0x1

    .line 1868
    new-array v6, v0, [Ljava/lang/String;

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    const/4 p2, 0x0

    aput-object p1, v6, p2
    :try_end_23
    .catchall {:try_start_1 .. :try_end_23} :catchall_94

    const/4 p1, 0x0

    .line 1870
    :try_start_24
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2

    .line 1871
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "issues"

    new-array v4, v0, [Ljava/lang/String;

    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v0, "epoch_time_created_at"

    aput-object v0, v4, p2

    const/4 v7, 0x0

    const/4 v8, 0x0

    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v0, "epoch_time_created_at"

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v0, " ASC"

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v9

    const-string v10, "1"

    invoke-virtual/range {v2 .. v10}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p2
    :try_end_5c
    .catch Ljava/lang/Exception; {:try_start_24 .. :try_end_5c} :catch_7c
    .catchall {:try_start_24 .. :try_end_5c} :catchall_7a

    .line 1879
    :try_start_5c
    invoke-interface {p2}, Landroid/database/Cursor;->moveToFirst()Z

    move-result v0

    if-eqz v0, :cond_72

    .line 1880
    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v0, "epoch_time_created_at"

    const-class v1, Ljava/lang/Long;

    invoke-static {p2, v0, v1}, Lcom/helpshift/util/DatabaseUtils;->parseColumnSafe(Landroid/database/Cursor;Ljava/lang/String;Ljava/lang/Class;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Ljava/lang/Long;
    :try_end_71
    .catch Ljava/lang/Exception; {:try_start_5c .. :try_end_71} :catch_78
    .catchall {:try_start_5c .. :try_end_71} :catchall_8a

    move-object p1, v0

    :cond_72
    if-eqz p2, :cond_88

    .line 1888
    :goto_74
    :try_start_74
    invoke-interface {p2}, Landroid/database/Cursor;->close()V
    :try_end_77
    .catchall {:try_start_74 .. :try_end_77} :catchall_94

    goto :goto_88

    :catch_78
    move-exception v0

    goto :goto_7e

    :catchall_7a
    move-exception p2

    goto :goto_8e

    :catch_7c
    move-exception v0

    move-object p2, p1

    :goto_7e
    :try_start_7e
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in getting latest conversation created_at time"

    .line 1884
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_85
    .catchall {:try_start_7e .. :try_end_85} :catchall_8a

    if-eqz p2, :cond_88

    goto :goto_74

    .line 1891
    :cond_88
    :goto_88
    monitor-exit p0

    return-object p1

    :catchall_8a
    move-exception p1

    move-object v11, p2

    move-object p2, p1

    move-object p1, v11

    :goto_8e
    if-eqz p1, :cond_93

    .line 1888
    :try_start_90
    invoke-interface {p1}, Landroid/database/Cursor;->close()V

    .line 1890
    :cond_93
    throw p2
    :try_end_94
    .catchall {:try_start_90 .. :try_end_94} :catchall_94

    :catchall_94
    move-exception p1

    .line 1864
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized getOldestMessageCursor(J)Ljava/lang/String;
    .registers 12

    monitor-enter p0

    :try_start_1
    const-string v0, "message_create_at"

    .line 1828
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "issues"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, "."

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "user_local_id"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    .line 1829
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "issues"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, "."

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "_id"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    .line 1830
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "messages"

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, "."

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "conversation_id"

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    .line 1831
    new-instance v4, Ljava/lang/StringBuilder;

    invoke-direct {v4}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v5, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v5}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "messages"

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v5, "."

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v5, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v5}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "created_at"

    invoke-virtual {v4, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v4}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v4

    .line 1832
    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v6, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "messages"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v6, "."

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v6, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "epoch_time_created_at"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    .line 1833
    new-instance v6, Ljava/lang/StringBuilder;

    invoke-direct {v6}, Ljava/lang/StringBuilder;-><init>()V

    const-string v7, "SELECT "

    invoke-virtual {v6, v7}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, " AS "

    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, " FROM "

    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "issues"

    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, " INNER JOIN "

    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "messages"

    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, " ON "

    invoke-virtual {v6, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, " = "

    invoke-virtual {v6, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v2, " WHERE "

    invoke-virtual {v6, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ? ORDER BY "

    invoke-virtual {v6, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, "  ASC LIMIT 1"

    invoke-virtual {v6, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v6}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    const/4 v2, 0x1

    .line 1843
    new-array v2, v2, [Ljava/lang/String;

    const/4 v3, 0x0

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v2, v3
    :try_end_113
    .catchall {:try_start_1 .. :try_end_113} :catchall_14f

    const/4 p1, 0x0

    .line 1845
    :try_start_114
    iget-object p2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {p2}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object p2

    .line 1846
    invoke-virtual {p2, v1, v2}, Landroid/database/sqlite/SQLiteDatabase;->rawQuery(Ljava/lang/String;[Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p2
    :try_end_11e
    .catch Ljava/lang/Exception; {:try_start_114 .. :try_end_11e} :catch_13a
    .catchall {:try_start_114 .. :try_end_11e} :catchall_135

    .line 1848
    :try_start_11e
    invoke-interface {p2}, Landroid/database/Cursor;->moveToFirst()Z

    move-result v1

    if-eqz v1, :cond_12d

    .line 1849
    invoke-interface {p2, v0}, Landroid/database/Cursor;->getColumnIndex(Ljava/lang/String;)I

    move-result v0

    invoke-interface {p2, v0}, Landroid/database/Cursor;->getString(I)Ljava/lang/String;

    move-result-object v0
    :try_end_12c
    .catch Ljava/lang/Exception; {:try_start_11e .. :try_end_12c} :catch_133
    .catchall {:try_start_11e .. :try_end_12c} :catchall_148

    move-object p1, v0

    :cond_12d
    if-eqz p2, :cond_146

    .line 1857
    :goto_12f
    :try_start_12f
    invoke-interface {p2}, Landroid/database/Cursor;->close()V
    :try_end_132
    .catchall {:try_start_12f .. :try_end_132} :catchall_14f

    goto :goto_146

    :catch_133
    move-exception v0

    goto :goto_13c

    :catchall_135
    move-exception p2

    move-object v8, p2

    move-object p2, p1

    move-object p1, v8

    goto :goto_149

    :catch_13a
    move-exception v0

    move-object p2, p1

    :goto_13c
    :try_start_13c
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in read messages"

    .line 1853
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_143
    .catchall {:try_start_13c .. :try_end_143} :catchall_148

    if-eqz p2, :cond_146

    goto :goto_12f

    .line 1861
    :cond_146
    :goto_146
    monitor-exit p0

    return-object p1

    :catchall_148
    move-exception p1

    :goto_149
    if-eqz p2, :cond_14e

    .line 1857
    :try_start_14b
    invoke-interface {p2}, Landroid/database/Cursor;->close()V

    .line 1859
    :cond_14e
    throw p1
    :try_end_14f
    .catchall {:try_start_14b .. :try_end_14f} :catchall_14f

    :catchall_14f
    move-exception p1

    .line 1826
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized insertConversation(Lcom/helpshift/conversation/activeconversation/model/Conversation;)J
    .registers 7

    monitor-enter p0

    .line 267
    :try_start_1
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->readableConversationToContentValues(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Landroid/content/ContentValues;

    move-result-object p1
    :try_end_5
    .catchall {:try_start_1 .. :try_end_5} :catchall_25

    const-wide/16 v0, -0x1

    .line 270
    :try_start_7
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v2}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2

    .line 271
    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "issues"

    const/4 v4, 0x0

    invoke-virtual {v2, v3, v4, p1}, Landroid/database/sqlite/SQLiteDatabase;->insert(Ljava/lang/String;Ljava/lang/String;Landroid/content/ContentValues;)J

    move-result-wide v2
    :try_end_19
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_19} :catch_1b
    .catchall {:try_start_7 .. :try_end_19} :catchall_25

    move-wide v0, v2

    goto :goto_23

    :catch_1b
    move-exception p1

    :try_start_1c
    const-string v2, "Helpshift_ConverDB"

    const-string v3, "Error in insert conversation"

    .line 274
    invoke-static {v2, v3, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_23
    .catchall {:try_start_1c .. :try_end_23} :catchall_25

    .line 276
    :goto_23
    monitor-exit p0

    return-wide v0

    :catchall_25
    move-exception p1

    .line 266
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized insertConversations(Ljava/util/List;)Ljava/util/List;
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
            ">;)",
            "Ljava/util/List<",
            "Ljava/lang/Long;",
            ">;"
        }
    .end annotation

    monitor-enter p0

    .line 280
    :try_start_1
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v0
    :try_end_5
    .catchall {:try_start_1 .. :try_end_5} :catchall_97

    const/4 v1, 0x0

    if-nez v0, :cond_a

    .line 281
    monitor-exit p0

    return-object v1

    .line 284
    :cond_a
    :try_start_a
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 285
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p1

    :goto_13
    invoke-interface {p1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_27

    invoke-interface {p1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Lcom/helpshift/conversation/activeconversation/model/Conversation;

    .line 286
    invoke-direct {p0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->readableConversationToContentValues(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Landroid/content/ContentValues;

    move-result-object v2

    .line 287
    invoke-interface {v0, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_13

    .line 290
    :cond_27
    new-instance p1, Ljava/util/ArrayList;

    invoke-direct {p1}, Ljava/util/ArrayList;-><init>()V
    :try_end_2c
    .catchall {:try_start_a .. :try_end_2c} :catchall_97

    .line 292
    :try_start_2c
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v2}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2
    :try_end_32
    .catch Ljava/lang/Exception; {:try_start_2c .. :try_end_32} :catch_72
    .catchall {:try_start_2c .. :try_end_32} :catchall_6f

    .line 293
    :try_start_32
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 294
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_39
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_58

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Landroid/content/ContentValues;

    .line 295
    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "issues"

    invoke-virtual {v2, v4, v1, v3}, Landroid/database/sqlite/SQLiteDatabase;->insert(Ljava/lang/String;Ljava/lang/String;Landroid/content/ContentValues;)J

    move-result-wide v3

    invoke-static {v3, v4}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v3

    .line 296
    invoke-interface {p1, v3}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_39

    .line 298
    :cond_58
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_5b
    .catch Ljava/lang/Exception; {:try_start_32 .. :try_end_5b} :catch_6c
    .catchall {:try_start_32 .. :try_end_5b} :catchall_6a

    if-eqz v2, :cond_86

    .line 306
    :try_start_5d
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_60
    .catch Ljava/lang/Exception; {:try_start_5d .. :try_end_60} :catch_61
    .catchall {:try_start_5d .. :try_end_60} :catchall_97

    goto :goto_86

    :catch_61
    move-exception v0

    :try_start_62
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in insert conversations inside finally block"

    .line 309
    :goto_66
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_69
    .catchall {:try_start_62 .. :try_end_69} :catchall_97

    goto :goto_86

    :catchall_6a
    move-exception p1

    goto :goto_88

    :catch_6c
    move-exception v0

    move-object v1, v2

    goto :goto_73

    :catchall_6f
    move-exception p1

    move-object v2, v1

    goto :goto_88

    :catch_72
    move-exception v0

    :goto_73
    :try_start_73
    const-string v2, "Helpshift_ConverDB"

    const-string v3, "Error in insert conversations"

    .line 301
    invoke-static {v2, v3, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_7a
    .catchall {:try_start_73 .. :try_end_7a} :catchall_6f

    if-eqz v1, :cond_86

    .line 306
    :try_start_7c
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_7f
    .catch Ljava/lang/Exception; {:try_start_7c .. :try_end_7f} :catch_80
    .catchall {:try_start_7c .. :try_end_7f} :catchall_97

    goto :goto_86

    :catch_80
    move-exception v0

    :try_start_81
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in insert conversations inside finally block"
    :try_end_85
    .catchall {:try_start_81 .. :try_end_85} :catchall_97

    goto :goto_66

    .line 313
    :cond_86
    :goto_86
    monitor-exit p0

    return-object p1

    :goto_88
    if-eqz v2, :cond_96

    .line 306
    :try_start_8a
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_8d
    .catch Ljava/lang/Exception; {:try_start_8a .. :try_end_8d} :catch_8e
    .catchall {:try_start_8a .. :try_end_8d} :catchall_97

    goto :goto_96

    :catch_8e
    move-exception v0

    :try_start_8f
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in insert conversations inside finally block"

    .line 309
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 312
    :cond_96
    :goto_96
    throw p1
    :try_end_97
    .catchall {:try_start_8f .. :try_end_97} :catchall_97

    :catchall_97
    move-exception p1

    .line 279
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized insertMessage(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)J
    .registers 7

    monitor-enter p0

    .line 436
    :try_start_1
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->readableMessageToContentValues(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Landroid/content/ContentValues;

    move-result-object p1
    :try_end_5
    .catchall {:try_start_1 .. :try_end_5} :catchall_25

    const-wide/16 v0, -0x1

    .line 439
    :try_start_7
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v2}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2

    .line 440
    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "messages"

    const/4 v4, 0x0

    invoke-virtual {v2, v3, v4, p1}, Landroid/database/sqlite/SQLiteDatabase;->insert(Ljava/lang/String;Ljava/lang/String;Landroid/content/ContentValues;)J

    move-result-wide v2
    :try_end_19
    .catch Ljava/lang/Exception; {:try_start_7 .. :try_end_19} :catch_1b
    .catchall {:try_start_7 .. :try_end_19} :catchall_25

    move-wide v0, v2

    goto :goto_23

    :catch_1b
    move-exception p1

    :try_start_1c
    const-string v2, "Helpshift_ConverDB"

    const-string v3, "Error in insert message"

    .line 443
    invoke-static {v2, v3, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_23
    .catchall {:try_start_1c .. :try_end_23} :catchall_25

    .line 445
    :goto_23
    monitor-exit p0

    return-wide v0

    :catchall_25
    move-exception p1

    .line 435
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized insertMessages(Ljava/util/List;)Ljava/util/List;
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
            ">;)",
            "Ljava/util/List<",
            "Ljava/lang/Long;",
            ">;"
        }
    .end annotation

    monitor-enter p0

    .line 449
    :try_start_1
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v0
    :try_end_5
    .catchall {:try_start_1 .. :try_end_5} :catchall_97

    const/4 v1, 0x0

    if-nez v0, :cond_a

    .line 450
    monitor-exit p0

    return-object v1

    .line 453
    :cond_a
    :try_start_a
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 454
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p1

    :goto_13
    invoke-interface {p1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_27

    invoke-interface {p1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Lcom/helpshift/conversation/activeconversation/message/MessageDM;

    .line 455
    invoke-direct {p0, v2}, Lcom/helpshift/common/conversation/ConversationDB;->readableMessageToContentValues(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Landroid/content/ContentValues;

    move-result-object v2

    .line 456
    invoke-interface {v0, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_13

    .line 460
    :cond_27
    new-instance p1, Ljava/util/ArrayList;

    invoke-direct {p1}, Ljava/util/ArrayList;-><init>()V
    :try_end_2c
    .catchall {:try_start_a .. :try_end_2c} :catchall_97

    .line 462
    :try_start_2c
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v2}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2
    :try_end_32
    .catch Ljava/lang/Exception; {:try_start_2c .. :try_end_32} :catch_72
    .catchall {:try_start_2c .. :try_end_32} :catchall_6f

    .line 463
    :try_start_32
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 464
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_39
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_58

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Landroid/content/ContentValues;

    .line 465
    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "messages"

    invoke-virtual {v2, v4, v1, v3}, Landroid/database/sqlite/SQLiteDatabase;->insert(Ljava/lang/String;Ljava/lang/String;Landroid/content/ContentValues;)J

    move-result-wide v3

    invoke-static {v3, v4}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v3

    .line 466
    invoke-interface {p1, v3}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_39

    .line 468
    :cond_58
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_5b
    .catch Ljava/lang/Exception; {:try_start_32 .. :try_end_5b} :catch_6c
    .catchall {:try_start_32 .. :try_end_5b} :catchall_6a

    if-eqz v2, :cond_86

    .line 476
    :try_start_5d
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_60
    .catch Ljava/lang/Exception; {:try_start_5d .. :try_end_60} :catch_61
    .catchall {:try_start_5d .. :try_end_60} :catchall_97

    goto :goto_86

    :catch_61
    move-exception v0

    :try_start_62
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in insert messages inside finally block"

    .line 479
    :goto_66
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_69
    .catchall {:try_start_62 .. :try_end_69} :catchall_97

    goto :goto_86

    :catchall_6a
    move-exception p1

    goto :goto_88

    :catch_6c
    move-exception v0

    move-object v1, v2

    goto :goto_73

    :catchall_6f
    move-exception p1

    move-object v2, v1

    goto :goto_88

    :catch_72
    move-exception v0

    :goto_73
    :try_start_73
    const-string v2, "Helpshift_ConverDB"

    const-string v3, "Error in insert messages"

    .line 471
    invoke-static {v2, v3, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_7a
    .catchall {:try_start_73 .. :try_end_7a} :catchall_6f

    if-eqz v1, :cond_86

    .line 476
    :try_start_7c
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_7f
    .catch Ljava/lang/Exception; {:try_start_7c .. :try_end_7f} :catch_80
    .catchall {:try_start_7c .. :try_end_7f} :catchall_97

    goto :goto_86

    :catch_80
    move-exception v0

    :try_start_81
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in insert messages inside finally block"
    :try_end_85
    .catchall {:try_start_81 .. :try_end_85} :catchall_97

    goto :goto_66

    .line 483
    :cond_86
    :goto_86
    monitor-exit p0

    return-object p1

    :goto_88
    if-eqz v2, :cond_96

    .line 476
    :try_start_8a
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_8d
    .catch Ljava/lang/Exception; {:try_start_8a .. :try_end_8d} :catch_8e
    .catchall {:try_start_8a .. :try_end_8d} :catchall_97

    goto :goto_96

    :catch_8e
    move-exception v0

    :try_start_8f
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in insert messages inside finally block"

    .line 479
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 482
    :cond_96
    :goto_96
    throw p1
    :try_end_97
    .catchall {:try_start_8f .. :try_end_97} :catchall_97

    :catchall_97
    move-exception p1

    .line 448
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized insertOrUpdateAdminFAQSuggestion(Lcom/helpshift/support/Faq;)V
    .registers 7

    monitor-enter p0

    .line 1732
    :try_start_1
    invoke-static {p1}, Lcom/helpshift/common/conversation/ConversationDB;->faqToContentValues(Lcom/helpshift/support/Faq;)Landroid/content/ContentValues;

    move-result-object v0

    const-string v1, "publish_id = ? AND language = ?"

    const/4 v2, 0x2

    .line 1736
    new-array v2, v2, [Ljava/lang/String;

    const/4 v3, 0x0

    iget-object v4, p1, Lcom/helpshift/support/Faq;->publish_id:Ljava/lang/String;

    aput-object v4, v2, v3

    const/4 v3, 0x1

    iget-object p1, p1, Lcom/helpshift/support/Faq;->language:Ljava/lang/String;

    aput-object p1, v2, v3
    :try_end_14
    .catchall {:try_start_1 .. :try_end_14} :catchall_39

    .line 1738
    :try_start_14
    iget-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {p1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object p1

    const-string v3, "faq_suggestions"

    .line 1739
    invoke-direct {p0, p1, v3, v1, v2}, Lcom/helpshift/common/conversation/ConversationDB;->exists(Landroid/database/sqlite/SQLiteDatabase;Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)Z

    move-result v3

    if-nez v3, :cond_29

    const-string v1, "faq_suggestions"

    const/4 v2, 0x0

    .line 1741
    invoke-virtual {p1, v1, v2, v0}, Landroid/database/sqlite/SQLiteDatabase;->insert(Ljava/lang/String;Ljava/lang/String;Landroid/content/ContentValues;)J

    goto :goto_37

    :cond_29
    const-string v3, "faq_suggestions"

    .line 1744
    invoke-virtual {p1, v3, v0, v1, v2}, Landroid/database/sqlite/SQLiteDatabase;->update(Ljava/lang/String;Landroid/content/ContentValues;Ljava/lang/String;[Ljava/lang/String;)I
    :try_end_2e
    .catch Ljava/lang/Exception; {:try_start_14 .. :try_end_2e} :catch_2f
    .catchall {:try_start_14 .. :try_end_2e} :catchall_39

    goto :goto_37

    :catch_2f
    move-exception p1

    :try_start_30
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in insertOrUpdateAdminFAQSuggestion"

    .line 1748
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_37
    .catchall {:try_start_30 .. :try_end_37} :catchall_39

    .line 1750
    :goto_37
    monitor-exit p0

    return-void

    :catchall_39
    move-exception p1

    .line 1731
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readConversationInboxRecord(J)Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;
    .registers 14

    monitor-enter p0

    .line 409
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "user_local_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    const/4 v0, 0x1

    .line 410
    new-array v6, v0, [Ljava/lang/String;

    const/4 v0, 0x0

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v6, v0
    :try_end_23
    .catchall {:try_start_1 .. :try_end_23} :catchall_66

    const/4 p1, 0x0

    .line 412
    :try_start_24
    iget-object p2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {p2}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v2

    .line 413
    iget-object p2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {p2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "conversation_inbox"

    const/4 v4, 0x0

    const/4 v7, 0x0

    const/4 v8, 0x0

    const/4 v9, 0x0

    invoke-virtual/range {v2 .. v9}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p2
    :try_end_39
    .catch Ljava/lang/Exception; {:try_start_24 .. :try_end_39} :catch_4e
    .catchall {:try_start_24 .. :try_end_39} :catchall_4c

    .line 420
    :try_start_39
    invoke-interface {p2}, Landroid/database/Cursor;->moveToFirst()Z

    move-result v0

    if-eqz v0, :cond_44

    .line 421
    invoke-direct {p0, p2}, Lcom/helpshift/common/conversation/ConversationDB;->cursorToConversationInboxRecord(Landroid/database/Cursor;)Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;

    move-result-object v0
    :try_end_43
    .catch Ljava/lang/Exception; {:try_start_39 .. :try_end_43} :catch_4a
    .catchall {:try_start_39 .. :try_end_43} :catchall_5c

    move-object p1, v0

    :cond_44
    if-eqz p2, :cond_5a

    .line 429
    :goto_46
    :try_start_46
    invoke-interface {p2}, Landroid/database/Cursor;->close()V
    :try_end_49
    .catchall {:try_start_46 .. :try_end_49} :catchall_66

    goto :goto_5a

    :catch_4a
    move-exception v0

    goto :goto_50

    :catchall_4c
    move-exception p2

    goto :goto_60

    :catch_4e
    move-exception v0

    move-object p2, p1

    :goto_50
    :try_start_50
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in read conversation inbox record"

    .line 425
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_57
    .catchall {:try_start_50 .. :try_end_57} :catchall_5c

    if-eqz p2, :cond_5a

    goto :goto_46

    .line 432
    :cond_5a
    :goto_5a
    monitor-exit p0

    return-object p1

    :catchall_5c
    move-exception p1

    move-object v10, p2

    move-object p2, p1

    move-object p1, v10

    :goto_60
    if-eqz p1, :cond_65

    .line 429
    :try_start_62
    invoke-interface {p1}, Landroid/database/Cursor;->close()V

    .line 431
    :cond_65
    throw p2
    :try_end_66
    .catchall {:try_start_62 .. :try_end_66} :catchall_66

    :catchall_66
    move-exception p1

    .line 406
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readConversationWithLocalId(Ljava/lang/Long;)Lcom/helpshift/conversation/activeconversation/model/Conversation;
    .registers 5

    monitor-enter p0

    .line 221
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 222
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    invoke-static {p1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v1, v2

    .line 223
    invoke-direct {p0, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->readConversation(Ljava/lang/String;[Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object p1
    :try_end_27
    .catchall {:try_start_1 .. :try_end_27} :catchall_29

    monitor-exit p0

    return-object p1

    :catchall_29
    move-exception p1

    .line 220
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readConversationWithServerId(Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/model/Conversation;
    .registers 5

    monitor-enter p0

    .line 255
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "server_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 256
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    invoke-static {p1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v1, v2

    .line 257
    invoke-direct {p0, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->readConversation(Ljava/lang/String;[Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object p1
    :try_end_27
    .catchall {:try_start_1 .. :try_end_27} :catchall_29

    monitor-exit p0

    return-object p1

    :catchall_29
    move-exception p1

    .line 254
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readConversationsWithLocalId(J)Ljava/util/List;
    .registers 15
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(J)",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
            ">;"
        }
    .end annotation

    monitor-enter p0

    .line 188
    :try_start_1
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    const/4 v1, 0x0

    .line 190
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v3, "user_local_id"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, " = ?"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    const/4 v2, 0x1

    .line 191
    new-array v8, v2, [Ljava/lang/String;

    const/4 v2, 0x0

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v8, v2
    :try_end_29
    .catchall {:try_start_1 .. :try_end_29} :catchall_74

    .line 193
    :try_start_29
    iget-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {p1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v4

    .line 194
    iget-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {p1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "issues"

    const/4 v6, 0x0

    const/4 v9, 0x0

    const/4 v10, 0x0

    const/4 v11, 0x0

    invoke-virtual/range {v4 .. v11}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object p1
    :try_end_3e
    .catch Ljava/lang/Exception; {:try_start_29 .. :try_end_3e} :catch_5f
    .catchall {:try_start_29 .. :try_end_3e} :catchall_5d

    .line 202
    :try_start_3e
    invoke-interface {p1}, Landroid/database/Cursor;->moveToFirst()Z

    move-result p2

    if-eqz p2, :cond_51

    .line 204
    :cond_44
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->cursorToReadableConversation(Landroid/database/Cursor;)Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object p2

    .line 205
    invoke-interface {v0, p2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 206
    invoke-interface {p1}, Landroid/database/Cursor;->moveToNext()Z

    move-result p2
    :try_end_4f
    .catch Ljava/lang/Exception; {:try_start_3e .. :try_end_4f} :catch_5a
    .catchall {:try_start_3e .. :try_end_4f} :catchall_57

    if-nez p2, :cond_44

    :cond_51
    if-eqz p1, :cond_6c

    .line 214
    :try_start_53
    invoke-interface {p1}, Landroid/database/Cursor;->close()V
    :try_end_56
    .catchall {:try_start_53 .. :try_end_56} :catchall_74

    goto :goto_6c

    :catchall_57
    move-exception p2

    move-object v1, p1

    goto :goto_6e

    :catch_5a
    move-exception p2

    move-object v1, p1

    goto :goto_60

    :catchall_5d
    move-exception p2

    goto :goto_6e

    :catch_5f
    move-exception p2

    :goto_60
    :try_start_60
    const-string p1, "Helpshift_ConverDB"

    const-string v2, "Error in read conversations with localId"

    .line 210
    invoke-static {p1, v2, p2}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_67
    .catchall {:try_start_60 .. :try_end_67} :catchall_5d

    if-eqz v1, :cond_6c

    .line 214
    :try_start_69
    invoke-interface {v1}, Landroid/database/Cursor;->close()V
    :try_end_6c
    .catchall {:try_start_69 .. :try_end_6c} :catchall_74

    .line 217
    :cond_6c
    :goto_6c
    monitor-exit p0

    return-object v0

    :goto_6e
    if-eqz v1, :cond_73

    .line 214
    :try_start_70
    invoke-interface {v1}, Landroid/database/Cursor;->close()V

    .line 216
    :cond_73
    throw p2
    :try_end_74
    .catchall {:try_start_70 .. :try_end_74} :catchall_74

    :catchall_74
    move-exception p1

    .line 187
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readMessageWithLocalId(Ljava/lang/Long;)Lcom/helpshift/conversation/activeconversation/message/MessageDM;
    .registers 5

    monitor-enter p0

    .line 1691
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 1692
    new-array v1, v1, [Ljava/lang/String;

    invoke-static {p1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    const/4 v2, 0x0

    aput-object p1, v1, v2

    .line 1693
    invoke-direct {p0, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->readMessages(Ljava/lang/String;[Ljava/lang/String;)Ljava/util/List;

    move-result-object p1

    .line 1694
    invoke-static {p1}, Lcom/helpshift/common/ListUtils;->isEmpty(Ljava/util/List;)Z

    move-result v0

    if-eqz v0, :cond_2f

    const/4 p1, 0x0

    goto :goto_35

    :cond_2f
    invoke-interface {p1, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;
    :try_end_35
    .catchall {:try_start_1 .. :try_end_35} :catchall_37

    :goto_35
    monitor-exit p0

    return-object p1

    :catchall_37
    move-exception p1

    .line 1690
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readMessageWithServerId(Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/message/MessageDM;
    .registers 5

    monitor-enter p0

    .line 1684
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "server_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 1685
    new-array v1, v1, [Ljava/lang/String;

    invoke-static {p1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    const/4 v2, 0x0

    aput-object p1, v1, v2

    .line 1686
    invoke-direct {p0, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->readMessages(Ljava/lang/String;[Ljava/lang/String;)Ljava/util/List;

    move-result-object p1

    .line 1687
    invoke-static {p1}, Lcom/helpshift/common/ListUtils;->isEmpty(Ljava/util/List;)Z

    move-result v0

    if-eqz v0, :cond_2f

    const/4 p1, 0x0

    goto :goto_35

    :cond_2f
    invoke-interface {p1, v2}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Lcom/helpshift/conversation/activeconversation/message/MessageDM;
    :try_end_35
    .catchall {:try_start_1 .. :try_end_35} :catchall_37

    :goto_35
    monitor-exit p0

    return-object p1

    :catchall_37
    move-exception p1

    .line 1683
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readMessages(J)Ljava/util/List;
    .registers 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(J)",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
            ">;"
        }
    .end annotation

    monitor-enter p0

    .line 632
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "conversation_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 633
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v1, v2

    .line 634
    invoke-direct {p0, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->readMessages(Ljava/lang/String;[Ljava/lang/String;)Ljava/util/List;

    move-result-object p1
    :try_end_27
    .catchall {:try_start_1 .. :try_end_27} :catchall_29

    monitor-exit p0

    return-object p1

    :catchall_29
    move-exception p1

    .line 631
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readMessages(JLcom/helpshift/conversation/activeconversation/message/MessageType;)Ljava/util/List;
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(J",
            "Lcom/helpshift/conversation/activeconversation/message/MessageType;",
            ")",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
            ">;"
        }
    .end annotation

    monitor-enter p0

    .line 638
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "conversation_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ? AND "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "type"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x2

    .line 639
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    invoke-static {p1, p2}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v1, v2

    const/4 p1, 0x1

    invoke-virtual {p3}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->getValue()Ljava/lang/String;

    move-result-object p2

    aput-object p2, v1, p1

    .line 640
    invoke-direct {p0, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->readMessages(Ljava/lang/String;[Ljava/lang/String;)Ljava/util/List;

    move-result-object p1
    :try_end_3d
    .catchall {:try_start_1 .. :try_end_3d} :catchall_3f

    monitor-exit p0

    return-object p1

    :catchall_3f
    move-exception p1

    .line 637
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readMessagesForConversations(Ljava/util/Collection;)Ljava/util/List;
    .registers 13
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Collection<",
            "Ljava/lang/Long;",
            ">;)",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
            ">;"
        }
    .end annotation

    monitor-enter p0

    .line 487
    :try_start_1
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V
    :try_end_6
    .catchall {:try_start_1 .. :try_end_6} :catchall_123

    const/16 v1, 0x384

    const/4 v2, 0x0

    .line 492
    :try_start_9
    new-instance v3, Ljava/util/ArrayList;

    invoke-direct {v3, p1}, Ljava/util/ArrayList;-><init>(Ljava/util/Collection;)V

    invoke-static {v1, v3}, Lcom/helpshift/util/DatabaseUtils;->createBatches(ILjava/util/List;)Ljava/util/List;

    move-result-object p1

    .line 494
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getReadableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v1
    :try_end_18
    .catch Ljava/lang/Exception; {:try_start_9 .. :try_end_18} :catch_ca
    .catchall {:try_start_9 .. :try_end_18} :catchall_c7

    .line 495
    :try_start_18
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 497
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object p1

    :goto_1f
    invoke-interface {p1}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    if-eqz v3, :cond_99

    invoke-interface {p1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Ljava/util/List;

    .line 498
    invoke-interface {v3}, Ljava/util/List;->size()I

    move-result v4

    invoke-static {v4}, Lcom/helpshift/util/DatabaseUtils;->makePlaceholders(I)Ljava/lang/String;

    move-result-object v4

    .line 499
    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v6, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v6}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v6, "conversation_id"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v6, " IN ("

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v4, ")"

    invoke-virtual {v5, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v6

    .line 500
    invoke-interface {v3}, Ljava/util/List;->size()I

    move-result v4

    new-array v7, v4, [Ljava/lang/String;

    const/4 v4, 0x0

    .line 501
    :goto_5a
    invoke-interface {v3}, Ljava/util/List;->size()I

    move-result v5

    if-ge v4, v5, :cond_6d

    .line 502
    invoke-interface {v3, v4}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v5

    invoke-static {v5}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v5

    aput-object v5, v7, v4

    add-int/lit8 v4, v4, 0x1

    goto :goto_5a

    .line 505
    :cond_6d
    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "messages"

    const/4 v5, 0x0

    const/4 v8, 0x0

    const/4 v9, 0x0

    const/4 v10, 0x0

    move-object v3, v1

    invoke-virtual/range {v3 .. v10}, Landroid/database/sqlite/SQLiteDatabase;->query(Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)Landroid/database/Cursor;

    move-result-object v3
    :try_end_7d
    .catch Ljava/lang/Exception; {:try_start_18 .. :try_end_7d} :catch_c3
    .catchall {:try_start_18 .. :try_end_7d} :catchall_c1

    .line 513
    :try_start_7d
    invoke-interface {v3}, Landroid/database/Cursor;->moveToFirst()Z

    move-result v2

    if-eqz v2, :cond_92

    .line 515
    :cond_83
    invoke-direct {p0, v3}, Lcom/helpshift/common/conversation/ConversationDB;->cursorToMessageDM(Landroid/database/Cursor;)Lcom/helpshift/conversation/activeconversation/message/MessageDM;

    move-result-object v2

    if-eqz v2, :cond_8c

    .line 521
    invoke-interface {v0, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 523
    :cond_8c
    invoke-interface {v3}, Landroid/database/Cursor;->moveToNext()Z

    move-result v2
    :try_end_90
    .catch Ljava/lang/Exception; {:try_start_7d .. :try_end_90} :catch_97
    .catchall {:try_start_7d .. :try_end_90} :catchall_94

    if-nez v2, :cond_83

    :cond_92
    move-object v2, v3

    goto :goto_1f

    :catchall_94
    move-exception p1

    goto/16 :goto_fc

    :catch_97
    move-exception p1

    goto :goto_c5

    .line 526
    :cond_99
    :try_start_99
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_9c
    .catch Ljava/lang/Exception; {:try_start_99 .. :try_end_9c} :catch_c3
    .catchall {:try_start_99 .. :try_end_9c} :catchall_c1

    if-eqz v1, :cond_be

    .line 533
    :try_start_9e
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p1

    if-eqz p1, :cond_be

    .line 534
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_a7
    .catch Ljava/lang/Exception; {:try_start_9e .. :try_end_a7} :catch_aa
    .catchall {:try_start_9e .. :try_end_a7} :catchall_a8

    goto :goto_be

    :catchall_a8
    move-exception p1

    goto :goto_b8

    :catch_aa
    move-exception p1

    :try_start_ab
    const-string v1, "Helpshift_ConverDB"

    const-string v3, "Error in read messages inside finally block, "

    .line 538
    invoke-static {v1, v3, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_b2
    .catchall {:try_start_ab .. :try_end_b2} :catchall_a8

    if-eqz v2, :cond_f8

    .line 542
    :goto_b4
    :try_start_b4
    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    goto :goto_f8

    :goto_b8
    if-eqz v2, :cond_bd

    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    .line 544
    :cond_bd
    throw p1
    :try_end_be
    .catchall {:try_start_b4 .. :try_end_be} :catchall_123

    :cond_be
    :goto_be
    if-eqz v2, :cond_f8

    goto :goto_b4

    :catchall_c1
    move-exception p1

    goto :goto_fd

    :catch_c3
    move-exception p1

    move-object v3, v2

    :goto_c5
    move-object v2, v1

    goto :goto_cc

    :catchall_c7
    move-exception p1

    move-object v1, v2

    goto :goto_fd

    :catch_ca
    move-exception p1

    move-object v3, v2

    :goto_cc
    :try_start_cc
    const-string v1, "Helpshift_ConverDB"

    const-string v4, "Error in read messages"

    .line 529
    invoke-static {v1, v4, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_d3
    .catchall {:try_start_cc .. :try_end_d3} :catchall_fa

    if-eqz v2, :cond_f5

    .line 533
    :try_start_d5
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result p1

    if-eqz p1, :cond_f5

    .line 534
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_de
    .catch Ljava/lang/Exception; {:try_start_d5 .. :try_end_de} :catch_e1
    .catchall {:try_start_d5 .. :try_end_de} :catchall_df

    goto :goto_f5

    :catchall_df
    move-exception p1

    goto :goto_ef

    :catch_e1
    move-exception p1

    :try_start_e2
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in read messages inside finally block, "

    .line 538
    invoke-static {v1, v2, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_e9
    .catchall {:try_start_e2 .. :try_end_e9} :catchall_df

    if-eqz v3, :cond_f8

    .line 542
    :goto_eb
    :try_start_eb
    invoke-interface {v3}, Landroid/database/Cursor;->close()V

    goto :goto_f8

    :goto_ef
    if-eqz v3, :cond_f4

    invoke-interface {v3}, Landroid/database/Cursor;->close()V

    .line 544
    :cond_f4
    throw p1
    :try_end_f5
    .catchall {:try_start_eb .. :try_end_f5} :catchall_123

    :cond_f5
    :goto_f5
    if-eqz v3, :cond_f8

    goto :goto_eb

    .line 546
    :cond_f8
    :goto_f8
    monitor-exit p0

    return-object v0

    :catchall_fa
    move-exception p1

    move-object v1, v2

    :goto_fc
    move-object v2, v3

    :goto_fd
    if-eqz v1, :cond_11f

    .line 533
    :try_start_ff
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->inTransaction()Z

    move-result v0

    if-eqz v0, :cond_11f

    .line 534
    invoke-virtual {v1}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_108
    .catch Ljava/lang/Exception; {:try_start_ff .. :try_end_108} :catch_10b
    .catchall {:try_start_ff .. :try_end_108} :catchall_109

    goto :goto_11f

    :catchall_109
    move-exception p1

    goto :goto_119

    :catch_10b
    move-exception v0

    :try_start_10c
    const-string v1, "Helpshift_ConverDB"

    const-string v3, "Error in read messages inside finally block, "

    .line 538
    invoke-static {v1, v3, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_113
    .catchall {:try_start_10c .. :try_end_113} :catchall_109

    if-eqz v2, :cond_122

    .line 542
    :goto_115
    :try_start_115
    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    goto :goto_122

    :goto_119
    if-eqz v2, :cond_11e

    invoke-interface {v2}, Landroid/database/Cursor;->close()V

    .line 544
    :cond_11e
    throw p1

    :cond_11f
    :goto_11f
    if-eqz v2, :cond_122

    goto :goto_115

    .line 545
    :cond_122
    :goto_122
    throw p1
    :try_end_123
    .catchall {:try_start_115 .. :try_end_123} :catchall_123

    :catchall_123
    move-exception p1

    .line 486
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized readPreConversationWithServerId(Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/model/Conversation;
    .registers 5

    monitor-enter p0

    .line 261
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "pre_conv_server_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 262
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    invoke-static {p1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    aput-object p1, v1, v2

    .line 263
    invoke-direct {p0, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->readConversation(Ljava/lang/String;[Ljava/lang/String;)Lcom/helpshift/conversation/activeconversation/model/Conversation;

    move-result-object p1
    :try_end_27
    .catchall {:try_start_1 .. :try_end_27} :catchall_29

    monitor-exit p0

    return-object p1

    :catchall_29
    move-exception p1

    .line 260
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized removeAdminFAQSuggestion(Ljava/lang/String;Ljava/lang/String;)V
    .registers 6

    monitor-enter p0

    .line 1768
    :try_start_1
    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_2c

    invoke-static {p2}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0
    :try_end_b
    .catchall {:try_start_1 .. :try_end_b} :catchall_2e

    if-nez v0, :cond_2c

    :try_start_d
    const-string v0, "publish_id = ? AND language = ?"

    const/4 v1, 0x2

    .line 1773
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    aput-object p1, v1, v2

    const/4 p1, 0x1

    aput-object p2, v1, p1

    .line 1774
    iget-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {p1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object p1

    const-string p2, "faq_suggestions"

    .line 1775
    invoke-virtual {p1, p2, v0, v1}, Landroid/database/sqlite/SQLiteDatabase;->delete(Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)I
    :try_end_23
    .catch Ljava/lang/Exception; {:try_start_d .. :try_end_23} :catch_24
    .catchall {:try_start_d .. :try_end_23} :catchall_2e

    goto :goto_2c

    :catch_24
    move-exception p1

    :try_start_25
    const-string p2, "Helpshift_ConverDB"

    const-string v0, "Error in removeAdminFAQSuggestion"

    .line 1778
    invoke-static {p2, v0, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_2c
    .catchall {:try_start_25 .. :try_end_2c} :catchall_2e

    .line 1781
    :cond_2c
    :goto_2c
    monitor-exit p0

    return-void

    :catchall_2e
    move-exception p1

    .line 1767
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized storeConversationInboxRecord(Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;)Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;
    .registers 7

    monitor-enter p0

    .line 384
    :try_start_1
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "user_local_id"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, " = ?"

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    const/4 v1, 0x1

    .line 385
    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    iget-wide v3, p1, Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;->userLocalId:J

    invoke-static {v3, v4}, Ljava/lang/String;->valueOf(J)Ljava/lang/String;

    move-result-object v3

    aput-object v3, v1, v2

    .line 386
    invoke-direct {p0, p1}, Lcom/helpshift/common/conversation/ConversationDB;->conversationInboxRecordToContentValues(Lcom/helpshift/conversation/dto/dao/ConversationInboxRecord;)Landroid/content/ContentValues;

    move-result-object v2
    :try_end_29
    .catchall {:try_start_1 .. :try_end_29} :catchall_5d

    .line 388
    :try_start_29
    iget-object v3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v3}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v3

    .line 389
    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "conversation_inbox"

    invoke-direct {p0, v3, v4, v0, v1}, Lcom/helpshift/common/conversation/ConversationDB;->exists(Landroid/database/sqlite/SQLiteDatabase;Ljava/lang/String;Ljava/lang/String;[Ljava/lang/String;)Z

    move-result v4

    if-eqz v4, :cond_47

    .line 391
    iget-object v4, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v4}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v4, "conversation_inbox"

    invoke-virtual {v3, v4, v2, v0, v1}, Landroid/database/sqlite/SQLiteDatabase;->update(Ljava/lang/String;Landroid/content/ContentValues;Ljava/lang/String;[Ljava/lang/String;)I

    goto :goto_5b

    .line 397
    :cond_47
    iget-object v0, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v0, "conversation_inbox"

    const/4 v1, 0x0

    invoke-virtual {v3, v0, v1, v2}, Landroid/database/sqlite/SQLiteDatabase;->insert(Ljava/lang/String;Ljava/lang/String;Landroid/content/ContentValues;)J
    :try_end_52
    .catch Ljava/lang/Exception; {:try_start_29 .. :try_end_52} :catch_53
    .catchall {:try_start_29 .. :try_end_52} :catchall_5d

    goto :goto_5b

    :catch_53
    move-exception v0

    :try_start_54
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in store conversation inbox record"

    .line 401
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_5b
    .catchall {:try_start_54 .. :try_end_5b} :catchall_5d

    .line 403
    :goto_5b
    monitor-exit p0

    return-object p1

    :catchall_5d
    move-exception p1

    .line 383
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized updateConversation(Lcom/helpshift/conversation/activeconversation/model/Conversation;)V
    .registers 3

    monitor-enter p0

    .line 317
    :try_start_1
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 318
    invoke-interface {v0, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 319
    invoke-virtual {p0, v0}, Lcom/helpshift/common/conversation/ConversationDB;->updateConversations(Ljava/util/List;)V
    :try_end_c
    .catchall {:try_start_1 .. :try_end_c} :catchall_e

    .line 320
    monitor-exit p0

    return-void

    :catchall_e
    move-exception p1

    .line 316
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized updateConversations(Ljava/util/List;)V
    .registers 10
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/model/Conversation;",
            ">;)V"
        }
    .end annotation

    monitor-enter p0

    .line 341
    :try_start_1
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v0
    :try_end_5
    .catchall {:try_start_1 .. :try_end_5} :catchall_ba

    if-nez v0, :cond_9

    .line 342
    monitor-exit p0

    return-void

    .line 344
    :cond_9
    :try_start_9
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 345
    new-instance v1, Ljava/util/ArrayList;

    invoke-direct {v1}, Ljava/util/ArrayList;-><init>()V

    .line 346
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v2

    :goto_17
    invoke-interface {v2}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    const/4 v4, 0x0

    if-eqz v3, :cond_3a

    invoke-interface {v2}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Lcom/helpshift/conversation/activeconversation/model/Conversation;

    .line 347
    invoke-direct {p0, v3}, Lcom/helpshift/common/conversation/ConversationDB;->readableConversationToContentValues(Lcom/helpshift/conversation/activeconversation/model/Conversation;)Landroid/content/ContentValues;

    move-result-object v5

    .line 348
    invoke-interface {v0, v5}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    const/4 v5, 0x1

    .line 349
    new-array v5, v5, [Ljava/lang/String;

    iget-object v3, v3, Lcom/helpshift/conversation/activeconversation/model/Conversation;->localId:Ljava/lang/Long;

    invoke-static {v3}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    aput-object v3, v5, v4

    .line 350
    invoke-interface {v1, v5}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_17

    :cond_3a
    const/4 v2, 0x0

    .line 353
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v5, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v5}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "_id"

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v5, " = ?"

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3
    :try_end_53
    .catchall {:try_start_9 .. :try_end_53} :catchall_ba

    .line 355
    :try_start_53
    iget-object v5, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v5}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v5
    :try_end_59
    .catch Ljava/lang/Exception; {:try_start_53 .. :try_end_59} :catch_95
    .catchall {:try_start_53 .. :try_end_59} :catchall_92

    .line 356
    :try_start_59
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 357
    :goto_5c
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v2

    if-ge v4, v2, :cond_7b

    .line 358
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "issues"

    .line 359
    invoke-interface {v0, v4}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v6

    check-cast v6, Landroid/content/ContentValues;

    .line 361
    invoke-interface {v1, v4}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v7

    check-cast v7, [Ljava/lang/String;

    .line 358
    invoke-virtual {v5, v2, v6, v3, v7}, Landroid/database/sqlite/SQLiteDatabase;->update(Ljava/lang/String;Landroid/content/ContentValues;Ljava/lang/String;[Ljava/lang/String;)I

    add-int/lit8 v4, v4, 0x1

    goto :goto_5c

    .line 363
    :cond_7b
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_7e
    .catch Ljava/lang/Exception; {:try_start_59 .. :try_end_7e} :catch_8f
    .catchall {:try_start_59 .. :try_end_7e} :catchall_8d

    if-eqz v5, :cond_a9

    .line 371
    :try_start_80
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_83
    .catch Ljava/lang/Exception; {:try_start_80 .. :try_end_83} :catch_84
    .catchall {:try_start_80 .. :try_end_83} :catchall_ba

    goto :goto_a9

    :catch_84
    move-exception p1

    :try_start_85
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in update conversations inside finally block"

    .line 374
    :goto_89
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_8c
    .catchall {:try_start_85 .. :try_end_8c} :catchall_ba

    goto :goto_a9

    :catchall_8d
    move-exception p1

    goto :goto_ab

    :catch_8f
    move-exception p1

    move-object v2, v5

    goto :goto_96

    :catchall_92
    move-exception p1

    move-object v5, v2

    goto :goto_ab

    :catch_95
    move-exception p1

    :goto_96
    :try_start_96
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in update conversations"

    .line 366
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_9d
    .catchall {:try_start_96 .. :try_end_9d} :catchall_92

    if-eqz v2, :cond_a9

    .line 371
    :try_start_9f
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_a2
    .catch Ljava/lang/Exception; {:try_start_9f .. :try_end_a2} :catch_a3
    .catchall {:try_start_9f .. :try_end_a2} :catchall_ba

    goto :goto_a9

    :catch_a3
    move-exception p1

    :try_start_a4
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in update conversations inside finally block"
    :try_end_a8
    .catchall {:try_start_a4 .. :try_end_a8} :catchall_ba

    goto :goto_89

    .line 378
    :cond_a9
    :goto_a9
    monitor-exit p0

    return-void

    :goto_ab
    if-eqz v5, :cond_b9

    .line 371
    :try_start_ad
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_b0
    .catch Ljava/lang/Exception; {:try_start_ad .. :try_end_b0} :catch_b1
    .catchall {:try_start_ad .. :try_end_b0} :catchall_ba

    goto :goto_b9

    :catch_b1
    move-exception v0

    :try_start_b2
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in update conversations inside finally block"

    .line 374
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 377
    :cond_b9
    :goto_b9
    throw p1
    :try_end_ba
    .catchall {:try_start_b2 .. :try_end_ba} :catchall_ba

    :catchall_ba
    move-exception p1

    .line 340
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized updateLastUserActivityTimeInConversation(Ljava/lang/Long;J)V
    .registers 6

    monitor-enter p0

    .line 323
    :try_start_1
    new-instance v0, Landroid/content/ContentValues;

    invoke-direct {v0}, Landroid/content/ContentValues;-><init>()V

    .line 324
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "last_user_activity_time"

    invoke-static {p2, p3}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object p2

    invoke-virtual {v0, v1, p2}, Landroid/content/ContentValues;->put(Ljava/lang/String;Ljava/lang/Long;)V

    .line 326
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    iget-object p3, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {p3}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string p3, "_id"

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string p3, " = ?"

    invoke-virtual {p2, p3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    const/4 p3, 0x1

    .line 327
    new-array p3, p3, [Ljava/lang/String;

    const/4 v1, 0x0

    invoke-static {p1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    aput-object p1, p3, v1
    :try_end_36
    .catchall {:try_start_1 .. :try_end_36} :catchall_51

    .line 329
    :try_start_36
    iget-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {p1}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object p1

    .line 330
    iget-object v1, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v1, "issues"

    invoke-virtual {p1, v1, v0, p2, p3}, Landroid/database/sqlite/SQLiteDatabase;->update(Ljava/lang/String;Landroid/content/ContentValues;Ljava/lang/String;[Ljava/lang/String;)I
    :try_end_46
    .catch Ljava/lang/Exception; {:try_start_36 .. :try_end_46} :catch_47
    .catchall {:try_start_36 .. :try_end_46} :catchall_51

    goto :goto_4f

    :catch_47
    move-exception p1

    :try_start_48
    const-string p2, "Helpshift_ConverDB"

    const-string p3, "Error in updateLastUserActivityTimeInConversation"

    .line 336
    invoke-static {p2, p3, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_4f
    .catchall {:try_start_48 .. :try_end_4f} :catchall_51

    .line 338
    :goto_4f
    monitor-exit p0

    return-void

    :catchall_51
    move-exception p1

    .line 322
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized updateMessage(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)V
    .registers 3

    monitor-enter p0

    .line 679
    :try_start_1
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 680
    invoke-interface {v0, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 681
    invoke-virtual {p0, v0}, Lcom/helpshift/common/conversation/ConversationDB;->updateMessages(Ljava/util/List;)V
    :try_end_c
    .catchall {:try_start_1 .. :try_end_c} :catchall_e

    .line 682
    monitor-exit p0

    return-void

    :catchall_e
    move-exception p1

    .line 678
    monitor-exit p0

    throw p1
.end method

.method public declared-synchronized updateMessages(Ljava/util/List;)V
    .registers 10
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List<",
            "Lcom/helpshift/conversation/activeconversation/message/MessageDM;",
            ">;)V"
        }
    .end annotation

    monitor-enter p0

    .line 685
    :try_start_1
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v0
    :try_end_5
    .catchall {:try_start_1 .. :try_end_5} :catchall_ba

    if-nez v0, :cond_9

    .line 686
    monitor-exit p0

    return-void

    .line 688
    :cond_9
    :try_start_9
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 689
    new-instance v1, Ljava/util/ArrayList;

    invoke-direct {v1}, Ljava/util/ArrayList;-><init>()V

    .line 690
    invoke-interface {p1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v2

    :goto_17
    invoke-interface {v2}, Ljava/util/Iterator;->hasNext()Z

    move-result v3

    const/4 v4, 0x0

    if-eqz v3, :cond_3a

    invoke-interface {v2}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Lcom/helpshift/conversation/activeconversation/message/MessageDM;

    .line 691
    invoke-direct {p0, v3}, Lcom/helpshift/common/conversation/ConversationDB;->readableMessageToContentValues(Lcom/helpshift/conversation/activeconversation/message/MessageDM;)Landroid/content/ContentValues;

    move-result-object v5

    .line 692
    invoke-interface {v0, v5}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    const/4 v5, 0x1

    .line 693
    new-array v5, v5, [Ljava/lang/String;

    iget-object v3, v3, Lcom/helpshift/conversation/activeconversation/message/MessageDM;->localId:Ljava/lang/Long;

    invoke-static {v3}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    aput-object v3, v5, v4

    .line 694
    invoke-interface {v1, v5}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_17

    :cond_3a
    const/4 v2, 0x0

    .line 697
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v5, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v5}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v5, "_id"

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v5, " = ?"

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3
    :try_end_53
    .catchall {:try_start_9 .. :try_end_53} :catchall_ba

    .line 699
    :try_start_53
    iget-object v5, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbHelper:Lcom/helpshift/platform/db/ConversationDBHelper;

    invoke-virtual {v5}, Lcom/helpshift/platform/db/ConversationDBHelper;->getWritableDatabase()Landroid/database/sqlite/SQLiteDatabase;

    move-result-object v5
    :try_end_59
    .catch Ljava/lang/Exception; {:try_start_53 .. :try_end_59} :catch_95
    .catchall {:try_start_53 .. :try_end_59} :catchall_92

    .line 700
    :try_start_59
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->beginTransaction()V

    .line 701
    :goto_5c
    invoke-interface {p1}, Ljava/util/List;->size()I

    move-result v2

    if-ge v4, v2, :cond_7b

    .line 702
    iget-object v2, p0, Lcom/helpshift/common/conversation/ConversationDB;->dbInfo:Lcom/helpshift/common/conversation/ConversationDBInfo;

    invoke-virtual {v2}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    const-string v2, "messages"

    .line 703
    invoke-interface {v0, v4}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v6

    check-cast v6, Landroid/content/ContentValues;

    .line 705
    invoke-interface {v1, v4}, Ljava/util/List;->get(I)Ljava/lang/Object;

    move-result-object v7

    check-cast v7, [Ljava/lang/String;

    .line 702
    invoke-virtual {v5, v2, v6, v3, v7}, Landroid/database/sqlite/SQLiteDatabase;->update(Ljava/lang/String;Landroid/content/ContentValues;Ljava/lang/String;[Ljava/lang/String;)I

    add-int/lit8 v4, v4, 0x1

    goto :goto_5c

    .line 707
    :cond_7b
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->setTransactionSuccessful()V
    :try_end_7e
    .catch Ljava/lang/Exception; {:try_start_59 .. :try_end_7e} :catch_8f
    .catchall {:try_start_59 .. :try_end_7e} :catchall_8d

    if-eqz v5, :cond_a9

    .line 715
    :try_start_80
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_83
    .catch Ljava/lang/Exception; {:try_start_80 .. :try_end_83} :catch_84
    .catchall {:try_start_80 .. :try_end_83} :catchall_ba

    goto :goto_a9

    :catch_84
    move-exception p1

    :try_start_85
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in update messages"

    .line 718
    :goto_89
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_8c
    .catchall {:try_start_85 .. :try_end_8c} :catchall_ba

    goto :goto_a9

    :catchall_8d
    move-exception p1

    goto :goto_ab

    :catch_8f
    move-exception p1

    move-object v2, v5

    goto :goto_96

    :catchall_92
    move-exception p1

    move-object v5, v2

    goto :goto_ab

    :catch_95
    move-exception p1

    :goto_96
    :try_start_96
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in update messages"

    .line 710
    invoke-static {v0, v1, p1}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V
    :try_end_9d
    .catchall {:try_start_96 .. :try_end_9d} :catchall_92

    if-eqz v2, :cond_a9

    .line 715
    :try_start_9f
    invoke-virtual {v2}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_a2
    .catch Ljava/lang/Exception; {:try_start_9f .. :try_end_a2} :catch_a3
    .catchall {:try_start_9f .. :try_end_a2} :catchall_ba

    goto :goto_a9

    :catch_a3
    move-exception p1

    :try_start_a4
    const-string v0, "Helpshift_ConverDB"

    const-string v1, "Error in update messages"
    :try_end_a8
    .catchall {:try_start_a4 .. :try_end_a8} :catchall_ba

    goto :goto_89

    .line 722
    :cond_a9
    :goto_a9
    monitor-exit p0

    return-void

    :goto_ab
    if-eqz v5, :cond_b9

    .line 715
    :try_start_ad
    invoke-virtual {v5}, Landroid/database/sqlite/SQLiteDatabase;->endTransaction()V
    :try_end_b0
    .catch Ljava/lang/Exception; {:try_start_ad .. :try_end_b0} :catch_b1
    .catchall {:try_start_ad .. :try_end_b0} :catchall_ba

    goto :goto_b9

    :catch_b1
    move-exception v0

    :try_start_b2
    const-string v1, "Helpshift_ConverDB"

    const-string v2, "Error in update messages"

    .line 718
    invoke-static {v1, v2, v0}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)V

    .line 721
    :cond_b9
    :goto_b9
    throw p1
    :try_end_ba
    .catchall {:try_start_b2 .. :try_end_ba} :catchall_ba

    :catchall_ba
    move-exception p1

    .line 684
    monitor-exit p0

    throw p1
.end method

###### Class com.helpshift.common.conversation.ConversationDB.AnonymousClass1 (com.helpshift.common.conversation.ConversationDB$1)
.class synthetic Lcom/helpshift/common/conversation/ConversationDB$1;
.super Ljava/lang/Object;
.source "ConversationDB.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/conversation/ConversationDB;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 987
    invoke-static {}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->values()[Lcom/helpshift/conversation/activeconversation/message/MessageType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->USER_TEXT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->USER_RESP_FOR_TEXT_INPUT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->USER_RESP_FOR_OPTION_INPUT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    :try_start_2a
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ADMIN_TEXT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/4 v2, 0x4

    aput v2, v0, v1
    :try_end_35
    .catch Ljava/lang/NoSuchFieldError; {:try_start_2a .. :try_end_35} :catch_35

    :catch_35
    :try_start_35
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ADMIN_TEXT_WITH_TEXT_INPUT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/4 v2, 0x5

    aput v2, v0, v1
    :try_end_40
    .catch Ljava/lang/NoSuchFieldError; {:try_start_35 .. :try_end_40} :catch_40

    :catch_40
    :try_start_40
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ADMIN_TEXT_WITH_OPTION_INPUT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/4 v2, 0x6

    aput v2, v0, v1
    :try_end_4b
    .catch Ljava/lang/NoSuchFieldError; {:try_start_40 .. :try_end_4b} :catch_4b

    :catch_4b
    :try_start_4b
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->FAQ_LIST:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/4 v2, 0x7

    aput v2, v0, v1
    :try_end_56
    .catch Ljava/lang/NoSuchFieldError; {:try_start_4b .. :try_end_56} :catch_56

    :catch_56
    :try_start_56
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->FAQ_LIST_WITH_OPTION_INPUT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x8

    aput v2, v0, v1
    :try_end_62
    .catch Ljava/lang/NoSuchFieldError; {:try_start_56 .. :try_end_62} :catch_62

    :catch_62
    :try_start_62
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ACCEPTED_APP_REVIEW:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x9

    aput v2, v0, v1
    :try_end_6e
    .catch Ljava/lang/NoSuchFieldError; {:try_start_62 .. :try_end_6e} :catch_6e

    :catch_6e
    :try_start_6e
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->REQUESTED_APP_REVIEW:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0xa

    aput v2, v0, v1
    :try_end_7a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_6e .. :try_end_7a} :catch_7a

    :catch_7a
    :try_start_7a
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->FOLLOWUP_ACCEPTED:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0xb

    aput v2, v0, v1
    :try_end_86
    .catch Ljava/lang/NoSuchFieldError; {:try_start_7a .. :try_end_86} :catch_86

    :catch_86
    :try_start_86
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->FOLLOWUP_REJECTED:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0xc

    aput v2, v0, v1
    :try_end_92
    .catch Ljava/lang/NoSuchFieldError; {:try_start_86 .. :try_end_92} :catch_92

    :catch_92
    :try_start_92
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->CONFIRMATION_ACCEPTED:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0xd

    aput v2, v0, v1
    :try_end_9e
    .catch Ljava/lang/NoSuchFieldError; {:try_start_92 .. :try_end_9e} :catch_9e

    :catch_9e
    :try_start_9e
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->CONFIRMATION_REJECTED:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0xe

    aput v2, v0, v1
    :try_end_aa
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9e .. :try_end_aa} :catch_aa

    :catch_aa
    :try_start_aa
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->SCREENSHOT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0xf

    aput v2, v0, v1
    :try_end_b6
    .catch Ljava/lang/NoSuchFieldError; {:try_start_aa .. :try_end_b6} :catch_b6

    :catch_b6
    :try_start_b6
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->REQUESTED_SCREENSHOT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x10

    aput v2, v0, v1
    :try_end_c2
    .catch Ljava/lang/NoSuchFieldError; {:try_start_b6 .. :try_end_c2} :catch_c2

    :catch_c2
    :try_start_c2
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ADMIN_ATTACHMENT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x11

    aput v2, v0, v1
    :try_end_ce
    .catch Ljava/lang/NoSuchFieldError; {:try_start_c2 .. :try_end_ce} :catch_ce

    :catch_ce
    :try_start_ce
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ADMIN_IMAGE_ATTACHMENT:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x12

    aput v2, v0, v1
    :try_end_da
    .catch Ljava/lang/NoSuchFieldError; {:try_start_ce .. :try_end_da} :catch_da

    :catch_da
    :try_start_da
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->REQUEST_FOR_REOPEN:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x13

    aput v2, v0, v1
    :try_end_e6
    .catch Ljava/lang/NoSuchFieldError; {:try_start_da .. :try_end_e6} :catch_e6

    :catch_e6
    :try_start_e6
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ADMIN_BOT_CONTROL:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x14

    aput v2, v0, v1
    :try_end_f2
    .catch Ljava/lang/NoSuchFieldError; {:try_start_e6 .. :try_end_f2} :catch_f2

    :catch_f2
    :try_start_f2
    sget-object v0, Lcom/helpshift/common/conversation/ConversationDB$1;->$SwitchMap$com$helpshift$conversation$activeconversation$message$MessageType:[I

    sget-object v1, Lcom/helpshift/conversation/activeconversation/message/MessageType;->USER_BOT_CONTROL:Lcom/helpshift/conversation/activeconversation/message/MessageType;

    invoke-virtual {v1}, Lcom/helpshift/conversation/activeconversation/message/MessageType;->ordinal()I

    move-result v1

    const/16 v2, 0x15

    aput v2, v0, v1
    :try_end_fe
    .catch Ljava/lang/NoSuchFieldError; {:try_start_f2 .. :try_end_fe} :catch_fe

    :catch_fe
    return-void
.end method

###### Class com.helpshift.common.conversation.ConversationDB.AttachmentInfo (com.helpshift.common.conversation.ConversationDB$AttachmentInfo)
.class Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;
.super Ljava/lang/Object;
.source "ConversationDB.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/conversation/ConversationDB;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x2
    name = "AttachmentInfo"
.end annotation


# instance fields
.field final contentType:Ljava/lang/String;

.field final fileName:Ljava/lang/String;

.field final filePath:Ljava/lang/String;

.field final isSecure:Z

.field final size:I

.field final synthetic this$0:Lcom/helpshift/common/conversation/ConversationDB;

.field final url:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/common/conversation/ConversationDB;Lorg/json/JSONObject;)V
    .registers 5

    .line 1913
    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->this$0:Lcom/helpshift/common/conversation/ConversationDB;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const-string p1, "file_name"

    const/4 v0, 0x0

    .line 1914
    invoke-virtual {p2, p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->fileName:Ljava/lang/String;

    const-string p1, "content_type"

    .line 1915
    invoke-virtual {p2, p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->contentType:Ljava/lang/String;

    const-string p1, "url"

    .line 1916
    invoke-virtual {p2, p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->url:Ljava/lang/String;

    const-string p1, "size"

    const/4 v1, 0x0

    .line 1917
    invoke-virtual {p2, p1, v1}, Lorg/json/JSONObject;->optInt(Ljava/lang/String;I)I

    move-result p1

    iput p1, p0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->size:I

    const-string p1, "filePath"

    .line 1918
    invoke-virtual {p2, p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->filePath:Ljava/lang/String;

    const-string p1, "is_secure"

    .line 1919
    invoke-virtual {p2, p1, v1}, Lorg/json/JSONObject;->optBoolean(Ljava/lang/String;Z)Z

    move-result p1

    iput-boolean p1, p0, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;->isSecure:Z

    return-void
.end method

###### Class com.helpshift.common.conversation.ConversationDB.ImageAttachmentInfo (com.helpshift.common.conversation.ConversationDB$ImageAttachmentInfo)
.class Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;
.super Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;
.source "ConversationDB.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/conversation/ConversationDB;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x2
    name = "ImageAttachmentInfo"
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/conversation/ConversationDB;

.field final thumbnailFilePath:Ljava/lang/String;

.field final thumbnailUrl:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/common/conversation/ConversationDB;Lorg/json/JSONObject;)V
    .registers 4

    .line 1898
    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->this$0:Lcom/helpshift/common/conversation/ConversationDB;

    .line 1899
    invoke-direct {p0, p1, p2}, Lcom/helpshift/common/conversation/ConversationDB$AttachmentInfo;-><init>(Lcom/helpshift/common/conversation/ConversationDB;Lorg/json/JSONObject;)V

    const-string p1, "thumbnail_url"

    const/4 v0, 0x0

    .line 1900
    invoke-virtual {p2, p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->thumbnailUrl:Ljava/lang/String;

    const-string p1, "thumbnailFilePath"

    .line 1901
    invoke-virtual {p2, p1, v0}, Lorg/json/JSONObject;->optString(Ljava/lang/String;Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/common/conversation/ConversationDB$ImageAttachmentInfo;->thumbnailFilePath:Ljava/lang/String;

    return-void
.end method
