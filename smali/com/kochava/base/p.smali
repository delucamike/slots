###### Class com.kochava.base.p (com.kochava.base.p)
.class final Lcom/kochava/base/p;
.super Lcom/kochava/base/i;


# instance fields
.field private final b:Ljava/lang/String;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field

.field private final c:Z

.field private final d:Z


# direct methods
.method constructor <init>(Lcom/kochava/base/h;Ljava/lang/String;ZZ)V
    .registers 6
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const/4 v0, 0x1

    invoke-direct {p0, p1, v0}, Lcom/kochava/base/i;-><init>(Lcom/kochava/base/h;Z)V

    iput-object p2, p0, Lcom/kochava/base/p;->b:Ljava/lang/String;

    iput-boolean p3, p0, Lcom/kochava/base/p;->c:Z

    iput-boolean p4, p0, Lcom/kochava/base/p;->d:Z

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 11

    const-string v0, "TPT"

    const-string v1, "run"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-boolean v0, p0, Lcom/kochava/base/p;->d:Z

    const/4 v1, 0x1

    if-nez v0, :cond_4e

    iget-object v0, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push_token"

    invoke-virtual {v0, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    iget-object v3, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "push_token_enable"

    invoke-virtual {v3, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;)Ljava/lang/Boolean;

    move-result-object v3

    iget-object v5, p0, Lcom/kochava/base/p;->b:Ljava/lang/String;

    invoke-static {v5, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_4e

    iget-boolean v0, p0, Lcom/kochava/base/p;->c:Z

    invoke-static {v0}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v0

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result v0

    if-eqz v0, :cond_4e

    const-string v0, "TPT"

    const-string v3, "run"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v5, "Skip"

    aput-object v5, v1, v2

    :goto_4a
    invoke-static {v4, v0, v3, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_4e
    iget-object v0, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push_token"

    iget-object v5, p0, Lcom/kochava/base/p;->b:Ljava/lang/String;

    invoke-virtual {v0, v3, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push_token_enable"

    iget-boolean v5, p0, Lcom/kochava/base/p;->c:Z

    invoke-static {v5}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v5

    invoke-virtual {v0, v3, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push_token_sent"

    invoke-static {v2}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v5

    invoke-virtual {v0, v3, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push"

    invoke-virtual {v0, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v0

    if-nez v0, :cond_90

    const-string v0, "TPT"

    const-string v3, "run"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v5, "Push Disabled: Skip"

    aput-object v5, v1, v2

    goto :goto_4a

    :cond_90
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    new-instance v3, Lorg/json/JSONObject;

    invoke-direct {v3}, Lorg/json/JSONObject;-><init>()V

    :try_start_9a
    const-string v5, "token"

    iget-object v6, p0, Lcom/kochava/base/p;->b:Ljava/lang/String;

    invoke-virtual {v3, v5, v6}, Lorg/json/JSONObject;->put(Ljava/lang/String;Ljava/lang/Object;)Lorg/json/JSONObject;
    :try_end_a1
    .catch Lorg/json/JSONException; {:try_start_9a .. :try_end_a1} :catch_a2

    goto :goto_af

    :catch_a2
    move-exception v5

    const/4 v6, 0x2

    const-string v7, "TPT"

    const-string v8, "run"

    new-array v9, v1, [Ljava/lang/Object;

    aput-object v5, v9, v2

    invoke-static {v6, v7, v8, v9}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_af
    iget-boolean v5, p0, Lcom/kochava/base/p;->c:Z

    if-eqz v5, :cond_b6

    const/16 v5, 0x9

    goto :goto_b8

    :cond_b6
    const/16 v5, 0xa

    :goto_b8
    invoke-virtual {p0, v5, v0, v3}, Lcom/kochava/base/p;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    iget-object v3, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v3, v0}, Lcom/kochava/base/d;->c(Lorg/json/JSONObject;)V

    iget-object v0, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push_token_sent"

    invoke-static {v1}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v5

    invoke-virtual {v0, v3, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/p;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v0}, Lcom/kochava/base/b;->k()Z

    move-result v0

    if-eqz v0, :cond_dc

    invoke-virtual {p0}, Lcom/kochava/base/p;->k()V

    :cond_dc
    const-string v0, "TPT"

    const-string v3, "run"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v5, "Complete"

    aput-object v5, v1, v2

    goto/16 :goto_4a
.end method
