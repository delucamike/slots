package com.bhvr.appsettings;

import android.app.ActivityManager;
import android.content.SharedPreferences;
import android.os.Build;
import android.os.Bundle;
import android.preference.EditTextPreference;
import android.preference.Preference;
import android.preference.PreferenceFragment;
import android.support.v7.app.AppCompatActivity;
import android.view.View;
import java.io.File;
import java.util.Map;

/* JADX INFO: loaded from: classes.dex */
public class PreferenceActivity extends AppCompatActivity {
    private static final String sPreferenceName = "appsettings";

    @Override // android.support.v7.app.AppCompatActivity, android.support.v4.app.FragmentActivity, android.support.v4.app.SupportActivity, android.app.Activity
    protected void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        getFragmentManager().beginTransaction().replace(android.R.id.content, new Fragment()).commit();
    }

    public void clearData(View view) {
        clearData();
    }

    public void clearData(Preference preference) {
        clearData();
    }

    public void clearData() {
        if (Build.VERSION.SDK_INT >= 19) {
            ((ActivityManager) getSystemService("activity")).clearApplicationUserData();
            return;
        }
        File cacheDir = getCacheDir();
        if (cacheDir.exists()) {
            File parentFile = cacheDir.getParentFile();
            if (parentFile.exists()) {
                for (String str : parentFile.list()) {
                    if (!str.equals("lib")) {
                        deleteFile(new File(parentFile, str));
                    }
                }
                finish();
            }
        }
    }

    private void deleteFile(File file) {
        if (file == null) {
            return;
        }
        if (file.isDirectory()) {
            for (String str : file.list()) {
                deleteFile(new File(file, str));
            }
        }
        file.delete();
    }

    public static class Fragment extends PreferenceFragment {
        @Override // android.preference.PreferenceFragment, android.app.Fragment
        public void onCreate(Bundle bundle) {
            super.onCreate(bundle);
            String packageName = getActivity().getPackageName();
            SharedPreferences sharedPreferences = getActivity().getSharedPreferences(packageName, 0);
            getPreferenceManager().setSharedPreferencesName(packageName);
            int identifier = getResources().getIdentifier(PreferenceActivity.sPreferenceName, "xml", packageName);
            if (identifier <= 0) {
                identifier = R.xml.preferences;
            }
            addPreferencesFromResource(identifier);
            Map<String, ?> all = sharedPreferences.getAll();
            for (String str : all.keySet()) {
                Object obj = all.get(str);
                if (obj instanceof String) {
                    Preference preferenceFindPreference = findPreference(str);
                    if (preferenceFindPreference instanceof EditTextPreference) {
                        preferenceFindPreference.setSummary((String) obj);
                    }
                }
            }
        }
    }
}
