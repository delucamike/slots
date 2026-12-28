###### Class com.kochava.base.k (com.kochava.base.k)
.class final Lcom/kochava/base/k;
.super Lcom/kochava/base/i;


# instance fields
.field private final b:I

.field private final c:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private final d:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private final e:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private final f:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field

.field private final g:Ljava/lang/String;
    .annotation build Landroid/support/annotation/Nullable;
    .end annotation
.end field


# direct methods
.method constructor <init>(Lcom/kochava/base/h;ILjava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;Ljava/lang/String;)V
    .registers 9
    .param p1    # Lcom/kochava/base/h;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .param p3    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p4    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p5    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p6    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param
    .param p7    # Ljava/lang/String;
        .annotation build Landroid/support/annotation/Nullable;
        .end annotation
    .end param

    const/4 v0, 0x1

    invoke-direct {p0, p1, v0}, Lcom/kochava/base/i;-><init>(Lcom/kochava/base/h;Z)V

    iput p2, p0, Lcom/kochava/base/k;->b:I

    iput-object p3, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    iput-object p4, p0, Lcom/kochava/base/k;->d:Ljava/lang/String;

    iput-object p5, p0, Lcom/kochava/base/k;->e:Ljava/lang/String;

    iput-object p6, p0, Lcom/kochava/base/k;->f:Ljava/lang/String;

    iput-object p7, p0, Lcom/kochava/base/k;->g:Ljava/lang/String;

    return-void
.end method

