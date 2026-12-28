###### Class com.bhvr.androidpermissions.AndroidPermissionsManager (com.bhvr.androidpermissions.AndroidPermissionsManager)
.class public Lcom/bhvr/androidpermissions/AndroidPermissionsManager;
.super Ljava/lang/Object;
.source "AndroidPermissionsManager.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;,
        Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;
    }
.end annotation


# instance fields
.field private _popupCallback:Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 19
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method private GetObbFile(Landroid/app/Activity;)Ljava/io/File;
    .registers 8

    const/4 v0, 0x1

    const/4 v1, 0x0

    .line 141
    :try_start_2
    invoke-static {}, Landroid/os/Environment;->getExternalStorageDirectory()Ljava/io/File;

    move-result-object v2

    invoke-virtual {v2}, Ljava/io/File;->getPath()Ljava/lang/String;

    move-result-object v2

    .line 142
    invoke-virtual {p1}, Landroid/app/Activity;->getPackageName()Ljava/lang/String;

    move-result-object v3

    const-string v4, "%s/%s/%s"

    const/4 v5, 0x3

    .line 143
    new-array v5, v5, [Ljava/lang/Object;

    aput-object v2, v5, v1

    const-string v2, "Android/obb"

    aput-object v2, v5, v0

    const/4 v2, 0x2

    aput-object v3, v5, v2

    invoke-static {v4, v5}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v4

    .line 144
    invoke-virtual {p1}, Landroid/app/Activity;->getPackageManager()Landroid/content/pm/PackageManager;

    move-result-object p1

    invoke-virtual {p1, v3, v1}, Landroid/content/pm/PackageManager;->getPackageInfo(Ljava/lang/String;I)Landroid/content/pm/PackageInfo;

    move-result-object p1

    iget p1, p1, Landroid/content/pm/PackageInfo;->versionCode:I

    const-string v5, "main.%d.%s.obb"

    .line 145
    new-array v2, v2, [Ljava/lang/Object;

    invoke-static {p1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object p1

    aput-object p1, v2, v1

    aput-object v3, v2, v0

    invoke-static {v5, v2}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    .line 147
    new-instance v2, Ljava/io/File;

    invoke-direct {v2, v4, p1}, Ljava/io/File;-><init>(Ljava/lang/String;Ljava/lang/String;)V
    :try_end_3f
    .catch Ljava/lang/Exception; {:try_start_2 .. :try_end_3f} :catch_40

    return-object v2

    :catch_40
    move-exception p1

    const-string v2, "PermissionManager"

    const-string v3, "Couldn\'t from obb file name. %s"

    .line 151
    new-array v0, v0, [Ljava/lang/Object;

    invoke-virtual {p1}, Ljava/lang/Exception;->getMessage()Ljava/lang/String;

    move-result-object p1

    aput-object p1, v0, v1

    invoke-static {v3, v0}, Ljava/lang/String;->format(Ljava/lang/String;[Ljava/lang/Object;)Ljava/lang/String;

    move-result-object p1

    invoke-static {v2, p1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    const/4 p1, 0x0

    return-object p1
.end method

.method static synthetic access$000(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;
    .registers 1

    .line 19
    iget-object p0, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->_popupCallback:Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;

    return-object p0
.end method


# virtual methods
.method public DoesObbExists(Landroid/app/Activity;)Z
    .registers 5

    .line 36
    invoke-direct {p0, p1}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->GetObbFile(Landroid/app/Activity;)Ljava/io/File;

    move-result-object p1

    if-nez p1, :cond_f

    const-string p1, "PermissionManager"

    const-string v0, "Can\'t validate obb file. Null file."

    .line 40
    invoke-static {p1, v0}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    const/4 p1, 0x0

    return p1

    :cond_f
    const-string v0, "PermissionManager"

    .line 44
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "OBB Exists: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/io/File;->exists()Z

    move-result v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 45
    invoke-virtual {p1}, Ljava/io/File;->exists()Z

    move-result p1

    return p1
.end method

.method public IsObbReadable(Landroid/app/Activity;)Z
    .registers 5

    .line 50
    invoke-direct {p0, p1}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->GetObbFile(Landroid/app/Activity;)Ljava/io/File;

    move-result-object p1

    if-nez p1, :cond_f

    const-string p1, "PermissionManager"

    const-string v0, "Can\'t validate obb file. Null file."

    .line 54
    invoke-static {p1, v0}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    const/4 p1, 0x0

    return p1

    :cond_f
    const-string v0, "PermissionManager"

    .line 58
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "OBB Readable: "

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Ljava/io/File;->canRead()Z

    move-result v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v0, v1}, Landroid/util/Log;->v(Ljava/lang/String;Ljava/lang/String;)I

    .line 59
    invoke-virtual {p1}, Ljava/io/File;->canRead()Z

    move-result p1

    return p1
.end method

.method public IsPermissionGranted(Landroid/app/Activity;Ljava/lang/String;)Z
    .registers 6

    .line 64
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/4 v1, 0x1

    const/16 v2, 0x17

    if-ge v0, v2, :cond_8

    return v1

    :cond_8
    const/4 v0, 0x0

    if-nez p1, :cond_c

    return v0

    .line 69
    :cond_c
    invoke-virtual {p1, p2}, Landroid/app/Activity;->checkSelfPermission(Ljava/lang/String;)I

    move-result p1

    if-nez p1, :cond_13

    const/4 v0, 0x1

    :cond_13
    return v0
.end method

.method public OpenDetailSettingsPage(Landroid/app/Activity;)V
    .registers 5

    .line 132
    new-instance v0, Landroid/content/Intent;

    const-string v1, "android.settings.APPLICATION_DETAILS_SETTINGS"

    invoke-direct {v0, v1}, Landroid/content/Intent;-><init>(Ljava/lang/String;)V

    .line 133
    new-instance v1, Ljava/lang/StringBuilder;

    invoke-direct {v1}, Ljava/lang/StringBuilder;-><init>()V

    const-string v2, "package:"

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {p1}, Landroid/app/Activity;->getApplicationContext()Landroid/content/Context;

    move-result-object v2

    invoke-virtual {v2}, Landroid/content/Context;->getPackageName()Ljava/lang/String;

    move-result-object v2

    invoke-virtual {v1, v2}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v1

    invoke-static {v1}, Landroid/net/Uri;->parse(Ljava/lang/String;)Landroid/net/Uri;

    move-result-object v1

    invoke-virtual {v0, v1}, Landroid/content/Intent;->setData(Landroid/net/Uri;)Landroid/content/Intent;

    .line 134
    invoke-virtual {p1, v0}, Landroid/app/Activity;->startActivity(Landroid/content/Intent;)V

    return-void
.end method

.method public RequestPermission(Landroid/app/Activity;[Ljava/lang/String;Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;)V
    .registers 6

    .line 74
    sget v0, Landroid/os/Build$VERSION;->SDK_INT:I

    const/16 v1, 0x17

    if-lt v0, v1, :cond_32

    if-eqz p1, :cond_32

    if-eqz p2, :cond_32

    if-nez p3, :cond_d

    goto :goto_32

    .line 77
    :cond_d
    new-instance v0, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;

    invoke-direct {v0}, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;-><init>()V

    .line 78
    invoke-virtual {v0, p3}, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;->SetPermissionsCallback(Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;)V

    .line 80
    new-instance p3, Landroid/os/Bundle;

    invoke-direct {p3}, Landroid/os/Bundle;-><init>()V

    const-string v1, "RequestPermissions"

    .line 81
    invoke-virtual {p3, v1, p2}, Landroid/os/Bundle;->putStringArray(Ljava/lang/String;[Ljava/lang/String;)V

    .line 82
    invoke-virtual {v0, p3}, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;->setArguments(Landroid/os/Bundle;)V

    .line 84
    invoke-virtual {p1}, Landroid/app/Activity;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object p1

    invoke-virtual {p1}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object p1

    const/4 p2, 0x0

    .line 85
    invoke-virtual {p1, p2, v0}, Landroid/app/FragmentTransaction;->add(ILandroid/app/Fragment;)Landroid/app/FragmentTransaction;

    .line 86
    invoke-virtual {p1}, Landroid/app/FragmentTransaction;->commit()I

    return-void

    :cond_32
    :goto_32
    return-void
.end method

.method public ShowPermissionPopup(Landroid/app/Activity;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;)V
    .registers 7

    .line 91
    iput-object p6, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->_popupCallback:Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;

    .line 93
    new-instance p6, Landroid/app/AlertDialog$Builder;

    invoke-direct {p6, p1}, Landroid/app/AlertDialog$Builder;-><init>(Landroid/content/Context;)V

    .line 94
    invoke-virtual {p6, p2}, Landroid/app/AlertDialog$Builder;->setTitle(Ljava/lang/CharSequence;)Landroid/app/AlertDialog$Builder;

    .line 95
    invoke-virtual {p6, p3}, Landroid/app/AlertDialog$Builder;->setMessage(Ljava/lang/CharSequence;)Landroid/app/AlertDialog$Builder;

    const/4 p1, 0x0

    .line 96
    invoke-virtual {p6, p1}, Landroid/app/AlertDialog$Builder;->setCancelable(Z)Landroid/app/AlertDialog$Builder;

    if-eqz p4, :cond_1b

    .line 99
    new-instance p1, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$1;

    invoke-direct {p1, p0}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$1;-><init>(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)V

    invoke-virtual {p6, p4, p1}, Landroid/app/AlertDialog$Builder;->setPositiveButton(Ljava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)Landroid/app/AlertDialog$Builder;

    :cond_1b
    if-eqz p5, :cond_25

    .line 107
    new-instance p1, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$2;

    invoke-direct {p1, p0}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$2;-><init>(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)V

    invoke-virtual {p6, p5, p1}, Landroid/app/AlertDialog$Builder;->setNegativeButton(Ljava/lang/CharSequence;Landroid/content/DialogInterface$OnClickListener;)Landroid/app/AlertDialog$Builder;

    .line 113
    :cond_25
    new-instance p1, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$3;

    invoke-direct {p1, p0}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$3;-><init>(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)V

    invoke-virtual {p6, p1}, Landroid/app/AlertDialog$Builder;->setOnKeyListener(Landroid/content/DialogInterface$OnKeyListener;)Landroid/app/AlertDialog$Builder;

    .line 127
    invoke-virtual {p6}, Landroid/app/AlertDialog$Builder;->show()Landroid/app/AlertDialog;

    return-void
.end method

###### Class com.bhvr.androidpermissions.AndroidPermissionsManager.AnonymousClass1 (com.bhvr.androidpermissions.AndroidPermissionsManager$1)
.class Lcom/bhvr/androidpermissions/AndroidPermissionsManager$1;
.super Ljava/lang/Object;
.source "AndroidPermissionsManager.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->ShowPermissionPopup(Landroid/app/Activity;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;


# direct methods
.method constructor <init>(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)V
    .registers 2

    .line 99
    iput-object p1, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$1;->this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 3

    .line 101
    iget-object p1, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$1;->this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;

    invoke-static {p1}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->access$000(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;

    move-result-object p1

    invoke-interface {p1}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;->OnPopupApproved()V

    return-void
.end method

###### Class com.bhvr.androidpermissions.AndroidPermissionsManager.AnonymousClass2 (com.bhvr.androidpermissions.AndroidPermissionsManager$2)
.class Lcom/bhvr/androidpermissions/AndroidPermissionsManager$2;
.super Ljava/lang/Object;
.source "AndroidPermissionsManager.java"

# interfaces
.implements Landroid/content/DialogInterface$OnClickListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->ShowPermissionPopup(Landroid/app/Activity;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;


# direct methods
.method constructor <init>(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)V
    .registers 2

    .line 107
    iput-object p1, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$2;->this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onClick(Landroid/content/DialogInterface;I)V
    .registers 3

    .line 109
    iget-object p1, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$2;->this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;

    invoke-static {p1}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->access$000(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;

    move-result-object p1

    invoke-interface {p1}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;->OnPopupDenied()V

    return-void
.end method

###### Class com.bhvr.androidpermissions.AndroidPermissionsManager.AnonymousClass3 (com.bhvr.androidpermissions.AndroidPermissionsManager$3)
.class Lcom/bhvr/androidpermissions/AndroidPermissionsManager$3;
.super Ljava/lang/Object;
.source "AndroidPermissionsManager.java"

# interfaces
.implements Landroid/content/DialogInterface$OnKeyListener;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->ShowPermissionPopup(Landroid/app/Activity;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;


# direct methods
.method constructor <init>(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)V
    .registers 2

    .line 114
    iput-object p1, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$3;->this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public onKey(Landroid/content/DialogInterface;ILandroid/view/KeyEvent;)Z
    .registers 4

    const/4 p3, 0x4

    if-ne p2, p3, :cond_f

    .line 120
    iget-object p2, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$3;->this$0:Lcom/bhvr/androidpermissions/AndroidPermissionsManager;

    invoke-static {p2}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager;->access$000(Lcom/bhvr/androidpermissions/AndroidPermissionsManager;)Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;

    move-result-object p2

    invoke-interface {p2}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;->OnPopupDenied()V

    .line 121
    invoke-interface {p1}, Landroid/content/DialogInterface;->dismiss()V

    :cond_f
    const/4 p1, 0x0

    return p1
.end method

###### Class com.bhvr.androidpermissions.AndroidPermissionsManager.IPermissionRequestCallback (com.bhvr.androidpermissions.AndroidPermissionsManager$IPermissionRequestCallback)
.class interface abstract Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;
.super Ljava/lang/Object;
.source "AndroidPermissionsManager.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/bhvr/androidpermissions/AndroidPermissionsManager;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x608
    name = "IPermissionRequestCallback"
.end annotation


# virtual methods
.method public abstract OnRequestCompleted(Ljava/lang/String;)V
.end method

###### Class com.bhvr.androidpermissions.AndroidPermissionsManager.IPopupClickCallback (com.bhvr.androidpermissions.AndroidPermissionsManager$IPopupClickCallback)
.class interface abstract Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPopupClickCallback;
.super Ljava/lang/Object;
.source "AndroidPermissionsManager.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/bhvr/androidpermissions/AndroidPermissionsManager;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x608
    name = "IPopupClickCallback"
.end annotation


# virtual methods
.method public abstract OnPopupApproved()V
.end method

.method public abstract OnPopupDenied()V
.end method
