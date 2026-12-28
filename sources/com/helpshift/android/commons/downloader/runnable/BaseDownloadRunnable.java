package com.helpshift.android.commons.downloader.runnable;

import android.os.Build;
import android.os.Process;
import com.facebook.appevents.AppEventsConstants;
import com.facebook.share.internal.ShareConstants;
import com.helpshift.android.commons.downloader.HelpshiftSSLSocketFactory;
import com.helpshift.android.commons.downloader.contracts.DownloadRequestedFileInfo;
import com.helpshift.android.commons.downloader.contracts.NetworkAuthDataFetcher;
import com.helpshift.android.commons.downloader.contracts.OnDownloadFinishListener;
import com.helpshift.android.commons.downloader.contracts.OnProgressChangedListener;
import com.helpshift.logger.logmodels.LogExtrasModelProvider;
import com.helpshift.util.HSLogger;
import java.io.Closeable;
import java.io.FileNotFoundException;
import java.io.IOException;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.MalformedURLException;
import java.net.URI;
import java.net.URISyntaxException;
import java.net.URL;
import java.security.GeneralSecurityException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.zip.GZIPInputStream;
import javax.net.ssl.HttpsURLConnection;

/* JADX INFO: loaded from: classes.dex */
public abstract class BaseDownloadRunnable implements Runnable {
    protected static final String DOWNLOAD_MANAGER_DB_KEY = "kDownloadManagerCachedFiles";
    private static final String TAG = "Helpshift_DownloadRun";
    private NetworkAuthDataFetcher networkAuthDataFetcher;
    private OnDownloadFinishListener onDownloadFinishListener;
    private OnProgressChangedListener onProgressChangedListener;
    protected DownloadRequestedFileInfo requestInfo;

    protected abstract void clearCache();

    protected abstract long getAlreadyDownloadedBytes() throws FileNotFoundException;

    protected abstract boolean isGzipSupported();

    protected abstract void processHttpResponse(InputStream inputStream, int i) throws IOException;

    BaseDownloadRunnable(DownloadRequestedFileInfo downloadRequestedFileInfo, NetworkAuthDataFetcher networkAuthDataFetcher, OnProgressChangedListener onProgressChangedListener, OnDownloadFinishListener onDownloadFinishListener) {
        this.requestInfo = downloadRequestedFileInfo;
        this.networkAuthDataFetcher = networkAuthDataFetcher;
        this.onProgressChangedListener = onProgressChangedListener;
        this.onDownloadFinishListener = onDownloadFinishListener;
    }

