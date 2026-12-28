###### Class com.helpshift.support.fragments.SearchFragment (com.helpshift.support.fragments.SearchFragment)
.class public Lcom/helpshift/support/fragments/SearchFragment;
.super Lcom/helpshift/support/fragments/MainFragment;
.source "SearchFragment.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;
    }
.end annotation


# static fields
.field private static final KEY_SEARCH_QUERY:Ljava/lang/String; = "key_search_query"

.field public static final TAG:Ljava/lang/String; = "Helpshift_SearchFrag"


# instance fields
.field currentQuery:Ljava/lang/String;

.field data:Lcom/helpshift/support/HSApiData;

.field faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

.field private onContactUsClickedListener:Landroid/view/View$OnClickListener;

.field private onQuestionClickedListener:Landroid/view/View$OnClickListener;

.field searchList:Landroid/support/v7/widget/RecyclerView;

.field private final searchResultSuccessHandler:Landroid/os/Handler;

.field private sectionId:Ljava/lang/String;


# direct methods
.method public constructor <init>()V
    .registers 2

    .line 32
    invoke-direct {p0}, Lcom/helpshift/support/fragments/MainFragment;-><init>()V

    .line 43
    new-instance v0, Lcom/helpshift/support/fragments/SearchFragment$1;

    invoke-direct {v0, p0}, Lcom/helpshift/support/fragments/SearchFragment$1;-><init>(Lcom/helpshift/support/fragments/SearchFragment;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchResultSuccessHandler:Landroid/os/Handler;

    return-void
.end method

.method public static newInstance(Landroid/os/Bundle;)Lcom/helpshift/support/fragments/SearchFragment;
    .registers 2

    .line 64
    new-instance v0, Lcom/helpshift/support/fragments/SearchFragment;

    invoke-direct {v0}, Lcom/helpshift/support/fragments/SearchFragment;-><init>()V

    .line 65
    invoke-virtual {v0, p0}, Lcom/helpshift/support/fragments/SearchFragment;->setArguments(Landroid/os/Bundle;)V

    return-object v0
.end method


# virtual methods
.method public getCurrentQuery()Ljava/lang/String;
    .registers 2

    .line 74
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    return-object v0
.end method

.method public getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;
    .registers 2

    .line 70
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SearchFragment;->getParentFragment()Landroid/support/v4/app/Fragment;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/contracts/FaqFlowViewParent;

    invoke-interface {v0}, Lcom/helpshift/support/contracts/FaqFlowViewParent;->getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;

    move-result-object v0

    return-object v0
.end method

.method public getNumberOfSearchResults()I
    .registers 3

    .line 175
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    if-eqz v0, :cond_18

    .line 177
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    invoke-virtual {v0}, Landroid/support/v7/widget/RecyclerView;->getAdapter()Landroid/support/v7/widget/RecyclerView$Adapter;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/adapters/SearchListAdapter;

    if-eqz v0, :cond_18

    .line 179
    invoke-virtual {v0}, Lcom/helpshift/support/adapters/SearchListAdapter;->getItemCount()I

    move-result v1

    invoke-virtual {v0}, Lcom/helpshift/support/adapters/SearchListAdapter;->getFooterCount()I

    move-result v0

    sub-int/2addr v1, v0

    goto :goto_19

    :cond_18
    const/4 v1, -0x1

    :goto_19
    return v1
.end method

.method public onAttach(Landroid/content/Context;)V
    .registers 3

    .line 123
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onAttach(Landroid/content/Context;)V

    .line 124
    new-instance v0, Lcom/helpshift/support/HSApiData;

    invoke-direct {v0, p1}, Lcom/helpshift/support/HSApiData;-><init>(Landroid/content/Context;)V

    iput-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->data:Lcom/helpshift/support/HSApiData;

    .line 125
    iget-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment;->data:Lcom/helpshift/support/HSApiData;

    invoke-virtual {p1}, Lcom/helpshift/support/HSApiData;->loadIndex()V

    return-void
.end method

.method public onCreate(Landroid/os/Bundle;)V
    .registers 3

    .line 79
    invoke-super {p0, p1}, Lcom/helpshift/support/fragments/MainFragment;->onCreate(Landroid/os/Bundle;)V

    .line 80
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SearchFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    if-eqz p1, :cond_13

    const-string v0, "withTagsMatching"

    .line 82
    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getSerializable(Ljava/lang/String;)Ljava/io/Serializable;

    move-result-object p1

    check-cast p1, Lcom/helpshift/support/FaqTagFilter;

    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    :cond_13
    return-void
.end method

.method public onCreateView(Landroid/view/LayoutInflater;Landroid/view/ViewGroup;Landroid/os/Bundle;)Landroid/view/View;
    .registers 5
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation

    .line 89
    sget p3, Lcom/helpshift/R$layout;->hs__search_fragment:I

    const/4 v0, 0x0

    invoke-virtual {p1, p3, p2, v0}, Landroid/view/LayoutInflater;->inflate(ILandroid/view/ViewGroup;Z)Landroid/view/View;

    move-result-object p1

    return-object p1
.end method

.method public onDestroyView()V
    .registers 3

    .line 132
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    const/4 v1, 0x0

    invoke-virtual {v0, v1}, Landroid/support/v7/widget/RecyclerView;->setAdapter(Landroid/support/v7/widget/RecyclerView$Adapter;)V

    .line 133
    iput-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    .line 134
    invoke-super {p0}, Lcom/helpshift/support/fragments/MainFragment;->onDestroyView()V

    return-void
.end method

.method public onQuery(Ljava/lang/String;Ljava/lang/String;)V
    .registers 10

    .line 144
    iput-object p2, p0, Lcom/helpshift/support/fragments/SearchFragment;->sectionId:Ljava/lang/String;

    .line 146
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    if-nez v0, :cond_7

    return-void

    :cond_7
    const/4 v0, 0x0

    .line 152
    invoke-static {}, Lcom/helpshift/util/HelpshiftContext;->getCoreApi()Lcom/helpshift/CoreApi;

    move-result-object v1

    invoke-interface {v1}, Lcom/helpshift/CoreApi;->getSDKConfigurationDM()Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;

    move-result-object v1

    const-string v2, "sdkLanguage"

    invoke-virtual {v1, v2}, Lcom/helpshift/configuration/domainmodel/SDKConfigurationDM;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v1

    .line 153
    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v2

    if-eqz v2, :cond_24

    .line 154
    invoke-static {}, Ljava/util/Locale;->getDefault()Ljava/util/Locale;

    move-result-object v1

    invoke-virtual {v1}, Ljava/util/Locale;->getLanguage()Ljava/lang/String;

    move-result-object v1

    :cond_24
    const-string v2, "zh"

    .line 156
    invoke-virtual {v1, v2}, Ljava/lang/String;->startsWith(Ljava/lang/String;)Z

    move-result v2

    if-nez v2, :cond_3f

    const-string v2, "ja"

    invoke-virtual {v1, v2}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v2

    if-nez v2, :cond_3f

    const-string v2, "ko"

    invoke-virtual {v1, v2}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v1

    if-eqz v1, :cond_3d

    goto :goto_3f

    :cond_3d
    const/4 v4, 0x0

    goto :goto_41

    :cond_3f
    :goto_3f
    const/4 v0, 0x1

    const/4 v4, 0x1

    :goto_41
    if-nez p1, :cond_47

    const-string p1, ""

    :goto_45
    move-object v3, p1

    goto :goto_4c

    .line 164
    :cond_47
    invoke-virtual {p1}, Ljava/lang/String;->trim()Ljava/lang/String;

    move-result-object p1

    goto :goto_45

    .line 166
    :goto_4c
    iput-object v3, p0, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    .line 167
    new-instance p1, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;

    iget-object v6, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchResultSuccessHandler:Landroid/os/Handler;

    move-object v1, p1

    move-object v2, p0

    move-object v5, p2

    invoke-direct/range {v1 .. v6}, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;-><init>(Lcom/helpshift/support/fragments/SearchFragment;Ljava/lang/String;ZLjava/lang/String;Landroid/os/Handler;)V

    .line 168
    new-instance p2, Ljava/lang/Thread;

    const-string v0, "HS-search-query"

    invoke-direct {p2, p1, v0}, Ljava/lang/Thread;-><init>(Ljava/lang/Runnable;Ljava/lang/String;)V

    .line 169
    invoke-virtual {p2}, Ljava/lang/Thread;->start()V

    const-string p1, "Helpshift_SearchFrag"

    .line 170
    new-instance p2, Ljava/lang/StringBuilder;

    invoke-direct {p2}, Ljava/lang/StringBuilder;-><init>()V

    const-string v0, "Performing search : Query : "

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    invoke-virtual {p2, v0}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p2}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p2

    invoke-static {p1, p2}, Lcom/helpshift/util/HSLogger;->d(Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
    .registers 4

    .line 94
    invoke-super {p0, p1, p2}, Lcom/helpshift/support/fragments/MainFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V

    .line 95
    sget p2, Lcom/helpshift/R$id;->search_list:I

    invoke-virtual {p1, p2}, Landroid/view/View;->findViewById(I)Landroid/view/View;

    move-result-object p2

    check-cast p2, Landroid/support/v7/widget/RecyclerView;

    iput-object p2, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    .line 96
    iget-object p2, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    new-instance v0, Landroid/support/v7/widget/LinearLayoutManager;

    invoke-virtual {p1}, Landroid/view/View;->getContext()Landroid/content/Context;

    move-result-object p1

    invoke-direct {v0, p1}, Landroid/support/v7/widget/LinearLayoutManager;-><init>(Landroid/content/Context;)V

    invoke-virtual {p2, v0}, Landroid/support/v7/widget/RecyclerView;->setLayoutManager(Landroid/support/v7/widget/RecyclerView$LayoutManager;)V

    .line 97
    new-instance p1, Lcom/helpshift/support/fragments/SearchFragment$2;

    invoke-direct {p1, p0}, Lcom/helpshift/support/fragments/SearchFragment$2;-><init>(Lcom/helpshift/support/fragments/SearchFragment;)V

    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment;->onQuestionClickedListener:Landroid/view/View$OnClickListener;

    .line 109
    new-instance p1, Lcom/helpshift/support/fragments/SearchFragment$3;

    invoke-direct {p1, p0}, Lcom/helpshift/support/fragments/SearchFragment$3;-><init>(Lcom/helpshift/support/fragments/SearchFragment;)V

    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment;->onContactUsClickedListener:Landroid/view/View$OnClickListener;

    .line 115
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SearchFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    if-eqz p1, :cond_3b

    .line 116
    invoke-virtual {p0}, Lcom/helpshift/support/fragments/SearchFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    const-string p2, "sectionPublishId"

    invoke-virtual {p1, p2}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object p1

    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment;->sectionId:Ljava/lang/String;

    .line 118
    :cond_3b
    iget-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    iget-object p2, p0, Lcom/helpshift/support/fragments/SearchFragment;->sectionId:Ljava/lang/String;

    invoke-virtual {p0, p1, p2}, Lcom/helpshift/support/fragments/SearchFragment;->onQuery(Ljava/lang/String;Ljava/lang/String;)V

    return-void
.end method

.method public shouldRefreshMenu()Z
    .registers 2

    const/4 v0, 0x1

    return v0
.end method

.method updateSearchResult(Ljava/util/List;)V
    .registers 8
    .param p1    # Ljava/util/List;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation system Ldalvik/annotation/Signature;
        value = {
            "(",
            "Ljava/util/List<",
            "Lcom/helpshift/support/Faq;",
            ">;)V"
        }
    .end annotation

    .line 187
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    if-nez v0, :cond_5

    return-void

    .line 192
    :cond_5
    new-instance v0, Lcom/helpshift/support/adapters/SearchListAdapter;

    iget-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    iget-object v2, p0, Lcom/helpshift/support/fragments/SearchFragment;->onQuestionClickedListener:Landroid/view/View$OnClickListener;

    iget-object v3, p0, Lcom/helpshift/support/fragments/SearchFragment;->onContactUsClickedListener:Landroid/view/View$OnClickListener;

    invoke-direct {v0, v1, p1, v2, v3}, Lcom/helpshift/support/adapters/SearchListAdapter;-><init>(Ljava/lang/String;Ljava/util/List;Landroid/view/View$OnClickListener;Landroid/view/View$OnClickListener;)V

    const/4 v1, 0x1

    .line 196
    invoke-virtual {v0, v1}, Lcom/helpshift/support/adapters/SearchListAdapter;->setHasStableIds(Z)V

    .line 197
    iget-object v2, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    invoke-virtual {v2}, Landroid/support/v7/widget/RecyclerView;->getAdapter()Landroid/support/v7/widget/RecyclerView$Adapter;

    move-result-object v2

    if-nez v2, :cond_22

    .line 198
    iget-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    invoke-virtual {p1, v0}, Landroid/support/v7/widget/RecyclerView;->setAdapter(Landroid/support/v7/widget/RecyclerView$Adapter;)V

    goto :goto_32

    .line 201
    :cond_22
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    new-instance v2, Lcom/helpshift/support/adapters/SearchListAdapter;

    iget-object v3, p0, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    iget-object v4, p0, Lcom/helpshift/support/fragments/SearchFragment;->onQuestionClickedListener:Landroid/view/View$OnClickListener;

    iget-object v5, p0, Lcom/helpshift/support/fragments/SearchFragment;->onContactUsClickedListener:Landroid/view/View$OnClickListener;

    invoke-direct {v2, v3, p1, v4, v5}, Lcom/helpshift/support/adapters/SearchListAdapter;-><init>(Ljava/lang/String;Ljava/util/List;Landroid/view/View$OnClickListener;Landroid/view/View$OnClickListener;)V

    invoke-virtual {v0, v2, v1}, Landroid/support/v7/widget/RecyclerView;->swapAdapter(Landroid/support/v7/widget/RecyclerView$Adapter;Z)V

    :goto_32
    return-void
.end method

###### Class com.helpshift.support.fragments.SearchFragment.AnonymousClass1 (com.helpshift.support.fragments.SearchFragment$1)
.class Lcom/helpshift/support/fragments/SearchFragment$1;
.super Landroid/os/Handler;
.source "SearchFragment.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/fragments/SearchFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/fragments/SearchFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/fragments/SearchFragment;)V
    .registers 2

    .line 43
    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment$1;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    invoke-direct {p0}, Landroid/os/Handler;-><init>()V

    return-void
.end method


# virtual methods
.method public handleMessage(Landroid/os/Message;)V
    .registers 4

    if-eqz p1, :cond_38

    .line 46
    invoke-virtual {p1}, Landroid/os/Message;->getData()Landroid/os/Bundle;

    move-result-object v0

    if-eqz v0, :cond_38

    iget-object v0, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    if-nez v0, :cond_d

    goto :goto_38

    .line 49
    :cond_d
    invoke-virtual {p1}, Landroid/os/Message;->getData()Landroid/os/Bundle;

    move-result-object v0

    const-string v1, "key_search_query"

    .line 50
    invoke-virtual {v0, v1}, Landroid/os/Bundle;->getString(Ljava/lang/String;)Ljava/lang/String;

    move-result-object v0

    .line 52
    iget-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment$1;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v1, v1, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    if-eqz v1, :cond_37

    iget-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment$1;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v1, v1, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    invoke-virtual {v1, v0}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_37

    .line 53
    iget-object p1, p1, Landroid/os/Message;->obj:Ljava/lang/Object;

    check-cast p1, Ljava/util/List;

    if-nez p1, :cond_32

    .line 55
    new-instance p1, Ljava/util/ArrayList;

    invoke-direct {p1}, Ljava/util/ArrayList;-><init>()V

    .line 57
    :cond_32
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$1;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/fragments/SearchFragment;->updateSearchResult(Ljava/util/List;)V

    :cond_37
    return-void

    :cond_38
    :goto_38
    return-void
.end method

###### Class com.helpshift.support.fragments.SearchFragment.AnonymousClass2 (com.helpshift.support.fragments.SearchFragment$2)
.class Lcom/helpshift/support/fragments/SearchFragment$2;
.super Ljava/lang/Object;
.source "SearchFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/fragments/SearchFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/fragments/SearchFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/fragments/SearchFragment;)V
    .registers 2

    .line 97
    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment$2;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 4

    .line 100
    invoke-virtual {p1}, Landroid/view/View;->getTag()Ljava/lang/Object;

    move-result-object p1

    check-cast p1, Ljava/lang/String;

    .line 102
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$2;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v0, v0, Lcom/helpshift/support/fragments/SearchFragment;->searchList:Landroid/support/v7/widget/RecyclerView;

    invoke-virtual {v0}, Landroid/support/v7/widget/RecyclerView;->getAdapter()Landroid/support/v7/widget/RecyclerView$Adapter;

    move-result-object v0

    check-cast v0, Lcom/helpshift/support/adapters/SearchListAdapter;

    invoke-virtual {v0, p1}, Lcom/helpshift/support/adapters/SearchListAdapter;->getFaq(Ljava/lang/String;)Lcom/helpshift/support/Faq;

    move-result-object v0

    if-eqz v0, :cond_19

    .line 104
    iget-object v0, v0, Lcom/helpshift/support/Faq;->searchTerms:Ljava/util/ArrayList;

    goto :goto_1a

    :cond_19
    const/4 v0, 0x0

    .line 106
    :goto_1a
    iget-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment$2;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    invoke-virtual {v1}, Lcom/helpshift/support/fragments/SearchFragment;->getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;

    move-result-object v1

    invoke-interface {v1, p1, v0}, Lcom/helpshift/support/contracts/FaqFragmentListener;->onQuestionSelected(Ljava/lang/String;Ljava/util/ArrayList;)V

    return-void
.end method

###### Class com.helpshift.support.fragments.SearchFragment.AnonymousClass3 (com.helpshift.support.fragments.SearchFragment$3)
.class Lcom/helpshift/support/fragments/SearchFragment$3;
.super Ljava/lang/Object;
.source "SearchFragment.java"

# interfaces
.implements Landroid/view/View$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/support/fragments/SearchFragment;->onViewCreated(Landroid/view/View;Landroid/os/Bundle;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/support/fragments/SearchFragment;


# direct methods
.method constructor <init>(Lcom/helpshift/support/fragments/SearchFragment;)V
    .registers 2

    .line 109
    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment$3;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/view/View;)V
    .registers 3

    .line 112
    iget-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment$3;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    invoke-virtual {p1}, Lcom/helpshift/support/fragments/SearchFragment;->getFaqFlowListener()Lcom/helpshift/support/contracts/FaqFragmentListener;

    move-result-object p1

    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$3;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v0, v0, Lcom/helpshift/support/fragments/SearchFragment;->currentQuery:Ljava/lang/String;

    invoke-interface {p1, v0}, Lcom/helpshift/support/contracts/FaqFragmentListener;->onContactUsClicked(Ljava/lang/String;)V

    return-void
.end method

###### Class com.helpshift.support.fragments.SearchFragment.SearchResultFetcherTask (com.helpshift.support.fragments.SearchFragment$SearchResultFetcherTask)
.class Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;
.super Ljava/lang/Object;
.source "SearchFragment.java"

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/support/fragments/SearchFragment;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x2
    name = "SearchResultFetcherTask"
.end annotation


# instance fields
.field private callback:Landroid/os/Handler;

.field private query:Ljava/lang/String;

.field private searchWithAny:Z

.field private sectionId:Ljava/lang/String;

.field final synthetic this$0:Lcom/helpshift/support/fragments/SearchFragment;


# direct methods
.method public constructor <init>(Lcom/helpshift/support/fragments/SearchFragment;Ljava/lang/String;ZLjava/lang/String;Landroid/os/Handler;)V
    .registers 6

    .line 215
    iput-object p1, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 216
    iput-object p2, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->query:Ljava/lang/String;

    .line 217
    iput-boolean p3, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->searchWithAny:Z

    .line 218
    iput-object p4, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->sectionId:Ljava/lang/String;

    .line 219
    iput-object p5, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->callback:Landroid/os/Handler;

    return-void
.end method


# virtual methods
.method public run()V
    .registers 6

    .line 225
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->query:Ljava/lang/String;

    invoke-static {v0}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v0

    if-nez v0, :cond_27

    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->query:Ljava/lang/String;

    .line 226
    invoke-virtual {v0}, Ljava/lang/String;->length()I

    move-result v0

    const/4 v1, 0x3

    if-ge v0, v1, :cond_16

    iget-boolean v0, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->searchWithAny:Z

    if-nez v0, :cond_16

    goto :goto_27

    .line 230
    :cond_16
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v0, v0, Lcom/helpshift/support/fragments/SearchFragment;->data:Lcom/helpshift/support/HSApiData;

    iget-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->query:Ljava/lang/String;

    sget-object v2, Lcom/helpshift/support/HSSearch$HS_SEARCH_OPTIONS;->FULL_SEARCH:Lcom/helpshift/support/HSSearch$HS_SEARCH_OPTIONS;

    iget-object v3, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v3, v3, Lcom/helpshift/support/fragments/SearchFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v0, v1, v2, v3}, Lcom/helpshift/support/HSApiData;->localFaqSearch(Ljava/lang/String;Lcom/helpshift/support/HSSearch$HS_SEARCH_OPTIONS;Lcom/helpshift/support/FaqTagFilter;)Ljava/util/ArrayList;

    move-result-object v0

    goto :goto_33

    .line 227
    :cond_27
    :goto_27
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v0, v0, Lcom/helpshift/support/fragments/SearchFragment;->data:Lcom/helpshift/support/HSApiData;

    iget-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->this$0:Lcom/helpshift/support/fragments/SearchFragment;

    iget-object v1, v1, Lcom/helpshift/support/fragments/SearchFragment;->faqTagFilter:Lcom/helpshift/support/FaqTagFilter;

    invoke-virtual {v0, v1}, Lcom/helpshift/support/HSApiData;->getAllFaqs(Lcom/helpshift/support/FaqTagFilter;)Ljava/util/List;

    move-result-object v0

    .line 233
    :goto_33
    iget-object v1, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->sectionId:Ljava/lang/String;

    invoke-static {v1}, Landroid/text/TextUtils;->isEmpty(Ljava/lang/CharSequence;)Z

    move-result v1

    if-nez v1, :cond_5f

    .line 234
    new-instance v1, Ljava/util/ArrayList;

    invoke-direct {v1}, Ljava/util/ArrayList;-><init>()V

    .line 235
    invoke-interface {v0}, Ljava/util/List;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :cond_44
    :goto_44
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v2

    if-eqz v2, :cond_5e

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v2

    check-cast v2, Lcom/helpshift/support/Faq;

    .line 236
    iget-object v3, v2, Lcom/helpshift/support/Faq;->section_publish_id:Ljava/lang/String;

    iget-object v4, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->sectionId:Ljava/lang/String;

    invoke-virtual {v3, v4}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v3

    if-eqz v3, :cond_44

    .line 237
    invoke-interface {v1, v2}, Ljava/util/List;->add(Ljava/lang/Object;)Z

    goto :goto_44

    :cond_5e
    move-object v0, v1

    .line 242
    :cond_5f
    new-instance v1, Landroid/os/Message;

    invoke-direct {v1}, Landroid/os/Message;-><init>()V

    .line 243
    iput-object v0, v1, Landroid/os/Message;->obj:Ljava/lang/Object;

    .line 244
    new-instance v0, Landroid/os/Bundle;

    invoke-direct {v0}, Landroid/os/Bundle;-><init>()V

    const-string v2, "key_search_query"

    .line 245
    iget-object v3, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->query:Ljava/lang/String;

    invoke-virtual {v0, v2, v3}, Landroid/os/Bundle;->putString(Ljava/lang/String;Ljava/lang/String;)V

    .line 246
    invoke-virtual {v1, v0}, Landroid/os/Message;->setData(Landroid/os/Bundle;)V

    .line 247
    iget-object v0, p0, Lcom/helpshift/support/fragments/SearchFragment$SearchResultFetcherTask;->callback:Landroid/os/Handler;

    invoke-virtual {v0, v1}, Landroid/os/Handler;->sendMessage(Landroid/os/Message;)Z

    return-void
.end method
