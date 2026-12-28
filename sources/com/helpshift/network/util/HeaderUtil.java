package com.helpshift.network.util;

import com.helpshift.util.HelpshiftContext;
import com.helpshift.util.LocaleUtil;
import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class HeaderUtil {
    public static Map<String, String> getCommonHeaders() {
        HashMap map = new HashMap();
        map.put("Accept-Language", String.format("%s;q=1.0", LocaleUtil.getAcceptLanguageHeader()));
        map.put("Accept-Encoding", "gzip");
        map.put("X-HS-V", "Helpshift-Android/" + HelpshiftContext.getPlatform().getDevice().getSDKVersion());
        return map;
    }
}
