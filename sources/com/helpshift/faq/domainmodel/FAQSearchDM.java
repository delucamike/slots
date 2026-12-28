package com.helpshift.faq.domainmodel;

import java.util.ArrayList;

/* JADX INFO: loaded from: classes.dex */
public interface FAQSearchDM {
    ArrayList getSearchResults(String str);

    void startFAQSearchIndexing();
}
