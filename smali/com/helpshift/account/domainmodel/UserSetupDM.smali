###### Class com.helpshift.account.domainmodel.UserSetupDM (com.helpshift.account.domainmodel.UserSetupDM)
.class public Lcom/helpshift/account/domainmodel/UserSetupDM;
.super Ljava/lang/Object;
.source "UserSetupDM.java"

# interfaces
.implements Lcom/helpshift/account/domainmodel/UserSyncDM$UserSyncListener;
.implements Lcom/helpshift/migration/RemoteDataMigrator$RemoteDataMigratorListener;
.implements Lcom/helpshift/redaction/RedactionManager$RedactionManagerListener;
.implements Lcom/helpshift/common/AutoRetriableDM;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;
    }
.end annotation


# instance fields
.field domain:Lcom/helpshift/common/domain/Domain;

.field private redactionManager:Lcom/helpshift/redaction/RedactionManager;

.field private remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

.field userDM:Lcom/helpshift/account/domainmodel/UserDM;

.field private userSetupListener:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;",
            ">;"
        }
    .end annotation
.end field

.field private userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/account/domainmodel/UserManagerDM;Lcom/helpshift/account/domainmodel/IUserSyncExecutor;)V
    .registers 14

    .line 36
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 37
    iput-object p2, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 38
    iput-object p3, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userDM:Lcom/helpshift/account/domainmodel/UserDM;

    .line 41
    new-instance v7, Lcom/helpshift/account/domainmodel/UserSyncDM;

    move-object v0, v7

    move-object v1, p1

    move-object v2, p2

    move-object v3, p3

    move-object v4, p4

    move-object v5, p5

    move-object v6, p0

    invoke-direct/range {v0 .. v6}, Lcom/helpshift/account/domainmodel/UserSyncDM;-><init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/account/domainmodel/UserManagerDM;Lcom/helpshift/account/domainmodel/IUserSyncExecutor;Lcom/helpshift/account/domainmodel/UserSyncDM$UserSyncListener;)V

    iput-object v7, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;

    .line 42
    new-instance p4, Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-direct {p4, p1, p2, p3, p0}, Lcom/helpshift/migration/RemoteDataMigrator;-><init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/migration/RemoteDataMigrator$RemoteDataMigratorListener;)V

    iput-object p4, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    .line 43
    new-instance p4, Lcom/helpshift/redaction/RedactionManager;

    invoke-direct {p4, p1, p2, p3, p0}, Lcom/helpshift/redaction/RedactionManager;-><init>(Lcom/helpshift/common/platform/Platform;Lcom/helpshift/common/domain/Domain;Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/redaction/RedactionManager$RedactionManagerListener;)V

    iput-object p4, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->redactionManager:Lcom/helpshift/redaction/RedactionManager;

    return-void
.end method

.method private onMigrationStateChange(Lcom/helpshift/migration/MigrationState;)V
    .registers 3

    .line 157
    sget-object v0, Lcom/helpshift/migration/MigrationState;->COMPLETED:Lcom/helpshift/migration/MigrationState;

    if-ne p1, v0, :cond_1d

    .line 158
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserSyncDM;->getSyncState()Lcom/helpshift/account/domainmodel/UserSyncStatus;

    move-result-object p1

    .line 159
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSyncStatus;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-eq p1, v0, :cond_19

    sget-object v0, Lcom/helpshift/account/domainmodel/UserSyncStatus;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne p1, v0, :cond_13

    goto :goto_19

    .line 164
    :cond_13
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserSyncDM;->syncUser()V

    goto :goto_3a

    .line 161
    :cond_19
    :goto_19
    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->onUserSyncStateChange(Lcom/helpshift/account/domainmodel/UserSyncStatus;)V

    goto :goto_3a

    .line 167
    :cond_1d
    sget-object v0, Lcom/helpshift/migration/MigrationState;->IN_PROGRESS:Lcom/helpshift/migration/MigrationState;

    if-ne p1, v0, :cond_27

    .line 168
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    goto :goto_3a

    .line 170
    :cond_27
    sget-object v0, Lcom/helpshift/migration/MigrationState;->FAILED:Lcom/helpshift/migration/MigrationState;

    if-ne p1, v0, :cond_31

    .line 171
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->FAILED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    goto :goto_3a

    .line 173
    :cond_31
    sget-object v0, Lcom/helpshift/migration/MigrationState;->NOT_STARTED:Lcom/helpshift/migration/MigrationState;

    if-ne p1, v0, :cond_3a

    .line 174
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->NON_STARTED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    :cond_3a
    :goto_3a
    return-void
