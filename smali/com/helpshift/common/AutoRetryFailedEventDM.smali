###### Class com.helpshift.common.AutoRetryFailedEventDM (com.helpshift.common.AutoRetryFailedEventDM)
.class public Lcom/helpshift/common/AutoRetryFailedEventDM;
.super Ljava/lang/Object;
.source "AutoRetryFailedEventDM.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;
    }
.end annotation


# instance fields
.field private final domain:Lcom/helpshift/common/domain/Domain;

.field private isBatcherScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

.field private isSendAllEventsScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

.field private listeners:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;",
            "Lcom/helpshift/common/AutoRetriableDM;",
            ">;"
        }
    .end annotation
.end field

.field private pendingRetryEventTypes:Ljava/util/Set;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Set<",
            "Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;",
            ">;"
        }
    .end annotation
.end field

.field private final platform:Lcom/helpshift/common/platform/Platform;

.field private final retryBackoff:Lcom/helpshift/common/poller/HttpBackoff;

.field private shouldScheduleAuthenticationEvent:Z


# direct methods
.method public constructor <init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/poller/HttpBackoff;)V
    .registers 6

    .line 41
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    const/4 v0, 0x1

    .line 34
    iput-boolean v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->shouldScheduleAuthenticationEvent:Z

    .line 36
    new-instance v0, Ljava/util/concurrent/atomic/AtomicBoolean;

    const/4 v1, 0x0

    invoke-direct {v0, v1}, Ljava/util/concurrent/atomic/AtomicBoolean;-><init>(Z)V

    iput-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->isBatcherScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

    .line 37
    new-instance v0, Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-direct {v0, v1}, Ljava/util/concurrent/atomic/AtomicBoolean;-><init>(Z)V

    iput-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->isSendAllEventsScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

    .line 38
    new-instance v0, Ljava/util/HashMap;

    invoke-direct {v0}, Ljava/util/HashMap;-><init>()V

    iput-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->listeners:Ljava/util/Map;

    .line 39
    new-instance v0, Ljava/util/LinkedHashSet;

    invoke-direct {v0}, Ljava/util/LinkedHashSet;-><init>()V

    invoke-static {v0}, Ljava/util/Collections;->synchronizedSet(Ljava/util/Set;)Ljava/util/Set;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    .line 42
    iput-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 43
    iput-object p2, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->platform:Lcom/helpshift/common/platform/Platform;

    .line 44
    iput-object p3, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/Set;
    .registers 1

    .line 29
    iget-object p0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    return-object p0
.end method

