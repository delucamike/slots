package com.helpshift.common.platform;

import android.os.Build;
import com.helpshift.android.commons.downloader.HelpshiftSSLSocketFactory;
import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.network.NetworkConstants;
import com.helpshift.common.exception.NetworkException;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.common.platform.network.HTTPTransport;
import com.helpshift.common.platform.network.KeyValuePair;
import com.helpshift.common.platform.network.Method;
import com.helpshift.common.platform.network.POSTRequest;
import com.helpshift.common.platform.network.PUTRequest;
import com.helpshift.common.platform.network.Request;
import com.helpshift.common.platform.network.Response;
import com.helpshift.common.platform.network.UploadRequest;
import com.helpshift.util.HSLogger;
import com.helpshift.util.IOUtils;
import java.io.BufferedInputStream;
import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.Closeable;
import java.io.DataOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.net.HttpURLConnection;
import java.net.SocketException;
import java.net.URL;
import java.net.UnknownHostException;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.zip.GZIPInputStream;
import javax.net.ssl.HttpsURLConnection;
import javax.net.ssl.SSLHandshakeException;
import javax.net.ssl.SSLPeerUnverifiedException;
import javax.net.ssl.SSLSocketFactory;

/* JADX INFO: loaded from: classes.dex */
public class AndroidHTTPTransport implements HTTPTransport {
    private static final String TAG = "Helpshift_HTTPTrnsport";

    @Override // com.helpshift.common.platform.network.HTTPTransport
    public Response makeRequest(Request request) {
        if (request instanceof UploadRequest) {
            return upload((UploadRequest) request);
        }
        return makeNetworkRequest(request);
    }

