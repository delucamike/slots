###### Class com.bhvr.appsettings.PreferenceActivity (com.bhvr.appsettings.PreferenceActivity)
.class public Lcom/bhvr/appsettings/PreferenceActivity;
.super Landroid/support/v7/app/AppCompatActivity;
.source "PreferenceActivity.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/bhvr/appsettings/PreferenceActivity$Fragment;
    }
.end annotation


# static fields
.field private static final sPreferenceName:Ljava/lang/String; = "appsettings"


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 19
    invoke-direct {p0}, Landroid/support/v7/app/AppCompatActivity;-><init>()V

    return-void
.end method

.method private deleteFile(Ljava/io/File;)V
    .registers 7

    if-nez p1, :cond_3

    return-void

    .line 67
    :cond_3
    invoke-virtual {p1}, Ljava/io/File;->isDirectory()Z

    move-result v0

    if-eqz v0, :cond_1e

    .line 68
    invoke-virtual {p1}, Ljava/io/File;->list()[Ljava/lang/String;

    move-result-object v0

    .line 69
    array-length v1, v0

    const/4 v2, 0x0

    :goto_f
    if-ge v2, v1, :cond_1e

    aget-object v3, v0, v2

    .line 70
    new-instance v4, Ljava/io/File;

    invoke-direct {v4, p1, v3}, Ljava/io/File;-><init>(Ljava/io/File;Ljava/lang/String;)V

    invoke-direct {p0, v4}, Lcom/bhvr/appsettings/PreferenceActivity;->deleteFile(Ljava/io/File;)V

    add-int/lit8 v2, v2, 0x1

    goto :goto_f

    .line 74
    :cond_1e
    invoke-virtual {p1}, Ljava/io/File;->delete()Z

    return-void
.end method


# virtual methods
.method public clearData()V
    .registers 7

    .line 41
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x13

    if-lt v0, v1, :cond_12

    const-string v0, "activity"

    .line 42
    invoke-virtual {p0, v0}, Lcom/bhvr/appsettings/PreferenceActivity;->getSystemService(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    check-cast v0, Landroid/app/ActivityManager;

    .line 43
    invoke-virtual {v0}, Landroid/app/ActivityManager;->clearApplicationUserData()Z

    goto :goto_48

    .line 45
    :cond_12
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity;->getCacheDir()Ljava/io/File;

    move-result-object v0

    .line 46
    invoke-virtual {v0}, Ljava/io/File;->exists()Z

    move-result v1

    if-nez v1, :cond_1d

    return-void

    .line 48
    :cond_1d
    invoke-virtual {v0}, Ljava/io/File;->getParentFile()Ljava/io/File;

    move-result-object v0

    .line 49
    invoke-virtual {v0}, Ljava/io/File;->exists()Z

    move-result v1

    if-nez v1, :cond_28

    return-void

    .line 51
    :cond_28
    invoke-virtual {v0}, Ljava/io/File;->list()[Ljava/lang/String;

    move-result-object v1

    .line 52
    array-length v2, v1

    const/4 v3, 0x0

    :goto_2e
    if-ge v3, v2, :cond_45

    aget-object v4, v1, v3

    const-string v5, "lib"

    .line 55
    invoke-virtual {v4, v5}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v5

    if-nez v5, :cond_42

    .line 57
    new-instance v5, Ljava/io/File;

    invoke-direct {v5, v0, v4}, Ljava/io/File;-><init>(Ljava/io/File;Ljava/lang/String;)V

    invoke-direct {p0, v5}, Lcom/bhvr/appsettings/PreferenceActivity;->deleteFile(Ljava/io/File;)V

    :cond_42
    add-int/lit8 v3, v3, 0x1

    goto :goto_2e

    .line 60
    :cond_45
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity;->finish()V

    :goto_48
    return-void
.end method

.method public clearData(Landroid/preference/Preference;)V
    .registers 2

    .line 37
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity;->clearData()V

    return-void
.end method

.method public clearData(Landroid/view/View;)V
    .registers 2

    .line 33
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity;->clearData()V

    return-void
.end method

.method protected onCreate(Landroid/os/Bundle;)V
    .registers 4

    .line 25
    invoke-super {p0, p1}, Landroid/support/v7/app/AppCompatActivity;->onCreate(Landroid/os/Bundle;)V

    .line 26
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object p1

    .line 27
    invoke-virtual {p1}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object p1

    new-instance v0, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;

    invoke-direct {v0}, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;-><init>()V

    const v1, 0x1020002

    .line 28
    invoke-virtual {p1, v1, v0}, Landroid/app/FragmentTransaction;->replace(ILandroid/app/Fragment;)Landroid/app/FragmentTransaction;

    move-result-object p1

    .line 29
    invoke-virtual {p1}, Landroid/app/FragmentTransaction;->commit()I

    return-void
.end method

###### Class com.bhvr.appsettings.PreferenceActivity.Fragment (com.bhvr.appsettings.PreferenceActivity$Fragment)
.class public Lcom/bhvr/appsettings/PreferenceActivity$Fragment;
.super Landroid/preference/PreferenceFragment;
.source "PreferenceActivity.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/bhvr/appsettings/PreferenceActivity;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x9
    name = "Fragment"
.end annotation


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 77
    invoke-direct {p0}, Landroid/preference/PreferenceFragment;-><init>()V

    return-void
.end method


# virtual methods
.method public onCreate(Landroid/os/Bundle;)V
    .registers 6

    .line 81
    invoke-super {p0, p1}, Landroid/preference/PreferenceFragment;->onCreate(Landroid/os/Bundle;)V

    .line 83
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;->getActivity()Landroid/app/Activity;

    move-result-object p1

    invoke-virtual {p1}, Landroid/app/Activity;->getPackageName()Ljava/lang/String;

    move-result-object p1

    .line 84
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;->getActivity()Landroid/app/Activity;

    move-result-object v0

    const/4 v1, 0x0

    invoke-virtual {v0, p1, v1}, Landroid/app/Activity;->getSharedPreferences(Ljava/lang/String;I)Landroid/content/SharedPreferences;

    move-result-object v0

    .line 85
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;->getPreferenceManager()Landroid/preference/PreferenceManager;

    move-result-object v1

    invoke-virtual {v1, p1}, Landroid/preference/PreferenceManager;->setSharedPreferencesName(Ljava/lang/String;)V

    .line 88
    invoke-virtual {p0}, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;->getResources()Landroid/content/res/Resources;

    move-result-object v1

    const-string v2, "appsettings"

    const-string v3, "xml"

    invoke-virtual {v1, v2, v3, p1}, Landroid/content/res/Resources;->getIdentifier(Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)I

    move-result p1

    if-gtz p1, :cond_2b

    .line 91
    sget p1, Lcom/bhvr/appsettings/R$xml;->preferences:I

    .line 93
    :cond_2b
    invoke-virtual {p0, p1}, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;->addPreferencesFromResource(I)V

    .line 96
    invoke-interface {v0}, Landroid/content/SharedPreferences;->getAll()Ljava/util/Map;

    move-result-object p1

    .line 97
    invoke-interface {p1}, Ljava/util/Map;->keySet()Ljava/util/Set;

    move-result-object v0

    invoke-interface {v0}, Ljava/util/Set;->iterator()Ljava/util/Iterator;

    move-result-object v0

    :cond_3a
    :goto_3a
    invoke-interface {v0}, Ljava/util/Iterator;->hasNext()Z

    move-result v1

    if-eqz v1, :cond_5c

    invoke-interface {v0}, Ljava/util/Iterator;->next()Ljava/lang/Object;

    move-result-object v1

    check-cast v1, Ljava/lang/String;

    .line 98
    invoke-interface {p1, v1}, Ljava/util/Map;->get(Ljava/lang/Object;)Ljava/lang/Object;

    move-result-object v2

    .line 99
    instance-of v3, v2, Ljava/lang/String;

    if-eqz v3, :cond_3a

    .line 100
    invoke-virtual {p0, v1}, Lcom/bhvr/appsettings/PreferenceActivity$Fragment;->findPreference(Ljava/lang/CharSequence;)Landroid/preference/Preference;

    move-result-object v1

    .line 101
    instance-of v3, v1, Landroid/preference/EditTextPreference;

    if-eqz v3, :cond_3a

    .line 102
    check-cast v2, Ljava/lang/String;

    invoke-virtual {v1, v2}, Landroid/preference/Preference;->setSummary(Ljava/lang/CharSequence;)V

    goto :goto_3a

    :cond_5c
    return-void
.end method
