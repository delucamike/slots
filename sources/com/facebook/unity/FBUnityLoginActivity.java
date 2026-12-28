package com.facebook.unity;

import android.os.Bundle;
import com.facebook.CallbackManager;

/* JADX INFO: loaded from: classes.dex */
public class FBUnityLoginActivity extends BaseActivity {
    public static final String LOGIN_PARAMS = "login_params";
    public static final String LOGIN_TYPE = "login_type";

    public enum LoginType {
        READ,
        PUBLISH,
        TV_READ,
        TV_PUBLISH
    }

    @Override // com.facebook.unity.BaseActivity, android.app.Activity
    protected void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        LoginType loginType = (LoginType) getIntent().getSerializableExtra(LOGIN_TYPE);
        String stringExtra = getIntent().getStringExtra(LOGIN_PARAMS);
        switch (loginType) {
            case READ:
                FBLogin.loginWithReadPermissions(stringExtra, this);
                break;
            case PUBLISH:
                FBLogin.loginWithPublishPermissions(stringExtra, this);
                break;
            case TV_READ:
                FBLogin.loginForTVWithReadPermissions(stringExtra, this);
                break;
            case TV_PUBLISH:
                FBLogin.loginForTVWithPublishPermissions(stringExtra, this);
                break;
        }
    }

    public CallbackManager getCallbackManager() {
        return this.mCallbackManager;
    }
}
