###### Class com.facebook.unity.FBUnityJoinGameGroupActivity (com.facebook.unity.FBUnityJoinGameGroupActivity)
.class public Lcom/facebook/unity/FBUnityJoinGameGroupActivity;
.super Lcom/facebook/unity/BaseActivity;
.source "FBUnityJoinGameGroupActivity.java"


# static fields
.field public static JOIN_GAME_GROUP_PARAMS:Ljava/lang/String; = "join_game_group_params"


# direct methods
.method static constructor <clinit>()V
    .registers 0

    return-void
.end method

.method public constructor <init>()V
    .registers 1

    .line 29
    invoke-direct {p0}, Lcom/facebook/unity/BaseActivity;-><init>()V

    return-void
.end method


# virtual methods
.method protected onCreate(Landroid/os/Bundle;)V
    .registers 6

    .line 34
    invoke-super {p0, p1}, Lcom/facebook/unity/BaseActivity;->onCreate(Landroid/os/Bundle;)V

    .line 36
    invoke-virtual {p0}, Lcom/facebook/unity/FBUnityJoinGameGroupActivity;->getIntent()Landroid/content/Intent;

    move-result-object p1

    sget-object v0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity;->JOIN_GAME_GROUP_PARAMS:Ljava/lang/String;

    invoke-virtual {p1, v0}, Landroid/content/Intent;->getBundleExtra(Ljava/lang/String;)Landroid/os/Bundle;

    move-result-object p1

    .line 37
    new-instance v0, Lcom/facebook/unity/UnityMessage;

    const-string v1, "OnJoinGroupComplete"

    invoke-direct {v0, v1}, Lcom/facebook/unity/UnityMessage;-><init>(Ljava/lang/String;)V

    const-string v1, "callback_id"

    .line 38
    invoke-virtual {p1, v1}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v1

    if-eqz v1, :cond_27

    const-string v1, "callback_id"

    const-string v2, "callback_id"

    .line 39
    invoke-virtual {p1, v2}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v0, v1, v2}, Lcom/facebook/unity/UnityMessage;->put(Ljava/lang/String;Ljava/io/Serializable;)Lcom/facebook/unity/UnityMessage;

    :cond_27
    const-string v1, ""

    const-string v2, "id"

    .line 43
    invoke-virtual {p1, v2}, Landroid/os/Bundle;->containsKey(Ljava/lang/String;)Z

    move-result v2

    if-eqz v2, :cond_37

    const-string v1, "id"

    .line 44
    invoke-virtual {p1, v1}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    .line 47
    :cond_37
    new-instance p1, Lcom/facebook/share/widget/JoinAppGroupDialog;

    invoke-direct {p1, p0}, Lcom/facebook/share/widget/JoinAppGroupDialog;-><init>(Landroid/app/Activity;)V

    .line 48
    iget-object v2, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity;->mCallbackManager:Lcom/facebook/CallbackManager;

    new-instance v3, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;

    invoke-direct {v3, p0, v0}, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;-><init>(Lcom/facebook/unity/FBUnityJoinGameGroupActivity;Lcom/facebook/unity/UnityMessage;)V

    invoke-virtual {p1, v2, v3}, Lcom/facebook/share/widget/JoinAppGroupDialog;->registerCallback(Lcom/facebook/CallbackManager;Lcom/facebook/FacebookCallback;)V

    .line 66
    invoke-virtual {p1, v1}, Lcom/facebook/share/widget/JoinAppGroupDialog;->show(Ljava/lang/Object;)V

    return-void
.end method

###### Class com.facebook.unity.FBUnityJoinGameGroupActivity.AnonymousClass1 (com.facebook.unity.FBUnityJoinGameGroupActivity$1)
.class Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;
.super Ljava/lang/Object;
.source "FBUnityJoinGameGroupActivity.java"

# interfaces
.implements Lcom/facebook/FacebookCallback;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/facebook/unity/FBUnityJoinGameGroupActivity;->onCreate(Landroid/os/Bundle;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Ljava/lang/Object;",
        "Lcom/facebook/FacebookCallback<",
        "Lcom/facebook/share/widget/JoinAppGroupDialog$Result;",
        ">;"
    }
.end annotation


# instance fields
.field final synthetic this$0:Lcom/facebook/unity/FBUnityJoinGameGroupActivity;

.field final synthetic val$response:Lcom/facebook/unity/UnityMessage;


# direct methods
.method constructor <init>(Lcom/facebook/unity/FBUnityJoinGameGroupActivity;Lcom/facebook/unity/UnityMessage;)V
    .registers 3

    .line 48
    iput-object p1, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->this$0:Lcom/facebook/unity/FBUnityJoinGameGroupActivity;

    iput-object p2, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->val$response:Lcom/facebook/unity/UnityMessage;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onCancel()V
    .registers 2

    .line 57
    iget-object v0, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->val$response:Lcom/facebook/unity/UnityMessage;

    invoke-virtual {v0}, Lcom/facebook/unity/UnityMessage;->putCancelled()Lcom/facebook/unity/UnityMessage;

    .line 58
    iget-object v0, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->val$response:Lcom/facebook/unity/UnityMessage;

    invoke-virtual {v0}, Lcom/facebook/unity/UnityMessage;->send()V

    return-void
.end method

.method public onError(Lcom/facebook/FacebookException;)V
    .registers 3

    .line 63
    iget-object v0, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->val$response:Lcom/facebook/unity/UnityMessage;

    invoke-virtual {p1}, Lcom/facebook/FacebookException;->getLocalizedMessage()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v0, p1}, Lcom/facebook/unity/UnityMessage;->sendError(Ljava/lang/String;)V

    return-void
.end method

.method public onSuccess(Lcom/facebook/share/widget/JoinAppGroupDialog$Result;)V
    .registers 4

    .line 51
    iget-object p1, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->val$response:Lcom/facebook/unity/UnityMessage;

    const-string v0, "didComplete"

    const/4 v1, 0x1

    invoke-static {v1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v1

    invoke-virtual {p1, v0, v1}, Lcom/facebook/unity/UnityMessage;->put(Ljava/lang/String;Ljava/io/Serializable;)Lcom/facebook/unity/UnityMessage;

    .line 52
    iget-object p1, p0, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->val$response:Lcom/facebook/unity/UnityMessage;

    invoke-virtual {p1}, Lcom/facebook/unity/UnityMessage;->send()V

    return-void
.end method

.method public bridge synthetic onSuccess(Ljava/lang/Object;)V
    .registers 2

    .line 48
    check-cast p1, Lcom/facebook/share/widget/JoinAppGroupDialog$Result;

    invoke-virtual {p0, p1}, Lcom/facebook/unity/FBUnityJoinGameGroupActivity$1;->onSuccess(Lcom/facebook/share/widget/JoinAppGroupDialog$Result;)V

    return-void
.end method
