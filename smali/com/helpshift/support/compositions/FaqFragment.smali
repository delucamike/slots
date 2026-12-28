###### Class com.helpshift.support.compositions.FaqFragment (com.helpshift.support.compositions.FaqFragment)
.class public Lcom/helpshift/support/compositions/FaqFragment;
.super Lcom/helpshift/support/fragments/MainFragment;
.source "FaqFragment.java"

# interfaces
.implements Lcom/helpshift/support/contracts/FaqFlowViewParent;


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/compositions/FaqFragment$Failure;,
        Lcom/helpshift/support/compositions/FaqFragment$Success;,
        Lcom/helpshift/support/compositions/FaqFragment$FaqLoadingStatus;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_FaqFragment"


# instance fields
.field private data:Lcom/helpshift/support/HSApiData;

.field private faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

.field isDataUpdatePending:Z

.field sectionsSize:I


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 37
    invoke-direct {p0}, Lcom/helpshift/support/fragments/MainFragment;-><init>()V

    const/4 v0, 0x0

    .line 40
    iput v0, p0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    return-void
.end method

.method public static newInstance(Landroid/os/Bundle;)Lcom/helpshift/support/compositions/FaqFragment;
    .registers 2

    .line 46
    new-instance v0, Lcom/helpshift/support/compositions/FaqFragment;

    invoke-direct {v0}, Lcom/helpshift/support/compositions/FaqFragment;-><init>()V

    .line 47
    invoke-virtual {v0, p0}, Lcom/helpshift/support/compositions/FaqFragment;->setArguments(Landroid/os/Bundle;)V

    return-object v0
.end method

.method private sendFaqLoadedEvent()V
    .registers 2

    .line 125
    invoke-static {p0}, Lcom/helpshift/support/util/FragmentUtil;->getSupportFragment(Landroid/support/v4/app/Fragment;)Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object v0

    if-eqz v0, :cond_9

    .line 127
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/SupportFragment;->onFaqsLoaded()V

    :cond_9
    return-void
.end method


# virtual methods
.method public getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;
    .registers 2

    .line 53
    invoke-virtual {p0}, Lcom/helpshift/support/compositions/FaqFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/contracts/FaqFlowViewParent;

    invoke-interface {v0}, Lcom/helpshift/support/contracts/FaqFlowViewParent;->getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;

    move-result-object v0

    return-object v0
.end method

.method public onAttach(Landroid/content/Context;)V
    .registers 3

    .line 186
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onAttach(Landroid/content/Context;)V

    .line 187
    new-instance v0, Lcom/helpshift/support/HSApiData;

    invoke-direct {v0, p1}, Lcom/helpshift/support/HSApiData;-><init>(Landroid/content/Context;)V

    iput-object v0, p0, Lcom/helpshift/support/compositions/FaqFragment;->data:Lcom/helpshift/support/HSApiData;

    return-void
.end method