.end method

.method private onRedactionStateChange(Lcom/helpshift/redaction/RedactionState;)V
    .registers 3

    .line 137
    sget-object v0, Lcom/helpshift/redaction/RedactionState;->COMPLETED:Lcom/helpshift/redaction/RedactionState;

    if-ne p1, v0, :cond_1d

    .line 138
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-virtual {p1}, Lcom/helpshift/migration/RemoteDataMigrator;->getProfileMigrationState()Lcom/helpshift/migration/MigrationState;

    move-result-object p1

    .line 140
    sget-object v0, Lcom/helpshift/migration/MigrationState;->COMPLETED:Lcom/helpshift/migration/MigrationState;

    if-eq p1, v0, :cond_19

    sget-object v0, Lcom/helpshift/migration/MigrationState;->IN_PROGRESS:Lcom/helpshift/migration/MigrationState;

    if-ne p1, v0, :cond_13

    goto :goto_19

    .line 145
    :cond_13
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-virtual {p1}, Lcom/helpshift/migration/RemoteDataMigrator;->startProfileMigration()V

    goto :goto_30

    .line 142
    :cond_19
    :goto_19
    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->onMigrationStateChange(Lcom/helpshift/migration/MigrationState;)V

    goto :goto_30

    .line 148
    :cond_1d
    sget-object v0, Lcom/helpshift/redaction/RedactionState;->IN_PROGRESS:Lcom/helpshift/redaction/RedactionState;

    if-ne p1, v0, :cond_27

    .line 149
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    goto :goto_30

    .line 151
    :cond_27
    sget-object v0, Lcom/helpshift/redaction/RedactionState;->PENDING:Lcom/helpshift/redaction/RedactionState;

    if-ne p1, v0, :cond_30

    .line 152
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->NON_STARTED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    :cond_30
    :goto_30
    return-void
.end method

.method private onUserSyncStateChange(Lcom/helpshift/account/domainmodel/UserSyncStatus;)V
    .registers 3

    .line 179
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSyncStatus;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne p1, v0, :cond_a

    .line 180
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    goto :goto_27

    .line 182
    :cond_a
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSyncStatus;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne p1, v0, :cond_14

    .line 183
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    goto :goto_27

    .line 185
    :cond_14
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSyncStatus;->FAILED:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne p1, v0, :cond_1e

    .line 186
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->FAILED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    goto :goto_27

    .line 188
    :cond_1e
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSyncStatus;->NOT_STARTED:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne p1, v0, :cond_27

    .line 189
    sget-object p1, Lcom/helpshift/account/domainmodel/UserSetupState;->NON_STARTED:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V

    :cond_27
    :goto_27
    return-void
.end method

.method private updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V
    .registers 5

    .line 194
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSetupListener:Ljava/lang/ref/WeakReference;

    if-nez v0, :cond_6

    const/4 v0, 0x0

    goto :goto_e

    :cond_6
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSetupListener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;

    :goto_e
    if-eqz v0, :cond_1a

    .line 197
    iget-object v1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v2, Lcom/helpshift/account/domainmodel/UserSetupDM$1;

    invoke-direct {v2, p0, v0, p1}, Lcom/helpshift/account/domainmodel/UserSetupDM$1;-><init>(Lcom/helpshift/account/domainmodel/UserSetupDM;Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;Lcom/helpshift/account/domainmodel/UserSetupState;)V

    invoke-virtual {v1, v2}, Lcom/helpshift/common/domain/Domain;->runSerial(Lcom/helpshift/common/domain/F;)V

    .line 205
    :cond_1a
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSetupState;

    if-ne p1, v0, :cond_28

    .line 207
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v0, Lcom/helpshift/account/domainmodel/UserSetupDM$2;

    invoke-direct {v0, p0}, Lcom/helpshift/account/domainmodel/UserSetupDM$2;-><init>(Lcom/helpshift/account/domainmodel/UserSetupDM;)V

    invoke-virtual {p1, v0}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    :cond_28
    return-void