.method static synthetic access$100(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/concurrent/atomic/AtomicBoolean;
    .registers 1

    .line 29
    iget-object p0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->isSendAllEventsScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

    return-object p0
.end method

.method static synthetic access$200(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/concurrent/atomic/AtomicBoolean;
    .registers 1

    .line 29
    iget-object p0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->isBatcherScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

    return-object p0
.end method

.method private canRetryEventType(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)Z
    .registers 2

    .line 206
    invoke-direct {p0, p1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->isAuthenticatedType(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)Z

    move-result p1

    if-eqz p1, :cond_d

    .line 207
    iget-boolean p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->shouldScheduleAuthenticationEvent:Z

    if-eqz p1, :cond_b

    goto :goto_d

    :cond_b
    const/4 p1, 0x0

    goto :goto_e

    :cond_d
    :goto_d
    const/4 p1, 0x1

    :goto_e
    return p1
.end method

.method private isAuthenticatedType(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)Z
    .registers 3

    .line 192
    sget-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$5;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    invoke-virtual {p1}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ordinal()I

    move-result p1

    aget p1, v0, p1

    packed-switch p1, :pswitch_data_10

    const/4 p1, 0x0

    goto :goto_e

    :pswitch_d
    const/4 p1, 0x1

    :goto_e
    return p1

    nop

    :pswitch_data_10
    .packed-switch 0x1
        :pswitch_d
        :pswitch_d
        :pswitch_d
    .end packed-switch
.end method

.method private scheduleSync(ILjava/util/Set;)V
    .registers 10
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(I",
            "Ljava/util/Set<",
            "Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;",
            ">;)V"
        }
    .end annotation

    .line 110
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->isBatcherScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

    const/4 v1, 0x1

    const/4 v2, 0x0

    invoke-virtual {v0, v2, v1}, Ljava/util/concurrent/atomic/AtomicBoolean;->compareAndSet(ZZ)Z

    move-result v0

    if-eqz v0, :cond_26

    .line 111
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    invoke-virtual {v0, p1}, Lcom/helpshift/common/poller/HttpBackoff;->nextIntervalMillis(I)J

    move-result-wide v3

    const-wide/16 v5, -0x64

    cmp-long p1, v3, v5

    if-eqz p1, :cond_21

    .line 113
    iget-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$3;

    invoke-direct {v0, p0, p2}, Lcom/helpshift/common/AutoRetryFailedEventDM$3;-><init>(Lcom/helpshift/common/AutoRetryFailedEventDM;Ljava/util/Set;)V

    invoke-virtual {p1, v0, v3, v4}, Lcom/helpshift/common/domain/Domain;->runDelayedInParallel(Lcom/helpshift/common/domain/F;J)V

    goto :goto_26

    .line 122
    :cond_21
    iget-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->isBatcherScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

    invoke-virtual {p1, v1, v2}, Ljava/util/concurrent/atomic/AtomicBoolean;->compareAndSet(ZZ)Z

    :cond_26
    :goto_26
    return-void
.end method


# virtual methods
.method public onUserAuthenticationUpdated()V
    .registers 3

    .line 176
    iget-boolean v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->shouldScheduleAuthenticationEvent:Z

    if-eqz v0, :cond_5

    return-void

    :cond_5
    const/4 v0, 0x1

    .line 180
    iput-boolean v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->shouldScheduleAuthenticationEvent:Z

    .line 182
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/common/AutoRetryFailedEventDM$4;

    invoke-direct {v1, p0}, Lcom/helpshift/common/AutoRetryFailedEventDM$4;-><init>(Lcom/helpshift/common/AutoRetryFailedEventDM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public register(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;Lcom/helpshift/common/AutoRetriableDM;)V
    .registers 4

    .line 48
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->listeners:Ljava/util/Map;

    invoke-interface {v0, p1, p2}, Ljava/util/Map;->put(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;

    return-void
.end method

.method public resetBackoff()V
    .registers 2

    .line 106
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    invoke-virtual {v0}, Lcom/helpshift/common/poller/HttpBackoff;->reset()V

    return-void
.end method

.method retryFailedApis(Ljava/util/Set;)V
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Set<",
            "Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;",
            ">;)V"
        }
    .end annotation

    .line 129
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->platform:Lcom/helpshift/common/platform/Platform;

    invoke-interface {v0}, Lcom/helpshift/common/platform/Platform;->isOnline()Z

    move-result v0

    const/4 v1, 0x0

    if-nez v0, :cond_d

    .line 130
    invoke-direct {p0, v1, p1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->scheduleSync(ILjava/util/Set;)V

    return-void

    .line 134
    :cond_d
    new-instance v0, Ljava/util/LinkedList;

    invoke-direct {v0, p1}, Ljava/util/LinkedList;-><init>(Ljava/util/Collection;)V

    .line 136
    :try_start_12
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :goto_16
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_5a

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    .line 138
    invoke-direct {p0, v2}, Lcom/helpshift/common/AutoRetryFailedEventDM;->canRetryEventType(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)Z

    move-result v3

    if-nez v3, :cond_29

    goto :goto_16

    .line 141
    :cond_29
    iget-object v3, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->listeners:Ljava/util/Map;

    invoke-interface {v3, v2}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v3

    check-cast v3, Lcom/helpshift/common/AutoRetriableDM;

    if-nez v3, :cond_3c

    .line 144
    iget-object v3, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    invoke-interface {v3, v2}, Ljava/util/Set;->remove(Ljava/lang/Object;)Z

    .line 145
    invoke-interface {p1, v2}, Ljava/util/Set;->remove(Ljava/lang/Object;)Z
    :try_end_3b
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_12 .. :try_end_3b} :catch_60

    goto :goto_16

    .line 150
    :cond_3c
    :try_start_3c
    invoke-interface {v3, v2}, Lcom/helpshift/common/AutoRetriableDM;->sendFailedApiCalls(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)V

    .line 151
    iget-object v3, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    invoke-interface {v3, v2}, Ljava/util/Set;->remove(Ljava/lang/Object;)Z

    .line 153
    invoke-interface {p1, v2}, Ljava/util/Set;->remove(Ljava/lang/Object;)Z
    :try_end_47
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_3c .. :try_end_47} :catch_48

    goto :goto_16

    :catch_48
    move-exception v2

    .line 157
    :try_start_49
    iget-object v3, v2, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    sget-object v4, Lcom/helpshift/common/exception/NetworkException;->INVALID_AUTH_TOKEN:Lcom/helpshift/common/exception/NetworkException;

    if-eq v3, v4, :cond_57

    iget-object v3, v2, Lcom/helpshift/common/exception/RootAPIException;->exceptionType:Lcom/helpshift/common/exception/ExceptionType;

    sget-object v4, Lcom/helpshift/common/exception/NetworkException;->AUTH_TOKEN_NOT_PROVIDED:Lcom/helpshift/common/exception/NetworkException;

    if-ne v3, v4, :cond_56

    goto :goto_57

    .line 162
    :cond_56
    throw v2

    .line 159
    :cond_57
    :goto_57
    iput-boolean v1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->shouldScheduleAuthenticationEvent:Z

    goto :goto_16

    .line 166
    :cond_5a
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryBackoff:Lcom/helpshift/common/poller/HttpBackoff;

    invoke-virtual {v0}, Lcom/helpshift/common/poller/HttpBackoff;->reset()V
    :try_end_5f
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_49 .. :try_end_5f} :catch_60

    goto :goto_68

    :catch_60
    move-exception v0

    .line 169
    invoke-virtual {v0}, Lcom/helpshift/common/exception/RootAPIException;->getServerStatusCode()I

    move-result v0

    .line 170
    invoke-direct {p0, v0, p1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->scheduleSync(ILjava/util/Set;)V

    :goto_68
    return-void
.end method

.method public scheduleRetryTaskForEventType(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;I)V
    .registers 4

    .line 52
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    invoke-interface {v0, p1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 53
    invoke-direct {p0, p1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->isAuthenticatedType(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)Z

    move-result p1

    if-eqz p1, :cond_26

    .line 55
    sget-object p1, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->INVALID_AUTH_TOKEN:Ljava/lang/Integer;

    invoke-virtual {p1}, Ljava/lang/Integer;->intValue()I

    move-result p1

    if-eq p2, p1, :cond_22

    sget-object p1, Lcom/helpshift/common/domain/network/NetworkErrorCodes;->AUTH_TOKEN_NOT_PROVIDED:Ljava/lang/Integer;

    .line 56
    invoke-virtual {p1}, Ljava/lang/Integer;->intValue()I

    move-result p1

    if-ne p2, p1, :cond_1c

    goto :goto_22

    .line 60
    :cond_1c
    iget-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    invoke-direct {p0, p2, p1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->scheduleSync(ILjava/util/Set;)V

    goto :goto_2b

    :cond_22
    :goto_22
    const/4 p1, 0x0

    .line 57
    iput-boolean p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->shouldScheduleAuthenticationEvent:Z

    goto :goto_2b

    .line 64
    :cond_26
    iget-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    invoke-direct {p0, p2, p1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->scheduleSync(ILjava/util/Set;)V

    :goto_2b
    return-void
.end method

.method public sendAllEvents()V
    .registers 4

    .line 69
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->isSendAllEventsScheduled:Ljava/util/concurrent/atomic/AtomicBoolean;

    const/4 v1, 0x0

    const/4 v2, 0x1

    invoke-virtual {v0, v1, v2}, Ljava/util/concurrent/atomic/AtomicBoolean;->compareAndSet(ZZ)Z

    move-result v0

    if-nez v0, :cond_b

    return-void

    .line 73
    :cond_b
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->MIGRATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 74
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->SYNC_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 75
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->PUSH_TOKEN:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 76
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->CLEAR_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 77
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->CONVERSATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 78
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->FAQ:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 79
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->pendingRetryEventTypes:Ljava/util/Set;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ANALYTICS:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 80
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/common/AutoRetryFailedEventDM$1;

    invoke-direct {v1, p0}, Lcom/helpshift/common/AutoRetryFailedEventDM$1;-><init>(Lcom/helpshift/common/AutoRetryFailedEventDM;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public sendEventForcefully(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)V
    .registers 4

    .line 95
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/common/AutoRetryFailedEventDM$2;

    invoke-direct {v1, p0, p1}, Lcom/helpshift/common/AutoRetryFailedEventDM$2;-><init>(Lcom/helpshift/common/AutoRetryFailedEventDM;Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

###### Class com.helpshift.common.AutoRetryFailedEventDM.AnonymousClass1 (com.helpshift.common.AutoRetryFailedEventDM$1)
.class Lcom/helpshift/common/AutoRetryFailedEventDM$1;
.super Lcom/helpshift/common/domain/F;
.source "AutoRetryFailedEventDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/AutoRetryFailedEventDM;->sendAllEvents()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;


# direct methods
.method constructor <init>(Lcom/helpshift/common/AutoRetryFailedEventDM;)V
    .registers 2

    .line 80
    iput-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$1;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 5

    const/4 v0, 0x0

    const/4 v1, 0x1

    .line 84
    :try_start_2
    iget-object v2, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$1;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    iget-object v3, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$1;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-static {v3}, Lcom/helpshift/common/AutoRetryFailedEventDM;->access$000(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/Set;

    move-result-object v3

    invoke-virtual {v2, v3}, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryFailedApis(Ljava/util/Set;)V
    :try_end_d
    .catchall {:try_start_2 .. :try_end_d} :catchall_17

    .line 88
    iget-object v2, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$1;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-static {v2}, Lcom/helpshift/common/AutoRetryFailedEventDM;->access$100(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/concurrent/atomic/AtomicBoolean;

    move-result-object v2

    invoke-virtual {v2, v1, v0}, Ljava/util/concurrent/atomic/AtomicBoolean;->compareAndSet(ZZ)Z

    return-void

    :catchall_17
    move-exception v2

    iget-object v3, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$1;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-static {v3}, Lcom/helpshift/common/AutoRetryFailedEventDM;->access$100(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/concurrent/atomic/AtomicBoolean;

    move-result-object v3

    invoke-virtual {v3, v1, v0}, Ljava/util/concurrent/atomic/AtomicBoolean;->compareAndSet(ZZ)Z

    .line 89
    throw v2
.end method

###### Class com.helpshift.common.AutoRetryFailedEventDM.AnonymousClass2 (com.helpshift.common.AutoRetryFailedEventDM$2)
.class Lcom/helpshift/common/AutoRetryFailedEventDM$2;
.super Lcom/helpshift/common/domain/F;
.source "AutoRetryFailedEventDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/AutoRetryFailedEventDM;->sendEventForcefully(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

.field final synthetic val$eventType:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;


# direct methods
.method constructor <init>(Lcom/helpshift/common/AutoRetryFailedEventDM;Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)V
    .registers 3

    .line 95
    iput-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$2;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    iput-object p2, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$2;->val$eventType:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 98
    new-instance v0, Ljava/util/LinkedHashSet;

    invoke-direct {v0}, Ljava/util/LinkedHashSet;-><init>()V

    .line 99
    iget-object v1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$2;->val$eventType:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-interface {v0, v1}, Ljava/util/Set;->add(Ljava/lang/Object;)Z

    .line 100
    iget-object v1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$2;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-virtual {v1, v0}, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryFailedApis(Ljava/util/Set;)V

    return-void
.end method

###### Class com.helpshift.common.AutoRetryFailedEventDM.AnonymousClass3 (com.helpshift.common.AutoRetryFailedEventDM$3)
.class Lcom/helpshift/common/AutoRetryFailedEventDM$3;
.super Lcom/helpshift/common/domain/F;
.source "AutoRetryFailedEventDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/AutoRetryFailedEventDM;->scheduleSync(ILjava/util/Set;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

.field final synthetic val$eventTypes:Ljava/util/Set;


# direct methods
.method constructor <init>(Lcom/helpshift/common/AutoRetryFailedEventDM;Ljava/util/Set;)V
    .registers 3

    .line 113
    iput-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$3;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    iput-object p2, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$3;->val$eventTypes:Ljava/util/Set;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 116
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$3;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-static {v0}, Lcom/helpshift/common/AutoRetryFailedEventDM;->access$200(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/concurrent/atomic/AtomicBoolean;

    move-result-object v0

    const/4 v1, 0x1

    const/4 v2, 0x0

    invoke-virtual {v0, v1, v2}, Ljava/util/concurrent/atomic/AtomicBoolean;->compareAndSet(ZZ)Z

    .line 117
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$3;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    iget-object v1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$3;->val$eventTypes:Ljava/util/Set;

    invoke-virtual {v0, v1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryFailedApis(Ljava/util/Set;)V

    return-void
.end method

###### Class com.helpshift.common.AutoRetryFailedEventDM.AnonymousClass4 (com.helpshift.common.AutoRetryFailedEventDM$4)
.class Lcom/helpshift/common/AutoRetryFailedEventDM$4;
.super Lcom/helpshift/common/domain/F;
.source "AutoRetryFailedEventDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/AutoRetryFailedEventDM;->onUserAuthenticationUpdated()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;


# direct methods
.method constructor <init>(Lcom/helpshift/common/AutoRetryFailedEventDM;)V
    .registers 2

    .line 182
    iput-object p1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$4;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 3

    .line 185
    iget-object v0, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$4;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    iget-object v1, p0, Lcom/helpshift/common/AutoRetryFailedEventDM$4;->this$0:Lcom/helpshift/common/AutoRetryFailedEventDM;

    invoke-static {v1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->access$000(Lcom/helpshift/common/AutoRetryFailedEventDM;)Ljava/util/Set;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/common/AutoRetryFailedEventDM;->retryFailedApis(Ljava/util/Set;)V

    return-void
.end method

###### Class com.helpshift.common.AutoRetryFailedEventDM.AnonymousClass5 (com.helpshift.common.AutoRetryFailedEventDM$5)
.class synthetic Lcom/helpshift/common/AutoRetryFailedEventDM$5;
.super Ljava/lang/Object;
.source "AutoRetryFailedEventDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/AutoRetryFailedEventDM;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 192
    invoke-static {}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->values()[Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$5;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$5;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->PUSH_TOKEN:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v1}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$5;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->CONVERSATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v1}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    :try_start_1f
    sget-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$5;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->SYNC_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v1}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ordinal()I

    move-result v1

    const/4 v2, 0x3

    aput v2, v0, v1
    :try_end_2a
    .catch Ljava/lang/NoSuchFieldError; {:try_start_1f .. :try_end_2a} :catch_2a

    :catch_2a
    return-void
.end method

###### Class com.helpshift.common.AutoRetryFailedEventDM.EventType (com.helpshift.common.AutoRetryFailedEventDM$EventType)
.class public final enum Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;
.super Ljava/lang/Enum;
.source "AutoRetryFailedEventDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/AutoRetryFailedEventDM;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "EventType"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

.field public static final enum ANALYTICS:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

.field public static final enum CLEAR_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

.field public static final enum CONVERSATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

.field public static final enum FAQ:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

.field public static final enum MIGRATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

.field public static final enum PUSH_TOKEN:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

.field public static final enum SYNC_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;


# direct methods
.method static constructor <clinit>()V
    .registers 9

    .line 211
    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const-string v1, "MIGRATION"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->MIGRATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    .line 212
    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const-string v1, "SYNC_USER"

    const/4 v3, 0x1

    invoke-direct {v0, v1, v3}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->SYNC_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    .line 213
    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const-string v1, "PUSH_TOKEN"

    const/4 v4, 0x2

    invoke-direct {v0, v1, v4}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->PUSH_TOKEN:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    .line 214
    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const-string v1, "CLEAR_USER"

    const/4 v5, 0x3

    invoke-direct {v0, v1, v5}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->CLEAR_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    .line 215
    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const-string v1, "CONVERSATION"

    const/4 v6, 0x4

    invoke-direct {v0, v1, v6}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->CONVERSATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    .line 216
    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const-string v1, "FAQ"

    const/4 v7, 0x5

    invoke-direct {v0, v1, v7}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->FAQ:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    .line 217
    new-instance v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const-string v1, "ANALYTICS"

    const/4 v8, 0x6

    invoke-direct {v0, v1, v8}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ANALYTICS:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    const/4 v0, 0x7

    .line 210
    new-array v0, v0, [Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->MIGRATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    aput-object v1, v0, v2

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->SYNC_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    aput-object v1, v0, v3

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->PUSH_TOKEN:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    aput-object v1, v0, v4

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->CLEAR_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    aput-object v1, v0, v5

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->CONVERSATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    aput-object v1, v0, v6

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->FAQ:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    aput-object v1, v0, v7

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ANALYTICS:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    aput-object v1, v0, v8

    sput-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->$VALUES:[Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 210
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;
    .registers 2

    .line 210
    const-class v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    return-object p0
.end method

.method public static values()[Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;
    .registers 1

    .line 210
    sget-object v0, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->$VALUES:[Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v0}, [Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    return-object v0
.end method
