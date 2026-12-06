namespace GestionLaboratoire;

partial class FormConnexion
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private Label lblLogin;
    private Label lblMotDePasse;
    private TextBox txtLogin;
    private TextBox txtMotDePasse;
    private CheckBox chkAfficher;
    private Button btnConnexion;
    private Button btnQuitter;
    private Button btnCreerCompte;
    private Label lblAide;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitre = new Label();
        lblLogin = new Label();
        lblMotDePasse = new Label();
        txtLogin = new TextBox();
        txtMotDePasse = new TextBox();
        chkAfficher = new CheckBox();
        btnConnexion = new Button();
        btnQuitter = new Button();
        btnCreerCompte = new Button();
        lblAide = new Label();
        pnlHeader.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = Color.FromArgb(13, 110, 138);
        pnlHeader.Controls.Add(lblTitre);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(420, 62);
        pnlHeader.TabIndex = 0;

        // lblTitre
        lblTitre.AutoSize = true;
        lblTitre.Font = new System.Drawing.Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(25, 17);
        lblTitre.Name = "lblTitre";
        lblTitre.Size = new Size(260, 25);
        lblTitre.TabIndex = 0;
        lblTitre.Text = "Connexion - Laboratoire";

        // lblLogin
        lblLogin.AutoSize = true;
        lblLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblLogin.ForeColor = Color.FromArgb(45, 55, 72);
        lblLogin.Location = new Point(30, 90);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(80, 17);
        lblLogin.TabIndex = 1;
        lblLogin.Text = "Identifiant :";

        // txtLogin
        txtLogin.BackColor = Color.White;
        txtLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtLogin.Location = new Point(145, 87);
        txtLogin.Name = "txtLogin";
        txtLogin.PlaceholderText = "Ex : admin";
        txtLogin.Size = new Size(235, 24);
        txtLogin.TabIndex = 0;

        // lblMotDePasse
        lblMotDePasse.AutoSize = true;
        lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMotDePasse.ForeColor = Color.FromArgb(45, 55, 72);
        lblMotDePasse.Location = new Point(30, 130);
        lblMotDePasse.Name = "lblMotDePasse";
        lblMotDePasse.Size = new Size(100, 17);
        lblMotDePasse.TabIndex = 3;
        lblMotDePasse.Text = "Mot de passe :";

        // txtMotDePasse
        txtMotDePasse.BackColor = Color.White;
        txtMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtMotDePasse.Location = new Point(145, 127);
        txtMotDePasse.Name = "txtMotDePasse";
        txtMotDePasse.Size = new Size(235, 24);
        txtMotDePasse.TabIndex = 1;
        txtMotDePasse.UseSystemPasswordChar = true;

        // chkAfficher
        chkAfficher.AutoSize = true;
        chkAfficher.Font = new System.Drawing.Font("Segoe UI", 9F);
        chkAfficher.ForeColor = Color.FromArgb(45, 55, 72);
        chkAfficher.Location = new Point(145, 160);
        chkAfficher.Name = "chkAfficher";
        chkAfficher.Size = new Size(170, 19);
        chkAfficher.TabIndex = 2;
        chkAfficher.Text = "Afficher le mot de passe";
        chkAfficher.UseVisualStyleBackColor = true;
        chkAfficher.CheckedChanged += chkAfficher_CheckedChanged;

        // btnConnexion
        btnConnexion.BackColor = Color.FromArgb(22, 163, 74);
        btnConnexion.Cursor = Cursors.Hand;
        btnConnexion.FlatAppearance.BorderSize = 0;
        btnConnexion.FlatStyle = FlatStyle.Flat;
        btnConnexion.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnConnexion.ForeColor = Color.White;
        btnConnexion.Location = new Point(145, 195);
        btnConnexion.Name = "btnConnexion";
        btnConnexion.Size = new Size(115, 36);
        btnConnexion.TabIndex = 3;
        btnConnexion.Text = "Se connecter";
        btnConnexion.UseVisualStyleBackColor = false;
        btnConnexion.Click += btnConnexion_Click;

        // btnQuitter
        btnQuitter.BackColor = Color.FromArgb(100, 116, 139);
        btnQuitter.Cursor = Cursors.Hand;
        btnQuitter.FlatAppearance.BorderSize = 0;
        btnQuitter.FlatStyle = FlatStyle.Flat;
        btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnQuitter.ForeColor = Color.White;
        btnQuitter.Location = new Point(265, 195);
        btnQuitter.Name = "btnQuitter";
        btnQuitter.Size = new Size(115, 36);
        btnQuitter.TabIndex = 4;
        btnQuitter.Text = "Quitter";
        btnQuitter.UseVisualStyleBackColor = false;
        btnQuitter.Click += btnQuitter_Click;

        // btnCreerCompte
        btnCreerCompte.BackColor = Color.FromArgb(15, 118, 110);
        btnCreerCompte.Cursor = Cursors.Hand;
        btnCreerCompte.FlatAppearance.BorderSize = 0;
        btnCreerCompte.FlatStyle = FlatStyle.Flat;
        btnCreerCompte.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCreerCompte.ForeColor = Color.White;
        btnCreerCompte.Location = new Point(145, 241);
        btnCreerCompte.Name = "btnCreerCompte";
        btnCreerCompte.Size = new Size(235, 36);
        btnCreerCompte.TabIndex = 5;
        btnCreerCompte.Text = "Créer un nouveau compte";
        btnCreerCompte.UseVisualStyleBackColor = false;
        btnCreerCompte.Click += btnCreerCompte_Click;
        // FormConnexion
        AcceptButton = btnConnexion;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = btnQuitter;
        ClientSize = new Size(420, 342);
        Controls.Add(pnlHeader);
        Controls.Add(lblLogin);
        Controls.Add(txtLogin);
        Controls.Add(lblMotDePasse);
        Controls.Add(txtMotDePasse);
        Controls.Add(chkAfficher);
        Controls.Add(btnConnexion);
        Controls.Add(btnQuitter);
        Controls.Add(btnCreerCompte);
        Controls.Add(lblAide);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormConnexion";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Connexion";
        Load += FormConnexion_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}