.end method


# virtual methods
.method public getState()Lcom/helpshift/account/domainmodel/UserSetupState;
    .registers 3

    .line 60
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->redactionManager:Lcom/helpshift/redaction/RedactionManager;

    invoke-virtual {v0}, Lcom/helpshift/redaction/RedactionManager;->getRedactionState()Lcom/helpshift/redaction/RedactionState;

    move-result-object v0

    .line 62
    sget-object v1, Lcom/helpshift/redaction/RedactionState;->PENDING:Lcom/helpshift/redaction/RedactionState;

    if-ne v0, v1, :cond_d

    .line 63
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->NON_STARTED:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 66
    :cond_d
    sget-object v1, Lcom/helpshift/redaction/RedactionState;->IN_PROGRESS:Lcom/helpshift/redaction/RedactionState;

    if-ne v0, v1, :cond_14

    .line 67
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 72
    :cond_14
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-virtual {v0}, Lcom/helpshift/migration/RemoteDataMigrator;->getProfileMigrationState()Lcom/helpshift/migration/MigrationState;

    move-result-object v0

    .line 74
    sget-object v1, Lcom/helpshift/migration/MigrationState;->NOT_STARTED:Lcom/helpshift/migration/MigrationState;

    if-ne v0, v1, :cond_21

    .line 75
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->NON_STARTED:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 78
    :cond_21
    sget-object v1, Lcom/helpshift/migration/MigrationState;->FAILED:Lcom/helpshift/migration/MigrationState;

    if-ne v0, v1, :cond_28

    .line 79
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->FAILED:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 82
    :cond_28
    sget-object v1, Lcom/helpshift/migration/MigrationState;->IN_PROGRESS:Lcom/helpshift/migration/MigrationState;

    if-ne v0, v1, :cond_2f

    .line 83
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 88
    :cond_2f
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserSyncDM;->getSyncState()Lcom/helpshift/account/domainmodel/UserSyncStatus;

    move-result-object v0

    .line 90
    sget-object v1, Lcom/helpshift/account/domainmodel/UserSyncStatus;->NOT_STARTED:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne v0, v1, :cond_3c

    .line 91
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->NON_STARTED:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 94
    :cond_3c
    sget-object v1, Lcom/helpshift/account/domainmodel/UserSyncStatus;->FAILED:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne v0, v1, :cond_43

    .line 95
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->FAILED:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 98
    :cond_43
    sget-object v1, Lcom/helpshift/account/domainmodel/UserSyncStatus;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSyncStatus;

    if-ne v0, v1, :cond_4a

    .line 99
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0

    .line 102
    :cond_4a
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupState;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSetupState;

    return-object v0
.end method

.method public init()V
    .registers 3

    .line 50
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->redactionManager:Lcom/helpshift/redaction/RedactionManager;

    invoke-virtual {v0}, Lcom/helpshift/redaction/RedactionManager;->setAppropriateInitialState()V

    .line 51
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-virtual {v0}, Lcom/helpshift/migration/RemoteDataMigrator;->setAppropriateInitialState()V

    .line 52
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;

    invoke-virtual {v0}, Lcom/helpshift/account/domainmodel/UserSyncDM;->setAppropriateInitialState()V

    .line 54
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getAutoRetryFailedEventDM()Lcom/helpshift/common/AutoRetryFailedEventDM;

    move-result-object v0

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->MIGRATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v0, v1, p0}, Lcom/helpshift/common/AutoRetryFailedEventDM;->register(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;Lcom/helpshift/common/AutoRetriableDM;)V

    .line 55
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v0}, Lcom/helpshift/common/domain/Domain;->getAutoRetryFailedEventDM()Lcom/helpshift/common/AutoRetryFailedEventDM;

    move-result-object v0

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->SYNC_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v0, v1, p0}, Lcom/helpshift/common/AutoRetryFailedEventDM;->register(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;Lcom/helpshift/common/AutoRetriableDM;)V

    return-void