.method public onCreate(Landroid/os/Bundle;)V
    .registers 3

    .line 152
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onCreate(Landroid/os/Bundle;)V

    .line 153
    invoke-virtual {p0}, Lcom/helpshift/support/compositions/FaqFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    if-eqz p1, :cond_13

    const-string v0, "withTagsMatching"

    .line 155
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getSerializable(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object p1

    check-cast p1, Lcom/helpshift/support/FaqTagFilter;

    iput-object p1, p0, Lcom/helpshift/support/compositions/FaqFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    :cond_13
    return-void
.end method

.method public onCreateView(Landroid/view/LayoutInflater;Landroid/view/ViewGroup;Landroid/os/Bundle;)Landroid/view/View;
    .registers 5
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .line 162
    sget p3, Lcom/helpshift/R$layout;->hs__faq_fragment:I

    const/4 v0, 0x0

    invoke-virtual {p1, p3, p2, v0}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    return-object p1
.end method

.method public onDestroyView()V
    .registers 2

    .line 180
    invoke-virtual {p0}, Lcom/helpshift/support/compositions/FaqFragment;->getView()Landroid/view/View;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/support/util/SnackbarUtil;->hideSnackbar(Landroid/view/View;)V

    .line 181
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onDestroyView()V

    return-void
.end method

.method public onResume()V
    .registers 5

    .line 167
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onResume()V

    .line 168
    sget v0, Lcom/helpshift/R$string;->hs__help_header:I

    invoke-virtual {p0, v0}, Lcom/helpshift/support/compositions/FaqFragment;->getString(I)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/compositions/FaqFragment;->setToolbarTitle(Ljava/lang/String;)V

    .line 169
    iget v0, p0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    if-nez v0, :cond_14

    const/4 v0, 0x0

    .line 170
    invoke-virtual {p0, v0}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    .line 172
    :cond_14
    iget-object v0, p0, Lcom/helpshift/support/compositions/FaqFragment;->data:Lcom/helpshift/support/HSApiData;

    new-instance v1, Lcom/helpshift/support/compositions/FaqFragment$Success;

    invoke-direct {v1, p0}, Lcom/helpshift/support/compositions/FaqFragment$Success;-><init>(Lcom/helpshift/support/compositions/FaqFragment;)V

    new-instance v2, Lcom/helpshift/support/compositions/FaqFragment$Failure;

    invoke-direct {v2, p0}, Lcom/helpshift/support/compositions/FaqFragment$Failure;-><init>(Lcom/helpshift/support/compositions/FaqFragment;)V

    iget-object v3, p0, Lcom/helpshift/support/compositions/FaqFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v0, v1, v2, v3}, Lcom/helpshift/support/HSApiData;->getSections(Landroid/os/Handler;Landroid/os/Handler;Lcom/helpshift/support/FaqTagFilter;)V

    .line 173
    invoke-virtual {p0}, Lcom/helpshift/support/compositions/FaqFragment;->isChangingConfigurations()Z

    move-result v0

    if-nez v0, :cond_38

    .line 174
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object v0

    sget-object v1, Lcom/helpshift/analytics/AnalyticsEventType;->SUPPORT_LAUNCH:Lcom/helpshift/analytics/AnalyticsEventType;

    invoke-virtual {v0, v1}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->pushEvent(Lcom/helpshift/analytics/AnalyticsEventType;)V

    :cond_38
    return-void
.end method

.method public onStop()V
    .registers 2

    .line 192
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onStop()V

    const/4 v0, 0x1

    .line 193
    invoke-virtual {p0, v0}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    return-void
.end method

.method removeEmptySections(Ljava/util/ArrayList;)Ljava/util/ArrayList;
    .registers 7
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/ArrayList<",
            "Lcom/helpshift/support/Section;",
            ">;)",
            "Ljava/util/ArrayList<",
            "Lcom/helpshift/support/Section;",
            ">;"
        }
    .end annotation

    .line 209
    new-instance v0, Ljava/util/ArrayList;

    invoke-direct {v0}, Ljava/util/ArrayList;-><init>()V

    .line 210
    invoke-virtual {p1}, Ljava/util/ArrayList;->iterator()Ljava/util/Iterator;

    move-result-object p1

    :cond_9
    :goto_9
    invoke-interface {p1}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_2d

    invoke-interface {p1}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Lcom/helpshift/support/Section;

    .line 211
    iget-object v2, p0, Lcom/helpshift/support/compositions/FaqFragment;->data:Lcom/helpshift/support/HSApiData;

    invoke-virtual {v1}, Lcom/helpshift/support/Section;->getPublishId()Ljava/lang/String;

    move-result-object v3

    iget-object v4, p0, Lcom/helpshift/support/compositions/FaqFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v2, v3, v4}, Lcom/helpshift/support/HSApiData;->getFaqsForSection(Ljava/lang/String;Lcom/helpshift/support/FaqTagFilter;)Ljava/util/ArrayList;

    move-result-object v2

    if-eqz v2, :cond_9

    .line 212
    invoke-virtual {v2}, Ljava/util/ArrayList;->isEmpty()Z

    move-result v2

    if-nez v2, :cond_9

    .line 213
    invoke-virtual {v0, v1}, Ljava/util/ArrayList;->add(Ljava/lang/Object;)Z

    goto :goto_9

    :cond_2d
    return-object v0
