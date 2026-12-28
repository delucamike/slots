###### Class com.helpshift.util.ByteArrayUtil (com.helpshift.util.ByteArrayUtil)
.class public Lcom/helpshift/util/ByteArrayUtil;
.super Ljava/lang/Object;
.source "ByteArrayUtil.java"


# direct methods
.method public constructor <init>()V
    .registers 1

    .line 10
    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method

.method public static toByteArray(Ljava/lang/Object;)[B
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;
        }
    .end annotation

    const/4 v0, 0x0

    .line 16
    :try_start_1
    new-instance v1, Ljava/io/ByteArrayOutputStream;

    invoke-direct {v1}, Ljava/io/ByteArrayOutputStream;-><init>()V
    :try_end_6
    .catchall {:try_start_1 .. :try_end_6} :catchall_21

    .line 17
    :try_start_6
    new-instance v2, Ljava/io/ObjectOutputStream;

    invoke-direct {v2, v1}, Ljava/io/ObjectOutputStream;-><init>(Ljava/io/OutputStream;)V
    :try_end_b
    .catchall {:try_start_6 .. :try_end_b} :catchall_1f

    .line 18
    :try_start_b
    invoke-virtual {v2, p0}, Ljava/io/ObjectOutputStream;->writeObject(Ljava/lang/Object;)V

    .line 19
    invoke-virtual {v2}, Ljava/io/ObjectOutputStream;->flush()V

    .line 20
    invoke-virtual {v1}, Ljava/io/ByteArrayOutputStream;->toByteArray()[B

    move-result-object p0
    :try_end_15
    .catchall {:try_start_b .. :try_end_15} :catchall_1c

    .line 24
    invoke-virtual {v2}, Ljava/io/ObjectOutputStream;->close()V

    .line 27
    invoke-virtual {v1}, Ljava/io/ByteArrayOutputStream;->close()V

    return-object p0

    :catchall_1c
    move-exception p0

    move-object v0, v2

    goto :goto_23

    :catchall_1f
    move-exception p0

    goto :goto_23

    :catchall_21
    move-exception p0

    move-object v1, v0

    :goto_23
    if-eqz v0, :cond_28

    .line 24
    invoke-virtual {v0}, Ljava/io/ObjectOutputStream;->close()V

    :cond_28
    if-eqz v1, :cond_2d

    .line 27
    invoke-virtual {v1}, Ljava/io/ByteArrayOutputStream;->close()V

    .line 29
    :cond_2d
    throw p0
.end method

.method public static toObject([B)Ljava/lang/Object;
    .registers 4
    .annotation system Ldalvik/annotation/Throws;
        value = {
            Ljava/io/IOException;,
            Ljava/lang/ClassNotFoundException;
        }
    .end annotation

    const/4 v0, 0x0

    .line 38
    :try_start_1
    new-instance v1, Ljava/io/ByteArrayInputStream;

    invoke-direct {v1, p0}, Ljava/io/ByteArrayInputStream;-><init>([B)V
    :try_end_6
    .catchall {:try_start_1 .. :try_end_6} :catchall_1d

    .line 39
    :try_start_6
    new-instance p0, Ljava/io/ObjectInputStream;

    invoke-direct {p0, v1}, Ljava/io/ObjectInputStream;-><init>(Ljava/io/InputStream;)V
    :try_end_b
    .catchall {:try_start_6 .. :try_end_b} :catchall_1b

    .line 40
    :try_start_b
    invoke-virtual {p0}, Ljava/io/ObjectInputStream;->readObject()Ljava/lang/Object;

    move-result-object v0
    :try_end_f
    .catchall {:try_start_b .. :try_end_f} :catchall_16

    .line 44
    invoke-virtual {v1}, Ljava/io/ByteArrayInputStream;->close()V

    .line 47
    invoke-virtual {p0}, Ljava/io/ObjectInputStream;->close()V

    return-object v0

    :catchall_16
    move-exception v0

    move-object v2, v0

    move-object v0, p0

    move-object p0, v2

    goto :goto_1f

    :catchall_1b
    move-exception p0

    goto :goto_1f

    :catchall_1d
    move-exception p0

    move-object v1, v0

    :goto_1f
    if-eqz v1, :cond_24

    .line 44
    invoke-virtual {v1}, Ljava/io/ByteArrayInputStream;->close()V

    :cond_24
    if-eqz v0, :cond_29

    .line 47
    invoke-virtual {v0}, Ljava/io/ObjectInputStream;->close()V

    .line 49
    :cond_29
    throw p0
.end method
