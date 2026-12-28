package com.helpshift.analytics;

/* JADX INFO: loaded from: classes.dex */
public enum AnalyticsEventType {
    APP_START("a"),
    LIBRARY_OPENED("o"),
    LIBRARY_OPENED_DECOMP("d"),
    SUPPORT_LAUNCH("l"),
    PERFORMED_SEARCH(AnalyticsEventKey.SEARCH_QUERY),
    BROWSED_FAQ_LIST("b"),
    READ_FAQ("f"),
    MARKED_HELPFUL("h"),
    MARKED_UNHELPFUL(AnalyticsEventKey.URL),
    REPORTED_ISSUE("i"),
    CONVERSATION_POSTED(AnalyticsEventKey.PROTOCOL),
    REVIEWED_APP("r"),
    OPEN_ISSUE("c"),
    OPEN_INBOX("x"),
    LIBRARY_QUIT("q"),
    MESSAGE_ADDED("m"),
    RESOLUTION_ACCEPTED("y"),
    RESOLUTION_REJECTED(AnalyticsEventKey.FAQ_SEARCH_RESULT_COUNT),
    START_CSAT_RATING("sr"),
    CANCEL_CSAT_RATING("cr"),
    LINK_VIA_FAQ("fl"),
    TICKET_AVOIDED("ta"),
    TICKET_AVOIDANCE_FAILED("taf"),
    DYNAMIC_FORM_OPEN("dfo"),
    ADMIN_MESSAGE_DEEPLINK_CLICKED("ml"),
    DYNAMIC_FORM_CLOSE("dfc");

    public final String key;

    AnalyticsEventType(String str) {
        this.key = str;
    }
}
