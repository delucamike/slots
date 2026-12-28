###### Class com.deltadna.android.sdk.notifications.PushMessage (com.deltadna.android.sdk.notifications.PushMessage)
.class public Lcom/deltadna/android/sdk/notifications/PushMessage;
.super Ljava/lang/Object;
.source "PushMessage.java"

# interfaces
.implements Ljava/io/Serializable;


# static fields
.field protected static final MESSAGE:Ljava/lang/String; = "alert"

.field private static final TAG:Ljava/lang/String;

.field protected static final TITLE:Ljava/lang/String; = "title"


# instance fields
.field public final data:Ljava/util/Map;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation
.end field

.field public final from:Ljava/lang/String;

.field public final icon:I
    .annotation build Landroid/support/annotation/DrawableRes;
    .end annotation
.end field

.field public final id:J

.field public final largeIcon:I
    .annotation build Landroid/support/annotation/DrawableRes;
    .end annotation
.end field

.field public final message:Ljava/lang/String;

.field public final title:Ljava/lang/String;


# direct methods
.method static constructor <clinit>()V
    .registers 2

    .line 41
    new-instance v0, Ljava/lang/StringBuilder;

    invoke-direct {v0}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "deltaDNA "

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-class v1, Lcom/deltadna/android/sdk/notifications/PushMessage;

    .line 43
    invoke-virtual {v1}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v1

    invoke-virtual {v0, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v0}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    sput-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    return-void
.end method