    /* JADX WARN: Code duplicated, block: B:135:0x023a A[Catch: Exception -> 0x0246, TryCatch #24 {Exception -> 0x0246, blocks: (B:133:0x0236, B:135:0x023a, B:137:0x0242), top: B:151:0x0236 }] */
    /* JADX WARN: Code duplicated, block: B:137:0x0242 A[Catch: Exception -> 0x0246, TRY_LEAVE, TryCatch #24 {Exception -> 0x0246, blocks: (B:133:0x0236, B:135:0x023a, B:137:0x0242), top: B:151:0x0236 }] */
    private Response makeNetworkRequest(Request request) throws Throwable {
        HttpURLConnection httpURLConnection;
        OutputStream outputStream;
        String str;
        InputStream inputStream = null;
        try {
            try {
                try {
                    if ("https://".equals(NetworkConstants.scheme)) {
                        httpURLConnection = (HttpsURLConnection) new URL(request.url).openConnection();
                        try {
                            try {
                                fixSSLSocketProtocols((HttpsURLConnection) httpURLConnection);
                            } catch (SecurityException | SocketException e) {
                                e = e;
                                NetworkException networkException = NetworkException.NO_CONNECTION;
                                networkException.route = request.url;
                                throw RootAPIException.wrap(e, networkException, "Network error");
                            }
                        } catch (UnknownHostException e2) {
                            e = e2;
                            NetworkException networkException2 = NetworkException.UNKNOWN_HOST;
                            networkException2.route = request.url;
                            throw RootAPIException.wrap(e, networkException2, "Network error");
                        } catch (SSLHandshakeException e3) {
                            e = e3;
                            NetworkException networkException3 = NetworkException.SSL_HANDSHAKE;
                            networkException3.route = request.url;
                            throw RootAPIException.wrap(e, networkException3, "Network error");
                        } catch (SSLPeerUnverifiedException e4) {
                            e = e4;
                            NetworkException networkException4 = NetworkException.SSL_PEER_UNVERIFIED;
                            networkException4.route = request.url;
                            throw RootAPIException.wrap(e, networkException4, "Network error");
                        } catch (IOException e5) {
                            e = e5;
                            NetworkException networkException5 = NetworkException.GENERIC;
                            networkException5.route = request.url;
                            throw RootAPIException.wrap(e, networkException5, "Network error");
                        } catch (Throwable th) {
                            th = th;
                            outputStream = null;
                            IOUtils.closeQuitely(inputStream);
                            IOUtils.closeQuitely(outputStream);
                            try {
                                if (httpURLConnection instanceof HttpsURLConnection) {
                                    closeHelpshiftSSLSocketFactorySockets((HttpsURLConnection) httpURLConnection);
                                }
                                if (httpURLConnection != null) {
                                    httpURLConnection.disconnect();
                                }
                            } catch (Exception e6) {
                                HSLogger.e(TAG, "Error in finally closing resources", e6);
                            }
                            throw th;
                        }
                    } else {
                        httpURLConnection = (HttpURLConnection) new URL(request.url).openConnection();
                    }
                    httpURLConnection.setRequestMethod(request.method.name());
                    httpURLConnection.setConnectTimeout(request.timeout);
                    for (KeyValuePair keyValuePair : request.headers) {
                        httpURLConnection.setRequestProperty(keyValuePair.key, keyValuePair.value);
                    }
                    if (request.method == Method.POST || request.method == Method.PUT) {
                        if (request.method == Method.PUT) {
                            str = ((PUTRequest) request).query;
                        } else {
                            str = ((POSTRequest) request).query;
                        }
                        httpURLConnection.setDoOutput(true);
                        outputStream = httpURLConnection.getOutputStream();
                        try {
                            try {
                                BufferedWriter bufferedWriter = new BufferedWriter(new OutputStreamWriter(outputStream, "UTF-8"));
                                bufferedWriter.write(str);
                                bufferedWriter.flush();
                                bufferedWriter.close();
                                outputStream.flush();
                            } catch (SecurityException | SocketException e7) {
                                e = e7;
                                NetworkException networkException6 = NetworkException.NO_CONNECTION;
                                networkException6.route = request.url;
                                throw RootAPIException.wrap(e, networkException6, "Network error");
                            }
                        } catch (UnknownHostException e8) {
                            e = e8;
                            NetworkException networkException7 = NetworkException.UNKNOWN_HOST;
                            networkException7.route = request.url;
                            throw RootAPIException.wrap(e, networkException7, "Network error");
                        } catch (SSLHandshakeException e9) {
                            e = e9;
                            NetworkException networkException8 = NetworkException.SSL_HANDSHAKE;
                            networkException8.route = request.url;
                            throw RootAPIException.wrap(e, networkException8, "Network error");
                        } catch (SSLPeerUnverifiedException e10) {
                            e = e10;
                            NetworkException networkException9 = NetworkException.SSL_PEER_UNVERIFIED;
                            networkException9.route = request.url;
                            throw RootAPIException.wrap(e, networkException9, "Network error");
                        } catch (IOException e11) {
                            e = e11;
                            NetworkException networkException10 = NetworkException.GENERIC;
                            networkException10.route = request.url;
                            throw RootAPIException.wrap(e, networkException10, "Network error");
                        } catch (Throwable th2) {
                            th = th2;
                            IOUtils.closeQuitely(inputStream);
                            IOUtils.closeQuitely(outputStream);
                            if (httpURLConnection instanceof HttpsURLConnection) {
                                closeHelpshiftSSLSocketFactorySockets((HttpsURLConnection) httpURLConnection);
                            }
                            if (httpURLConnection != null) {
                                httpURLConnection.disconnect();
                            }
                            throw th;
                        }
                    } else {
                        outputStream = null;
                    }
                    int responseCode = httpURLConnection.getResponseCode();
                    ArrayList arrayList = new ArrayList();
                    Map<String, List<String>> headerFields = httpURLConnection.getHeaderFields();
                    for (String str2 : headerFields.keySet()) {
                        if (!StringUtils.isEmpty(str2)) {
                            arrayList.add(new KeyValuePair(str2, headerFields.get(str2).get(0)));
                        }
                    }
                    if (responseCode >= 200 && responseCode < 300) {
                        BufferedInputStream bufferedInputStream = new BufferedInputStream(httpURLConnection.getInputStream());
                        List<String> list = headerFields.get("Content-Encoding");
                        InputStream gZIPInputStream = (list == null || list.size() <= 0 || !list.get(0).equals("gzip")) ? bufferedInputStream : new GZIPInputStream(bufferedInputStream);
                        String inputStream2 = readInputStream(gZIPInputStream);
                        gZIPInputStream.close();
                        Response response = new Response(responseCode, inputStream2, arrayList);
                        IOUtils.closeQuitely(null);
                        IOUtils.closeQuitely(outputStream);
                        try {
                            if (httpURLConnection instanceof HttpsURLConnection) {
                                closeHelpshiftSSLSocketFactorySockets((HttpsURLConnection) httpURLConnection);
                            }
                            if (httpURLConnection != null) {
                                httpURLConnection.disconnect();
                            }
                        } catch (Exception e12) {
                            HSLogger.e(TAG, "Error in finally closing resources", e12);
                        }
                        return response;
                    }
                    HSLogger.d(TAG, "Api : " + request.url + " \t Status : " + responseCode + "\t Thread : " + Thread.currentThread().getName());
                    InputStream errorStream = httpURLConnection.getErrorStream();
                    try {
                        Response response2 = new Response(responseCode, readInputStream(errorStream), arrayList);
                        IOUtils.closeQuitely(errorStream);
                        IOUtils.closeQuitely(outputStream);
                        try {
                            if (httpURLConnection instanceof HttpsURLConnection) {
                                closeHelpshiftSSLSocketFactorySockets((HttpsURLConnection) httpURLConnection);
                            }
                            if (httpURLConnection != null) {
                                httpURLConnection.disconnect();
                            }
                        } catch (Exception e13) {
                            HSLogger.e(TAG, "Error in finally closing resources", e13);
                        }
                        return response2;
                    } catch (SecurityException | SocketException e14) {
                        e = e14;
                        NetworkException networkException11 = NetworkException.NO_CONNECTION;
                        networkException11.route = request.url;
                        throw RootAPIException.wrap(e, networkException11, "Network error");
                    } catch (UnknownHostException e15) {
                        e = e15;
                        NetworkException networkException12 = NetworkException.UNKNOWN_HOST;
                        networkException12.route = request.url;
                        throw RootAPIException.wrap(e, networkException12, "Network error");
                    } catch (SSLHandshakeException e16) {
                        e = e16;
                        NetworkException networkException13 = NetworkException.SSL_HANDSHAKE;
                        networkException13.route = request.url;
                        throw RootAPIException.wrap(e, networkException13, "Network error");
                    } catch (SSLPeerUnverifiedException e17) {
                        e = e17;
                        NetworkException networkException14 = NetworkException.SSL_PEER_UNVERIFIED;
                        networkException14.route = request.url;
                        throw RootAPIException.wrap(e, networkException14, "Network error");
                    } catch (IOException e18) {
                        e = e18;
                        NetworkException networkException15 = NetworkException.GENERIC;
                        networkException15.route = request.url;
                        throw RootAPIException.wrap(e, networkException15, "Network error");
                    } catch (Throwable th3) {
                        th = th3;
                        inputStream = errorStream;
                        IOUtils.closeQuitely(inputStream);
                        IOUtils.closeQuitely(outputStream);
                        if (httpURLConnection instanceof HttpsURLConnection) {
                            closeHelpshiftSSLSocketFactorySockets((HttpsURLConnection) httpURLConnection);
                        }
                        if (httpURLConnection != null) {
                            httpURLConnection.disconnect();
                        }
                        throw th;
                    }
                } catch (SecurityException | SocketException e19) {
                    e = e19;
                }
            } catch (UnknownHostException e20) {
                e = e20;
            } catch (SSLHandshakeException e21) {
                e = e21;
            } catch (SSLPeerUnverifiedException e22) {
                e = e22;
            } catch (IOException e23) {
                e = e23;
            } catch (Throwable th4) {
                th = th4;
                httpURLConnection = null;
                outputStream = null;
            }
        } catch (Throwable th5) {
            th = th5;
            httpURLConnection = null;
        }
    }

