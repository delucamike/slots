###### Class com.helpshift.support.fragments.QuestionListFragment (com.helpshift.support.fragments.QuestionListFragment)
.class public Lcom/helpshift/support/fragments/QuestionListFragment;
.super Lcom/helpshift/support/fragments/MainFragment;
.source "QuestionListFragment.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/fragments/QuestionListFragment$SectionFailureHandler;,
        Lcom/helpshift/support/fragments/QuestionListFragment$SectionSuccessHandler;
    }
.end annotation


# static fields
.field private static final TAG:Ljava/lang/String; = "Helpshift_QstnListFrag"


# instance fields
.field private data:Lcom/helpshift/support/HSApiData;

.field private eventSent:Z

.field private faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

.field private isConfigurationChanged:Z

.field private onQuestionClickedListener:Landroid/view/View$OnClickListener;

.field private questionList:Landroid/support/v7/widget/RecyclerView;

.field private sectionId:Ljava/lang/String;

.field private sectionTitle:Ljava/lang/String;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 39
    invoke-direct {p0}, Lcom/helpshift/support/fragments/MainFragment;-><init>()V

    const/4 v0, 0x0

    .line 48
    iput-boolean v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->eventSent:Z

    .line 49
    iput-boolean v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->isConfigurationChanged:Z

    return-void
.end method

.method static synthetic access$000(Lcom/helpshift/support/fragments/QuestionListFragment;)Landroid/support/v7/widget/RecyclerView;
    .registers 1

    .line 39
    iget-object p0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->questionList:Landroid/support/v7/widget/RecyclerView;

    return-object p0
.end method

.method private getSectionId(Ljava/lang/String;)V
    .registers 3

    .line 126
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->data:Lcom/helpshift/support/HSApiData;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/HSApiData;->getSection(Ljava/lang/String;)Lcom/helpshift/support/Section;

    move-result-object p1

    if-eqz p1, :cond_e

    .line 128
    invoke-virtual {p1}, Lcom/helpshift/support/Section;->getSectionId()Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionId:Ljava/lang/String;

    :cond_e
    return-void
.end method

.method private getSectionTitle(Ljava/lang/String;)Ljava/lang/String;
    .registers 3

    .line 118
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->data:Lcom/helpshift/support/HSApiData;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/HSApiData;->getSection(Ljava/lang/String;)Lcom/helpshift/support/Section;

    move-result-object p1

    if-eqz p1, :cond_d

    .line 120
    invoke-virtual {p1}, Lcom/helpshift/support/Section;->getTitle()Ljava/lang/String;

    move-result-object p1

    return-object p1

    :cond_d
    const/4 p1, 0x0

    return-object p1
.end method

