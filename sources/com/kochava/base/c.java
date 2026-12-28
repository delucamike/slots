package com.kochava.base;

import android.annotation.SuppressLint;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.UiModeManager;
import android.bluetooth.BluetoothAdapter;
import android.bluetooth.BluetoothDevice;
import android.bluetooth.BluetoothManager;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.database.Cursor;
import android.graphics.Point;
import android.hardware.input.InputManager;
import android.location.Criteria;
import android.location.Location;
import android.location.LocationListener;
import android.location.LocationManager;
import android.media.AudioManager;
import android.net.ConnectivityManager;
import android.net.NetworkInfo;
import android.net.Uri;
import android.net.wifi.WifiManager;
import android.os.Build;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;
import android.provider.Settings;
import android.support.annotation.AnyThread;
import android.support.annotation.IntRange;
import android.support.annotation.NonNull;
import android.support.annotation.Nullable;
import android.support.annotation.RequiresPermission;
import android.support.annotation.Size;
import android.support.annotation.UiThread;
import android.support.annotation.VisibleForTesting;
import android.support.annotation.WorkerThread;
import android.support.v4.app.NotificationCompat;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v4.view.InputDeviceCompat;
import android.support.v7.widget.ActivityChooserView;
import android.telephony.CellInfo;
import android.telephony.CellInfoCdma;
import android.telephony.CellInfoGsm;
import android.telephony.CellInfoLte;
import android.telephony.CellInfoWcdma;
import android.telephony.TelephonyManager;
import android.util.DisplayMetrics;
import android.util.Patterns;
import android.view.Display;
import android.view.InputDevice;
import android.view.WindowManager;
import com.android.installreferrer.api.InstallReferrerClient;
import com.android.installreferrer.api.InstallReferrerStateListener;
import com.android.installreferrer.api.ReferrerDetails;
import com.facebook.appevents.codeless.internal.Constants;
import com.facebook.share.internal.MessengerShareContentUtility;
import com.google.android.gms.ads.identifier.AdvertisingIdClient;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.common.api.GoogleApiClient;
import com.google.android.gms.common.api.ResultCallback;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.location.LocationRequest;
import com.google.android.gms.location.LocationServices;
import com.google.android.gms.wearable.Node;
import com.google.android.gms.wearable.Wearable;
import com.google.android.instantapps.InstantApps;
import com.helpshift.support.constants.FaqsColumns;
import java.io.File;
import java.lang.reflect.Field;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;
import java.util.Locale;
import java.util.Set;
import java.util.TimeZone;
import java.util.concurrent.CountDownLatch;
import java.util.concurrent.TimeUnit;
import org.jetbrains.annotations.Contract;
import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

/* JADX INFO: loaded from: classes.dex */
final class c {

    @NonNull
    static final c[] a = {new c("screen_brightness", 15, new int[]{1, 2, 3, 8, 6}, null), new c("device_orientation", 15, new int[]{1, 2, 3, 8, 6}, null), new c("network_conn_type", 30, new int[]{1, 2, 3, 8, 6}, null), new c("volume", 10, new int[]{1, 2, 3, 8, 6}, null), new c("ssid", 60, new int[]{1, 2, 3, 8, 6}, null), new c("bssid", 60, new int[]{1, 2, 3, 8, 6}, null), new c("carrier_name", 60, new int[]{1, 2, 3, 8, 6}, null), new c("adid", -1, new int[]{1, 4}, null), new c("fire_adid", -1, new int[]{1, 4}, null), new c("platform", -1, new int[]{0}, null), new c("device", -1, new int[]{1, 2, 3, 8, 6}, null), new c("disp_h", 60, new int[]{1, 2, 3, 8, 6}, null), new c("disp_w", 60, new int[]{1, 2, 3, 8, 6}, null), new c("package", -1, new int[]{0, 1}, null), new c("installed_date", -1, new int[]{1}, null), new c("app_version", -1, new int[]{1, 2, 3, 4, 8, 6}, null), new c("app_short_string", -1, new int[]{1, 2, 3, 4, 8, 6}, null), new c("android_id", 60, new int[]{1, 4}, null), new c("os_version", -1, new int[]{1, 2, 3, 4, 8, 6}, null), new c("device_limit_tracking", -1, new int[]{1, 4}, null), new c("fb_attribution_id", -1, new int[]{1}, null), new c("ids", -1, null, new int[]{1, 4}), new c("is_genuine", -1, new int[]{1, 4}, null), new c(FaqsColumns.LANGUAGE, 60, new int[]{1, 4}, null), new c("screen_dpi", 60, new int[]{1, 2, 3, 8, 6}, null), new c("screen_inches", 60, new int[]{1}, null), new c("manufacturer", -1, new int[]{1, 2, 3, 8, 6}, null), new c("product_name", -1, new int[]{1, 2, 3, 8, 6}, null), new c("architecture", -1, new int[]{1, 2, 3, 8, 6}, null), new c("battery_status", 60, new int[]{1, 2, 3, 8, 6}, null), new c("battery_level", 60, new int[]{1, 2, 3, 8, 6}, null), new c("device_cores", -1, new int[]{1}, null), new c("signal_bars", 30, new int[]{1, 2, 3, 8, 6}, null), new c("installer_package", -1, new int[]{1}, null), new c("instant_app", -1, new int[]{1, 2, 3, 8, 6}, null), new c("locale", 60, new int[]{0, 1, 2, 3, 8, 6, 9, 10}, null), new c("timezone", 60, new int[]{0, 1, 2, 3, 8, 6, 9, 10}, null), new c("bluetooth_name", 30, new int[]{1, 2, 3, 8, 6}, null), new c("connected_devices", 30, new int[]{1, 2, 3, 8, 6}, null), new c("capabilities", -1, new int[]{1, 2, 3, 8, 6}, null), new c("ui_mode", 30, new int[]{1, 2, 3, 8, 6}, null), new c("notifications_enabled", 30, new int[]{1, 2, 3, 8, 6}, null), new c("install_referrer", -1, new int[]{1}, null), new c("location", 1, null, new int[]{1, 2, 8, 6})};

    @VisibleForTesting
    @NonNull
    final String b;

    @IntRange(from = -1)
    private final int c;

    @Nullable
    private final int[] d;

    @Nullable
    private final int[] e;

    @AnyThread
    static final class a implements Runnable {

        @NonNull
        final CountDownLatch a = new CountDownLatch(1);

        @NonNull
        final JSONObject b = new JSONObject();

        @NonNull
        private final Context c;

        a(@NonNull Context context) {
            this.c = context;
        }

        /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
        /* JADX WARN: Code duplicated, block: B:29:0x0060  */
        @Contract(pure = true)
        static int a(@NonNull String str) {
            switch (str) {
                case "service_disconnected":
                    return -1;
                case "ok":
                    return 0;
                case "service_unavailable":
                    return 1;
                case "feature_not_supported":
                    return 2;
                case "developer_error":
                    return 3;
                case "timed_out":
                    return 4;
                case "missing_dependency":
                    return 5;
                case "not_gathered":
                default:
                    return 6;
            }
        }