    private String readInputStream(InputStream inputStream) throws IOException {
        if (inputStream == null) {
            return null;
        }
        InputStreamReader inputStreamReader = new InputStreamReader(inputStream);
        BufferedReader bufferedReader = new BufferedReader(inputStreamReader);
        StringBuilder sb = new StringBuilder();
        while (true) {
            String line = bufferedReader.readLine();
            if (line != null) {
                sb.append(line);
            } else {
                inputStreamReader.close();
                return sb.toString();
            }
        }
    }

    private void fixSSLSocketProtocols(HttpsURLConnection httpsURLConnection) {
        if (Build.VERSION.SDK_INT < 16 || Build.VERSION.SDK_INT > 19) {
            return;
        }
        ArrayList arrayList = new ArrayList();
        arrayList.add("TLSv1.2");
        ArrayList arrayList2 = new ArrayList();
        arrayList2.add("SSLv3");
        httpsURLConnection.setSSLSocketFactory(new HelpshiftSSLSocketFactory(httpsURLConnection.getSSLSocketFactory(), arrayList, arrayList2));
    }

    private void closeHelpshiftSSLSocketFactorySockets(HttpsURLConnection httpsURLConnection) {
        if (Build.VERSION.SDK_INT < 16 || Build.VERSION.SDK_INT > 19 || httpsURLConnection == null) {
            return;
        }
        SSLSocketFactory sSLSocketFactory = httpsURLConnection.getSSLSocketFactory();
        if (sSLSocketFactory instanceof HelpshiftSSLSocketFactory) {
            ((HelpshiftSSLSocketFactory) sSLSocketFactory).closeSockets();
        }
    }

