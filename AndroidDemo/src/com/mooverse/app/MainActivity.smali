.class public Lcom/mooverse/app/MainActivity;
.super Landroid/app/Activity;
.source "MainActivity.smali"

.implements Landroid/view/View$OnClickListener;
.implements Ljava/lang/Runnable;

.field private mUsername:Landroid/widget/EditText;
.field private mPassword:Landroid/widget/EditText;
.field private mError:Landroid/widget/TextView;

.method public constructor <init>()V
    .locals 1
    invoke-direct {p0}, Landroid/app/Activity;-><init>()V
    return-void
.end method

.method protected onCreate(Landroid/os/Bundle;)V
    .locals 1
    invoke-super {p0, p1}, Landroid/app/Activity;->onCreate(Landroid/os/Bundle;)V
    invoke-virtual {p0}, Lcom/mooverse/app/MainActivity;->showLogin()V
    return-void
.end method

.method public onClick(Landroid/view/View;)V
    .locals 5
    invoke-virtual {p1}, Landroid/view/View;->getId()I
    move-result v0
    const/4 v1, 0x1
    if-ne v0, v1, :join_done

    iget-object v0, p0, Lcom/mooverse/app/MainActivity;->mUsername:Landroid/widget/EditText;
    invoke-virtual {v0}, Landroid/widget/EditText;->getText()Landroid/text/Editable;
    move-result-object v0
    invoke-virtual {v0}, Ljava/lang/Object;->toString()Ljava/lang/String;
    move-result-object v0
    invoke-virtual {v0}, Ljava/lang/String;->trim()Ljava/lang/String;
    move-result-object v0

    iget-object v1, p0, Lcom/mooverse/app/MainActivity;->mPassword:Landroid/widget/EditText;
    invoke-virtual {v1}, Landroid/widget/EditText;->getText()Landroid/text/Editable;
    move-result-object v1
    invoke-virtual {v1}, Ljava/lang/Object;->toString()Ljava/lang/String;
    move-result-object v1
    invoke-virtual {v1}, Ljava/lang/String;->trim()Ljava/lang/String;
    move-result-object v1

    invoke-virtual {v0}, Ljava/lang/String;->length()I
    move-result v2
    if-nez v2, :check_password
    iget-object v2, p0, Lcom/mooverse/app/MainActivity;->mError:Landroid/widget/TextView;
    const-string v3, "ENTER A DEMO USERNAME AND PASSWORD"
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    goto :join_done

    :check_password
    invoke-virtual {v1}, Ljava/lang/String;->length()I
    move-result v2
    if-nez v2, :valid_login
    iget-object v2, p0, Lcom/mooverse/app/MainActivity;->mError:Landroid/widget/TextView;
    const-string v3, "ENTER A DEMO USERNAME AND PASSWORD"
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    goto :join_done

    :valid_login
    iget-object v2, p0, Lcom/mooverse/app/MainActivity;->mError:Landroid/widget/TextView;
    const-string v3, ""
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    invoke-virtual {p0}, Lcom/mooverse/app/MainActivity;->showSplash()V

    :join_done
    return-void
.end method

.method public run()V
    .locals 1
    invoke-virtual {p0}, Lcom/mooverse/app/MainActivity;->showLobby()V
    return-void
.end method

