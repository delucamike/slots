###### Class com.helpshift.support.fragments.SupportFragment (com.helpshift.support.fragments.SupportFragment)
.class public Lcom/helpshift/support/fragments/SupportFragment;
.super Lcom/helpshift/support/fragments/MainFragment;
.source "SupportFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;
.implements Lcom/helpshift/support/contracts/SupportScreenView;
.implements Lcom/helpshift/common/FetchDataFromThread;
.implements Lcom/helpshift/support/widget/ImagePicker$ImagePickerListener;
.implements Landroid/view/MenuItem$OnMenuItemClickListener;
.implements Lcom/helpshift/support/fragments/IToolbarMenuItemRenderer;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/fragments/SupportFragment$SupportModes;
    }
.end annotation

.annotation system Ldalvik/annotation/Signature;
    value = {
        "Lcom/helpshift/support/fragments/MainFragment;",
        "Landroid/view/View$OnClickListener;",
        "Lcom/helpshift/support/contracts/SupportScreenView;",
        "Lcom/helpshift/common/FetchDataFromThread<",
        "Ljava/lang/Integer;",
        "Ljava/lang/Integer;",
        ">;",
        "Lcom/helpshift/support/widget/ImagePicker$ImagePickerListener;",
        "Landroid/view/MenuItem$OnMenuItemClickListener;",
        "Lcom/helpshift/support/fragments/IToolbarMenuItemRenderer;"
    }
.end annotation


# static fields
.field public static final SUPPORT_MODE:Ljava/lang/String; = "support_mode"

.field private static final TAG:Ljava/lang/String; = "Helpshift_SupportFrag"


# instance fields
.field private attachImageMenuItem:Landroid/view/MenuItem;

.field contactUsMenuItem:Landroid/view/MenuItem;

.field private doneMenuItem:Landroid/view/MenuItem;

.field private faqLoaded:Z

.field private fragmentMenuItems:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Ljava/lang/Integer;",
            ">;"
        }
    .end annotation
.end field

.field private handleNewIntent:Z

.field private imagePicker:Lcom/helpshift/support/widget/ImagePicker;

.field private isForeground:Z

.field private menuItemEventListener:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Lcom/helpshift/support/fragments/IMenuItemEventListener;",
            ">;"
        }
    .end annotation
.end field

.field private menuItemsPrepared:Z

.field private newIntentData:Landroid/os/Bundle;

.field private newMessageCount:I

.field private searchMenuItem:Landroid/view/MenuItem;

.field private searchView:Landroid/support/v7/widget/SearchView;

.field private startNewConversationMenuItem:Landroid/view/MenuItem;

.field private supportController:Lcom/helpshift/support/controllers/SupportController;

.field private toolbar:Landroid/support/v7/widget/Toolbar;

.field private toolbarId:I

.field private toolbarImportanceForAccessibility:I

.field private viewFaqsLoadError:Landroid/view/View;

.field private viewFaqsLoading:Landroid/view/View;

.field private viewNoFaqs:Landroid/view/View;

.field private final visibleFragments:Ljava/util/List;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/util/List<",
            "Ljava/lang/String;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 84
    invoke-direct {p0}, Lcom/helpshift/support/fragments/MainFragment;-><init>()V

    .line 93
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    invoke-static {v0}, Ljava/util/Collections;->synchronizedList(Ljava/util/List;)Ljava/util/List;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    const/4 v0, 0x0

    .line 106
    iput v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->newMessageCount:I

    return-void
.end method