.end method

.method public onMigrationStateChanged(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/migration/MigrationState;Lcom/helpshift/migration/MigrationState;)V
    .registers 4

    .line 133
    invoke-direct {p0, p3}, Lcom/helpshift/account/domainmodel/UserSetupDM;->onMigrationStateChange(Lcom/helpshift/migration/MigrationState;)V

    return-void
.end method

.method public redactionStateChanged(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/redaction/RedactionState;Lcom/helpshift/redaction/RedactionState;)V
    .registers 4

    .line 123
    invoke-direct {p0, p3}, Lcom/helpshift/account/domainmodel/UserSetupDM;->onRedactionStateChange(Lcom/helpshift/redaction/RedactionState;)V

    return-void
.end method

.method public registerUserSetupListener(Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;)V
    .registers 3

    if-nez p1, :cond_6

    const/4 p1, 0x0

    .line 233
    iput-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSetupListener:Ljava/lang/ref/WeakReference;

    goto :goto_d

    .line 236
    :cond_6
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSetupListener:Ljava/lang/ref/WeakReference;

    :goto_d
    return-void
.end method

.method public sendFailedApiCalls(Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;)V
    .registers 4

    .line 243
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->redactionManager:Lcom/helpshift/redaction/RedactionManager;

    invoke-virtual {v0}, Lcom/helpshift/redaction/RedactionManager;->getRedactionState()Lcom/helpshift/redaction/RedactionState;

    move-result-object v0

    .line 244
    sget-object v1, Lcom/helpshift/redaction/RedactionState;->COMPLETED:Lcom/helpshift/redaction/RedactionState;

    if-eq v0, v1, :cond_b

    return-void

    .line 248
    :cond_b
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupDM$3;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    invoke-virtual {p1}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ordinal()I

    move-result p1

    aget p1, v0, p1

    packed-switch p1, :pswitch_data_3c

    goto :goto_3b

    .line 258
    :pswitch_17
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-virtual {p1}, Lcom/helpshift/migration/RemoteDataMigrator;->getProfileMigrationState()Lcom/helpshift/migration/MigrationState;

    move-result-object p1

    sget-object v0, Lcom/helpshift/migration/MigrationState;->COMPLETED:Lcom/helpshift/migration/MigrationState;

    if-ne p1, v0, :cond_3b

    .line 259
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserSyncDM;->retry()V

    goto :goto_3b

    .line 250
    :pswitch_27
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-virtual {p1}, Lcom/helpshift/migration/RemoteDataMigrator;->retry()V

    .line 252
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->remoteDataMigrator:Lcom/helpshift/migration/RemoteDataMigrator;

    invoke-virtual {p1}, Lcom/helpshift/migration/RemoteDataMigrator;->getProfileMigrationState()Lcom/helpshift/migration/MigrationState;

    move-result-object p1

    sget-object v0, Lcom/helpshift/migration/MigrationState;->COMPLETED:Lcom/helpshift/migration/MigrationState;

    if-ne p1, v0, :cond_3b

    .line 253
    iget-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->userSyncDM:Lcom/helpshift/account/domainmodel/UserSyncDM;

    invoke-virtual {p1}, Lcom/helpshift/account/domainmodel/UserSyncDM;->syncUser()V

    :cond_3b
    :goto_3b
    return-void

    :pswitch_data_3c
    .packed-switch 0x1
        :pswitch_27
        :pswitch_17
    .end packed-switch
.end method

