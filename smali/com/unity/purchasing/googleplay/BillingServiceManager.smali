###### Class com.unity.purchasing.googleplay.BillingServiceManager (com.unity.purchasing.googleplay.BillingServiceManager)
.class public Lcom/unity/purchasing/googleplay/BillingServiceManager;
.super Ljava/lang/Object;
.source "BillingServiceManager.java"

# interfaces
.implements Lcom/unity/purchasing/googleplay/IBillingServiceManager;


# instance fields
.field private final callbacks:Ljava/util/concurrent/ConcurrentLinkedQueue;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/concurrent/ConcurrentLinkedQueue<",
            "Lcom/unity/purchasing/googleplay/BillingServiceProcessor;",
            ">;"
        }
    .end annotation
.end field

.field private context:Landroid/content/Context;

.field private executor:Ljava/util/concurrent/ExecutorService;

.field private googlePlayBillingServiceIntent:Landroid/content/Intent;

.field private volatile mService:Lcom/android/vending/billing/IInAppBillingService;

.field private volatile mServiceConn:Landroid/content/ServiceConnection;


# direct methods
.method public constructor <init>(Landroid/content/Context;)V
    .registers 3

    .line 35
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 30
    invoke-static {}, Ljava/util/concurrent/Executors;->newSingleThreadExecutor()Ljava/util/concurrent/ExecutorService;

    move-result-object v0

    iput-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->executor:Ljava/util/concurrent/ExecutorService;

    .line 33
    new-instance v0, Ljava/util/concurrent/ConcurrentLinkedQueue;

    invoke-direct {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;-><init>()V

    iput-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->callbacks:Ljava/util/concurrent/ConcurrentLinkedQueue;

    .line 36
    iput-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->context:Landroid/content/Context;

    .line 37
    new-instance v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    invoke-direct {v0, p0, p1}, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;-><init>(Lcom/unity/purchasing/googleplay/BillingServiceManager;Landroid/content/Context;)V

    iput-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->mServiceConn:Landroid/content/ServiceConnection;

    return-void
.end method

.method static synthetic access$000(Lcom/unity/purchasing/googleplay/BillingServiceManager;Ljava/lang/String;)V
    .registers 2

    .line 26
    invoke-direct {p0, p1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->logDebug(Ljava/lang/String;)V

    return-void
.end method

.method static synthetic access$100(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Landroid/content/ServiceConnection;
    .registers 1

    .line 26
    iget-object p0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->mServiceConn:Landroid/content/ServiceConnection;

    return-object p0
.end method

.method static synthetic access$200(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Lcom/android/vending/billing/IInAppBillingService;
    .registers 1

    .line 26
    iget-object p0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->mService:Lcom/android/vending/billing/IInAppBillingService;

    return-object p0
.end method

.method static synthetic access$202(Lcom/unity/purchasing/googleplay/BillingServiceManager;Lcom/android/vending/billing/IInAppBillingService;)Lcom/android/vending/billing/IInAppBillingService;
    .registers 2

    .line 26
    iput-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->mService:Lcom/android/vending/billing/IInAppBillingService;

    return-object p1
.end method

.method static synthetic access$300(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Ljava/util/concurrent/ConcurrentLinkedQueue;
    .registers 1

    .line 26
    iget-object p0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->callbacks:Ljava/util/concurrent/ConcurrentLinkedQueue;

    return-object p0
.end method

.method static synthetic access$400(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Ljava/util/concurrent/ExecutorService;
    .registers 1

    .line 26
    iget-object p0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->executor:Ljava/util/concurrent/ExecutorService;

    return-object p0
.end method

.method static synthetic access$500(Lcom/unity/purchasing/googleplay/BillingServiceManager;)V
    .registers 1

    .line 26
    invoke-direct {p0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->tryPumpCallbacks()V

    return-void
.end method

.method private getGooglePlayServiceIntent()Landroid/content/Intent;
    .registers 5
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/unity/purchasing/googleplay/GooglePlayBillingUnAvailableException;
        }
    .end annotation

    .line 88
    new-instance v0, Landroid/content/Intent;

    const-string v1, "com.android.vending.billing.InAppBillingService.BIND"

    invoke-direct {v0, v1}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    const-string v1, "com.android.vending"

    .line 89
    invoke-virtual {v0, v1}, Landroid/content/Intent;->setPackage(Ljava/lang/String;)Landroid/content/Intent;

    .line 90
    iget-object v1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->context:Landroid/content/Context;

    invoke-virtual {v1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v1

    const/4 v2, 0x0

    invoke-virtual {v1, v0, v2}, Landroid/content/pm/PackageManager;->queryIntentServices(Landroid/content/Intent;I)Ljava/util/List;

    move-result-object v1

    if-eqz v1, :cond_21

    .line 93
    invoke-interface {v1}, Ljava/util/List;->size()I

    move-result v2

    const/4 v3, 0x1

    if-ne v2, v3, :cond_21

    return-object v0

    .line 97
    :cond_21
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Expected to find a single Google Play billing service but found "

    invoke-virtual {v0, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    if-nez v1, :cond_30

    const-string v1, "0"

    goto :goto_38

    :cond_30
    invoke-interface {v1}, Ljava/util/List;->size()I

    move-result v1

    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v1

    :goto_38
    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/Object;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    .line 98
    invoke-direct {p0, v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->logDebug(Ljava/lang/String;)V

    .line 99
    new-instance v1, Lcom/unity/purchasing/googleplay/GooglePlayBillingUnAvailableException;

    invoke-direct {v1, v0}, Lcom/unity/purchasing/googleplay/GooglePlayBillingUnAvailableException;-><init>(Ljava/lang/String;)V

    throw v1
.end method

.method private logDebug(Ljava/lang/String;)V
    .registers 3

    const-string v0, "UnityIAP"

    .line 143
    invoke-static {v0, p1}, Landroid/util/Log;->i(Ljava/lang/String;Ljava/lang/String;)I

    return-void
.end method

.method private tryPumpCallbacks()V
    .registers 3

    .line 127
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->executor:Ljava/util/concurrent/ExecutorService;

    new-instance v1, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;

    invoke-direct {v1, p0}, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;-><init>(Lcom/unity/purchasing/googleplay/BillingServiceManager;)V

    invoke-interface {v0, v1}, Ljava/util/concurrent/ExecutorService;->execute(Ljava/lang/Runnable;)V

    return-void
.end method


# virtual methods
.method public billingAvailable()Z
    .registers 2

    const/4 v0, 0x0

    return v0
.end method

.method bindToGooglePlayService()V
    .registers 5

    .line 104
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->context:Landroid/content/Context;

    iget-object v1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->googlePlayBillingServiceIntent:Landroid/content/Intent;

    iget-object v2, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->mServiceConn:Landroid/content/ServiceConnection;

    const/4 v3, 0x1

    invoke-virtual {v0, v1, v2, v3}, Landroid/content/Context;->bindService(Landroid/content/Intent;Landroid/content/ServiceConnection;I)Z

    return-void
.end method

.method public dispose()V
    .registers 3

    .line 118
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->context:Landroid/content/Context;

    iget-object v1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->mServiceConn:Landroid/content/ServiceConnection;

    invoke-virtual {v0, v1}, Landroid/content/Context;->unbindService(Landroid/content/ServiceConnection;)V

    return-void
.end method

.method public initialise()V
    .registers 2
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Lcom/unity/purchasing/googleplay/GooglePlayBillingUnAvailableException;
        }
    .end annotation

    .line 82
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->googlePlayBillingServiceIntent:Landroid/content/Intent;

    if-nez v0, :cond_a

    .line 83
    invoke-direct {p0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->getGooglePlayServiceIntent()Landroid/content/Intent;

    move-result-object v0

    iput-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->googlePlayBillingServiceIntent:Landroid/content/Intent;

    :cond_a
    return-void
.end method

.method public workWith(Lcom/unity/purchasing/googleplay/BillingServiceProcessor;)V
    .registers 3

    .line 113
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager;->callbacks:Ljava/util/concurrent/ConcurrentLinkedQueue;

    invoke-virtual {v0, p1}, Ljava/util/concurrent/ConcurrentLinkedQueue;->add(Ljava/lang/Object;)Z

    .line 114
    invoke-direct {p0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->tryPumpCallbacks()V

    return-void
.end method

###### Class com.unity.purchasing.googleplay.BillingServiceManager.AnonymousClass1 (com.unity.purchasing.googleplay.BillingServiceManager$1)
.class Lcom/unity/purchasing/googleplay/BillingServiceManager$1;
.super Ljava/lang/Object;
.source "BillingServiceManager.java"

# interfaces
.implements Landroid/content/ServiceConnection;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity/purchasing/googleplay/BillingServiceManager;-><init>(Landroid/content/Context;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

.field final synthetic val$context:Landroid/content/Context;


# direct methods
.method constructor <init>(Lcom/unity/purchasing/googleplay/BillingServiceManager;Landroid/content/Context;)V
    .registers 3

    .line 37
    iput-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    iput-object p2, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->val$context:Landroid/content/Context;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onServiceConnected(Landroid/content/ComponentName;Landroid/os/IBinder;)V
    .registers 4

    .line 68
    iget-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    const-string v0, "Billing service connected."

    invoke-static {p1, v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$000(Lcom/unity/purchasing/googleplay/BillingServiceManager;Ljava/lang/String;)V

    .line 69
    iget-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {p1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$400(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Ljava/util/concurrent/ExecutorService;

    move-result-object p1

    new-instance v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;

    invoke-direct {v0, p0, p2}, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;-><init>(Lcom/unity/purchasing/googleplay/BillingServiceManager$1;Landroid/os/IBinder;)V

    invoke-interface {p1, v0}, Ljava/util/concurrent/ExecutorService;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

.method public onServiceDisconnected(Landroid/content/ComponentName;)V
    .registers 3

    .line 40
    iget-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    const-string v0, "Billing service disconnected."

    invoke-static {p1, v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$000(Lcom/unity/purchasing/googleplay/BillingServiceManager;Ljava/lang/String;)V

    .line 41
    iget-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {p1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$400(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Ljava/util/concurrent/ExecutorService;

    move-result-object p1

    new-instance v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;

    invoke-direct {v0, p0}, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;-><init>(Lcom/unity/purchasing/googleplay/BillingServiceManager$1;)V

    invoke-interface {p1, v0}, Ljava/util/concurrent/ExecutorService;->execute(Ljava/lang/Runnable;)V

    return-void
.end method

###### Class com.unity.purchasing.googleplay.BillingServiceManager.AnonymousClass1.RunnableC00161 (com.unity.purchasing.googleplay.BillingServiceManager$1$1)
.class Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;
.super Ljava/lang/Object;
.source "BillingServiceManager.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->onServiceDisconnected(Landroid/content/ComponentName;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;


# direct methods
.method constructor <init>(Lcom/unity/purchasing/googleplay/BillingServiceManager$1;)V
    .registers 2

    .line 41
    iput-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 46
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->val$context:Landroid/content/Context;

    iget-object v1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v1, v1, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {v1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$100(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Landroid/content/ServiceConnection;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/content/Context;->unbindService(Landroid/content/ServiceConnection;)V

    .line 47
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    const/4 v1, 0x0

    invoke-static {v0, v1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$202(Lcom/unity/purchasing/googleplay/BillingServiceManager;Lcom/android/vending/billing/IInAppBillingService;)Lcom/android/vending/billing/IInAppBillingService;

    .line 51
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$300(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Ljava/util/concurrent/ConcurrentLinkedQueue;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;->size()I

    move-result v0

    if-nez v0, :cond_2f

    .line 52
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    const-string v1, "Releasing billing service."

    invoke-static {v0, v1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$000(Lcom/unity/purchasing/googleplay/BillingServiceManager;Ljava/lang/String;)V

    goto :goto_3f

    .line 59
    :cond_2f
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    const-string v1, "Rebinding billing service."

    invoke-static {v0, v1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$000(Lcom/unity/purchasing/googleplay/BillingServiceManager;Ljava/lang/String;)V

    .line 60
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$1;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-virtual {v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->bindToGooglePlayService()V

    :goto_3f
    return-void
.end method

###### Class com.unity.purchasing.googleplay.BillingServiceManager.AnonymousClass1.AnonymousClass2 (com.unity.purchasing.googleplay.BillingServiceManager$1$2)
.class Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;
.super Ljava/lang/Object;
.source "BillingServiceManager.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->onServiceConnected(Landroid/content/ComponentName;Landroid/os/IBinder;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

.field final synthetic val$service:Landroid/os/IBinder;


# direct methods
.method constructor <init>(Lcom/unity/purchasing/googleplay/BillingServiceManager$1;Landroid/os/IBinder;)V
    .registers 3

    .line 69
    iput-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iput-object p2, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;->val$service:Landroid/os/IBinder;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 73
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    iget-object v1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;->val$service:Landroid/os/IBinder;

    invoke-static {v1}, Lcom/android/vending/billing/IInAppBillingService$Stub;->asInterface(Landroid/os/IBinder;)Lcom/android/vending/billing/IInAppBillingService;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$202(Lcom/unity/purchasing/googleplay/BillingServiceManager;Lcom/android/vending/billing/IInAppBillingService;)Lcom/android/vending/billing/IInAppBillingService;

    .line 74
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1$2;->this$1:Lcom/unity/purchasing/googleplay/BillingServiceManager$1;

    iget-object v0, v0, Lcom/unity/purchasing/googleplay/BillingServiceManager$1;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$500(Lcom/unity/purchasing/googleplay/BillingServiceManager;)V

    return-void
.end method

###### Class com.unity.purchasing.googleplay.BillingServiceManager.AnonymousClass2 (com.unity.purchasing.googleplay.BillingServiceManager$2)
.class Lcom/unity/purchasing/googleplay/BillingServiceManager$2;
.super Ljava/lang/Object;
.source "BillingServiceManager.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/unity/purchasing/googleplay/BillingServiceManager;->tryPumpCallbacks()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;


# direct methods
.method constructor <init>(Lcom/unity/purchasing/googleplay/BillingServiceManager;)V
    .registers 2

    .line 127
    iput-object p1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 3

    .line 130
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$200(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Lcom/android/vending/billing/IInAppBillingService;

    move-result-object v0

    if-eqz v0, :cond_31

    .line 131
    :goto_8
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$300(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Ljava/util/concurrent/ConcurrentLinkedQueue;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;->size()I

    move-result v0

    if-lez v0, :cond_36

    .line 132
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    const-string v1, "invoking callback"

    invoke-static {v0, v1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$000(Lcom/unity/purchasing/googleplay/BillingServiceManager;Ljava/lang/String;)V

    .line 133
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$300(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Ljava/util/concurrent/ConcurrentLinkedQueue;

    move-result-object v0

    invoke-virtual {v0}, Ljava/util/concurrent/ConcurrentLinkedQueue;->remove()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/unity/purchasing/googleplay/BillingServiceProcessor;

    iget-object v1, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-static {v1}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->access$200(Lcom/unity/purchasing/googleplay/BillingServiceManager;)Lcom/android/vending/billing/IInAppBillingService;

    move-result-object v1

    invoke-interface {v0, v1}, Lcom/unity/purchasing/googleplay/BillingServiceProcessor;->workWith(Lcom/android/vending/billing/IInAppBillingService;)V

    goto :goto_8

    .line 136
    :cond_31
    iget-object v0, p0, Lcom/unity/purchasing/googleplay/BillingServiceManager$2;->this$0:Lcom/unity/purchasing/googleplay/BillingServiceManager;

    invoke-virtual {v0}, Lcom/unity/purchasing/googleplay/BillingServiceManager;->bindToGooglePlayService()V

    :cond_36
    return-void
.end method
