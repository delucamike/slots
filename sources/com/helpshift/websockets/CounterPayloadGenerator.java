package com.helpshift.websockets;

/* JADX INFO: loaded from: classes.dex */
class CounterPayloadGenerator implements PayloadGenerator {
    private long mCount;

    CounterPayloadGenerator() {
    }

    @Override // com.helpshift.websockets.PayloadGenerator
    public byte[] generate() {
        this.mCount = Math.max(this.mCount + 1, 1L);
        return Misc.getBytesUTF8(String.valueOf(this.mCount));
    }
}