.method public static newInstance(Landroid/os/Bundle;)Lcom/helpshift/support/fragments/QuestionListFragment;
    .registers 2

    .line 52
    new-instance v0, Lcom/helpshift/support/fragments/QuestionListFragment;

    invoke-direct {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;-><init>()V

    .line 53
    invoke-virtual {v0, p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->setArguments(Landroid/os/Bundle;)V

    return-object v0
.end method

.method private pushAnalyticEvent()V
    .registers 4

    .line 220
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getUserVisibleHint()Z

    move-result v0

    if-eqz v0, :cond_28

    iget-boolean v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->eventSent:Z

    if-nez v0, :cond_28

    iget-boolean v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->isConfigurationChanged:Z

    if-nez v0, :cond_28

    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionId:Ljava/lang/String;

    .line 223
    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_28

    .line 224
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v0

    invoke-interface {v0}, Lcom/helpshift/CoreApi;->getAnalyticsEventDM()Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;

    move-result-object v0

    sget-object v1, Lcom/helpshift/analytics/AnalyticsEventType;->BROWSED_FAQ_LIST:Lcom/helpshift/analytics/AnalyticsEventType;

    iget-object v2, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionId:Ljava/lang/String;

    invoke-virtual {v0, v1, v2}, Lcom/helpshift/analytics/domainmodel/AnalyticsEventDM;->pushEvent(Lcom/helpshift/analytics/AnalyticsEventType;Ljava/lang/String;)V

    const/4 v0, 0x1

    .line 225
    iput-boolean v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->eventSent:Z

    :cond_28
    return-void
.end method


# virtual methods
.method public getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;
    .registers 2

    .line 58
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/contracts/FaqFlowViewParent;

    invoke-interface {v0}, Lcom/helpshift/support/contracts/FaqFlowViewParent;->getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;

    move-result-object v0

    return-object v0
.end method

.method public onAttach(Landroid/content/Context;)V
    .registers 3

    .line 63
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onAttach(Landroid/content/Context;)V

    .line 64
    new-instance v0, Lcom/helpshift/support/HSApiData;

    invoke-direct {v0, p1}, Lcom/helpshift/support/HSApiData;-><init>(Landroid/content/Context;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->data:Lcom/helpshift/support/HSApiData;

    .line 65
    sget p1, Lcom/helpshift/R$string;->hs__help_header:I

    invoke-virtual {p0, p1}, Lcom/helpshift/support/fragments/QuestionListFragment;->getString(I)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionTitle:Ljava/lang/String;

    return-void
.end method

.method public onCreate(Landroid/os/Bundle;)V
    .registers 3

    .line 140
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onCreate(Landroid/os/Bundle;)V

    .line 141
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    if-eqz p1, :cond_13

    const-string v0, "withTagsMatching"

    .line 143
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getSerializable(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object p1

    check-cast p1, Lcom/helpshift/support/FaqTagFilter;

    iput-object p1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    :cond_13
    return-void
.end method

.method public onCreateView(Landroid/view/LayoutInflater;Landroid/view/ViewGroup;Landroid/os/Bundle;)Landroid/view/View;
    .registers 5
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .line 150
    sget p3, Lcom/helpshift/R$layout;->hs__question_list_fragment:I

    const/4 v0, 0x0

    invoke-virtual {p1, p3, p2, v0}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    return-object p1
.end method

.method public onDestroyView()V
    .registers 3

    .line 211
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getView()Landroid/view/View;

    move-result-object v0

    invoke-static {v0}, Lcom/helpshift/support/util/SnackbarUtil;->hideSnackbar(Landroid/view/View;)V

    .line 214
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->questionList:Landroid/support/v7/widget/RecyclerView;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/support/v7/widget/RecyclerView;->setAdapter(Landroid/support/v7/widget/RecyclerView$Adapter;)V

    .line 215
    iput-object v1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->questionList:Landroid/support/v7/widget/RecyclerView;

    .line 216
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onDestroyView()V

    return-void
.end method

.method public onResume()V
    .registers 3

    .line 192
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onResume()V

    .line 196
    sget v0, Lcom/helpshift/R$string;->hs__help_header:I

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getString(I)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->setToolbarTitle(Ljava/lang/String;)V

    .line 197
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->isScreenLarge()Z

    move-result v0

    if-eqz v0, :cond_25

    .line 198
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionTitle:Ljava/lang/String;

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->setToolbarTitle(Ljava/lang/String;)V

    .line 201
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v0

    .line 202
    instance-of v1, v0, Lcom/helpshift/support/fragments/FaqFlowFragment;

    if-eqz v1, :cond_25

    .line 203
    check-cast v0, Lcom/helpshift/support/fragments/FaqFlowFragment;

    const/4 v1, 0x1

    invoke-virtual {v0, v1}, Lcom/helpshift/support/fragments/FaqFlowFragment;->showVerticalDivider(Z)V

    .line 206
    :cond_25
    invoke-direct {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->pushAnalyticEvent()V

    return-void
.end method

.method public onStart()V
    .registers 2

    .line 70
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onStart()V

    .line 71
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->isChangingConfigurations()Z

    move-result v0

    iput-boolean v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->isConfigurationChanged:Z

    const/4 v0, 0x0

    .line 72
    iput-boolean v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->eventSent:Z

    return-void
.end method

.method public onStop()V
    .registers 2

    .line 77
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->isScreenLarge()Z

    move-result v0

    if-eqz v0, :cond_f

    .line 78
    sget v0, Lcom/helpshift/R$string;->hs__help_header:I

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getString(I)Ljava/lang/String;

    move-result-object v0

    invoke-virtual {p0, v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->setToolbarTitle(Ljava/lang/String;)V

    .line 80
    :cond_f
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onStop()V

    return-void
.end method

.method public onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
    .registers 7
    .param p2    # Landroid/os/Bundle;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    .line 155
    invoke-super {p0, p1, p2}, Lcom/helpshift/support/fragments/MainFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V

    .line 157
    sget p2, Lcom/helpshift/R$id;->question_list:I

    invoke-virtual {p1, p2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    check-cast p2, Landroid/support/v7/widget/RecyclerView;

    iput-object p2, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->questionList:Landroid/support/v7/widget/RecyclerView;

    .line 158
    iget-object p2, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->questionList:Landroid/support/v7/widget/RecyclerView;

    new-instance v0, Landroid/support/v7/widget/LinearLayoutManager;

    invoke-virtual {p1}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-direct {v0, p1}, Landroid/support/v7/widget/LinearLayoutManager;-><init>(Landroid/content/Context;)V

    invoke-virtual {p2, v0}, Landroid/support/v7/widget/RecyclerView;->setLayoutManager(Landroid/support/v7/widget/RecyclerView$LayoutManager;)V

    .line 159
    new-instance p1, Lcom/helpshift/support/fragments/QuestionListFragment$1;

    invoke-direct {p1, p0}, Lcom/helpshift/support/fragments/QuestionListFragment$1;-><init>(Lcom/helpshift/support/fragments/QuestionListFragment;)V

    iput-object p1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->onQuestionClickedListener:Landroid/view/View$OnClickListener;

    .line 167
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    const-string p2, "sectionPublishId"

    invoke-virtual {p1, p2}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    .line 168
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->isScreenLarge()Z

    move-result p2

    if-eqz p2, :cond_3e

    .line 169
    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/QuestionListFragment;->getSectionTitle(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p2

    .line 170
    invoke-static {p2}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_3e

    .line 171
    iput-object p2, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionTitle:Ljava/lang/String;

    .line 175
    :cond_3e
    new-instance p2, Lcom/helpshift/support/fragments/QuestionListFragment$SectionSuccessHandler;

    invoke-direct {p2, p0}, Lcom/helpshift/support/fragments/QuestionListFragment$SectionSuccessHandler;-><init>(Lcom/helpshift/support/fragments/QuestionListFragment;)V

    .line 176
    new-instance v0, Lcom/helpshift/support/fragments/QuestionListFragment$SectionFailureHandler;

    invoke-direct {v0, p0}, Lcom/helpshift/support/fragments/QuestionListFragment$SectionFailureHandler;-><init>(Lcom/helpshift/support/fragments/QuestionListFragment;)V

    .line 178
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getArguments()Landroid/os/Bundle;

    move-result-object v1

    const-string v2, "support_mode"

    const/4 v3, 0x0

    invoke-virtual {v1, v2, v3}, Landroid/os/Bundle;->getInt(Ljava/lang/String;I)I

    move-result v1

    const/4 v2, 0x2

    if-eq v1, v2, :cond_5c

    .line 184
    iget-object v1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->data:Lcom/helpshift/support/HSApiData;

    invoke-virtual {v1, p1, p2, v0}, Lcom/helpshift/support/HSApiData;->getSectionSync(Ljava/lang/String;Landroid/os/Handler;Landroid/os/Handler;)V

    goto :goto_63

    .line 181
    :cond_5c
    iget-object v1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->data:Lcom/helpshift/support/HSApiData;

    iget-object v2, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v1, p1, p2, v0, v2}, Lcom/helpshift/support/HSApiData;->getSection(Ljava/lang/String;Landroid/os/Handler;Landroid/os/Handler;Lcom/helpshift/support/FaqTagFilter;)V

    :goto_63
    const-string p1, "Helpshift_QstnListFrag"

    .line 187
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v0, "FAQ section loaded : Name : "

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionTitle:Ljava/lang/String;

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-static {p1, p2}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public setUserVisibleHint(Z)V
    .registers 2

    .line 134
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->setUserVisibleHint(Z)V

    .line 135
    invoke-direct {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->pushAnalyticEvent()V

    return-void
.end method

.method public shouldRefreshMenu()Z
    .registers 2

    .line 85
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v0

    instance-of v0, v0, Lcom/helpshift/support/fragments/FaqFlowFragment;

    return v0
.end method

.method updateSectionData(Lcom/helpshift/support/Section;)V
    .registers 5

    .line 90
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->questionList:Landroid/support/v7/widget/RecyclerView;

    if-nez v0, :cond_5

    return-void

    .line 97
    :cond_5
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->data:Lcom/helpshift/support/HSApiData;

    invoke-virtual {p1}, Lcom/helpshift/support/Section;->getPublishId()Ljava/lang/String;

    move-result-object p1

    iget-object v1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v0, p1, v1}, Lcom/helpshift/support/HSApiData;->getFaqsForSection(Ljava/lang/String;Lcom/helpshift/support/FaqTagFilter;)Ljava/util/ArrayList;

    move-result-object p1

    if-eqz p1, :cond_48

    .line 98
    invoke-interface {p1}, Ljava/util/List;->isEmpty()Z

    move-result v0

    if-eqz v0, :cond_1a

    goto :goto_48

    .line 104
    :cond_1a
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->questionList:Landroid/support/v7/widget/RecyclerView;

    new-instance v1, Lcom/helpshift/support/adapters/QuestionListAdapter;

    iget-object v2, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->onQuestionClickedListener:Landroid/view/View$OnClickListener;

    invoke-direct {v1, p1, v2}, Lcom/helpshift/support/adapters/QuestionListAdapter;-><init>(Ljava/util/List;Landroid/view/View$OnClickListener;)V

    invoke-virtual {v0, v1}, Landroid/support/v7/widget/RecyclerView;->setAdapter(Landroid/support/v7/widget/RecyclerView$Adapter;)V

    .line 105
    invoke-static {p0}, Lcom/helpshift/support/util/FragmentUtil;->getSupportFragment(Landroid/support/v4/app/Fragment;)Lcom/helpshift/support/fragments/SupportFragment;

    move-result-object p1

    if-eqz p1, :cond_2f

    .line 107
    invoke-virtual {p1}, Lcom/helpshift/support/fragments/SupportFragment;->onFaqsLoaded()V

    .line 110
    :cond_2f
    iget-object p1, p0, Lcom/helpshift/support/fragments/QuestionListFragment;->sectionId:Ljava/lang/String;

    invoke-static {p1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result p1

    if-eqz p1, :cond_44

    .line 111
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    const-string v0, "sectionPublishId"

    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    invoke-direct {p0, p1}, Lcom/helpshift/support/fragments/QuestionListFragment;->getSectionId(Ljava/lang/String;)V

    .line 113
    :cond_44
    invoke-direct {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->pushAnalyticEvent()V

    goto :goto_57

    .line 99
    :cond_48
    :goto_48
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->isDetached()Z

    move-result p1

    if-nez p1, :cond_57

    const/16 p1, 0x67

    .line 100
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getView()Landroid/view/View;

    move-result-object v0

    invoke-static {p1, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showErrorSnackbar(ILandroid/view/View;)V

    :cond_57
    :goto_57
    return-void
.end method

###### Class com.helpshift.support.fragments.QuestionListFragment.AnonymousClass1 (com.helpshift.support.fragments.QuestionListFragment$1)
.class Lcom/helpshift/support/fragments/QuestionListFragment$1;
.super Ljava/lang/Object;
.source "QuestionListFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/fragments/QuestionListFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/fragments/QuestionListFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/fragments/QuestionListFragment;)V
    .registers 2

    .line 159
    iput-object p1, p0, Lcom/helpshift/support/fragments/QuestionListFragment$1;->this$0:Lcom/helpshift/support/fragments/QuestionListFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 4

    .line 162
    invoke-virtual {p1}, Landroid/view/View;->getTag()Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Ljava/lang/String;

    .line 163
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment$1;->this$0:Lcom/helpshift/support/fragments/QuestionListFragment;

    invoke-virtual {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;

    move-result-object v0

    const/4 v1, 0x0

    invoke-interface {v0, p1, v1}, Lcom/helpshift/support/contracts/FaqFragmentListener;->onQuestionSelected(Ljava/lang/String;Ljava/util/ArrayList;)V

    return-void
.end method

###### Class com.helpshift.support.fragments.QuestionListFragment.SectionFailureHandler (com.helpshift.support.fragments.QuestionListFragment$SectionFailureHandler)
.class Lcom/helpshift/support/fragments/QuestionListFragment$SectionFailureHandler;
.super Landroid/os/Handler;
.source "QuestionListFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/fragments/QuestionListFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "SectionFailureHandler"
.end annotation


# instance fields
.field private final questionListFragmentWeakReference:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Lcom/helpshift/support/fragments/QuestionListFragment;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>(Lcom/helpshift/support/fragments/QuestionListFragment;)V
    .registers 3

    .line 261
    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    .line 262
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment$SectionFailureHandler;->questionListFragmentWeakReference:Ljava/lang/ref/WeakReference;

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 5

    .line 267
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment$SectionFailureHandler;->questionListFragmentWeakReference:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/fragments/QuestionListFragment;

    if-eqz v0, :cond_4d

    .line 268
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->isDetached()Z

    move-result v1

    if-eqz v1, :cond_11

    goto :goto_4d

    .line 271
    :cond_11
    invoke-static {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->access$000(Lcom/helpshift/support/fragments/QuestionListFragment;)Landroid/support/v7/widget/RecyclerView;

    move-result-object v1

    if-eqz v1, :cond_27

    .line 272
    invoke-virtual {v1}, Landroid/support/v7/widget/RecyclerView;->getAdapter()Landroid/support/v7/widget/RecyclerView$Adapter;

    move-result-object v2

    if-eqz v2, :cond_27

    .line 273
    invoke-virtual {v1}, Landroid/support/v7/widget/RecyclerView;->getAdapter()Landroid/support/v7/widget/RecyclerView$Adapter;

    move-result-object v1

    invoke-virtual {v1}, Landroid/support/v7/widget/RecyclerView$Adapter;->getItemCount()I

    move-result v1

    if-nez v1, :cond_4c

    :cond_27
    const/4 v1, 0x0

    .line 275
    iget-object v2, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    instance-of v2, v2, Lcom/helpshift/common/exception/ExceptionType;

    if-eqz v2, :cond_32

    .line 276
    iget-object v1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast v1, Lcom/helpshift/common/exception/ExceptionType;

    :cond_32
    if-eqz v1, :cond_43

    .line 278
    iget p1, p1, Landroid/os/Message;->what:I

    sget v2, Lcom/helpshift/support/constants/GetSectionsCallBackStatus;->API_FAILURE_CONTENT_UNCHANGED:I

    if-ne p1, v2, :cond_3b

    goto :goto_43

    .line 282
    :cond_3b
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getView()Landroid/view/View;

    move-result-object p1

    invoke-static {v1, p1}, Lcom/helpshift/support/util/SnackbarUtil;->showSnackbar(Lcom/helpshift/common/exception/ExceptionType;Landroid/view/View;)V

    goto :goto_4c

    :cond_43
    :goto_43
    const/16 p1, 0x67

    .line 279
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getView()Landroid/view/View;

    move-result-object v0

    invoke-static {p1, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showErrorSnackbar(ILandroid/view/View;)V

    :cond_4c
    :goto_4c
    return-void

    :cond_4d
    :goto_4d
    return-void
.end method

###### Class com.helpshift.support.fragments.QuestionListFragment.SectionSuccessHandler (com.helpshift.support.fragments.QuestionListFragment$SectionSuccessHandler)
.class Lcom/helpshift/support/fragments/QuestionListFragment$SectionSuccessHandler;
.super Landroid/os/Handler;
.source "QuestionListFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/fragments/QuestionListFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0xa
    name = "SectionSuccessHandler"
.end annotation


# instance fields
.field private final questionListFragmentWeakReference:Ljava/lang/ref/WeakReference;
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "Ljava/lang/ref/WeakReference<",
            "Lcom/helpshift/support/fragments/QuestionListFragment;",
            ">;"
        }
    .end annotation
.end field


# direct methods
.method public constructor <init>(Lcom/helpshift/support/fragments/QuestionListFragment;)V
    .registers 3

    .line 232
    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    .line 233
    new-instance v0, Ljava/lang/ref/WeakReference;

    invoke-direct {v0, p1}, Ljava/lang/ref/WeakReference;-><init>(Ljava/lang/Object;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment$SectionSuccessHandler;->questionListFragmentWeakReference:Ljava/lang/ref/WeakReference;

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 5

    .line 238
    iget-object v0, p0, Lcom/helpshift/support/fragments/QuestionListFragment$SectionSuccessHandler;->questionListFragmentWeakReference:Ljava/lang/ref/WeakReference;

    invoke-virtual {v0}, Ljava/lang/ref/WeakReference;->get()Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/fragments/QuestionListFragment;

    if-eqz v0, :cond_57

    .line 239
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->isDetached()Z

    move-result v1

    if-eqz v1, :cond_11

    goto :goto_57

    .line 243
    :cond_11
    iget-object v1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    if-eqz v1, :cond_37

    .line 244
    iget-object p1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast p1, Lcom/helpshift/support/Section;

    .line 245
    invoke-virtual {v0, p1}, Lcom/helpshift/support/fragments/QuestionListFragment;->updateSectionData(Lcom/helpshift/support/Section;)V

    const-string v0, "Helpshift_QstnListFrag"

    .line 246
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "FAQ section loaded : SectionSuccessHandler : "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Lcom/helpshift/support/Section;->getTitle()Ljava/lang/String;

    move-result-object p1

    invoke-virtual {v1, p1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-static {v0, p1}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    goto :goto_56

    .line 249
    :cond_37
    invoke-static {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->access$000(Lcom/helpshift/support/fragments/QuestionListFragment;)Landroid/support/v7/widget/RecyclerView;

    move-result-object p1

    if-eqz p1, :cond_4d

    .line 250
    invoke-virtual {p1}, Landroid/support/v7/widget/RecyclerView;->getAdapter()Landroid/support/v7/widget/RecyclerView$Adapter;

    move-result-object v1

    if-eqz v1, :cond_4d

    .line 251
    invoke-virtual {p1}, Landroid/support/v7/widget/RecyclerView;->getAdapter()Landroid/support/v7/widget/RecyclerView$Adapter;

    move-result-object p1

    invoke-virtual {p1}, Landroid/support/v7/widget/RecyclerView$Adapter;->getItemCount()I

    move-result p1

    if-nez p1, :cond_56

    :cond_4d
    const/16 p1, 0x67

    .line 252
    invoke-virtual {v0}, Lcom/helpshift/support/fragments/QuestionListFragment;->getView()Landroid/view/View;

    move-result-object v0

    invoke-static {p1, v0}, Lcom/helpshift/support/util/SnackbarUtil;->showErrorSnackbar(ILandroid/view/View;)V

    :cond_56
    :goto_56
    return-void

    :cond_57
    :goto_57
    return-void
.end method
