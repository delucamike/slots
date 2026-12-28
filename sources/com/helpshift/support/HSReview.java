package com.helpshift.support;

import android.content.Context;
import android.os.Bundle;
import android.support.v4.app.FragmentActivity;
import android.view.View;
import com.helpshift.R;
import com.helpshift.model.InfoModelFactory;
import com.helpshift.support.flows.CustomContactUsFlowListHolder;
import com.helpshift.support.flows.Flow;
import com.helpshift.util.ApplicationUtil;
import com.helpshift.util.AssetsUtil;
import java.util.List;

/* JADX INFO: loaded from: classes.dex */
public final class HSReview extends FragmentActivity {
    private List<Flow> flowList;

    @Override // android.support.v4.app.FragmentActivity, android.support.v4.app.SupportActivity, android.app.Activity
    public void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        Integer theme = InfoModelFactory.getInstance().sdkInfoModel.getTheme();
        setTheme(AssetsUtil.resourceExists(this, theme) ? theme.intValue() : R.style.Helpshift_Theme_Base);
        setContentView(new View(this));
        this.flowList = CustomContactUsFlowListHolder.getFlowList();
        CustomContactUsFlowListHolder.setFlowList(null);
        new HSReviewFragment().show(getSupportFragmentManager(), "hs__review_dialog");
    }

    @Override // android.support.v4.app.FragmentActivity, android.app.Activity
    protected void onDestroy() {
        super.onDestroy();
        CustomContactUsFlowListHolder.setFlowList(this.flowList);
        ApplicationUtil.restoreApplicationLocale();
    }

    @Override // android.app.Activity, android.view.ContextThemeWrapper, android.content.ContextWrapper
    protected void attachBaseContext(Context context) {
        super.attachBaseContext(ApplicationUtil.getContextWithUpdatedLocaleLegacy(context));
    }
}
