package com.helpshift.support.external;

import java.util.Locale;

/* JADX INFO: loaded from: classes.dex */
public class DoubleMetaphone {
    private static final String VOWELS = "AEIOUY";
    int maxCodeLen = 4;
    private static final String[] SILENT_START = {"GN", "KN", "PN", "WR", "PS"};
    private static final String[] L_R_N_M_B_H_F_V_W_SPACE = {"L", "R", "N", "M", "B", "H", "F", "V", "W", " "};
    private static final String[] ES_EP_EB_EL_EY_IB_IL_IN_IE_EI_ER = {"ES", "EP", "EB", "EL", "EY", "IB", "IL", "IN", "IE", "EI", "ER"};
    private static final String[] L_T_K_S_N_M_B_Z = {"L", "T", "K", "S", "N", "M", "B", "Z"};

    protected static boolean contains(String str, int i, int i2, String[] strArr) {
        int i3;
        if (i < 0 || (i3 = i2 + i) > str.length()) {
            return false;
        }
        String strSubstring = str.substring(i, i3);
        for (String str2 : strArr) {
            if (strSubstring.equals(str2)) {
                return true;
            }
        }
        return false;
    }

    /* JADX WARN: Code duplicated, block: B:1000:0x15bd  */
    /* JADX WARN: Code duplicated, block: B:1003:0x15c9  */
    /* JADX WARN: Code duplicated, block: B:1006:0x15de  */
    /* JADX WARN: Code duplicated, block: B:1007:0x15e2  */
    /* JADX WARN: Code duplicated, block: B:1009:0x15f2  */
    /* JADX WARN: Code duplicated, block: B:131:0x0292  */
    /* JADX WARN: Code duplicated, block: B:142:0x02d8  */
    /* JADX WARN: Code duplicated, block: B:144:0x02e9  */
    /* JADX WARN: Code duplicated, block: B:145:0x02f1  */
    /* JADX WARN: Code duplicated, block: B:148:0x030d  */
    /* JADX WARN: Code duplicated, block: B:149:0x0315  */
    /* JADX WARN: Code duplicated, block: B:151:0x0324  */
    /* JADX WARN: Code duplicated, block: B:260:0x057f  */
    /* JADX WARN: Code duplicated, block: B:262:0x0589  */
    /* JADX WARN: Code duplicated, block: B:265:0x0598  */
    /* JADX WARN: Code duplicated, block: B:268:0x05ad  */
    /* JADX WARN: Code duplicated, block: B:269:0x05af A[PHI: r3
      0x05af: PHI (r3v457 int) = 
      (r3v26 int)
      (r3v50 int)
      (r3v50 int)
      (r3v51 int)
      (r3v52 int)
      (r3v177 int)
      (r3v177 int)
      (r3v188 int)
      (r3v191 int)
      (r3v191 int)
      (r3v370 int)
      (r3v384 int)
      (r3v387 int)
      (r3v387 int)
      (r3v416 int)
      (r3v423 int)
      (r3v426 int)
      (r3v427 int)
      (r3v438 int)
      (r3v449 int)
      (r3v470 int)
      (r3v471 int)
      (r3v525 int)
      (r3v526 int)
     binds: [B:1019:0x1631, B:1008:0x15f0, B:1010:0x15fe, B:1011:0x1600, B:1006:0x15de, B:776:0x1102, B:775:0x10f9, B:756:0x107e, B:718:0x0fb4, B:719:0x0fb6, B:523:0x0b4c, B:475:0x0a57, B:465:0x0a25, B:466:0x0a27, B:433:0x0977, B:414:0x091e, B:405:0x08ee, B:406:0x08f0, B:386:0x088b, B:376:0x085a, B:343:0x07ac, B:344:0x07ae, B:267:0x05ab, B:268:0x05ad] A[DONT_GENERATE, DONT_INLINE]] */
    /* JADX WARN: Code duplicated, block: B:504:0x0ae6  */
    /* JADX WARN: Code duplicated, block: B:506:0x0aed  */
    /* JADX WARN: Code duplicated, block: B:508:0x0af7  */
    /* JADX WARN: Code duplicated, block: B:511:0x0b06  */
    /* JADX WARN: Code duplicated, block: B:512:0x0b0e  */
    /* JADX WARN: Code duplicated, block: B:518:0x0b32  */
    /* JADX WARN: Code duplicated, block: B:521:0x0b41  */
    /* JADX WARN: Code duplicated, block: B:560:0x0bf6  */
    /* JADX WARN: Code duplicated, block: B:700:0x0f4a  */
    /* JADX WARN: Code duplicated, block: B:720:0x0fbd  */
    /* JADX WARN: Code duplicated, block: B:722:0x0fcc  */
    /* JADX WARN: Code duplicated, block: B:741:0x1031  */
    /* JADX WARN: Code duplicated, block: B:743:0x103d  */
    /* JADX WARN: Code duplicated, block: B:746:0x104c  */
    /* JADX WARN: Code duplicated, block: B:813:0x11b5  */
    /* JADX WARN: Code duplicated, block: B:815:0x11bf  */
    /* JADX WARN: Code duplicated, block: B:816:0x11c7  */
    /* JADX WARN: Code duplicated, block: B:819:0x11d3  */
    /* JADX WARN: Code duplicated, block: B:822:0x11de  */
    /* JADX WARN: Code duplicated, block: B:832:0x120e  */
    /* JADX WARN: Code duplicated, block: B:834:0x121a A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:835:0x121c  */
    /* JADX WARN: Code duplicated, block: B:836:0x121e  */
    /* JADX WARN: Code duplicated, block: B:838:0x122f  */
    /* JADX WARN: Code duplicated, block: B:841:0x1242  */
    /* JADX WARN: Code duplicated, block: B:846:0x1253  */
    /* JADX WARN: Code duplicated, block: B:855:0x1286 A[DONT_INVERT] */
    /* JADX WARN: Code duplicated, block: B:856:0x1288  */
    /* JADX WARN: Code duplicated, block: B:858:0x1292  */
    /* JADX WARN: Code duplicated, block: B:859:0x129a  */
    /* JADX WARN: Code duplicated, block: B:862:0x12a6  */
    /* JADX WARN: Code duplicated, block: B:864:0x12af  */
    /* JADX WARN: Code duplicated, block: B:866:0x12be  */
    /* JADX WARN: Code duplicated, block: B:872:0x12ed  */
    /* JADX WARN: Code duplicated, block: B:905:0x139c  */
    /* JADX WARN: Code duplicated, block: B:906:0x13a4  */
    /* JADX WARN: Code duplicated, block: B:909:0x13b0  */
    /* JADX WARN: Code duplicated, block: B:911:0x13b9  */
    /* JADX WARN: Code duplicated, block: B:913:0x13c5  */
    /* JADX WARN: Code duplicated, block: B:922:0x13f8  */
    /* JADX WARN: Code duplicated, block: B:924:0x1406  */
    /* JADX WARN: Code duplicated, block: B:926:0x1410  */
    /* JADX WARN: Code duplicated, block: B:927:0x1418  */
    /* JADX WARN: Code duplicated, block: B:930:0x1424  */
    /* JADX WARN: Code duplicated, block: B:932:0x142d  */
    /* JADX WARN: Code duplicated, block: B:934:0x1439 A[ADDED_TO_REGION] */
    /* JADX WARN: Code duplicated, block: B:972:0x1521  */
    /* JADX WARN: Code duplicated, block: B:974:0x152b  */
    /* JADX WARN: Code duplicated, block: B:975:0x1533  */
    /* JADX WARN: Code duplicated, block: B:978:0x153f  */
    /* JADX WARN: Code duplicated, block: B:980:0x1548  */
    /* JADX WARN: Code duplicated, block: B:982:0x1558  */
    /* JADX WARN: Code duplicated, block: B:984:0x1568  */
    /* JADX WARN: Code duplicated, block: B:986:0x1572  */
    /* JADX WARN: Code duplicated, block: B:989:0x1581  */
    /* JADX WARN: Code duplicated, block: B:990:0x1589  */
    /* JADX WARN: Code duplicated, block: B:992:0x1593  */
    /* JADX WARN: Code duplicated, block: B:995:0x15a2  */
    /* JADX WARN: Code duplicated, block: B:997:0x15ab  */
    /* JADX WARN: Code duplicated, block: B:999:0x15b5  */
    public String doubleMetaphone(String str, boolean z) {
        int i;
        int i2;
        char cCharAt;
        boolean z2;
        char c;
        char c2;
        int i3;
        char c3;
        char c4;
        char c5;
        int i4;
        boolean z3;
        char c6;
        char c7;
        char c8;
        char c9;
        char c10;
        char c11;
        char c12;
        char c13;
        char c14;
        char c15;
        char c16;
        int i5;
        char c17;
        char c18;
        char c19;
        char c20;
        char c21;
        int i6;
        char c22;
        char c23;
        char c24;
        int length;
        int length2;
        if (str == null) {
            return null;
        }
        String strTrim = str.trim();
        if (strTrim.length() == 0) {
            return null;
        }
        String upperCase = strTrim.toUpperCase(Locale.ENGLISH);
        int i7 = -1;
        boolean z4 = upperCase.indexOf(87) > -1 || upperCase.indexOf(75) > -1 || upperCase.indexOf("CZ") > -1 || upperCase.indexOf("WITZ") > -1;
        String[] strArr = SILENT_START;
        int length3 = strArr.length;
        int i8 = 0;
        while (true) {
            if (i8 >= length3) {
                i = 0;
                break;
            }
            if (upperCase.startsWith(strArr[i8])) {
                i = 1;
                break;
            }
            i8++;
        }
        DoubleMetaphoneResult doubleMetaphoneResult = new DoubleMetaphoneResult(this.maxCodeLen);
        while (true) {
            if ((doubleMetaphoneResult.primary.length() >= doubleMetaphoneResult.maxLength && doubleMetaphoneResult.alternate.length() >= doubleMetaphoneResult.maxLength) || i > upperCase.length() - 1) {
                break;
            }
            char cCharAt2 = upperCase.charAt(i);
            if (cCharAt2 == 199) {
                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                    doubleMetaphoneResult.primary.append('S');
                }
                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                    doubleMetaphoneResult.alternate.append('S');
                }
                i++;
            } else if (cCharAt2 != 209) {
                switch (cCharAt2) {
                    case 'A':
                    case 'E':
                    case 'I':
                    case 'O':
                    case 'U':
                    case 'Y':
                        if (i == 0) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('A');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('A');
                            }
                        }
                        i++;
                        break;
                    case 'B':
                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.primary.append('P');
                        }
                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.alternate.append('P');
                        }
                        i2 = i + 1;
                        if (charAt(upperCase, i2) != 'B') {
                            i = i2;
                        } else {
                            i += 2;
                        }
                        break;
                    case 'C':
                        if (!contains(upperCase, i, 4, new String[]{"CHIA"})) {
                            if (i <= 1) {
                                z2 = false;
                            } else {
                                int i9 = i - 2;
                                z2 = VOWELS.indexOf(charAt(upperCase, i9)) == -1 && contains(upperCase, i + (-1), 3, new String[]{"ACH"}) && (!((cCharAt = charAt(upperCase, i + 2)) == 'I' || cCharAt == 'E') || contains(upperCase, i9, 6, new String[]{"BACHER", "MACHER"}));
                            }
                            if (z2) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    c10 = 'K';
                                    doubleMetaphoneResult.primary.append('K');
                                } else {
                                    c10 = 'K';
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append(c10);
                                }
                                i += 2;
                            } else if (i != 0 && contains(upperCase, i, 6, new String[]{"CAESAR"})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('S');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('S');
                                }
                                i += 2;
                            } else if (contains(upperCase, i, 2, new String[]{"CH"})) {
                                if (i != 0) {
                                    z3 = false;
                                } else {
                                    i4 = i + 1;
                                    if ((contains(upperCase, i4, 5, new String[]{"HARAC", "HARIS"}) && !contains(upperCase, i4, 3, new String[]{"HOR", "HYM", "HIA", "HEM"})) || contains(upperCase, 0, 5, new String[]{"CHORE"})) {
                                        z3 = false;
                                    }
                                }
                                if (i <= 0 && contains(upperCase, i, 4, new String[]{"CHAE"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('K');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('X');
                                    }
                                    i += 2;
                                } else if (z3) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c9 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c9 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c9);
                                    }
                                    i += 2;
                                } else {
                                    if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "}) && !contains(upperCase, 0, 3, new String[]{"SCH"}) && !contains(upperCase, i - 2, 6, new String[]{"ORCHES", "ARCHIT", "ORCHID"})) {
                                        i3 = i + 2;
                                        if (contains(upperCase, i3, 1, new String[]{"T", "S"}) && ((!contains(upperCase, i - 1, 1, new String[]{"A", "O", "U", "E"}) && i != 0) || (!contains(upperCase, i3, 1, L_R_N_M_B_H_F_V_W_SPACE) && i + 1 != upperCase.length() - 1))) {
                                            if (i > 0) {
                                                if (contains(upperCase, 0, 2, new String[]{"MC"})) {
                                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                        c8 = 'K';
                                                        doubleMetaphoneResult.primary.append('K');
                                                    } else {
                                                        c8 = 'K';
                                                    }
                                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                        doubleMetaphoneResult.alternate.append(c8);
                                                    }
                                                } else {
                                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                        doubleMetaphoneResult.primary.append('X');
                                                    }
                                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                        doubleMetaphoneResult.alternate.append('K');
                                                    }
                                                }
                                            } else {
                                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                    c7 = 'X';
                                                    doubleMetaphoneResult.primary.append('X');
                                                } else {
                                                    c7 = 'X';
                                                }
                                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.alternate.append(c7);
                                                }
                                            }
                                            i = i3;
                                        }
                                    }
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c6 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c6 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c6);
                                    }
                                    i += 2;
                                }
                            } else {
                                if (!contains(upperCase, i, 2, new String[]{"CZ"}) && !contains(upperCase, i - 2, 4, new String[]{"WICZ"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('S');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('X');
                                    }
                                    i += 2;
                                } else {
                                    i2 = i + 1;
                                    if (contains(upperCase, i2, 3, new String[]{"CIA"})) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c5 = 'X';
                                            doubleMetaphoneResult.primary.append('X');
                                        } else {
                                            c5 = 'X';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c5);
                                        }
                                        i += 3;
                                    } else if (!contains(upperCase, i, 2, new String[]{"CC"}) && (i != 1 || charAt(upperCase, 0) != 'M')) {
                                        i3 = i + 2;
                                        if (contains(upperCase, i3, 1, new String[]{"I", "E", "H"}) && !contains(upperCase, i3, 2, new String[]{"HU"})) {
                                            if ((i == 1 && charAt(upperCase, i - 1) == 'A') || contains(upperCase, i - 1, 5, new String[]{"UCCEE", "UCCES"})) {
                                                int length4 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                                if ("KS".length() <= length4) {
                                                    doubleMetaphoneResult.primary.append("KS");
                                                } else {
                                                    doubleMetaphoneResult.primary.append("KS".substring(0, length4));
                                                }
                                                int length5 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                                if ("KS".length() <= length5) {
                                                    doubleMetaphoneResult.alternate.append("KS");
                                                } else {
                                                    doubleMetaphoneResult.alternate.append("KS".substring(0, length5));
                                                }
                                            } else {
                                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                    c4 = 'X';
                                                    doubleMetaphoneResult.primary.append('X');
                                                } else {
                                                    c4 = 'X';
                                                }
                                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.alternate.append(c4);
                                                }
                                            }
                                            i3 = i + 3;
                                        } else {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                c3 = 'K';
                                                doubleMetaphoneResult.primary.append('K');
                                            } else {
                                                c3 = 'K';
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append(c3);
                                            }
                                        }
                                        i = i3;
                                    } else if (contains(upperCase, i, 2, new String[]{"CK", "CG", "CQ"})) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c2 = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c2 = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c2);
                                        }
                                        i += 2;
                                    } else if (contains(upperCase, i, 2, new String[]{"CI", "CE", "CY"})) {
                                        if (contains(upperCase, i, 3, new String[]{"CIO", "CIE", "CIA"})) {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.primary.append('S');
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append('X');
                                            }
                                        } else {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.primary.append('S');
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append('S');
                                            }
                                        }
                                        i += 2;
                                    } else {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c);
                                        }
                                        if (contains(upperCase, i2, 2, new String[]{" C", " Q", " G"})) {
                                            i2 = i + 3;
                                        } else if (contains(upperCase, i2, 1, new String[]{"C", "K", "Q"}) && !contains(upperCase, i2, 2, new String[]{"CE", "CI"})) {
                                            i2 = i + 2;
                                        }
                                        i = i2;
                                    }
                                }
                                break;
                            }
                        } else {
                            z2 = true;
                        }
                        if (z2) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                c10 = 'K';
                                doubleMetaphoneResult.primary.append('K');
                            } else {
                                c10 = 'K';
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append(c10);
                            }
                            i += 2;
                        } else if (i != 0) {
                            if (contains(upperCase, i, 2, new String[]{"CH"})) {
                                if (!contains(upperCase, i, 2, new String[]{"CZ"})) {
                                    i2 = i + 1;
                                    if (contains(upperCase, i2, 3, new String[]{"CIA"})) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c5 = 'X';
                                            doubleMetaphoneResult.primary.append('X');
                                        } else {
                                            c5 = 'X';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c5);
                                        }
                                        i += 3;
                                    } else {
                                        if (!contains(upperCase, i, 2, new String[]{"CC"})) {
                                        }
                                        if (contains(upperCase, i, 2, new String[]{"CK", "CG", "CQ"})) {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                c2 = 'K';
                                                doubleMetaphoneResult.primary.append('K');
                                            } else {
                                                c2 = 'K';
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append(c2);
                                            }
                                            i += 2;
                                        } else if (contains(upperCase, i, 2, new String[]{"CI", "CE", "CY"})) {
                                            if (contains(upperCase, i, 3, new String[]{"CIO", "CIE", "CIA"})) {
                                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.primary.append('S');
                                                }
                                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.alternate.append('X');
                                                }
                                            } else {
                                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.primary.append('S');
                                                }
                                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.alternate.append('S');
                                                }
                                            }
                                            i += 2;
                                        } else {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                c = 'K';
                                                doubleMetaphoneResult.primary.append('K');
                                            } else {
                                                c = 'K';
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append(c);
                                            }
                                            if (contains(upperCase, i2, 2, new String[]{" C", " Q", " G"})) {
                                                i2 = i + 3;
                                            } else if (contains(upperCase, i2, 1, new String[]{"C", "K", "Q"})) {
                                                i2 = i + 2;
                                            }
                                            i = i2;
                                        }
                                    }
                                } else {
                                    i2 = i + 1;
                                    if (contains(upperCase, i2, 3, new String[]{"CIA"})) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c5 = 'X';
                                            doubleMetaphoneResult.primary.append('X');
                                        } else {
                                            c5 = 'X';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c5);
                                        }
                                        i += 3;
                                    } else {
                                        if (!contains(upperCase, i, 2, new String[]{"CC"})) {
                                        }
                                        if (contains(upperCase, i, 2, new String[]{"CK", "CG", "CQ"})) {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                c2 = 'K';
                                                doubleMetaphoneResult.primary.append('K');
                                            } else {
                                                c2 = 'K';
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append(c2);
                                            }
                                            i += 2;
                                        } else if (contains(upperCase, i, 2, new String[]{"CI", "CE", "CY"})) {
                                            if (contains(upperCase, i, 3, new String[]{"CIO", "CIE", "CIA"})) {
                                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.primary.append('S');
                                                }
                                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.alternate.append('X');
                                                }
                                            } else {
                                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.primary.append('S');
                                                }
                                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                    doubleMetaphoneResult.alternate.append('S');
                                                }
                                            }
                                            i += 2;
                                        } else {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                c = 'K';
                                                doubleMetaphoneResult.primary.append('K');
                                            } else {
                                                c = 'K';
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append(c);
                                            }
                                            if (contains(upperCase, i2, 2, new String[]{" C", " Q", " G"})) {
                                                i2 = i + 3;
                                            } else if (contains(upperCase, i2, 1, new String[]{"C", "K", "Q"})) {
                                                i2 = i + 2;
                                            }
                                            i = i2;
                                        }
                                    }
                                }
                                break;
                            } else {
                                if (i != 0) {
                                    z3 = false;
                                } else {
                                    i4 = i + 1;
                                    z3 = contains(upperCase, i4, 5, new String[]{"HARAC", "HARIS"}) ? true : true;
                                }
                                if (i <= 0) {
                                    if (z3) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c9 = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c9 = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c9);
                                        }
                                        i += 2;
                                    } else {
                                        if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "})) {
                                            i3 = i + 2;
                                            if (contains(upperCase, i3, 1, new String[]{"T", "S"})) {
                                            }
                                        }
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c6 = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c6 = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c6);
                                        }
                                        i += 2;
                                    }
                                } else if (z3) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c9 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c9 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c9);
                                    }
                                    i += 2;
                                } else {
                                    if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "})) {
                                        i3 = i + 2;
                                        if (contains(upperCase, i3, 1, new String[]{"T", "S"})) {
                                        }
                                    }
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c6 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c6 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c6);
                                    }
                                    i += 2;
                                }
                            }
                        } else if (contains(upperCase, i, 2, new String[]{"CH"})) {
                            if (!contains(upperCase, i, 2, new String[]{"CZ"})) {
                                i2 = i + 1;
                                if (contains(upperCase, i2, 3, new String[]{"CIA"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c5 = 'X';
                                        doubleMetaphoneResult.primary.append('X');
                                    } else {
                                        c5 = 'X';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c5);
                                    }
                                    i += 3;
                                } else {
                                    if (!contains(upperCase, i, 2, new String[]{"CC"})) {
                                    }
                                    if (contains(upperCase, i, 2, new String[]{"CK", "CG", "CQ"})) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c2 = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c2 = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c2);
                                        }
                                        i += 2;
                                    } else if (contains(upperCase, i, 2, new String[]{"CI", "CE", "CY"})) {
                                        if (contains(upperCase, i, 3, new String[]{"CIO", "CIE", "CIA"})) {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.primary.append('S');
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append('X');
                                            }
                                        } else {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.primary.append('S');
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append('S');
                                            }
                                        }
                                        i += 2;
                                    } else {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c);
                                        }
                                        if (contains(upperCase, i2, 2, new String[]{" C", " Q", " G"})) {
                                            i2 = i + 3;
                                        } else if (contains(upperCase, i2, 1, new String[]{"C", "K", "Q"})) {
                                            i2 = i + 2;
                                        }
                                        i = i2;
                                    }
                                }
                            } else {
                                i2 = i + 1;
                                if (contains(upperCase, i2, 3, new String[]{"CIA"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c5 = 'X';
                                        doubleMetaphoneResult.primary.append('X');
                                    } else {
                                        c5 = 'X';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c5);
                                    }
                                    i += 3;
                                } else {
                                    if (!contains(upperCase, i, 2, new String[]{"CC"})) {
                                    }
                                    if (contains(upperCase, i, 2, new String[]{"CK", "CG", "CQ"})) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c2 = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c2 = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c2);
                                        }
                                        i += 2;
                                    } else if (contains(upperCase, i, 2, new String[]{"CI", "CE", "CY"})) {
                                        if (contains(upperCase, i, 3, new String[]{"CIO", "CIE", "CIA"})) {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.primary.append('S');
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append('X');
                                            }
                                        } else {
                                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.primary.append('S');
                                            }
                                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                                doubleMetaphoneResult.alternate.append('S');
                                            }
                                        }
                                        i += 2;
                                    } else {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c = 'K';
                                            doubleMetaphoneResult.primary.append('K');
                                        } else {
                                            c = 'K';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c);
                                        }
                                        if (contains(upperCase, i2, 2, new String[]{" C", " Q", " G"})) {
                                            i2 = i + 3;
                                        } else if (contains(upperCase, i2, 1, new String[]{"C", "K", "Q"})) {
                                            i2 = i + 2;
                                        }
                                        i = i2;
                                    }
                                }
                            }
                            break;
                        } else {
                            if (i != 0) {
                                z3 = false;
                            } else {
                                i4 = i + 1;
                                if (contains(upperCase, i4, 5, new String[]{"HARAC", "HARIS"})) {
                                }
                            }
                            if (i <= 0) {
                                if (z3) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c9 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c9 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c9);
                                    }
                                    i += 2;
                                } else {
                                    if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "})) {
                                        i3 = i + 2;
                                        if (contains(upperCase, i3, 1, new String[]{"T", "S"})) {
                                        }
                                    }
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c6 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c6 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c6);
                                    }
                                    i += 2;
                                }
                            } else if (z3) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    c9 = 'K';
                                    doubleMetaphoneResult.primary.append('K');
                                } else {
                                    c9 = 'K';
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append(c9);
                                }
                                i += 2;
                            } else {
                                if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "})) {
                                    i3 = i + 2;
                                    if (contains(upperCase, i3, 1, new String[]{"T", "S"})) {
                                    }
                                }
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    c6 = 'K';
                                    doubleMetaphoneResult.primary.append('K');
                                } else {
                                    c6 = 'K';
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append(c6);
                                }
                                i += 2;
                            }
                        }
                        break;
                    case 'D':
                        if (contains(upperCase, i, 2, new String[]{"DG"})) {
                            i2 = i + 2;
                            if (contains(upperCase, i2, 1, new String[]{"I", "E", "Y"})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('J');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('J');
                                }
                                i += 3;
                            } else {
                                int length6 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("TK".length() <= length6) {
                                    doubleMetaphoneResult.primary.append("TK");
                                } else {
                                    doubleMetaphoneResult.primary.append("TK".substring(0, length6));
                                }
                                int length7 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("TK".length() <= length7) {
                                    doubleMetaphoneResult.alternate.append("TK");
                                } else {
                                    doubleMetaphoneResult.alternate.append("TK".substring(0, length7));
                                }
                                i = i2;
                            }
                        } else if (contains(upperCase, i, 2, new String[]{"DT", "DD"})) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('T');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('T');
                            }
                            i += 2;
                        } else {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('T');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('T');
                            }
                            i++;
                        }
                        break;
                    case 'F':
                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                            c11 = 'F';
                            doubleMetaphoneResult.primary.append('F');
                        } else {
                            c11 = 'F';
                        }
                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.alternate.append(c11);
                        }
                        i2 = i + 1;
                        if (charAt(upperCase, i2) != c11) {
                            i = i2;
                        } else {
                            i += 2;
                        }
                        break;
                    case 'G':
                        i2 = i + 1;
                        if (charAt(upperCase, i2) == 'H') {
                            if (i > 0 && VOWELS.indexOf(charAt(upperCase, i - 1)) == -1) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    c16 = 'K';
                                    doubleMetaphoneResult.primary.append('K');
                                } else {
                                    c16 = 'K';
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append(c16);
                                }
                                i += 2;
                            } else if (i == 0) {
                                i += 2;
                                if (charAt(upperCase, i) == 'I') {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('J');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('J');
                                    }
                                } else {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c15 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c15 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c15);
                                    }
                                }
                            } else if ((i > 1 && contains(upperCase, i - 2, 1, new String[]{"B", "H", "D"})) || ((i > 2 && contains(upperCase, i - 3, 1, new String[]{"B", "H", "D"})) || (i > 3 && contains(upperCase, i - 4, 1, new String[]{"B", "H"})))) {
                                i += 2;
                            } else {
                                if (i > 2 && charAt(upperCase, i - 1) == 'U' && contains(upperCase, i - 3, 1, new String[]{"C", "G", "L", "R", "T"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c14 = 'F';
                                        doubleMetaphoneResult.primary.append('F');
                                    } else {
                                        c14 = 'F';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c14);
                                    }
                                } else if (i > 0 && charAt(upperCase, i - 1) != 'I') {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        c13 = 'K';
                                        doubleMetaphoneResult.primary.append('K');
                                    } else {
                                        c13 = 'K';
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(c13);
                                    }
                                }
                                i += 2;
                            }
                        } else if (charAt(upperCase, i2) == 'N') {
                            if (i == 1 && VOWELS.indexOf(charAt(upperCase, 0)) != -1 && !z4) {
                                int length8 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("KN".length() <= length8) {
                                    doubleMetaphoneResult.primary.append("KN");
                                } else {
                                    doubleMetaphoneResult.primary.append("KN".substring(0, length8));
                                }
                                int length9 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("N".length() <= length9) {
                                    doubleMetaphoneResult.alternate.append("N");
                                } else {
                                    doubleMetaphoneResult.alternate.append("N".substring(0, length9));
                                }
                            } else if (!contains(upperCase, i + 2, 2, new String[]{"EY"}) && charAt(upperCase, i2) != 'Y' && !z4) {
                                int length10 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("N".length() <= length10) {
                                    doubleMetaphoneResult.primary.append("N");
                                } else {
                                    doubleMetaphoneResult.primary.append("N".substring(0, length10));
                                }
                                int length11 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("KN".length() <= length11) {
                                    doubleMetaphoneResult.alternate.append("KN");
                                } else {
                                    doubleMetaphoneResult.alternate.append("KN".substring(0, length11));
                                }
                            } else {
                                int length12 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("KN".length() <= length12) {
                                    doubleMetaphoneResult.primary.append("KN");
                                } else {
                                    doubleMetaphoneResult.primary.append("KN".substring(0, length12));
                                }
                                int length13 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("KN".length() <= length13) {
                                    doubleMetaphoneResult.alternate.append("KN");
                                } else {
                                    doubleMetaphoneResult.alternate.append("KN".substring(0, length13));
                                }
                            }
                            i += 2;
                        } else if (contains(upperCase, i2, 2, new String[]{"LI"}) && !z4) {
                            int length14 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                            if ("KL".length() <= length14) {
                                doubleMetaphoneResult.primary.append("KL");
                            } else {
                                doubleMetaphoneResult.primary.append("KL".substring(0, length14));
                            }
                            int length15 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                            if ("L".length() <= length15) {
                                doubleMetaphoneResult.alternate.append("L");
                            } else {
                                doubleMetaphoneResult.alternate.append("L".substring(0, length15));
                            }
                            i += 2;
                        } else if (i == 0 && (charAt(upperCase, i2) == 'Y' || contains(upperCase, i2, 2, ES_EP_EB_EL_EY_IB_IL_IN_IE_EI_ER))) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('K');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('J');
                            }
                            i += 2;
                        } else if ((contains(upperCase, i2, 2, new String[]{"ER"}) || charAt(upperCase, i2) == 'Y') && !contains(upperCase, 0, 6, new String[]{"DANGER", "RANGER", "MANGER"})) {
                            int i10 = i - 1;
                            if (!contains(upperCase, i10, 1, new String[]{"E", "I"}) && !contains(upperCase, i10, 3, new String[]{"RGY", "OGY"})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('K');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('J');
                                }
                                i += 2;
                            } else if (!contains(upperCase, i2, 1, new String[]{"E", "I", "Y"}) || contains(upperCase, i - 1, 4, new String[]{"AGGI", "OGGI"})) {
                                if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "}) || contains(upperCase, 0, 3, new String[]{"SCH"}) || contains(upperCase, i2, 2, new String[]{"ET"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('K');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('K');
                                    }
                                } else if (contains(upperCase, i2, 3, new String[]{"IER"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('J');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('J');
                                    }
                                } else {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('J');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('K');
                                    }
                                }
                                i += 2;
                            } else if (charAt(upperCase, i2) == 'G') {
                                i += 2;
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    c12 = 'K';
                                    doubleMetaphoneResult.primary.append('K');
                                } else {
                                    c12 = 'K';
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append(c12);
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('K');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('K');
                                }
                                i = i2;
                            }
                        } else if (!contains(upperCase, i2, 1, new String[]{"E", "I", "Y"})) {
                            if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('K');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('K');
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('K');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('K');
                                }
                            }
                            i += 2;
                        } else {
                            if (!contains(upperCase, 0, 4, new String[]{"VAN ", "VON "})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('K');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('K');
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('K');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('K');
                                }
                            }
                            i += 2;
                        }
                        break;
                    case 'H':
                        if (i != 0) {
                            i5 = -1;
                            if (VOWELS.indexOf(charAt(upperCase, i - 1)) == -1) {
                                i++;
                                break;
                            }
                        } else {
                            i5 = -1;
                        }
                        if (VOWELS.indexOf(charAt(upperCase, i + 1)) == i5) {
                            i++;
                        } else {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('H');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('H');
                            }
                            i += 2;
                        }
                        break;
                    case 'J':
                        if (contains(upperCase, i, 4, new String[]{"JOSE"}) || contains(upperCase, 0, 4, new String[]{"SAN "})) {
                            if ((i == 0 && charAt(upperCase, i + 4) == ' ') || upperCase.length() == 4 || contains(upperCase, 0, 4, new String[]{"SAN "})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('H');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('H');
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('J');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('H');
                                }
                            }
                            i++;
                        } else {
                            if (i == 0 && !contains(upperCase, i, 4, new String[]{"JOSE"})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('J');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('A');
                                }
                            } else {
                                int i11 = i - 1;
                                if (VOWELS.indexOf(charAt(upperCase, i11)) != -1 && !z4) {
                                    int i12 = i + 1;
                                    if (charAt(upperCase, i12) == 'A' || charAt(upperCase, i12) == 'O') {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.primary.append('J');
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append('H');
                                        }
                                    } else if (i == upperCase.length() - 1) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.primary.append('J');
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(' ');
                                        }
                                    } else if (!contains(upperCase, i + 1, 1, L_T_K_S_N_M_B_Z)) {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.primary.append('J');
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append('J');
                                        }
                                    }
                                } else if (i == upperCase.length() - 1) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('J');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append(' ');
                                    }
                                } else if (!contains(upperCase, i + 1, 1, L_T_K_S_N_M_B_Z) && !contains(upperCase, i11, 1, new String[]{"S", "K", "L"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('J');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('J');
                                    }
                                }
                            }
                            i2 = i + 1;
                            if (charAt(upperCase, i2) != 'J') {
                                i = i2;
                            } else {
                                i += 2;
                            }
                        }
                        break;
                    case 'K':
                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                            c17 = 'K';
                            doubleMetaphoneResult.primary.append('K');
                        } else {
                            c17 = 'K';
                        }
                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.alternate.append(c17);
                        }
                        i2 = i + 1;
                        if (charAt(upperCase, i2) != c17) {
                            i = i2;
                        } else {
                            i += 2;
                        }
                        break;
                    case 'L':
                        i2 = i + 1;
                        if (charAt(upperCase, i2) == 'L') {
                            if ((i == upperCase.length() - 3 && contains(upperCase, i + (-1), 4, new String[]{"ILLO", "ILLA", "ALLE"})) || ((contains(upperCase, upperCase.length() - 2, 2, new String[]{"AS", "OS"}) || contains(upperCase, upperCase.length() - 1, 1, new String[]{"A", "O"})) && contains(upperCase, i + (-1), 4, new String[]{"ALLE"}))) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('L');
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('L');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('L');
                                }
                            }
                            i += 2;
                        } else {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('L');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('L');
                            }
                            i = i2;
                        }
                        break;
                    case 'M':
                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.primary.append('M');
                        }
                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.alternate.append('M');
                        }
                        i2 = i + 1;
                        if (!(charAt(upperCase, i2) == 'M' || (contains(upperCase, i + (-1), 3, new String[]{"UMB"}) && (i2 == upperCase.length() - 1 || contains(upperCase, i + 2, 2, new String[]{"ER"}))))) {
                            i = i2;
                        } else {
                            i += 2;
                        }
                        break;
                    case 'N':
                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.primary.append('N');
                        }
                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.alternate.append('N');
                        }
                        i2 = i + 1;
                        if (charAt(upperCase, i2) != 'N') {
                            i = i2;
                        } else {
                            i += 2;
                        }
                        break;
                    case 'P':
                        i2 = i + 1;
                        if (charAt(upperCase, i2) == 'H') {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                c18 = 'F';
                                doubleMetaphoneResult.primary.append('F');
                            } else {
                                c18 = 'F';
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append(c18);
                            }
                            i += 2;
                        } else {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('P');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('P');
                            }
                            if (contains(upperCase, i2, 1, new String[]{"P", "B"})) {
                                i2 = i + 2;
                            }
                            i = i2;
                        }
                        break;
                    case 'Q':
                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                            c19 = 'K';
                            doubleMetaphoneResult.primary.append('K');
                        } else {
                            c19 = 'K';
                        }
                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.alternate.append(c19);
                        }
                        i2 = i + 1;
                        if (charAt(upperCase, i2) != 'Q') {
                            i = i2;
                        } else {
                            i += 2;
                        }
                        break;
                    case 'R':
                        if (i == upperCase.length() - 1 && !z4 && contains(upperCase, i - 2, 2, new String[]{"IE"}) && !contains(upperCase, i - 4, 2, new String[]{"ME", "MA"})) {
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('R');
                            }
                        } else {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('R');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('R');
                            }
                        }
                        i2 = i + 1;
                        if (charAt(upperCase, i2) != 'R') {
                            i = i2;
                        } else {
                            i += 2;
                        }
                        break;
                    case 'S':
                        if (contains(upperCase, i - 1, 3, new String[]{"ISL", "YSL"})) {
                            i++;
                        } else if (i == 0 && contains(upperCase, i, 5, new String[]{"SUGAR"})) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('X');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('S');
                            }
                            i++;
                        } else if (contains(upperCase, i, 2, new String[]{"SH"})) {
                            if (contains(upperCase, i + 1, 4, new String[]{"HEIM", "HOEK", "HOLM", "HOLZ"})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('S');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('S');
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    c21 = 'X';
                                    doubleMetaphoneResult.primary.append('X');
                                } else {
                                    c21 = 'X';
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append(c21);
                                }
                            }
                            i += 2;
                        } else if (contains(upperCase, i, 3, new String[]{"SIO", "SIA"}) || contains(upperCase, i, 4, new String[]{"SIAN"})) {
                            if (z4) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('S');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('S');
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('S');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('X');
                                }
                            }
                            i += 3;
                        } else if (i != 0 || !contains(upperCase, i + 1, 1, new String[]{"M", "N", "L", "W"})) {
                            i2 = i + 1;
                            if (contains(upperCase, i2, 1, new String[]{"Z"})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('S');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('X');
                                }
                                i2 = i + 1;
                                if (contains(upperCase, i2, 1, new String[]{"Z"})) {
                                    i2 = i + 2;
                                }
                            } else if (contains(upperCase, i, 2, new String[]{"SC"})) {
                                int i13 = i + 2;
                                if (charAt(upperCase, i13) == 'H') {
                                    int i14 = i + 3;
                                    if (contains(upperCase, i14, 2, new String[]{"OO", "ER", "EN", "UY", "ED", "EM"})) {
                                        if (contains(upperCase, i14, 2, new String[]{"ER", "EN"})) {
                                            int length16 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                            if ("X".length() <= length16) {
                                                doubleMetaphoneResult.primary.append("X");
                                            } else {
                                                doubleMetaphoneResult.primary.append("X".substring(0, length16));
                                            }
                                            int length17 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                            if ("SK".length() <= length17) {
                                                doubleMetaphoneResult.alternate.append("SK");
                                            } else {
                                                doubleMetaphoneResult.alternate.append("SK".substring(0, length17));
                                            }
                                        } else {
                                            int length18 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                            if ("SK".length() <= length18) {
                                                doubleMetaphoneResult.primary.append("SK");
                                            } else {
                                                doubleMetaphoneResult.primary.append("SK".substring(0, length18));
                                            }
                                            int length19 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                            if ("SK".length() <= length19) {
                                                doubleMetaphoneResult.alternate.append("SK");
                                            } else {
                                                doubleMetaphoneResult.alternate.append("SK".substring(0, length19));
                                            }
                                        }
                                    } else if (i == 0 && VOWELS.indexOf(charAt(upperCase, 3)) == -1 && charAt(upperCase, 3) != 'W') {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.primary.append('X');
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append('S');
                                        }
                                    } else {
                                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                            c20 = 'X';
                                            doubleMetaphoneResult.primary.append('X');
                                        } else {
                                            c20 = 'X';
                                        }
                                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                            doubleMetaphoneResult.alternate.append(c20);
                                        }
                                    }
                                } else if (contains(upperCase, i13, 1, new String[]{"I", "E", "Y"})) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('S');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('S');
                                    }
                                } else {
                                    int length20 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                    if ("SK".length() <= length20) {
                                        doubleMetaphoneResult.primary.append("SK");
                                    } else {
                                        doubleMetaphoneResult.primary.append("SK".substring(0, length20));
                                    }
                                    int length21 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                    if ("SK".length() <= length21) {
                                        doubleMetaphoneResult.alternate.append("SK");
                                    } else {
                                        doubleMetaphoneResult.alternate.append("SK".substring(0, length21));
                                    }
                                }
                                i += 3;
                            } else {
                                if (i == upperCase.length() - 1 && contains(upperCase, i - 2, 2, new String[]{"AI", "OI"})) {
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('S');
                                    }
                                } else {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('S');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('S');
                                    }
                                }
                                if (contains(upperCase, i2, 1, new String[]{"S", "Z"})) {
                                    i2 = i + 2;
                                }
                            }
                            i = i2;
                        } else {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('S');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('X');
                            }
                            i2 = i + 1;
                            if (contains(upperCase, i2, 1, new String[]{"Z"})) {
                                i2 = i + 2;
                            }
                            i = i2;
                        }
                        break;
                    case 'T':
                        if (contains(upperCase, i, 4, new String[]{"TION"})) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                c23 = 'X';
                                doubleMetaphoneResult.primary.append('X');
                            } else {
                                c23 = 'X';
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append(c23);
                            }
                            i += 3;
                        } else if (contains(upperCase, i, 3, new String[]{"TIA", "TCH"})) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                c22 = 'X';
                                doubleMetaphoneResult.primary.append('X');
                            } else {
                                c22 = 'X';
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append(c22);
                            }
                            i += 3;
                        } else if (contains(upperCase, i, 2, new String[]{"TH"}) || contains(upperCase, i, 3, new String[]{"TTH"})) {
                            i += 2;
                            if (contains(upperCase, i, 2, new String[]{"OM", "AM"}) || contains(upperCase, 0, 4, new String[]{"VAN ", "VON "}) || contains(upperCase, 0, 3, new String[]{"SCH"})) {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('T');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('T');
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('0');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('T');
                                }
                            }
                        } else {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('T');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('T');
                            }
                            i6 = i + 1;
                            if (contains(upperCase, i6, 1, new String[]{"T", "D"})) {
                                i6 = i + 2;
                            }
                        }
                        break;
                    case 'V':
                        if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                            c24 = 'F';
                            doubleMetaphoneResult.primary.append('F');
                        } else {
                            c24 = 'F';
                        }
                        if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                            doubleMetaphoneResult.alternate.append(c24);
                        }
                        i6 = i + 1;
                        i = charAt(upperCase, i6) != 'V' ? i6 : i + 2;
                        break;
                    case 'W':
                        if (contains(upperCase, i, 2, new String[]{"WR"})) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('R');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('R');
                            }
                            i += 2;
                        } else if (i == 0) {
                            int i15 = i + 1;
                            if (VOWELS.indexOf(charAt(upperCase, i15)) != i7 || contains(upperCase, i, 2, new String[]{"WH"})) {
                                if (VOWELS.indexOf(charAt(upperCase, i15)) != i7) {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('A');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('F');
                                    }
                                } else {
                                    if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.primary.append('A');
                                    }
                                    if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                        doubleMetaphoneResult.alternate.append('A');
                                    }
                                }
                                i = i15;
                            } else if ((i != upperCase.length() - 1 && VOWELS.indexOf(charAt(upperCase, i - 1)) != i7) || contains(upperCase, i - 1, 5, new String[]{"EWSKI", "EWSKY", "OWSKI", "OWSKY"}) || contains(upperCase, 0, 3, new String[]{"SCH"})) {
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('F');
                                }
                                i++;
                            } else if (!contains(upperCase, i, 4, new String[]{"WICZ", "WITZ"})) {
                                i++;
                            } else {
                                length = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("TS".length() <= length) {
                                    doubleMetaphoneResult.primary.append("TS");
                                } else {
                                    doubleMetaphoneResult.primary.append("TS".substring(0, length));
                                }
                                length2 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("FX".length() <= length2) {
                                    doubleMetaphoneResult.alternate.append("FX");
                                } else {
                                    doubleMetaphoneResult.alternate.append("FX".substring(0, length2));
                                }
                                i += 4;
                            }
                        } else if (i != upperCase.length() - 1) {
                            if (!contains(upperCase, i, 4, new String[]{"WICZ", "WITZ"})) {
                                i++;
                            } else {
                                length = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("TS".length() <= length) {
                                    doubleMetaphoneResult.primary.append("TS");
                                } else {
                                    doubleMetaphoneResult.primary.append("TS".substring(0, length));
                                }
                                length2 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("FX".length() <= length2) {
                                    doubleMetaphoneResult.alternate.append("FX");
                                } else {
                                    doubleMetaphoneResult.alternate.append("FX".substring(0, length2));
                                }
                                i += 4;
                            }
                        } else if (!contains(upperCase, i, 4, new String[]{"WICZ", "WITZ"})) {
                            i++;
                        } else {
                            length = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                            if ("TS".length() <= length) {
                                doubleMetaphoneResult.primary.append("TS");
                            } else {
                                doubleMetaphoneResult.primary.append("TS".substring(0, length));
                            }
                            length2 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                            if ("FX".length() <= length2) {
                                doubleMetaphoneResult.alternate.append("FX");
                            } else {
                                doubleMetaphoneResult.alternate.append("FX".substring(0, length2));
                            }
                            i += 4;
                        }
                        break;
                    case 'X':
                        if (i == 0) {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('S');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('S');
                            }
                            i++;
                        } else {
                            if (i != upperCase.length() - 1 || (!contains(upperCase, i - 3, 3, new String[]{"IAU", "EAU"}) && !contains(upperCase, i - 2, 2, new String[]{"AU", "OU"}))) {
                                int length22 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("KS".length() <= length22) {
                                    doubleMetaphoneResult.primary.append("KS");
                                } else {
                                    doubleMetaphoneResult.primary.append("KS".substring(0, length22));
                                }
                                int length23 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("KS".length() <= length23) {
                                    doubleMetaphoneResult.alternate.append("KS");
                                } else {
                                    doubleMetaphoneResult.alternate.append("KS".substring(0, length23));
                                }
                            }
                            i6 = i + 1;
                            if (contains(upperCase, i6, 1, new String[]{"C", "X"})) {
                                i6 = i + 2;
                            }
                        }
                        break;
                    case 'Z':
                        i6 = i + 1;
                        if (charAt(upperCase, i6) == 'H') {
                            if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.primary.append('J');
                            }
                            if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                doubleMetaphoneResult.alternate.append('J');
                            }
                            i += 2;
                        } else {
                            if (contains(upperCase, i6, 2, new String[]{"ZO", "ZI", "ZA"}) || (z4 && i > 0 && charAt(upperCase, i - 1) != 'T')) {
                                int length24 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.primary.length();
                                if ("S".length() <= length24) {
                                    doubleMetaphoneResult.primary.append("S");
                                } else {
                                    doubleMetaphoneResult.primary.append("S".substring(0, length24));
                                }
                                int length25 = doubleMetaphoneResult.maxLength - doubleMetaphoneResult.alternate.length();
                                if ("TS".length() <= length25) {
                                    doubleMetaphoneResult.alternate.append("TS");
                                } else {
                                    doubleMetaphoneResult.alternate.append("TS".substring(0, length25));
                                }
                            } else {
                                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.primary.append('S');
                                }
                                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                                    doubleMetaphoneResult.alternate.append('S');
                                }
                            }
                            if (charAt(upperCase, i6) == 'Z') {
                                i6 = i + 2;
                            }
                        }
                        break;
                    default:
                        i++;
                        break;
                }
            } else {
                if (doubleMetaphoneResult.primary.length() < doubleMetaphoneResult.maxLength) {
                    doubleMetaphoneResult.primary.append('N');
                }
                if (doubleMetaphoneResult.alternate.length() < doubleMetaphoneResult.maxLength) {
                    doubleMetaphoneResult.alternate.append('N');
                }
                i++;
            }
            i7 = -1;
        }
        return (z ? doubleMetaphoneResult.alternate : doubleMetaphoneResult.primary).toString();
    }

    protected char charAt(String str, int i) {
        if (i < 0 || i >= str.length()) {
            return (char) 0;
        }
        return str.charAt(i);
    }

    public class DoubleMetaphoneResult {
        final StringBuilder alternate;
        final int maxLength;
        final StringBuilder primary;

        public DoubleMetaphoneResult(int i) {
            this.primary = new StringBuilder(DoubleMetaphone.this.maxCodeLen);
            this.alternate = new StringBuilder(DoubleMetaphone.this.maxCodeLen);
            this.maxLength = i;
        }
    }
}
