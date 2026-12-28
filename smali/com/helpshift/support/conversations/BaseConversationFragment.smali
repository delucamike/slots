###### Class com.helpshift.support.conversations.BaseConversationFragment (com.helpshift.support.conversations.BaseConversationFragment)
.class public abstract Lcom/helpshift/support/conversations/BaseConversationFragment;
.super Lcom/helpshift/support/fragments/MainFragment;
.source "BaseConversationFragment.java"

# interfaces
.implements Landroid/view/MenuItem$OnMenuItemClickListener;
.implements Lcom/helpshift/support/fragments/IMenuItemEventListener;


# static fields
.field public static final REQUEST_READ_STORAGE_PERMISSION_REQUEST_ID:I = 0x2

.field public static final REQUEST_WRITE_STORAGE_PERMISSION_REQUEST_ID:I = 0x3

.field private static final TAG:Ljava/lang/String; = "Helpshift_BaseConvFrag"


# instance fields
.field private permissionDeniedSnackbar:Landroid/support/design/widget/Snackbar;

.field private showRationaleSnackbar:Landroid/support/design/widget/Snackbar;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 34
    invoke-direct {p0}, Lcom/helpshift/support/fragments/MainFragment;-><init>()V

    return-void
.end method


# virtual methods
.method protected abstract getScreenshotMode()I
.end method

.method protected getSupportController()Lcom/helpshift/support/controllers/SupportController;
    .registers 2

    .line 89
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object v0

    invoke-virtual {v0}, Lcom/helpshift/support/fragments/SupportFragment;->getSupportController()Lcom/helpshift/support/controllers/SupportController;

    move-result-object v0

    return-object v0
.end method

.method protected getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;
    .registers 2

    .line 85
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/fragments/SupportFragment;

    return-object v0
.end method

.method protected abstract getToolbarTitle()Ljava/lang/String;
.end method

.method protected abstract getViewName()Lcom/helpshift/support/util/AppSessionConstants$Screen;
.end method

.method public onCreate(Landroid/os/Bundle;)V
    .registers 2

    .line 152
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onCreate(Landroid/os/Bundle;)V

    .line 153
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object p1

    invoke-virtual {p1}, Lcom/helpshift/support/fragments/SupportFragment;->resetNewMessageCount()V

    return-void
.end method

