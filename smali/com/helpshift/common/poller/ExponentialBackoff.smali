###### Class com.helpshift.common.poller.ExponentialBackoff (com.helpshift.common.poller.ExponentialBackoff)
.class public Lcom/helpshift/common/poller/ExponentialBackoff;
.super Ljava/lang/Object;
.source "ExponentialBackoff.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/common/poller/ExponentialBackoff$Builder;
    }
.end annotation


# static fields
.field public static final STOP:J = -0x64L


# instance fields
.field private attempts:I

.field private final baseIntervalMillis:J

.field private currentBaseIntervalMillis:J

.field private final maxAttempts:I

.field private final maxIntervalMillis:J

.field private final multiplier:F

.field private final random:Ljava/security/SecureRandom;

.field private final randomness:F


# direct methods
.method constructor <init>(Lcom/helpshift/common/poller/ExponentialBackoff$Builder;)V
    .registers 4

    .line 34
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 35
    iget-wide v0, p1, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->baseIntervalMillis:J

    iput-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->baseIntervalMillis:J

    .line 36
    iget-wide v0, p1, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxIntervalMillis:J

    iput-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->maxIntervalMillis:J

    .line 37
    iget v0, p1, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->randomness:F

    iput v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->randomness:F

    .line 38
    iget v0, p1, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->multiplier:F

    iput v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->multiplier:F

    .line 39
    iget p1, p1, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxAttempts:I

    iput p1, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->maxAttempts:I

    .line 40
    new-instance p1, Ljava/security/SecureRandom;

    invoke-direct {p1}, Ljava/security/SecureRandom;-><init>()V

    iput-object p1, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->random:Ljava/security/SecureRandom;

    .line 41
    invoke-virtual {p0}, Lcom/helpshift/common/poller/ExponentialBackoff;->reset()V

    return-void
.end method


# virtual methods
.method public nextIntervalMillis()J
    .registers 8

    .line 59
    iget v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->attempts:I

    iget v1, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->maxAttempts:I

    if-lt v0, v1, :cond_9

    const-wide/16 v0, -0x64

    return-wide v0

    .line 62
    :cond_9
    iget v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->attempts:I

    add-int/lit8 v0, v0, 0x1

    iput v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->attempts:I

    .line 63
    iget-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->currentBaseIntervalMillis:J

    long-to-float v0, v0

    iget v1, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->randomness:F

    const/high16 v2, 0x3f800000    # 1.0f

    sub-float v1, v2, v1

    mul-float v0, v0, v1

    .line 64
    iget-wide v3, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->currentBaseIntervalMillis:J

    long-to-float v1, v3

    iget v3, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->randomness:F

    add-float/2addr v3, v2

    mul-float v1, v1, v3

    .line 65
    iget-wide v2, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->currentBaseIntervalMillis:J

    iget-wide v4, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->maxIntervalMillis:J

    cmp-long v6, v2, v4

    if-gtz v6, :cond_3a

    .line 66
    iget-wide v2, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->currentBaseIntervalMillis:J

    long-to-float v2, v2

    iget v3, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->multiplier:F

    mul-float v2, v2, v3

    float-to-long v2, v2

    iget-wide v4, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->maxIntervalMillis:J

    invoke-static {v2, v3, v4, v5}, Ljava/lang/Math;->min(JJ)J

    move-result-wide v2

    iput-wide v2, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->currentBaseIntervalMillis:J

    .line 68
    :cond_3a
    iget-object v2, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->random:Ljava/security/SecureRandom;

    invoke-virtual {v2}, Ljava/security/SecureRandom;->nextFloat()F

    move-result v2

    sub-float/2addr v1, v0

    mul-float v2, v2, v1

    add-float/2addr v0, v2

    float-to-long v0, v0

    return-wide v0
.end method

.method public reset()V
    .registers 3

    .line 49
    iget-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->baseIntervalMillis:J

    iput-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->currentBaseIntervalMillis:J

    const/4 v0, 0x0

    .line 50
    iput v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff;->attempts:I

    return-void
.end method

###### Class com.helpshift.common.poller.ExponentialBackoff.Builder (com.helpshift.common.poller.ExponentialBackoff$Builder)
.class public Lcom/helpshift/common/poller/ExponentialBackoff$Builder;
.super Ljava/lang/Object;
.source "ExponentialBackoff.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/poller/ExponentialBackoff;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Builder"
.end annotation


# static fields
.field public static final ERROR_BASE_INTERVAL_RANGE:Ljava/lang/String; = "Base interval can\'t be negative or zero"

.field public static final ERROR_MAX_ATTEMPTS_RANGE:Ljava/lang/String; = "Max attempts can\'t be negative or zero"

.field public static final ERROR_MAX_INTERVAL_LESS_THAN_BASE_INTERVAL:Ljava/lang/String; = "Max interval can\'t be less than base interval"

.field public static final ERROR_MAX_INTERVAL_RANGE:Ljava/lang/String; = "Max interval can\'t be negative or zero"

