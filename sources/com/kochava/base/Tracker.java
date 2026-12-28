package com.kochava.base;

import android.annotation.SuppressLint;
import android.content.Context;
import android.content.SharedPreferences;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.support.annotation.AnyThread;
import android.support.annotation.CheckResult;
import android.support.annotation.Keep;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.Size;
import android.support.v4.media.MediaDescriptionCompat;
import android.util.Log;
import com.facebook.AccessToken;
import com.facebook.GraphResponse;
import com.facebook.appevents.AppEventsConstants;
import com.facebook.internal.AnalyticsEvents;
import com.facebook.internal.NativeProtocol;
import com.facebook.share.internal.MessengerShareContentUtility;
import com.facebook.share.internal.ShareConstants;
import com.helpshift.support.search.storage.TableSearchToken;
import java.util.Date;
import java.util.Map;
import org.jetbrains.annotations.Contract;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
public final class Tracker {
    public static final int EVENT_TYPE_ACHIEVEMENT = 1;
    public static final int EVENT_TYPE_ADD_TO_CART = 2;
    public static final int EVENT_TYPE_ADD_TO_WISH_LIST = 3;
    public static final int EVENT_TYPE_AD_VIEW = 12;
    public static final int EVENT_TYPE_CHECKOUT_START = 4;
    public static final int EVENT_TYPE_CONSENT_GRANTED = 15;
    public static final int EVENT_TYPE_LEVEL_COMPLETE = 5;
    public static final int EVENT_TYPE_PURCHASE = 6;
    public static final int EVENT_TYPE_PUSH_OPENED = 14;
    public static final int EVENT_TYPE_PUSH_RECEIVED = 13;
    public static final int EVENT_TYPE_RATING = 7;
    public static final int EVENT_TYPE_REGISTRATION_COMPLETE = 8;
    public static final int EVENT_TYPE_SEARCH = 9;
    public static final int EVENT_TYPE_TUTORIAL_COMPLETE = 10;
    public static final int EVENT_TYPE_VIEW = 11;
    public static final int LOG_LEVEL_DEBUG = 4;
    public static final int LOG_LEVEL_ERROR = 1;
    public static final int LOG_LEVEL_INFO = 3;
    public static final int LOG_LEVEL_NONE = 0;
    public static final int LOG_LEVEL_TRACE = 5;
    public static final int LOG_LEVEL_WARN = 2;

    @NonNull
    private static final Tracker a = new Tracker();

    @Nullable
    private String b = null;

    @Nullable
    private String c = null;
    private transient int d = 5;

    @Nullable
    private transient LogListener e = null;
    private transient int f = 0;

    @Nullable
    private a g = null;

    @AnyThread
    public static class Configuration {

        @NonNull
        private final Context a;

        @Keep
        final String sdkVersionDeclaration = "!SDK-VERSION-STRING!:com.kochava:tracker:release:3.4.0";

        @Nullable
        private String b = null;

        @Nullable
        private String c = null;

        @Nullable
        private Integer d = null;

        @Nullable
        private AttributionListener e = null;

        @Nullable
        private AttributionUpdateListener f = null;

        @Nullable
        private ConsentStatusChangeListener g = null;
        private boolean h = false;

        @Nullable
        private Boolean i = null;

        @Nullable
        private IdentityLink j = null;

        @Nullable
        private JSONObject k = null;

        public Configuration(@NonNull Context context) {
            this.a = context;
        }