    @Override // java.lang.Runnable
    public void run() throws Throwable {
        HttpURLConnection httpURLConnection;
        HSLogger.d(TAG, "Starting download : " + this.requestInfo.url);
        Process.setThreadPriority(10);
        try {
            try {
                if (Thread.interrupted()) {
                    throw new InterruptedException();
                }
                URL urlBuildUrl = buildUrl();
                if ("https".equals(urlBuildUrl.getProtocol())) {
                    httpURLConnection = (HttpsURLConnection) urlBuildUrl.openConnection();
                    fixSSLSocketProtocols((HttpsURLConnection) httpURLConnection);
                } else {
                    httpURLConnection = (HttpURLConnection) urlBuildUrl.openConnection();
                }
                httpURLConnection.setInstanceFollowRedirects(true);
                InputStream inputStream = null;
                try {
                    try {
                        httpURLConnection.setRequestProperty("Range", "bytes=" + getAlreadyDownloadedBytes() + "-");
                        if (httpURLConnection.getResponseCode() == 416) {
                            clearCache();
                            throw new IOException("Requested Range Not Satisfiable, failed with 416 status");
                        }
                        InputStream inputStream2 = httpURLConnection.getInputStream();
                        try {
                            if (isGzipSupported()) {
                                for (Map.Entry<String, List<String>> entry : httpURLConnection.getHeaderFields().entrySet()) {
                                    if (entry.getKey() != null && entry.getKey().equals("Content-Encoding") && entry.getValue().get(0).equalsIgnoreCase("gzip")) {
                                        inputStream2 = new GZIPInputStream(inputStream2);
                                    }
                                }
                            }
                            InputStream inputStream3 = inputStream2;
                            processHttpResponse(inputStream3, httpURLConnection.getContentLength());
                            Thread.interrupted();
                            if (inputStream3 != null) {
                                try {
                                    inputStream3.close();
                                } catch (IOException e) {
                                    notifyDownloadFinish(false, e);
                                    HSLogger.e(TAG, "Exception in closing download response", e, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
                                }
                            }
                        } catch (IOException e2) {
                            InputStream inputStream4 = inputStream2;
                            e = e2;
                            inputStream = inputStream4;
                            notifyDownloadFinish(false, e);
                            HSLogger.e(TAG, "Exception in download", e, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
                            if (inputStream != null) {
                                try {
                                    inputStream.close();
                                } catch (IOException e3) {
                                    notifyDownloadFinish(false, e3);
                                    HSLogger.e(TAG, "Exception in closing download response", e3, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
                                }
                            }
                        } catch (Throwable th) {
                            InputStream inputStream5 = inputStream2;
                            th = th;
                            inputStream = inputStream5;
                            if (inputStream != null) {
                                try {
                                    inputStream.close();
                                } catch (IOException e4) {
                                    notifyDownloadFinish(false, e4);
                                    HSLogger.e(TAG, "Exception in closing download response", e4, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
                                }
                            }
                            httpURLConnection.disconnect();
                            throw th;
                        }
                        httpURLConnection.disconnect();
                    } catch (Throwable th2) {
                        th = th2;
                    }
                } catch (IOException e5) {
                    e = e5;
                }
            } catch (IOException e6) {
                notifyDownloadFinish(false, e6);
                HSLogger.e(TAG, "Exception IO", e6, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
            }
        } catch (InterruptedException e7) {
            notifyDownloadFinish(false, e7);
            HSLogger.e(TAG, "Exception Interrupted", e7, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
            Thread.currentThread().interrupt();
        } catch (MalformedURLException e8) {
            notifyDownloadFinish(false, e8);
            HSLogger.e(TAG, "MalformedURLException", e8, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
        } catch (GeneralSecurityException e9) {
            notifyDownloadFinish(false, e9);
            HSLogger.e(TAG, "GeneralSecurityException", e9, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
        } catch (Exception e10) {
            notifyDownloadFinish(false, e10);
            HSLogger.e(TAG, "Unknown Exception", e10, LogExtrasModelProvider.fromString("route", this.requestInfo.url));
        }
    }

    private URL buildUrl() throws GeneralSecurityException, MalformedURLException, URISyntaxException {
        URI uri;
        if (this.requestInfo.isSecured) {
            URI uri2 = new URI(this.requestInfo.url);
            String path = uri2.getPath();
            Map<String, String> queryMap = getQueryMap(uri2.getQuery());
            queryMap.put("v", AppEventsConstants.EVENT_PARAM_VALUE_YES);
            queryMap.put(ShareConstants.MEDIA_URI, path);
            Map<String, String> authData = this.networkAuthDataFetcher.getAuthData(queryMap);
            ArrayList arrayList = new ArrayList();
            for (Map.Entry<String, String> entry : authData.entrySet()) {
                arrayList.add(entry.getKey() + "=" + entry.getValue());
            }
            uri = new URI(uri2.getScheme(), uri2.getAuthority(), uri2.getPath(), join("&", arrayList), null);
        } else {
            uri = new URI(this.requestInfo.url);
        }
        return new URL(uri.toASCIIString());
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

    private Map<String, String> getQueryMap(String str) {
        String[] strArrSplit = str.split("&");
        HashMap map = new HashMap();
        for (String str2 : strArrSplit) {
            String[] strArrSplit2 = str2.split("=");
            if (strArrSplit2.length == 2) {
                map.put(strArrSplit2[0], strArrSplit2[1]);
            }
        }
        return map;
    }

    private String join(CharSequence charSequence, Iterable iterable) {
        if (iterable == null) {
            return null;
        }
        StringBuilder sb = new StringBuilder();
        boolean z = true;
        for (Object obj : iterable) {
            if (z) {
                z = false;
            } else {
                sb.append(charSequence);
            }
            sb.append(obj);
        }
        return sb.toString();
    }

    void closeFileStream(Closeable closeable) throws IOException {
        if (closeable != null) {
            closeable.close();
        }
    }

    void notifyProgressChange(int i) {
        if (this.onProgressChangedListener != null) {
            this.onProgressChangedListener.onProgressChanged(this.requestInfo.url, i);
        }
    }

    void notifyDownloadFinish(boolean z, Object obj) {
        if (this.onDownloadFinishListener != null) {
            this.onDownloadFinishListener.onDownloadFinish(z, this.requestInfo.url, obj);
        }
    }
}