.method private b(Lorg/json/JSONObject;)Z
    .registers 22
    .param p1    # Lorg/json/JSONObject;
        .annotation build Landroid/support/annotation/NonNull;
        .end annotation
    .end param
    .annotation build Landroid/support/annotation/CheckResult;
    .end annotation

    move-object/from16 v0, p0

    iget v1, v0, Lcom/kochava/base/k;->b:I

    const/4 v2, 0x2

    const/4 v3, 0x1

    if-eq v1, v2, :cond_e

    iget v1, v0, Lcom/kochava/base/k;->b:I

    const/4 v4, 0x3

    if-eq v1, v4, :cond_e

    return v3

    :cond_e
    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v4, "session_minimum"

    invoke-virtual {v1, v4}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    const/16 v4, 0x2d

    invoke-static {v1, v4}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v1

    iget-object v4, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v4, v4, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "session_window"

    invoke-virtual {v4, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v4

    const/16 v5, 0x258

    invoke-static {v4, v5}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v4

    if-eqz v4, :cond_1a1

    if-nez v1, :cond_34

    goto/16 :goto_1a1

    :cond_34
    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/k;->c()J

    move-result-wide v5

    const-wide/16 v7, 0x3e8

    div-long/2addr v5, v7

    long-to-int v5, v5

    iget-object v6, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v9, "session_resume_time"

    invoke-virtual {v6, v9}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    const/4 v9, 0x0

    invoke-static {v6, v9}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v6

    iget-object v10, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v10, v10, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v11, "session_pause_sent_this_window"

    invoke-virtual {v10, v11}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v10

    invoke-static {v10, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v10

    iget-object v11, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v11, v11, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v12, "session_pause_ever_sent"

    invoke-virtual {v11, v12}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v11

    invoke-static {v11, v9}, Lcom/kochava/base/d;->a(Ljava/lang/Object;Z)Z

    move-result v11

    iget v12, v0, Lcom/kochava/base/k;->b:I

    const/4 v13, 0x4

    if-ne v12, v2, :cond_106

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_state_active_count"

    invoke-virtual {v1, v2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    invoke-static {v1, v9}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v1

    iget-object v2, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v7, "session_state_active_count"

    add-int/2addr v1, v3

    invoke-static {v1}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v1

    invoke-virtual {v2, v7, v1}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    add-int/2addr v6, v4

    if-lt v5, v6, :cond_105

    const-string v1, "TBE"

    const-string v2, "processSessio"

    new-array v4, v3, [Ljava/lang/Object;

    const-string v6, "Resume: Sufficient Time"

    aput-object v6, v4, v9

    invoke-static {v13, v1, v2, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause"

    invoke-virtual {v1, v2}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v1

    invoke-static {v1}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v1

    if-eqz v1, :cond_df

    const-string v2, "TBE"

    const-string v4, "processSessio"

    new-array v6, v3, [Ljava/lang/Object;

    const-string v7, "Resume: Queuing Cached Pause"

    aput-object v7, v6, v9

    invoke-static {v13, v2, v4, v6}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v2, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v2, v1}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause"

    invoke-virtual {v1, v2}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause_ever_sent"

    invoke-static {v3}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v4

    invoke-virtual {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_state_active_count"

    invoke-static {v3}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    invoke-virtual {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_df
    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_resume_time"

    invoke-static {v5}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    invoke-virtual {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_window_uptime"

    invoke-static {v9}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    invoke-virtual {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause_sent_this_window"

    invoke-static {v9}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v4

    goto/16 :goto_19e

    :cond_105
    return v9

    :cond_106
    iget-object v2, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v2, v2, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v12, "session_window_uptime"

    invoke-virtual {v2, v12}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v2

    invoke-static {v2, v9}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v2

    int-to-long v14, v2

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/k;->c()J

    move-result-wide v16

    invoke-virtual/range {p0 .. p0}, Lcom/kochava/base/k;->a()J

    move-result-wide v18

    sub-long v16, v16, v18

    div-long v16, v16, v7

    add-long v14, v14, v16

    long-to-int v2, v14

    iget-object v7, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v7, v7, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v8, "session_window_uptime"

    invoke-static {v2}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v12

    invoke-virtual {v7, v8, v12}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    if-eqz v11, :cond_164

    if-nez v10, :cond_13b

    if-ge v2, v1, :cond_164

    add-int/2addr v6, v4

    if-lt v5, v6, :cond_13b

    goto :goto_164

    :cond_13b
    if-nez v10, :cond_156

    const-string v1, "TBE"

    const-string v2, "processSessio"

    new-array v3, v3, [Ljava/lang/Object;

    const-string v4, "Pause: Updating"

    aput-object v4, v3, v9

    invoke-static {v13, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause"

    move-object/from16 v3, p1

    invoke-virtual {v1, v2, v3}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    goto :goto_163

    :cond_156
    const-string v1, "TBE"

    const-string v2, "processSessio"

    new-array v3, v3, [Ljava/lang/Object;

    const-string v4, "Pause: Not Updating"

    aput-object v4, v3, v9

    invoke-static {v13, v1, v2, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_163
    return v9

    :cond_164
    :goto_164
    const-string v1, "TBE"

    const-string v2, "processSessio"

    new-array v4, v3, [Ljava/lang/Object;

    const-string v5, "Pause: Sending"

    aput-object v5, v4, v9

    invoke-static {v13, v1, v2, v4}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause"

    invoke-virtual {v1, v2}, Lcom/kochava/base/d;->b(Ljava/lang/String;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause_ever_sent"

    invoke-static {v3}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v4

    invoke-virtual {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_pause_sent_this_window"

    invoke-static {v3}, Ljava/lang/Boolean;->valueOf(Z)Ljava/lang/Boolean;

    move-result-object v4

    invoke-virtual {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    iget-object v1, v0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v1, v1, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v2, "session_state_active_count"

    invoke-static {v9}, Ljava/lang/Integer;->valueOf(I)Ljava/lang/Integer;

    move-result-object v4

    :goto_19e
    invoke-virtual {v1, v2, v4}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;)V

    :cond_1a1
    :goto_1a1
    return v3
.end method


# virtual methods
.method public final run()V
    .registers 10

    const-string v0, "TBE"

    const-string v1, "run"

    const/4 v2, 0x0

    new-array v3, v2, [Ljava/lang/Object;

    const/4 v4, 0x4

    invoke-static {v4, v0, v1, v3}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    iget-object v0, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v0}, Lcom/kochava/base/d;->e()I

    move-result v0

    const/4 v1, 0x1

    const/16 v3, 0x3e8

    if-lt v0, v3, :cond_38

    const/4 v0, 0x2

    const-string v3, "TBE"

    const-string v4, "run"

    new-array v1, v1, [Ljava/lang/Object;

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    const-string v6, "Database Full. Dropping: "

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    iget-object v6, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    aput-object v5, v1, v2

    invoke-static {v0, v3, v4, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_38
    iget-object v0, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v3, "eventname_blacklist"

    invoke-virtual {v0, v3}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    invoke-static {v0}, Lcom/kochava/base/d;->g(Ljava/lang/Object;)Lorg/json/JSONArray;

    move-result-object v0

    const/4 v3, 0x3

    if-eqz v0, :cond_74

    iget-object v5, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    if-eqz v5, :cond_74

    iget-object v5, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    invoke-static {v0, v5}, Lcom/kochava/base/d;->a(Lorg/json/JSONArray;Ljava/lang/String;)Z

    move-result v0

    if-eqz v0, :cond_74

    const-string v0, "TBE"

    const-string v4, "run"

    new-array v1, v1, [Ljava/lang/Object;

    new-instance v5, Ljava/lang/StringBuilder;

    invoke-direct {v5}, Ljava/lang/StringBuilder;-><init>()V

    iget-object v6, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    const-string v6, " blacklisted"

    invoke-virtual {v5, v6}, Ljava/lang/StringBuilder;->append(Ljava/lang/String;)Ljava/lang/StringBuilder;

    invoke-virtual {v5}, Ljava/lang/StringBuilder;->toString()Ljava/lang/String;

    move-result-object v5

    aput-object v5, v1, v2

    invoke-static {v3, v0, v4, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void

    :cond_74
    new-instance v0, Lorg/json/JSONObject;

    invoke-direct {v0}, Lorg/json/JSONObject;-><init>()V

    iget-object v5, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    if-eqz v5, :cond_84

    const-string v5, "event_name"

    iget-object v6, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    invoke-static {v5, v6, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_84
    iget-object v5, p0, Lcom/kochava/base/k;->d:Ljava/lang/String;

    if-eqz v5, :cond_e5

    iget-object v5, p0, Lcom/kochava/base/k;->d:Ljava/lang/String;

    invoke-static {v5}, Lcom/kochava/base/d;->f(Ljava/lang/Object;)Lorg/json/JSONObject;

    move-result-object v5

    if-eqz v5, :cond_de

    const-string v6, "Consent Granted"

    iget-object v7, p0, Lcom/kochava/base/k;->c:Ljava/lang/String;

    invoke-virtual {v6, v7}, Ljava/lang/String;->equals(Ljava/lang/Object;)Z

    move-result v6

    if-eqz v6, :cond_d8

    iget-object v6, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-boolean v6, v6, Lcom/kochava/base/h;->o:Z

    if-eqz v6, :cond_d8

    const-string v6, "content_id"

    invoke-virtual {v5, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    if-nez v6, :cond_b5

    const-string v6, "content_id"

    iget-object v7, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v7, v7, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v7}, Lcom/kochava/base/b;->g()Ljava/lang/String;

    move-result-object v7

    invoke-static {v6, v7, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_b5
    iget-object v6, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v6}, Lcom/kochava/base/b;->e()Z

    move-result v6

    if-eqz v6, :cond_d8

    const-string v6, "date"

    invoke-virtual {v5, v6}, Lorg/json/JSONObject;->opt(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v6

    if-nez v6, :cond_d8

    const-string v6, "date"

    iget-object v7, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v7, v7, Lcom/kochava/base/h;->i:Lcom/kochava/base/b;

    invoke-interface {v7}, Lcom/kochava/base/b;->f()J

    move-result-wide v7

    invoke-static {v7, v8}, Ljava/lang/Long;->toString(J)Ljava/lang/String;

    move-result-object v7

    invoke-static {v6, v7, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_d8
    const-string v6, "event_data"

    invoke-static {v6, v5, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    goto :goto_e5

    :cond_de
    const-string v5, "event_data"

    iget-object v6, p0, Lcom/kochava/base/k;->d:Ljava/lang/String;

    invoke-static {v5, v6, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_e5
    :goto_e5
    iget-object v5, p0, Lcom/kochava/base/k;->e:Ljava/lang/String;

    if-eqz v5, :cond_105

    iget-object v5, p0, Lcom/kochava/base/k;->f:Ljava/lang/String;

    if-eqz v5, :cond_105

    new-instance v5, Lorg/json/JSONObject;

    invoke-direct {v5}, Lorg/json/JSONObject;-><init>()V

    const-string v6, "purchaseData"

    iget-object v7, p0, Lcom/kochava/base/k;->e:Ljava/lang/String;

    invoke-static {v6, v7, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v6, "dataSignature"

    iget-object v7, p0, Lcom/kochava/base/k;->f:Ljava/lang/String;

    invoke-static {v6, v7, v5}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    const-string v6, "receipt"

    invoke-static {v6, v5, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_105
    iget-object v5, p0, Lcom/kochava/base/k;->g:Ljava/lang/String;

    if-eqz v5, :cond_110

    const-string v5, "uri"

    iget-object v6, p0, Lcom/kochava/base/k;->g:Ljava/lang/String;

    invoke-static {v5, v6, v0}, Lcom/kochava/base/d;->a(Ljava/lang/String;Ljava/lang/Object;Lorg/json/JSONObject;)V

    :cond_110
    new-instance v5, Lorg/json/JSONObject;

    invoke-direct {v5}, Lorg/json/JSONObject;-><init>()V

    iget v6, p0, Lcom/kochava/base/k;->b:I

    invoke-virtual {p0, v6, v5, v0}, Lcom/kochava/base/k;->a(ILorg/json/JSONObject;Lorg/json/JSONObject;)V

    invoke-direct {p0, v5}, Lcom/kochava/base/k;->b(Lorg/json/JSONObject;)Z

    move-result v0

    if-eqz v0, :cond_128

    iget-object v6, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v6, v6, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v6, v5}, Lcom/kochava/base/d;->b(Lorg/json/JSONObject;)V

    goto :goto_135

    :cond_128
    const-string v5, "TBE"

    const-string v6, "run"

    new-array v7, v1, [Ljava/lang/Object;

    const-string v8, "Not sending deferred/dropped event."

    aput-object v8, v7, v2

    invoke-static {v4, v5, v6, v7}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    :goto_135
    if-nez v0, :cond_13b

    iget v0, p0, Lcom/kochava/base/k;->b:I

    if-ne v0, v3, :cond_160

    :cond_13b
    iget-object v0, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v0, v0, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    const-string v5, "batch_max_quantity"

    invoke-virtual {v0, v5}, Lcom/kochava/base/d;->c(Ljava/lang/String;)Ljava/lang/Object;

    move-result-object v0

    const/16 v5, 0x19

    invoke-static {v0, v5}, Lcom/kochava/base/d;->b(Ljava/lang/Object;I)I

    move-result v0

    iget-object v5, p0, Lcom/kochava/base/k;->a:Lcom/kochava/base/h;

    iget-object v5, v5, Lcom/kochava/base/h;->d:Lcom/kochava/base/d;

    invoke-virtual {v5}, Lcom/kochava/base/d;->e()I

    move-result v5

    if-ge v5, v0, :cond_15c

    iget v0, p0, Lcom/kochava/base/k;->b:I

    if-ne v0, v3, :cond_15a

    goto :goto_15c

    :cond_15a
    const/4 v0, 0x0

    goto :goto_15d

    :cond_15c
    :goto_15c
    const/4 v0, 0x1

    :goto_15d
    invoke-virtual {p0, v0}, Lcom/kochava/base/k;->a(Z)V

    :cond_160
    const-string v0, "TBE"

    const-string v3, "run"

    new-array v1, v1, [Ljava/lang/Object;

    const-string v5, "Complete"

    aput-object v5, v1, v2

    invoke-static {v4, v0, v3, v1}, Lcom/kochava/base/Tracker;->a(ILjava/lang/String;Ljava/lang/String;[Ljava/lang/Object;)V

    return-void
.end method
