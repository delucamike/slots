package com.helpshift.logger;

import com.facebook.internal.ServerProtocol;
import com.helpshift.account.domainmodel.UserDM;
import com.helpshift.common.FetchDataFromThread;
import com.helpshift.common.StringUtils;
import com.helpshift.common.domain.Domain;
import com.helpshift.common.domain.F;
import com.helpshift.common.domain.network.CustomAuthDataPOSTNetwork;
import com.helpshift.common.domain.network.ETagNetwork;
import com.helpshift.common.domain.network.FailedAPICallNetworkDecorator;
import com.helpshift.common.domain.network.GuardOKNetwork;
import com.helpshift.common.domain.network.NetworkDataRequestUtil;
import com.helpshift.common.domain.network.TSCorrectedNetwork;
import com.helpshift.common.exception.RootAPIException;
import com.helpshift.common.platform.Platform;
import com.helpshift.common.platform.network.RequestData;
import com.helpshift.common.platform.network.Response;
import com.helpshift.common.util.HSDateFormatSpec;
import com.helpshift.logger.model.LogModel;
import com.helpshift.support.res.values.HSConsts;
import com.helpshift.support.search.storage.TableSearchToken;
import com.helpshift.util.HSFormat;
import java.security.GeneralSecurityException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.UUID;

/* JADX INFO: loaded from: classes.dex */
public class ErrorReportsDM {
    Domain domain;
    Platform platform;

    public ErrorReportsDM(Platform platform, Domain domain) {
        this.platform = platform;
        this.domain = domain;
    }

    public void sendErrorReport(final FetchDataFromThread<Response, Float> fetchDataFromThread, final List<LogModel> list, final UserDM userDM, final String str, final String str2, final String str3, final String str4, final String str5, final String str6) {
        this.domain.runParallel(new F() { // from class: com.helpshift.logger.ErrorReportsDM.1
            @Override // com.helpshift.common.domain.F
            public void f() {
                try {
                    Object objJsonifyLogModelList = ErrorReportsDM.this.platform.getJsonifier().jsonifyLogModelList(list);
                    ArrayList arrayList = new ArrayList(5);
                    arrayList.add(ErrorReportsDM.this.platform.getJsonifier().jsonifyToObject("domain", str).toString());
                    arrayList.add(ErrorReportsDM.this.platform.getJsonifier().jsonifyToObject("dm", str4).toString());
                    arrayList.add(ErrorReportsDM.this.platform.getJsonifier().jsonifyToObject("did", userDM.getDeviceId()).toString());
                    if (!StringUtils.isEmpty(str5)) {
                        arrayList.add(ErrorReportsDM.this.platform.getJsonifier().jsonifyToObject("cdid", str5).toString());
                    }
                    arrayList.add(ErrorReportsDM.this.platform.getJsonifier().jsonifyToObject("os", str6).toString());
                    Object objJsonifyListToJsonArray = ErrorReportsDM.this.platform.getJsonifier().jsonifyListToJsonArray(arrayList);
                    HashMap map = new HashMap();
                    map.put("id", UUID.randomUUID().toString());
                    map.put("v", str2);
                    map.put("ctime", HSFormat.errorLogReportingTimeFormat.format(HSDateFormatSpec.getCurrentAdjustedTime(ErrorReportsDM.this.platform)));
                    map.put("src", "sdk.android." + str3);
                    map.put("logs", objJsonifyLogModelList.toString());
                    map.put("md", objJsonifyListToJsonArray.toString());
                    fetchDataFromThread.onDataFetched(new ETagNetwork(new GuardOKNetwork(new TSCorrectedNetwork(new FailedAPICallNetworkDecorator(new CustomAuthDataPOSTNetwork("/events/crash-log", ErrorReportsDM.this.domain, ErrorReportsDM.this.platform, ErrorReportsDM.this.getAuthDataForErrorReports())), ErrorReportsDM.this.platform)), ErrorReportsDM.this.platform, "/faqs").makeRequest(new RequestData(map)));
                } catch (RootAPIException unused) {
                    fetchDataFromThread.onFailure(Float.valueOf(ErrorReportsDM.this.platform.getNetworkRequestDAO().getServerTimeDelta()));
                }
            }
        });
    }

    Map<String, String> getAuthDataForErrorReports() {
        try {
            HashMap map = new HashMap();
            ArrayList arrayList = new ArrayList();
            arrayList.add("platform-id=sdk");
            String string = UUID.randomUUID().toString();
            arrayList.add("token=" + string);
            map.put(TableSearchToken.COLUMN_TOKEN, string);
            map.put(HSConsts.SDK_META, this.platform.getJsonifier().jsonify(NetworkDataRequestUtil.getSdkMeta()));
            arrayList.add("sm=" + this.platform.getJsonifier().jsonify(NetworkDataRequestUtil.getSdkMeta()));
            map.put("signature", this.domain.getCryptoDM().getSignature(StringUtils.join("&", arrayList), ServerProtocol.DIALOG_PARAM_SDK_VERSION));
            return map;
        } catch (GeneralSecurityException e) {
            throw RootAPIException.wrap(e, null, "SecurityException while creating signature");
        }
    }
}
