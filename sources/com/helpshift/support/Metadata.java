package com.helpshift.support;

import java.util.HashMap;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class Metadata {
    private String[] issueTags;
    private Map<String, Object> metadata;

    public Metadata(Map<String, Object> map) {
        this(map, null);
    }

    public Metadata(Map<String, Object> map, String[] strArr) {
        if (map != null) {
            this.metadata = map;
        }
        if (strArr == null || strArr.length <= 0) {
            return;
        }
        this.issueTags = strArr;
    }

    public Map<String, Object> toMap() {
        HashMap map = new HashMap();
        if (this.metadata != null) {
            map.putAll(this.metadata);
        }
        if (this.issueTags != null) {
            map.put(Support.TagsKey, this.issueTags);
        }
        return map;
    }
}
