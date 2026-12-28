package com.helpshift.common.domain.network;

import com.helpshift.common.platform.Platform;
import com.helpshift.common.platform.network.KeyValuePair;
import com.helpshift.common.platform.network.NetworkRequestDAO;
import com.helpshift.common.platform.network.RequestData;
import com.helpshift.common.platform.network.Response;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public class ETagNetwork implements Network {
    private final Network network;
    private final NetworkRequestDAO networkRequestDAO;
    private final String route;

    public ETagNetwork(Network network, Platform platform, String str) {
        this.network = network;
        this.networkRequestDAO = platform.getNetworkRequestDAO();
        this.route = str;
    }

    @Override // com.helpshift.common.domain.network.Network
    public Response makeRequest(RequestData requestData) {
        String headerValue;
        Response responseMakeRequest = this.network.makeRequest(requestData);
        int i = responseMakeRequest.status;
        if (i >= 200 && i < 300 && (headerValue = getHeaderValue(responseMakeRequest.headers, "ETag")) != null) {
            this.networkRequestDAO.storeETag(this.route, headerValue);
        }
        return responseMakeRequest;
    }

    private String getHeaderValue(List<KeyValuePair> list, String str) {
        for (KeyValuePair keyValuePair : list) {
            if (keyValuePair.key != null && keyValuePair.key.equals(str)) {
                return keyValuePair.value;
            }
        }
        return null;
    }
}