        @NonNull
        static InstallReferrer a(@NonNull JSONObject jSONObject, boolean z, @Nullable String str) {
            String str2;
            int i;
            boolean z2;
            long jB;
            long j;
            String strA = d.a(jSONObject.opt("status"));
            int iA = z ? 4 : 6;
            if (strA != null) {
                iA = a(strA);
            }
            int iB = d.b(jSONObject.opt(InstallReferrer.KEY_ATTEMPT_COUNT), -1);
            double dA = d.a(jSONObject.opt(InstallReferrer.KEY_DURATION), -1.0d);
            if (iA == 0) {
                String strA2 = d.a(jSONObject.opt("referrer"), "");
                long jB2 = d.b(jSONObject.opt("install_begin_time"), -1);
                i = iA;
                jB = d.b(jSONObject.opt("referrer_click_time"), -1);
                z2 = false;
                j = jB2;
                str2 = strA2;
            } else if (str == null || str.isEmpty()) {
                str2 = "";
                i = iA;
                z2 = false;
                jB = -1;
                j = -1;
            } else {
                j = 0;
                jB = 0;
                i = 0;
                z2 = true;
                str2 = str;
            }
            return new InstallReferrer(str2, j, jB, i, z2, iB, dA);
        }

        @Contract(pure = true)
        @NonNull
        static String a(int i) {
            switch (i) {
                case -1:
                    return "service_disconnected";
                case 0:
                    return "ok";
                case 1:
                    return "service_unavailable";
                case 2:
                    return "feature_not_supported";
                case 3:
                    return "developer_error";
                case 4:
                    return "timed_out";
                case 5:
                    return "missing_dependency";
                case 6:
                    return "not_gathered";
                default:
                    return "not_gathered";
            }
        }

        @NonNull
        static JSONObject a(@NonNull InstallReferrer installReferrer) {
            JSONObject jSONObject = new JSONObject();
            d.a("status", a(installReferrer.status), jSONObject);
            d.a(InstallReferrer.KEY_ATTEMPT_COUNT, Integer.valueOf(installReferrer.attemptCount), jSONObject);
            d.a(InstallReferrer.KEY_DURATION, Double.valueOf(installReferrer.duration), jSONObject);
            if (installReferrer.isValid()) {
                d.a("referrer", installReferrer.referrer, jSONObject);
                d.a("install_begin_time", Long.valueOf(installReferrer.installBeginTime), jSONObject);
                d.a("referrer_click_time", Long.valueOf(installReferrer.referrerClickTime), jSONObject);
            }
            return jSONObject;
        }

        /* JADX INFO: Access modifiers changed from: private */
        public void a() {
            if (d.a(this.b.opt("status")) == null) {
                d.a("status", a(5), this.b);
            }
        }

        final void b(int i) {
            try {
                this.a.await(i, TimeUnit.SECONDS);
            } catch (InterruptedException e) {
                Tracker.a(5, "IRH", "waitOnLock", e);
            }
        }

        @Override // java.lang.Runnable
        @UiThread
        public final void run() {
            try {
                final InstallReferrerClient installReferrerClientBuild = InstallReferrerClient.newBuilder(this.c).build();
                installReferrerClientBuild.startConnection(new InstallReferrerStateListener() { // from class: com.kochava.base.c.a.1
                    @Override // com.android.installreferrer.api.InstallReferrerStateListener
                    public final void onInstallReferrerServiceDisconnected() {
                        try {
                            Tracker.a(5, "IRH", "onInstallRefe", "Disconnected");
                            d.a("status", a.a(-1), a.this.b);
                            installReferrerClientBuild.endConnection();
                        } catch (Throwable th) {
                            Tracker.a(4, "IRH", "onInstallRefe", th);
                            a.this.a();
                        }
                        a.this.a.countDown();
                    }

                    @Override // com.android.installreferrer.api.InstallReferrerStateListener
                    public final void onInstallReferrerSetupFinished(int i) {
                        String str;
                        String strA;
                        JSONObject jSONObject;
                        try {
                            Tracker.a(5, "IRH", "onInstallRefe", "Setup Finished", "Response Code: " + i);
                            if (i == 0) {
                                ReferrerDetails installReferrer = installReferrerClientBuild.getInstallReferrer();
                                if (installReferrer != null) {
                                    d.a("status", a.a(0), a.this.b);
                                    d.a("referrer", installReferrer.getInstallReferrer(), a.this.b);
                                    d.a("install_begin_time", Long.valueOf(installReferrer.getInstallBeginTimestampSeconds()), a.this.b);
                                    d.a("referrer_click_time", Long.valueOf(installReferrer.getReferrerClickTimestampSeconds()), a.this.b);
                                }
                            } else {
                                if (i == 1) {
                                    str = "status";
                                    strA = a.a(1);
                                    jSONObject = a.this.b;
                                } else if (i == 2) {
                                    str = "status";
                                    strA = a.a(2);
                                    jSONObject = a.this.b;
                                } else if (i == 3) {
                                    str = "status";
                                    strA = a.a(3);
                                    jSONObject = a.this.b;
                                }
                                d.a(str, strA, jSONObject);
                            }
                            installReferrerClientBuild.endConnection();
                        } catch (Throwable th) {
                            Tracker.a(4, "IRH", "onInstallRefe", th);
                            a.this.a();
                        }
                        a.this.a.countDown();
                    }
                });
            } catch (Throwable th) {
                Tracker.a(5, "IRH", "run", th);
                a();
                this.a.countDown();
            }
        }
    }

    static class b implements LocationListener {

        @NonNull
        final CountDownLatch a = new CountDownLatch(1);

        @NonNull
        final JSONObject b = new JSONObject();

        @NonNull
        final JSONObject c = new JSONObject();

        @NonNull
        final String d;

        b(@NonNull String str) {
            this.d = str;
        }

        @AnyThread
        static void a(@NonNull JSONObject jSONObject, @Nullable Location location, @NonNull String str) {
            if (location != null) {
                try {
                    jSONObject.put("latitude", location.getLatitude());
                    jSONObject.put("longitude", location.getLongitude());
                    jSONObject.put("accuracy", Math.round(location.getAccuracy()));
                    jSONObject.put("time", d.a((int) (location.getTime() / 1000), 0, (int) (d.a() / 1000)));
                    if (location.hasAltitude()) {
                        jSONObject.put("altitude", location.getAltitude());
                    }
                    if (location.hasBearing()) {
                        jSONObject.put("direction", location.getBearing());
                    }
                    if (location.hasSpeed()) {
                        jSONObject.put("speed", location.getSpeed());
                    }
                    jSONObject.put("mode", str);
                    jSONObject.put("provider", location.getProvider());
                    if (Build.VERSION.SDK_INT >= 18) {
                        jSONObject.put("mock", location.isFromMockProvider());
                    }
                } catch (JSONException e) {
                    Tracker.a(4, "DPT", "toJson", e);
                }
            }
        }

        @Contract("null, _, _ -> false")
        @AnyThread
        static boolean a(@Nullable JSONObject jSONObject, @IntRange(from = 10, to = 10000) int i, @IntRange(from = 15, to = 604800) int i2) {
            if (jSONObject == null) {
                return false;
            }
            int iA = (int) (d.a() / 1000);
            int iOptLong = (int) jSONObject.optLong("time", 0L);
            int iOptInt = jSONObject.optInt("accuracy");
            boolean z = iA - iOptLong <= i2 && iOptInt <= i;
            Tracker.a(4, "DPT", "WithinCriteri", "Within: ", Boolean.valueOf(z), "timeNow: " + iA, "timeLocation: " + iOptLong, "accuracy: " + i, "accuracyLocation: " + iOptInt);
            return z;
        }

