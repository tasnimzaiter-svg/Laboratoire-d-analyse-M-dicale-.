namespace GestionLaboratoire;

partial class FormMenuPrincipal
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private Label lblUtilisateur;
    private Panel pnlCartePatients;
    private Label lblNbPatients;
    private Label lblTxtPatients;
    private Panel pnlCarteAttente;
    private Label lblNbAttente;
    private Label lblTxtAttente;
    private Panel pnlCarteValidees;
    private Label lblNbValidees;
    private Label lblTxtValidees;
    private Panel pnlCarteImpayees;
    private Label lblNbImpayees;
    private Label lblTxtImpayees;
    private Button btnPatients;
    private Button btnAnalyses;
    private Button btnMedecins;
    private Button btnFacturation;
    private Button btnReferentiels;
    private Button btnDeconnexion;
    private Button btnFermer;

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
        lblUtilisateur = new Label();
        pnlCartePatients = new Panel();
        lblNbPatients = new Label();
        lblTxtPatients = new Label();
        pnlCarteAttente = new Panel();
        lblNbAttente = new Label();
        lblTxtAttente = new Label();
        pnlCarteValidees = new Panel();
        lblNbValidees = new Label();
        lblTxtValidees = new Label();
        pnlCarteImpayees = new Panel();
        lblNbImpayees = new Label();
        lblTxtImpayees = new Label();
        btnPatients = new Button();
        btnAnalyses = new Button();
        btnMedecins = new Button();
        btnFacturation = new Button();
        btnReferentiels = new Button();
        btnDeconnexion = new Button();
        btnFermer = new Button();
        pnlHeader.SuspendLayout();
        pnlCartePatients.SuspendLayout();
        pnlCarteAttente.SuspendLayout();
        pnlCarteValidees.SuspendLayout();
        pnlCarteImpayees.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Name = "pnlHeader";
        pnlHeader.BackColor = Color.FromArgb(13, 110, 138);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Size = new Size(800, 62);
        pnlHeader.TabIndex = 0;

        // lblTitre
        lblTitre.Name = "lblTitre";
        lblTitre.AutoSize = true;
        lblTitre.Font = new System.Drawing.Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(25, 17);
        lblTitre.Text = "Gestion de Laboratoire";
        lblTitre.TabIndex = 1;

        // lblUtilisateur
        lblUtilisateur.Name = "lblUtilisateur";
        lblUtilisateur.AutoSize = false;
        lblUtilisateur.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUtilisateur.ForeColor = Color.White;
        lblUtilisateur.Location = new Point(425, 11);
        lblUtilisateur.Size = new Size(360, 40);
        lblUtilisateur.TextAlign = ContentAlignment.MiddleRight;
        lblUtilisateur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUtilisateur.Text = "Utilisateur";
        lblUtilisateur.TabIndex = 2;

        // pnlCartePatients
        pnlCartePatients.Name = "pnlCartePatients";
        pnlCartePatients.BackColor = Color.White;
        pnlCartePatients.BorderStyle = BorderStyle.FixedSingle;
        pnlCartePatients.Location = new Point(25, 85);
        pnlCartePatients.Size = new Size(165, 100);
        pnlCartePatients.TabIndex = 3;

        // lblNbPatients
        lblNbPatients.Name = "lblNbPatients";
        lblNbPatients.AutoSize = true;
        lblNbPatients.Font = new System.Drawing.Font("Segoe UI", 24F, FontStyle.Bold);
        lblNbPatients.ForeColor = Color.FromArgb(13, 110, 138);
        lblNbPatients.Location = new Point(14, 10);
        lblNbPatients.Text = "0";
        lblNbPatients.TabIndex = 4;

        // lblTxtPatients
        lblTxtPatients.Name = "lblTxtPatients";
        lblTxtPatients.AutoSize = true;
        lblTxtPatients.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblTxtPatients.ForeColor = Color.FromArgb(100, 116, 139);
        lblTxtPatients.Location = new Point(16, 66);
        lblTxtPatients.Text = "Patients enregistrés";
        lblTxtPatients.TabIndex = 5;

        // pnlCarteAttente
        pnlCarteAttente.Name = "pnlCarteAttente";
        pnlCarteAttente.BackColor = Color.White;
        pnlCarteAttente.BorderStyle = BorderStyle.FixedSingle;
        pnlCarteAttente.Location = new Point(220, 85);
        pnlCarteAttente.Size = new Size(165, 100);
        pnlCarteAttente.TabIndex = 6;

        // lblNbAttente
        lblNbAttente.Name = "lblNbAttente";
        lblNbAttente.AutoSize = true;
        lblNbAttente.Font = new System.Drawing.Font("Segoe UI", 24F, FontStyle.Bold);
        lblNbAttente.ForeColor = Color.FromArgb(217, 119, 6);
        lblNbAttente.Location = new Point(14, 10);
        lblNbAttente.Text = "0";
        lblNbAttente.TabIndex = 7;

        // lblTxtAttente
        lblTxtAttente.Name = "lblTxtAttente";
        lblTxtAttente.AutoSize = true;
        lblTxtAttente.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblTxtAttente.ForeColor = Color.FromArgb(100, 116, 139);
        lblTxtAttente.Location = new Point(16, 66);
        lblTxtAttente.Text = "Analyses en attente";
        lblTxtAttente.TabIndex = 8;

        // pnlCarteValidees
        pnlCarteValidees.Name = "pnlCarteValidees";
        pnlCarteValidees.BackColor = Color.White;
        pnlCarteValidees.BorderStyle = BorderStyle.FixedSingle;
        pnlCarteValidees.Location = new Point(415, 85);
        pnlCarteValidees.Size = new Size(165, 100);
        pnlCarteValidees.TabIndex = 9;

        // lblNbValidees
        lblNbValidees.Name = "lblNbValidees";
        lblNbValidees.AutoSize = true;
        lblNbValidees.Font = new System.Drawing.Font("Segoe UI", 24F, FontStyle.Bold);
        lblNbValidees.ForeColor = Color.FromArgb(22, 163, 74);
        lblNbValidees.Location = new Point(14, 10);
        lblNbValidees.Text = "0";
        lblNbValidees.TabIndex = 10;

        // lblTxtValidees
        lblTxtValidees.Name = "lblTxtValidees";
        lblTxtValidees.AutoSize = true;
        lblTxtValidees.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblTxtValidees.ForeColor = Color.FromArgb(100, 116, 139);
        lblTxtValidees.Location = new Point(16, 66);
        lblTxtValidees.Text = "Analyses validées";
        lblTxtValidees.TabIndex = 11;

        // pnlCarteImpayees
        pnlCarteImpayees.Name = "pnlCarteImpayees";
        pnlCarteImpayees.BackColor = Color.White;
        pnlCarteImpayees.BorderStyle = BorderStyle.FixedSingle;
        pnlCarteImpayees.Location = new Point(610, 85);
        pnlCarteImpayees.Size = new Size(165, 100);
        pnlCarteImpayees.TabIndex = 12;

        // lblNbImpayees
        lblNbImpayees.Name = "lblNbImpayees";
        lblNbImpayees.AutoSize = true;
        lblNbImpayees.Font = new System.Drawing.Font("Segoe UI", 24F, FontStyle.Bold);
        lblNbImpayees.ForeColor = Color.FromArgb(220, 38, 38);
        lblNbImpayees.Location = new Point(14, 10);
        lblNbImpayees.Text = "0";
        lblNbImpayees.TabIndex = 13;

        // lblTxtImpayees
        lblTxtImpayees.Name = "lblTxtImpayees";
        lblTxtImpayees.AutoSize = true;
        lblTxtImpayees.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblTxtImpayees.ForeColor = Color.FromArgb(100, 116, 139);
        lblTxtImpayees.Location = new Point(16, 66);
        lblTxtImpayees.Text = "Factures impayées";
        lblTxtImpayees.TabIndex = 14;

        // btnPatients
        btnPatients.Name = "btnPatients";
        btnPatients.BackColor = Color.FromArgb(13, 110, 138);
        btnPatients.Cursor = Cursors.Hand;
        btnPatients.FlatAppearance.BorderSize = 0;
        btnPatients.FlatStyle = FlatStyle.Flat;
        btnPatients.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnPatients.ForeColor = Color.White;
        btnPatients.Location = new Point(25, 210);
        btnPatients.Size = new Size(370, 52);
        btnPatients.Text = "Gestion des &Patients";
        btnPatients.UseVisualStyleBackColor = false;
        btnPatients.Click += btnPatients_Click;
        btnPatients.TabIndex = 15;

        // btnAnalyses
        btnAnalyses.Name = "btnAnalyses";
        btnAnalyses.BackColor = Color.FromArgb(2, 132, 199);
        btnAnalyses.Cursor = Cursors.Hand;
        btnAnalyses.FlatAppearance.BorderSize = 0;
        btnAnalyses.FlatStyle = FlatStyle.Flat;
        btnAnalyses.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnAnalyses.ForeColor = Color.White;
        btnAnalyses.Location = new Point(405, 210);
        btnAnalyses.Size = new Size(370, 52);
        btnAnalyses.Text = "Gestion des &Analyses";
        btnAnalyses.UseVisualStyleBackColor = false;
        btnAnalyses.Click += btnAnalyses_Click;
        btnAnalyses.TabIndex = 16;

        // btnMedecins
        btnMedecins.Name = "btnMedecins";
        btnMedecins.BackColor = Color.FromArgb(15, 118, 110);
        btnMedecins.Cursor = Cursors.Hand;
        btnMedecins.FlatAppearance.BorderSize = 0;
        btnMedecins.FlatStyle = FlatStyle.Flat;
        btnMedecins.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnMedecins.ForeColor = Color.White;
        btnMedecins.Location = new Point(25, 277);
        btnMedecins.Size = new Size(370, 52);
        btnMedecins.Text = "Espace &Médecin";
        btnMedecins.UseVisualStyleBackColor = false;
        btnMedecins.Click += btnMedecins_Click;
        btnMedecins.TabIndex = 17;

        // btnFacturation
        btnFacturation.Name = "btnFacturation";
        btnFacturation.BackColor = Color.FromArgb(79, 70, 229);
        btnFacturation.Cursor = Cursors.Hand;
        btnFacturation.FlatAppearance.BorderSize = 0;
        btnFacturation.FlatStyle = FlatStyle.Flat;
        btnFacturation.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnFacturation.ForeColor = Color.White;
        btnFacturation.Location = new Point(405, 277);
        btnFacturation.Size = new Size(370, 52);
        btnFacturation.Text = "&Facturation et Paiements";
        btnFacturation.UseVisualStyleBackColor = false;
        btnFacturation.Click += btnFacturation_Click;
        btnFacturation.TabIndex = 18;

        // btnReferentiels
        btnReferentiels.Name = "btnReferentiels";
        btnReferentiels.BackColor = Color.FromArgb(217, 119, 6);
        btnReferentiels.Cursor = Cursors.Hand;
        btnReferentiels.FlatAppearance.BorderSize = 0;
        btnReferentiels.FlatStyle = FlatStyle.Flat;
        btnReferentiels.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnReferentiels.ForeColor = Color.White;
        btnReferentiels.Location = new Point(25, 344);
        btnReferentiels.Size = new Size(750, 48);
        btnReferentiels.Text = "&Référentiels (médecins, assurances, utilisateurs)";
        btnReferentiels.UseVisualStyleBackColor = false;
        btnReferentiels.Click += btnReferentiels_Click;
        btnReferentiels.TabIndex = 19;

        // btnDeconnexion
        btnDeconnexion.Name = "btnDeconnexion";
        btnDeconnexion.BackColor = Color.FromArgb(100, 116, 139);
        btnDeconnexion.Cursor = Cursors.Hand;
        btnDeconnexion.FlatAppearance.BorderSize = 0;
        btnDeconnexion.FlatStyle = FlatStyle.Flat;
        btnDeconnexion.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDeconnexion.ForeColor = Color.White;
        btnDeconnexion.Location = new Point(25, 415);
        btnDeconnexion.Size = new Size(180, 40);
        btnDeconnexion.Text = "&Déconnexion";
        btnDeconnexion.UseVisualStyleBackColor = false;
        btnDeconnexion.Click += btnDeconnexion_Click;
        btnDeconnexion.TabIndex = 20;

        // btnFermer
        btnFermer.Name = "btnFermer";
        btnFermer.BackColor = Color.FromArgb(71, 85, 105);
        btnFermer.Cursor = Cursors.Hand;
        btnFermer.FlatAppearance.BorderSize = 0;
        btnFermer.FlatStyle = FlatStyle.Flat;
        btnFermer.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFermer.ForeColor = Color.White;
        btnFermer.Location = new Point(215, 415);
        btnFermer.Size = new Size(180, 40);
        btnFermer.Text = "&Quitter";
        btnFermer.UseVisualStyleBackColor = false;
        btnFermer.Click += btnFermer_Click;
        btnFermer.TabIndex = 21;

        // FormMenuPrincipal
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        ClientSize = new Size(800, 480);
        Controls.Add(pnlHeader);
        pnlHeader.Controls.Add(lblTitre);
        pnlHeader.Controls.Add(lblUtilisateur);
        Controls.Add(pnlCartePatients);
        pnlCartePatients.Controls.Add(lblNbPatients);
        pnlCartePatients.Controls.Add(lblTxtPatients);
        Controls.Add(pnlCarteAttente);
        pnlCarteAttente.Controls.Add(lblNbAttente);
        pnlCarteAttente.Controls.Add(lblTxtAttente);
        Controls.Add(pnlCarteValidees);
        pnlCarteValidees.Controls.Add(lblNbValidees);
        pnlCarteValidees.Controls.Add(lblTxtValidees);
        Controls.Add(pnlCarteImpayees);
        pnlCarteImpayees.Controls.Add(lblNbImpayees);
        pnlCarteImpayees.Controls.Add(lblTxtImpayees);
        Controls.Add(btnPatients);
        Controls.Add(btnAnalyses);
        Controls.Add(btnMedecins);
        Controls.Add(btnFacturation);
        Controls.Add(btnReferentiels);
        Controls.Add(btnDeconnexion);
        Controls.Add(btnFermer);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "FormMenuPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Menu Principal";
        Load += FormMenuPrincipal_Load;
        Activated += FormMenuPrincipal_Activated;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlCartePatients.ResumeLayout(false);
        pnlCartePatients.PerformLayout();
        pnlCarteAttente.ResumeLayout(false);
        pnlCarteAttente.PerformLayout();
        pnlCarteValidees.ResumeLayout(false);
        pnlCarteValidees.PerformLayout();
        pnlCarteImpayees.ResumeLayout(false);
        pnlCarteImpayees.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}