package com.helpshift.util;

import android.text.Spannable;
import android.text.SpannableString;
import android.text.method.LinkMovementMethod;
import android.text.method.MovementMethod;
import android.text.style.URLSpan;
import android.util.Patterns;
import android.view.View;
import android.webkit.WebView;
import android.widget.TextView;
import java.io.UnsupportedEncodingException;
import java.net.URLEncoder;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Comparator;
import java.util.Locale;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/* JADX INFO: loaded from: classes.dex */
public class HSLinkify {
    public static final int ALL = 15;
    private static final int EMAIL_ADDRESSES = 2;
    private static final int MAP_ADDRESSES = 8;
    private static final int PHONE_NUMBERS = 4;
    public static final int WEB_URLS = 1;
    private static final MatchFilter sUrlMatchFilter = new MatchFilter() { // from class: com.helpshift.util.HSLinkify.1
        @Override // com.helpshift.util.HSLinkify.MatchFilter
        public final boolean acceptMatch(CharSequence charSequence, int i, int i2) {
            return i == 0 || charSequence.charAt(i - 1) != '@';
        }
    };

    public interface LinkClickListener {
        void onLinkClicked(String str);
    }

    public interface MatchFilter {
        boolean acceptMatch(CharSequence charSequence, int i, int i2);
    }

    public interface TransformFilter {
        String transformUrl(Matcher matcher, String str);
    }