        @NonNull
        final JSONObject a() {
            if (this.c.length() != 0) {
                Tracker.a(4, "DPT", "getLocation", "Returning New");
                return this.c;
            }
            if (this.b.length() == 0) {
                return new JSONObject();
            }
            Tracker.a(4, "DPT", "getLocation", "Returning Last");
            return this.b;
        }

        final void a(int i) {
            try {
                this.a.await(i, TimeUnit.SECONDS);
            } catch (InterruptedException e) {
                Tracker.a(4, "DPT", "waitOnLock", e);
            }
        }

        @Override // android.location.LocationListener
        public void onLocationChanged(Location location) {
            a(this.c, location, this.d);
            this.a.countDown();
        }

        @Override // android.location.LocationListener
        @AnyThread
        public final void onProviderDisabled(@Nullable String str) {
        }

        @Override // android.location.LocationListener
        @AnyThread
        public final void onProviderEnabled(@Nullable String str) {
        }

        @Override // android.location.LocationListener
        @AnyThread
        public final void onStatusChanged(@Nullable String str, int i, @Nullable Bundle bundle) {
        }
    }

    /* JADX INFO: renamed from: com.kochava.base.c$c, reason: collision with other inner class name */
    @VisibleForTesting
    static final class C0015c extends b implements ResultCallback<Status>, com.google.android.gms.location.LocationListener {
        C0015c() {
            super("googleplay");
        }

        @AnyThread
        /* JADX INFO: renamed from: a, reason: merged with bridge method [inline-methods] */
        public final void onResult(@NonNull Status status) {
            if (status.isSuccess()) {
                return;
            }
            this.a.countDown();
        }
    }

