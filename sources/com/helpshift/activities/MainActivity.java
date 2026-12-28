package com.helpshift.activities;

import android.content.Context;
import android.os.Bundle;
import android.support.v7.app.AppCompatActivity;
import com.helpshift.model.InfoModelFactory;
import com.helpshift.util.ApplicationUtil;
import com.helpshift.util.AssetsUtil;
import com.helpshift.util.HSLogger;
import com.helpshift.util.HelpshiftContext;

/* JADX INFO: loaded from: classes.dex */
public class MainActivity extends AppCompatActivity {
    public static final String SHOW_IN_FULLSCREEN = "showInFullScreen";
    private static final String TAG = "Helpshift_MainActvty";

    @Override // android.support.v7.app.AppCompatActivity, android.support.v4.app.FragmentActivity, android.support.v4.app.SupportActivity, android.app.Activity
    public void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        if (HelpshiftContext.installCallSuccessful.get()) {
            if (getIntent().getBooleanExtra(SHOW_IN_FULLSCREEN, false)) {
                getWindow().setFlags(1024, 1024);
            }
            try {
                Integer num = InfoModelFactory.getInstance().appInfoModel.screenOrientation;
                if (num != null && num.intValue() != -1) {
                    setRequestedOrientation(num.intValue());
                }
            } catch (Exception e) {
                HSLogger.e(TAG, "Unable to set the requested orientation : " + e.getMessage());
            }
            Integer theme = InfoModelFactory.getInstance().sdkInfoModel.getTheme();
            if (AssetsUtil.resourceExists(this, theme)) {
                setTheme(theme.intValue());
            }
        }
    }

    @Override // android.app.Activity, android.view.ContextThemeWrapper, android.content.ContextWrapper
    protected void attachBaseContext(Context context) {
        if (HelpshiftContext.installCallSuccessful.get()) {
            context = ApplicationUtil.getContextWithUpdatedLocale(context);
        }
        super.attachBaseContext(context);
    }
}
