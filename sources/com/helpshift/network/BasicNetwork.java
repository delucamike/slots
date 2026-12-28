package com.helpshift.network;

import com.helpshift.common.domain.network.NetworkErrorCodes;
import com.helpshift.common.util.HSDateFormatSpec;
import com.helpshift.exceptions.InstallException;
import com.helpshift.model.InfoModelFactory;
import com.helpshift.network.errors.NetworkError;
import com.helpshift.network.request.Request;
import com.helpshift.network.response.NetworkResponse;
import com.helpshift.util.HSLogger;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.net.MalformedURLException;
import java.net.SocketTimeoutException;
import java.util.Map;
import java.util.TreeMap;

/* JADX INFO: loaded from: classes.dex */
public class BasicNetwork implements Network {
    private static final String TAG = "Helpshift_BasicNetwork";
    protected final HttpStack httpStack;

    public BasicNetwork(HttpStack httpStack) {
        this.httpStack = httpStack;
    }

    protected static Map<String, String> convertHeaders(Header[] headerArr) {
        TreeMap treeMap = new TreeMap(String.CASE_INSENSITIVE_ORDER);
        for (Header header : headerArr) {
            treeMap.put(header.name, header.value);
        }
        return treeMap;
    }

    @Override // com.helpshift.network.Network
    public NetworkResponse performRequest(Request request) throws Throwable {
        MalformedURLException e;
        HttpResponse httpResponsePerformRequest;
        byte[] bArrEntityToBytes;
        while (true) {
            HttpResponse httpResponse = null;
            try {
                try {
                    httpResponsePerformRequest = this.httpStack.performRequest(request);
                    try {
                        try {
                            int statusCode = httpResponsePerformRequest.getStatusLine().getStatusCode();
                            Map<String, String> mapConvertHeaders = convertHeaders(httpResponsePerformRequest.getAllHeaders());
                            if (mapConvertHeaders != null && mapConvertHeaders.containsKey("ETag")) {
                                InfoModelFactory.getInstance().sdkInfoModel.addEtag(mapConvertHeaders.get("ETag"), request.url);
                            }
                            if (statusCode == 304) {
                                NetworkResponse networkResponse = new NetworkResponse(HttpStatus.SC_NOT_MODIFIED, null, mapConvertHeaders, true, Integer.valueOf(request.getSequence()));
                                if (httpResponsePerformRequest != null && httpResponsePerformRequest.getHelpshiftSSLSocketFactory() != null) {
                                    httpResponsePerformRequest.getHelpshiftSSLSocketFactory().closeSockets();
                                }
                                return networkResponse;
                            }
                            if (httpResponsePerformRequest.getEntity() != null) {
                                bArrEntityToBytes = entityToBytes(httpResponsePerformRequest.getEntity());
                            } else {
                                if (request.method != 0) {
                                    throw new NetworkError(NetworkErrorCodes.CONTENT_NOT_FOUND);
                                }
                                bArrEntityToBytes = new byte[0];
                            }
                            byte[] bArr = bArrEntityToBytes;
                            if (statusCode >= 200 && statusCode <= 300) {
                                NetworkResponse networkResponse2 = new NetworkResponse(statusCode, bArr, mapConvertHeaders, false, Integer.valueOf(request.getSequence()));
                                if (httpResponsePerformRequest != null && httpResponsePerformRequest.getHelpshiftSSLSocketFactory() != null) {
                                    httpResponsePerformRequest.getHelpshiftSSLSocketFactory().closeSockets();
                                }
                                return networkResponse2;
                            }
                            if (statusCode == 422) {
                                if (mapConvertHeaders != null) {
                                    for (Map.Entry<String, String> entry : mapConvertHeaders.entrySet()) {
                                        if (entry.getKey().equals("HS-UEpoch")) {
                                            InfoModelFactory.getInstance().sdkInfoModel.setServerTimeDelta(Float.valueOf(HSDateFormatSpec.calculateTimeDelta(entry.getValue())));
                                            break;
                                        }
                                    }
                                }
                                throw new NetworkError(NetworkErrorCodes.TIMESTAMP_MISMATCH);
                            }
                            if (statusCode == 413) {
                                throw new NetworkError(NetworkErrorCodes.ENTITY_TOO_LARGE);
                            }
                            if (statusCode == 403 || statusCode == 401) {
                                throw new NetworkError(NetworkErrorCodes.UNAUTHORIZED_ACCESS);
                            }
                            if (statusCode >= 400 && statusCode < 500) {
                                throw new NetworkError(Integer.valueOf(statusCode));
                            }
                            if (statusCode >= 500) {
                                throw new NetworkError(NetworkErrorCodes.SERVER_ERROR);
                            }
                            if (httpResponsePerformRequest != null && httpResponsePerformRequest.getHelpshiftSSLSocketFactory() != null) {
                                httpResponsePerformRequest.getHelpshiftSSLSocketFactory().closeSockets();
                            }
                        } catch (Throwable th) {
                            th = th;
                            if (httpResponsePerformRequest != null && httpResponsePerformRequest.getHelpshiftSSLSocketFactory() != null) {
                                httpResponsePerformRequest.getHelpshiftSSLSocketFactory().closeSockets();
                            }
                            throw th;
                        }
                    } catch (InstallException e2) {
                        e = e2;
                        throw new NetworkError(e);
                    } catch (MalformedURLException e3) {
                        e = e3;
                        throw new NetworkError("Bad URL " + request.url, e);
                    } catch (SocketTimeoutException unused) {
                        throw new NetworkError(NetworkErrorCodes.REQUEST_TIMEOUT);
                    } catch (IOException e4) {
                        e = e4;
                        httpResponse = httpResponsePerformRequest;
                        if (httpResponse == null) {
                            throw new NetworkError(NetworkErrorCodes.NO_CONNECTION, e.getMessage());
                        }
                        throw new NetworkError(e);
                    } catch (SecurityException unused2) {
                        throw new NetworkError(NetworkErrorCodes.NO_CONNECTION);
                    }
                } catch (Throwable th2) {
                    th = th2;
                    httpResponsePerformRequest = null;
                }
            } catch (InstallException e5) {
                e = e5;
            } catch (SecurityException unused3) {
            } catch (MalformedURLException e6) {
                e = e6;
            } catch (SocketTimeoutException unused4) {
            } catch (IOException e7) {
                e = e7;
            }
        }
    }

    protected byte[] entityToBytes(HttpEntity httpEntity) throws IOException, NetworkError {
        ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
        try {
            InputStream inputStream = httpEntity.content;
            if (inputStream == null) {
                throw new NetworkError(NetworkErrorCodes.SERVER_ERROR);
            }
            byte[] bArr = new byte[8192];
            while (true) {
                int i = inputStream.read(bArr);
                if (i == -1) {
                    break;
                }
                byteArrayOutputStream.write(bArr, 0, i);
            }
            byte[] byteArray = byteArrayOutputStream.toByteArray();
            try {
                httpEntity.consumeContent();
            } catch (IOException e) {
                HSLogger.w(TAG, "Error occurred when calling consumingContent", e);
            }
            byteArrayOutputStream.close();
            return byteArray;
        } catch (Throwable th) {
            try {
                httpEntity.consumeContent();
            } catch (IOException e2) {
                HSLogger.w(TAG, "Error occurred when calling consumingContent", e2);
            }
            byteArrayOutputStream.close();
            throw th;
        }
    }
}
