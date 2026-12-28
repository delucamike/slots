###### Class com.bhvr.androidpermissions.AndroidPermissionsFragment (com.bhvr.androidpermissions.AndroidPermissionsFragment)
.class public Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;
.super Landroid/app/Fragment;
.source "AndroidPermissionsFragment.java"


# static fields
.field public static final kPermissionsArg:Ljava/lang/String; = "RequestPermissions"

.field private static final kRequestCode:I = 0xe011


# instance fields
.field private _requestCallback:Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 8
    invoke-direct {p0}, Landroid/app/Fragment;-><init>()V

    return-void
.end method


# virtual methods
.method public SetPermissionsCallback(Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;)V
    .registers 2

    .line 16
    iput-object p1, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;->_requestCallback:Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;

    return-void
.end method

.method public onCreate(Landroid/os/Bundle;)V
    .registers 3

    .line 21
    invoke-super {p0, p1}, Landroid/app/Fragment;->onCreate(Landroid/os/Bundle;)V

    .line 22
    invoke-virtual {p0}, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;->getArguments()Landroid/os/Bundle;

    move-result-object p1

    const-string v0, "RequestPermissions"

    invoke-virtual {p1, v0}, Landroid/os/Bundle;->getStringArray(Ljava/lang/String;)[Ljava/lang/String;

    move-result-object p1

    const v0, 0xe011

    .line 23
    invoke-virtual {p0, p1, v0}, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;->requestPermissions([Ljava/lang/String;I)V

    return-void
.end method

.method public onRequestPermissionsResult(I[Ljava/lang/String;[I)V
    .registers 6

    const v0, 0xe011

    if-eq p1, v0, :cond_6

    return-void

    .line 31
    :cond_6
    new-instance p1, Ljava/lang/StringBuilder;

    invoke-direct {p1}, Ljava/lang/StringBuilder;-><init>()V

    const/4 v0, 0x0

    .line 32
    :goto_c
    array-length v1, p2

    if-ge v0, v1, :cond_2b

    array-length v1, p3

    if-ge v0, v1, :cond_2b

    if-lez v0, :cond_19

    const-string v1, ";"

    .line 36
    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 38
    :cond_19
    aget-object v1, p2, v0

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v1, ";"

    .line 39
    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    .line 40
    aget v1, p3, v0

    invoke-virtual {p1, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    add-int/lit8 v0, v0, 0x1

    goto :goto_c

    .line 43
    :cond_2b
    iget-object p2, p0, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;->_requestCallback:Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;

    invoke-virtual {p1}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object p1

    invoke-interface {p2, p1}, Lcom/bhvr/androidpermissions/AndroidPermissionsManager$IPermissionRequestCallback;->OnRequestCompleted(Ljava/lang/String;)V

    .line 45
    invoke-virtual {p0}, Lcom/bhvr/androidpermissions/AndroidPermissionsFragment;->getActivity()Landroid/app/Activity;

    move-result-object p1

    invoke-virtual {p1}, Landroid/app/Activity;->getFragmentManager()Landroid/app/FragmentManager;

    move-result-object p1

    invoke-virtual {p1}, Landroid/app/FragmentManager;->beginTransaction()Landroid/app/FragmentTransaction;

    move-result-object p1

    .line 46
    invoke-virtual {p1, p0}, Landroid/app/FragmentTransaction;->remove(Landroid/app/Fragment;)Landroid/app/FragmentTransaction;

    .line 47
    invoke-virtual {p1}, Landroid/app/FragmentTransaction;->commit()I

    return-void
.end method