.field public static final ERROR_MULTIPLIER_RANGE:Ljava/lang/String; = "Multiplier can\'t be less than 1"

.field public static final ERROR_RANDOMNESS_RANGE:Ljava/lang/String; = "Randomness must be between 0 and 1 (both inclusive)"


# instance fields
.field baseIntervalMillis:J

.field maxAttempts:I

.field maxIntervalMillis:J

.field multiplier:F

.field randomness:F


# direct methods
.method public constructor <init>()V
    .registers 4

    .line 87
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 88
    sget-object v0, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v1, 0xa

    invoke-virtual {v0, v1, v2}, Ljava/util/concurrent/TimeUnit;->toMillis(J)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->baseIntervalMillis:J

    .line 89
    sget-object v0, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v1, 0x3c

    invoke-virtual {v0, v1, v2}, Ljava/util/concurrent/TimeUnit;->toMillis(J)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxIntervalMillis:J

    const/high16 v0, 0x3f000000    # 0.5f

    .line 90
    iput v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->randomness:F

    const/high16 v0, 0x40000000    # 2.0f

    .line 91
    iput v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->multiplier:F

    const v0, 0x7fffffff

    .line 92
    iput v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxAttempts:I

    return-void
.end method


# virtual methods
.method public build()Lcom/helpshift/common/poller/ExponentialBackoff;
    .registers 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/IllegalArgumentException;
        }
    .end annotation

    .line 176
    invoke-virtual {p0}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->validate()V

    .line 177
    new-instance v0, Lcom/helpshift/common/poller/ExponentialBackoff;

    invoke-direct {v0, p0}, Lcom/helpshift/common/poller/ExponentialBackoff;-><init>(Lcom/helpshift/common/poller/ExponentialBackoff$Builder;)V

    return-object v0
.end method

.method public setBaseInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;
    .registers 5

    .line 102
    iget-object v0, p1, Lcom/helpshift/common/poller/Delay;->timeUnit:Ljava/util/concurrent/TimeUnit;

    iget-wide v1, p1, Lcom/helpshift/common/poller/Delay;->delay:J

    invoke-virtual {v0, v1, v2}, Ljava/util/concurrent/TimeUnit;->toMillis(J)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->baseIntervalMillis:J

    return-object p0
.end method

.method public setMaxAttempts(I)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;
    .registers 2

    .line 150
    iput p1, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxAttempts:I

    return-object p0
.end method

.method public setMaxInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;
    .registers 5

    .line 113
    iget-object v0, p1, Lcom/helpshift/common/poller/Delay;->timeUnit:Ljava/util/concurrent/TimeUnit;

    iget-wide v1, p1, Lcom/helpshift/common/poller/Delay;->delay:J

    invoke-virtual {v0, v1, v2}, Ljava/util/concurrent/TimeUnit;->toMillis(J)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxIntervalMillis:J

    return-object p0
.end method

.method public setMultiplier(F)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;
    .registers 2

    .line 138
    iput p1, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->multiplier:F

    return-object p0
.end method

.method public setRandomness(F)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;
    .registers 2

    .line 125
    iput p1, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->randomness:F

    return-object p0
.end method

.method validate()V
    .registers 6

    .line 155
    iget-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->baseIntervalMillis:J

    const-wide/16 v2, 0x0

    cmp-long v4, v0, v2

    if-lez v4, :cond_58

    .line 158
    iget-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxIntervalMillis:J

    cmp-long v4, v0, v2

    if-lez v4, :cond_50

    .line 161
    iget-wide v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxIntervalMillis:J

    iget-wide v2, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->baseIntervalMillis:J

    cmp-long v4, v0, v2

    if-ltz v4, :cond_48

    .line 164
    iget v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->randomness:F

    const/4 v1, 0x0

    cmpg-float v0, v0, v1

    if-ltz v0, :cond_40

    iget v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->randomness:F

    const/high16 v1, 0x3f800000    # 1.0f

    cmpl-float v0, v0, v1

    if-gtz v0, :cond_40

    .line 167
    iget v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->multiplier:F

    cmpg-float v0, v0, v1

    if-ltz v0, :cond_38

    .line 170
    iget v0, p0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->maxAttempts:I

    if-lez v0, :cond_30

    return-void

    .line 171
    :cond_30
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Max attempts can\'t be negative or zero"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 168
    :cond_38
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Multiplier can\'t be less than 1"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 165
    :cond_40
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Randomness must be between 0 and 1 (both inclusive)"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 162
    :cond_48
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Max interval can\'t be less than base interval"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 159
    :cond_50
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Max interval can\'t be negative or zero"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0

    .line 156
    :cond_58
    new-instance v0, Ljava/lang/IllegalArgumentException;

    const-string v1, "Base interval can\'t be negative or zero"

    invoke-direct {v0, v1}, Ljava/lang/IllegalArgumentException;-><init>(Ljava/lang/String;)V

    throw v0
.end method