.end method

.method public retryGetSections()V
    .registers 5

    .line 202
    iget v0, p0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    if-nez v0, :cond_8

    const/4 v0, 0x0

    .line 203
    invoke-virtual {p0, v0}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    .line 205
    :cond_8
    iget-object v0, p0, Lcom/helpshift/support/compositions/FaqFragment;->data:Lcom/helpshift/support/HSApiData;

    new-instance v1, Lcom/helpshift/support/compositions/FaqFragment$Success;

    invoke-direct {v1, p0}, Lcom/helpshift/support/compositions/FaqFragment$Success;-><init>(Lcom/helpshift/support/compositions/FaqFragment;)V

    new-instance v2, Lcom/helpshift/support/compositions/FaqFragment$Failure;

    invoke-direct {v2, p0}, Lcom/helpshift/support/compositions/FaqFragment$Failure;-><init>(Lcom/helpshift/support/compositions/FaqFragment;)V

    iget-object v3, p0, Lcom/helpshift/support/compositions/FaqFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v0, v1, v2, v3}, Lcom/helpshift/support/HSApiData;->getSections(Landroid/os/Handler;Landroid/os/Handler;Lcom/helpshift/support/FaqTagFilter;)V

    return-void
.end method

.method public shouldRefreshMenu()Z
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

.method public updateFaqLoadingUI(I)V
    .registers 5

    .line 132
    invoke-virtual {p0}, Lcom/helpshift/support/compositions/FaqFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/fragments/FaqFlowFragment;

    if-eqz v0, :cond_f

    .line 135
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/FaqFlowFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v1

    check-cast v1, Lcom/helpshift/support/fragments/SupportFragment;

    goto :goto_10

    :cond_f
    const/4 v1, 0x0

    :goto_10
    if-eqz v1, :cond_26

    const/4 v2, 0x1

    if-ne p1, v2, :cond_1c

    .line 139
    invoke-virtual {v0, v2}, Lcom/helpshift/support/fragments/FaqFlowFragment;->showVerticalDivider(Z)V

    .line 140
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/FaqFlowFragment;->updateSelectQuestionUI()V

    goto :goto_23

    :cond_1c
    const/4 v2, 0x0

    .line 143
    invoke-virtual {v0, v2}, Lcom/helpshift/support/fragments/FaqFlowFragment;->showVerticalDivider(Z)V

    .line 144
    invoke-virtual {v0, v2}, Lcom/helpshift/support/fragments/FaqFlowFragment;->updateSelectQuestionUI(Z)V

    .line 146
    :goto_23
    invoke-virtual {v1, p1}, Lcom/helpshift/support/fragments/SupportFragment;->updateFaqLoadingUI(I)V

    :cond_26
    return-void
.end method

