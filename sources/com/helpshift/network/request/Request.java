package com.helpshift.network.request;

import android.net.Uri;
import android.text.TextUtils;
import com.facebook.share.internal.ShareConstants;
import com.helpshift.common.domain.network.NetworkConstants;
import com.helpshift.exceptions.InstallException;
import com.helpshift.model.InfoModelFactory;
import com.helpshift.network.NameValuePair;
import com.helpshift.network.errors.NetworkError;
import com.helpshift.network.response.NetworkResponse;
import com.helpshift.network.response.Response;
import com.helpshift.network.response.ResponseParser;
import com.helpshift.network.util.HeaderUtil;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;
import com.helpshift.util.SchemaUtil;
import com.helpshift.util.StringUtil;
import com.helpshift.util.TimeUtil;
import java.io.UnsupportedEncodingException;
import java.net.MalformedURLException;
import java.net.URL;
import java.net.URLEncoder;
import java.security.GeneralSecurityException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.atomic.AtomicInteger;

/* JADX INFO: loaded from: classes.dex */
public class Request {
    private static final String TAG = "HS_Request";
    private static AtomicInteger sequenceGenerator = new AtomicInteger();
    private final Response.ErrorListener errorListener;
    private Response.Listener listener;
    public final int method;
    private Map<String, String> requestData;
    private ResponseParser responseParser;
    public final String url;
    private boolean responseDelivered = false;
    private Integer sequence = Integer.valueOf(sequenceGenerator.incrementAndGet());

    public interface Method {
        public static final int GET = 0;
        public static final int POST = 1;
    }

    protected NetworkError parseNetworkError(NetworkError networkError) {
        return networkError;
    }

    public <T> Request(int i, String str, Map<String, String> map, Response.Listener<T> listener, Response.ErrorListener errorListener, ResponseParser<T> responseParser) {
        this.method = i;
        this.url = sanitiseUrl(str);
        this.listener = listener;
        this.errorListener = errorListener;
        this.requestData = map;
        this.responseParser = responseParser;
    }

    public Map<String, String> getRequestData() {
        return this.requestData;
    }

    private String sanitiseUrl(String str) {
        if (str.startsWith("/")) {
            return str;
        }
        return "/" + str;
    }

    public String getMethodString() {
        switch (this.method) {
            case 0:
                return "GET";
            case 1:
                return "POST";
            default:
                return "";
        }
    }

    public int getSequence() {
        if (this.sequence == null) {
            throw new IllegalStateException("getSequence called before setSequence");
        }
        return this.sequence.intValue();
    }

    public Map<String, String> getHeaders() {
        Map<String, String> commonHeaders = HeaderUtil.getCommonHeaders();
        if (this.method == 0) {
            String etag = InfoModelFactory.getInstance().sdkInfoModel.getEtag(this.url);
            if (!TextUtils.isEmpty(etag)) {
                commonHeaders.put("If-None-Match", etag);
            }
        } else if (this.method == 1) {
            commonHeaders.put("Content-type", NetworkConstants.contentType);
        }
        return commonHeaders;
    }

    private String getApiUri() {
        return "/api/lib/3" + this.url;
    }

    public String getFullUri() throws InstallException {
        if (!InfoModelFactory.getInstance().appInfoModel.isInstalled()) {
            throw new InstallException("Install information missing");
        }
        return NetworkConstants.scheme + InfoModelFactory.getInstance().appInfoModel.domainName + getApiUri();
    }

    public URL getParsedURL() throws InstallException, MalformedURLException {
        String fullUri = getFullUri();
        if (this.method == 0) {
            fullUri = fullUri + "?" + encodeGetParameters(addAuth());
        }
        return new URL(fullUri);
    }

    private Map<String, String> addAuth() throws InstallException {
        HashMap map;
        String string;
        String apiUri = getApiUri();
        if (this.requestData != null) {
            map = new HashMap(this.requestData);
        } else {
            map = new HashMap();
        }
        if (!InfoModelFactory.getInstance().appInfoModel.isInstalled()) {
            throw new InstallException("appId Missing");
        }
        map.put("platform-id", InfoModelFactory.getInstance().appInfoModel.platformId);
        map.put("method", getMethodString());
        map.put(ShareConstants.MEDIA_URI, apiUri);
        String currentTimestamp = TimeUtil.getCurrentTimestamp();
        if (SchemaUtil.validateTimestamp(currentTimestamp)) {
            map.put("timestamp", currentTimestamp);
        }
        ArrayList<String> arrayList = new ArrayList(map.keySet());
        ArrayList arrayList2 = new ArrayList();
        Collections.sort(arrayList);
        for (String str : arrayList) {
            if (!str.equals("screenshot") && !str.equals("meta") && (string = StringUtil.toString(map.get(str))) != null) {
                arrayList2.add(str + "=" + string);
            }
        }
        try {
            String str2 = InfoModelFactory.getInstance().appInfoModel.apiKey;
            if (!InfoModelFactory.getInstance().appInfoModel.isInstalled()) {
                throw new InstallException("Install information missing");
            }
            map.put("signature", HelpshiftContext.getCoreApi().getCryptoDM().getSignature(TextUtils.join("&", arrayList2), str2));
            map.remove("method");
            map.remove(ShareConstants.MEDIA_URI);
            return map;
        } catch (GeneralSecurityException unused) {
        }
    }

    private String encodeGetParameters(Map<String, String> map) {
        ArrayList arrayList = new ArrayList();
        for (String str : new ArrayList(map.keySet())) {
            arrayList.add(str + "=" + Uri.encode(map.get(str)));
        }
        return TextUtils.join("&", arrayList);
    }

    private List<NameValuePair> encodePostParameters(Map<String, String> map) {
        ArrayList<String> arrayList = new ArrayList(map.keySet());
        ArrayList arrayList2 = new ArrayList(arrayList.size());
        for (String str : arrayList) {
            String string = StringUtil.toString(map.get(str));
            if (string != null) {
                arrayList2.add(new NameValuePair(str, string));
            }
        }
        return arrayList2;
    }

    public String getPOSTParametersQuery() throws InstallException {
        StringBuilder sb = new StringBuilder();
        boolean z = true;
        for (NameValuePair nameValuePair : encodePostParameters(addAuth())) {
            if (z) {
                z = false;
            } else {
                sb.append("&");
            }
            try {
                sb.append(URLEncoder.encode(nameValuePair.name, "UTF-8"));
                sb.append("=");
                sb.append(URLEncoder.encode(nameValuePair.value, "UTF-8"));
            } catch (UnsupportedEncodingException e) {
                HSLogger.w(TAG, "Exception Unsupported Encoding", e);
            }
        }
        return sb.toString();
    }

    public void markDelivered() {
        this.responseDelivered = true;
    }

    public boolean hasHadResponseDelivered() {
        return this.responseDelivered;
    }

    protected <T> Response<T> parseNetworkResponse(NetworkResponse networkResponse) {
        return this.responseParser.parseResponse(networkResponse);
    }

    public <T> void deliverResponse(T t) {
        this.listener.onResponse(t, Integer.valueOf(getSequence()));
    }

    public void deliverError(NetworkError networkError) {
        if (this.errorListener != null) {
            this.errorListener.onErrorResponse(networkError, Integer.valueOf(getSequence()));
        }
    }

    public boolean isDoOutput() {
        return this.method == 1;
    }

    public String toString() {
        return this.url + " " + TAG + "  " + this.sequence;
    }
}