    private c(@NonNull String str, @IntRange(from = -1) int i, @Nullable int[] iArr, @Nullable int[] iArr2) {
        Tracker.a(5, "DPT", "Data", str + "," + i);
        this.b = str;
        this.c = i;
        this.d = iArr;
        this.e = iArr2;
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static String A(@NonNull Context context) {
        return context.getPackageManager().getInstallerPackageName(context.getPackageName());
    }

    @Contract(pure = true)
    @AnyThread
    private static boolean B(@NonNull Context context) {
        return InstantApps.isInstantApp(context);
    }

    @Contract(pure = true)
    @Nullable
    @AnyThread
    @RequiresPermission("android.permission.BLUETOOTH")
    private static String C(@NonNull Context context) {
        BluetoothAdapter defaultAdapter;
        if (d.b(context, "android.permission.BLUETOOTH") && (defaultAdapter = BluetoothAdapter.getDefaultAdapter()) != null && defaultAdapter.isEnabled()) {
            return defaultAdapter.getName();
        }
        return null;
    }

    @WorkerThread
    @NonNull
    private static JSONArray D(@NonNull Context context) {
        BluetoothManager bluetoothManager;
        JSONArray jSONArray = new JSONArray();
        try {
            if (Build.VERSION.SDK_INT < 18 || (bluetoothManager = (BluetoothManager) context.getSystemService("bluetooth")) == null) {
                return jSONArray;
            }
            ArrayList arrayList = new ArrayList();
            arrayList.addAll(bluetoothManager.getConnectedDevices(7));
            arrayList.addAll(bluetoothManager.getConnectedDevices(8));
            Iterator it = arrayList.iterator();
            while (it.hasNext()) {
                String str = "BT-LE: " + ((BluetoothDevice) it.next()).getName();
                if (!d.a(jSONArray, str)) {
                    jSONArray.put(str);
                }
            }
        } catch (Throwable th) {
            Tracker.a(4, "DPT", "devicesBle", th);
        }
        return jSONArray;
    }

    @WorkerThread
    @NonNull
    private static JSONArray E(@NonNull Context context) {
        InputManager inputManager;
        JSONArray jSONArray = new JSONArray();
        try {
            if (Build.VERSION.SDK_INT >= 16 && (inputManager = (InputManager) context.getSystemService("input")) != null) {
                for (int i : inputManager.getInputDeviceIds()) {
                    InputDevice inputDevice = inputManager.getInputDevice(i);
                    if (!inputDevice.isVirtual()) {
                        int sources = inputDevice.getSources();
                        if ((sources & InputDeviceCompat.SOURCE_STYLUS) == 16386) {
                            String str = "Stylus: " + inputDevice.getName();
                            if (!d.a(jSONArray, str)) {
                                jSONArray.put(str);
                            }
                        }
                        if ((sources & InputDeviceCompat.SOURCE_DPAD) == 513) {
                            String str2 = "D-pad: " + inputDevice.getName();
                            if (!d.a(jSONArray, str2)) {
                                jSONArray.put(str2);
                            }
                        }
                        if ((sources & InputDeviceCompat.SOURCE_GAMEPAD) == 1025) {
                            String str3 = "GamePad: " + inputDevice.getName();
                            if (!d.a(jSONArray, str3)) {
                                jSONArray.put(str3);
                            }
                        }
                        if ((sources & InputDeviceCompat.SOURCE_JOYSTICK) == 16777232) {
                            String str4 = "Joystick: " + inputDevice.getName();
                            if (!d.a(jSONArray, str4)) {
                                jSONArray.put(str4);
                            }
                        }
                        if ((sources & InputDeviceCompat.SOURCE_KEYBOARD) == 257 && inputDevice.getKeyboardType() == 2) {
                            String str5 = "Keyboard: " + inputDevice.getName();
                            if (!d.a(jSONArray, str5)) {
                                jSONArray.put(str5);
                            }
                        }
                        if ((sources & 8194) == 8194) {
                            String str6 = "Mouse: " + inputDevice.getName();
                            if (!d.a(jSONArray, str6)) {
                                jSONArray.put(str6);
                            }
                        }
                        if ((sources & InputDeviceCompat.SOURCE_TOUCHPAD) == 1048584) {
                            String str7 = "TouchPad: " + inputDevice.getName();
                            if (!d.a(jSONArray, str7)) {
                                jSONArray.put(str7);
                            }
                        }
                        if ((sources & 65540) == 65540) {
                            String str8 = "Trackball: " + inputDevice.getName();
                            if (!d.a(jSONArray, str8)) {
                                jSONArray.put(str8);
                            }
                        }
                        if (Build.VERSION.SDK_INT >= 23 && (sources & 49154) == 49154) {
                            String str9 = "Bluetooth Stylus " + inputDevice.getName();
                            if (!d.a(jSONArray, str9)) {
                                jSONArray.put(str9);
                            }
                        }
                        if (Build.VERSION.SDK_INT >= 26) {
                            if ((sources & 131076) == 131076) {
                                String str10 = "Mouse Relative: " + inputDevice.getName();
                                if (!d.a(jSONArray, str10)) {
                                    jSONArray.put(str10);
                                }
                            }
                            if ((sources & 4194304) == 4194304) {
                                String str11 = "Rotary Encoder: " + inputDevice.getName();
                                if (!d.a(jSONArray, str11)) {
                                    jSONArray.put(str11);
                                }
                            }
                        }
                    }
                }
            }
        } catch (Throwable th) {
            Tracker.a(4, "DPT", "devicesInput", th);
        }
        return jSONArray;
    }

    @WorkerThread
    @NonNull
    private static JSONArray F(@NonNull Context context) {
        JSONArray jSONArray = new JSONArray();
        try {
            GoogleApiClient googleApiClientBuild = new GoogleApiClient.Builder(context).addApi(Wearable.API).build();
            if (!googleApiClientBuild.blockingConnect(2L, TimeUnit.SECONDS).isSuccess()) {
                return jSONArray;
            }
            List<Node> nodes = Wearable.NodeApi.getConnectedNodes(googleApiClientBuild).await(2L, TimeUnit.SECONDS).getNodes();
            if (nodes.isEmpty()) {
                return jSONArray;
            }
            for (Node node : nodes) {
                if (node.isNearby()) {
                    jSONArray.put("Wearable: " + node.getDisplayName());
                }
            }
            googleApiClientBuild.disconnect();
        } catch (Throwable th) {
            Tracker.a(4, "DPT", "devicesNode", th);
        }
        return jSONArray;
    }

    @WorkerThread
    @Contract(pure = true)
    @Nullable
    private static JSONArray G(@NonNull Context context) {
        JSONArray jSONArray = new JSONArray();
        if (d.b(context, "android.permission.BLUETOOTH")) {
            d.a(jSONArray, j());
            d.a(jSONArray, D(context));
        }
        d.a(jSONArray, E(context));
        d.a(jSONArray, F(context));
        if (jSONArray.length() != 0) {
            return jSONArray;
        }
        return null;
    }

    @WorkerThread
    @Contract(pure = true)
    @Nullable
    private static JSONArray H(@NonNull Context context) {
        return null;
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static String I(@NonNull Context context) {
        UiModeManager uiModeManager = (UiModeManager) context.getSystemService("uimode");
        if (uiModeManager == null) {
            return null;
        }
        switch (uiModeManager.getCurrentModeType()) {
            case 0:
                return "Undefined";
            case 1:
                return "Normal";
            case 2:
                return "Desk";
            case 3:
                return "Car";
            case 4:
                return "Television";
            case 5:
                return "Appliance";
            case 6:
                return "Watch";
            case 7:
                return "VR_Headset";
            default:
                return null;
        }
    }

    @Contract(pure = true)
    @AnyThread
    private static boolean J(@NonNull Context context) {
        NotificationManager notificationManager;
        boolean z = true;
        if (Build.VERSION.SDK_INT < 24 || (notificationManager = (NotificationManager) context.getSystemService("notification")) == null) {
            if (Build.VERSION.SDK_INT >= 19) {
                try {
                    Object objInvoke = Class.forName("android.support.v4.app.NotificationManagerCompat").getMethod("from", Context.class).invoke(null, context);
                    return ((Boolean) objInvoke.getClass().getMethod("areNotificationsEnabled", new Class[0]).invoke(objInvoke, new Object[0])).booleanValue();
                } catch (Throwable unused) {
                }
            }
            return true;
        }
        if (Build.VERSION.SDK_INT >= 26) {
            List<NotificationChannel> notificationChannels = notificationManager.getNotificationChannels();
            Iterator<NotificationChannel> it = notificationChannels.iterator();
            while (it.hasNext()) {
                if (it.next().getImportance() != 0) {
                    z = false;
                }
            }
            if (z && !notificationChannels.isEmpty()) {
                return false;
            }
        }
        return notificationManager.areNotificationsEnabled();
    }

    @Contract(pure = true)
    @AnyThread
    private static double a(@NonNull Context context) {
        double d = Settings.System.getInt(context.getContentResolver(), "screen_brightness");
        Double.isNaN(d);
        double dRound = Math.round((d / 255.0d) * 10000.0d);
        Double.isNaN(dRound);
        return d.a(dRound / 10000.0d, 0.0d, 1.0d);
    }

    @WorkerThread
    @NonNull
    static InstallReferrer a(@NonNull Context context, @Size(min = 1) int i, @Size(min = 1) int i2, @Size(min = MediaDescriptionCompat.BT_FOLDER_TYPE_MIXED) double d) {
        int i3;
        InstallReferrer installReferrerA;
        long jA = d.a();
        Handler handler = new Handler(Looper.getMainLooper());
        String str = null;
        InstallReferrer installReferrer = null;
        int i4 = 0;
        int i5 = 0;
        while (true) {
            if (i5 >= i) {
                i3 = i4;
                installReferrerA = installReferrer;
                break;
            }
            int i6 = i4 + 1;
            a aVar = new a(context);
            handler.post(aVar);
            aVar.b(i2);
            d.a(InstallReferrer.KEY_ATTEMPT_COUNT, Integer.valueOf(i6), aVar.b);
            double dA = d.a() - jA;
            Double.isNaN(dA);
            d.a(InstallReferrer.KEY_DURATION, Double.valueOf(dA / 1000.0d), aVar.b);
            installReferrerA = a.a(aVar.b, true, str);
            if (installReferrerA.isValid() || !installReferrerA.isSupported()) {
                i3 = i6;
                break;
            }
            try {
                Thread.sleep(Math.round(1000.0d * d));
            } catch (InterruptedException e) {
                Tracker.a(4, "DPT", "getInstallRef", e);
            }
            i5++;
            i4 = i6;
            installReferrer = installReferrerA;
            str = null;
        }
        if (installReferrerA != null) {
            return installReferrerA;
        }
        double dA2 = d.a() - jA;
        Double.isNaN(dA2);
        return new InstallReferrer("", -1L, -1L, 4, false, i3, dA2 / 1000.0d);
    }

    @WorkerThread
    @Nullable
    private Object a(@NonNull Context context, @NonNull d dVar, @Nullable Object obj, @Nullable Object obj2, boolean z, @NonNull List<String> list, @Nullable JSONObject jSONObject) {
        Object objC = obj != null ? obj : dVar.c(this.b);
        if (obj == null || z || obj2 != null) {
            if (obj2 == null) {
                try {
                    obj2 = a(this, context, jSONObject, objC);
                } catch (Throwable th) {
                    Tracker.a(4, "DPT", "getValueNew", th);
                }
            }
            if (obj2 != null) {
                if (!list.contains(this.b)) {
                    list.add(this.b);
                }
                if (obj == null || !d.a(obj2, obj)) {
                    dVar.a(this.b, obj2);
                    dVar.a(this.b + "_ts", (Object) Integer.valueOf((int) (d.a() / 1000)));
                    if (!d.a(obj2, objC)) {
                        dVar.a(this.b + "_upd", (Object) true);
                    }
                }
            }
        }
        return obj2;
    }

    /* JADX WARN: Can't fix incorrect switch cases order, some code will duplicate */
    /* JADX WARN: Code duplicated, block: B:137:0x020a  */
    @WorkerThread
    @VisibleForTesting
    @Nullable
    static Object a(@NonNull c cVar, @NonNull Context context, @Nullable JSONObject jSONObject, @Nullable Object obj) {
        switch (cVar.b) {
            case "platform":
                return Constants.PLATFORM;
            case "screen_brightness":
                return Double.valueOf(a(context));
            case "device_orientation":
                return b(context);
            case "network_conn_type":
                return c(context);
            case "volume":
                return d(context);
            case "ssid":
                return e(context);
            case "bssid":
                return f(context);
            case "carrier_name":
                return g(context);
            case "adid":
                return h(context);
            case "fire_adid":
                return i(context);
            case "device_limit_tracking":
                return Boolean.valueOf(q(context));
            case "fb_attribution_id":
                return t(context);
            case "device":
                return a();
            case "disp_h":
                return j(context);
            case "disp_w":
                return k(context);
            case "package":
                return l(context);
            case "installed_date":
                return Integer.valueOf(m(context));
            case "app_version":
                return n(context);
            case "app_short_string":
                return o(context);
            case "android_id":
                return p(context);
            case "os_version":
                return b();
            case "ids":
                return u(context);
            case "is_genuine":
                return Boolean.valueOf(c());
            case "screen_dpi":
                return Integer.valueOf(v(context));
            case "screen_inches":
                return w(context);
            case "manufacturer":
                return d();
            case "product_name":
                return e();
            case "architecture":
                return f();
            case "battery_status":
                return x(context);
            case "battery_level":
                return y(context);
            case "device_cores":
                return Integer.valueOf(g());
            case "signal_bars":
                return z(context);
            case "installer_package":
                return A(context);
            case "instant_app":
                return Boolean.valueOf(B(context));
            case "locale":
            case "language":
                return h();
            case "timezone":
                return i();
            case "bluetooth_name":
                return C(context);
            case "connected_devices":
                return G(context);
            case "capabilities":
                return H(context);
            case "ui_mode":
                return I(context);
            case "notifications_enabled":
                return Boolean.valueOf(J(context));
            case "install_referrer":
                return a(context, jSONObject);
            case "location":
                return a(context, jSONObject, obj);
            default:
                return null;
        }
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String a() {
        return Build.MODEL + "-" + Build.BRAND;
    }

    @WorkerThread
    @Nullable
    private static JSONObject a(@NonNull Context context, @IntRange(from = 10, to = 10000) int i, @IntRange(from = MediaDescriptionCompat.BT_FOLDER_TYPE_ARTISTS, to = 60) int i2, @IntRange(from = 15, to = 604800) int i3) {
        GoogleApiClient googleApiClientBuild;
        Tracker.a(5, "DPT", "getWithGoogle", new Object[0]);
        try {
            googleApiClientBuild = new GoogleApiClient.Builder(context).addApi(LocationServices.API).build();
        } catch (Throwable th) {
            Tracker.a(5, "DPT", "getWithGoogle", th);
            googleApiClientBuild = null;
        }
        if (googleApiClientBuild == null) {
            Tracker.a(4, "DPT", "getWithGoogle", "Failed to connect to Google Play Services");
            return null;
        }
        ConnectionResult connectionResultBlockingConnect = googleApiClientBuild.blockingConnect(2L, TimeUnit.SECONDS);
        if (!connectionResultBlockingConnect.isSuccess()) {
            Tracker.a(4, "DPT", "getWithGoogle", connectionResultBlockingConnect.getErrorMessage());
            return new JSONObject();
        }
        C0015c c0015c = new C0015c();
        b.a(c0015c.b, LocationServices.FusedLocationApi.getLastLocation(googleApiClientBuild), c0015c.d);
        if (b.a(c0015c.b, i, i3)) {
            googleApiClientBuild.disconnect();
            Tracker.a(4, "DPT", "getWithGoogle", "Returning Last Known");
            return c0015c.b;
        }
        try {
            LocationRequest numUpdates = new LocationRequest().setNumUpdates(1);
            if (i < 50) {
                numUpdates.setPriority(100);
            } else if (i < 1000) {
                numUpdates.setPriority(102);
            } else if (i < 10000) {
                numUpdates.setPriority(104);
            } else {
                numUpdates.setPriority(105);
            }
            LocationServices.FusedLocationApi.requestLocationUpdates(googleApiClientBuild, numUpdates, c0015c).setResultCallback(c0015c, i2, TimeUnit.SECONDS);
        } catch (Exception e) {
            Tracker.a(4, "DPT", "getWithGoogle", e);
        }
        c0015c.a(i2);
        LocationServices.FusedLocationApi.removeLocationUpdates(googleApiClientBuild, c0015c);
        googleApiClientBuild.disconnect();
        return c0015c.a();
    }

    @WorkerThread
    @Nullable
    private static JSONObject a(@NonNull Context context, @IntRange(from = 10, to = 10000) int i, @IntRange(from = MediaDescriptionCompat.BT_FOLDER_TYPE_ARTISTS, to = 60) int i2, @IntRange(from = 15, to = 604800) int i3, @NonNull String str) {
        Tracker.a(5, "DPT", "getLocation", new Object[0]);
        if (!d.a(context, "android.permission.ACCESS_FINE_LOCATION") && !d.a(context, "android.permission.ACCESS_COARSE_LOCATION")) {
            Tracker.a(3, "DPT", "getLocation", "Missing Permission: android.permission.ACCESS_FINE_LOCATION android.permission.ACCESS_COARSE_LOCATION");
            return null;
        }
        int iIsGooglePlayServicesAvailable = -1;
        if ("auto".equalsIgnoreCase(str) || "googleplay".equalsIgnoreCase(str)) {
            try {
                iIsGooglePlayServicesAvailable = GoogleApiAvailability.getInstance().isGooglePlayServicesAvailable(context);
            } catch (Throwable unused) {
                Tracker.a(4, "DPT", "getLocation", "Missing Google Play Services");
            }
        }
        JSONObject jSONObjectA = iIsGooglePlayServicesAvailable == 0 ? a(context, i, i2, i3) : null;
        if (jSONObjectA == null) {
            return ("auto".equalsIgnoreCase(str) || "device".equalsIgnoreCase(str)) ? b(context, i, i2, i3) : jSONObjectA;
        }
        return jSONObjectA;
    }

    @NonNull
    static JSONObject a(@NonNull Context context, @Nullable JSONObject jSONObject) {
        int iA;
        int iA2 = 10;
        double dA = 1.0d;
        if (jSONObject != null) {
            iA = jSONObject.has("install_referrer_attempts") ? d.a(d.b(jSONObject.opt("install_referrer_attempts"), 2), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED) : 2;
            iA2 = jSONObject.has("install_referrer_wait") ? d.a(d.b(jSONObject.opt("install_referrer_wait"), 10), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED) : 10;
            if (jSONObject.has("install_referrer_retry_wait")) {
                dA = d.a(d.a(jSONObject.opt("install_referrer_retry_wait"), 1.0d), 0.0d, Double.MAX_VALUE);
            }
        } else {
            iA = 2;
        }
        Tracker.a(4, "DPT", "getInstallRef", "Attempts: " + iA, "AttemptWait: " + iA2, "AttemptRetryWait: " + dA);
        return a.a(a(context, iA, iA2, dA));
    }

    @WorkerThread
    @Nullable
    private static JSONObject a(@NonNull Context context, @Nullable JSONObject jSONObject, @Nullable Object obj) {
        String strA = "auto";
        int iA = 50;
        int iA2 = 10;
        int iA3 = 90;
        if (jSONObject != null) {
            iA = jSONObject.has("accuracy") ? d.a(d.b(jSONObject.opt("accuracy"), 50), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED) : 50;
            iA2 = jSONObject.has("timeout") ? d.a(d.b(jSONObject.opt("timeout"), 10), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED) : 10;
            iA3 = jSONObject.has("staleness") ? d.a(d.b(jSONObject.opt("staleness"), 90), 0, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED) : 90;
            if (jSONObject.has("mode")) {
                strA = d.a(jSONObject.opt("mode"), "auto");
            }
        }
        Tracker.a(4, "DPT", "getLocation11", "Accuracy: " + iA, "Timeout: " + iA2, "Staleness: " + iA3, "Mode: " + strA);
        JSONObject jSONObject2 = obj instanceof JSONObject ? (JSONObject) obj : null;
        if (!b.a(jSONObject2, iA, iA3)) {
            return a(context, iA, iA2, iA3, strA);
        }
        Tracker.a(4, "DPT", "getLocation11", "Returning Cached");
        return jSONObject2;
    }

    @WorkerThread
    static void a(@NonNull Context context, @NonNull d dVar, @NonNull JSONObject jSONObject, @NonNull JSONObject jSONObject2, @NonNull List<String> list, @Nullable JSONArray jSONArray, @Nullable JSONArray jSONArray2, int i, @NonNull JSONObject jSONObject3) {
        boolean z = i == 4;
        boolean z2 = i == 1;
        for (int i2 = 0; i2 < a.length; i2++) {
            c cVar = a[i2];
            if (a(cVar, i, jSONArray2, jSONArray)) {
                Tracker.a(5, "DPT", "get", i + "," + cVar.b);
                cVar.a(context, dVar, jSONObject3, z, z2, list, jSONObject2.opt(cVar.b), d.f(jSONObject.opt(cVar.b)));
            }
        }
    }

    @WorkerThread
    private void a(@NonNull Context context, @NonNull d dVar, @NonNull JSONObject jSONObject, boolean z, boolean z2, @NonNull List<String> list, @Nullable Object obj, @Nullable JSONObject jSONObject2) {
        synchronized (this) {
            Object objA = a(dVar, z, list.contains(this.b));
            Object objA2 = a(context, dVar, objA, obj, z, list, jSONObject2);
            boolean zA = d.a(dVar.c(this.b + "_upd"), false);
            Tracker.a(4, "DPT", "addToPayload", this.b + ": " + objA + "," + objA2 + " hasUpdated: " + zA + " isEqual: " + d.a(objA2, objA));
            a(jSONObject, objA2, objA, z, zA);
            if (z2 || z) {
                dVar.a(this.b + "_upd", (Object) false);
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:13:0x0017  */
    @AnyThread
    private void a(@NonNull JSONObject jSONObject, @Nullable Object obj, @Nullable Object obj2, boolean z, boolean z2) {
        String str;
        if (z && obj != null) {
            if (!z2) {
                try {
                    if (d.a(obj, obj2)) {
                        if (z) {
                        }
                        if (z) {
                        }
                        Tracker.a(5, "DPT", "addToData", "Skip");
                        return;
                    }
                } catch (JSONException e) {
                    Tracker.a(4, "DPT", "addToData", e);
                    return;
                }
            }
            str = this.b;
        } else {
            if (!z || obj == null) {
                if (!z || obj2 == null) {
                    Tracker.a(5, "DPT", "addToData", "Skip");
                    return;
                } else {
                    a(jSONObject, this.b, obj2);
                    return;
                }
            }
            str = this.b;
        }
        a(jSONObject, str, obj);
    }

    private void a(@NonNull JSONObject jSONObject, @NonNull String str, @NonNull Object obj) throws JSONException {
        if ((obj instanceof JSONObject) && ((JSONObject) obj).length() == 0) {
            return;
        }
        if ((obj instanceof JSONArray) && ((JSONArray) obj).length() == 0) {
            return;
        }
        jSONObject.put(str, obj);
    }

    @AnyThread
    static boolean a(@NonNull c cVar, int i, @Nullable JSONArray jSONArray, @Nullable JSONArray jSONArray2) {
        if (jSONArray2 != null) {
            if (d.a(jSONArray2, cVar.b)) {
                return false;
            }
        } else if (i != 0) {
            return false;
        }
        if (cVar.d != null) {
            for (int i2 : cVar.d) {
                if (i2 == i) {
                    return true;
                }
            }
        }
        if (jSONArray != null && cVar.e != null) {
            for (int i3 : cVar.e) {
                if (i3 == i && d.a(jSONArray, cVar.b)) {
                    return true;
                }
            }
        }
        return false;
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String b() {
        return "Android " + Build.VERSION.RELEASE;
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String b(@NonNull Context context) {
        return context.getResources().getConfiguration().orientation == 2 ? "landscape" : "portrait";
    }

    @WorkerThread
    @NonNull
    private static JSONObject b(@NonNull Context context, @IntRange(from = 10, to = 10000) int i, @IntRange(from = MediaDescriptionCompat.BT_FOLDER_TYPE_ARTISTS, to = 60) int i2, @IntRange(from = 15, to = 604800) int i3) {
        Tracker.a(5, "DPT", "getWithDevice", new Object[0]);
        b bVar = new b("device");
        LocationManager locationManager = (LocationManager) context.getSystemService("location");
        if (locationManager == null) {
            return bVar.a();
        }
        if (i < 50 && d.a(context, "android.permission.ACCESS_FINE_LOCATION")) {
            b.a(bVar.b, locationManager.getLastKnownLocation("gps"), bVar.d);
        }
        if (bVar.b.length() == 0 && i < 10000) {
            b.a(bVar.b, locationManager.getLastKnownLocation("network"), bVar.d);
        }
        if (bVar.b.length() == 0) {
            b.a(bVar.b, locationManager.getLastKnownLocation("passive"), bVar.d);
        }
        if (b.a(bVar.b, i, i3)) {
            Tracker.a(4, "DPT", "getWithDevice", "Returning Last Known");
            return bVar.b;
        }
        try {
            Criteria criteria = new Criteria();
            if (i >= 50 || !d.a(context, "android.permission.ACCESS_FINE_LOCATION")) {
                if (i < 10000) {
                    criteria.setAccuracy(2);
                    criteria.setPowerRequirement(2);
                } else {
                    criteria.setAccuracy(2);
                    criteria.setPowerRequirement(1);
                }
                criteria.setAltitudeRequired(true);
                criteria.setBearingRequired(true);
                criteria.setSpeedRequired(true);
                locationManager.requestSingleUpdate(criteria, bVar, (Looper) null);
                bVar.a(i2);
                locationManager.removeUpdates(bVar);
                return bVar.a();
            }
            criteria.setAccuracy(1);
            criteria.setPowerRequirement(3);
            criteria.setCostAllowed(true);
            criteria.setAltitudeRequired(true);
            criteria.setBearingRequired(true);
            criteria.setSpeedRequired(true);
            locationManager.requestSingleUpdate(criteria, bVar, (Looper) null);
        } catch (Exception e) {
            Tracker.a(4, "DPT", "getWithDevice", e);
        }
        bVar.a(i2);
        locationManager.removeUpdates(bVar);
        return bVar.a();
    }

    @Contract(pure = true)
    @Nullable
    @AnyThread
    @RequiresPermission("android.permission.ACCESS_NETWORK_STATE")
    private static String c(@NonNull Context context) {
        ConnectivityManager connectivityManager;
        if (!d.b(context, "android.permission.ACCESS_NETWORK_STATE") || (connectivityManager = (ConnectivityManager) context.getSystemService("connectivity")) == null) {
            return null;
        }
        NetworkInfo activeNetworkInfo = connectivityManager.getActiveNetworkInfo();
        if (activeNetworkInfo == null || !activeNetworkInfo.isConnected()) {
            return "none";
        }
        int type = activeNetworkInfo.getType();
        if (type == 0 || type == 4 || type == 5 || type == 2 || type == 3) {
            return "cellular";
        }
        return type == 9 ? "wired" : "wifi";
    }

    @WorkerThread
    @Contract(pure = true)
    private static boolean c() {
        String str = Build.TAGS;
        if (str != null && str.contains("test-keys")) {
            return false;
        }
        for (String str2 : new String[]{"/system/app/Superuser.apk", "/sbin/su", "/system/bin/su", "/system/xbin/su", "/data/local/xbin/su", "/data/local/bin/su", "/system/sd/xbin/su", "/system/bin/failsafe/su", "/data/local/su", "/su/bin/su"}) {
            if (new File(str2).exists()) {
                return false;
            }
        }
        return true;
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static Double d(@NonNull Context context) {
        AudioManager audioManager = (AudioManager) context.getSystemService("audio");
        if (audioManager == null) {
            return null;
        }
        double streamVolume = audioManager.getStreamVolume(3);
        Double.isNaN(streamVolume);
        double streamMaxVolume = audioManager.getStreamMaxVolume(3);
        Double.isNaN(streamMaxVolume);
        double dRound = Math.round(((streamVolume * 1.0d) / streamMaxVolume) * 10000.0d);
        Double.isNaN(dRound);
        return Double.valueOf(d.a(dRound / 10000.0d, 0.0d, 1.0d));
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String d() {
        return Build.MANUFACTURER;
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String e() {
        return Build.PRODUCT;
    }

    @Contract(pure = true)
    @Nullable
    @AnyThread
    @RequiresPermission("android.permission.ACCESS_WIFI_STATE")
    private static String e(@NonNull Context context) {
        WifiManager wifiManager;
        if (d.b(context, "android.permission.ACCESS_WIFI_STATE") && (wifiManager = (WifiManager) context.getApplicationContext().getSystemService("wifi")) != null) {
            return wifiManager.getConnectionInfo().getSSID();
        }
        return null;
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static String f() {
        return System.getProperty("os.arch");
    }

    @Contract(pure = true)
    @Nullable
    @AnyThread
    @RequiresPermission("android.permission.ACCESS_WIFI_STATE")
    private static String f(@NonNull Context context) {
        WifiManager wifiManager;
        if (d.b(context, "android.permission.ACCESS_WIFI_STATE") && (wifiManager = (WifiManager) context.getApplicationContext().getSystemService("wifi")) != null) {
            return wifiManager.getConnectionInfo().getBSSID();
        }
        return null;
    }

    @Contract(pure = true)
    @AnyThread
    private static int g() {
        return d.a(Runtime.getRuntime().availableProcessors(), 1, ActivityChooserView.ActivityChooserViewAdapter.MAX_ACTIVITY_COUNT_UNLIMITED);
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static String g(@NonNull Context context) {
        TelephonyManager telephonyManager = (TelephonyManager) context.getSystemService("phone");
        if (telephonyManager == null) {
            return null;
        }
        return telephonyManager.getNetworkOperatorName();
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String h() {
        return Locale.getDefault().getLanguage() + "-" + Locale.getDefault().getCountry();
    }

    @WorkerThread
    @Contract(pure = true)
    @Nullable
    private static String h(@NonNull Context context) {
        AdvertisingIdClient.Info advertisingIdInfo = AdvertisingIdClient.getAdvertisingIdInfo(context);
        if (advertisingIdInfo == null) {
            return null;
        }
        return advertisingIdInfo.getId();
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String i() {
        return TimeZone.getDefault().getID();
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static String i(@NonNull Context context) {
        return Settings.Secure.getString(context.getContentResolver(), "advertising_id");
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static Integer j(@NonNull Context context) {
        Display defaultDisplay;
        Point point;
        WindowManager windowManager = (WindowManager) context.getSystemService("window");
        if (windowManager == null || (defaultDisplay = windowManager.getDefaultDisplay()) == null) {
            return null;
        }
        if (Build.VERSION.SDK_INT >= 17) {
            point = new Point();
            defaultDisplay.getRealSize(point);
        } else {
            point = new Point();
            defaultDisplay.getSize(point);
        }
        return Integer.valueOf(point.y);
    }

    @WorkerThread
    @NonNull
    private static JSONArray j() {
        JSONArray jSONArray = new JSONArray();
        try {
            BluetoothAdapter defaultAdapter = BluetoothAdapter.getDefaultAdapter();
            if (defaultAdapter != null && defaultAdapter.isEnabled()) {
                Set<BluetoothDevice> bondedDevices = defaultAdapter.getBondedDevices();
                if (bondedDevices != null) {
                    Iterator<BluetoothDevice> it = bondedDevices.iterator();
                    while (it.hasNext()) {
                        String str = "BT-PAIRED: " + it.next().getName();
                        if (!d.a(jSONArray, str)) {
                            jSONArray.put(str);
                        }
                    }
                }
                if (Build.VERSION.SDK_INT >= 18) {
                    if (defaultAdapter.getProfileConnectionState(1) == 2 && !d.a(jSONArray, "BT-PROFILE: HEADSET")) {
                        jSONArray.put("BT-PROFILE: HEADSET");
                    }
                    if (defaultAdapter.getProfileConnectionState(2) == 2 && !d.a(jSONArray, "BT-PROFILE: A2DP")) {
                        jSONArray.put("BT-PROFILE: A2DP");
                    }
                    if (defaultAdapter.getProfileConnectionState(3) == 2 && !d.a(jSONArray, "BT-PROFILE: HEALTH")) {
                        jSONArray.put("BT-PROFILE: HEALTH");
                    }
                    if (Build.VERSION.SDK_INT >= 18) {
                        if (defaultAdapter.getProfileConnectionState(7) == 2 && !d.a(jSONArray, "BT-PROFILE: GATT")) {
                            jSONArray.put("BT-PROFILE: GATT");
                        }
                        if (defaultAdapter.getProfileConnectionState(8) == 2 && !d.a(jSONArray, "BT-PROFILE: GATT_SERVER")) {
                            jSONArray.put("BT-PROFILE: GATT_SERVER");
                        }
                    }
                    if (Build.VERSION.SDK_INT >= 23 && defaultAdapter.getProfileConnectionState(10) == 2 && !d.a(jSONArray, "BT-PROFILE: SAP")) {
                        jSONArray.put("BT-PROFILE: SAP");
                    }
                }
                return jSONArray;
            }
            return jSONArray;
        } catch (Throwable th) {
            Tracker.a(4, "DPT", "devicesBtPair", th);
        }
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static Integer k(@NonNull Context context) {
        Display defaultDisplay;
        Point point;
        WindowManager windowManager = (WindowManager) context.getSystemService("window");
        if (windowManager == null || (defaultDisplay = windowManager.getDefaultDisplay()) == null) {
            return null;
        }
        if (Build.VERSION.SDK_INT >= 17) {
            point = new Point();
            defaultDisplay.getRealSize(point);
        } else {
            point = new Point();
            defaultDisplay.getSize(point);
        }
        return Integer.valueOf(point.x);
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String l(@NonNull Context context) {
        return context.getPackageName();
    }

    @Contract(pure = true)
    @AnyThread
    private static int m(@NonNull Context context) {
        return (int) (context.getPackageManager().getPackageInfo(context.getPackageName(), 0).firstInstallTime / 1000);
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String n(@NonNull Context context) {
        return context.getApplicationInfo().loadLabel(context.getPackageManager()).toString() + " " + context.getPackageManager().getPackageInfo(context.getPackageName(), 0).versionCode;
    }

    @Contract(pure = true)
    @NonNull
    @AnyThread
    private static String o(@NonNull Context context) {
        return context.getPackageManager().getPackageInfo(context.getPackageName(), 0).versionName;
    }

    @Contract(pure = true)
    @NonNull
    @SuppressLint({"HardwareIds"})
    @AnyThread
    private static String p(@NonNull Context context) {
        return Settings.Secure.getString(context.getContentResolver(), "android_id");
    }

    @WorkerThread
    @Contract(pure = true)
    private static boolean q(@NonNull Context context) {
        try {
            return r(context);
        } catch (UnsupportedOperationException e) {
            Tracker.a(4, "DPT", "getDeviceLimi", e);
            return s(context);
        }
    }

    @Contract(pure = true)
    @AnyThread
    private static boolean r(@NonNull Context context) {
        try {
            int i = Settings.Secure.getInt(context.getContentResolver(), "limit_ad_tracking", -1);
            if (i >= 0) {
                Tracker.a(5, "DPT", "getFireDevice", "Kindle Fire");
                return i != 0;
            }
        } catch (Throwable th) {
            Tracker.a(4, "DPT", "getFireDevice", th);
        }
        throw new UnsupportedOperationException("Unsupported Device");
    }

    @WorkerThread
    @Contract(pure = true)
    private static boolean s(@NonNull Context context) {
        try {
            AdvertisingIdClient.Info advertisingIdInfo = AdvertisingIdClient.getAdvertisingIdInfo(context);
            if (advertisingIdInfo != null) {
                return advertisingIdInfo.isLimitAdTrackingEnabled();
            }
        } catch (Throwable th) {
            Tracker.a(4, "DPT", "getGoogleDevi", th);
        }
        throw new UnsupportedOperationException("Unsupported Device");
    }

    @WorkerThread
    @Contract(pure = true)
    @Nullable
    private static String t(@NonNull Context context) {
        int columnIndex;
        Cursor cursorQuery = context.getContentResolver().query(Uri.parse("content://com.facebook.katana.provider.AttributionIdProvider"), new String[]{"aid"}, null, null, null);
        String string = null;
        if (cursorQuery == null) {
            return null;
        }
        if (cursorQuery.moveToFirst() && (columnIndex = cursorQuery.getColumnIndex("aid")) != -1) {
            string = cursorQuery.getString(columnIndex);
        }
        cursorQuery.close();
        return string;
    }

    @Contract(pure = true)
    @Nullable
    @AnyThread
    @RequiresPermission("android.permission.GET_ACCOUNTS")
    private static JSONObject u(@NonNull Context context) {
        if (!d.a(context, "android.permission.GET_ACCOUNTS")) {
            Tracker.a(4, "DPT", "ids", "Missing Permission: android.permission.GET_ACCOUNTS");
            return null;
        }
        JSONArray jSONArray = new JSONArray();
        try {
            Class<?> cls = Class.forName("android.accounts.AccountManager");
            Field field = Class.forName("android.accounts.Account").getField("name");
            Object objInvoke = cls.getMethod("get", Context.class).invoke(null, context);
            for (Object obj : (Object[]) objInvoke.getClass().getMethod("getAccounts", new Class[0]).invoke(objInvoke, new Object[0])) {
                String str = (String) field.get(obj);
                if (Patterns.EMAIL_ADDRESS.matcher(str).matches()) {
                    d.a((Object) str, jSONArray, false);
                }
            }
        } catch (Throwable th) {
            Tracker.a(4, "DPT", "getIds", th);
        }
        if (jSONArray.length() <= 0) {
            return null;
        }
        JSONObject jSONObject = new JSONObject();
        d.a(NotificationCompat.CATEGORY_EMAIL, d.a(jSONArray).replaceAll("\"", ""), jSONObject);
        return jSONObject;
    }

    @Contract(pure = true)
    @AnyThread
    private static int v(@NonNull Context context) {
        return context.getResources().getDisplayMetrics().densityDpi;
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static Double w(@NonNull Context context) {
        DisplayMetrics displayMetrics = context.getResources().getDisplayMetrics();
        if (displayMetrics == null) {
            return null;
        }
        double dRound = Math.round(Math.sqrt(Math.pow(displayMetrics.widthPixels / displayMetrics.xdpi, 2.0d) + Math.pow(displayMetrics.heightPixels / displayMetrics.ydpi, 2.0d)) * 10.0d);
        Double.isNaN(dRound);
        return Double.valueOf(dRound / 10.0d);
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static String x(@NonNull Context context) {
        Intent intentRegisterReceiver = context.registerReceiver(null, new IntentFilter("android.intent.action.BATTERY_CHANGED"));
        if (intentRegisterReceiver == null || !intentRegisterReceiver.hasExtra("status")) {
            return null;
        }
        switch (intentRegisterReceiver.getIntExtra("status", -1)) {
            case 2:
                return "charging";
            case 3:
                return "discharging";
            case 4:
                return "not_charging";
            case 5:
                return MessengerShareContentUtility.WEBVIEW_RATIO_FULL;
            default:
                return "unknown";
        }
    }

    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static Integer y(@NonNull Context context) {
        Intent intentRegisterReceiver = context.registerReceiver(null, new IntentFilter("android.intent.action.BATTERY_CHANGED"));
        if (intentRegisterReceiver == null || !intentRegisterReceiver.hasExtra("level")) {
            return null;
        }
        return Integer.valueOf(d.a(intentRegisterReceiver.getIntExtra("level", -1), 0, 100));
    }

    /* JADX WARN: Code duplicated, block: B:43:0x008f A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:44:0x0090  */
    @Contract(pure = true)
    @AnyThread
    @Nullable
    private static Integer z(@NonNull Context context) {
        TelephonyManager telephonyManager;
        List<CellInfo> allCellInfo;
        int level;
        if (!(d.a(context, "android.permission.ACCESS_COARSE_LOCATION") || d.a(context, "android.permission.ACCESS_FINE_LOCATION")) || Build.VERSION.SDK_INT < 17 || (telephonyManager = (TelephonyManager) context.getSystemService("phone")) == null || (allCellInfo = telephonyManager.getAllCellInfo()) == null) {
            return null;
        }
        for (CellInfo cellInfo : allCellInfo) {
            if (cellInfo.isRegistered()) {
                if (cellInfo instanceof CellInfoGsm) {
                    level = ((CellInfoGsm) cellInfo).getCellSignalStrength().getLevel();
                } else if (cellInfo instanceof CellInfoCdma) {
                    level = ((CellInfoCdma) cellInfo).getCellSignalStrength().getLevel();
                } else if (cellInfo instanceof CellInfoLte) {
                    level = ((CellInfoLte) cellInfo).getCellSignalStrength().getLevel();
                } else if (Build.VERSION.SDK_INT >= 18 && (cellInfo instanceof CellInfoWcdma)) {
                    level = ((CellInfoWcdma) cellInfo).getCellSignalStrength().getLevel();
                }
                if (level == -1) {
                    return null;
                }
                return Integer.valueOf(d.a(level * 25, 0, 100));
            }
        }
        level = -1;
        if (level == -1) {
            return null;
        }
        return Integer.valueOf(d.a(level * 25, 0, 100));
    }

    @AnyThread
    @Nullable
    final Object a(@NonNull d dVar, boolean z, boolean z2) {
        Object objC = dVar.c(this.b);
        if (objC == null) {
            return null;
        }
        if (z) {
            return objC;
        }
        if (this.c == -1) {
            if (z2) {
                return objC;
            }
            return null;
        }
        Integer numC = d.c(dVar.c(this.b + "_ts"));
        if (numC == null || numC.intValue() + this.c < d.a() / 1000) {
            return null;
        }
        return objC;
    }
}