.method private attachMenuListeners(Landroid/view/Menu;)V
    .registers 4

    .line 207
    sget v0, Lcom/helpshift/R$id;->hs__search:I

    invoke-interface {p1, v0}, Landroid/view/Menu;->findItem(I)Landroid/view/MenuItem;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    .line 208
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->getActionView(Landroid/view/MenuItem;)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/support/v7/widget/SearchView;

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchView:Landroid/support/v7/widget/SearchView;

    .line 210
    sget v0, Lcom/helpshift/R$id;->hs__contact_us:I

    invoke-interface {p1, v0}, Landroid/view/Menu;->findItem(I)Landroid/view/MenuItem;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    .line 211
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    sget v1, Lcom/helpshift/R$string;->hs__contact_us_btn:I

    invoke-interface {v0, v1}, Landroid/view/MenuItem;->setTitle(I)Landroid/view/MenuItem;

    .line 212
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, p0}, Landroid/view/MenuItem;->setOnMenuItemClickListener(Landroid/view/MenuItem$OnMenuItemClickListener;)Landroid/view/MenuItem;

    .line 217
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->getActionView(Landroid/view/MenuItem;)Landroid/view/View;

    move-result-object v0

    new-instance v1, Lcom/helpshift/support/fragments/SupportFragment$1;

    invoke-direct {v1, p0}, Lcom/helpshift/support/fragments/SupportFragment$1;-><init>(Lcom/helpshift/support/fragments/SupportFragment;)V

    invoke-virtual {v0, v1}, Landroid/view/View;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 224
    sget v0, Lcom/helpshift/R$id;->hs__action_done:I

    invoke-interface {p1, v0}, Landroid/view/Menu;->findItem(I)Landroid/view/MenuItem;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->doneMenuItem:Landroid/view/MenuItem;

    .line 225
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->doneMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, p0}, Landroid/view/MenuItem;->setOnMenuItemClickListener(Landroid/view/MenuItem$OnMenuItemClickListener;)Landroid/view/MenuItem;

    .line 227
    sget v0, Lcom/helpshift/R$id;->hs__start_new_conversation:I

    invoke-interface {p1, v0}, Landroid/view/Menu;->findItem(I)Landroid/view/MenuItem;

    move-result-object v0

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->startNewConversationMenuItem:Landroid/view/MenuItem;

    .line 228
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->startNewConversationMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, p0}, Landroid/view/MenuItem;->setOnMenuItemClickListener(Landroid/view/MenuItem$OnMenuItemClickListener;)Landroid/view/MenuItem;

    .line 230
    sget v0, Lcom/helpshift/R$id;->hs__attach_screenshot:I

    invoke-interface {p1, v0}, Landroid/view/Menu;->findItem(I)Landroid/view/MenuItem;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->attachImageMenuItem:Landroid/view/MenuItem;

    .line 231
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->attachImageMenuItem:Landroid/view/MenuItem;

    invoke-interface {p1, p0}, Landroid/view/MenuItem;->setOnMenuItemClickListener(Landroid/view/MenuItem$OnMenuItemClickListener;)Landroid/view/MenuItem;

    const/4 p1, 0x1

    .line 233
    iput-boolean p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemsPrepared:Z

    const/4 p1, 0x0

    .line 234
    invoke-virtual {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchListeners(Lcom/helpshift/support/controllers/FaqFlowController;)V

    .line 235
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->refreshMenu()V

    return-void
.end method

.method private findToolbarViewInViewHierarchy(I)Landroid/support/v7/widget/Toolbar;
    .registers 6

    const/4 v0, 0x0

    if-nez p1, :cond_4

    return-object v0

    .line 863
    :cond_4
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v1

    invoke-virtual {v1, p1}, Landroid/app/Activity;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/support/v7/widget/Toolbar;

    if-eqz v1, :cond_11

    return-object v1

    .line 873
    :cond_11
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v1

    const/4 v2, 0x5

    :goto_16
    add-int/lit8 v3, v2, -0x1

    if-lez v2, :cond_31

    if-eqz v1, :cond_31

    .line 876
    invoke-virtual {v1}, Landroid/support/v4/app/Fragment;->getView()Landroid/view/View;

    move-result-object v2

    if-eqz v2, :cond_2b

    .line 879
    invoke-virtual {v2, p1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v2

    check-cast v2, Landroid/support/v7/widget/Toolbar;

    if-eqz v2, :cond_2b

    return-object v2

    .line 886
    :cond_2b
    invoke-virtual {v1}, Landroid/support/v4/app/Fragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v1

    move v2, v3

    goto :goto_16

    :cond_31
    return-object v0
.end method

.method private declared-synchronized getImagePicker()Lcom/helpshift/support/widget/ImagePicker;
    .registers 2

    monitor-enter p0

    .line 737
    :try_start_1
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->imagePicker:Lcom/helpshift/support/widget/ImagePicker;

    if-nez v0, :cond_c

    .line 738
    new-instance v0, Lcom/helpshift/support/widget/ImagePicker;

    invoke-direct {v0, p0}, Lcom/helpshift/support/widget/ImagePicker;-><init>(Landroid/support/v4/app/Fragment;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->imagePicker:Lcom/helpshift/support/widget/ImagePicker;

    .line 740
    :cond_c
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->imagePicker:Lcom/helpshift/support/widget/ImagePicker;
    :try_end_e
    .catchall {:try_start_1 .. :try_end_e} :catchall_10

    monitor-exit p0

    return-object v0

    :catchall_10
    move-exception v0

    .line 736
    monitor-exit p0

    throw v0
.end method

.method private getMenuResourceId()I
    .registers 2

    .line 203
    sget v0, Lcom/helpshift/R$menu;->hs__support_fragment:I

    return v0
.end method

.method private hideAllMenuItems()V
    .registers 3

    .line 304
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    const/4 v1, 0x0

    invoke-interface {v0, v1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    .line 305
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, v1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    .line 306
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->doneMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, v1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    .line 307
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->startNewConversationMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, v1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    .line 308
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->attachImageMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, v1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    return-void
.end method

.method public static newInstance(Landroid/os/Bundle;)Lcom/helpshift/support/fragments/SupportFragment;
    .registers 2

    .line 117
    new-instance v0, Lcom/helpshift/support/fragments/SupportFragment;

    invoke-direct {v0}, Lcom/helpshift/support/fragments/SupportFragment;-><init>()V

    .line 118
    invoke-virtual {v0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->setArguments(Landroid/os/Bundle;)V

    return-object v0
.end method

.method private quitSupportFragment()V
    .registers 3

    .line 527
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v0

    .line 528
    instance-of v1, v0, Lcom/helpshift/support/activities/ParentActivity;

    if-eqz v1, :cond_c

    .line 529
    invoke-virtual {v0}, Landroid/app/Activity;->finish()V

    goto :goto_1d

    .line 532
    :cond_c
    check-cast v0, Landroid/support/v7/app/AppCompatActivity;

    invoke-virtual {v0}, Landroid/support/v7/app/AppCompatActivity;->getSupportFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    .line 533
    invoke-virtual {v0}, Landroid/support/v4/app/FragmentManager;->beginTransaction()Landroid/support/v4/app/FragmentTransaction;

    move-result-object v0

    invoke-virtual {v0, p0}, Landroid/support/v4/app/FragmentTransaction;->remove(Landroid/support/v4/app/Fragment;)Landroid/support/v4/app/FragmentTransaction;

    move-result-object v0

    invoke-virtual {v0}, Landroid/support/v4/app/FragmentTransaction;->commit()I

    :goto_1d
    return-void
.end method

.method private restoreConversationFragmentMenu()V
    .registers 4

    const/4 v0, 0x1

    .line 377
    invoke-direct {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setRetainSearchFragmentState(Z)V

    const/4 v0, 0x0

    .line 378
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    .line 379
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    .line 382
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v1

    const-string v2, "HSNewConversationFragment"

    .line 383
    invoke-virtual {v1, v2}, Landroid/support/v4/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/support/v4/app/Fragment;

    move-result-object v1

    check-cast v1, Lcom/helpshift/support/conversations/BaseConversationFragment;

    if-nez v1, :cond_25

    .line 386
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v1

    const-string v2, "HSConversationFragment"

    .line 387
    invoke-virtual {v1, v2}, Landroid/support/v4/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/support/v4/app/Fragment;

    move-result-object v1

    check-cast v1, Lcom/helpshift/support/conversations/BaseConversationFragment;

    :cond_25
    if-eqz v1, :cond_2c

    .line 390
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->doneMenuItem:Landroid/view/MenuItem;

    invoke-interface {v1, v0}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    :cond_2c
    return-void
.end method

.method private restoreSearchMenuItem()V
    .registers 2

    .line 421
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/support/util/FragmentUtil;->getFaqFlowFragment(Landroid/support/v4/app/FragmentManager;)Lcom/helpshift/support/fragments/FaqFlowFragment;

    move-result-object v0

    if-eqz v0, :cond_1b

    .line 423
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/FaqFlowFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/support/util/FragmentUtil;->getSearchFragment(Landroid/support/v4/app/FragmentManager;)Lcom/helpshift/support/fragments/SearchFragment;

    move-result-object v0

    if-eqz v0, :cond_1b

    .line 425
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/SearchFragment;->getCurrentQuery()Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuQuery(Ljava/lang/String;)V

    .line 428
    :cond_1b
    sget-object v0, Lcom/helpshift/support/ContactUsFilter$LOCATION;->ACTION_BAR:Lcom/helpshift/support/ContactUsFilter$LOCATION;

    invoke-static {v0}, Lcom/helpshift/support/ContactUsFilter;->showContactUs(Lcom/helpshift/support/ContactUsFilter$LOCATION;)Z

    move-result v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    const/4 v0, 0x0

    .line 429
    invoke-direct {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setRetainSearchFragmentState(Z)V

    return-void
.end method

.method private restoreSingleQuestionDoneModeFragmentMenu()V
    .registers 3

    .line 373
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->doneMenuItem:Landroid/view/MenuItem;

    const/4 v1, 0x1

    invoke-interface {v0, v1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    return-void
.end method

.method private sendMenuEventClickEvent(Lcom/helpshift/support/fragments/HSMenuItemType;)V
    .registers 3

    .line 262
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    if-eqz v0, :cond_17

    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-eqz v0, :cond_17

    .line 263
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/fragments/IMenuItemEventListener;

    invoke-interface {v0, p1}, Lcom/helpshift/support/fragments/IMenuItemEventListener;->onMenuItemClicked(Lcom/helpshift/support/fragments/HSMenuItemType;)V

    :cond_17
    return-void
.end method

.method private setMenuItemColors()V
    .registers 4

    .line 291
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getContext()Landroid/content/Context;

    move-result-object v0

    .line 292
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-interface {v1}, Landroid/view/MenuItem;->getIcon()Landroid/graphics/drawable/Drawable;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->setActionButtonIconColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    .line 293
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-interface {v1}, Landroid/view/MenuItem;->getIcon()Landroid/graphics/drawable/Drawable;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->setActionButtonIconColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    .line 294
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-static {v1}, Lcom/helpshift/views/HSMenuItemCompat;->getActionView(Landroid/view/MenuItem;)Landroid/view/View;

    move-result-object v1

    .line 295
    sget v2, Lcom/helpshift/R$id;->hs__notification_badge:I

    invoke-virtual {v1, v2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/widget/TextView;

    .line 296
    invoke-virtual {v1}, Landroid/widget/TextView;->getBackground()Landroid/graphics/drawable/Drawable;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->setActionButtonIconColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    .line 297
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->doneMenuItem:Landroid/view/MenuItem;

    invoke-interface {v1}, Landroid/view/MenuItem;->getIcon()Landroid/graphics/drawable/Drawable;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->setActionButtonIconColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    .line 299
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->startNewConversationMenuItem:Landroid/view/MenuItem;

    invoke-interface {v1}, Landroid/view/MenuItem;->getIcon()Landroid/graphics/drawable/Drawable;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->setActionButtonIconColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    .line 300
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->attachImageMenuItem:Landroid/view/MenuItem;

    invoke-interface {v1}, Landroid/view/MenuItem;->getIcon()Landroid/graphics/drawable/Drawable;

    move-result-object v1

    invoke-static {v0, v1}, Lcom/helpshift/util/Styles;->setActionButtonIconColor(Landroid/content/Context;Landroid/graphics/drawable/Drawable;)V

    return-void
.end method

.method private setRetainSearchFragmentState(Z)V
    .registers 4

    .line 413
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    const-string v1, "Helpshift_FaqFlowFrag"

    .line 414
    invoke-virtual {v0, v1}, Landroid/support/v4/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/fragments/FaqFlowFragment;

    if-eqz v0, :cond_1b

    .line 415
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/FaqFlowFragment;->getFaqFlowController()Lcom/helpshift/support/controllers/FaqFlowController;

    move-result-object v1

    if-eqz v1, :cond_1b

    .line 416
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/FaqFlowFragment;->getFaqFlowController()Lcom/helpshift/support/controllers/FaqFlowController;

    move-result-object v0

    invoke-virtual {v0, p1}, Lcom/helpshift/support/controllers/FaqFlowController;->setRetainSearchFragmentState(Z)V

    :cond_1b
    return-void
.end method

.method private showDynamicFormFragmentMenu()V
    .registers 2

    const/4 v0, 0x1

    .line 438
    invoke-direct {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setRetainSearchFragmentState(Z)V

    const/4 v0, 0x0

    .line 439
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    .line 440
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    return-void
.end method

.method private showFaqFragmentMenu()V
    .registers 2

    .line 433
    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->faqLoaded:Z

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    .line 434
    sget-object v0, Lcom/helpshift/support/ContactUsFilter$LOCATION;->ACTION_BAR:Lcom/helpshift/support/ContactUsFilter$LOCATION;

    invoke-static {v0}, Lcom/helpshift/support/ContactUsFilter;->showContactUs(Lcom/helpshift/support/ContactUsFilter$LOCATION;)Z

    move-result v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    return-void
.end method

.method private showQuestionListFragmentMenu()V
    .registers 2

    .line 395
    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->faqLoaded:Z

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    .line 396
    sget-object v0, Lcom/helpshift/support/ContactUsFilter$LOCATION;->ACTION_BAR:Lcom/helpshift/support/ContactUsFilter$LOCATION;

    invoke-static {v0}, Lcom/helpshift/support/ContactUsFilter;->showContactUs(Lcom/helpshift/support/ContactUsFilter$LOCATION;)Z

    move-result v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    return-void
.end method

.method private showSectionPagerFragmentMenu()V
    .registers 2

    const/4 v0, 0x1

    .line 400
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    .line 401
    sget-object v0, Lcom/helpshift/support/ContactUsFilter$LOCATION;->ACTION_BAR:Lcom/helpshift/support/ContactUsFilter$LOCATION;

    invoke-static {v0}, Lcom/helpshift/support/ContactUsFilter;->showContactUs(Lcom/helpshift/support/ContactUsFilter$LOCATION;)Z

    move-result v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    return-void
.end method

.method private showSingleQuestionFragmentMenu()V
    .registers 2

    .line 405
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->isScreenLarge()Z

    move-result v0

    if-nez v0, :cond_e

    const/4 v0, 0x1

    .line 406
    invoke-direct {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setRetainSearchFragmentState(Z)V

    const/4 v0, 0x0

    .line 407
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    .line 409
    :cond_e
    sget-object v0, Lcom/helpshift/support/ContactUsFilter$LOCATION;->QUESTION_ACTION_BAR:Lcom/helpshift/support/ContactUsFilter$LOCATION;

    invoke-static {v0}, Lcom/helpshift/support/ContactUsFilter;->showContactUs(Lcom/helpshift/support/ContactUsFilter$LOCATION;)Z

    move-result v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    return-void
.end method

.method private showToolbarElevationLollipop(Z)V
    .registers 5
    .annotation build Landroid/annotation/TargetApi;
        value = 0x15
    .end annotation

    .line 628
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    const/4 v1, 0x0

    const/high16 v2, 0x40800000    # 4.0f

    if-eqz v0, :cond_1d

    if-eqz p1, :cond_17

    .line 630
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-static {v0, v2}, Lcom/helpshift/util/Styles;->dpToPx(Landroid/content/Context;F)F

    move-result v0

    invoke-virtual {p1, v0}, Landroid/support/v7/widget/Toolbar;->setElevation(F)V

    goto :goto_3a

    .line 633
    :cond_17
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {p1, v1}, Landroid/support/v7/widget/Toolbar;->setElevation(F)V

    goto :goto_3a

    .line 637
    :cond_1d
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v0

    check-cast v0, Landroid/support/v7/app/AppCompatActivity;

    invoke-virtual {v0}, Landroid/support/v7/app/AppCompatActivity;->getSupportActionBar()Landroid/support/v7/app/ActionBar;

    move-result-object v0

    if-eqz v0, :cond_3a

    if-eqz p1, :cond_37

    .line 640
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-static {p1, v2}, Lcom/helpshift/util/Styles;->dpToPx(Landroid/content/Context;F)F

    move-result p1

    invoke-virtual {v0, p1}, Landroid/support/v7/app/ActionBar;->setElevation(F)V

    goto :goto_3a

    .line 643
    :cond_37
    invoke-virtual {v0, v1}, Landroid/support/v7/app/ActionBar;->setElevation(F)V

    :cond_3a
    :goto_3a
    return-void
.end method

.method private showToolbarElevationPreLollipop(Z)V
    .registers 4

    .line 650
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v0

    sget v1, Lcom/helpshift/R$id;->flow_fragment_container:I

    .line 651
    invoke-virtual {v0, v1}, Landroid/app/Activity;->findViewById(I)Landroid/view/View;

    move-result-object v0

    check-cast v0, Landroid/widget/FrameLayout;

    if-eqz v0, :cond_27

    if-eqz p1, :cond_1e

    .line 655
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getResources()Landroid/content/res/Resources;

    move-result-object p1

    sget v1, Lcom/helpshift/R$drawable;->hs__actionbar_compat_shadow:I

    invoke-virtual {p1, v1}, Landroid/content/res/Resources;->getDrawable(I)Landroid/graphics/drawable/Drawable;

    move-result-object p1

    .line 656
    invoke-virtual {v0, p1}, Landroid/widget/FrameLayout;->setForeground(Landroid/graphics/drawable/Drawable;)V

    goto :goto_27

    .line 659
    :cond_1e
    new-instance p1, Landroid/graphics/drawable/ColorDrawable;

    const/4 v1, 0x0

    invoke-direct {p1, v1}, Landroid/graphics/drawable/ColorDrawable;-><init>(I)V

    invoke-virtual {v0, p1}, Landroid/widget/FrameLayout;->setForeground(Landroid/graphics/drawable/Drawable;)V

    :cond_27
    :goto_27
    return-void
.end method

.method private startLiveUpdates()V
    .registers 3

    .line 539
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    const-string v1, "HSConversationFragment"

    invoke-virtual {v0, v1}, Landroid/support/v4/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/conversations/ConversationalFragment;

    if-eqz v0, :cond_11

    .line 541
    invoke-virtual {v0}, Lcom/helpshift/support/conversations/ConversationalFragment;->startLiveUpdates()V

    :cond_11
    return-void
.end method

.method private stopLiveUpdates()V
    .registers 3

    .line 547
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    const-string v1, "HSConversationFragment"

    invoke-virtual {v0, v1}, Landroid/support/v4/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/conversations/ConversationalFragment;

    if-eqz v0, :cond_11

    .line 549
    invoke-virtual {v0}, Lcom/helpshift/support/conversations/ConversationalFragment;->stopLiveUpdates()V

    :cond_11
    return-void
.end method

.method private updateBadgeIcon()V
    .registers 6

    .line 472
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    if-eqz v0, :cond_3f

    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0}, Landroid/view/MenuItem;->isVisible()Z

    move-result v0

    if-eqz v0, :cond_3f

    .line 473
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->getActionView(Landroid/view/MenuItem;)Landroid/view/View;

    move-result-object v0

    if-eqz v0, :cond_3f

    .line 475
    sget v1, Lcom/helpshift/R$id;->hs__notification_badge:I

    invoke-virtual {v0, v1}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v1

    check-cast v1, Landroid/widget/TextView;

    .line 476
    sget v2, Lcom/helpshift/R$id;->hs__notification_badge_padding:I

    invoke-virtual {v0, v2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object v0

    .line 477
    iget v2, p0, Lcom/helpshift/support/fragments/SupportFragment;->newMessageCount:I

    const/4 v3, 0x0

    const/16 v4, 0x8

    if-eqz v2, :cond_39

    .line 478
    iget v2, p0, Lcom/helpshift/support/fragments/SupportFragment;->newMessageCount:I

    invoke-static {v2}, Ljava/lang/String;->valueOf(I)Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V

    .line 479
    invoke-virtual {v0, v4}, Landroid/view/View;->setVisibility(I)V

    .line 480
    invoke-virtual {v1, v3}, Landroid/widget/TextView;->setVisibility(I)V

    goto :goto_3f

    .line 483
    :cond_39
    invoke-virtual {v1, v4}, Landroid/widget/TextView;->setVisibility(I)V

    .line 484
    invoke-virtual {v0, v3}, Landroid/view/View;->setVisibility(I)V

    :cond_3f
    :goto_3f
    return-void
.end method

.method private updateMessageBatchCount(Ljava/lang/Integer;)V
    .registers 2

    .line 701
    invoke-virtual {p1}, Ljava/lang/Integer;->intValue()I

    move-result p1

    iput p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->newMessageCount:I

    .line 702
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->updateBadgeIcon()V

    return-void
.end method


# virtual methods
.method public addVisibleFragment(Ljava/lang/String;)V
    .registers 3

    .line 312
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    .line 313
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->refreshMenu()V

    return-void
.end method

.method public askForReadStoragePermission()V
    .registers 4

    .line 967
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    const-string v1, "HSConversationFragment"

    .line 968
    invoke-virtual {v0, v1}, Landroid/support/v4/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/conversations/BaseConversationFragment;

    if-nez v0, :cond_1a

    .line 971
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    const-string v1, "HSNewConversationFragment"

    .line 972
    invoke-virtual {v0, v1}, Landroid/support/v4/app/FragmentManager;->findFragmentByTag(Ljava/lang/String;)Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/conversations/BaseConversationFragment;

    :cond_1a
    if-eqz v0, :cond_21

    const/4 v1, 0x1

    const/4 v2, 0x2

    .line 975
    invoke-virtual {v0, v1, v2}, Lcom/helpshift/support/conversations/BaseConversationFragment;->requestPermission(ZI)V

    :cond_21
    return-void
.end method

.method public exitSdkSession()V
    .registers 2

    .line 666
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity()Landroid/support/v4/app/FragmentActivity;

    move-result-object v0

    instance-of v0, v0, Lcom/helpshift/support/activities/ParentActivity;

    if-eqz v0, :cond_10

    .line 667
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity()Landroid/support/v4/app/FragmentActivity;

    move-result-object v0

    invoke-virtual {v0}, Landroid/support/v4/app/FragmentActivity;->finish()V

    goto :goto_1b

    .line 670
    :cond_10
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity()Landroid/support/v4/app/FragmentActivity;

    move-result-object v0

    invoke-virtual {v0}, Landroid/support/v4/app/FragmentActivity;->getSupportFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    invoke-static {v0, p0}, Lcom/helpshift/support/util/FragmentUtil;->removeFragment(Landroid/support/v4/app/FragmentManager;Landroid/support/v4/app/Fragment;)V

    :goto_1b
    return-void
.end method

.method public getSupportController()Lcom/helpshift/support/controllers/SupportController;
    .registers 2

    .line 123
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    return-object v0
.end method

.method public launchImagePicker(ZLandroid/os/Bundle;)V
    .registers 3

    if-eqz p1, :cond_a

    .line 678
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getImagePicker()Lcom/helpshift/support/widget/ImagePicker;

    move-result-object p1

    invoke-virtual {p1, p2}, Lcom/helpshift/support/widget/ImagePicker;->checkPermissionAndLaunchImagePicker(Landroid/os/Bundle;)V

    goto :goto_11

    .line 681
    :cond_a
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getImagePicker()Lcom/helpshift/support/widget/ImagePicker;

    move-result-object p1

    invoke-virtual {p1, p2}, Lcom/helpshift/support/widget/ImagePicker;->launchImagePicker(Landroid/os/Bundle;)V

    :goto_11
    return-void
.end method

.method public onActivityResult(IILandroid/content/Intent;)V
    .registers 5

    .line 760
    invoke-super {p0, p1, p2, p3}, Lcom/helpshift/support/fragments/MainFragment;->onActivityResult(IILandroid/content/Intent;)V

    const/4 v0, 0x1

    if-eq p1, v0, :cond_9

    const/4 v0, 0x2

    if-ne p1, v0, :cond_15

    :cond_9
    if-eqz p3, :cond_15

    const/4 v0, -0x1

    if-ne p2, v0, :cond_15

    .line 763
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getImagePicker()Lcom/helpshift/support/widget/ImagePicker;

    move-result-object p2

    invoke-virtual {p2, p1, p3}, Lcom/helpshift/support/widget/ImagePicker;->onImagePickRequestResult(ILandroid/content/Intent;)V

    :cond_15
    return-void
.end method

.method public onAttach(Landroid/content/Context;)V
    .registers 6

    .line 128
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onAttach(Landroid/content/Context;)V

    .line 129
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getPlatform()Lcom/helpshift/common/platform/Platform;

    move-result-object p1

    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getContext()Landroid/content/Context;

    move-result-object v0

    invoke-interface {p1, v0}, Lcom/helpshift/common/platform/Platform;->setUIContext(Ljava/lang/Object;)V

    const/4 p1, 0x1

    .line 130
    invoke-virtual {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->setRetainInstance(Z)V

    .line 131
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    if-nez v0, :cond_2a

    .line 132
    new-instance v0, Lcom/helpshift/support/controllers/SupportController;

    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getApplicationContext()Landroid/content/Context;

    move-result-object v1

    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v2

    .line 133
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v3

    invoke-direct {v0, v1, p0, v2, v3}, Lcom/helpshift/support/controllers/SupportController;-><init>(Landroid/content/Context;Lcom/helpshift/support/contracts/SupportScreenView;Landroid/support/v4/app/FragmentManager;Landroid/os/Bundle;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    goto :goto_33

    .line 136
    :cond_2a
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v1

    invoke-virtual {v0, v1}, Lcom/helpshift/support/controllers/SupportController;->onFragmentManagerUpdate(Landroid/support/v4/app/FragmentManager;)V

    .line 138
    :goto_33
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_44

    .line 139
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getConversationInboxPoller()Lcom/helpshift/conversation/ConversationInboxPoller;

    move-result-object v0

    invoke-virtual {v0, p1}, Lcom/helpshift/conversation/ConversationInboxPoller;->startAppPoller(Z)V

    :cond_44
    return-void
.end method

.method public onBackPressed()Z
    .registers 7

    .line 572
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    invoke-virtual {v0}, Landroid/support/v4/app/FragmentManager;->getFragments()Ljava/util/List;

    move-result-object v0

    const/4 v1, 0x0

    if-eqz v0, :cond_56

    .line 574
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :cond_f
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_56

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Landroid/support/v4/app/Fragment;

    if-eqz v2, :cond_f

    .line 575
    invoke-virtual {v2}, Landroid/support/v4/app/Fragment;->isVisible()Z

    move-result v3

    if-eqz v3, :cond_f

    .line 576
    instance-of v3, v2, Lcom/helpshift/support/fragments/FaqFlowFragment;

    if-nez v3, :cond_36

    instance-of v3, v2, Lcom/helpshift/support/conversations/BaseConversationFragment;

    if-eqz v3, :cond_2c

    goto :goto_36

    .line 595
    :cond_2c
    instance-of v3, v2, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment;

    if-eqz v3, :cond_f

    .line 596
    check-cast v2, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment;

    invoke-virtual {v2}, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment;->deleteAttachmentLocalCopy()V

    return v1

    .line 577
    :cond_36
    :goto_36
    invoke-virtual {v2}, Landroid/support/v4/app/Fragment;->getChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v3

    .line 578
    invoke-virtual {v3}, Landroid/support/v4/app/FragmentManager;->getBackStackEntryCount()I

    move-result v4

    const/4 v5, 0x1

    if-lez v4, :cond_45

    .line 579
    invoke-virtual {v3}, Landroid/support/v4/app/FragmentManager;->popBackStack()V

    return v5

    .line 583
    :cond_45
    instance-of v3, v2, Lcom/helpshift/support/conversations/ConversationalFragment;

    if-eqz v3, :cond_f

    .line 584
    check-cast v2, Lcom/helpshift/support/conversations/ConversationalFragment;

    .line 585
    invoke-virtual {v2}, Lcom/helpshift/support/conversations/ConversationalFragment;->onBackPressed()Z

    move-result v0

    if-eqz v0, :cond_52

    return v5

    .line 589
    :cond_52
    invoke-virtual {v2}, Lcom/helpshift/support/conversations/ConversationalFragment;->stopLiveUpdates()V

    return v1

    :cond_56
    return v1
.end method

.method public onClick(Landroid/view/View;)V
    .registers 3

    .line 728
    invoke-virtual {p1}, Landroid/view/View;->getId()I

    move-result p1

    sget v0, Lcom/helpshift/R$id;->button_retry:I

    if-ne p1, v0, :cond_15

    .line 729
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object p1

    invoke-static {p1}, Lcom/helpshift/support/util/FragmentUtil;->getFaqFlowFragment(Landroid/support/v4/app/FragmentManager;)Lcom/helpshift/support/fragments/FaqFlowFragment;

    move-result-object p1

    if-eqz p1, :cond_15

    .line 731
    invoke-virtual {p1}, Lcom/helpshift/support/fragments/FaqFlowFragment;->retryGetSections()V

    :cond_15
    return-void
.end method

.method public onCreate(Landroid/os/Bundle;)V
    .registers 3

    .line 785
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onCreate(Landroid/os/Bundle;)V

    .line 788
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    if-eqz p1, :cond_11

    const-string v0, "toolbarId"

    .line 790
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getInt(Ljava/lang/String;)I

    move-result p1

    iput p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbarId:I

    .line 794
    :cond_11
    iget p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbarId:I

    if-nez p1, :cond_19

    const/4 p1, 0x1

    .line 795
    invoke-virtual {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->setHasOptionsMenu(Z)V

    :cond_19
    return-void
.end method

.method public onCreateOptionsMenu(Landroid/view/Menu;Landroid/view/MenuInflater;)V
    .registers 4

    .line 956
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getMenuResourceId()I

    move-result v0

    invoke-virtual {p2, v0, p1}, Landroid/view/MenuInflater;->inflate(ILandroid/view/Menu;)V

    .line 957
    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->attachMenuListeners(Landroid/view/Menu;)V

    .line 958
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    if-eqz v0, :cond_21

    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-eqz v0, :cond_21

    .line 959
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/fragments/IMenuItemEventListener;

    invoke-interface {v0}, Lcom/helpshift/support/fragments/IMenuItemEventListener;->onCreateOptionMenuCalled()V

    .line 961
    :cond_21
    invoke-super {p0, p1, p2}, Lcom/helpshift/support/fragments/MainFragment;->onCreateOptionsMenu(Landroid/view/Menu;Landroid/view/MenuInflater;)V

    return-void
.end method

.method public onCreateView(Landroid/view/LayoutInflater;Landroid/view/ViewGroup;Landroid/os/Bundle;)Landroid/view/View;
    .registers 5
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .line 802
    sget p3, Lcom/helpshift/R$layout;->hs__support_fragment:I

    const/4 v0, 0x0

    invoke-virtual {p1, p3, p2, v0}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    return-object p1
.end method

.method public onDataFetched(Ljava/lang/Integer;)V
    .registers 2

    .line 707
    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->updateMessageBatchCount(Ljava/lang/Integer;)V

    return-void
.end method

.method public bridge synthetic onDataFetched(Ljava/lang/Object;)V
    .registers 2

    .line 84
    check-cast p1, Ljava/lang/Integer;

    invoke-virtual {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->onDataFetched(Ljava/lang/Integer;)V

    return-void
.end method

.method public onDestroyView()V
    .registers 4

    .line 927
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getView()Landroid/view/View;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/support/util/SnackbarUtil;->hideSnackbar(Landroid/view/View;)V

    .line 929
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    if-eqz v0, :cond_2f

    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->fragmentMenuItems:Ljava/util/List;

    if-eqz v0, :cond_2f

    .line 930
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {v0}, Landroid/support/v7/widget/Toolbar;->getMenu()Landroid/view/Menu;

    move-result-object v0

    .line 931
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->fragmentMenuItems:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :goto_1b
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_2f

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/Integer;

    .line 932
    invoke-virtual {v2}, Ljava/lang/Integer;->intValue()I

    move-result v2

    invoke-interface {v0, v2}, Landroid/view/Menu;->removeItem(I)V

    goto :goto_1b

    :cond_2f
    const/4 v0, 0x0

    .line 937
    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoadError:Landroid/view/View;

    .line 938
    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoading:Landroid/view/View;

    .line 939
    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewNoFaqs:Landroid/view/View;

    .line 941
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onDestroyView()V

    return-void
.end method

.method public onDetach()V
    .registers 3

    .line 946
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getPlatform()Lcom/helpshift/common/platform/Platform;

    move-result-object v0

    const/4 v1, 0x0

    invoke-interface {v0, v1}, Lcom/helpshift/common/platform/Platform;->setUIContext(Ljava/lang/Object;)V

    .line 947
    invoke-static {}, Lcom/helpshift/util/ApplicationUtil;->restoreApplicationLocale()V

    .line 948
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_1d

    .line 949
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getConversationInboxPoller()Lcom/helpshift/conversation/ConversationInboxPoller;

    move-result-object v0

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/conversation/ConversationInboxPoller;->startAppPoller(Z)V

    .line 951
    :cond_1d
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onDetach()V

    return-void
.end method

.method public onFailure(Ljava/lang/Integer;)V
    .registers 2

    return-void
.end method

.method public bridge synthetic onFailure(Ljava/lang/Object;)V
    .registers 2

    .line 84
    check-cast p1, Ljava/lang/Integer;

    invoke-virtual {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->onFailure(Ljava/lang/Integer;)V

    return-void
.end method

.method public onFaqsLoaded()V
    .registers 4

    const/4 v0, 0x1

    .line 321
    iput-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->faqLoaded:Z

    .line 322
    iget-boolean v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemsPrepared:Z

    if-eqz v1, :cond_26

    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    const-class v2, Lcom/helpshift/support/compositions/FaqFragment;

    .line 323
    invoke-virtual {v2}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v2

    invoke-interface {v1, v2}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result v1

    if-nez v1, :cond_23

    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    const-class v2, Lcom/helpshift/support/fragments/QuestionListFragment;

    .line 324
    invoke-virtual {v2}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v2

    invoke-interface {v1, v2}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_26

    .line 325
    :cond_23
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    :cond_26
    return-void
.end method

.method public onFocusChanged(Z)V
    .registers 5

    .line 561
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    invoke-virtual {v0}, Landroid/support/v4/app/FragmentManager;->getFragments()Ljava/util/List;

    move-result-object v0

    if-eqz v0, :cond_24

    .line 563
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :cond_e
    :goto_e
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_24

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/support/v4/app/Fragment;

    .line 564
    instance-of v2, v1, Lcom/helpshift/support/conversations/ConversationalFragment;

    if-eqz v2, :cond_e

    .line 565
    check-cast v1, Lcom/helpshift/support/conversations/ConversationalFragment;

    invoke-virtual {v1, p1}, Lcom/helpshift/support/conversations/ConversationalFragment;->onFocusChanged(Z)V

    goto :goto_e

    :cond_24
    return-void
.end method

.method public onImagePickerResultFailure(ILjava/lang/Long;)V
    .registers 8

    const/4 v0, -0x1

    packed-switch p1, :pswitch_data_4c

    goto :goto_4a

    .line 997
    :pswitch_5
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getView()Landroid/view/View;

    move-result-object p1

    sget p2, Lcom/helpshift/R$string;->hs__screenshot_cloud_attach_error:I

    invoke-static {p1, p2, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Landroid/view/View;II)V

    goto :goto_4a

    .line 992
    :pswitch_f
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getView()Landroid/view/View;

    move-result-object p1

    sget p2, Lcom/helpshift/R$string;->hs__screenshot_upload_error_msg:I

    invoke-static {p1, p2, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Landroid/view/View;II)V

    goto :goto_4a

    .line 1002
    :pswitch_19
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getResources()Landroid/content/res/Resources;

    move-result-object p1

    sget v1, Lcom/helpshift/R$string;->hs__screenshot_limit_error:I

    invoke-virtual {p1, v1}, Landroid/content/res/Resources;->getString(I)Ljava/lang/String;

    move-result-object p1

    const/4 v1, 0x1

    new-array v1, v1, [Ljava/lang/Object;

    const/4 v2, 0x0

    .line 1003
    invoke-virtual {p2}, Ljava/lang/Long;->longValue()J

    move-result-wide v3

    long-to-float p2, v3

    const/high16 v3, 0x49800000    # 1048576.0f

    div-float/2addr p2, v3

    invoke-static {p2}, Ljava/lang/Float;->valueOf(F)Ljava/lang/Float;

    move-result-object p2

    aput-object p2, v1, v2

    .line 1002
    invoke-static {p1, v1}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    .line 1004
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getView()Landroid/view/View;

    move-result-object p2

    invoke-static {p2, p1, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Landroid/view/View;Ljava/lang/CharSequence;I)V

    goto :goto_4a

    .line 989
    :pswitch_41
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getView()Landroid/view/View;

    move-result-object p1

    sget p2, Lcom/helpshift/R$string;->hs__network_error_msg:I

    invoke-static {p1, p2, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Landroid/view/View;II)V

    :goto_4a
    return-void

    nop

    :pswitch_data_4c
    .packed-switch -0x4
        :pswitch_41
        :pswitch_19
        :pswitch_f
        :pswitch_5
    .end packed-switch
.end method

.method public onImagePickerResultSuccess(Lcom/helpshift/conversation/dto/ImagePickerFile;Landroid/os/Bundle;)V
    .registers 5

    .line 982
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getSupportController()Lcom/helpshift/support/controllers/SupportController;

    move-result-object v0

    sget-object v1, Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$LaunchSource;->GALLERY_APP:Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$LaunchSource;

    invoke-virtual {v0, p1, p2, v1}, Lcom/helpshift/support/controllers/SupportController;->startScreenshotPreviewFragment(Lcom/helpshift/conversation/dto/ImagePickerFile;Landroid/os/Bundle;Lcom/helpshift/support/fragments/ScreenshotPreviewFragment$LaunchSource;)V

    return-void
.end method

.method public onMenuItemClick(Landroid/view/MenuItem;)Z
    .registers 4

    .line 240
    invoke-interface {p1}, Landroid/view/MenuItem;->getItemId()I

    move-result p1

    .line 242
    sget v0, Lcom/helpshift/R$id;->hs__contact_us:I

    const/4 v1, 0x1

    if-ne p1, v0, :cond_10

    .line 243
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    const/4 v0, 0x0

    invoke-virtual {p1, v0}, Lcom/helpshift/support/controllers/SupportController;->onContactUsClicked(Ljava/lang/String;)V

    goto :goto_2f

    .line 246
    :cond_10
    sget v0, Lcom/helpshift/R$id;->hs__action_done:I

    if-ne p1, v0, :cond_1a

    .line 247
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    invoke-virtual {p1}, Lcom/helpshift/support/controllers/SupportController;->actionDone()V

    goto :goto_2f

    .line 250
    :cond_1a
    sget v0, Lcom/helpshift/R$id;->hs__start_new_conversation:I

    if-ne p1, v0, :cond_24

    .line 251
    sget-object p1, Lcom/helpshift/support/fragments/HSMenuItemType;->START_NEW_CONVERSATION:Lcom/helpshift/support/fragments/HSMenuItemType;

    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->sendMenuEventClickEvent(Lcom/helpshift/support/fragments/HSMenuItemType;)V

    goto :goto_2f

    .line 254
    :cond_24
    sget v0, Lcom/helpshift/R$id;->hs__attach_screenshot:I

    if-ne p1, v0, :cond_2e

    .line 255
    sget-object p1, Lcom/helpshift/support/fragments/HSMenuItemType;->SCREENSHOT_ATTACHMENT:Lcom/helpshift/support/fragments/HSMenuItemType;

    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->sendMenuEventClickEvent(Lcom/helpshift/support/fragments/HSMenuItemType;)V

    goto :goto_2f

    :cond_2e
    const/4 v1, 0x0

    :goto_2f
    return v1
.end method

.method public onNewIntent(Landroid/os/Bundle;)V
    .registers 3

    .line 691
    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->isForeground:Z

    if-eqz v0, :cond_a

    .line 692
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/controllers/SupportController;->onNewIntent(Landroid/os/Bundle;)V

    goto :goto_c

    .line 695
    :cond_a
    iput-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->newIntentData:Landroid/os/Bundle;

    .line 697
    :goto_c
    iget-boolean p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->isForeground:Z

    xor-int/lit8 p1, p1, 0x1

    iput-boolean p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->handleNewIntent:Z

    return-void
.end method

.method public onPause()V
    .registers 2

    .line 176
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v0

    invoke-virtual {v0}, Landroid/app/Activity;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_d

    .line 177
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->stopLiveUpdates()V

    .line 179
    :cond_d
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onPause()V

    return-void
.end method

.method public onRequestPermissionsResult(I[Ljava/lang/String;[I)V
    .registers 7

    .line 769
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    invoke-virtual {v0}, Landroid/support/v4/app/FragmentManager;->getFragments()Ljava/util/List;

    move-result-object v0

    if-eqz v0, :cond_2a

    .line 771
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :cond_e
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_2a

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Landroid/support/v4/app/Fragment;

    if-eqz v1, :cond_e

    .line 773
    invoke-virtual {v1}, Landroid/support/v4/app/Fragment;->isVisible()Z

    move-result v2

    if-eqz v2, :cond_e

    instance-of v2, v1, Lcom/helpshift/support/conversations/BaseConversationFragment;

    if-eqz v2, :cond_e

    .line 775
    invoke-virtual {v1, p1, p2, p3}, Landroid/support/v4/app/Fragment;->onRequestPermissionsResult(I[Ljava/lang/String;[I)V

    return-void

    .line 780
    :cond_2a
    invoke-super {p0, p1, p2, p3}, Lcom/helpshift/support/fragments/MainFragment;->onRequestPermissionsResult(I[Ljava/lang/String;[I)V

    return-void
.end method

.method public onResume()V
    .registers 3

    .line 905
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onResume()V

    .line 906
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    invoke-virtual {v0}, Lcom/helpshift/support/controllers/SupportController;->start()V

    .line 907
    sget v0, Lcom/helpshift/R$string;->hs__help_header:I

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->getString(I)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->setToolbarTitle(Ljava/lang/String;)V

    const/4 v0, 0x1

    .line 908
    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->showToolbarElevation(Z)V

    .line 909
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    new-instance v1, Ljava/util/concurrent/atomic/AtomicReference;

    invoke-direct {v1, p0}, Ljava/util/concurrent/atomic/AtomicReference;-><init>(Ljava/lang/Object;)V

    iput-object v1, v0, Lcom/helpshift/conversation/domainmodel/ConversationController;->fetchConversationUpdatesListenerReference:Ljava/util/concurrent/atomic/AtomicReference;

    .line 911
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->startLiveUpdates()V

    .line 913
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getNotificationCountSync()I

    move-result v0

    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    invoke-direct {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->updateMessageBatchCount(Ljava/lang/Integer;)V

    return-void
.end method

.method public onSaveInstanceState(Landroid/os/Bundle;)V
    .registers 3

    .line 918
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onSaveInstanceState(Landroid/os/Bundle;)V

    .line 919
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    if-eqz v0, :cond_c

    .line 920
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/controllers/SupportController;->onSaveInstanceState(Landroid/os/Bundle;)V

    .line 922
    :cond_c
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getImagePicker()Lcom/helpshift/support/widget/ImagePicker;

    move-result-object v0

    invoke-virtual {v0, p1}, Lcom/helpshift/support/widget/ImagePicker;->onSaveInstanceState(Landroid/os/Bundle;)V

    return-void
.end method

.method public onStart()V
    .registers 4

    .line 145
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onStart()V

    .line 147
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v0

    if-nez v0, :cond_d

    .line 148
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->quitSupportFragment()V

    return-void

    .line 152
    :cond_d
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_4e

    const-string v0, "Helpshift_SupportFrag"

    const-string v1, "Helpshift session began."

    .line 153
    invoke-static {v0, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    .line 154
    invoke-static {}, Lcom/helpshift/support/HSSearch;->init()V

    .line 155
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v0

    const-string v1, "support_mode"

    const/4 v2, 0x0

    invoke-virtual {v0, v1, v2}, Landroid/os/Bundle;->getInt(Ljava/lang/String;I)I

    move-result v0

    if-nez v0, :cond_2d

    .line 158
    sget-object v0, Lcom/helpshift/analytics/AnalyticsEventType;->LIBRARY_OPENED:Lcom/helpshift/analytics/AnalyticsEventType;

    goto :goto_2f

    .line 161
    :cond_2d
    sget-object v0, Lcom/helpshift/analytics/AnalyticsEventType;->LIBRARY_OPENED_DECOMP:Lcom/helpshift/analytics/AnalyticsEventType;

    .line 163
    :goto_2f
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v1

    invoke-interface {v1}, Lcom/helpshift/CoreApi;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object v1

    invoke-virtual {v1, v0}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->pushEvent(Lcom/helpshift/analytics/AnalyticsEventType;)V

    .line 165
    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->handleNewIntent:Z

    if-eqz v0, :cond_47

    .line 166
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->newIntentData:Landroid/os/Bundle;

    invoke-virtual {v0, v1}, Lcom/helpshift/support/controllers/SupportController;->onNewIntent(Landroid/os/Bundle;)V

    .line 167
    iput-boolean v2, p0, Lcom/helpshift/support/fragments/SupportFragment;->handleNewIntent:Z

    .line 169
    :cond_47
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->onSDKSessionStarted()V

    :cond_4e
    const/4 v0, 0x1

    .line 171
    iput-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->isForeground:Z

    return-void
.end method

.method public onStop()V
    .registers 4

    .line 184
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_26

    const-string v0, "Helpshift_SupportFrag"

    const-string v1, "Helpshift session ended."

    .line 185
    invoke-static {v0, v1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    .line 186
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    .line 187
    invoke-static {}, Lcom/helpshift/support/HSSearch;->deinit()V

    .line 188
    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object v1

    sget-object v2, Lcom/helpshift/analytics/AnalyticsEventType;->LIBRARY_QUIT:Lcom/helpshift/analytics/AnalyticsEventType;

    invoke-virtual {v1, v2}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->pushEvent(Lcom/helpshift/analytics/AnalyticsEventType;)V

    const/4 v1, 0x0

    .line 189
    iput-boolean v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->isForeground:Z

    .line 190
    invoke-interface {v0}, Lcom/helpshift/CoreApi;->sendAnalyticsEvent()V

    .line 191
    invoke-interface {v0}, Lcom/helpshift/CoreApi;->onSDKSessionEnded()V

    .line 193
    :cond_26
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getConversationController()Lcom/helpshift/conversation/domainmodel/ConversationController;

    move-result-object v0

    const/4 v1, 0x0

    iput-object v1, v0, Lcom/helpshift/conversation/domainmodel/ConversationController;->fetchConversationUpdatesListenerReference:Ljava/util/concurrent/atomic/AtomicReference;

    .line 194
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onStop()V

    return-void
.end method

.method public onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
    .registers 6

    .line 807
    invoke-super {p0, p1, p2}, Lcom/helpshift/support/fragments/MainFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V

    .line 808
    sget p2, Lcom/helpshift/R$id;->view_no_faqs:I

    invoke-virtual {p1, p2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    iput-object p2, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewNoFaqs:Landroid/view/View;

    .line 809
    sget p2, Lcom/helpshift/R$id;->view_faqs_loading:I

    invoke-virtual {p1, p2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    iput-object p2, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoading:Landroid/view/View;

    .line 810
    sget p2, Lcom/helpshift/R$id;->view_faqs_load_error:I

    invoke-virtual {p1, p2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    iput-object p2, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoadError:Landroid/view/View;

    .line 811
    sget p2, Lcom/helpshift/R$id;->button_retry:I

    invoke-virtual {p1, p2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    check-cast p2, Landroid/widget/Button;

    .line 812
    invoke-virtual {p2, p0}, Landroid/widget/Button;->setOnClickListener(Landroid/view/View$OnClickListener;)V

    .line 814
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object p2

    invoke-interface {p2}, Lcom/helpshift/CoreApi;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object p2

    invoke-virtual {p2}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->isHelpshiftBrandingDisabled()Z

    move-result p2

    if-eqz p2, :cond_41

    .line 815
    sget p2, Lcom/helpshift/R$id;->hs_logo:I

    invoke-virtual {p1, p2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p1

    check-cast p1, Landroid/widget/ImageView;

    const/16 p2, 0x8

    .line 816
    invoke-virtual {p1, p2}, Landroid/widget/ImageView;->setVisibility(I)V

    .line 823
    :cond_41
    iget p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbarId:I

    if-eqz p1, :cond_c1

    .line 824
    iget p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbarId:I

    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->findToolbarViewInViewHierarchy(I)Landroid/support/v7/widget/Toolbar;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    .line 825
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    if-nez p1, :cond_59

    const-string p1, "Helpshift_SupportFrag"

    const-string p2, "Unable to retrieve toolbarView from dev provided toolbarId via ApiConfig"

    .line 826
    invoke-static {p1, p2}, Lcom/helpshift/util/HSLogger;->e(Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_c1

    .line 830
    :cond_59
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {p1}, Landroid/support/v7/widget/Toolbar;->getMenu()Landroid/view/Menu;

    move-result-object p1

    .line 831
    new-instance p2, Ljava/util/ArrayList;

    invoke-direct {p2}, Ljava/util/ArrayList;-><init>()V

    const/4 v0, 0x0

    const/4 v1, 0x0

    .line 832
    :goto_66
    invoke-interface {p1}, Landroid/view/Menu;->size()I

    move-result v2

    if-ge v1, v2, :cond_7e

    .line 833
    invoke-interface {p1, v1}, Landroid/view/Menu;->getItem(I)Landroid/view/MenuItem;

    move-result-object v2

    invoke-interface {v2}, Landroid/view/MenuItem;->getItemId()I

    move-result v2

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {p2, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    add-int/lit8 v1, v1, 0x1

    goto :goto_66

    .line 836
    :cond_7e
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getMenuResourceId()I

    move-result v1

    invoke-virtual {p1, v1}, Landroid/support/v7/widget/Toolbar;->inflateMenu(I)V

    .line 837
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {p1}, Landroid/support/v7/widget/Toolbar;->getMenu()Landroid/view/Menu;

    move-result-object p1

    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->attachMenuListeners(Landroid/view/Menu;)V

    .line 840
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {p1}, Landroid/support/v7/widget/Toolbar;->getMenu()Landroid/view/Menu;

    move-result-object p1

    .line 841
    new-instance v1, Ljava/util/ArrayList;

    invoke-direct {v1}, Ljava/util/ArrayList;-><init>()V

    iput-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->fragmentMenuItems:Ljava/util/List;

    .line 842
    :goto_9d
    invoke-interface {p1}, Landroid/view/Menu;->size()I

    move-result v1

    if-ge v0, v1, :cond_c1

    .line 843
    invoke-interface {p1, v0}, Landroid/view/Menu;->getItem(I)Landroid/view/MenuItem;

    move-result-object v1

    invoke-interface {v1}, Landroid/view/MenuItem;->getItemId()I

    move-result v1

    .line 844
    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v2

    invoke-interface {p2, v2}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_be

    .line 845
    iget-object v2, p0, Lcom/helpshift/support/fragments/SupportFragment;->fragmentMenuItems:Ljava/util/List;

    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v1

    invoke-interface {v2, v1}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    :cond_be
    add-int/lit8 v0, v0, 0x1

    goto :goto_9d

    :cond_c1
    :goto_c1
    return-void
.end method

.method public onViewStateRestored(Landroid/os/Bundle;)V
    .registers 3
    .param p1    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    .line 894
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onViewStateRestored(Landroid/os/Bundle;)V

    if-eqz p1, :cond_15

    .line 896
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    if-eqz v0, :cond_e

    .line 897
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->supportController:Lcom/helpshift/support/controllers/SupportController;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/controllers/SupportController;->onViewStateRestored(Landroid/os/Bundle;)V

    .line 899
    :cond_e
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getImagePicker()Lcom/helpshift/support/widget/ImagePicker;

    move-result-object v0

    invoke-virtual {v0, p1}, Lcom/helpshift/support/widget/ImagePicker;->onViewStateRestored(Landroid/os/Bundle;)V

    :cond_15
    return-void
.end method

.method public refreshMenu()V
    .registers 7

    .line 330
    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemsPrepared:Z

    if-eqz v0, :cond_f8

    .line 331
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->hideAllMenuItems()V

    .line 332
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->setMenuItemColors()V

    .line 333
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    monitor-enter v0

    .line 334
    :try_start_d
    iget-object v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    invoke-interface {v1}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v1

    :cond_13
    :goto_13
    invoke-interface {v1}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_f3

    invoke-interface {v1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Ljava/lang/String;

    .line 335
    const-class v3, Lcom/helpshift/support/compositions/FaqFragment;

    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_2f

    .line 336
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->showFaqFragmentMenu()V

    goto :goto_13

    .line 338
    :cond_2f
    const-class v3, Lcom/helpshift/support/fragments/SearchFragment;

    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_3f

    .line 339
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->restoreSearchMenuItem()V

    goto :goto_13

    .line 341
    :cond_3f
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-class v4, Lcom/helpshift/support/fragments/SingleQuestionFragment;

    invoke-virtual {v4}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v4

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const/4 v4, 0x1

    invoke-virtual {v3, v4}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_5f

    .line 342
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->showSingleQuestionFragmentMenu()V

    goto :goto_13

    .line 344
    :cond_5f
    const-class v3, Lcom/helpshift/support/compositions/SectionPagerFragment;

    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_6f

    .line 345
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->showSectionPagerFragmentMenu()V

    goto :goto_13

    .line 347
    :cond_6f
    const-class v3, Lcom/helpshift/support/fragments/QuestionListFragment;

    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_7f

    .line 348
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->showQuestionListFragmentMenu()V

    goto :goto_13

    .line 350
    :cond_7f
    const-class v3, Lcom/helpshift/support/conversations/NewConversationFragment;

    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-nez v3, :cond_ee

    const-class v3, Lcom/helpshift/support/conversations/ConversationalFragment;

    .line 351
    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_98

    goto :goto_ee

    .line 354
    :cond_98
    new-instance v3, Ljava/lang/StringBuilder;

    invoke-direct {v3}, Ljava/lang/StringBuilder;-><init>()V

    const-class v5, Lcom/helpshift/support/fragments/SingleQuestionFragment;

    invoke-virtual {v5}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v5

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const/4 v5, 0x2

    invoke-virtual {v3, v5}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v3}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_b9

    .line 355
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->restoreSingleQuestionDoneModeFragmentMenu()V

    goto/16 :goto_13

    .line 357
    :cond_b9
    const-class v3, Lcom/helpshift/support/fragments/DynamicFormFragment;

    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_ca

    .line 358
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->showDynamicFormFragmentMenu()V

    goto/16 :goto_13

    .line 360
    :cond_ca
    const-class v3, Lcom/helpshift/support/conversations/usersetup/UserSetupFragment;

    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-nez v3, :cond_e2

    const-class v3, Lcom/helpshift/support/conversations/AuthenticationFailureFragment;

    .line 361
    invoke-virtual {v3}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v3

    invoke-virtual {v2, v3}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-eqz v2, :cond_13

    .line 363
    :cond_e2
    invoke-direct {p0, v4}, Lcom/helpshift/support/fragments/SupportFragment;->setRetainSearchFragmentState(Z)V

    const/4 v2, 0x0

    .line 364
    invoke-virtual {p0, v2}, Lcom/helpshift/support/fragments/SupportFragment;->setSearchMenuVisible(Z)V

    .line 365
    invoke-virtual {p0, v2}, Lcom/helpshift/support/fragments/SupportFragment;->setContactUsMenuVisible(Z)V

    goto/16 :goto_13

    .line 352
    :cond_ee
    :goto_ee
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->restoreConversationFragmentMenu()V

    goto/16 :goto_13

    .line 368
    :cond_f3
    monitor-exit v0

    goto :goto_f8

    :catchall_f5
    move-exception v1

    monitor-exit v0
    :try_end_f7
    .catchall {:try_start_d .. :try_end_f7} :catchall_f5

    throw v1

    :cond_f8
    :goto_f8
    return-void
.end method

.method public registerToolbarMenuEventsListener(Lcom/helpshift/support/fragments/IMenuItemEventListener;)V
    .registers 3

    .line 716
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    return-void
.end method

.method public removeVisibleFragment(Ljava/lang/String;)V
    .registers 3

    .line 317
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    invoke-interface {v0, p1}, Ljava/util/List;->remove(Ljava/lang/Object;)Z

    return-void
.end method

.method public resetNewMessageCount()V
    .registers 2

    const/4 v0, 0x0

    .line 491
    invoke-static {v0}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v0

    invoke-direct {p0, v0}, Lcom/helpshift/support/fragments/SupportFragment;->updateMessageBatchCount(Ljava/lang/Integer;)V

    return-void
.end method

.method public resetToolbarImportanceForAccessibility()V
    .registers 3

    .line 1035
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x13

    if-ge v0, v1, :cond_7

    return-void

    .line 1039
    :cond_7
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    if-eqz v0, :cond_13

    .line 1040
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    iget v1, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbarImportanceForAccessibility:I

    invoke-virtual {v0, v1}, Landroid/support/v7/widget/Toolbar;->setImportantForAccessibility(I)V

    goto :goto_21

    .line 1043
    :cond_13
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v0

    .line 1044
    instance-of v1, v0, Lcom/helpshift/support/activities/ParentActivity;

    if-eqz v1, :cond_21

    .line 1045
    check-cast v0, Lcom/helpshift/support/activities/ParentActivity;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Lcom/helpshift/support/activities/ParentActivity;->setToolbarImportanceForAccessibility(I)V

    :cond_21
    :goto_21
    return-void
.end method

.method public setContactUsMenuVisible(Z)V
    .registers 3

    .line 444
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->isActionViewExpanded(Landroid/view/MenuItem;)Z

    move-result v0

    if-eqz v0, :cond_f

    .line 445
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    const/4 v0, 0x0

    invoke-interface {p1, v0}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    goto :goto_14

    .line 448
    :cond_f
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, p1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    .line 450
    :goto_14
    invoke-direct {p0}, Lcom/helpshift/support/fragments/SupportFragment;->updateBadgeIcon()V

    return-void
.end method

.method public setSearchListeners(Lcom/helpshift/support/controllers/FaqFlowController;)V
    .registers 3

    .line 275
    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemsPrepared:Z

    if-eqz v0, :cond_20

    if-nez p1, :cond_14

    .line 277
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SupportFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/support/util/FragmentUtil;->getFaqFlowFragment(Landroid/support/v4/app/FragmentManager;)Lcom/helpshift/support/fragments/FaqFlowFragment;

    move-result-object v0

    if-eqz v0, :cond_14

    .line 279
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/FaqFlowFragment;->getFaqFlowController()Lcom/helpshift/support/controllers/FaqFlowController;

    move-result-object p1

    :cond_14
    if-eqz p1, :cond_20

    .line 284
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-static {v0, p1}, Lcom/helpshift/views/HSMenuItemCompat;->setOnActionExpandListener(Landroid/view/MenuItem;Landroid/view/MenuItem$OnActionExpandListener;)V

    .line 285
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchView:Landroid/support/v7/widget/SearchView;

    invoke-virtual {v0, p1}, Landroid/support/v7/widget/SearchView;->setOnQueryTextListener(Landroid/support/v7/widget/SearchView$OnQueryTextListener;)V

    :cond_20
    return-void
.end method

.method public setSearchMenuQuery(Ljava/lang/String;)V
    .registers 4

    .line 462
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->isActionViewExpanded(Landroid/view/MenuItem;)Z

    move-result v0

    if-nez v0, :cond_d

    .line 463
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->expandActionView(Landroid/view/MenuItem;)V

    .line 466
    :cond_d
    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_19

    .line 467
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchView:Landroid/support/v7/widget/SearchView;

    const/4 v1, 0x0

    invoke-virtual {v0, p1, v1}, Landroid/support/v7/widget/SearchView;->setQuery(Ljava/lang/CharSequence;Z)V

    :cond_19
    return-void
.end method

.method public setSearchMenuVisible(Z)V
    .registers 4

    .line 454
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->isActionViewExpanded(Landroid/view/MenuItem;)Z

    move-result v0

    if-eqz v0, :cond_1b

    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->visibleFragments:Ljava/util/List;

    const-class v1, Lcom/helpshift/support/fragments/SearchFragment;

    .line 455
    invoke-virtual {v1}, Ljava/lang/Class;->getName()Ljava/lang/String;

    move-result-object v1

    invoke-interface {v0, v1}, Ljava/util/List;->contains(Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_1b

    .line 456
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-static {v0}, Lcom/helpshift/views/HSMenuItemCompat;->collapseActionView(Landroid/view/MenuItem;)V

    .line 458
    :cond_1b
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    invoke-interface {v0, p1}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    return-void
.end method

.method public setTitle(Ljava/lang/String;)V
    .registers 3

    .line 606
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    if-eqz v0, :cond_a

    .line 607
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {v0, p1}, Landroid/support/v7/widget/Toolbar;->setTitle(Ljava/lang/CharSequence;)V

    goto :goto_19

    .line 610
    :cond_a
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v0

    check-cast v0, Landroid/support/v7/app/AppCompatActivity;

    invoke-virtual {v0}, Landroid/support/v7/app/AppCompatActivity;->getSupportActionBar()Landroid/support/v7/app/ActionBar;

    move-result-object v0

    if-eqz v0, :cond_19

    .line 612
    invoke-virtual {v0, p1}, Landroid/support/v7/app/ActionBar;->setTitle(Ljava/lang/CharSequence;)V

    :cond_19
    :goto_19
    return-void
.end method

.method public setToolbarImportanceForAccessibility(I)V
    .registers 4

    .line 1016
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x13

    if-ge v0, v1, :cond_7

    return-void

    .line 1020
    :cond_7
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    if-eqz v0, :cond_19

    .line 1022
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {v0}, Landroid/support/v7/widget/Toolbar;->getImportantForAccessibility()I

    move-result v0

    iput v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbarImportanceForAccessibility:I

    .line 1023
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->toolbar:Landroid/support/v7/widget/Toolbar;

    invoke-virtual {v0, p1}, Landroid/support/v7/widget/Toolbar;->setImportantForAccessibility(I)V

    goto :goto_26

    .line 1026
    :cond_19
    invoke-virtual {p0, p0}, Lcom/helpshift/support/fragments/SupportFragment;->getActivity(Landroid/support/v4/app/Fragment;)Landroid/app/Activity;

    move-result-object v0

    .line 1027
    instance-of v1, v0, Lcom/helpshift/support/activities/ParentActivity;

    if-eqz v1, :cond_26

    .line 1028
    check-cast v0, Lcom/helpshift/support/activities/ParentActivity;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/activities/ParentActivity;->setToolbarImportanceForAccessibility(I)V

    :cond_26
    :goto_26
    return-void
.end method

.method public shouldRefreshMenu()Z
    .registers 2

    const/4 v0, 0x0

    return v0
.end method

.method public showToolbarElevation(Z)V
    .registers 4

    .line 618
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x15

    if-lt v0, v1, :cond_a

    .line 619
    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->showToolbarElevationLollipop(Z)V

    goto :goto_d

    .line 622
    :cond_a
    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/SupportFragment;->showToolbarElevationPreLollipop(Z)V

    :goto_d
    return-void
.end method

.method public unRegisterSearchListener()V
    .registers 3

    .line 268
    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemsPrepared:Z

    if-eqz v0, :cond_f

    .line 269
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchMenuItem:Landroid/view/MenuItem;

    const/4 v1, 0x0

    invoke-static {v0, v1}, Lcom/helpshift/views/HSMenuItemCompat;->setOnActionExpandListener(Landroid/view/MenuItem;Landroid/view/MenuItem$OnActionExpandListener;)V

    .line 270
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->searchView:Landroid/support/v7/widget/SearchView;

    invoke-virtual {v0, v1}, Landroid/support/v7/widget/SearchView;->setOnQueryTextListener(Landroid/support/v7/widget/SearchView$OnQueryTextListener;)V

    :cond_f
    return-void
.end method

.method public unRegisterToolbarMenuEventsListener(Lcom/helpshift/support/fragments/IMenuItemEventListener;)V
    .registers 3

    .line 720
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    if-eqz v0, :cond_f

    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    .line 721
    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    if-ne v0, p1, :cond_f

    const/4 p1, 0x0

    .line 722
    iput-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->menuItemEventListener:Ljava/lang/ref/WeakReference;

    :cond_f
    return-void
.end method

.method public updateFaqLoadingUI(I)V
    .registers 4

    .line 495
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewNoFaqs:Landroid/view/View;

    const/16 v1, 0x8

    invoke-virtual {v0, v1}, Landroid/view/View;->setVisibility(I)V

    .line 496
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoading:Landroid/view/View;

    invoke-virtual {v0, v1}, Landroid/view/View;->setVisibility(I)V

    .line 497
    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoadError:Landroid/view/View;

    invoke-virtual {v0, v1}, Landroid/view/View;->setVisibility(I)V

    const/4 v0, 0x0

    packed-switch p1, :pswitch_data_28

    goto :goto_27

    .line 509
    :pswitch_16
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoadError:Landroid/view/View;

    invoke-virtual {p1, v0}, Landroid/view/View;->setVisibility(I)V

    goto :goto_27

    .line 506
    :pswitch_1c
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewNoFaqs:Landroid/view/View;

    invoke-virtual {p1, v0}, Landroid/view/View;->setVisibility(I)V

    goto :goto_27

    .line 501
    :pswitch_22
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->viewFaqsLoading:Landroid/view/View;

    invoke-virtual {p1, v0}, Landroid/view/View;->setVisibility(I)V

    :goto_27
    :pswitch_27
    return-void

    :pswitch_data_28
    .packed-switch 0x0
        :pswitch_22
        :pswitch_27
        :pswitch_1c
        :pswitch_16
    .end packed-switch
.end method

.method public updateMenuItemVisibility(Lcom/helpshift/support/fragments/HSMenuItemType;Z)V
    .registers 4

    .line 745
    sget-object v0, Lcom/helpshift/support/fragments/SupportFragment$2;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    invoke-virtual {p1}, Lcom/helpshift/support/fragments/HSMenuItemType;->ordinal()I

    move-result p1

    aget p1, v0, p1

    packed-switch p1, :pswitch_data_20

    goto :goto_1f

    .line 752
    :pswitch_c
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->attachImageMenuItem:Landroid/view/MenuItem;

    if-eqz p1, :cond_1f

    .line 753
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->attachImageMenuItem:Landroid/view/MenuItem;

    invoke-interface {p1, p2}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    goto :goto_1f

    .line 747
    :pswitch_16
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->startNewConversationMenuItem:Landroid/view/MenuItem;

    if-eqz p1, :cond_1f

    .line 748
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment;->startNewConversationMenuItem:Landroid/view/MenuItem;

    invoke-interface {p1, p2}, Landroid/view/MenuItem;->setVisible(Z)Landroid/view/MenuItem;

    :cond_1f
    :goto_1f
    return-void

    :pswitch_data_20
    .packed-switch 0x1
        :pswitch_16
        :pswitch_c
    .end packed-switch
.end method

###### Class com.helpshift.support.fragments.SupportFragment.AnonymousClass1 (com.helpshift.support.fragments.SupportFragment$1)
.class Lcom/helpshift/support/fragments/SupportFragment$1;
.super Ljava/lang/Object;
.source "SupportFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/fragments/SupportFragment;->attachMenuListeners(Landroid/view/Menu;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/fragments/SupportFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/fragments/SupportFragment;)V
    .registers 2

    .line 217
    iput-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment$1;->this$0:Lcom/helpshift/support/fragments/SupportFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 3

    .line 220
    iget-object p1, p0, Lcom/helpshift/support/fragments/SupportFragment$1;->this$0:Lcom/helpshift/support/fragments/SupportFragment;

    iget-object v0, p0, Lcom/helpshift/support/fragments/SupportFragment$1;->this$0:Lcom/helpshift/support/fragments/SupportFragment;

    iget-object v0, v0, Lcom/helpshift/support/fragments/SupportFragment;->contactUsMenuItem:Landroid/view/MenuItem;

    invoke-virtual {p1, v0}, Lcom/helpshift/support/fragments/SupportFragment;->onMenuItemClick(Landroid/view/MenuItem;)Z

    return-void
.end method

###### Class com.helpshift.support.fragments.SupportFragment.AnonymousClass2 (com.helpshift.support.fragments.SupportFragment$2)
.class synthetic Lcom/helpshift/support/fragments/SupportFragment$2;
.super Ljava/lang/Object;
.source "SupportFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/fragments/SupportFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x1008
    name = null
.end annotation


# static fields
.field static final synthetic $SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I


# direct methods
.method static constructor <clinit>()V
    .registers 3

    .line 745
    invoke-static {}, Lcom/helpshift/support/fragments/HSMenuItemType;->values()[Lcom/helpshift/support/fragments/HSMenuItemType;

    move-result-object v0

    array-length v0, v0

    new-array v0, v0, [I

    sput-object v0, Lcom/helpshift/support/fragments/SupportFragment$2;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    :try_start_9
    sget-object v0, Lcom/helpshift/support/fragments/SupportFragment$2;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    sget-object v1, Lcom/helpshift/support/fragments/HSMenuItemType;->START_NEW_CONVERSATION:Lcom/helpshift/support/fragments/HSMenuItemType;

    invoke-virtual {v1}, Lcom/helpshift/support/fragments/HSMenuItemType;->ordinal()I

    move-result v1

    const/4 v2, 0x1

    aput v2, v0, v1
    :try_end_14
    .catch Ljava/lang/NoSuchFieldError; {:try_start_9 .. :try_end_14} :catch_14

    :catch_14
    :try_start_14
    sget-object v0, Lcom/helpshift/support/fragments/SupportFragment$2;->$SwitchMap$com$helpshift$support$fragments$HSMenuItemType:[I

    sget-object v1, Lcom/helpshift/support/fragments/HSMenuItemType;->SCREENSHOT_ATTACHMENT:Lcom/helpshift/support/fragments/HSMenuItemType;

    invoke-virtual {v1}, Lcom/helpshift/support/fragments/HSMenuItemType;->ordinal()I

    move-result v1

    const/4 v2, 0x2

    aput v2, v0, v1
    :try_end_1f
    .catch Ljava/lang/NoSuchFieldError; {:try_start_14 .. :try_end_1f} :catch_1f

    :catch_1f
    return-void
.end method

###### Class com.helpshift.support.fragments.SupportFragment.SupportModes (com.helpshift.support.fragments.SupportFragment$SupportModes)
.class public Lcom/helpshift/support/fragments/SupportFragment$SupportModes;
.super Ljava/lang/Object;
.source "SupportFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/fragments/SupportFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "SupportModes"
.end annotation


# static fields
.field public static final CONVERSATION:I = 0x1

.field public static final DYNAMIC_FORM:I = 0x4

.field public static final FAQ_SECTION:I = 0x2

.field public static final SINGLE_QUESTION:I = 0x3


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 1050
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method