.method updateFragment(Lcom/helpshift/support/compositions/FaqFragment;Ljava/util/ArrayList;)V
    .registers 13
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Lcom/helpshift/support/compositions/FaqFragment;",
            "Ljava/util/ArrayList<",
            "Lcom/helpshift/support/Section;",
            ">;)V"
        }
    .end annotation

    .line 59
    invoke-direct {p0}, Lcom/helpshift/support/compositions/FaqFragment;->sendFaqLoadedEvent()V

    .line 65
    invoke-virtual {p1}, Lcom/helpshift/support/compositions/FaqFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v0

    sget v1, Lcom/helpshift/R$id;->faq_fragment_container:I

    .line 66
    invoke-virtual {v0, v1}, Landroid/support/v4/app/FragmentManager;->findFragmentById(I)Landroid/support/v4/app/Fragment;

    move-result-object v0

    if-eqz v0, :cond_14

    .line 67
    iget-boolean v0, p0, Lcom/helpshift/support/compositions/FaqFragment;->isDataUpdatePending:Z

    if-nez v0, :cond_14

    return-void

    .line 71
    :cond_14
    iget-object v0, p1, Lcom/helpshift/support/compositions/FaqFragment;->data:Lcom/helpshift/support/HSApiData;

    iget-object v1, p1, Lcom/helpshift/support/compositions/FaqFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v0, p2, v1}, Lcom/helpshift/support/HSApiData;->getPopulatedSections(Ljava/util/ArrayList;Lcom/helpshift/support/FaqTagFilter;)Ljava/util/ArrayList;

    move-result-object p2

    .line 72
    invoke-virtual {p2}, Ljava/util/ArrayList;->size()I

    move-result v0

    const/4 v1, 0x1

    const/4 v2, 0x0

    if-ne v0, v1, :cond_5c

    .line 73
    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "sectionPublishId"

    .line 74
    invoke-virtual {p2, v2}, Ljava/util/ArrayList;->get(I)Ljava/lang/Object;

    move-result-object p2

    check-cast p2, Lcom/helpshift/support/Section;

    invoke-virtual {p2}, Lcom/helpshift/support/Section;->getPublishId()Ljava/lang/String;

    move-result-object p2

    invoke-virtual {v0, v1, p2}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    const-string p2, "withTagsMatching"

    .line 75
    invoke-virtual {p0}, Lcom/helpshift/support/compositions/FaqFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v1

    const-string v3, "withTagsMatching"

    invoke-virtual {v1, v3}, Landroid/os/Bundle;->getSerializable(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object v1

    invoke-virtual {v0, p2, v1}, Landroid/os/Bundle;->putSerializable(Ljava/lang/String;Ljava/io/Serializable;)V

    .line 77
    invoke-static {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->newInstance(Landroid/os/Bundle;)Lcom/helpshift/support/fragments/QuestionListFragment;

    move-result-object v5

    .line 79
    :try_start_4b
    invoke-virtual {p1}, Lcom/helpshift/support/compositions/FaqFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v3

    sget v4, Lcom/helpshift/R$id;->faq_fragment_container:I

    const/4 v6, 0x0

    const/4 v7, 0x0

    const/4 v8, 0x0

    iget-boolean v9, p0, Lcom/helpshift/support/compositions/FaqFragment;->isDataUpdatePending:Z

    invoke-static/range {v3 .. v9}, Lcom/helpshift/support/util/FragmentUtil;->startFragment(Landroid/support/v4/app/FragmentManager;ILandroid/support/v4/app/Fragment;Ljava/lang/String;Ljava/lang/String;ZZ)V

    .line 86
    iput-boolean v2, p0, Lcom/helpshift/support/compositions/FaqFragment;->isDataUpdatePending:Z
    :try_end_5b
    .catch Ljava/lang/IllegalStateException; {:try_start_4b .. :try_end_5b} :catch_89

    goto :goto_89

    .line 98
    :cond_5c
    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v1, "sections"

    .line 99
    invoke-virtual {v0, v1, p2}, Landroid/os/Bundle;->putParcelableArrayList(Ljava/lang/String;Ljava/util/ArrayList;)V

    const-string p2, "withTagsMatching"

    .line 100
    invoke-virtual {p0}, Lcom/helpshift/support/compositions/FaqFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v1

    const-string v3, "withTagsMatching"

    invoke-virtual {v1, v3}, Landroid/os/Bundle;->getSerializable(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object v1

    invoke-virtual {v0, p2, v1}, Landroid/os/Bundle;->putSerializable(Ljava/lang/String;Ljava/io/Serializable;)V

    .line 102
    invoke-static {v0}, Lcom/helpshift/support/fragments/SectionListFragment;->newInstance(Landroid/os/Bundle;)Lcom/helpshift/support/fragments/SectionListFragment;

    move-result-object v5

    .line 104
    :try_start_79
    invoke-virtual {p1}, Lcom/helpshift/support/compositions/FaqFragment;->getRetainedChildFragmentManager()Landroid/support/v4/app/FragmentManager;

    move-result-object v3

    sget v4, Lcom/helpshift/R$id;->faq_fragment_container:I

    const/4 v6, 0x0

    const/4 v7, 0x0

    const/4 v8, 0x0

    iget-boolean v9, p0, Lcom/helpshift/support/compositions/FaqFragment;->isDataUpdatePending:Z

    invoke-static/range {v3 .. v9}, Lcom/helpshift/support/util/FragmentUtil;->startFragment(Landroid/support/v4/app/FragmentManager;ILandroid/support/v4/app/Fragment;Ljava/lang/String;Ljava/lang/String;ZZ)V

    .line 111
    iput-boolean v2, p0, Lcom/helpshift/support/compositions/FaqFragment;->isDataUpdatePending:Z
    :try_end_89
    .catch Ljava/lang/IllegalStateException; {:try_start_79 .. :try_end_89} :catch_89

    :catch_89
    :goto_89
    return-void
.end method

###### Class com.helpshift.support.compositions.FaqFragment.Failure (com.helpshift.support.compositions.FaqFragment$Failure)
.class Lcom/helpshift/support/compositions/FaqFragment$Failure;
.super Landroid/os/Handler;
.source "FaqFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/compositions/FaqFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "Failure"
.end annotation


# instance fields
.field private final faqFragmentWeakReference:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Lcom/helpshift/support/compositions/FaqFragment;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>(Lcom/helpshift/support/compositions/FaqFragment;)V
    .registers 3

    .line 286
    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    .line 287
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/helpshift/support/compositions/FaqFragment$Failure;->faqFragmentWeakReference:Ljava/lang/ref/WeakReference;

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 6

    .line 292
    iget-object v0, p0, Lcom/helpshift/support/compositions/FaqFragment$Failure;->faqFragmentWeakReference:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/compositions/FaqFragment;

    if-eqz v0, :cond_43

    .line 293
    invoke-virtual {v0}, Lcom/helpshift/support/compositions/FaqFragment;->getHost()Ljava/lang/Object;

    move-result-object v1

    if-eqz v1, :cond_43

    invoke-virtual {v0}, Lcom/helpshift/support/compositions/FaqFragment;->isDetached()Z

    move-result v1

    if-eqz v1, :cond_17

    goto :goto_43

    :cond_17
    const/4 v1, 0x0

    .line 298
    iget v2, p1, Landroid/os/Message;->what:I

    .line 299
    iget-object v3, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    instance-of v3, v3, Lcom/helpshift/common/exception/ExceptionType;

    if-eqz v3, :cond_25

    .line 300
    iget-object p1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    move-object v1, p1

    check-cast v1, Lcom/helpshift/common/exception/ExceptionType;

    .line 303
    :cond_25
    iget p1, v0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    if-nez p1, :cond_3e

    .line 304
    sget p1, Lcom/helpshift/support/constants/GetSectionsCallBackStatus;->API_FAILURE_CONTENT_UNCHANGED:I

    if-ne v2, p1, :cond_32

    const/4 p1, 0x2

    .line 305
    invoke-virtual {v0, p1}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    goto :goto_42

    :cond_32
    const/4 p1, 0x3

    .line 308
    invoke-virtual {v0, p1}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    .line 311
    invoke-virtual {v0}, Lcom/helpshift/support/compositions/FaqFragment;->getView()Landroid/view/View;

    move-result-object p1

    invoke-static {v1, p1}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Lcom/helpshift/common/exception/ExceptionType;Landroid/view/View;)V

    goto :goto_42

    :cond_3e
    const/4 p1, 0x1

    .line 316
    invoke-virtual {v0, p1}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    :goto_42
    return-void

    :cond_43
    :goto_43
    return-void
.end method

###### Class com.helpshift.support.compositions.FaqFragment.FaqLoadingStatus (com.helpshift.support.compositions.FaqFragment$FaqLoadingStatus)
.class public Lcom/helpshift/support/compositions/FaqFragment$FaqLoadingStatus;
.super Ljava/lang/Object;
.source "FaqFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/compositions/FaqFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "FaqLoadingStatus"
.end annotation


# static fields
.field public static final ERROR:I = 0x3

.field public static final HIDE:I = 0x1

.field public static final IN_PROGRESS:I = 0x0

.field public static final NO_FAQS:I = 0x2


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 219
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

###### Class com.helpshift.support.compositions.FaqFragment.Success (com.helpshift.support.compositions.FaqFragment$Success)
.class Lcom/helpshift/support/compositions/FaqFragment$Success;
.super Landroid/os/Handler;
.source "FaqFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/compositions/FaqFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "Success"
.end annotation


# instance fields
.field private final faqFragmentWeakReference:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Lcom/helpshift/support/compositions/FaqFragment;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>(Lcom/helpshift/support/compositions/FaqFragment;)V
    .registers 3

    .line 230
    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    .line 231
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/helpshift/support/compositions/FaqFragment$Success;->faqFragmentWeakReference:Ljava/lang/ref/WeakReference;

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 7

    .line 236
    iget-object v0, p0, Lcom/helpshift/support/compositions/FaqFragment$Success;->faqFragmentWeakReference:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/compositions/FaqFragment;

    if-eqz v0, :cond_78

    .line 237
    invoke-virtual {v0}, Lcom/helpshift/support/compositions/FaqFragment;->getHost()Ljava/lang/Object;

    move-result-object v1

    if-eqz v1, :cond_78

    invoke-virtual {v0}, Lcom/helpshift/support/compositions/FaqFragment;->isDetached()Z

    move-result v1

    if-eqz v1, :cond_17

    goto :goto_78

    .line 242
    :cond_17
    iget-object v1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast v1, Ljava/util/ArrayList;

    .line 243
    iget p1, p1, Landroid/os/Message;->what:I

    if-eqz v1, :cond_29

    .line 245
    invoke-virtual {v0, v1}, Lcom/helpshift/support/compositions/FaqFragment;->removeEmptySections(Ljava/util/ArrayList;)Ljava/util/ArrayList;

    move-result-object v1

    .line 246
    invoke-virtual {v1}, Ljava/util/ArrayList;->size()I

    move-result v2

    iput v2, v0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    .line 249
    :cond_29
    sget v2, Lcom/helpshift/support/constants/GetSectionsCallBackStatus;->DATABASE_SUCCESS:I

    const/4 v3, 0x1

    if-ne p1, v2, :cond_39

    .line 250
    iget p1, v0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    if-eqz p1, :cond_5a

    .line 252
    invoke-virtual {v0, v3}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    .line 253
    invoke-virtual {v0, v0, v1}, Lcom/helpshift/support/compositions/FaqFragment;->updateFragment(Lcom/helpshift/support/compositions/FaqFragment;Ljava/util/ArrayList;)V

    goto :goto_5a

    .line 257
    :cond_39
    sget v2, Lcom/helpshift/support/constants/GetSectionsCallBackStatus;->API_SUCCESS_NEW_DATA:I

    const/4 v4, 0x2

    if-ne p1, v2, :cond_4f

    .line 258
    iget p1, v0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    if-nez p1, :cond_46

    .line 260
    invoke-virtual {v0, v4}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    goto :goto_5a

    .line 265
    :cond_46
    iput-boolean v3, v0, Lcom/helpshift/support/compositions/FaqFragment;->isDataUpdatePending:Z

    .line 266
    invoke-virtual {v0, v3}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    .line 267
    invoke-virtual {v0, v0, v1}, Lcom/helpshift/support/compositions/FaqFragment;->updateFragment(Lcom/helpshift/support/compositions/FaqFragment;Ljava/util/ArrayList;)V

    goto :goto_5a

    .line 271
    :cond_4f
    sget v1, Lcom/helpshift/support/constants/GetSectionsCallBackStatus;->API_SUCCESS_NO_NEW_DATA:I

    if-ne p1, v1, :cond_5a

    .line 272
    iget p1, v0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    if-nez p1, :cond_5a

    .line 274
    invoke-virtual {v0, v4}, Lcom/helpshift/support/compositions/FaqFragment;->updateFaqLoadingUI(I)V

    :cond_5a
    :goto_5a
    const-string p1, "Helpshift_FaqFragment"

    .line 278
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "Faq loaded with "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget v0, v0, Lcom/helpshift/support/compositions/FaqFragment;->sectionsSize:I

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    const-string v0, " sections"

    invoke-virtual {v1, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v0

    invoke-static {p1, v0}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    return-void

    :cond_78
    :goto_78
    return-void
.end method