    private static boolean addLinks(Spannable spannable, int i, final LinkClickListener linkClickListener) {
        int i2;
        int iIndexOf;
        String[] strArr;
        boolean z;
        String[] strArr2;
        boolean z2;
        if (i == 0) {
            return false;
        }
        URLSpan[] uRLSpanArr = (URLSpan[]) spannable.getSpans(0, spannable.length(), URLSpan.class);
        for (int length = uRLSpanArr.length - 1; length >= 0; length--) {
            spannable.removeSpan(uRLSpanArr[length]);
        }
        ArrayList<LinkSpec> arrayList = new ArrayList();
        if ((i & 1) != 0) {
            Matcher matcher = Patterns.WEB_URL.matcher(spannable);
            while (matcher.find()) {
                int iStart = matcher.start();
                int iEnd = matcher.end();
                if (sUrlMatchFilter == null || sUrlMatchFilter.acceptMatch(spannable, iStart, iEnd)) {
                    LinkSpec linkSpec = new LinkSpec();
                    String strGroup = matcher.group(0);
                    String[] strArr3 = {"http://", "https://", "rtsp://"};
                    int i3 = 0;
                    while (true) {
                        if (i3 >= strArr3.length) {
                            strArr2 = strArr3;
                            z2 = false;
                            break;
                        }
                        int i4 = i3;
                        strArr2 = strArr3;
                        if (strGroup.regionMatches(true, 0, strArr3[i3], 0, strArr3[i3].length())) {
                            if (!strGroup.regionMatches(false, 0, strArr2[i4], 0, strArr2[i4].length())) {
                                strGroup = strArr2[i4] + strGroup.substring(strArr2[i4].length());
                            }
                            z2 = true;
                            break;
                        }
                        i3 = i4 + 1;
                        strArr3 = strArr2;
                    }
                    if (!z2) {
                        strGroup = strArr2[0] + strGroup;
                    }
                    linkSpec.url = strGroup;
                    linkSpec.start = iStart;
                    linkSpec.end = iEnd;
                    arrayList.add(linkSpec);
                }
            }
        }
        if ((i & 2) != 0) {
            Matcher matcher2 = Patterns.EMAIL_ADDRESS.matcher(spannable);
            while (matcher2.find()) {
                int iStart2 = matcher2.start();
                int iEnd2 = matcher2.end();
                LinkSpec linkSpec2 = new LinkSpec();
                String strGroup2 = matcher2.group(0);
                String[] strArr4 = {"mailto:"};
                int i5 = 0;
                while (true) {
                    if (i5 >= strArr4.length) {
                        strArr = strArr4;
                        z = false;
                        break;
                    }
                    int i6 = i5;
                    strArr = strArr4;
                    if (strGroup2.regionMatches(true, 0, strArr4[i5], 0, strArr4[i5].length())) {
                        if (!strGroup2.regionMatches(false, 0, strArr[i6], 0, strArr[i6].length())) {
                            strGroup2 = strArr[i6] + strGroup2.substring(strArr[i6].length());
                        }
                        z = true;
                        break;
                    }
                    i5 = i6 + 1;
                    strArr4 = strArr;
                }
                if (!z) {
                    strGroup2 = strArr[0] + strGroup2;
                }
                linkSpec2.url = strGroup2;
                linkSpec2.start = iStart2;
                linkSpec2.end = iEnd2;
                arrayList.add(linkSpec2);
            }
        }
        if ((i & 8) != 0) {
            String string = spannable.toString();
            int i7 = 0;
            while (true) {
                try {
                    String strFindAddress = WebView.findAddress(string);
                    if (strFindAddress == null || (iIndexOf = string.indexOf(strFindAddress)) < 0) {
                        break;
                        break;
                    }
                    LinkSpec linkSpec3 = new LinkSpec();
                    int length2 = strFindAddress.length() + iIndexOf;
                    linkSpec3.start = iIndexOf + i7;
                    i7 += length2;
                    linkSpec3.end = i7;
                    string = string.substring(length2);
                    try {
                        linkSpec3.url = "geo:0,0?q=" + URLEncoder.encode(strFindAddress, "UTF-8");
                        arrayList.add(linkSpec3);
                    } catch (UnsupportedEncodingException unused) {
                    }
                } catch (UnsupportedOperationException unused2) {
                }
            }
        }
        if ((i & 4) != 0) {
            Matcher matcher3 = Patterns.PHONE.matcher(spannable);
            while (matcher3.find()) {
                String strGroup3 = matcher3.group();
                if (strGroup3.length() >= 6) {
                    LinkSpec linkSpec4 = new LinkSpec();
                    linkSpec4.url = "tel:" + strGroup3;
                    linkSpec4.start = matcher3.start();
                    linkSpec4.end = matcher3.end();
                    arrayList.add(linkSpec4);
                }
            }
        }
        Collections.sort(arrayList, new Comparator<LinkSpec>() { // from class: com.helpshift.util.HSLinkify.2
            @Override // java.util.Comparator
            public final boolean equals(Object obj) {
                return false;
            }

            @Override // java.util.Comparator
            public final int compare(LinkSpec linkSpec5, LinkSpec linkSpec6) {
                if (linkSpec5.start < linkSpec6.start) {
                    return -1;
                }
                if (linkSpec5.start <= linkSpec6.start && linkSpec5.end >= linkSpec6.end) {
                    return linkSpec5.end > linkSpec6.end ? -1 : 0;
                }
                return 1;
            }
        });
        int size = arrayList.size();
        int i8 = 0;
        while (i8 < size - 1) {
            LinkSpec linkSpec5 = (LinkSpec) arrayList.get(i8);
            int i9 = i8 + 1;
            LinkSpec linkSpec6 = (LinkSpec) arrayList.get(i9);
            if (linkSpec5.start <= linkSpec6.start && linkSpec5.end > linkSpec6.start) {
                if (linkSpec6.end > linkSpec5.end && linkSpec5.end - linkSpec5.start <= linkSpec6.end - linkSpec6.start) {
                    i2 = linkSpec5.end - linkSpec5.start < linkSpec6.end - linkSpec6.start ? i8 : -1;
                } else {
                    i2 = i9;
                }
                if (i2 != -1) {
                    arrayList.remove(i2);
                    size--;
                }
            }
            i8 = i9;
        }
        if (arrayList.size() == 0) {
            return false;
        }
        for (final LinkSpec linkSpec7 : arrayList) {
            spannable.setSpan(new URLSpan(linkSpec7.url) { // from class: com.helpshift.util.HSLinkify.3
                @Override // android.text.style.URLSpan, android.text.style.ClickableSpan
                public void onClick(View view) {
                    super.onClick(view);
                    if (linkClickListener != null) {
                        linkClickListener.onLinkClicked(linkSpec7.url);
                    }
                }
            }, linkSpec7.start, linkSpec7.end, 33);
        }
        return true;
    }