.method constructor <init>(Landroid/content/Context;Ljava/lang/String;Ljava/util/Map;)V
    .registers 6
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/content/Context;",
            "Ljava/lang/String;",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;)V"
        }
    .end annotation

    .line 84
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 85
    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->from:Ljava/lang/String;

    .line 86
    new-instance p2, Ljava/util/HashMap;

    invoke-direct {p2, p3}, Ljava/util/HashMap;-><init>(Ljava/util/Map;)V

    iput-object p2, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->data:Ljava/util/Map;

    .line 88
    invoke-virtual {p0, p3}, Lcom/deltadna/android/sdk/notifications/PushMessage;->getId(Ljava/util/Map;)J

    move-result-wide v0

    iput-wide v0, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->id:J

    .line 89
    invoke-virtual {p0, p1}, Lcom/deltadna/android/sdk/notifications/PushMessage;->getIcon(Landroid/content/Context;)I

    move-result p2

    iput p2, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->icon:I

    .line 90
    invoke-virtual {p0, p1}, Lcom/deltadna/android/sdk/notifications/PushMessage;->getLargeIcon(Landroid/content/Context;)I

    move-result p2

    iput p2, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->largeIcon:I

    .line 91
    invoke-virtual {p0, p1, p3}, Lcom/deltadna/android/sdk/notifications/PushMessage;->getTitle(Landroid/content/Context;Ljava/util/Map;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->title:Ljava/lang/String;

    .line 92
    invoke-virtual {p0, p3}, Lcom/deltadna/android/sdk/notifications/PushMessage;->getMessage(Ljava/util/Map;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->message:Ljava/lang/String;

    return-void
.end method


# virtual methods
.method protected getIcon(Landroid/content/Context;)I
    .registers 7
    .annotation build Landroid/support/annotation/DrawableRes;
    .end annotation

    .line 126
    invoke-static {p1}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v0

    const-string v1, "ddna_notification_icon"

    .line 127
    invoke-virtual {v0, v1}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_63

    :try_start_c
    const-string v1, "ddna_notification_icon"

    .line 129
    invoke-virtual {v0, v1}, Landroid/os/Bundle;->get(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    .line 131
    instance-of v2, v1, Ljava/lang/String;

    const/4 v3, 0x0

    if-eqz v2, :cond_2c

    .line 132
    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v1

    const-string v2, "ddna_notification_icon"

    .line 133
    invoke-virtual {v0, v2}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    const-string v2, "drawable"

    .line 135
    invoke-virtual {p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v3

    .line 132
    invoke-virtual {v1, v0, v2, v3}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result v3

    goto :goto_50

    .line 136
    :cond_2c
    instance-of v0, v1, Ljava/lang/Integer;

    if-eqz v0, :cond_37

    .line 137
    check-cast v1, Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v3

    goto :goto_50

    :cond_37
    const-string v0, "deltaDNA"

    const-string v2, "Unexpected type %s for ddna_notification_icon"

    const/4 v4, 0x1

    .line 139
    new-array v4, v4, [Ljava/lang/Object;

    if-nez v1, :cond_43

    const-string v1, "null"

    goto :goto_47

    .line 141
    :cond_43
    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v1

    :goto_47
    aput-object v1, v4, v3

    .line 139
    invoke-static {v2, v4}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    :goto_50
    if-nez v3, :cond_5a

    .line 146
    sget-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v1, "Failed to find drawable resource for ddna_notification_icon"

    invoke-static {v0, v1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_59
    .catch Landroid/content/res/Resources$NotFoundException; {:try_start_c .. :try_end_59} :catch_5b

    goto :goto_63

    :cond_5a
    return v3

    :catch_5b
    move-exception v0

    .line 152
    sget-object v1, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v2, "Failed to find drawable resource for ddna_notification_icon"

    invoke-static {v1, v2, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 159
    :cond_63
    :goto_63
    :try_start_63
    invoke-virtual {p1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    .line 161
    invoke-virtual {p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p1

    const/16 v1, 0x80

    .line 160
    invoke-virtual {v0, p1, v1}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object p1

    iget p1, p1, Landroid/content/pm/ApplicationInfo;->icon:I

    if-nez p1, :cond_7d

    .line 165
    sget-object p1, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v0, "Failed to find application\'s icon"

    invoke-static {p1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_7c
    .catch Landroid/content/pm/PackageManager$NameNotFoundException; {:try_start_63 .. :try_end_7c} :catch_7e

    goto :goto_86

    :cond_7d
    return p1

    :catch_7e
    move-exception p1

    .line 170
    sget-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v1, "Failed to find application\'s icon"

    invoke-static {v0, v1, p1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 173
    :goto_86
    sget p1, Lcom/deltadna/android/sdk/notifications/R$drawable;->ddna_ic_stat_logo:I

    return p1
.end method

.method protected getId(Ljava/util/Map;)J
    .registers 4
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;)J"
        }
    .end annotation

    const-string v0, "_ddCampaign"

    .line 104
    invoke-interface {p1, v0}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_1d

    const-string v0, "_ddCampaign"

    .line 105
    invoke-interface {p1, v0}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Ljava/lang/String;

    .line 107
    :try_start_10
    invoke-static {p1}, Ljava/lang/Long;->parseLong(Ljava/lang/String;)J

    move-result-wide v0
    :try_end_14
    .catch Ljava/lang/NumberFormatException; {:try_start_10 .. :try_end_14} :catch_15

    return-wide v0

    :catch_15
    move-exception p1

    .line 109
    sget-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v1, "Failed parsing _ddCampaign to a long"

    invoke-static {v0, v1, p1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    :cond_1d
    const-wide/16 v0, -0x1

    return-wide v0
.end method

.method protected getLargeIcon(Landroid/content/Context;)I
    .registers 7

    .line 186
    invoke-static {p1}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object v0

    const-string v1, "ddna_notification_large_icon"

    .line 187
    invoke-virtual {v0, v1}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_63

    :try_start_c
    const-string v1, "ddna_notification_large_icon"

    .line 189
    invoke-virtual {v0, v1}, Landroid/os/Bundle;->get(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    .line 191
    instance-of v2, v1, Ljava/lang/String;

    const/4 v3, 0x0

    if-eqz v2, :cond_2c

    .line 192
    invoke-virtual {p1}, Landroid/content/Context;->getResources()Landroid/content/res/Resources;

    move-result-object v1

    const-string v2, "ddna_notification_large_icon"

    .line 193
    invoke-virtual {v0, v2}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    const-string v2, "drawable"

    .line 195
    invoke-virtual {p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v3

    .line 192
    invoke-virtual {v1, v0, v2, v3}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result v3

    goto :goto_50

    .line 196
    :cond_2c
    instance-of v0, v1, Ljava/lang/Integer;

    if-eqz v0, :cond_37

    .line 197
    check-cast v1, Ljava/lang/Integer;

    invoke-virtual {v1}, Ljava/lang/Integer;->intValue()I

    move-result v3

    goto :goto_50

    :cond_37
    const-string v0, "deltaDNA"

    const-string v2, "Unexpected type %s for ddna_notification_large_icon"

    const/4 v4, 0x1

    .line 199
    new-array v4, v4, [Ljava/lang/Object;

    if-nez v1, :cond_43

    const-string v1, "null"

    goto :goto_47

    .line 201
    :cond_43
    invoke-virtual {v1}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v1

    :goto_47
    aput-object v1, v4, v3

    .line 199
    invoke-static {v2, v4}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I

    :goto_50
    if-nez v3, :cond_5a

    .line 206
    sget-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v1, "Failed to find drawable resource for ddna_notification_large_icon"

    invoke-static {v0, v1}, Landroid/util/Log;->d(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_59
    .catch Landroid/content/res/Resources$NotFoundException; {:try_start_c .. :try_end_59} :catch_5b

    goto :goto_63

    :cond_5a
    return v3

    :catch_5b
    move-exception v0

    .line 212
    sget-object v1, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v2, "Failed to find drawable resource for ddna_notification_large_icon"

    invoke-static {v1, v2, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 219
    :cond_63
    :goto_63
    :try_start_63
    invoke-virtual {p1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object v0

    .line 221
    invoke-virtual {p1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object p1

    const/16 v1, 0x80

    .line 220
    invoke-virtual {v0, p1, v1}, Landroid/content/pm/PackageManager;->getApplicationInfo(Ljava/lang/String;I)Landroid/content/pm/ApplicationInfo;

    move-result-object p1

    iget p1, p1, Landroid/content/pm/ApplicationInfo;->icon:I

    if-nez p1, :cond_7d

    .line 225
    sget-object p1, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v0, "Failed to find application\'s icon"

    invoke-static {p1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I
    :try_end_7c
    .catch Landroid/content/pm/PackageManager$NameNotFoundException; {:try_start_63 .. :try_end_7c} :catch_7e

    goto :goto_86

    :cond_7d
    return p1

    :catch_7e
    move-exception p1

    .line 230
    sget-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v1, "Failed to find application\'s icon"

    invoke-static {v0, v1, p1}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    .line 232
    :goto_86
    sget p1, Lcom/deltadna/android/sdk/notifications/R$drawable;->ddna_ic_stat_logo:I

    return p1
.end method

.method protected getMessage(Ljava/util/Map;)Ljava/lang/String;
    .registers 3
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;)",
            "Ljava/lang/String;"
        }
    .end annotation

    const-string v0, "alert"

    .line 285
    invoke-interface {p1, v0}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_12

    .line 286
    sget-object p1, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v0, "Failed to find notification message in playload"

    invoke-static {p1, v0}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    const-string p1, ""

    return-object p1

    :cond_12
    const-string v0, "alert"

    .line 289
    invoke-interface {p1, v0}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Ljava/lang/String;

    return-object p1
.end method

.method protected getTitle(Landroid/content/Context;Ljava/util/Map;)Ljava/lang/String;
    .registers 8
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Landroid/content/Context;",
            "Ljava/util/Map<",
            "Ljava/lang/String;",
            "Ljava/lang/String;",
            ">;)",
            "Ljava/lang/String;"
        }
    .end annotation

    const-string v0, "title"

    .line 246
    invoke-interface {p2, v0}, Ljava/util/Map;->containsKey(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_11

    const-string p1, "title"

    .line 247
    invoke-interface {p2, p1}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Ljava/lang/String;

    return-object p1

    .line 250
    :cond_11
    invoke-static {p1}, Lcom/deltadna/android/sdk/notifications/MetaData;->get(Landroid/content/Context;)Landroid/os/Bundle;

    move-result-object p2

    const-string v0, "ddna_notification_title"

    .line 251
    invoke-virtual {p2, v0}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_5a

    const-string v0, "ddna_notification_title"

    .line 252
    invoke-virtual {p2, v0}, Landroid/os/Bundle;->get(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p2

    .line 253
    instance-of v0, p2, Ljava/lang/String;

    if-eqz v0, :cond_2a

    .line 254
    check-cast p2, Ljava/lang/String;

    return-object p2

    .line 255
    :cond_2a
    instance-of v0, p2, Ljava/lang/Integer;

    if-eqz v0, :cond_42

    .line 257
    :try_start_2e
    check-cast p2, Ljava/lang/Integer;

    invoke-virtual {p2}, Ljava/lang/Integer;->intValue()I

    move-result p2

    invoke-virtual {p1, p2}, Landroid/content/Context;->getString(I)Ljava/lang/String;

    move-result-object p2
    :try_end_38
    .catch Landroid/content/res/Resources$NotFoundException; {:try_start_2e .. :try_end_38} :catch_39

    return-object p2

    :catch_39
    move-exception p2

    .line 259
    sget-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    const-string v1, "Failed to find string resource for ddna_notification_title"

    invoke-static {v0, v1, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;Ljava/lang/Throwable;)I

    goto :goto_5a

    .line 264
    :cond_42
    sget-object v0, Lcom/deltadna/android/sdk/notifications/PushMessage;->TAG:Ljava/lang/String;

    sget-object v1, Ljava/util/Locale;->US:Ljava/util/Locale;

    const-string v2, "Found %s for %s, only string literals or string resources allowed"

    const/4 v3, 0x2

    new-array v3, v3, [Ljava/lang/Object;

    const/4 v4, 0x0

    aput-object p2, v3, v4

    const/4 p2, 0x1

    const-string v4, "ddna_notification_title"

    aput-object v4, v3, p2

    invoke-static {v1, v2, v3}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p2

    invoke-static {v0, p2}, Landroid/util/Log;->w(Ljava/lang/String;Ljava/lang/String;)I

    .line 272
    :cond_5a
    :goto_5a
    invoke-virtual {p1}, Landroid/content/Context;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object p2

    .line 273
    invoke-virtual {p1}, Landroid/content/Context;->getApplicationInfo()Landroid/content/pm/ApplicationInfo;

    move-result-object p1

    .line 272
    invoke-virtual {p2, p1}, Landroid/content/pm/PackageManager;->getApplicationLabel(Landroid/content/pm/ApplicationInfo;)Ljava/lang/CharSequence;

    move-result-object p1

    invoke-static {p1}, Ljava/lang/String;->valueOf(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    return-object p1
.end method

.method public toString()Ljava/lang/String;
    .registers 6

    .line 295
    sget-object v0, Ljava/util/Locale;->US:Ljava/util/Locale;

    const-string v1, "%s{from: %s, data: %s, id: %d, icon: %s, title: %s, message: %s}"

    const/4 v2, 0x7

    new-array v2, v2, [Ljava/lang/Object;

    .line 298
    invoke-virtual {p0}, Ljava/lang/Object;->getClass()Ljava/lang/Class;

    move-result-object v3

    invoke-virtual {v3}, Ljava/lang/Class;->getSimpleName()Ljava/lang/String;

    move-result-object v3

    const/4 v4, 0x0

    aput-object v3, v2, v4

    iget-object v3, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->from:Ljava/lang/String;

    const/4 v4, 0x1

    aput-object v3, v2, v4

    iget-object v3, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->data:Ljava/util/Map;

    const/4 v4, 0x2

    aput-object v3, v2, v4

    iget-wide v3, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->id:J

    .line 301
    invoke-static {v3, v4}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v3

    const/4 v4, 0x3

    aput-object v3, v2, v4

    iget v3, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->icon:I

    .line 302
    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    const/4 v4, 0x4

    aput-object v3, v2, v4

    iget-object v3, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->title:Ljava/lang/String;

    const/4 v4, 0x5

    aput-object v3, v2, v4

    iget-object v3, p0, Lcom/deltadna/android/sdk/notifications/PushMessage;->message:Ljava/lang/String;

    const/4 v4, 0x6

    aput-object v3, v2, v4

    .line 295
    invoke-static {v0, v1, v2}, Ljava/lang/String;->format(Ljava/util/Locale;Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method
