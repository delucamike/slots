###### Class com.kochava.base.q (com.kochava.base.q)
.class final Lcom/kochava/base/q;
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


# virtual methods
.method final a(Lorg/json/JSONArray;Lorg/json/JSONArray;Lorg/json/JSONArray;Z)Lorg/json/JSONArray;
    .registers 13
    .param p1    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p3    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation

    new-instance v0, Lorg/json/JSONArray;

    invoke-direct {v0}, Lorg/json/JSONArray;-><init>()V

    const/4 v1, 0x0

    const/4 v2, 0x0

    :goto_7
    invoke-virtual {p1}, Lorg/json/JSONArray;->length()I

    move-result v3

    if-ge v2, v3, :cond_80

    invoke-virtual {p1, v2}, Lorg/json/JSONArray;->opt(I)Ljava/lang/Object;

    move-result-object v3

    const/4 v4, 0x1

    invoke-static {v3, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v3

    const-string v5, "action"

    invoke-virtual {v3, v5}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v5

    if-eqz v5, :cond_7d

    const-string v5, "sdk_version"

    invoke-virtual {v3, v5}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v5

    if-nez v5, :cond_27

    goto :goto_7d

    :cond_27
    const-string v5, "data"

    invoke-virtual {v3, v5}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v5

    invoke-static {v5, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v4

    invoke-static {v3}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;)I

    move-result v5

    const-string v6, "event_name"

    invoke-virtual {v4, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    invoke-static {v6}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v6

    if-eqz p3, :cond_4d

    if-eqz v6, :cond_4d

    const/4 v7, 0x6

    if-ne v5, v7, :cond_4d

    invoke-static {p3, v6}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v6

    if-eqz v6, :cond_4d

    goto :goto_7d

    :cond_4d
    if-nez p4, :cond_56

    const/4 v6, 0x3

    if-eq v5, v6, :cond_7d

    const/4 v6, 0x2

    if-ne v5, v6, :cond_56

    goto :goto_7d

    :cond_56
    iget-object v6, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {v3, v6}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;Lcom/kochava/base/d;)V

    const-string v6, "backfilled"

    invoke-virtual {v3, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    invoke-static {v6, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v6

    const-string v7, "backfilled"

    invoke-virtual {v3, v7}, Lorg/json/JSONObject;->remove(Ljava/lang/String;)Ljava/lang/Object;

    if-eqz v6, :cond_77

    invoke-virtual {p0, v5, v4}, Lcom/kochava/base/q;->b(ILorg/json/JSONObject;)Lorg/json/JSONObject;

    move-result-object v4

    const-string v5, "data"

    invoke-static {v5, v4, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_77
    invoke-virtual {p0, v3, p2}, Lcom/kochava/base/q;->b(Lorg/json/JSONObject;Lorg/json/JSONArray;)V

    invoke-virtual {v0, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_7d
    :goto_7d
    add-int/lit8 v2, v2, 0x1

    goto :goto_7

    :cond_80
    return-object v0
.end method

.method final a(Lorg/json/JSONObject;Lorg/json/JSONArray;)Z
    .registers 7
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    const-string v0, "action"

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v0

    const/4 v1, 0x0

    if-eqz v0, :cond_3e

    const-string v0, "sdk_version"

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->has(Ljava/lang/String;)Z

    move-result v0

    if-nez v0, :cond_12

    goto :goto_3e

    :cond_12
    invoke-static {p1}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;)I

    move-result v0

    iget-object v2, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-static {p1, v2}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;Lcom/kochava/base/d;)V

    iget-object v2, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v2

    const/16 v3, 0x9

    if-eq v0, v3, :cond_33

    const/16 v3, 0xa

    if-ne v0, v3, :cond_36

    :cond_33
    if-nez v2, :cond_36

    return v1

    :cond_36
    const/4 v1, 0x4

    if-ne v0, v1, :cond_3c

    invoke-virtual {p0, p1, p2}, Lcom/kochava/base/q;->b(Lorg/json/JSONObject;Lorg/json/JSONArray;)V

    :cond_3c
    const/4 p1, 0x1

    return p1

    :cond_3e
    :goto_3e
    return v1
.end method

.method final b(Lorg/json/JSONObject;Lorg/json/JSONArray;)V
    .registers 7
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONArray;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    if-nez p2, :cond_3

    return-void

    :cond_3
    const-string v0, "data"

    invoke-virtual {p1, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    const/4 v0, 0x1

    invoke-static {p1, v0}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object p1

    invoke-virtual {p1}, Lorg/json/JSONObject;->names()Lorg/json/JSONArray;

    move-result-object v1

    invoke-static {v1, v0}, Lcom/kochava/base/d;->c(Ljava/lang/Object;Z)Lorg/json/JSONArray;

    move-result-object v0

    const/4 v1, 0x0

    :goto_17
    invoke-virtual {v0}, Lorg/json/JSONArray;->length()I

    move-result v2

    if-ge v1, v2, :cond_33

    invoke-virtual {v0, v1}, Lorg/json/JSONArray;->opt(I)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    if-eqz v2, :cond_30

    invoke-static {p2, v2}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-eqz v3, :cond_30

    invoke-virtual {p1, v2}, Lorg/json/JSONObject;->remove(Ljava/lang/String;)Ljava/lang/Object;

    :cond_30
    add-int/lit8 v1, v1, 0x1

    goto :goto_17

    :cond_33
    return-void
.end method

.method public final run()V
    .registers 10

    const-string v0, "TQU"

    const-string v1, "run"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v0, "TQU"

    const-string v1, "run"

    const/4 v3, 0x1

    new-array v5, v3, [Ljava/lang/Object;

    const-string v6, "update"

    aput-object v6, v5, v2

    const/4 v6, 0x5

    invoke-static {v6, v0, v1, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "blacklist"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v0

    :goto_28
    iget-object v1, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v1}, Lcom/kochava/base/d;->h()I

    move-result v1

    if-lez v1, :cond_57

    iget-object v1, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v1}, Lcom/kochava/base/d;->g()Lorg/json/JSONObject;

    move-result-object v1

    invoke-virtual {p0, v1, v0}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;Lorg/json/JSONArray;)Z

    move-result v5

    if-eqz v5, :cond_4f

    invoke-static {v1}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;)I

    move-result v5

    invoke-virtual {p0, v5, v1}, Lcom/kochava/base/q;->a(ILjava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v1

    invoke-virtual {p0, v1, v3}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;Z)Z

    move-result v1

    if-eqz v1, :cond_4f

    return-void

    :cond_4f
    iget-object v1, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v1}, Lcom/kochava/base/d;->f()V

    goto :goto_28

    :cond_57
    const-string v1, "TQU"

    const-string v5, "run"

    new-array v7, v3, [Ljava/lang/Object;

    const-string v8, "event"

    aput-object v8, v7, v2

    invoke-static {v6, v1, v5, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v1, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "eventname_blacklist"

    invoke-virtual {v1, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    invoke-static {v1}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v1

    iget-object v5, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v5, v5, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "session_tracking"

    invoke-virtual {v5, v6}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v5

    invoke-static {v5, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v5

    :goto_80
    iget-object v6, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v6}, Lcom/kochava/base/d;->e()I

    move-result v6

    if-lez v6, :cond_b4

    iget-object v6, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v6}, Lcom/kochava/base/d;->d()Lorg/json/JSONArray;

    move-result-object v6

    invoke-virtual {p0, v6, v0, v1, v5}, Lcom/kochava/base/q;->a(Lorg/json/JSONArray;Lorg/json/JSONArray;Lorg/json/JSONArray;Z)Lorg/json/JSONArray;

    move-result-object v7

    invoke-virtual {v7}, Lorg/json/JSONArray;->length()I

    move-result v8

    if-lez v8, :cond_a8

    const/4 v8, 0x6

    invoke-virtual {p0, v8, v7}, Lcom/kochava/base/q;->a(ILjava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v7

    invoke-virtual {p0, v7, v3}, Lcom/kochava/base/q;->a(Lorg/json/JSONObject;Z)Z

    move-result v7

    if-eqz v7, :cond_a8

    return-void

    :cond_a8
    iget-object v7, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v7, v7, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v6}, Lorg/json/JSONArray;->length()I

    move-result v6

    invoke-virtual {v7, v6}, Lcom/kochava/base/d;->a(I)V

    goto :goto_80

    :cond_b4
    iget-object v0, p0, Lcom/kochava/base/q;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v0}, Lcom/kochava/base/d;->b()V

    invoke-virtual {p0}, Lcom/kochava/base/q;->j()V

    const-string v0, "TQU"

    const-string v1, "run"

    new-array v3, v3, [Ljava/lang/Object;

    const-string v5, "Complete"

    aput-object v5, v3, v2

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method