.method public showLogin()V
    .locals 12

    new-instance v0, Landroid/widget/LinearLayout;
    invoke-direct {v0, p0}, Landroid/widget/LinearLayout;-><init>(Landroid/content/Context;)V
    const/4 v1, 0x1
    invoke-virtual {v0, v1}, Landroid/widget/LinearLayout;->setOrientation(I)V
    const/16 v2, 0x11
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->setGravity(I)V
    const v3, -0xf0f10
    invoke-virtual {v0, v3}, Landroid/widget/LinearLayout;->setBackgroundColor(I)V

    new-instance v2, Landroid/widget/LinearLayout;
    invoke-direct {v2, p0}, Landroid/widget/LinearLayout;-><init>(Landroid/content/Context;)V
    invoke-virtual {v2, v1}, Landroid/widget/LinearLayout;->setOrientation(I)V
    invoke-virtual {v2, v1}, Landroid/widget/LinearLayout;->setGravity(I)V
    const/16 v3, 0x30
    const/16 v4, 0x30
    const/16 v5, 0x30
    const/16 v6, 0x30
    invoke-virtual {v2, v3, v4, v5, v6}, Landroid/widget/LinearLayout;->setPadding(IIII)V
    const v3, -0xe1e10
    invoke-virtual {v2, v3}, Landroid/widget/LinearLayout;->setBackgroundColor(I)V

    new-instance v3, Landroid/widget/TextView;
    invoke-direct {v3, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    const-string v4, "mooVERSE"
    invoke-virtual {v3, v4}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    const v4, 0x42000000
    invoke-virtual {v3, v4}, Landroid/widget/TextView;->setTextSize(F)V
    invoke-virtual {v3, v1}, Landroid/widget/TextView;->setGravity(I)V
    const/4 v4, -0x1
    invoke-virtual {v3, v4}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v2, v3}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v3, Landroid/widget/TextView;
    invoke-direct {v3, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    const-string v5, "DEMO LOGIN - not a real account"
    invoke-virtual {v3, v5}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    const v5, 0x41800000
    invoke-virtual {v3, v5}, Landroid/widget/TextView;->setTextSize(F)V
    invoke-virtual {v3, v1}, Landroid/widget/TextView;->setGravity(I)V
    const v5, -0x777778
    invoke-virtual {v3, v5}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v2, v3}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v3, Landroid/widget/EditText;
    invoke-direct {v3, p0}, Landroid/widget/EditText;-><init>(Landroid/content/Context;)V
    iput-object v3, p0, Lcom/mooverse/app/MainActivity;->mUsername:Landroid/widget/EditText;
    iget-object v3, p0, Lcom/mooverse/app/MainActivity;->mUsername:Landroid/widget/EditText;
    const-string v5, "Username"
    invoke-virtual {v3, v5}, Landroid/widget/EditText;->setHint(Ljava/lang/CharSequence;)V
    iget-object v3, p0, Lcom/mooverse/app/MainActivity;->mUsername:Landroid/widget/EditText;
    const v5, -0x333334
    invoke-virtual {v3, v5}, Landroid/widget/EditText;->setHintTextColor(I)V
    invoke-virtual {v3, v4}, Landroid/widget/EditText;->setTextColor(I)V
    invoke-virtual {v2, v3}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v3, Landroid/widget/EditText;
    invoke-direct {v3, p0}, Landroid/widget/EditText;-><init>(Landroid/content/Context;)V
    iput-object v3, p0, Lcom/mooverse/app/MainActivity;->mPassword:Landroid/widget/EditText;
    iget-object v3, p0, Lcom/mooverse/app/MainActivity;->mPassword:Landroid/widget/EditText;
    const-string v5, "Password"
    invoke-virtual {v3, v5}, Landroid/widget/EditText;->setHint(Ljava/lang/CharSequence;)V
    const/16 v5, 0x81
    invoke-virtual {v3, v5}, Landroid/widget/EditText;->setInputType(I)V
    invoke-virtual {v3, v4}, Landroid/widget/EditText;->setTextColor(I)V
    invoke-virtual {v2, v3}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v3, Landroid/widget/TextView;
    invoke-direct {v3, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    iput-object v3, p0, Lcom/mooverse/app/MainActivity;->mError:Landroid/widget/TextView;
    iget-object v3, p0, Lcom/mooverse/app/MainActivity;->mError:Landroid/widget/TextView;
    const v5, -0x55ff55
    invoke-virtual {v3, v5}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v3, v1}, Landroid/widget/TextView;->setGravity(I)V
    invoke-virtual {v2, v3}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v3, Landroid/widget/Button;
    invoke-direct {v3, p0}, Landroid/widget/Button;-><init>(Landroid/content/Context;)V
    const/4 v5, 0x1
    invoke-virtual {v3, v5}, Landroid/widget/Button;->setId(I)V
    const-string v6, "JOIN"
    invoke-virtual {v3, v6}, Landroid/widget/Button;->setText(Ljava/lang/CharSequence;)V
    const v6, 0x41a80000
    invoke-virtual {v3, v6}, Landroid/widget/Button;->setTextSize(F)V
    const v6, -0x55aacc
    invoke-virtual {v3, v6}, Landroid/widget/Button;->setBackgroundColor(I)V
    invoke-virtual {v3, p0}, Landroid/widget/Button;->setOnClickListener(Landroid/view/View$OnClickListener;)V
    invoke-virtual {v2, v3}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V
    invoke-virtual {p0, v0}, Lcom/mooverse/app/MainActivity;->setContentView(Landroid/view/View;)V
    return-void
