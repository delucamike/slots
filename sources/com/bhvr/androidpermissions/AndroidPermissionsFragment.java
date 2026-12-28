package com.bhvr.androidpermissions;

import android.app.Fragment;
import android.app.FragmentTransaction;
import android.os.Bundle;

/* JADX INFO: loaded from: classes.dex */
public class AndroidPermissionsFragment extends Fragment {
    public static final String kPermissionsArg = "RequestPermissions";
    private static final int kRequestCode = 57361;
    private AndroidPermissionsManager.IPermissionRequestCallback _requestCallback;

    public void SetPermissionsCallback(AndroidPermissionsManager.IPermissionRequestCallback iPermissionRequestCallback) {
        this._requestCallback = iPermissionRequestCallback;
    }

    @Override // android.app.Fragment
    public void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        requestPermissions(getArguments().getStringArray(kPermissionsArg), kRequestCode);
    }

    @Override // android.app.Fragment
    public void onRequestPermissionsResult(int i, String[] strArr, int[] iArr) {
        if (i != kRequestCode) {
            return;
        }
        StringBuilder sb = new StringBuilder();
        for (int i2 = 0; i2 < strArr.length && i2 < iArr.length; i2++) {
            if (i2 > 0) {
                sb.append(";");
            }
            sb.append(strArr[i2]);
            sb.append(";");
            sb.append(iArr[i2]);
        }
        this._requestCallback.OnRequestCompleted(sb.toString());
        FragmentTransaction fragmentTransactionBeginTransaction = getActivity().getFragmentManager().beginTransaction();
        fragmentTransactionBeginTransaction.remove(this);
        fragmentTransactionBeginTransaction.commit();
    }
}