        @CheckResult
        @NonNull
        public final Configuration addCustom(@Size(min = 1) @NonNull String str, @Size(min = 1) @NonNull String str2) {
            if (this.k == null) {
                this.k = new JSONObject();
            }
            d.a(str, str2, this.k);
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration addCustom(@NonNull JSONObject jSONObject) {
            if (jSONObject != null && jSONObject.length() > 0) {
                if (this.k == null) {
                    this.k = new JSONObject();
                }
                d.b(this.k, jSONObject);
            }
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setAppGuid(@Size(min = 1) @NonNull String str) {
            this.b = str;
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setAppLimitAdTracking(boolean z) {
            this.i = Boolean.valueOf(z);
            return this;
        }

        @CheckResult
        @NonNull
        @Deprecated
        public final Configuration setAttributionListener(@NonNull AttributionListener attributionListener) {
            this.e = attributionListener;
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setAttributionUpdateListener(@NonNull AttributionUpdateListener attributionUpdateListener) {
            this.f = attributionUpdateListener;
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setConsentStatusChangeListener(@NonNull ConsentStatusChangeListener consentStatusChangeListener) {
            this.g = consentStatusChangeListener;
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setIdentityLink(@NonNull IdentityLink identityLink) {
            this.j = identityLink;
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setIntelligentConsentManagement(boolean z) {
            this.h = z;
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setLogLevel(int i) {
            this.d = Integer.valueOf(i);
            return this;
        }

        @CheckResult
        @NonNull
        public final Configuration setPartnerName(@Size(min = 1) @NonNull String str) {
            this.c = str;
            return this;
        }
    }

    @AnyThread
    public static class ConsentPartner implements Parcelable {

        @NonNull
        public final String description;
        public final boolean granted;

        @NonNull
        public final String name;
        public final long responseTime;
        public static final Parcelable.Creator<ConsentPartner> CREATOR = new Parcelable.Creator<ConsentPartner>() { // from class: com.kochava.base.Tracker.ConsentPartner.1
            @Override // android.os.Parcelable.Creator
            /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
            public ConsentPartner createFromParcel(Parcel parcel) {
                return new ConsentPartner(parcel);
            }

            @Override // android.os.Parcelable.Creator
            /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
            public ConsentPartner[] newArray(int i) {
                return new ConsentPartner[i];
            }
        };

        @NonNull
        public static String KEY_NAME = "name";

        @NonNull
        public static String KEY_DESCRIPTION = "description";

        @NonNull
        public static String KEY_GRANTED = "granted";

        @NonNull
        public static String KEY_RESPONSE_TIME = "response_time";

        @NonNull
        public static String KEY_PARTNERS = "partners";

        protected ConsentPartner(@NonNull Parcel parcel) {
            this.name = parcel.readString();
            this.description = parcel.readString();
            this.granted = parcel.readByte() != 0;
            this.responseTime = parcel.readLong();
        }

        ConsentPartner(@NonNull JSONObject jSONObject) {
            this.name = d.a(jSONObject.opt(KEY_NAME), "");
            this.description = d.a(jSONObject.opt(KEY_DESCRIPTION), "");
            this.responseTime = d.a(jSONObject.opt(KEY_RESPONSE_TIME), 0L);
            this.granted = d.a(jSONObject.opt(KEY_GRANTED), false);
        }

        @Override // android.os.Parcelable
        public int describeContents() {
            return 0;
        }

        @Override // android.os.Parcelable
        public void writeToParcel(@NonNull Parcel parcel, int i) {
            parcel.writeString(this.name);
            parcel.writeString(this.description);
            parcel.writeByte(this.granted ? (byte) 1 : (byte) 0);
            parcel.writeLong(this.responseTime);
        }
    }

    @AnyThread
    public static class Event implements Parcelable {

        @NonNull
        public static final Parcelable.Creator<Event> CREATOR = new Parcelable.Creator<Event>() { // from class: com.kochava.base.Tracker.Event.1
            @Override // android.os.Parcelable.Creator
            @NonNull
            /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
            public final Event createFromParcel(@NonNull Parcel parcel) {
                return new Event(parcel);
            }

            @Override // android.os.Parcelable.Creator
            @Contract(pure = true)
            @NonNull
            /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
            public final Event[] newArray(int i) {
                return new Event[i];
            }
        };

        @NonNull
        final JSONObject a;

        @NonNull
        final String b;
        long c;
        boolean d;

        @Nullable
        String e;

        @Nullable
        String f;

        public Event(int i) {
            String str;
            this.a = new JSONObject();
            this.c = -1L;
            this.d = false;
            this.e = null;
            this.f = null;
            switch (i) {
                case 1:
                    str = "Achievement";
                    break;
                case 2:
                    str = "Add to Cart";
                    break;
                case 3:
                    str = "Add to Wish List";
                    break;
                case 4:
                    str = "Checkout Start";
                    break;
                case 5:
                    str = "Level Complete";
                    break;
                case 6:
                    str = "Purchase";
                    break;
                case 7:
                    str = "Rating";
                    break;
                case 8:
                    str = "Registration Complete";
                    break;
                case 9:
                    str = "Search";
                    break;
                case 10:
                    str = "Tutorial Complete";
                    break;
                case 11:
                    str = "View";
                    break;
                case 12:
                    str = "Ad View";
                    break;
                case 13:
                    str = "Push Received";
                    break;
                case 14:
                    str = "Push Opened";
                    break;
                case 15:
                    str = "Consent Granted";
                    break;
                default:
                    str = "";
                    break;
            }
            this.b = str;
            this.c = d.a();
        }

        protected Event(@NonNull Parcel parcel) {
            this.a = new JSONObject();
            this.c = -1L;
            this.d = false;
            JSONObject jSONObject = null;
            this.e = null;
            this.f = null;
            try {
                jSONObject = new JSONObject(parcel.readString());
            } catch (JSONException e) {
                Tracker.a(2, "EVT", "Event", e);
            }
            if (jSONObject != null) {
                d.b(this.a, jSONObject);
            }
            this.b = parcel.readString();
            this.c = parcel.readLong();
            this.d = parcel.readByte() != 0;
            this.e = parcel.readString();
            this.f = parcel.readString();
        }

        public Event(@Size(min = 1) @NonNull String str) {
            this.a = new JSONObject();
            this.c = -1L;
            this.d = false;
            this.e = null;
            this.f = null;
            this.b = str == null ? "" : str;
            this.c = d.a();
        }

        @CheckResult
        @NonNull
        public final Event addCustom(@Size(min = 1) @NonNull String str, double d) {
            d.a(str, Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event addCustom(@Size(min = 1) @NonNull String str, long j) {
            d.a(str, Long.valueOf(j), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event addCustom(@Size(min = 1) @NonNull String str, @NonNull String str2) {
            d.a(str, str2, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event addCustom(@Size(min = 1) @NonNull String str, @NonNull Date date) {
            d.a(str, date, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event addCustom(@Size(min = 1) @NonNull String str, boolean z) {
            d.a(str, Boolean.valueOf(z), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event addCustom(@Size(min = 1) @NonNull JSONObject jSONObject) {
            if (jSONObject == null || jSONObject.length() < 1) {
                Tracker.a(2, "EVT", "addCustom", "Invalid keyValue object");
                return this;
            }
            d.b(this.a, jSONObject);
            return this;
        }

        @Override // android.os.Parcelable
        @Contract(pure = true)
        public final int describeContents() {
            return 0;
        }

        @CheckResult
        @NonNull
        final Event enableDurationTracking() {
            this.d = true;
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAction(@NonNull String str) {
            d.a(NativeProtocol.WEB_DIALOG_ACTION, str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdCampaignId(@NonNull String str) {
            d.a("ad_campaign_id", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdCampaignName(@NonNull String str) {
            d.a("ad_campaign_name", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdDeviceType(@NonNull String str) {
            d.a("device_type", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdGroupId(@NonNull String str) {
            d.a("ad_group_id", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdGroupName(@NonNull String str) {
            d.a("ad_group_name", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdMediationName(@NonNull String str) {
            d.a("ad_mediation_name", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdNetworkName(@NonNull String str) {
            d.a("ad_network_name", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdPlacement(@NonNull String str) {
            d.a("placement", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdSize(@NonNull String str) {
            d.a("ad_size", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setAdType(@NonNull String str) {
            d.a(AppEventsConstants.EVENT_PARAM_AD_TYPE, str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setBackground(boolean z) {
            d.a("background", Boolean.valueOf(z), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setCheckoutAsGuest(@NonNull String str) {
            d.a("checkout_as_guest", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setCompleted(boolean z) {
            d.a("completed", Boolean.valueOf(z), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setContentId(@NonNull String str) {
            d.a("content_id", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setContentType(@NonNull String str) {
            d.a("content_type", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setCurrency(@NonNull String str) {
            d.a("currency", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setDate(@NonNull String str) {
            d.a("date", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setDate(@NonNull Date date) {
            d.a("date", date, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setDescription(@NonNull String str) {
            d.a("description", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setDestination(@NonNull String str) {
            d.a(ShareConstants.DESTINATION, str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setDuration(double d) {
            d.a(InstallReferrer.KEY_DURATION, Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setEndDate(@NonNull String str) {
            d.a("end_date", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setEndDate(@NonNull Date date) {
            d.a("end_date", date, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setGooglePlayReceipt(@Size(min = 1) @NonNull String str, @Size(min = 1) @NonNull String str2) {
            if (str == null || str2 == null || str.trim().isEmpty() || str2.trim().isEmpty()) {
                Tracker.a(2, "EVT", "setGooglePlay", "Invalid Input");
            } else {
                this.e = str;
                this.f = str2;
            }
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setItemAddedFrom(@NonNull String str) {
            d.a("item_added_from", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setLevel(@NonNull String str) {
            d.a("level", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setMaxRatingValue(double d) {
            d.a("max_rating_value", Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setName(@NonNull String str) {
            d.a("name", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setOrderId(@NonNull String str) {
            d.a("order_id", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setOrigin(@NonNull String str) {
            d.a("origin", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setPayload(@NonNull Bundle bundle) {
            d.a(MessengerShareContentUtility.ATTACHMENT_PAYLOAD, d.f(bundle), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setPayload(@NonNull JSONObject jSONObject) {
            d.a(MessengerShareContentUtility.ATTACHMENT_PAYLOAD, jSONObject, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setPrice(double d) {
            d.a("price", Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setQuantity(double d) {
            d.a("quantity", Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setRatingValue(double d) {
            d.a("rating_value", Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setReceiptId(@NonNull String str) {
            d.a("receipt_id", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setReferralFrom(@NonNull String str) {
            d.a("referral_from", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setRegistrationMethod(@NonNull String str) {
            d.a("registration_method", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setResults(@NonNull String str) {
            d.a("results", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setScore(@NonNull String str) {
            d.a(TableSearchToken.COLUMN_SCORE, str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setSearchTerm(@NonNull String str) {
            d.a("search_term", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setSpatialX(double d) {
            d.a("spatial_x", Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setSpatialY(double d) {
            d.a("spatial_y", Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setSpatialZ(double d) {
            d.a("spatial_z", Double.valueOf(d), this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setStartDate(@NonNull String str) {
            d.a("start_date", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setStartDate(@NonNull Date date) {
            d.a("start_date", date, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setSuccess(@NonNull String str) {
            d.a(GraphResponse.SUCCESS_KEY, str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setUserId(@NonNull String str) {
            d.a(AccessToken.USER_ID_KEY, str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setUserName(@NonNull String str) {
            d.a("user_name", str, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final Event setValidated(@NonNull String str) {
            d.a("validated", str, this.a);
            return this;
        }

        @Override // android.os.Parcelable
        public final void writeToParcel(@NonNull Parcel parcel, int i) {
            parcel.writeString(d.a(this.a));
            parcel.writeString(this.b);
            parcel.writeLong(this.c);
            parcel.writeByte(this.d ? (byte) 1 : (byte) 0);
            parcel.writeString(this.e);
            parcel.writeString(this.f);
        }
    }

    @AnyThread
    public static class IdentityLink {

        @NonNull
        final JSONObject a = new JSONObject();

        @CheckResult
        @NonNull
        public final IdentityLink add(@Size(min = 1) @NonNull String str, @Size(min = 1) @NonNull String str2) {
            d.a(str, str2, this.a);
            return this;
        }

        @CheckResult
        @NonNull
        public final IdentityLink add(@Size(min = 1) @NonNull Map<String, String> map) {
            JSONObject jSONObjectF = d.f(map);
            if (jSONObjectF == null || jSONObjectF.length() < 1) {
                Tracker.a(2, "IDL", "add", "Invalid Input");
            } else {
                d.b(this.a, jSONObjectF);
            }
            return this;
        }
    }

    private Tracker() {
    }

    @AnyThread
    static void a(int i, @Size(MediaDescriptionCompat.BT_FOLDER_TYPE_ARTISTS) @NonNull String str, @Size(max = 13, min = MediaDescriptionCompat.BT_FOLDER_TYPE_ARTISTS) @NonNull String str2, @Nullable Object... objArr) {
        String stackTraceString;
        synchronized (a) {
            if (i != 0) {
                try {
                    if ((a.d != 0 && a.d >= i) || (a.f != 0 && a.f >= i)) {
                        StringBuilder sb = new StringBuilder();
                        sb.append("KO/");
                        sb.append("TR/");
                        sb.append((CharSequence) str, 0, Math.min(str.length(), 3));
                        sb.append("/");
                        sb.append((CharSequence) str2, 0, Math.min(str2.length(), 13));
                        String string = sb.toString();
                        StringBuilder sb2 = new StringBuilder();
                        if (objArr != null) {
                            for (int i2 = 0; i2 < objArr.length; i2++) {
                                if (objArr[i2] != null) {
                                    try {
                                        if (objArr[i2] instanceof String) {
                                            JSONObject jSONObjectF = d.f(objArr[i2]);
                                            JSONArray jSONArrayG = d.g(objArr[i2]);
                                            stackTraceString = jSONObjectF != null ? jSONObjectF.toString(2) : null;
                                            if (stackTraceString == null && jSONArrayG != null) {
                                                stackTraceString = jSONArrayG.toString(2);
                                            }
                                            if (stackTraceString == null) {
                                                stackTraceString = (String) objArr[i2];
                                            }
                                        } else if (objArr[i2] instanceof JSONObject) {
                                            stackTraceString = ((JSONObject) objArr[i2]).toString(2);
                                        } else if (objArr[i2] instanceof JSONArray) {
                                            stackTraceString = ((JSONArray) objArr[i2]).toString(2);
                                        } else {
                                            stackTraceString = objArr[i2] instanceof Throwable ? Log.getStackTraceString((Throwable) objArr[i2]) : objArr[i2].toString();
                                        }
                                    } catch (Throwable th) {
                                        stackTraceString = "Failed to build message.\n" + Log.getStackTraceString(th);
                                    }
                                    if (stackTraceString != null) {
                                        sb2.append(stackTraceString);
                                        if (i2 < objArr.length - 1) {
                                            sb2.append("\n");
                                        }
                                    }
                                }
                            }
                        }
                        if (sb2.length() == 0) {
                            sb2.append(" ");
                        }
                        for (String str3 : sb2.toString().split("\n")) {
                            if (a.f > 0 && i <= a.f && a.e != null) {
                                try {
                                    a.e.onLog(i, string, str3);
                                } catch (Throwable unused) {
                                }
                            }
                            if (a.d > 0 && i <= a.d) {
                                switch (i) {
                                    case 1:
                                        Log.e(string, str3);
                                        break;
                                    case 2:
                                        Log.w(string, str3);
                                        break;
                                    case 3:
                                        Log.i(string, str3);
                                        break;
                                    case 4:
                                        Log.d(string, str3);
                                        break;
                                    case 5:
                                        Log.v(string, str3);
                                        break;
                                }
                            }
                        }
                    }
                } catch (Throwable th2) {
                    throw th2;
                }
            }
        }
    }

    @AnyThread
    public static void addPushToken(@NonNull String str) {
        synchronized (a) {
            a(3, "TRA", "addPushToken", "addPushToken");
            if (a.g == null || str == null || str.isEmpty()) {
                a(2, "TRA", "addPushToken", "Invalid Configuration or Parameter");
            } else {
                a.g.a(str, true);
            }
        }
    }

    public static void clearConsentShouldPrompt() {
        synchronized (a) {
            a(3, "TRA", "clearConsentS", "clearConsentShouldPrompt");
            if (a.g != null) {
                a.g.i();
            } else {
                a(2, "TRA", "clearConsentS", "Invalid Configuration or Parameter");
            }
        }
    }

    @SuppressLint({"ObsoleteSdkInt"})
    @AnyThread
    public static void configure(@NonNull Configuration configuration) {
        synchronized (a) {
            if (Build.VERSION.SDK_INT < 14) {
                a(1, "TRA", "configure", "Below API 14 is unsupported. Cannot Configure.");
                return;
            }
            try {
                if (a.g != null) {
                    a(2, "TRA", "configure", "Already Configured");
                    return;
                }
                if (configuration == null) {
                    a(1, "TRA", "configure", "Null Configuration");
                    return;
                }
                a.d = d.a((Object) configuration.d, 3);
                if (configuration.a != null && configuration.a.getApplicationContext() != null) {
                    Context applicationContext = configuration.a.getApplicationContext();
                    SharedPreferences sharedPreferences = applicationContext.getSharedPreferences("koov", 0);
                    sharedPreferences.edit().apply();
                    int iA = d.a((Object) Integer.valueOf(sharedPreferences.getInt("log_level", -1)), a.d);
                    if (iA != a.d) {
                        a.d = iA;
                        a(4, "TRA", "configure", "Override LogLevel " + iA);
                    }
                    JSONObject jSONObject = new JSONObject();
                    d.a("url_init", sharedPreferences.getString("url_init", null), jSONObject, 0);
                    d.a("url_push_token_add", sharedPreferences.getString("url_push_token_add", null), jSONObject, 0);
                    d.a("url_push_token_remove", sharedPreferences.getString("url_push_token_remove", null), jSONObject, 0);
                    d.a("url_get_attribution", sharedPreferences.getString("url_get_attribution", null), jSONObject, 0);
                    d.a("url_initial", sharedPreferences.getString("url_initial", null), jSONObject, 0);
                    d.a("url_update", sharedPreferences.getString("url_update", null), jSONObject, 0);
                    d.a("url_identity_link", sharedPreferences.getString("url_identity_link", null), jSONObject, 0);
                    d.a("url_event", sharedPreferences.getString("url_event", null), jSONObject, 0);
                    if (jSONObject.length() != 0) {
                        a(4, "TRA", "configure", "Override URLs", jSONObject);
                    }
                    boolean z = configuration.b == null || configuration.b.trim().isEmpty();
                    boolean z2 = configuration.c == null || configuration.c.trim().isEmpty();
                    if ((z && z2) || (!z && !z2)) {
                        a(1, "TRA", "configure", "Either (but not both) App Guid or Partner Name required");
                        return;
                    }
                    a.g = new a(applicationContext, getVersion(), a.c, configuration.b, configuration.c, configuration.e, configuration.f, configuration.g, jSONObject, configuration.k, configuration.h);
                    if (configuration.i != null) {
                        a.g.a(configuration.i.booleanValue());
                    }
                    if (configuration.j != null) {
                        a.g.a(configuration.j);
                    }
                    a(3, "TRA", "configure", "Complete: " + getVersion());
                    if (a.d > 3) {
                        a(2, "TRA", "configure", "Log Level set higher than recommended for publishing");
                    }
                    return;
                }
                a(1, "TRA", "configure", "Null Context");
            } catch (Throwable th) {
                a(1, "TRA", "configure", AnalyticsEvents.PARAMETER_DIALOG_OUTCOME_VALUE_UNKNOWN, th);
                a.g = null;
            }
        }
    }

    @AnyThread
    public static void ext(@NonNull String str, @NonNull String str2) {
        synchronized (a) {
            if (str != null) {
                try {
                    if (a.b == null && a.c == null && a.g == null) {
                        a.b = str;
                        a.c = str2;
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        }
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    public static String getAttribution() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.a("attribution");
            }
            a(2, "TRA", "getAttributio", "Invalid Configuration or Parameter");
            return "";
        }
    }

    @NonNull
    public static String getConsentDescription() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.c();
            }
            a(2, "TRA", "getConsentDes", "Invalid Configuration or Parameter");
            return "";
        }
    }

    @NonNull
    public static ConsentPartner[] getConsentPartners() {
        synchronized (a) {
            if (a.g == null) {
                a(2, "TRA", "getConsentPar", "Invalid Configuration or Parameter");
                return new ConsentPartner[0];
            }
            JSONArray jSONArrayJ = a.g.j();
            ConsentPartner[] consentPartnerArr = new ConsentPartner[jSONArrayJ.length()];
            for (int i = 0; i < consentPartnerArr.length; i++) {
                consentPartnerArr[i] = new ConsentPartner(d.b(jSONArrayJ.opt(i), true));
            }
            return consentPartnerArr;
        }
    }

    @NonNull
    public static String getConsentPartnersJson() {
        synchronized (a) {
            if (a.g != null) {
                return d.a(a.g.j());
            }
            a(2, "TRA", "getConsentPar", "Invalid Configuration or Parameter");
            return "[]";
        }
    }

    public static long getConsentResponseTime() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.f();
            }
            a(2, "TRA", "getConsentRes", "Invalid Configuration or Parameter");
            return 0L;
        }
    }

    @NonNull
    @AnyThread
    public static String getDeviceId() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.a("kochava_device_id");
            }
            a(2, "TRA", "getDeviceId", "Invalid Configuration or Parameter");
            return "";
        }
    }

    @NonNull
    @AnyThread
    public static InstallReferrer getInstallReferrer() {
        synchronized (a) {
            if (a.g != null) {
                return c.a.a(a.g.b("install_referrer"), false, a.g.a("referrer"));
            }
            a(2, "TRA", "getInstallRef", "Invalid Configuration or Parameter");
            return c.a.a(new JSONObject(), false, null);
        }
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    public static String getVersion() {
        String str;
        synchronized (a) {
            if (a.b != null) {
                str = "AndroidTracker 3.4.0 (" + a.b + ")";
            } else {
                str = "AndroidTracker 3.4.0";
            }
        }
        return str;
    }

    @Contract(pure = true)
    @AnyThread
    public static boolean isConfigured() {
        boolean z;
        synchronized (a) {
            z = a.g != null;
        }
        return z;
    }

    public static boolean isConsentGranted() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.e();
            }
            a(2, "TRA", "isConsentGran", "Invalid Configuration or Parameter");
            return false;
        }
    }

    public static boolean isConsentGrantedOrNotRequired() {
        return !isConsentRequired() || isConsentGranted();
    }

    public static boolean isConsentRequired() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.d();
            }
            a(2, "TRA", "isConsentRequ", "Invalid Configuration or Parameter");
            return true;
        }
    }

    public static boolean isConsentShouldPrompt() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.h();
            }
            a(2, "TRA", "isConsentShou", "Invalid Configuration or Parameter");
            return false;
        }
    }

    @Contract(pure = true)
    @AnyThread
    public static boolean isSessionActive() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.l();
            }
            a(2, "TRA", "isSessionActi", "Invalid Configuration or Parameter");
            return false;
        }
    }

    @Contract(pure = true)
    @AnyThread
    public static boolean isSleep() {
        synchronized (a) {
            if (a.g != null) {
                return a.g.b() == 1;
            }
            a(2, "TRA", "isSleep", "Invalid Configuration or Parameter");
            return false;
        }
    }

    @AnyThread
    public static void removePushToken(@NonNull String str) {
        synchronized (a) {
            a(3, "TRA", "removePushTok", "removePushToken");
            if (a.g == null || str == null || str.isEmpty()) {
                a(2, "TRA", "removePushTok", "Invalid Configuration or Parameter");
            } else {
                a.g.a(str, false);
            }
        }
    }

    @SuppressLint({"CheckResult"})
    @AnyThread
    public static void sendEvent(@NonNull Event event) {
        synchronized (a) {
            a(3, "TRA", "sendEvent", "sendEvent(Event)");
            if (a.g == null || event == null || event.b.trim().isEmpty()) {
                a(2, "TRA", "sendEvent", "Invalid Configuration or Parameter");
            } else {
                if (event.d) {
                    long jA = d.a();
                    double d = jA - event.c;
                    Double.isNaN(d);
                    double dRound = Math.round(d / 100.0d);
                    Double.isNaN(dRound);
                    event.setStartDate(new Date(event.c)).setEndDate(new Date(jA)).setDuration(dRound / 10.0d);
                }
                a.g.a(6, event.b, d.a(event.a), event.e, event.f, null);
            }
        }
    }

    public static void sendEvent(@Size(min = 1) @NonNull String str, @NonNull String str2) {
        synchronized (a) {
            a(3, "TRA", "sendEvent", "sendEvent(String,String)");
            if (a.g == null || str == null || str2 == null || str.trim().isEmpty()) {
                a(2, "TRA", "sendEvent", "Invalid Configuration or Parameter");
            } else {
                a.g.a(6, str, str2, null, null, null);
            }
        }
    }

    @AnyThread
    public static void sendEventDeepLink(@Size(min = 1) @NonNull String str) {
        synchronized (a) {
            a(3, "TRA", "sendEventDeep", "sendEventDeepLink");
            if (a.g == null || str == null || str.trim().isEmpty()) {
                a(2, "TRA", "sendEventDeep", "Invalid Configuration or Parameter");
            } else {
                a.g.a(8, null, null, null, null, str);
            }
        }
    }

    @AnyThread
    public static void setAppLimitAdTracking(boolean z) {
        synchronized (a) {
            a(3, "TRA", "setAppLimitAd", "setAppLimitAdTracking");
            if (a.g != null) {
                a.g.a(z);
            } else {
                a(2, "TRA", "setAppLimitAd", "Invalid Configuration or Parameter");
            }
        }
    }

    public static void setConsentGranted(boolean z) {
        synchronized (a) {
            a(3, "TRA", "setConsentGra", "setConsentGranted");
            if (a.g != null) {
                a.g.b(z);
            } else {
                a(2, "TRA", "setConsentGra", "Invalid Configuration or Parameter");
            }
        }
    }

    public static void setDeepLinkListener(@Nullable Uri uri, @Size(max = 10000, min = 250) int i, @NonNull DeepLinkListener deepLinkListener) {
        synchronized (a) {
            a(3, "TRA", "setDeepLinkLi", "setDeepLinkListener");
            if (a.g == null || deepLinkListener == null) {
                a(2, "TRA", "setDeepLinkLi", "Invalid Configuration or Parameter");
            } else {
                a.g.a(uri, i, deepLinkListener);
            }
        }
    }

    public static void setDeepLinkListener(@Nullable Uri uri, @NonNull DeepLinkListener deepLinkListener) {
        setDeepLinkListener(uri, 4000, deepLinkListener);
    }

    @AnyThread
    public static void setIdentityLink(@NonNull IdentityLink identityLink) {
        synchronized (a) {
            a(3, "TRA", "setIdentityLi", "setIdentityLink");
            if (a.g == null || identityLink == null || identityLink.a.length() <= 0) {
                a(2, "TRA", "setIdentityLi", "Invalid Configuration or Parameter");
            } else {
                a.g.a(identityLink);
            }
        }
    }

    @AnyThread
    static void setLogListener(@NonNull LogListener logListener, int i) {
        synchronized (a) {
            a.e = logListener;
            if (i > 0 && i <= 5) {
                a.f = i;
            }
        }
    }

    @AnyThread
    public static void setSleep(boolean z) {
        synchronized (a) {
            a(3, "TRA", "setSleep", "setSleep");
            if (a.g != null) {
                a.g.a(z ? 1 : 0);
            } else {
                a(2, "TRA", "setSleep", "Invalid Configuration or Parameter");
            }
        }
    }

    @AnyThread
    static void unConfigure() {
        synchronized (a) {
            try {
                a(2, "TRA", "unConfigure", "UnConfigure Tracker");
                a.d = 3;
                a.b = null;
                a.c = null;
                a.e = null;
                a.f = 0;
                if (a.g != null) {
                    a.g.a();
                }
                a.g = null;
            } catch (Throwable th) {
                a(1, "TRA", "unConfigure", th);
            }
        }
    }
}
