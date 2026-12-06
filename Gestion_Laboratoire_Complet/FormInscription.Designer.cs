using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace GestionLaboratoire;

partial class FormInscription
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private Label lblRole;
    private ComboBox cmbRole;
    private Label lblNom;
    private TextBox txtNom;
    private Label lblPrenom;
    private TextBox txtPrenom;
    private Label lblMatricule;
    private TextBox txtMatricule;
    private Label lblSpecialite;
    private TextBox txtSpecialite;
    private Label lblLogin;
    private TextBox txtLogin;
    private Label lblMotDePasse;
    private TextBox txtMotDePasse;
    private Label lblConfirmation;
    private TextBox txtConfirmation;
    private Button btnCreer;
    private Button btnAnnuler;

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
        lblRole = new Label();
        cmbRole = new ComboBox();
        lblNom = new Label();
        txtNom = new TextBox();
        lblPrenom = new Label();
        txtPrenom = new TextBox();
        lblMatricule = new Label();
        txtMatricule = new TextBox();
        lblSpecialite = new Label();
        txtSpecialite = new TextBox();
        lblLogin = new Label();
        txtLogin = new TextBox();
        lblMotDePasse = new Label();
        txtMotDePasse = new TextBox();
        lblConfirmation = new Label();
        txtConfirmation = new TextBox();
        btnCreer = new Button();
        btnAnnuler = new Button();
        pnlHeader.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Name = "pnlHeader";
        pnlHeader.BackColor = Color.FromArgb(13, 110, 138);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Size = new Size(460, 54);
        pnlHeader.TabIndex = 0;

        // lblTitre
        lblTitre.Name = "lblTitre";
        lblTitre.AutoSize = true;
        lblTitre.Font = new System.Drawing.Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(25, 14);
        lblTitre.Text = "Créer un nouveau compte";
        lblTitre.TabIndex = 1;

        // lblRole
        lblRole.Name = "lblRole";
        lblRole.AutoSize = true;
        lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRole.ForeColor = Color.FromArgb(45, 55, 72);
        lblRole.Location = new Point(25, 75);
        lblRole.Text = "Rôle :";
        lblRole.TabIndex = 2;

        // cmbRole
        cmbRole.Name = "cmbRole";
        cmbRole.BackColor = Color.White;
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbRole.Items.AddRange(new object[] { "Secrétaire", "Technicien Labo", "Comptable", "Médecin", "Administrateur" });
        cmbRole.Location = new Point(175, 72);
        cmbRole.Size = new Size(250, 25);
        cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
        cmbRole.TabIndex = 3;

        // lblNom
        lblNom.Name = "lblNom";
        lblNom.AutoSize = true;
        lblNom.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNom.ForeColor = Color.FromArgb(45, 55, 72);
        lblNom.Location = new Point(25, 115);
        lblNom.Text = "Nom :";
        lblNom.TabIndex = 4;

        // txtNom
        txtNom.Name = "txtNom";
        txtNom.BackColor = Color.White;
        txtNom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtNom.Location = new Point(175, 112);
        txtNom.Size = new Size(250, 24);
        txtNom.TabIndex = 5;

        // lblPrenom
        lblPrenom.Name = "lblPrenom";
        lblPrenom.AutoSize = true;
        lblPrenom.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPrenom.ForeColor = Color.FromArgb(45, 55, 72);
        lblPrenom.Location = new Point(25, 155);
        lblPrenom.Text = "Prénom :";
        lblPrenom.TabIndex = 6;

        // txtPrenom
        txtPrenom.Name = "txtPrenom";
        txtPrenom.BackColor = Color.White;
        txtPrenom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtPrenom.Location = new Point(175, 152);
        txtPrenom.Size = new Size(250, 24);
        txtPrenom.TabIndex = 7;

        // lblMatricule
        lblMatricule.Name = "lblMatricule";
        lblMatricule.AutoSize = true;
        lblMatricule.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMatricule.ForeColor = Color.FromArgb(45, 55, 72);
        lblMatricule.Location = new Point(25, 195);
        lblMatricule.Text = "Matricule :";
        lblMatricule.TabIndex = 8;

        // txtMatricule
        txtMatricule.Name = "txtMatricule";
        txtMatricule.BackColor = Color.White;
        txtMatricule.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtMatricule.Location = new Point(175, 192);
        txtMatricule.PlaceholderText = "Ex : SEC002, TEC002, MED002...";
        txtMatricule.Size = new Size(250, 24);
        txtMatricule.TabIndex = 9;

        // lblSpecialite
        lblSpecialite.Name = "lblSpecialite";
        lblSpecialite.AutoSize = true;
        lblSpecialite.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSpecialite.ForeColor = Color.FromArgb(45, 55, 72);
        lblSpecialite.Location = new Point(25, 235);
        lblSpecialite.Text = "Spécialité :";
        lblSpecialite.TabIndex = 10;

        // txtSpecialite
        txtSpecialite.Name = "txtSpecialite";
        txtSpecialite.BackColor = Color.White;
        txtSpecialite.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtSpecialite.Location = new Point(175, 232);
        txtSpecialite.PlaceholderText = "Pour Technicien ou Médecin";
        txtSpecialite.Size = new Size(250, 24);
        txtSpecialite.TabIndex = 11;

        // lblLogin
        lblLogin.Name = "lblLogin";
        lblLogin.AutoSize = true;
        lblLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblLogin.ForeColor = Color.FromArgb(45, 55, 72);
        lblLogin.Location = new Point(25, 275);
        lblLogin.Text = "Login :";
        lblLogin.TabIndex = 12;

        // txtLogin
        txtLogin.Name = "txtLogin";
        txtLogin.BackColor = Color.White;
        txtLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtLogin.Location = new Point(175, 272);
        txtLogin.PlaceholderText = "Identifiant de connexion";
        txtLogin.Size = new Size(250, 24);
        txtLogin.TabIndex = 13;

        // lblMotDePasse
        lblMotDePasse.Name = "lblMotDePasse";
        lblMotDePasse.AutoSize = true;
        lblMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMotDePasse.ForeColor = Color.FromArgb(45, 55, 72);
        lblMotDePasse.Location = new Point(25, 315);
        lblMotDePasse.Text = "Mot de passe :";
        lblMotDePasse.TabIndex = 14;

        // txtMotDePasse
        txtMotDePasse.Name = "txtMotDePasse";
        txtMotDePasse.BackColor = Color.White;
        txtMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtMotDePasse.Location = new Point(175, 312);
        txtMotDePasse.Size = new Size(250, 24);
        txtMotDePasse.UseSystemPasswordChar = true;
        txtMotDePasse.TabIndex = 15;

        // lblConfirmation
        lblConfirmation.Name = "lblConfirmation";
        lblConfirmation.AutoSize = true;
        lblConfirmation.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblConfirmation.ForeColor = Color.FromArgb(45, 55, 72);
        lblConfirmation.Location = new Point(25, 355);
        lblConfirmation.Text = "Confirmer :";
        lblConfirmation.TabIndex = 16;

        // txtConfirmation
        txtConfirmation.Name = "txtConfirmation";
        txtConfirmation.BackColor = Color.White;
        txtConfirmation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtConfirmation.Location = new Point(175, 352);
        txtConfirmation.Size = new Size(250, 24);
        txtConfirmation.UseSystemPasswordChar = true;
        txtConfirmation.TabIndex = 17;

        // btnCreer
        btnCreer.Name = "btnCreer";
        btnCreer.BackColor = Color.FromArgb(22, 163, 74);
        btnCreer.Cursor = Cursors.Hand;
        btnCreer.FlatAppearance.BorderSize = 0;
        btnCreer.FlatStyle = FlatStyle.Flat;
        btnCreer.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
        btnCreer.ForeColor = Color.White;
        btnCreer.Location = new Point(175, 402);
        btnCreer.Size = new Size(140, 38);
        btnCreer.Text = "Créer le compte";
        btnCreer.UseVisualStyleBackColor = false;
        btnCreer.Click += btnCreer_Click;
        btnCreer.TabIndex = 18;

        // btnAnnuler
        btnAnnuler.Name = "btnAnnuler";
        btnAnnuler.BackColor = Color.FromArgb(100, 116, 139);
        btnAnnuler.Cursor = Cursors.Hand;
        btnAnnuler.FlatAppearance.BorderSize = 0;
        btnAnnuler.FlatStyle = FlatStyle.Flat;
        btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
        btnAnnuler.ForeColor = Color.White;
        btnAnnuler.Location = new Point(325, 402);
        btnAnnuler.Size = new Size(100, 38);
        btnAnnuler.Text = "Annuler";
        btnAnnuler.UseVisualStyleBackColor = false;
        btnAnnuler.DialogResult = DialogResult.Cancel;
        btnAnnuler.TabIndex = 19;

        // FormInscription
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnCreer;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = btnAnnuler;
        ClientSize = new Size(460, 465);
        Controls.Add(pnlHeader);
        pnlHeader.Controls.Add(lblTitre);
        Controls.Add(lblRole);
        Controls.Add(cmbRole);
        Controls.Add(lblNom);
        Controls.Add(txtNom);
        Controls.Add(lblPrenom);
        Controls.Add(txtPrenom);
        Controls.Add(lblMatricule);
        Controls.Add(txtMatricule);
        Controls.Add(lblSpecialite);
        Controls.Add(txtSpecialite);
        Controls.Add(lblLogin);
        Controls.Add(txtLogin);
        Controls.Add(lblMotDePasse);
        Controls.Add(txtMotDePasse);
        Controls.Add(lblConfirmation);
        Controls.Add(txtConfirmation);
        Controls.Add(btnCreer);
        Controls.Add(btnAnnuler);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormInscription";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Inscription - Nouveau Compte";
        Load += FormInscription_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}