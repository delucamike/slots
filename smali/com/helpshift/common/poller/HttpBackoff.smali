###### Class com.helpshift.common.poller.HttpBackoff (com.helpshift.common.poller.HttpBackoff)
.class public Lcom/helpshift/common/poller/HttpBackoff;
.super Ljava/lang/Object;
.source "HttpBackoff.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/common/poller/HttpBackoff$Builder;,
        Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;
    }
.end annotation


# instance fields
.field private final exponentialBackoff:Lcom/helpshift/common/poller/ExponentialBackoff;

.field private final retryPolicy:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;


# direct methods
.method constructor <init>(Lcom/helpshift/common/poller/HttpBackoff$Builder;)V
    .registers 4

    .line 15
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 16
    new-instance v0, Lcom/helpshift/common/poller/ExponentialBackoff;

    iget-object v1, p1, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-direct {v0, v1}, Lcom/helpshift/common/poller/ExponentialBackoff;-><init>(Lcom/helpshift/common/poller/ExponentialBackoff$Builder;)V

    iput-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff;->exponentialBackoff:Lcom/helpshift/common/poller/ExponentialBackoff;

    .line 17
    iget-object p1, p1, Lcom/helpshift/common/poller/HttpBackoff$Builder;->retryPolicy:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    iput-object p1, p0, Lcom/helpshift/common/poller/HttpBackoff;->retryPolicy:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    return-void
.end method


# virtual methods
.method public nextIntervalMillis(I)J
    .registers 5

    .line 35
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff;->exponentialBackoff:Lcom/helpshift/common/poller/ExponentialBackoff;

    invoke-virtual {v0}, Lcom/helpshift/common/poller/ExponentialBackoff;->nextIntervalMillis()J

    move-result-wide v0

    .line 36
    iget-object v2, p0, Lcom/helpshift/common/poller/HttpBackoff;->retryPolicy:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    invoke-interface {v2, p1}, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;->shouldRetry(I)Z

    move-result p1

    if-eqz p1, :cond_f

    return-wide v0

    :cond_f
    const-wide/16 v0, -0x64

    return-wide v0
.end method

.method public reset()V
    .registers 2

    .line 25
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff;->exponentialBackoff:Lcom/helpshift/common/poller/ExponentialBackoff;

    invoke-virtual {v0}, Lcom/helpshift/common/poller/ExponentialBackoff;->reset()V

    return-void
.end method

###### Class com.helpshift.common.poller.HttpBackoff.Builder (com.helpshift.common.poller.HttpBackoff$Builder)
.class public Lcom/helpshift/common/poller/HttpBackoff$Builder;
.super Ljava/lang/Object;
.source "HttpBackoff.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/poller/HttpBackoff;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Builder"
.end annotation


# instance fields
.field final exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

.field retryPolicy:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 74
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 75
    new-instance v0, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-direct {v0}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;-><init>()V

    iput-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    .line 76
    sget-object v0, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;->ALWAYS:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    iput-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->retryPolicy:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    return-void
.end method


# virtual methods
.method public build()Lcom/helpshift/common/poller/HttpBackoff;
    .registers 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/lang/IllegalArgumentException;
        }
    .end annotation

    .line 110
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-virtual {v0}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->validate()V

    .line 111
    new-instance v0, Lcom/helpshift/common/poller/HttpBackoff;

    invoke-direct {v0, p0}, Lcom/helpshift/common/poller/HttpBackoff;-><init>(Lcom/helpshift/common/poller/HttpBackoff$Builder;)V

    return-object v0
.end method

.method public setBaseInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;
    .registers 3

    .line 85
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-virtual {v0, p1}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->setBaseInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    return-object p0
.end method

.method public setMaxAttempts(I)Lcom/helpshift/common/poller/HttpBackoff$Builder;
    .registers 3

    .line 105
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-virtual {v0, p1}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->setMaxAttempts(I)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    return-object p0
.end method

.method public setMaxInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;
    .registers 3

    .line 90
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-virtual {v0, p1}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->setMaxInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    return-object p0
.end method

.method public setMultiplier(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;
    .registers 3

    .line 100
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-virtual {v0, p1}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->setMultiplier(F)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    return-object p0
.end method

.method public setRandomness(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;
    .registers 3

    .line 95
    iget-object v0, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->exponentialBackoffBuilder:Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    invoke-virtual {v0, p1}, Lcom/helpshift/common/poller/ExponentialBackoff$Builder;->setRandomness(F)Lcom/helpshift/common/poller/ExponentialBackoff$Builder;

    return-object p0
.end method

.method public setRetryPolicy(Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;)Lcom/helpshift/common/poller/HttpBackoff$Builder;
    .registers 2

    .line 80
    iput-object p1, p0, Lcom/helpshift/common/poller/HttpBackoff$Builder;->retryPolicy:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    return-object p0
.end method

###### Class com.helpshift.common.poller.HttpBackoff.RetryPolicy (com.helpshift.common.poller.HttpBackoff$RetryPolicy)
.class public interface abstract Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;
.super Ljava/lang/Object;
.source "HttpBackoff.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/poller/HttpBackoff;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "RetryPolicy"
.end annotation


# static fields
.field public static final ALWAYS:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

.field public static final FAILURE:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

.field public static final NEVER:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;


# direct methods
.method static constructor <clinit>()V
    .registers 1

    .line 44
    new-instance v0, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$1;

    invoke-direct {v0}, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$1;-><init>()V

    sput-object v0, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;->FAILURE:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    .line 52
    new-instance v0, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$2;

    invoke-direct {v0}, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$2;-><init>()V

    sput-object v0, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;->ALWAYS:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    .line 59
    new-instance v0, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$3;

    invoke-direct {v0}, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$3;-><init>()V

    sput-object v0, Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;->NEVER:Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    return-void
.end method


# virtual methods
.method public abstract shouldRetry(I)Z
.end method

###### Class com.helpshift.common.poller.HttpBackoff.RetryPolicy.AnonymousClass1 (com.helpshift.common.poller.HttpBackoff$RetryPolicy$1)
.class final Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$1;
.super Ljava/lang/Object;
.source "HttpBackoff.java"

# interfaces
.implements Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 44
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public shouldRetry(I)Z
    .registers 3

    .line 48
    sget-object v0, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->NOT_RETRIABLE_STATUS_CODES:Ljava/util/Set;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    invoke-interface {v0, p1}, Ljava/util/Set;->contains(Ljava/lang/Object;)Z

    move-result p1

    xor-int/lit8 p1, p1, 0x1

    return p1
.end method

###### Class com.helpshift.common.poller.HttpBackoff.RetryPolicy.AnonymousClass2 (com.helpshift.common.poller.HttpBackoff$RetryPolicy$2)
.class final Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$2;
.super Ljava/lang/Object;
.source "HttpBackoff.java"

# interfaces
.implements Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 52
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public shouldRetry(I)Z
    .registers 2

    const/4 p1, 0x1

    return p1
.end method

###### Class com.helpshift.common.poller.HttpBackoff.RetryPolicy.AnonymousClass3 (com.helpshift.common.poller.HttpBackoff$RetryPolicy$3)
.class final Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy$3;
.super Ljava/lang/Object;
.source "HttpBackoff.java"

# interfaces
.implements Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x8
    name = null
.end annotation


# direct methods
.method constructor <init>()V
    .registers 1

    .line 59
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public shouldRetry(I)Z
    .registers 2

    const/4 p1, 0x0

    return p1
.end method