    public static boolean addLinks(TextView textView, int i, LinkClickListener linkClickListener) {
        if (i == 0) {
            return false;
        }
        CharSequence text = textView.getText();
        if (text instanceof Spannable) {
            if (!addLinks((Spannable) text, i, linkClickListener)) {
                return false;
            }
            MovementMethod movementMethod = textView.getMovementMethod();
            if ((movementMethod == null || !(movementMethod instanceof LinkMovementMethod)) && textView.getLinksClickable()) {
                textView.setMovementMethod(LinkMovementMethod.getInstance());
            }
            return true;
        }
        SpannableString spannableStringValueOf = SpannableString.valueOf(text);
        if (!addLinks(spannableStringValueOf, i, linkClickListener)) {
            return false;
        }
        MovementMethod movementMethod2 = textView.getMovementMethod();
        if ((movementMethod2 == null || !(movementMethod2 instanceof LinkMovementMethod)) && textView.getLinksClickable()) {
            textView.setMovementMethod(LinkMovementMethod.getInstance());
        }
        textView.setText(spannableStringValueOf);
        return true;
    }

    public static void addLinks(TextView textView, Pattern pattern, String str, MatchFilter matchFilter, TransformFilter transformFilter, LinkClickListener linkClickListener) {
        SpannableString spannableStringValueOf = SpannableString.valueOf(textView.getText());
        if (addLinks(spannableStringValueOf, pattern, str, matchFilter, transformFilter, linkClickListener)) {
            textView.setText(spannableStringValueOf);
            MovementMethod movementMethod = textView.getMovementMethod();
            if ((movementMethod == null || !(movementMethod instanceof LinkMovementMethod)) && textView.getLinksClickable()) {
                textView.setMovementMethod(LinkMovementMethod.getInstance());
            }
        }
    }

    private static boolean addLinks(Spannable spannable, Pattern pattern, String str, MatchFilter matchFilter, TransformFilter transformFilter, final LinkClickListener linkClickListener) {
        final String str2;
        boolean z;
        String lowerCase = str == null ? "" : str.toLowerCase(Locale.ROOT);
        Matcher matcher = pattern.matcher(spannable);
        boolean z2 = false;
        while (matcher.find()) {
            int iStart = matcher.start();
            int iEnd = matcher.end();
            if (matchFilter != null ? matchFilter.acceptMatch(spannable, iStart, iEnd) : true) {
                String strGroup = matcher.group(0);
                String[] strArr = {lowerCase};
                if (transformFilter != null) {
                    strGroup = transformFilter.transformUrl(matcher, strGroup);
                }
                int i = 0;
                while (true) {
                    if (i >= strArr.length) {
                        str2 = strGroup;
                        z = false;
                        break;
                    }
                    int i2 = i;
                    if (strGroup.regionMatches(true, 0, strArr[i], 0, strArr[i].length())) {
                        if (!strGroup.regionMatches(false, 0, strArr[i2], 0, strArr[i2].length())) {
                            strGroup = strArr[i2] + strGroup.substring(strArr[i2].length());
                        }
                        str2 = strGroup;
                        z = true;
                        break;
                    }
                    i = i2 + 1;
                }
                if (!z) {
                    str2 = strArr[0] + str2;
                }
                spannable.setSpan(new URLSpan(str2) { // from class: com.helpshift.util.HSLinkify.4
                    @Override // android.text.style.URLSpan, android.text.style.ClickableSpan
                    public void onClick(View view) {
                        super.onClick(view);
                        if (linkClickListener != null) {
                            linkClickListener.onLinkClicked(str2);
                        }
                    }
                }, iStart, iEnd, 33);
                z2 = true;
            }
        }
        return z2;
    }
}
