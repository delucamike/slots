###### Class com.kochava.base.n (com.kochava.base.n)
.class final Lcom/kochava/base/n;
.super Lcom/kochava/base/i;


# instance fields
.field private b:Lorg/json/JSONObject;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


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

    const/4 p1, 0x0

    iput-object p1, p0, Lcom/kochava/base/n;->b:Lorg/json/JSONObject;

    return-void
.end method

.method static a(Lcom/kochava/base/h;Lorg/json/JSONObject;)V
    .registers 18
    .param p0    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/VisibleForTesting;
    .end annotation

    move-object/from16 v0, p0

    move-object/from16 v1, p1

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "blacklist"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "whitelist"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "eventname_blacklist"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "session_tracking"

    const/4 v4, 0x1

    invoke-static {v4}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v5

    invoke-virtual {v2, v3, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "session_minimum"

    const/16 v5, 0x2d

    invoke-static {v5}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v6

    invoke-virtual {v2, v3, v6}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "session_window"

    const/16 v6, 0x258

    invoke-static {v6}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v7

    invoke-virtual {v2, v3, v7}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "send_updates"

    invoke-static {v4}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v7

    invoke-virtual {v2, v3, v7}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "kvinit_wait"

    const/16 v7, 0x3c

    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v8

    invoke-virtual {v2, v3, v8, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "kvinit_staleness"

    const v8, 0x15180

    invoke-static {v8}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v9

    invoke-virtual {v2, v3, v9, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "initial_wait"

    const/4 v9, 0x0

    invoke-static {v9}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v10

    invoke-virtual {v2, v3, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "kvtracker_wait"

    const/4 v10, 0x5

    invoke-static {v10}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v11

    invoke-virtual {v2, v3, v11}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "getattribution_wait"

    const/4 v11, 0x7

    invoke-static {v11}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v12

    invoke-virtual {v2, v3, v12}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "attribution_staleness"

    const/4 v12, -0x1

    invoke-static {v12}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v13

    invoke-virtual {v2, v3, v13}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "batch_max_quantity"

    const/16 v13, 0x19

    invoke-static {v13}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v14

    invoke-virtual {v2, v3, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "push"

    invoke-static {v9}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v14

    invoke-virtual {v2, v3, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "dp_options"

    new-instance v14, Lorg/json/JSONObject;

    invoke-direct {v14}, Lorg/json/JSONObject;-><init>()V

    invoke-virtual {v2, v3, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    new-instance v2, Lorg/json/JSONObject;

    invoke-direct {v2}, Lorg/json/JSONObject;-><init>()V

    invoke-static {v0, v2}, Lcom/kochava/base/n;->c(Lcom/kochava/base/h;Lorg/json/JSONObject;)V

    const-string v2, "blacklist"

    invoke-virtual {v1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v2

    if-eqz v2, :cond_e2

    const-string v3, "email"

    invoke-static {v2, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-eqz v3, :cond_da

    const-string v3, "ids"

    invoke-virtual {v2, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_da
    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v14, "blacklist"

    invoke-virtual {v3, v14, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_ee

    :cond_e2
    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "blacklist"

    new-instance v14, Lorg/json/JSONArray;

    invoke-direct {v14}, Lorg/json/JSONArray;-><init>()V

    invoke-virtual {v2, v3, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :goto_ee
    const-string v2, "whitelist"

    invoke-virtual {v1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v2

    if-eqz v2, :cond_10f

    const-string v3, "email"

    invoke-static {v2, v3}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v3

    if-eqz v3, :cond_107

    const-string v3, "ids"

    invoke-virtual {v2, v3}, Lorg/json/JSONArray;->put(Ljava/lang/Object;)Lorg/json/JSONArray;

    :cond_107
    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v14, "whitelist"

    invoke-virtual {v3, v14, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_11b

    :cond_10f
    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "whitelist"

    new-instance v14, Lorg/json/JSONArray;

    invoke-direct {v14}, Lorg/json/JSONArray;-><init>()V

    invoke-virtual {v2, v3, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :goto_11b
    const-string v2, "eventname_blacklist"

    invoke-virtual {v1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v2

    if-eqz v2, :cond_12f

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v14, "eventname_blacklist"

    invoke-virtual {v3, v14, v2}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_13b

    :cond_12f
    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "eventname_blacklist"

    new-instance v14, Lorg/json/JSONArray;

    invoke-direct {v14}, Lorg/json/JSONArray;-><init>()V

    invoke-virtual {v2, v3, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :goto_13b
    const-string v2, "flags"

    invoke-virtual {v1, v2}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v2

    if-eqz v2, :cond_2e7

    const-string v3, "kochava_app_id"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    if-eqz v3, :cond_160

    invoke-virtual {v3}, Ljava/lang/String;->isEmpty()Z

    move-result v14

    if-nez v14, :cond_160

    iget-object v14, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v15, "kochava_app_id_override"

    invoke-virtual {v14, v15, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_160
    const-string v3, "kochava_device_id"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    if-eqz v3, :cond_179

    invoke-virtual {v3}, Ljava/lang/String;->isEmpty()Z

    move-result v14

    if-nez v14, :cond_179

    iget-object v14, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v15, "kochava_device_id"

    invoke-virtual {v14, v15, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_179
    const-string v3, "resend_initial"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v3

    if-eqz v3, :cond_190

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v14, "initial_needs_sent"

    invoke-static {v4}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v15

    invoke-virtual {v3, v14, v15}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_190
    const-string v3, "resend_push"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v3

    if-eqz v3, :cond_1a7

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v14, "push_token_sent"

    invoke-static {v9}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v15

    invoke-virtual {v3, v14, v15}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_1a7
    const-string v3, "session_tracking"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v3

    const-string v14, "NONE"

    const-string v15, "session_tracking"

    invoke-virtual {v2, v15}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v15

    invoke-static {v15}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v15

    invoke-virtual {v14, v15}, Ljava/lang/String;->equalsIgnoreCase(Ljava/lang/String;)Z

    move-result v14

    xor-int/2addr v14, v4

    iget-object v15, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v13, "session_tracking"

    if-eqz v3, :cond_1cc

    if-eqz v14, :cond_1cc

    const/4 v3, 0x1

    goto :goto_1cd

    :cond_1cc
    const/4 v3, 0x0

    :goto_1cd
    invoke-static {v3}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v3

    invoke-virtual {v15, v13, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v13, "push"

    const-string v14, "push"

    invoke-virtual {v2, v14}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v14

    invoke-static {v14, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v14

    invoke-static {v14}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v14

    invoke-virtual {v3, v13, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v13, "send_updates"

    const-string v14, "send_updates"

    invoke-virtual {v2, v14}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v14

    invoke-static {v14, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v14

    invoke-static {v14}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v14

    invoke-virtual {v3, v13, v14}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    const-string v3, "session_minimum"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v5}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    const v5, 0x7fffffff

    invoke-static {v3, v9, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    iget-object v13, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v14, "session_minimum"

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-virtual {v13, v14, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    const-string v3, "session_window"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v6}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    invoke-static {v3, v9, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    iget-object v6, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v13, "session_window"

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-virtual {v6, v13, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    const-string v3, "kvinit_wait"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v7}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    invoke-static {v3, v9, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    iget-object v6, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v7, "kvinit_wait"

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v13

    invoke-virtual {v6, v7, v13, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v6, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v7, "kvinit_staleness"

    const-string v13, "kvinit_staleness"

    invoke-virtual {v2, v13}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v13

    invoke-static {v13, v8}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v8

    invoke-static {v8, v3, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-virtual {v6, v7, v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "initial_wait"

    const-string v7, "initial_wait"

    invoke-virtual {v2, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    invoke-static {v7, v9}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v7

    invoke-static {v7, v9, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v7

    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v7

    invoke-virtual {v3, v6, v7}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "kvtracker_wait"

    const-string v7, "kvtracker_wait"

    invoke-virtual {v2, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    invoke-static {v7, v10}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v7

    invoke-static {v7, v9, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v7

    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v7

    invoke-virtual {v3, v6, v7}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "getattribution_wait"

    const-string v7, "getattribution_wait"

    invoke-virtual {v2, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    invoke-static {v7, v11}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v7

    invoke-static {v7, v9, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v7

    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v7

    invoke-virtual {v3, v6, v7}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "attribution_staleness"

    const-string v7, "attribution_staleness"

    invoke-virtual {v2, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    invoke-static {v7, v12}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v7

    invoke-static {v7, v12, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v7

    invoke-static {v7}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v7

    invoke-virtual {v3, v6, v7}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v3, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "batch_max_quantity"

    const-string v7, "batch_max_quantity"

    invoke-virtual {v2, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    const/16 v8, 0x19

    invoke-static {v7, v8}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v7

    invoke-static {v7, v4, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v4

    invoke-static {v4}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    invoke-virtual {v3, v6, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    invoke-static {v0, v2}, Lcom/kochava/base/n;->c(Lcom/kochava/base/h;Lorg/json/JSONObject;)V

    :cond_2e7
    invoke-static/range {p1 .. p1}, Lcom/kochava/base/n;->b(Lorg/json/JSONObject;)V

    return-void
.end method

.method private static b(Lorg/json/JSONObject;)V
    .registers 8
    .param p0    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    const-string v0, "log_messages"

    invoke-virtual {p0, v0}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p0

    invoke-static {p0}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object p0

    if-nez p0, :cond_d

    return-void

    :cond_d
    const/4 v0, 0x0

    const/4 v1, 0x0

    :goto_f
    invoke-virtual {p0}, Lorg/json/JSONArray;->length()I

    move-result v2

    if-ge v1, v2, :cond_52

    invoke-virtual {p0, v1}, Lorg/json/JSONArray;->opt(I)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v2

    if-nez v2, :cond_20

    goto :goto_4f

    :cond_20
    const-string v3, "text"

    invoke-virtual {v2, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    const-string v4, "level"

    invoke-virtual {v2, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v2

    invoke-static {v2, v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;I)I

    move-result v2

    if-eqz v2, :cond_4f

    if-eqz v3, :cond_4f

    invoke-virtual {v3}, Ljava/lang/String;->isEmpty()Z

    move-result v4

    if-eqz v4, :cond_43

    goto :goto_4f

    :cond_43
    const-string v4, "TIN"

    const-string v5, "decodeLogMess"

    const/4 v6, 0x1

    new-array v6, v6, [Ljava/lang/Object;

    aput-object v3, v6, v0

    invoke-static {v2, v4, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_4f
    :goto_4f
    add-int/lit8 v1, v1, 0x1

    goto :goto_f

    :cond_52
    return-void
.end method

.method private static b(Lcom/kochava/base/h;Lorg/json/JSONObject;)Z
    .registers 20
    .param p0    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    move-object/from16 v0, p0

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v1

    const-wide/16 v3, 0x3e8

    div-long/2addr v1, v3

    long-to-int v1, v1

    iget-object v2, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "consent_last_prompt"

    invoke-virtual {v2, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    const/4 v3, 0x0

    invoke-static {v2, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v2

    iget-object v4, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "consent"

    invoke-virtual {v4, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    const/4 v5, 0x1

    invoke-static {v4, v5}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v4

    sget-object v6, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_PARTNERS:Ljava/lang/String;

    invoke-virtual {v4, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    invoke-static {v6, v5}, Lcom/kochava/base/d;->c(Ljava/lang/Object;Z)Lorg/json/JSONArray;

    move-result-object v6

    const-string v7, "required"

    invoke-virtual {v4, v7}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v7

    invoke-static {v7, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v7

    sget-object v8, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_GRANTED:Ljava/lang/String;

    invoke-virtual {v4, v8}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v8

    invoke-static {v8, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v8

    sget-object v9, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_RESPONSE_TIME:Ljava/lang/String;

    invoke-virtual {v4, v9}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v9

    const-wide/16 v10, 0x0

    invoke-static {v9, v10, v11}, Lcom/kochava/base/d;->a(Ljava/lang/Object;J)J

    move-result-wide v12

    const-string v9, "should_prompt"

    invoke-virtual {v4, v9}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v9

    invoke-static {v9, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v9

    const-string v14, "prompt_id"

    invoke-virtual {v4, v14}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v14

    const-string v15, ""

    invoke-static {v14, v15}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v14

    invoke-virtual {v4}, Lorg/json/JSONObject;->length()I

    move-result v15

    if-eqz v15, :cond_6c

    const/4 v15, 0x1

    goto :goto_6d

    :cond_6c
    const/4 v15, 0x0

    :goto_6d
    const-string v10, "consent"

    move-object/from16 v11, p1

    invoke-virtual {v11, v10}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v10

    invoke-static {v10, v5}, Lcom/kochava/base/d;->b(Ljava/lang/Object;Z)Lorg/json/JSONObject;

    move-result-object v10

    const-string v11, "required"

    invoke-virtual {v10, v11}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v11

    invoke-static {v11, v5}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v11

    sget-object v3, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_PARTNERS:Ljava/lang/String;

    invoke-virtual {v10, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v5}, Lcom/kochava/base/d;->c(Ljava/lang/Object;Z)Lorg/json/JSONArray;

    move-result-object v3

    invoke-virtual {v10}, Lorg/json/JSONObject;->length()I

    move-result v17

    const/4 v5, 0x2

    if-nez v17, :cond_a5

    const-string v0, "TIN"

    const-string v1, "decodeConsent"

    const/4 v2, 0x1

    new-array v2, v2, [Ljava/lang/Object;

    const-string v3, "Consent information not returned by server. Ensure it is enabled on the Kochava dashboard."

    const/16 v16, 0x0

    aput-object v3, v2, v16

    invoke-static {v5, v0, v1, v2}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return v16

    :cond_a5
    const/16 v16, 0x0

    if-nez v11, :cond_d0

    const-string v1, "required"

    invoke-static/range {v16 .. v16}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-static {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v1, "should_prompt"

    invoke-static/range {v16 .. v16}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v2

    invoke-static {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object v1, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "consent"

    const/4 v3, 0x1

    invoke-virtual {v1, v2, v4, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v0, v3}, Lcom/kochava/base/d;->c(Z)V

    if-eq v11, v7, :cond_cd

    const/16 v16, 0x1

    goto :goto_cf

    :cond_cd
    const/16 v16, 0x0

    :goto_cf
    return v16

    :cond_d0
    sget-object v4, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_GRANTED:Ljava/lang/String;

    invoke-static {v8}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v11

    invoke-static {v4, v11, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    sget-object v4, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_RESPONSE_TIME:Ljava/lang/String;

    invoke-static {v12, v13}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v11

    invoke-static {v4, v11, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v4, "should_prompt"

    invoke-static {v9}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v11

    invoke-static {v4, v11, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    invoke-static {v6, v3}, Lcom/kochava/base/d;->c(Lorg/json/JSONArray;Lorg/json/JSONArray;)I

    move-result v3

    const-string v4, "prompt_id"

    invoke-virtual {v10, v4}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    const-string v6, ""

    invoke-static {v4, v6}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v4

    invoke-static {v4, v14}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result v4

    const/4 v6, 0x1

    xor-int/2addr v4, v6

    if-ne v3, v5, :cond_105

    const/4 v3, 0x1

    goto :goto_106

    :cond_105
    const/4 v3, 0x0

    :goto_106
    if-nez v4, :cond_10a

    if-eqz v3, :cond_12c

    :cond_10a
    if-eqz v8, :cond_12c

    sget-object v5, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_GRANTED:Ljava/lang/String;

    const/4 v6, 0x0

    invoke-static {v6}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v11

    invoke-static {v5, v11, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    sget-object v5, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_RESPONSE_TIME:Ljava/lang/String;

    const-wide/16 v11, 0x0

    invoke-static {v11, v12}, Ljava/lang/Long;->valueOf(J)Ljava/lang/Long;

    move-result-object v11

    invoke-static {v5, v11, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object v5, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v5, v6}, Lcom/kochava/base/d;->c(Z)V

    iget-object v5, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const/4 v6, 0x1

    invoke-virtual {v5, v6}, Lcom/kochava/base/d;->a(Z)V

    :cond_12c
    if-eqz v2, :cond_141

    sub-int v5, v1, v2

    const-string v6, "prompt_retry_interval"

    invoke-virtual {v10, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    const v11, 0x278d00

    invoke-static {v6, v11}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v6

    if-le v5, v6, :cond_141

    const/4 v5, 0x1

    goto :goto_142

    :cond_141
    const/4 v5, 0x0

    :goto_142
    sget-object v6, Lcom/kochava/base/Tracker$ConsentPartner;->KEY_GRANTED:Ljava/lang/String;

    invoke-virtual {v10, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    const/4 v11, 0x0

    invoke-static {v6, v11}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v6

    if-nez v6, :cond_159

    if-eqz v15, :cond_157

    if-nez v8, :cond_157

    if-nez v5, :cond_157

    if-nez v2, :cond_159

    :cond_157
    const/4 v2, 0x1

    goto :goto_15a

    :cond_159
    const/4 v2, 0x0

    :goto_15a
    if-nez v2, :cond_163

    if-nez v6, :cond_161

    if-eqz v9, :cond_161

    goto :goto_163

    :cond_161
    const/4 v5, 0x0

    goto :goto_164

    :cond_163
    :goto_163
    const/4 v5, 0x1

    :goto_164
    const-string v6, "should_prompt"

    invoke-static {v5}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v5

    invoke-static {v6, v5, v10}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    if-eqz v2, :cond_17c

    iget-object v5, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v6, "consent_last_prompt"

    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v1

    const/4 v9, 0x1

    invoke-virtual {v5, v6, v1, v9}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    goto :goto_17d

    :cond_17c
    const/4 v9, 0x1

    :goto_17d
    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "consent"

    invoke-virtual {v0, v1, v10, v9}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    if-nez v3, :cond_188

    if-eqz v4, :cond_18a

    :cond_188
    if-nez v8, :cond_190

    :cond_18a
    if-eqz v7, :cond_190

    if-eqz v2, :cond_18f

    goto :goto_190

    :cond_18f
    const/4 v9, 0x0

    :cond_190
    :goto_190
    return v9
.end method

.method private static c(Lcom/kochava/base/h;Lorg/json/JSONObject;)V
    .registers 13
    .param p0    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param

    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    const-string v2, "accuracy"

    const-string v3, "location_accuracy"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const/16 v4, 0x32

    invoke-static {v3, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    const/4 v4, 0x0

    const v5, 0x7fffffff

    invoke-static {v3, v4, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-static {v2, v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v2, "timeout"

    const-string v3, "location_timeout"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const/16 v6, 0xa

    invoke-static {v3, v6}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    const/4 v7, 0x1

    invoke-static {v3, v7, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-static {v2, v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v2, "staleness"

    const-string v3, "location_staleness"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const/16 v8, 0x5a

    invoke-static {v3, v8}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    invoke-static {v3, v4, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-static {v2, v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v2, "mode"

    const-string v3, "location_mode"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const-string v4, "auto"

    invoke-static {v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/String;)Ljava/lang/String;

    move-result-object v3

    invoke-static {v2, v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v2, "location"

    invoke-static {v2, v1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    const-string v2, "install_referrer_attempts"

    const-string v3, "install_referrer_attempts"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    const/4 v4, 0x2

    invoke-static {v3, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    invoke-static {v3, v7, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-static {v2, v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v2, "install_referrer_wait"

    const-string v3, "install_referrer_wait"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3, v6}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v3

    invoke-static {v3, v7, v5}, Lcom/kochava/base/d;->a(III)I

    move-result v3

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v3

    invoke-static {v2, v3, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v2, "install_referrer_retry_wait"

    const-string v3, "install_referrer_retry_wait"

    invoke-virtual {p1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object p1

    const-wide/high16 v3, 0x3ff0000000000000L    # 1.0

    invoke-static {p1, v3, v4}, Lcom/kochava/base/d;->a(Ljava/lang/Object;D)D

    move-result-wide v5

    const-wide/16 v7, 0x0

    const-wide v9, 0x7fefffffffffffffL    # Double.MAX_VALUE

    invoke-static/range {v5 .. v10}, Lcom/kochava/base/d;->a(DDD)D

    move-result-wide v3

    invoke-static {v3, v4}, Ljava/lang/Double;->valueOf(D)Ljava/lang/Double;

    move-result-object p1

    invoke-static {v2, p1, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string p1, "install_referrer"

    invoke-static {p1, v1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    iget-object p0, p0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string p1, "dp_options"

    invoke-virtual {p0, p1, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    return-void
.end method


# virtual methods
.method public final run()V
    .registers 14

    const-string v0, "TIN"

    const-string v1, "run"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v1, "init_last_sent"

    invoke-virtual {v0, v1}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0, v2}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v0

    iget-object v1, p0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "kvinit_wait"

    invoke-virtual {v1, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    const/16 v3, 0x3c

    invoke-static {v1, v3}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v1

    const-string v3, "TIN"

    const-string v5, "run"

    const/4 v6, 0x2

    new-array v6, v6, [Ljava/lang/Object;

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "LastSent: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7, v0}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    aput-object v7, v6, v2

    new-instance v7, Ljava/lang/StringBuilder;

    invoke-direct {v7}, Ljava/lang/StringBuilder;-><init>()V

    const-string v8, "InitWait: "

    invoke-virtual {v7, v8}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v7, v1}, Ljava/lang/StringBuilder;->append(I)Ljava/lang/StringBuilder;

    invoke-virtual {v7}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v7

    const/4 v8, 0x1

    aput-object v7, v6, v8

    const/4 v7, 0x5

    invoke-static {v7, v3, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    add-int/2addr v1, v0

    int-to-long v5, v1

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v9

    const-wide/16 v11, 0x3e8

    div-long/2addr v9, v11

    cmp-long v1, v5, v9

    if-ltz v1, :cond_7c

    const-string v0, "TIN"

    const-string v1, "run"

    new-array v3, v8, [Ljava/lang/Object;

    const-string v5, "Skip"

    aput-object v5, v3, v2

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-virtual {p0}, Lcom/kochava/base/n;->d()V

    invoke-virtual {p0}, Lcom/kochava/base/n;->k()V

    return-void

    :cond_7c
    iget-object v1, p0, Lcom/kochava/base/n;->b:Lorg/json/JSONObject;

    if-nez v1, :cond_9e

    const-string v1, "TIN"

    const-string v3, "run"

    new-array v5, v8, [Ljava/lang/Object;

    const-string v6, "Gather"

    aput-object v6, v5, v2

    invoke-static {v7, v1, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    new-instance v1, Lorg/json/JSONObject;

    invoke-direct {v1}, Lorg/json/JSONObject;-><init>()V

    iput-object v1, p0, Lcom/kochava/base/n;->b:Lorg/json/JSONObject;

    iget-object v1, p0, Lcom/kochava/base/n;->b:Lorg/json/JSONObject;

    new-instance v3, Lorg/json/JSONObject;

    invoke-direct {v3}, Lorg/json/JSONObject;-><init>()V

    invoke-virtual {p0, v2, v1, v3}, Lcom/kochava/base/n;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    :cond_9e
    const-string v1, "TIN"

    const-string v3, "run"

    new-array v5, v8, [Ljava/lang/Object;

    const-string v6, "Send"

    aput-object v6, v5, v2

    invoke-static {v7, v1, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v1, p0, Lcom/kochava/base/n;->b:Lorg/json/JSONObject;

    invoke-virtual {p0, v2, v1}, Lcom/kochava/base/n;->a(ILjava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v1

    if-nez v0, :cond_b5

    const/4 v3, 0x1

    goto :goto_b6

    :cond_b5
    const/4 v3, 0x0

    :goto_b6
    invoke-virtual {p0, v1, v3}, Lcom/kochava/base/n;->a(Lorg/json/JSONObject;Z)Z

    move-result v3

    if-eqz v3, :cond_e0

    if-eqz v0, :cond_d2

    const-string v0, "TIN"

    const-string v1, "run"

    new-array v3, v8, [Ljava/lang/Object;

    const-string v4, "Failed. Skip"

    aput-object v4, v3, v2

    invoke-static {v7, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-virtual {p0}, Lcom/kochava/base/n;->d()V

    invoke-virtual {p0}, Lcom/kochava/base/n;->k()V

    return-void

    :cond_d2
    const-string v0, "TIN"

    const-string v1, "run"

    new-array v3, v8, [Ljava/lang/Object;

    const-string v4, "Retry"

    aput-object v4, v3, v2

    invoke-static {v7, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_e0
    const-string v0, "TIN"

    const-string v3, "run"

    new-array v5, v8, [Ljava/lang/Object;

    aput-object v1, v5, v2

    invoke-static {v7, v0, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/n;->b:Lorg/json/JSONObject;

    const-string v3, "nt_id"

    invoke-virtual {v0, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v0

    const-string v3, "nt_id"

    invoke-virtual {v1, v3}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v3

    invoke-static {v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;)Ljava/lang/String;

    move-result-object v3

    invoke-static {v0, v3}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Ljava/lang/Object;)Z

    move-result v0

    if-nez v0, :cond_114

    const-string v0, "TIN"

    const-string v3, "run"

    new-array v5, v8, [Ljava/lang/Object;

    const-string v6, "nt_id mismatch"

    aput-object v6, v5, v2

    invoke-static {v4, v0, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_114
    iget-object v0, p0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    invoke-static {v0, v1}, Lcom/kochava/base/n;->a(Lcom/kochava/base/h;Lorg/json/JSONObject;)V

    iget-object v0, p0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    iget-boolean v0, v0, Lcom/kochava/base/h;->o:Z

    if-eqz v0, :cond_129

    iget-object v0, p0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    invoke-static {v0, v1}, Lcom/kochava/base/n;->b(Lcom/kochava/base/h;Lorg/json/JSONObject;)Z

    move-result v0

    if-eqz v0, :cond_129

    const/4 v0, 0x1

    goto :goto_12a

    :cond_129
    const/4 v0, 0x0

    :goto_12a
    iget-object v1, p0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "init_last_sent"

    invoke-static {}, Lcom/kochava/base/d;->a()J

    move-result-wide v5

    div-long/2addr v5, v11

    long-to-int v5, v5

    invoke-static {v5}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v5

    invoke-virtual {v1, v3, v5, v8}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Z)V

    const/4 v1, 0x0

    iput-object v1, p0, Lcom/kochava/base/n;->b:Lorg/json/JSONObject;

    invoke-virtual {p0}, Lcom/kochava/base/n;->d()V

    const/4 v1, 0x3

    const-string v3, "TIN"

    const-string v5, "init"

    new-array v6, v8, [Ljava/lang/Object;

    const-string v7, "Complete"

    aput-object v7, v6, v2

    invoke-static {v1, v3, v5, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    const-string v1, "TIN"

    const-string v3, "run"

    new-array v5, v8, [Ljava/lang/Object;

    const-string v6, "Complete"

    aput-object v6, v5, v2

    invoke-static {v4, v1, v3, v5}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    invoke-virtual {p0}, Lcom/kochava/base/n;->k()V

    if-eqz v0, :cond_174

    new-instance v0, Landroid/os/Handler;

    invoke-static {}, Landroid/os/Looper;->getMainLooper()Landroid/os/Looper;

    move-result-object v1

    invoke-direct {v0, v1}, Landroid/os/Handler;-><init>(Landroid/os/Looper;)V

    new-instance v1, Lcom/kochava/base/n$1;

    invoke-direct {v1, p0}, Lcom/kochava/base/n$1;-><init>(Lcom/kochava/base/n;)V

    invoke-virtual {v0, v1}, Landroid/os/Handler;->post(Ljava/lang/Runnable;)Z

    :cond_174
    return-void
.end method

###### Class com.kochava.base.n.AnonymousClass1 (com.kochava.base.n$1)
.class Lcom/kochava/base/n$1;
.super Ljava/lang/Object;

# interfaces
.implements Ljava/lang/Runnable;


# annotations
.annotation system Ldalvik/annotation/EnclosingMethod;
    value = Lcom/kochava/base/n;->run()V
.end annotation

.annotation system Ldalvik/annotation/InnerClass;
    accessFlags = 0x0
    name = null
.end annotation


# instance fields
.field final synthetic a:Lcom/kochava/base/n;


# direct methods
.method constructor <init>(Lcom/kochava/base/n;)V
    .registers 2

    iput-object p1, p0, Lcom/kochava/base/n$1;->a:Lcom/kochava/base/n;

    invoke-direct {p0}, Ljava/lang/Object;-><init>()V

    return-void
.end method


# virtual methods
.method public run()V
    .registers 8

    :try_start_0
    iget-object v0, p0, Lcom/kochava/base/n$1;->a:Lcom/kochava/base/n;

    iget-object v0, v0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->g:Lcom/kochava/base/ConsentStatusChangeListener;

    if-eqz v0, :cond_25

    iget-object v0, p0, Lcom/kochava/base/n$1;->a:Lcom/kochava/base/n;

    iget-object v0, v0, Lcom/kochava/base/n;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->g:Lcom/kochava/base/ConsentStatusChangeListener;

    invoke-interface {v0}, Lcom/kochava/base/ConsentStatusChangeListener;->onConsentStatusChange()V
    :try_end_11
    .catch Ljava/lang/Throwable; {:try_start_0 .. :try_end_11} :catch_12

    goto :goto_25

    :catch_12
    move-exception v0

    const-string v1, "TIN"

    const-string v2, "run"

    const/4 v3, 0x2

    new-array v4, v3, [Ljava/lang/Object;

    const/4 v5, 0x0

    const-string v6, "Exception in Host App"

    aput-object v6, v4, v5

    const/4 v5, 0x1

    aput-object v0, v4, v5

    invoke-static {v3, v1, v2, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :cond_25
    :goto_25
    return-void
.end method