.method public startSetup()V
    .registers 3

    .line 107
    invoke-virtual {p0}, Lcom/helpshift/account/domainmodel/UserSetupDM;->getState()Lcom/helpshift/account/domainmodel/UserSetupState;

    move-result-object v0

    .line 108
    sget-object v1, Lcom/helpshift/account/domainmodel/UserSetupState;->IN_PROGRESS:Lcom/helpshift/account/domainmodel/UserSetupState;

    if-eq v0, v1, :cond_20

    sget-object v1, Lcom/helpshift/account/domainmodel/UserSetupState;->COMPLETED:Lcom/helpshift/account/domainmodel/UserSetupState;

    if-ne v0, v1, :cond_d

    goto :goto_20

    .line 113
    :cond_d
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->redactionManager:Lcom/helpshift/redaction/RedactionManager;

    invoke-virtual {v0}, Lcom/helpshift/redaction/RedactionManager;->getRedactionState()Lcom/helpshift/redaction/RedactionState;

    move-result-object v0

    .line 114
    invoke-direct {p0, v0}, Lcom/helpshift/account/domainmodel/UserSetupDM;->onRedactionStateChange(Lcom/helpshift/redaction/RedactionState;)V

    .line 116
    sget-object v1, Lcom/helpshift/redaction/RedactionState;->PENDING:Lcom/helpshift/redaction/RedactionState;

    if-ne v0, v1, :cond_1f

    .line 117
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM;->redactionManager:Lcom/helpshift/redaction/RedactionManager;

    invoke-virtual {v0}, Lcom/helpshift/redaction/RedactionManager;->executeRedaction()V

    :cond_1f
    return-void

    :cond_20
    :goto_20
    return-void
.end method

.method public userSyncStateChanged(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/account/domainmodel/UserSyncStatus;Lcom/helpshift/account/domainmodel/UserSyncStatus;)V
    .registers 4

    .line 128
    invoke-direct {p0, p3}, Lcom/helpshift/account/domainmodel/UserSetupDM;->onUserSyncStateChange(Lcom/helpshift/account/domainmodel/UserSyncStatus;)V

    return-void
.end method

###### Class com.helpshift.account.domainmodel.UserSetupDM.AnonymousClass1 (com.helpshift.account.domainmodel.UserSetupDM$1)
.class Lcom/helpshift/account/domainmodel/UserSetupDM$1;
.super Lcom/helpshift/common/domain/F;
.source "UserSetupDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

.field final synthetic val$newState:Lcom/helpshift/account/domainmodel/UserSetupState;

.field final synthetic val$setupListener:Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;


# direct methods
.method constructor <init>(Lcom/helpshift/account/domainmodel/UserSetupDM;Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;Lcom/helpshift/account/domainmodel/UserSetupState;)V
    .registers 4

    .line 197
    iput-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$1;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    iput-object p2, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$1;->val$setupListener:Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;

    iput-object p3, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$1;->val$newState:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 200
    iget-object v0, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$1;->val$setupListener:Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;

    iget-object v1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$1;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    iget-object v1, v1, Lcom/helpshift/account/domainmodel/UserSetupDM;->userDM:Lcom/helpshift/account/domainmodel/UserDM;

    iget-object v2, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$1;->val$newState:Lcom/helpshift/account/domainmodel/UserSetupState;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;->userSetupStateChanged(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/account/domainmodel/UserSetupState;)V

    return-void
.end method

###### Class com.helpshift.account.domainmodel.UserSetupDM.AnonymousClass2 (com.helpshift.account.domainmodel.UserSetupDM$2)
.class Lcom/helpshift/account/domainmodel/UserSetupDM$2;
.super Lcom/helpshift/common/domain/F;
.source "UserSetupDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/account/domainmodel/UserSetupDM;->updateUserSetupStateChange(Lcom/helpshift/account/domainmodel/UserSetupState;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;