.end method

.method public showSplash()V
    .locals 5
    new-instance v0, Landroid/widget/LinearLayout;
    invoke-direct {v0, p0}, Landroid/widget/LinearLayout;-><init>(Landroid/content/Context;)V
    const/4 v1, 0x1
    invoke-virtual {v0, v1}, Landroid/widget/LinearLayout;->setOrientation(I)V
    const/16 v2, 0x11
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->setGravity(I)V
    const v2, -0xf0f10
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->setBackgroundColor(I)V

    new-instance v2, Landroid/widget/TextView;
    invoke-direct {v2, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    const-string v3, "mooVERSE"
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    const v3, 0x42800000
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextSize(F)V
    invoke-virtual {v2, v1}, Landroid/widget/TextView;->setGravity(I)V
    const/4 v3, -0x1
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v2, Landroid/widget/TextView;
    invoke-direct {v2, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    const-string v3, "FIND YOUR VERSE"
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    const v3, 0x41900000
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextSize(F)V
    invoke-virtual {v2, v1}, Landroid/widget/TextView;->setGravity(I)V
    const v3, -0x777778
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    invoke-virtual {p0, v0}, Lcom/mooverse/app/MainActivity;->setContentView(Landroid/view/View;)V
    new-instance v0, Landroid/os/Handler;
    invoke-direct {v0}, Landroid/os/Handler;-><init>()V
    const-wide/16 v1, 0x5dc
    invoke-virtual {v0, p0, v1, v2}, Landroid/os/Handler;->postDelayed(Ljava/lang/Runnable;J)Z
    return-void
.end method

.method public showLobby()V
    .locals 8
    new-instance v0, Landroid/widget/LinearLayout;
    invoke-direct {v0, p0}, Landroid/widget/LinearLayout;-><init>(Landroid/content/Context;)V
    const/4 v1, 0x1
    invoke-virtual {v0, v1}, Landroid/widget/LinearLayout;->setOrientation(I)V
    const/16 v2, 0x11
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->setGravity(I)V
    const v2, -0xf0f10
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->setBackgroundColor(I)V

    new-instance v2, Landroid/widget/TextView;
    invoke-direct {v2, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    const-string v3, "mooVERSE REC CENTER"
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    const v3, 0x41d00000
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextSize(F)V
    invoke-virtual {v2, v1}, Landroid/widget/TextView;->setGravity(I)V
    const/4 v3, -0x1
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v2, Landroid/widget/TextView;
    invoke-direct {v2, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    const-string v3, "HANG OUT  -  PLAY  -  CHILL"
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    const v3, 0x41900000
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextSize(F)V
    invoke-virtual {v2, v1}, Landroid/widget/TextView;->setGravity(I)V
    const v3, -0x55aa88
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    new-instance v2, Landroid/widget/TextView;
    invoke-direct {v2, p0}, Landroid/widget/TextView;-><init>(Landroid/content/Context;)V
    const-string v3, "LOBBY READY"
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setText(Ljava/lang/CharSequence;)V
    const v3, 0x41800000
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextSize(F)V
    invoke-virtual {v2, v1}, Landroid/widget/TextView;->setGravity(I)V
    const v3, -0x777778
    invoke-virtual {v2, v3}, Landroid/widget/TextView;->setTextColor(I)V
    invoke-virtual {v0, v2}, Landroid/widget/LinearLayout;->addView(Landroid/view/View;)V

    invoke-virtual {p0, v0}, Lcom/mooverse/app/MainActivity;->setContentView(Landroid/view/View;)V
    return-void
.end method