.method public onDestroyView()V
    .registers 2

    .line 170
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getView()Landroid/view/View;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/support/util/SnackbarUtil;->hideSnackbar(Landroid/view/View;)V

    .line 171
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object v0

    invoke-virtual {v0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->unRegisterToolbarMenuEventsListener(Lcom/helpshift/support/fragments/IMenuItemEventListener;)V

    .line 172
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onDestroyView()V

    return-void
.end method

.method public onMenuItemClick(Landroid/view/MenuItem;)Z
    .registers 2

    const/4 p1, 0x0

    return p1
.end method

.method public onPause()V
    .registers 2

    .line 53
    iget-object v0, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->showRationaleSnackbar:Landroid/support/design/widget/Snackbar;

    if-eqz v0, :cond_11

    iget-object v0, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->showRationaleSnackbar:Landroid/support/design/widget/Snackbar;

    invoke-virtual {v0}, Landroid/support/design/widget/Snackbar;->isShown()Z

    move-result v0

    if-eqz v0, :cond_11

    .line 54
    iget-object v0, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->showRationaleSnackbar:Landroid/support/design/widget/Snackbar;

    invoke-virtual {v0}, Landroid/support/design/widget/Snackbar;->dismiss()V

    .line 56
    :cond_11
    iget-object v0, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->permissionDeniedSnackbar:Landroid/support/design/widget/Snackbar;

    if-eqz v0, :cond_22

    iget-object v0, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->permissionDeniedSnackbar:Landroid/support/design/widget/Snackbar;

    invoke-virtual {v0}, Landroid/support/design/widget/Snackbar;->isShown()Z

    move-result v0

    if-eqz v0, :cond_22

    .line 57
    iget-object v0, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->permissionDeniedSnackbar:Landroid/support/design/widget/Snackbar;

    invoke-virtual {v0}, Landroid/support/design/widget/Snackbar;->dismiss()V

    .line 59
    :cond_22
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onPause()V

    return-void
.end method

.method protected abstract onPermissionGranted(I)V
.end method

.method public onRequestPermissionsResult(I[Ljava/lang/String;[I)V
    .registers 6
    .param p2    # [Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # [I
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    .line 129
    invoke-super {p0, p1, p2, p3}, Lcom/helpshift/support/fragments/MainFragment;->onRequestPermissionsResult(I[Ljava/lang/String;[I)V

    .line 130
    array-length p2, p3

    const/4 v0, 0x0

    const/4 v1, 0x1

    if-ne p2, v1, :cond_d

    aget p2, p3, v0

    if-nez p2, :cond_d

    const/4 v0, 0x1

    :cond_d
    const-string p2, "Helpshift_BaseConvFrag"

    .line 132
    new-instance p3, Ljava/lang/StringBuilder;

    invoke-direct {p3}, Ljava/lang/StringBuilder;-><init>()V

    const-string v1, "onRequestPermissionsResult : request: "

    invoke-virtual {p3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3, p1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v1, ", result: "

    invoke-virtual {p3, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p3, v0}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {p3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p3

    invoke-static {p2, p3}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    if-eqz v0, :cond_31

    .line 134
    invoke-virtual {p0, p1}, Lcom/helpshift/support/conversations/BaseConversationFragment;->onPermissionGranted(I)V

    goto :goto_4e

    .line 137
    :cond_31
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getView()Landroid/view/View;

    move-result-object p1

    sget p2, Lcom/helpshift/R$string;->hs__permission_denied_message:I

    const/4 p3, -0x1

    invoke-static {p1, p2, p3}, Lcom/helpshift/views/HSSnackbar;->make(Landroid/view/View;II)Landroid/support/design/widget/Snackbar;

    move-result-object p1

    sget p2, Lcom/helpshift/R$string;->hs__permission_denied_snackbar_action:I

    new-instance p3, Lcom/helpshift/support/conversations/BaseConversationFragment$1;

    invoke-direct {p3, p0}, Lcom/helpshift/support/conversations/BaseConversationFragment$1;-><init>(Lcom/helpshift/support/conversations/BaseConversationFragment;)V

    .line 139
    invoke-virtual {p1, p2, p3}, Landroid/support/design/widget/Snackbar;->setAction(ILandroid/view/View$OnClickListener;)Landroid/support/design/widget/Snackbar;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->permissionDeniedSnackbar:Landroid/support/design/widget/Snackbar;

    .line 146
    iget-object p1, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->permissionDeniedSnackbar:Landroid/support/design/widget/Snackbar;

    invoke-virtual {p1}, Landroid/support/design/widget/Snackbar;->show()V

    :goto_4e
    return-void
.end method

.method public onResume()V
    .registers 2

    .line 164
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onResume()V

    .line 165
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getToolbarTitle()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->setToolbarTitle(Ljava/lang/String;)V

    return-void
.end method

.method public onStart()V
    .registers 4

    .line 46
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onStart()V

    .line 47
    invoke-static {}, Lcom/helpshift/support/storage/IMAppSessionStorage;->getInstance()Lcom/helpshift/support/storage/IMAppSessionStorage;

    move-result-object v0

    const-string v1, "current_open_screen"

    .line 48
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getViewName()Lcom/helpshift/support/util/AppSessionConstants$Screen;

    move-result-object v2

    .line 47
    invoke-virtual {v0, v1, v2}, Lcom/helpshift/support/storage/IMAppSessionStorage;->set(Ljava/lang/String;Ljava/io/Serializable;)Z

    return-void
.end method

.method public onStop()V
    .registers 3

    .line 64
    invoke-static {}, Lcom/helpshift/support/storage/IMAppSessionStorage;->getInstance()Lcom/helpshift/support/storage/IMAppSessionStorage;

    move-result-object v0

    const-string v1, "current_open_screen"

    .line 65
    invoke-virtual {v0, v1}, Lcom/helpshift/support/storage/IMAppSessionStorage;->get(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/util/AppSessionConstants$Screen;

    if-eqz v0, :cond_21

    .line 66
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getViewName()Lcom/helpshift/support/util/AppSessionConstants$Screen;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/support/util/AppSessionConstants$Screen;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_21

    .line 67
    invoke-static {}, Lcom/helpshift/support/storage/IMAppSessionStorage;->getInstance()Lcom/helpshift/support/storage/IMAppSessionStorage;

    move-result-object v0

    const-string v1, "current_open_screen"

    invoke-virtual {v0, v1}, Lcom/helpshift/support/storage/IMAppSessionStorage;->removeKey(Ljava/lang/String;)V

    .line 69
    :cond_21
    sget v0, Lcom/helpshift/R$string;->hs__help_header:I

    invoke-virtual {p0, v0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getString(I)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->setToolbarTitle(Ljava/lang/String;)V

    .line 70
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onStop()V

    return-void
.end method

.method public onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
    .registers 3
    .param p2    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    .line 158
    invoke-super {p0, p1, p2}, Lcom/helpshift/support/fragments/MainFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V

    .line 159
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getSupportFragment()Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object p1

    invoke-virtual {p1, p0}, Lcom/helpshift/support/fragments/SupportFragment;->registerToolbarMenuEventsListener(Lcom/helpshift/support/fragments/IMenuItemEventListener;)V

    return-void
.end method

.method public requestPermission(ZI)V
    .registers 6

    packed-switch p2, :pswitch_data_40

    const/4 v0, 0x0

    goto :goto_a

    :pswitch_5
    const-string v0, "android.permission.WRITE_EXTERNAL_STORAGE"

    goto :goto_a

    :pswitch_8
    const-string v0, "android.permission.READ_EXTERNAL_STORAGE"

    :goto_a
    if-eqz p1, :cond_2e

    if-eqz v0, :cond_2e

    .line 111
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getView()Landroid/view/View;

    move-result-object v1

    invoke-static {p1, v1}, Lcom/helpshift/support/util/KeyboardUtil;->hideKeyboard(Landroid/content/Context;Landroid/view/View;)V

    .line 113
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object p1

    const/4 v1, 0x1

    new-array v1, v1, [Ljava/lang/String;

    const/4 v2, 0x0

    aput-object v0, v1, v2

    .line 116
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getView()Landroid/view/View;

    move-result-object v0

    .line 113
    invoke-static {p1, v1, p2, v0}, Lcom/helpshift/support/util/PermissionUtil;->requestPermissions(Landroid/support/v4/app/Fragment;[Ljava/lang/String;ILandroid/view/View;)Landroid/support/design/widget/Snackbar;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/conversations/BaseConversationFragment;->showRationaleSnackbar:Landroid/support/design/widget/Snackbar;

    goto :goto_3e

    .line 119
    :cond_2e
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->isDetached()Z

    move-result p1

    if-nez p1, :cond_3e

    .line 120
    invoke-virtual {p0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getView()Landroid/view/View;

    move-result-object p1

    sget p2, Lcom/helpshift/R$string;->hs__permission_not_granted:I

    const/4 v0, -0x1

    invoke-static {p1, p2, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Landroid/view/View;II)V

    :cond_3e
    :goto_3e
    return-void

    nop

    :pswitch_data_40
    .packed-switch 0x2
        :pswitch_8
        :pswitch_5
    .end packed-switch
.end method

.method protected requestWriteExternalStoragePermission(Z)V
    .registers 3

    const/4 v0, 0x3

    .line 97
    invoke-virtual {p0, p1, v0}, Lcom/helpshift/support/conversations/BaseConversationFragment;->requestPermission(ZI)V

    return-void
.end method

.method public shouldRefreshMenu()Z
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

###### Class com.helpshift.support.conversations.BaseConversationFragment.AnonymousClass1 (com.helpshift.support.conversations.BaseConversationFragment$1)
.class Lcom/helpshift/support/conversations/BaseConversationFragment$1;
.super Ljava/lang/Object;
.source "BaseConversationFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/conversations/BaseConversationFragment;->onRequestPermissionsResult(I[Ljava/lang/String;[I)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/conversations/BaseConversationFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/conversations/BaseConversationFragment;)V
    .registers 2

    .line 140
    iput-object p1, p0, Lcom/helpshift/support/conversations/BaseConversationFragment$1;->this$0:Lcom/helpshift/support/conversations/BaseConversationFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 2

    .line 143
    iget-object p1, p0, Lcom/helpshift/support/conversations/BaseConversationFragment$1;->this$0:Lcom/helpshift/support/conversations/BaseConversationFragment;

    invoke-virtual {p1}, Lcom/helpshift/support/conversations/BaseConversationFragment;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-static {p1}, Lcom/helpshift/support/util/PermissionUtil;->showSettingsPage(Landroid/content/Context;)V

    return-void
.end method
