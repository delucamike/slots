###### Class com.bhvr.urlschememanagementlibrary.UrlSchemeManagement (com.bhvr.urlschememanagementlibrary.UrlSchemeManagement)
.class public Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;
.super Lcom/unity3d/player/UnityPlayerActivity;
.source "UrlSchemeManagement.java"


# static fields
.field private static resumeIntent:Landroid/content/Intent;


# instance fields
.field private lastForwardedIntent:Landroid/content/Intent;


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>()V
    .registers 2

    .line 14
    invoke-direct {p0}, Lcom/unity3d/player/UnityPlayerActivity;-><init>()V

    const/4 v0, 0x0

    .line 17
    iput-object v0, p0, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->lastForwardedIntent:Landroid/content/Intent;

    return-void
.end method

.method public static GetLaunchingUrl()Ljava/lang/String;
    .registers 1

    .line 60
    sget-object v0, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->resumeIntent:Landroid/content/Intent;

    if-nez v0, :cond_f

    .line 62
    sget-object v0, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    invoke-virtual {v0}, Landroid/app/Activity;->getIntent()Landroid/content/Intent;

    move-result-object v0

    invoke-virtual {v0}, Landroid/content/Intent;->getData()Landroid/net/Uri;

    move-result-object v0

    goto :goto_15

    .line 66
    :cond_f
    sget-object v0, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->resumeIntent:Landroid/content/Intent;

    invoke-virtual {v0}, Landroid/content/Intent;->getData()Landroid/net/Uri;

    move-result-object v0

    :goto_15
    if-nez v0, :cond_1a

    const-string v0, ""

    return-object v0

    .line 75
    :cond_1a
    invoke-virtual {v0}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v0

    return-object v0
.end method


# virtual methods
.method protected onNewIntent(Landroid/content/Intent;)V
    .registers 2

    .line 22
    invoke-super {p0, p1}, Lcom/unity3d/player/UnityPlayerActivity;->onNewIntent(Landroid/content/Intent;)V

    .line 23
    invoke-virtual {p0, p1}, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->setIntent(Landroid/content/Intent;)V

    .line 24
    sput-object p1, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->resumeIntent:Landroid/content/Intent;

    return-void
.end method

.method protected onResume()V
    .registers 5

    .line 31
    invoke-super {p0}, Lcom/unity3d/player/UnityPlayerActivity;->onResume()V

    .line 33
    invoke-virtual {p0}, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->getIntent()Landroid/content/Intent;

    move-result-object v0

    if-eqz v0, :cond_5a

    .line 35
    sget-object v1, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    if-eqz v1, :cond_5a

    iget-object v1, p0, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->lastForwardedIntent:Landroid/content/Intent;

    if-eq v1, v0, :cond_5a

    .line 37
    sget-object v1, Lcom/unity3d/player/UnityPlayer;->currentActivity:Landroid/app/Activity;

    invoke-virtual {v1}, Landroid/app/Activity;->getApplicationContext()Landroid/content/Context;

    move-result-object v1

    if-eqz v1, :cond_5a

    .line 40
    new-instance v2, Ljava/lang/StringBuilder;

    invoke-direct {v2}, Ljava/lang/StringBuilder;-><init>()V

    invoke-virtual {v1}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v3, ".v2.playerprefs"

    invoke-virtual {v2, v3}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v2

    const/4 v3, 0x0

    invoke-virtual {v1, v2, v3}, Landroid/content/Context;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v1

    if-eqz v1, :cond_5a

    .line 43
    invoke-virtual {v0}, Landroid/content/Intent;->getData()Landroid/net/Uri;

    move-result-object v2

    if-eqz v2, :cond_5a

    .line 45
    invoke-virtual {v0}, Landroid/content/Intent;->getData()Landroid/net/Uri;

    move-result-object v2

    invoke-virtual {v2}, Landroid/net/Uri;->toString()Ljava/lang/String;

    move-result-object v2

    if-eqz v2, :cond_5a

    .line 46
    invoke-virtual {v2}, Ljava/lang/String;->isEmpty()Z

    move-result v3

    if-nez v3, :cond_5a

    .line 48
    invoke-interface {v1}, Landroid/content/SharedPreferences;->edit()Landroid/content/SharedPreferences$Editor;

    move-result-object v1

    const-string v3, "url"

    invoke-interface {v1, v3, v2}, Landroid/content/SharedPreferences$Editor;->putString(Ljava/lang/String;Ljava/lang/String;)Landroid/content/SharedPreferences$Editor;

    move-result-object v1

    invoke-interface {v1}, Landroid/content/SharedPreferences$Editor;->commit()Z

    .line 49
    iput-object v0, p0, Lcom/bhvr/urlschememanagementlibrary/UrlSchemeManagement;->lastForwardedIntent:Landroid/content/Intent;

    :cond_5a
    return-void
.end method
