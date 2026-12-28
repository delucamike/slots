###### Class com.helpshift.common.domain.AttachmentFileManagerDM (com.helpshift.common.domain.AttachmentFileManagerDM)
.class public Lcom/helpshift/common/domain/AttachmentFileManagerDM;
.super Ljava/lang/Object;
.source "AttachmentFileManagerDM.java"


# annotations
.annotation system Ldalvik/annotation/MemberClasses;
    value = {
        Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;
    }
.end annotation


# static fields
.field public static final LOCAL_RSC_MESSAGE_PREFIX:Ljava/lang/String; = "localRscMessage_"


# instance fields
.field private domain:Lcom/helpshift/common/domain/Domain;

.field platform:Lcom/helpshift/common/platform/Platform;


# direct methods
.method public constructor <init>(Lcom/helpshift/common/domain/Domain;Lcom/helpshift/common/platform/Platform;)V
    .registers 3

    .line 19
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    .line 20
    iput-object p1, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM;->domain:Lcom/helpshift/common/domain/Domain;

    .line 21
    iput-object p2, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM;->platform:Lcom/helpshift/common/platform/Platform;

    return-void
.end method


# virtual methods
.method public compressAndCopyScreenshot(Lcom/helpshift/conversation/dto/ImagePickerFile;Ljava/lang/String;Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;)V
    .registers 6

    .line 35
    iget-object v0, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM;->domain:Lcom/helpshift/common/domain/Domain;

    new-instance v1, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;

    invoke-direct {v1, p0, p1, p2, p3}, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;-><init>(Lcom/helpshift/common/domain/AttachmentFileManagerDM;Lcom/helpshift/conversation/dto/ImagePickerFile;Ljava/lang/String;Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;)V

    invoke-virtual {v0, v1}, Lcom/helpshift/common/domain/Domain;->runParallel(Lcom/helpshift/common/domain/F;)V

    return-void
.end method

.method public deleteAttachmentLocalCopy(Lcom/helpshift/conversation/dto/ImagePickerFile;)V
    .registers 3

    if-eqz p1, :cond_14

    .line 56
    iget-object v0, p1, Lcom/helpshift/conversation/dto/ImagePickerFile;->filePath:Ljava/lang/String;

    if-eqz v0, :cond_14

    iget-boolean v0, p1, Lcom/helpshift/conversation/dto/ImagePickerFile;->isFileCompressionAndCopyingDone:Z

    if-eqz v0, :cond_14

    .line 58
    new-instance v0, Ljava/io/File;

    iget-object p1, p1, Lcom/helpshift/conversation/dto/ImagePickerFile;->filePath:Ljava/lang/String;

    invoke-direct {v0, p1}, Ljava/io/File;-><init>(Ljava/lang/String;)V

    invoke-virtual {v0}, Ljava/io/File;->delete()Z

    :cond_14
    return-void
.end method

###### Class com.helpshift.common.domain.AttachmentFileManagerDM.AnonymousClass1 (com.helpshift.common.domain.AttachmentFileManagerDM$1)
.class Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;
.super Lcom/helpshift/common/domain/F;
.source "AttachmentFileManagerDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/helpshift/common/domain/AttachmentFileManagerDM;->compressAndCopyScreenshot(Lcom/helpshift/conversation/dto/ImagePickerFile;Ljava/lang/String;Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;)V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic this$0:Lcom/helpshift/common/domain/AttachmentFileManagerDM;

.field final synthetic val$imagePickerFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

.field final synthetic val$listener:Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;

.field final synthetic val$refersId:Ljava/lang/String;


# direct methods
.method constructor <init>(Lcom/helpshift/common/domain/AttachmentFileManagerDM;Lcom/helpshift/conversation/dto/ImagePickerFile;Ljava/lang/String;Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;)V
    .registers 5

    .line 35
    iput-object p1, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->this$0:Lcom/helpshift/common/domain/AttachmentFileManagerDM;

    iput-object p2, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$imagePickerFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    iput-object p3, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$refersId:Ljava/lang/String;

    iput-object p4, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$listener:Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;

    invoke-direct {p0}, Lcom/helpshift/common/domain/F;-><init>()V

    return-void
.end method


# virtual methods
.method public f()V
    .registers 4

    .line 39
    :try_start_0
    iget-object v0, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->this$0:Lcom/helpshift/common/domain/AttachmentFileManagerDM;

    iget-object v0, v0, Lcom/helpshift/common/domain/AttachmentFileManagerDM;->platform:Lcom/helpshift/common/platform/Platform;

    iget-object v1, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$imagePickerFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    iget-object v2, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$refersId:Ljava/lang/String;

    invoke-interface {v0, v1, v2}, Lcom/helpshift/common/platform/Platform;->compressAndCopyScreenshot(Lcom/helpshift/conversation/dto/ImagePickerFile;Ljava/lang/String;)V

    .line 40
    iget-object v0, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$listener:Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;

    iget-object v1, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$imagePickerFile:Lcom/helpshift/conversation/dto/ImagePickerFile;

    invoke-interface {v0, v1}, Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;->onCompressAndCopySuccess(Lcom/helpshift/conversation/dto/ImagePickerFile;)V
    :try_end_12
    .catch Lcom/helpshift/common/exception/RootAPIException; {:try_start_0 .. :try_end_12} :catch_13

    return-void

    :catch_13
    move-exception v0

    .line 43
    iget-object v1, p0, Lcom/helpshift/common/domain/AttachmentFileManagerDM$1;->val$listener:Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;

    invoke-interface {v1, v0}, Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;->onCompressAndCopyFailure(Lcom/helpshift/common/exception/RootAPIException;)V

    .line 44
    throw v0
.end method

###### Class com.helpshift.common.domain.AttachmentFileManagerDM.Listener (com.helpshift.common.domain.AttachmentFileManagerDM$Listener)
.class public interface abstract Lcom/helpshift/common/domain/AttachmentFileManagerDM$Listener;
.super Ljava/lang/Object;
.source "AttachmentFileManagerDM.java"


# annotations
.annotation system Ldalvik/annotation/EnclosingClass;
    value = Lcom/helpshift/common/domain/AttachmentFileManagerDM;
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x609
    name = "Listener"
.end annotation


# virtual methods
.method public abstract onCompressAndCopyFailure(Lcom/helpshift/common/exception/RootAPIException;)V
.end method

.method public abstract onCompressAndCopySuccess(Lcom/helpshift/conversation/dto/ImagePickerFile;)V
.end method