    private boolean isInvalidKeyForHeader(String str) {
        return "screenshot".equals(str) || "originalFileName".equals(str);
    }

    /* JADX WARN: Code duplicated, block: B:146:0x0310 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    private Response upload(UploadRequest uploadRequest) throws Throwable {
        HttpURLConnection httpURLConnection;
        InputStream inputStream;
        Closeable closeable;
        String inputStream2;
        FileInputStream fileInputStream = null;
        try {
            try {
                try {
                    URL url = new URL(uploadRequest.url);
                    if ("https://".equals(NetworkConstants.scheme)) {
                        httpURLConnection = (HttpsURLConnection) url.openConnection();
                        try {
                            try {
                                fixSSLSocketProtocols((HttpsURLConnection) httpURLConnection);
                            } catch (SecurityException | SocketException e) {
                                e = e;
                                NetworkException networkException = NetworkException.NO_CONNECTION;
                                networkException.route = uploadRequest.url;
                                throw RootAPIException.wrap(e, networkException, "Upload error");
                            }
                        } catch (UnknownHostException e2) {
                            e = e2;
                            NetworkException networkException2 = NetworkException.UNKNOWN_HOST;
                            networkException2.route = uploadRequest.url;
                            throw RootAPIException.wrap(e, networkException2, "Upload error");
                        } catch (SSLHandshakeException e3) {
                            e = e3;
                            NetworkException networkException3 = NetworkException.SSL_HANDSHAKE;
                            networkException3.route = uploadRequest.url;
                            throw RootAPIException.wrap(e, networkException3, "Upload error");
                        } catch (SSLPeerUnverifiedException e4) {
                            e = e4;
                            NetworkException networkException4 = NetworkException.SSL_PEER_UNVERIFIED;
                            networkException4.route = uploadRequest.url;
                            throw RootAPIException.wrap(e, networkException4, "Upload error");
                        } catch (Exception e5) {
                            e = e5;
                            NetworkException networkException5 = NetworkException.GENERIC;
                            networkException5.route = uploadRequest.url;
                            throw RootAPIException.wrap(e, networkException5, "Upload error");
                        } catch (Throwable th) {
                            th = th;
                            inputStream = null;
                            closeable = inputStream;
                            IOUtils.closeQuitely(fileInputStream);
                            IOUtils.closeQuitely(closeable);
                            IOUtils.closeQuitely(inputStream);
                            if (httpURLConnection != null) {
                                try {
                                    httpURLConnection.disconnect();
                                } catch (Exception e6) {
                                    HSLogger.e(TAG, "Error in finally closing resources", e6);
                                }
                            }
                            throw th;
                        }
                    } else {
                        httpURLConnection = (HttpURLConnection) url.openConnection();
                    }
                    httpURLConnection.setDoInput(true);
                    httpURLConnection.setDoOutput(true);
                    httpURLConnection.setUseCaches(false);
                    httpURLConnection.setRequestMethod(uploadRequest.method.name());
                    httpURLConnection.setConnectTimeout(uploadRequest.timeout);
                    httpURLConnection.setReadTimeout(uploadRequest.timeout);
                    for (KeyValuePair keyValuePair : uploadRequest.headers) {
                        httpURLConnection.setRequestProperty(keyValuePair.key, keyValuePair.value);
                    }
                    DataOutputStream dataOutputStream = new DataOutputStream(httpURLConnection.getOutputStream());
                    try {
                        dataOutputStream.writeBytes("--" + UploadRequest.BOUNDARY + "\r\n");
                        Map<String, String> map = uploadRequest.data;
                        for (Map.Entry<String, String> entry : map.entrySet()) {
                            String key = entry.getKey();
                            if (!isInvalidKeyForHeader(key)) {
                                String value = entry.getValue();
                                dataOutputStream.writeBytes("Content-Disposition: form-data; name=\"" + key + "\"; \r\n");
                                StringBuilder sb = new StringBuilder();
                                sb.append("Content-Type: text/plain;charset=UTF-8");
                                sb.append("\r\n");
                                dataOutputStream.writeBytes(sb.toString());
                                dataOutputStream.writeBytes("Content-Length: " + value.length() + "\r\n");
                                dataOutputStream.writeBytes("\r\n");
                                dataOutputStream.writeBytes(value + "\r\n");
                                dataOutputStream.writeBytes("--" + UploadRequest.BOUNDARY + "\r\n");
                            }
                        }
                        File file = new File(map.get("screenshot"));
                        String name = map.get("originalFileName");
                        if (name == null) {
                            name = file.getName();
                        }
                        FileInputStream fileInputStream2 = new FileInputStream(file);
                        try {
                            try {
                                dataOutputStream.writeBytes("--" + UploadRequest.BOUNDARY + "\r\n");
                                dataOutputStream.writeBytes("Content-Disposition: form-data; name=\"screenshot\"; filename=\"" + name + "\"\r\n");
                                StringBuilder sb2 = new StringBuilder();
                                sb2.append("Content-Type: ");
                                sb2.append(uploadRequest.mimeType);
                                sb2.append("\r\n");
                                dataOutputStream.writeBytes(sb2.toString());
                                dataOutputStream.writeBytes("Content-Length: " + file.length() + "\r\n");
                                dataOutputStream.writeBytes("\r\n");
                                int iMin = Math.min(fileInputStream2.available(), 1048576);
                                byte[] bArr = new byte[iMin];
                                int i = fileInputStream2.read(bArr, 0, iMin);
                                while (i > 0) {
                                    dataOutputStream.write(bArr, 0, iMin);
                                    iMin = Math.min(fileInputStream2.available(), 1048576);
                                    i = fileInputStream2.read(bArr, 0, iMin);
                                }
                                dataOutputStream.writeBytes("\r\n");
                                dataOutputStream.writeBytes("--" + UploadRequest.BOUNDARY + "--\r\n");
                                dataOutputStream.flush();
                                int responseCode = httpURLConnection.getResponseCode();
                                if (responseCode >= 200 && responseCode < 300) {
                                    inputStream = httpURLConnection.getInputStream();
                                    if (inputStream != null) {
                                        try {
                                            inputStream2 = readInputStream(inputStream);
                                        } catch (SecurityException | SocketException e7) {
                                            e = e7;
                                            NetworkException networkException6 = NetworkException.NO_CONNECTION;
                                            networkException6.route = uploadRequest.url;
                                            throw RootAPIException.wrap(e, networkException6, "Upload error");
                                        } catch (UnknownHostException e8) {
                                            e = e8;
                                            NetworkException networkException7 = NetworkException.UNKNOWN_HOST;
                                            networkException7.route = uploadRequest.url;
                                            throw RootAPIException.wrap(e, networkException7, "Upload error");
                                        } catch (SSLHandshakeException e9) {
                                            e = e9;
                                            NetworkException networkException8 = NetworkException.SSL_HANDSHAKE;
                                            networkException8.route = uploadRequest.url;
                                            throw RootAPIException.wrap(e, networkException8, "Upload error");
                                        } catch (SSLPeerUnverifiedException e10) {
                                            e = e10;
                                            NetworkException networkException9 = NetworkException.SSL_PEER_UNVERIFIED;
                                            networkException9.route = uploadRequest.url;
                                            throw RootAPIException.wrap(e, networkException9, "Upload error");
                                        } catch (Exception e11) {
                                            e = e11;
                                            NetworkException networkException10 = NetworkException.GENERIC;
                                            networkException10.route = uploadRequest.url;
                                            throw RootAPIException.wrap(e, networkException10, "Upload error");
                                        } catch (Throwable th2) {
                                            th = th2;
                                            fileInputStream = fileInputStream2;
                                            closeable = dataOutputStream;
                                            IOUtils.closeQuitely(fileInputStream);
                                            IOUtils.closeQuitely(closeable);
                                            IOUtils.closeQuitely(inputStream);
                                            if (httpURLConnection != null) {
                                                httpURLConnection.disconnect();
                                            }
                                            throw th;
                                        }
                                    } else {
                                        inputStream2 = null;
                                    }
                                    Response response = new Response(responseCode, inputStream2, null);
                                    IOUtils.closeQuitely(fileInputStream2);
                                    IOUtils.closeQuitely(dataOutputStream);
                                    IOUtils.closeQuitely(inputStream);
                                    if (httpURLConnection != null) {
                                        try {
                                            httpURLConnection.disconnect();
                                        } catch (Exception e12) {
                                            HSLogger.e(TAG, "Error in finally closing resources", e12);
                                        }
                                    }
                                    return response;
                                }
                                Response response2 = new Response(responseCode, null, null);
                                IOUtils.closeQuitely(fileInputStream2);
                                IOUtils.closeQuitely(dataOutputStream);
                                IOUtils.closeQuitely(null);
                                if (httpURLConnection != null) {
                                    try {
                                        httpURLConnection.disconnect();
                                    } catch (Exception e13) {
                                        HSLogger.e(TAG, "Error in finally closing resources", e13);
                                    }
                                }
                                return response2;
                            } catch (SecurityException | SocketException e14) {
                                e = e14;
                            }
                        } catch (UnknownHostException e15) {
                            e = e15;
                        } catch (SSLHandshakeException e16) {
                            e = e16;
                        } catch (SSLPeerUnverifiedException e17) {
                            e = e17;
                        } catch (Exception e18) {
                            e = e18;
                        } catch (Throwable th3) {
                            th = th3;
                            inputStream = null;
                        }
                    } catch (SecurityException | SocketException e19) {
                        e = e19;
                    } catch (UnknownHostException e20) {
                        e = e20;
                    } catch (SSLHandshakeException e21) {
                        e = e21;
                    } catch (SSLPeerUnverifiedException e22) {
                        e = e22;
                    } catch (Exception e23) {
                        e = e23;
                    } catch (Throwable th4) {
                        th = th4;
                        inputStream = null;
                        closeable = dataOutputStream;
                        IOUtils.closeQuitely(fileInputStream);
                        IOUtils.closeQuitely(closeable);
                        IOUtils.closeQuitely(inputStream);
                        if (httpURLConnection != null) {
                            httpURLConnection.disconnect();
                        }
                        throw th;
                    }
                } catch (Throwable th5) {
                    th = th5;
                    httpURLConnection = null;
                }
            } catch (SecurityException | SocketException e24) {
                e = e24;
            }
        } catch (UnknownHostException e25) {
            e = e25;
        } catch (SSLHandshakeException e26) {
            e = e26;
        } catch (SSLPeerUnverifiedException e27) {
            e = e27;
        } catch (Exception e28) {
            e = e28;
        } catch (Throwable th6) {
            th = th6;
            httpURLConnection = null;
            inputStream = null;
        }
    }
}
