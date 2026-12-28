###### Class com.kochava.base.s (com.kochava.base.s)
.class final Lcom/kochava/base/s;
.super Lcom/kochava/base/i;


# direct methods
.method constructor <init>(Lcom/kochava/base/h;)V
    .registers 3
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/AnyThread;
    .end annotation

    const/4 v0, 0x0

    invoke-direct {p0, p1, v0}, Lcom/kochava/base/i;-><init>(Lcom/kochava/base/h;Z)V

    return-void
.end method

.method static a(Lcom/kochava/base/i;Z)Z
    .registers 16
    .param p0    # Lcom/kochava/base/i;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    const/4 v2, 0x4

    if-eqz p1, :cond_10

    invoke-virtual {p0, v2, v0, v1}, Lcom/kochava/base/i;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    :cond_10
    iget-object v3, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v4, "send_updates"

    invoke-virtual {v3, v4}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const/4 v4, 0x1

    invoke-static {v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v3

    iget-object v5, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v5, v5, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "initial_data"

    invoke-virtual {v5, v6}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v5

    invoke-static {v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v5

    const/4 v6, 0x0

    if-eqz v5, :cond_32

    const/4 v5, 0x1

    goto :goto_33

    :cond_32
    const/4 v5, 0x0

    :goto_33
    iget-object v7, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object v7, v7, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v8, "initial_needs_sent"

    invoke-virtual {v7, v8}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    invoke-static {v7, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v7

    const/4 v8, 0x5

    const-string v9, "TUP"

    const-string v10, "performUpdate"

    const/4 v11, 0x3

    new-array v11, v11, [Ljava/lang/Object;

    new-instance v12, Ljava/lang/StringBuilder;

    invoke-direct {v12}, Ljava/lang/StringBuilder;-><init>()V

    const-string v13, "sendUpdates: "

    invoke-virtual {v12, v13}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v12, v3}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v12}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v12

    aput-object v12, v11, v6

    new-instance v12, Ljava/lang/StringBuilder;

    invoke-direct {v12}, Ljava/lang/StringBuilder;-><init>()V

    const-string v13, "gathered: "

    invoke-virtual {v12, v13}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v12, v5}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v12}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v12

    aput-object v12, v11, v4

    new-instance v12, Ljava/lang/StringBuilder;

    invoke-direct {v12}, Ljava/lang/StringBuilder;-><init>()V

    const-string v13, "needsSent: "

    invoke-virtual {v12, v13}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v12, v7}, Ljava/lang/StringBuilder;->append(Z)Ljava/lang/StringBuilder;

    invoke-virtual {v12}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v12

    const/4 v13, 0x2

    aput-object v12, v11, v13

    invoke-static {v8, v9, v10, v11}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    if-eqz v3, :cond_9f

    if-nez v5, :cond_8c

    if-nez v7, :cond_9f

    :cond_8c
    if-nez p1, :cond_91

    invoke-virtual {p0, v2, v0, v1}, Lcom/kochava/base/i;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    :cond_91
    invoke-virtual {v1}, Lorg/json/JSONObject;->length()I

    move-result p1

    if-le p1, v13, :cond_9f

    iget-object p0, p0, Lcom/kochava/base/i;->a:Lcom/kochava/base/h;

    iget-object p0, p0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {p0, v0}, Lcom/kochava/base/d;->c(Lorg/json/JSONObject;)V

    return v4

    :cond_9f
    return v6
.end method


# virtual methods
.method public final run()V
    .registers 7

    const-string v0, "TUP"

    const-string v1, "run"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const/4 v0, 0x1

    invoke-static {p0, v0}, Lcom/kochava/base/s;->a(Lcom/kochava/base/i;Z)Z

    invoke-virtual {p0}, Lcom/kochava/base/s;->d()V

    invoke-virtual {p0}, Lcom/kochava/base/s;->k()V

    const-string v1, "TUP"

    const-string v3, "run"

    new-array v0, v0, [Ljava/lang/Object;

    const-string v5, "Complete"

    aput-object v5, v0, v2

    invoke-static {v4, v1, v3, v0}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method
