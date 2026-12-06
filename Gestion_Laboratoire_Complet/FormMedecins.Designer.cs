namespace GestionLaboratoire;

partial class FormMedecins
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private Label lblNom;
    private TextBox txtNom;
    private Label lblSpecialite;
    private TextBox txtSpecialite;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnVider;
    private Button btnPrescrire;
    private Button btnFermer;
    private Label lblRecherche;
    private TextBox txtRecherche;
    private Label lblCompteur;
    private DataGridView dgvMedecins;
    private Label lblSuiviTitre;
    private DataGridView dgvSuivi;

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
        lblNom = new Label();
        txtNom = new TextBox();
        lblSpecialite = new Label();
        txtSpecialite = new TextBox();
        btnAjouter = new Button();
        btnModifier = new Button();
        btnSupprimer = new Button();
        btnVider = new Button();
        btnPrescrire = new Button();
        btnFermer = new Button();
        lblRecherche = new Label();
        txtRecherche = new TextBox();
        lblCompteur = new Label();
        dgvMedecins = new DataGridView();
        lblSuiviTitre = new Label();
        dgvSuivi = new DataGridView();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMedecins).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvSuivi).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Name = "pnlHeader";
        pnlHeader.BackColor = Color.FromArgb(13, 110, 138);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Size = new Size(880, 52);
        pnlHeader.TabIndex = 0;

        // lblTitre
        lblTitre.Name = "lblTitre";
        lblTitre.AutoSize = true;
        lblTitre.Font = new System.Drawing.Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(30, 13);
        lblTitre.Text = "Espace Médecin"; 
        lblTitre.TabIndex = 1;

        // lblNom
        lblNom.Name = "lblNom";
        lblNom.AutoSize = true;
        lblNom.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNom.ForeColor = Color.FromArgb(45, 55, 72);
        lblNom.Location = new Point(30, 74);
        lblNom.Text = "Nom :";
        lblNom.TabIndex = 2;

        // txtNom
        txtNom.Name = "txtNom";
        txtNom.BackColor = Color.White;
        txtNom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtNom.Location = new Point(125, 71);
        txtNom.PlaceholderText = "Ex : Dr. Ben Salem";
        txtNom.Size = new Size(220, 24);
        txtNom.TabIndex = 3;

        // lblSpecialite
        lblSpecialite.Name = "lblSpecialite";
        lblSpecialite.AutoSize = true;
        lblSpecialite.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSpecialite.ForeColor = Color.FromArgb(45, 55, 72);
        lblSpecialite.Location = new Point(380, 74);
        lblSpecialite.Text = "Spécialité :";
        lblSpecialite.TabIndex = 4;

        // txtSpecialite
        txtSpecialite.Name = "txtSpecialite";
        txtSpecialite.BackColor = Color.White;
        txtSpecialite.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtSpecialite.Location = new Point(475, 71);
        txtSpecialite.PlaceholderText = "Ex : Cardiologie, Généraliste...";
        txtSpecialite.Size = new Size(240, 24);
        txtSpecialite.TabIndex = 5;

        // btnAjouter
        btnAjouter.Name = "btnAjouter";
        btnAjouter.BackColor = Color.FromArgb(22, 163, 74);
        btnAjouter.Cursor = Cursors.Hand;
        btnAjouter.FlatAppearance.BorderSize = 0;
        btnAjouter.FlatStyle = FlatStyle.Flat;
        btnAjouter.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAjouter.ForeColor = Color.White;
        btnAjouter.Location = new Point(30, 115);
        btnAjouter.Size = new Size(105, 36);
        btnAjouter.Text = "Ajouter";
        btnAjouter.UseVisualStyleBackColor = false;
        btnAjouter.Click += btnAjouter_Click;
        btnAjouter.TabIndex = 6;

        // btnModifier
        btnModifier.Name = "btnModifier";
        btnModifier.BackColor = Color.FromArgb(2, 132, 199);
        btnModifier.Cursor = Cursors.Hand;
        btnModifier.FlatAppearance.BorderSize = 0;
        btnModifier.FlatStyle = FlatStyle.Flat;
        btnModifier.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnModifier.ForeColor = Color.White;
        btnModifier.Location = new Point(145, 115);
        btnModifier.Size = new Size(105, 36);
        btnModifier.Text = "Modifier";
        btnModifier.UseVisualStyleBackColor = false;
        btnModifier.Click += btnModifier_Click;
        btnModifier.TabIndex = 7;

        // btnSupprimer
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.BackColor = Color.FromArgb(220, 38, 38);
        btnSupprimer.Cursor = Cursors.Hand;
        btnSupprimer.FlatAppearance.BorderSize = 0;
        btnSupprimer.FlatStyle = FlatStyle.Flat;
        btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSupprimer.ForeColor = Color.White;
        btnSupprimer.Location = new Point(260, 115);
        btnSupprimer.Size = new Size(105, 36);
        btnSupprimer.Text = "Supprimer";
        btnSupprimer.UseVisualStyleBackColor = false;
        btnSupprimer.Click += btnSupprimer_Click;
        btnSupprimer.TabIndex = 8;

        // btnVider
        btnVider.Name = "btnVider";
        btnVider.BackColor = Color.FromArgb(100, 116, 139);
        btnVider.Cursor = Cursors.Hand;
        btnVider.FlatAppearance.BorderSize = 0;
        btnVider.FlatStyle = FlatStyle.Flat;
        btnVider.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnVider.ForeColor = Color.White;
        btnVider.Location = new Point(375, 115);
        btnVider.Size = new Size(95, 36);
        btnVider.Text = "Vider";
        btnVider.UseVisualStyleBackColor = false;
        btnVider.Click += btnVider_Click;
        btnVider.TabIndex = 9;

        // btnPrescrire
        btnPrescrire.Name = "btnPrescrire";
        btnPrescrire.BackColor = Color.FromArgb(13, 110, 138);
        btnPrescrire.Cursor = Cursors.Hand;
        btnPrescrire.FlatAppearance.BorderSize = 0;
        btnPrescrire.FlatStyle = FlatStyle.Flat;
        btnPrescrire.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPrescrire.ForeColor = Color.White;
        btnPrescrire.Location = new Point(485, 115);
        btnPrescrire.Size = new Size(185, 36);
        btnPrescrire.Text = "Prescrire une analyse";
        btnPrescrire.UseVisualStyleBackColor = false;
        btnPrescrire.Click += btnPrescrire_Click;
        btnPrescrire.TabIndex = 10;

        // btnFermer
        btnFermer.Name = "btnFermer";
        btnFermer.BackColor = Color.FromArgb(71, 85, 105);
        btnFermer.Cursor = Cursors.Hand;
        btnFermer.FlatAppearance.BorderSize = 0;
        btnFermer.FlatStyle = FlatStyle.Flat;
        btnFermer.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFermer.ForeColor = Color.White;
        btnFermer.Location = new Point(680, 115);
        btnFermer.Size = new Size(105, 36);
        btnFermer.Text = "Fermer";
        btnFermer.UseVisualStyleBackColor = false;
        btnFermer.DialogResult = DialogResult.Cancel;
        btnFermer.TabIndex = 11;

        // lblRecherche
        lblRecherche.Name = "lblRecherche";
        lblRecherche.AutoSize = true;
        lblRecherche.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRecherche.ForeColor = Color.FromArgb(45, 55, 72);
        lblRecherche.Location = new Point(30, 171);
        lblRecherche.Text = "Recherche :";
        lblRecherche.TabIndex = 12;

        // txtRecherche
        txtRecherche.Name = "txtRecherche";
        txtRecherche.BackColor = Color.White;
        txtRecherche.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtRecherche.Location = new Point(125, 168);
        txtRecherche.PlaceholderText = "Nom ou spécialité du médecin...";
        txtRecherche.Size = new Size(300, 24);
        txtRecherche.TextChanged += txtRecherche_TextChanged;
        txtRecherche.TabIndex = 13;

        // lblCompteur
        lblCompteur.Name = "lblCompteur";
        lblCompteur.AutoSize = true;
        lblCompteur.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblCompteur.ForeColor = Color.FromArgb(100, 116, 139);
        lblCompteur.Location = new Point(445, 171);
        lblCompteur.Text = "0 médecin(s)";
        lblCompteur.TabIndex = 14;

        // dgvMedecins
        dgvMedecins.Name = "dgvMedecins";
        dgvMedecins.AllowUserToAddRows = false;
        dgvMedecins.AllowUserToDeleteRows = false;
        dgvMedecins.AllowUserToResizeRows = false;
        dgvMedecins.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvMedecins.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvMedecins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMedecins.BackgroundColor = Color.White;
        dgvMedecins.BorderStyle = BorderStyle.None;
        dgvMedecins.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvMedecins.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 138);
        dgvMedecins.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvMedecins.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvMedecins.ColumnHeadersHeight = 34;
        dgvMedecins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvMedecins.DefaultCellStyle.BackColor = Color.White;
        dgvMedecins.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dgvMedecins.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvMedecins.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvMedecins.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvMedecins.EnableHeadersVisualStyles = false;
        dgvMedecins.GridColor = Color.FromArgb(226, 232, 240);
        dgvMedecins.Location = new Point(30, 202);
        dgvMedecins.MultiSelect = false;
        dgvMedecins.ReadOnly = true;
        dgvMedecins.RowHeadersVisible = false;
        dgvMedecins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMedecins.Size = new Size(820, 195);
        dgvMedecins.CellClick += dgvMedecins_CellClick;
        dgvMedecins.TabIndex = 15;

        // lblSuiviTitre
        lblSuiviTitre.Name = "lblSuiviTitre";
        lblSuiviTitre.AutoSize = true;
        lblSuiviTitre.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSuiviTitre.ForeColor = Color.FromArgb(13, 110, 138);
        lblSuiviTitre.Location = new Point(30, 412);
        lblSuiviTitre.Text = "Résultats et statut des échantillons des analyses prescrites (cliquez sur un médecin) :";
        lblSuiviTitre.TabIndex = 16;

        // dgvSuivi
        dgvSuivi.Name = "dgvSuivi";
        dgvSuivi.AllowUserToAddRows = false;
        dgvSuivi.AllowUserToDeleteRows = false;
        dgvSuivi.AllowUserToResizeRows = false;
        dgvSuivi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvSuivi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSuivi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSuivi.BackgroundColor = Color.White;
        dgvSuivi.BorderStyle = BorderStyle.None;
        dgvSuivi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvSuivi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(71, 85, 105);
        dgvSuivi.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvSuivi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvSuivi.ColumnHeadersHeight = 32;
        dgvSuivi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvSuivi.DefaultCellStyle.BackColor = Color.White;
        dgvSuivi.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
        dgvSuivi.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvSuivi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvSuivi.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvSuivi.EnableHeadersVisualStyles = false;
        dgvSuivi.GridColor = Color.FromArgb(226, 232, 240);
        dgvSuivi.Location = new Point(30, 438);
        dgvSuivi.MultiSelect = false;
        dgvSuivi.ReadOnly = true;
        dgvSuivi.RowHeadersVisible = false;
        dgvSuivi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSuivi.Size = new Size(820, 210);
        dgvSuivi.TabIndex = 17;

        // FormMedecins
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnAjouter;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = btnFermer;
        ClientSize = new Size(880, 670);
        Controls.Add(pnlHeader);
        pnlHeader.Controls.Add(lblTitre);
        Controls.Add(lblNom);
        Controls.Add(txtNom);
        Controls.Add(lblSpecialite);
        Controls.Add(txtSpecialite);
        Controls.Add(btnAjouter);
        Controls.Add(btnModifier);
        Controls.Add(btnSupprimer);
        Controls.Add(btnVider);
        Controls.Add(btnPrescrire);
        Controls.Add(btnFermer);
        Controls.Add(lblRecherche);
        Controls.Add(txtRecherche);
        Controls.Add(lblCompteur);
        Controls.Add(dgvMedecins);
        Controls.Add(lblSuiviTitre);
        Controls.Add(dgvSuivi);
        MinimumSize = new Size(880, 600);
        Name = "FormMedecins";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Espace Médecin";
        Load += FormMedecins_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMedecins).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvSuivi).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}