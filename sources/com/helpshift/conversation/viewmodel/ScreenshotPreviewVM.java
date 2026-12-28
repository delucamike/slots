package com.helpshift.conversation.viewmodel;

import com.helpshift.account.AuthenticationFailureDM;
import com.helpshift.common.domain.Domain;
import com.helpshift.common.domain.F;
import com.helpshift.conversation.activeconversation.ScreenshotPreviewRenderer;

/* JADX INFO: loaded from: classes.dex */
public class ScreenshotPreviewVM implements AuthenticationFailureDM.AuthenticationFailureObserver {
    private final Domain domain;
    private ScreenshotPreviewRenderer renderer;

    public ScreenshotPreviewVM(Domain domain, ScreenshotPreviewRenderer screenshotPreviewRenderer) {
        this.domain = domain;
        this.renderer = screenshotPreviewRenderer;
        this.domain.getAuthenticationFailureDM().registerListener(this);
    }

    @Override // com.helpshift.account.AuthenticationFailureDM.AuthenticationFailureObserver
    public void onAuthenticationFailure() {
        this.domain.runOnUI(new F() { // from class: com.helpshift.conversation.viewmodel.ScreenshotPreviewVM.1
            @Override // com.helpshift.common.domain.F
            public void f() {
                if (ScreenshotPreviewVM.this.renderer != null) {
                    ScreenshotPreviewVM.this.renderer.onAuthenticationFailure();
                }
            }
        });
    }

    public void unregisterRenderer() {
        this.renderer = null;
        this.domain.getAuthenticationFailureDM().unregisterListener(this);
    }
}
