###### Class com.kochava.base.m (com.kochava.base.m)
.class final Lcom/kochava/base/m;
.super Lcom/kochava/base/i;


# instance fields
.field private final b:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/NonNull;
    .end annotation
.end field


# direct methods
.method constructor <init>(Lcom/kochava/base/h;Lorg/json/JSONObject;)V
    .registers 4
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p2    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const/4 v0, 0x1

    invoke-direct {p0, p1, v0}, Lcom/kochava/base/i;-><init>(Lcom/kochava/base/h;Z)V

    iput-object p2, p0, Lcom/kochava/base/m;->b:Lorg/json/JSONObject;

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 10

    const-string v0, "TIL"

    const-string v1, "run"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "identity_link_all"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const/4 v1, 0x1

    invoke-static {v0, v1}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v0

    iget-object v3, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "identity_link"

    invoke-virtual {v3, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v1}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v3

    invoke-virtual {v3}, Lorg/json/JSONObject;->length()I

    move-result v5

    if-eqz v5, :cond_30

    const/4 v5, 0x1

    goto :goto_31

    :cond_30
    const/4 v5, 0x0

    :goto_31
    iget-object v6, p0, Lcom/kochava/base/m;->b:Lorg/json/JSONObject;

    invoke-static {v3, v6}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    if-nez v5, :cond_55

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONObject;Lorg/json/JSONObject;)Z

    move-result v5

    if-eqz v5, :cond_55

    iget-object v0, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "identity_link"

    invoke-virtual {v0, v3}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    const-string v0, "TIL"

    const-string v3, "run"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v5, "Skip"

    aput-object v5, v1, v2

    :goto_51
    invoke-static {v4, v0, v3, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_55
    invoke-static {v0, v3}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;Lorg/json/JSONObject;)V

    invoke-virtual {v0}, Lorg/json/JSONObject;->length()I

    move-result v5

    const/16 v6, 0xfa

    if-le v5, v6, :cond_72

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    const-string v5, "TIL"

    const-string v6, "run"

    new-array v7, v1, [Ljava/lang/Object;

    const-string v8, "Max Size Exceeded. Resetting Saved List."

    aput-object v8, v7, v2

    invoke-static {v4, v5, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_72
    iget-object v5, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v5, v5, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "identity_link_all"

    invoke-virtual {v5, v6, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "identity_link"

    invoke-virtual {v0, v5, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "initial_data"

    invoke-virtual {v0, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    if-eqz v0, :cond_96

    const/4 v0, 0x1

    goto :goto_97

    :cond_96
    const/4 v0, 0x0

    :goto_97
    iget-object v3, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "initial_needs_sent"

    invoke-virtual {v3, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v3

    if-nez v0, :cond_a9

    if-nez v3, :cond_cb

    :cond_a9
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    const/4 v3, 0x7

    new-instance v5, Lorg/json/JSONObject;

    invoke-direct {v5}, Lorg/json/JSONObject;-><init>()V

    invoke-virtual {p0, v3, v0, v5}, Lcom/kochava/base/m;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    iget-object v3, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v3, v3, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v3, v0}, Lcom/kochava/base/d;->c(Lorg/json/JSONObject;)V

    iget-object v0, p0, Lcom/kochava/base/m;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v0}, Lcom/kochava/base/b;->k()Z

    move-result v0

    if-eqz v0, :cond_cb

    invoke-virtual {p0}, Lcom/kochava/base/m;->k()V

    :cond_cb
    invoke-virtual {p0}, Lcom/kochava/base/m;->d()V

    const-string v0, "TIL"

    const-string v3, "run"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v5, "Complete"

    aput-object v5, v1, v2

    goto/16 :goto_51
.end method
