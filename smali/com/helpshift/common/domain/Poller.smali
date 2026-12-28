###### Class com.helpshift.common.domain.Poller (com.helpshift.common.domain.Poller)
.class public Lcom/helpshift/common/domain/Poller;
.super Ljava/lang/Object;
.source "Poller.java"


# instance fields
.field private activePollFunction:Lcom/helpshift/common/domain/PollFunction;

.field private aggressiveBackoff:Lcom/helpshift/common/poller/HttpBackoff;

.field private conservativeBackoff:Lcom/helpshift/common/poller/HttpBackoff;

.field private final domain:Lcom/helpshift/common/domain/Domain;

.field private passiveBackoff:Lcom/helpshift/common/poller/HttpBackoff;

.field private final poll:Lcom/helpshift/common/domain/F;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/domain/F;)V
    .registers 10

    .line 40
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 17
    new-instance v0, Lcom/helpshift/common/poller/HttpBackoff$Builder;

    invoke-direct {v0}, Lcom/helpshift/common/poller/HttpBackoff$Builder;-><init>()V

    sget-object v1, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v2, 0x5

    .line 18
    invoke-static {v2, v3, v1}, Lcom/helpshift/common/poller/Delay;->of(JLjava/util/concurrent/TimeUnit;)Lcom/helpshift/common/poller/Delay;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setBaseInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    sget-object v1, Ljava/util/concurrent/TimeUnit;->MINUTES:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v4, 0x1

    .line 19
    invoke-static {v4, v5, v1}, Lcom/helpshift/common/poller/Delay;->of(JLjava/util/concurrent/TimeUnit;)Lcom/helpshift/common/poller/Delay;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setMaxInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    const v1, 0x3dcccccd    # 0.1f

    .line 20
    invoke-virtual {v0, v1}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setRandomness(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    const/high16 v4, 0x40000000    # 2.0f

    .line 21
    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setMultiplier(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    .line 22
    invoke-direct {p0}, Lcom/helpshift/common/domain/Poller;->getPollerRetryPollicy()Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    move-result-object v4

    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setRetryPolicy(Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    .line 23
    invoke-virtual {v0}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->build()Lcom/helpshift/common/poller/HttpBackoff;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/common/domain/Poller;->conservativeBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    .line 24
    new-instance v0, Lcom/helpshift/common/poller/HttpBackoff$Builder;

    invoke-direct {v0}, Lcom/helpshift/common/poller/HttpBackoff$Builder;-><init>()V

    sget-object v4, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v5, 0x3

    .line 25
    invoke-static {v5, v6, v4}, Lcom/helpshift/common/poller/Delay;->of(JLjava/util/concurrent/TimeUnit;)Lcom/helpshift/common/poller/Delay;

    move-result-object v4

    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setBaseInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    sget-object v4, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    .line 26
    invoke-static {v5, v6, v4}, Lcom/helpshift/common/poller/Delay;->of(JLjava/util/concurrent/TimeUnit;)Lcom/helpshift/common/poller/Delay;

    move-result-object v4

    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setMaxInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    const/4 v4, 0x0

    .line 27
    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setRandomness(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    const/high16 v4, 0x3f800000    # 1.0f

    .line 28
    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setMultiplier(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    .line 29
    invoke-direct {p0}, Lcom/helpshift/common/domain/Poller;->getPollerRetryPollicy()Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    move-result-object v4

    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setRetryPolicy(Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    .line 30
    invoke-virtual {v0}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->build()Lcom/helpshift/common/poller/HttpBackoff;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/common/domain/Poller;->aggressiveBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    .line 32
    new-instance v0, Lcom/helpshift/common/poller/HttpBackoff$Builder;

    invoke-direct {v0}, Lcom/helpshift/common/poller/HttpBackoff$Builder;-><init>()V

    sget-object v4, Ljava/util/concurrent/TimeUnit;->SECONDS:Ljava/util/concurrent/TimeUnit;

    const-wide/16 v5, 0x1e

    .line 33
    invoke-static {v5, v6, v4}, Lcom/helpshift/common/poller/Delay;->of(JLjava/util/concurrent/TimeUnit;)Lcom/helpshift/common/poller/Delay;

    move-result-object v4

    invoke-virtual {v0, v4}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setBaseInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    sget-object v4, Ljava/util/concurrent/TimeUnit;->MINUTES:Ljava/util/concurrent/TimeUnit;

    .line 34
    invoke-static {v2, v3, v4}, Lcom/helpshift/common/poller/Delay;->of(JLjava/util/concurrent/TimeUnit;)Lcom/helpshift/common/poller/Delay;

    move-result-object v2

    invoke-virtual {v0, v2}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setMaxInterval(Lcom/helpshift/common/poller/Delay;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    .line 35
    invoke-virtual {v0, v1}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setRandomness(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    const/high16 v1, 0x40800000    # 4.0f

    .line 36
    invoke-virtual {v0, v1}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setMultiplier(F)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    .line 37
    invoke-direct {p0}, Lcom/helpshift/common/domain/Poller;->getPollerRetryPollicy()Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->setRetryPolicy(Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;)Lcom/helpshift/common/poller/HttpBackoff$Builder;

    move-result-object v0

    .line 38
    invoke-virtual {v0}, Lcom/helpshift/common/poller/HttpBackoff$Builder;->build()Lcom/helpshift/common/poller/HttpBackoff;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/common/domain/Poller;->passiveBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    .line 41
    iput-object p1, p0, Lcom/helpshift/common/domain/Poller;->domain:Lcom/helpshift/common/domain/Domain;

    .line 42
    iput-object p2, p0, Lcom/helpshift/common/domain/Poller;->poll:Lcom/helpshift/common/domain/F;

    return-void
.end method

.method private getPollerRetryPollicy()Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;
    .registers 2

    .line 87
    new-instance v0, Lcom/helpshift/common/domain/Poller$1;

    invoke-direct {v0, p0}, Lcom/helpshift/common/domain/Poller$1;-><init>(Lcom/helpshift/common/domain/Poller;)V

    return-object v0
.end method


# virtual methods
.method public declared-synchronized start(Lcom/helpshift/common/domain/PollingInterval;JLcom/helpshift/common/domain/PollFunction$PollFunctionListener;)V
    .registers 11

    monitor-enter p0

    .line 53
    :try_start_1
    invoke-virtual {p0}, Lcom/helpshift/common/domain/Poller;->stop()V
    :try_end_4
    .catchall {:try_start_1 .. :try_end_4} :catchall_50

    if-nez p1, :cond_8

    .line 56
    monitor-exit p0

    return-void

    .line 60
    :cond_8
    :try_start_8
    sget-object v0, Lcom/helpshift/common/domain/Poller$2;->$SwitchMap$com$helpshift$common$domain$PollingInterval:[I

    invoke-virtual {p1}, Lcom/helpshift/common/domain/PollingInterval;->ordinal()I

    move-result p1

    aget p1, v0, p1

    packed-switch p1, :pswitch_data_54

    goto :goto_49

    .line 68
    :pswitch_14
    new-instance p1, Lcom/helpshift/common/domain/PollFunction;

    iget-object v1, p0, Lcom/helpshift/common/domain/Poller;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v2, p0, Lcom/helpshift/common/domain/Poller;->conservativeBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    iget-object v3, p0, Lcom/helpshift/common/domain/Poller;->poll:Lcom/helpshift/common/domain/F;

    sget-object v4, Lcom/helpshift/common/domain/PollingInterval;->CONSERVATIVE:Lcom/helpshift/common/domain/PollingInterval;

    move-object v0, p1

    move-object v5, p4

    invoke-direct/range {v0 .. v5}, Lcom/helpshift/common/domain/PollFunction;-><init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/poller/HttpBackoff;Lcom/helpshift/common/domain/F;Lcom/helpshift/common/domain/PollingInterval;Lcom/helpshift/common/domain/PollFunction$PollFunctionListener;)V

    iput-object p1, p0, Lcom/helpshift/common/domain/Poller;->activePollFunction:Lcom/helpshift/common/domain/PollFunction;

    goto :goto_49

    .line 65
    :pswitch_26
    new-instance p1, Lcom/helpshift/common/domain/PollFunction;

    iget-object v1, p0, Lcom/helpshift/common/domain/Poller;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v2, p0, Lcom/helpshift/common/domain/Poller;->passiveBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    iget-object v3, p0, Lcom/helpshift/common/domain/Poller;->poll:Lcom/helpshift/common/domain/F;

    sget-object v4, Lcom/helpshift/common/domain/PollingInterval;->PASSIVE:Lcom/helpshift/common/domain/PollingInterval;

    move-object v0, p1

    move-object v5, p4

    invoke-direct/range {v0 .. v5}, Lcom/helpshift/common/domain/PollFunction;-><init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/poller/HttpBackoff;Lcom/helpshift/common/domain/F;Lcom/helpshift/common/domain/PollingInterval;Lcom/helpshift/common/domain/PollFunction$PollFunctionListener;)V

    iput-object p1, p0, Lcom/helpshift/common/domain/Poller;->activePollFunction:Lcom/helpshift/common/domain/PollFunction;

    goto :goto_49

    .line 62
    :pswitch_38
    new-instance p1, Lcom/helpshift/common/domain/PollFunction;

    iget-object v1, p0, Lcom/helpshift/common/domain/Poller;->domain:Lcom/helpshift/common/domain/Domain;

    iget-object v2, p0, Lcom/helpshift/common/domain/Poller;->aggressiveBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    iget-object v3, p0, Lcom/helpshift/common/domain/Poller;->poll:Lcom/helpshift/common/domain/F;

    sget-object v4, Lcom/helpshift/common/domain/PollingInterval;->AGGRESSIVE:Lcom/helpshift/common/domain/PollingInterval;

    move-object v0, p1

    move-object v5, p4

    invoke-direct/range {v0 .. v5}, Lcom/helpshift/common/domain/PollFunction;-><init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/poller/HttpBackoff;Lcom/helpshift/common/domain/F;Lcom/helpshift/common/domain/PollingInterval;Lcom/helpshift/common/domain/PollFunction$PollFunctionListener;)V

    iput-object p1, p0, Lcom/helpshift/common/domain/Poller;->activePollFunction:Lcom/helpshift/common/domain/PollFunction;

    .line 73
    :goto_49
    iget-object p1, p0, Lcom/helpshift/common/domain/Poller;->activePollFunction:Lcom/helpshift/common/domain/PollFunction;

    invoke-virtual {p1, p2, p3}, Lcom/helpshift/common/domain/PollFunction;->start(J)V
    :try_end_4e
    .catchall {:try_start_8 .. :try_end_4e} :catchall_50

    .line 74
    monitor-exit p0

    return-void

    :catchall_50
    move-exception p1

    .line 52
    monitor-exit p0

    throw p1

    nop

    :pswitch_data_54
    .packed-switch 0x1
        :pswitch_38
        :pswitch_26
        :pswitch_14
    .end packed-switch
.end method

.method public declared-synchronized stop()V
    .registers 2

    monitor-enter p0

    .line 80
    :try_start_1
    iget-object v0, p0, Lcom/helpshift/common/domain/Poller;->activePollFunction:Lcom/helpshift/common/domain/PollFunction;

    if-eqz v0, :cond_d

    .line 81
    iget-object v0, p0, Lcom/helpshift/common/domain/Poller;->activePollFunction:Lcom/helpshift/common/domain/PollFunction;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/PollFunction;->stop()V

    const/4 v0, 0x0

    .line 82
    iput-object v0, p0, Lcom/helpshift/common/domain/Poller;->activePollFunction:Lcom/helpshift/common/domain/PollFunction;
    :try_end_d
    .catchall {:try_start_1 .. :try_end_d} :catchall_f

    .line 84
    :cond_d
    monitor-exit p0

    return-void

    :catchall_f
    move-exception v0

    .line 79
    monitor-exit p0

    throw v0
.end method

###### Class com.helpshift.common.domain.Poller.AnonymousClass1 (com.helpshift.common.domain.Poller$1)
.class Lcom/helpshift/common/domain/Poller$1;
.super Ljava/lang/Object;
.source "Poller.java"

# interfaces
.implements Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/domain/Poller;->getPollerRetryPollicy()Lcom/helpshift/common/poller/HttpBackoff$RetryPolicy;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/domain/Poller;


# direct methods
.method constructor <init>(Lcom/helpshift/common/domain/Poller;)V
    .registers 2

    .line 87
    iput-object p1, p0, Lcom/helpshift/common/domain/Poller$1;->this$0:Lcom/helpshift/common/domain/Poller;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public shouldRetry(I)Z
    .registers 4

    .line 95
    sget-object v0, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->AUTH_TOKEN_NOT_PROVIDED:Ljava/lang/Integer;

    invoke-virtual {v0}, Ljava/lang/Integer;->intValue()I

    move-result v0

    const/4 v1, 0x0

    if-eq p1, v0, :cond_21

    sget-object v0, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->INVALID_AUTH_TOKEN:Ljava/lang/Integer;

    .line 96
    invoke-virtual {v0}, Ljava/lang/Integer;->intValue()I

    move-result v0

    if-ne p1, v0, :cond_12

    goto :goto_21

    .line 100
    :cond_12
    sget-object v0, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->NOT_RETRIABLE_STATUS_CODES:Ljava/util/Set;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    invoke-interface {v0, p1}, Ljava/util/Set;->contains(Ljava/lang/Object;)Z

    move-result p1

    if-eqz p1, :cond_1f

    return v1

    :cond_1f
    const/4 p1, 0x1

    return p1

    :cond_21
    :goto_21
    return v1
.end method

###### Class com.helpshift.common.domain.Poller.AnonymousClass2 (com.helpshift.common.domain.Poller$2)
.class synthetic Lcom/helpshift/common/domain/Poller$2;
.super Ljava/lang/Object;
.source "Poller.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/domain/Poller;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$common$domain$PollingInterval:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 60
    invoke-static {}, Lcom/helpshift/common/domain/PollingInterval;->values()[Lcom/helpshift/common/domain/PollingInterval;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/common/domain/Poller$2;->$SwitchMap$com$helpshift$common$domain$PollingInterval:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/common/domain/Poller$2;->$SwitchMap$com$helpshift$common$domain$PollingInterval:[I

    sget-object v1, Lcom/helpshift/common/domain/PollingInterval;->AGGRESSIVE:Lcom/helpshift/common/domain/PollingInterval;

    invoke-virtual {v1}, Lcom/helpshift/common/domain/PollingInterval;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/common/domain/Poller$2;->$SwitchMap$com$helpshift$common$domain$PollingInterval:[I

    sget-object v1, Lcom/helpshift/common/domain/PollingInterval;->PASSIVE:Lcom/helpshift/common/domain/PollingInterval;

    invoke-virtual {v1}, Lcom/helpshift/common/domain/PollingInterval;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/common/domain/Poller$2;->$SwitchMap$com$helpshift$common$domain$PollingInterval:[I

    sget-object v1, Lcom/helpshift/common/domain/PollingInterval;->CONSERVATIVE:Lcom/helpshift/common/domain/PollingInterval;

    invoke-virtual {v1}, Lcom/helpshift/common/domain/PollingInterval;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    return-void
.end method