# direct methods
.method constructor <init>(Lcom/helpshift/account/domainmodel/UserSetupDM;)V
    .registers 2

    .line 207
    iput-object p1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$2;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 5

    const/4 v0, 0x0

    .line 213
    :try_start_1
    iget-object v1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$2;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    iget-object v1, v1, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    invoke-virtual {v1}, Lcom/helpshift/common/domain/Domain;->getUserManagerDM()Lcom/helpshift/account/domainmodel/UserManagerDM;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/account/domainmodel/UserManagerDM;->sendPushTokenSync()V
    :try_end_c
    .catchall {:try_start_1 .. :try_end_c} :catchall_27

    .line 217
    iget-object v1, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$2;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    iget-object v1, v1, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 218
    invoke-virtual {v1}, Lcom/helpshift/common/domain/Domain;->getConversationInboxManagerDM()Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;->getActiveConversationInboxDM()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v1

    invoke-virtual {v1}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getConversationInboxPoller()Lcom/helpshift/conversation/ConversationInboxPoller;

    move-result-object v1

    .line 220
    iget-object v2, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$2;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    iget-object v2, v2, Lcom/helpshift/account/domainmodel/UserSetupDM;->userDM:Lcom/helpshift/account/domainmodel/UserDM;

    invoke-virtual {v2, v1}, Lcom/helpshift/account/domainmodel/UserDM;->addObserver(Ljava/util/Observer;)V

    .line 223
    invoke-virtual {v1, v0}, Lcom/helpshift/conversation/ConversationInboxPoller;->refreshPoller(Z)V

    return-void

    :catchall_27
    move-exception v1

    .line 217
    iget-object v2, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$2;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    iget-object v2, v2, Lcom/helpshift/account/domainmodel/UserSetupDM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 218
    invoke-virtual {v2}, Lcom/helpshift/common/domain/Domain;->getConversationInboxManagerDM()Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;

    move-result-object v2

    invoke-virtual {v2}, Lcom/helpshift/conversation/domainmodel/ConversationInboxManagerDM;->getActiveConversationInboxDM()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v2

    invoke-virtual {v2}, Lcom/helpshift/conversation/domainmodel/ConversationController;->getConversationInboxPoller()Lcom/helpshift/conversation/ConversationInboxPoller;

    move-result-object v2

    .line 220
    iget-object v3, p0, Lcom/helpshift/account/domainmodel/UserSetupDM$2;->this$0:Lcom/helpshift/account/domainmodel/UserSetupDM;

    iget-object v3, v3, Lcom/helpshift/account/domainmodel/UserSetupDM;->userDM:Lcom/helpshift/account/domainmodel/UserDM;

    invoke-virtual {v3, v2}, Lcom/helpshift/account/domainmodel/UserDM;->addObserver(Ljava/util/Observer;)V

    .line 223
    invoke-virtual {v2, v0}, Lcom/helpshift/conversation/ConversationInboxPoller;->refreshPoller(Z)V

    .line 224
    throw v1
.end method

###### Class com.helpshift.account.domainmodel.UserSetupDM.AnonymousClass3 (com.helpshift.account.domainmodel.UserSetupDM$3)
.class synthetic Lcom/helpshift/account/domainmodel/UserSetupDM$3;
.super Ljava/lang/Object;
.source "UserSetupDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/account/domainmodel/UserSetupDM;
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

    .line 248
    invoke-static {}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->values()[Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/account/domainmodel/UserSetupDM$3;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupDM$3;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->MIGRATION:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v1}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/account/domainmodel/UserSetupDM$3;->$SwitchMap$com$helpshift$common$AutoRetryFailedEventDM$EventType:[I

    sget-object v1, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->SYNC_USER:Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;

    invoke-virtual {v1}, Lcom/helpshift/common/AutoRetryFailedEventDM$EventType;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    return-void
.end method

###### Class com.helpshift.account.domainmodel.UserSetupDM.UserSetupListener (com.helpshift.account.domainmodel.UserSetupDM$UserSetupListener)
.class public interface abstract Lcom/helpshift/account/domainmodel/UserSetupDM$UserSetupListener;
.super Ljava/lang/Object;
.source "UserSetupDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/account/domainmodel/UserSetupDM;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "UserSetupListener"
.end annotation


# virtual methods
.method public abstract userSetupStateChanged(Lcom/helpshift/account/domainmodel/UserDM;Lcom/helpshift/account/domainmodel/UserSetupState;)V
.end method
