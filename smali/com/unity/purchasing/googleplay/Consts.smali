###### Class com.unity.purchasing.googleplay.Consts (com.unity.purchasing.googleplay.Consts)
.class public Lcom/unity/purchasing/googleplay/Consts;
.super Ljava/lang/Object;
.source "Consts.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/unity/purchasing/googleplay/Consts$PurchaseState;,
        Lcom/unity/purchasing/googleplay/Consts$ResponseCode;
    }
.end annotation


# static fields
.field public static final ACTION_CONFIRM_NOTIFICATION:Ljava/lang/String; = "com.example.subscriptions.CONFIRM_NOTIFICATION"

.field public static final ACTION_GET_PURCHASE_INFORMATION:Ljava/lang/String; = "com.example.subscriptions.GET_PURCHASE_INFORMATION"

.field public static final ACTION_NOTIFY:Ljava/lang/String; = "com.android.vending.billing.IN_APP_NOTIFY"

.field public static final ACTION_PURCHASE_STATE_CHANGED:Ljava/lang/String; = "com.android.vending.billing.PURCHASE_STATE_CHANGED"

.field public static final ACTION_RESPONSE_CODE:Ljava/lang/String; = "com.android.vending.billing.RESPONSE_CODE"

.field public static final ACTION_RESTORE_TRANSACTIONS:Ljava/lang/String; = "com.example.subscriptions.RESTORE_TRANSACTIONS"

.field public static final BILLING_REQUEST_API_VERSION:Ljava/lang/String; = "API_VERSION"

.field public static final BILLING_REQUEST_DEVELOPER_PAYLOAD:Ljava/lang/String; = "DEVELOPER_PAYLOAD"

.field public static final BILLING_REQUEST_ITEM_ID:Ljava/lang/String; = "ITEM_ID"

.field public static final BILLING_REQUEST_ITEM_TYPE:Ljava/lang/String; = "ITEM_TYPE"

.field public static final BILLING_REQUEST_METHOD:Ljava/lang/String; = "BILLING_REQUEST"

.field public static final BILLING_REQUEST_NONCE:Ljava/lang/String; = "NONCE"

.field public static final BILLING_REQUEST_NOTIFY_IDS:Ljava/lang/String; = "NOTIFY_IDS"

.field public static final BILLING_REQUEST_PACKAGE_NAME:Ljava/lang/String; = "PACKAGE_NAME"

.field public static BILLING_RESPONSE_INVALID_REQUEST_ID:J = -0x1L

.field public static final BILLING_RESPONSE_PURCHASE_INTENT:Ljava/lang/String; = "PURCHASE_INTENT"

.field public static final BILLING_RESPONSE_REQUEST_ID:Ljava/lang/String; = "REQUEST_ID"

.field public static final BILLING_RESPONSE_RESPONSE_CODE:Ljava/lang/String; = "RESPONSE_CODE"

.field public static final DEBUG:Z = false

.field public static final INAPP_REQUEST_ID:Ljava/lang/String; = "request_id"

.field public static final INAPP_RESPONSE_CODE:Ljava/lang/String; = "response_code"

.field public static final INAPP_SIGNATURE:Ljava/lang/String; = "inapp_signature"

.field public static final INAPP_SIGNED_DATA:Ljava/lang/String; = "inapp_signed_data"

.field public static final ITEM_TYPE_INAPP:Ljava/lang/String; = "inapp"

.field public static final ITEM_TYPE_SUBSCRIPTION:Ljava/lang/String; = "subs"

.field public static final MARKET_BILLING_SERVICE_ACTION:Ljava/lang/String; = "com.android.vending.billing.MarketBillingService.BIND"

.field public static final NOTIFICATION_ID:Ljava/lang/String; = "notification_id"


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 23
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

###### Class com.unity.purchasing.googleplay.Consts.PurchaseState (com.unity.purchasing.googleplay.Consts$PurchaseState)
.class public final enum Lcom/unity/purchasing/googleplay/Consts$PurchaseState;
.super Ljava/lang/Enum;
.source "Consts.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity/purchasing/googleplay/Consts;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "PurchaseState"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/unity/purchasing/googleplay/Consts$PurchaseState;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

.field public static final enum CANCELED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

.field public static final enum PURCHASED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

.field public static final enum REFUNDED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;


# direct methods
.method static constructor <clinit>()V
    .registers 5

    .line 47
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    const-string v1, "PURCHASED"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->PURCHASED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    .line 48
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    const-string v1, "CANCELED"

    const/4 v3, 0x1

    invoke-direct {v0, v1, v3}, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->CANCELED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    .line 49
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    const-string v1, "REFUNDED"

    const/4 v4, 0x2

    invoke-direct {v0, v1, v4}, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->REFUNDED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    const/4 v0, 0x3

    .line 45
    new-array v0, v0, [Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->PURCHASED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    aput-object v1, v0, v2

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->CANCELED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    aput-object v1, v0, v3

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->REFUNDED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    aput-object v1, v0, v4

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->$VALUES:[Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 45
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(I)Lcom/unity/purchasing/googleplay/Consts$PurchaseState;
    .registers 3

    .line 53
    invoke-static {}, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->values()[Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    move-result-object v0

    if-ltz p0, :cond_d

    .line 54
    array-length v1, v0

    if-lt p0, v1, :cond_a

    goto :goto_d

    .line 57
    :cond_a
    aget-object p0, v0, p0

    return-object p0

    .line 55
    :cond_d
    :goto_d
    sget-object p0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->CANCELED:Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    return-object p0
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/unity/purchasing/googleplay/Consts$PurchaseState;
    .registers 2

    .line 45
    const-class v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    return-object p0
.end method

.method public static values()[Lcom/unity/purchasing/googleplay/Consts$PurchaseState;
    .registers 1

    .line 45
    sget-object v0, Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->$VALUES:[Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    invoke-virtual {v0}, [Lcom/unity/purchasing/googleplay/Consts$PurchaseState;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/unity/purchasing/googleplay/Consts$PurchaseState;

    return-object v0
.end method

###### Class com.unity.purchasing.googleplay.Consts.ResponseCode (com.unity.purchasing.googleplay.Consts$ResponseCode)
.class public final enum Lcom/unity/purchasing/googleplay/Consts$ResponseCode;
.super Ljava/lang/Enum;
.source "Consts.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/unity/purchasing/googleplay/Consts;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x4019
    name = "ResponseCode"
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Enum<",
        "Lcom/unity/purchasing/googleplay/Consts$ResponseCode;",
        ">;"
    }
.end annotation


# static fields
.field private static final synthetic $VALUES:[Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

.field public static final enum RESULT_BILLING_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

.field public static final enum RESULT_DEVELOPER_ERROR:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

.field public static final enum RESULT_ERROR:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

.field public static final enum RESULT_ITEM_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

.field public static final enum RESULT_OK:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

.field public static final enum RESULT_SERVICE_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

.field public static final enum RESULT_USER_CANCELED:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;


# direct methods
.method static constructor <clinit>()V
    .registers 9

    .line 26
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const-string v1, "RESULT_OK"

    const/4 v2, 0x0

    invoke-direct {v0, v1, v2}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_OK:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    .line 27
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const-string v1, "RESULT_USER_CANCELED"

    const/4 v3, 0x1

    invoke-direct {v0, v1, v3}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_USER_CANCELED:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    .line 28
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const-string v1, "RESULT_SERVICE_UNAVAILABLE"

    const/4 v4, 0x2

    invoke-direct {v0, v1, v4}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_SERVICE_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    .line 29
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const-string v1, "RESULT_BILLING_UNAVAILABLE"

    const/4 v5, 0x3

    invoke-direct {v0, v1, v5}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_BILLING_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    .line 30
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const-string v1, "RESULT_ITEM_UNAVAILABLE"

    const/4 v6, 0x4

    invoke-direct {v0, v1, v6}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_ITEM_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    .line 31
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const-string v1, "RESULT_DEVELOPER_ERROR"

    const/4 v7, 0x5

    invoke-direct {v0, v1, v7}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_DEVELOPER_ERROR:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    .line 32
    new-instance v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const-string v1, "RESULT_ERROR"

    const/4 v8, 0x6

    invoke-direct {v0, v1, v8}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;-><init>(Ljava/lang/String;I)V

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_ERROR:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    const/4 v0, 0x7

    .line 25
    new-array v0, v0, [Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_OK:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    aput-object v1, v0, v2

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_USER_CANCELED:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    aput-object v1, v0, v3

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_SERVICE_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    aput-object v1, v0, v4

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_BILLING_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    aput-object v1, v0, v5

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_ITEM_UNAVAILABLE:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    aput-object v1, v0, v6

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_DEVELOPER_ERROR:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    aput-object v1, v0, v7

    sget-object v1, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_ERROR:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    aput-object v1, v0, v8

    sput-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->$VALUES:[Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    return-void
.end method

.method private constructor <init>(Ljava/lang/String;I)V
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "()V"
        }
    .end annotation

    .line 25
    invoke-direct {p0, p1, p2}, Ljava/lang/Enum;-><init>(Ljava/lang/String;I)V

    return-void
.end method

.method public static valueOf(I)Lcom/unity/purchasing/googleplay/Consts$ResponseCode;
    .registers 3

    .line 36
    invoke-static {}, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->values()[Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    move-result-object v0

    if-ltz p0, :cond_d

    .line 37
    array-length v1, v0

    if-lt p0, v1, :cond_a

    goto :goto_d

    .line 40
    :cond_a
    aget-object p0, v0, p0

    return-object p0

    .line 38
    :cond_d
    :goto_d
    sget-object p0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->RESULT_ERROR:Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    return-object p0
.end method

.method public static valueOf(Ljava/lang/String;)Lcom/unity/purchasing/googleplay/Consts$ResponseCode;
    .registers 2

    .line 25
    const-class v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    invoke-static {v0, p0}, Ljava/lang/Enum;->valueOf(Ljava/lang/Class;Ljava/lang/String;)Ljava/lang/Enum;

    move-result-object p0

    check-cast p0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    return-object p0
.end method

.method public static values()[Lcom/unity/purchasing/googleplay/Consts$ResponseCode;
    .registers 1

    .line 25
    sget-object v0, Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->$VALUES:[Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    invoke-virtual {v0}, [Lcom/unity/purchasing/googleplay/Consts$ResponseCode;->clone()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, [Lcom/unity/purchasing/googleplay/Consts$ResponseCode;

    return-object v0
.end method
