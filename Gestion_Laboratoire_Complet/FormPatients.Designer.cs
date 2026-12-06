#nullable enable

namespace GestionLaboratoire;

partial class FormPatients
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private Label lblNom;
    private TextBox txtNom;
    private Label lblPrenom;
    private TextBox txtPrenom;
    private Label lblTelephone;
    private TextBox txtTelephone;
    private Label lblAssurance;
    private TextBox txtAssurance;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnVider;
    private Button btnFermer;
    private Label lblRecherche;
    private TextBox txtRecherche;
    private Label lblCompteur;
    private DataGridView dgvPatients;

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
        lblPrenom = new Label();
        txtPrenom = new TextBox();
        lblTelephone = new Label();
        txtTelephone = new TextBox();
        lblAssurance = new Label();
        txtAssurance = new TextBox();
        btnAjouter = new Button();
        btnModifier = new Button();
        btnSupprimer = new Button();
        btnVider = new Button();
        btnFermer = new Button();
        lblRecherche = new Label();
        txtRecherche = new TextBox();
        lblCompteur = new Label();
        dgvPatients = new DataGridView();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Name = "pnlHeader";
        pnlHeader.BackColor = Color.FromArgb(13, 110, 138);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Size = new Size(820, 52);
        pnlHeader.TabIndex = 0;

        // lblTitre
        lblTitre.Name = "lblTitre";
        lblTitre.AutoSize = true;
        lblTitre.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(30, 13);
        lblTitre.Text = "Gestion des Patients";
        lblTitre.TabIndex = 1;

        // lblNom
        lblNom.Name = "lblNom";
        lblNom.AutoSize = true;
        lblNom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNom.ForeColor = Color.FromArgb(45, 55, 72);
        lblNom.Location = new Point(30, 75);
        lblNom.Text = "Nom :";
        lblNom.TabIndex = 2;

        // txtNom
        txtNom.Name = "txtNom";
        txtNom.BackColor = Color.White;
        txtNom.Font = new Font("Segoe UI", 9.5F);
        txtNom.Location = new Point(130, 72);
        txtNom.Size = new Size(210, 24);
        txtNom.TabIndex = 3;

        // lblPrenom
        lblPrenom.Name = "lblPrenom";
        lblPrenom.AutoSize = true;
        lblPrenom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPrenom.ForeColor = Color.FromArgb(45, 55, 72);
        lblPrenom.Location = new Point(30, 117);
        lblPrenom.Text = "Prénom :";
        lblPrenom.TabIndex = 4;

        // txtPrenom
        txtPrenom.Name = "txtPrenom";
        txtPrenom.BackColor = Color.White;
        txtPrenom.Font = new Font("Segoe UI", 9.5F);
        txtPrenom.Location = new Point(130, 114);
        txtPrenom.Size = new Size(210, 24);
        txtPrenom.TabIndex = 5;

        // lblTelephone
        lblTelephone.Name = "lblTelephone";
        lblTelephone.AutoSize = true;
        lblTelephone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTelephone.ForeColor = Color.FromArgb(45, 55, 72);
        lblTelephone.Location = new Point(385, 75);
        lblTelephone.Text = "Téléphone :";
        lblTelephone.TabIndex = 6;

        // txtTelephone
        txtTelephone.Name = "txtTelephone";
        txtTelephone.BackColor = Color.White;
        txtTelephone.Font = new Font("Segoe UI", 9.5F);
        txtTelephone.Location = new Point(485, 72);
        txtTelephone.PlaceholderText = "Ex : 98123456";
        txtTelephone.Size = new Size(210, 24);
        txtTelephone.TabIndex = 7;

        // lblAssurance
        lblAssurance.Name = "lblAssurance";
        lblAssurance.AutoSize = true;
        lblAssurance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAssurance.ForeColor = Color.FromArgb(45, 55, 72);
        lblAssurance.Location = new Point(385, 117);
        lblAssurance.Text = "Assurance :";
        lblAssurance.TabIndex = 8;

        // txtAssurance
        txtAssurance.Name = "txtAssurance";
        txtAssurance.BackColor = Color.White;
        txtAssurance.Font = new Font("Segoe UI", 9.5F);
        txtAssurance.Location = new Point(485, 114);
        txtAssurance.PlaceholderText = "Ex : CNAM (optionnel)";
        txtAssurance.Size = new Size(210, 24);
        txtAssurance.TabIndex = 9;

        // btnAjouter
        btnAjouter.Name = "btnAjouter";
        btnAjouter.BackColor = Color.FromArgb(22, 163, 74);
        btnAjouter.Cursor = Cursors.Hand;
        btnAjouter.FlatAppearance.BorderSize = 0;
        btnAjouter.FlatStyle = FlatStyle.Flat;
        btnAjouter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAjouter.ForeColor = Color.White;
        btnAjouter.Location = new Point(30, 163);
        btnAjouter.Size = new Size(115, 36);
        btnAjouter.Text = "Ajouter";
        btnAjouter.UseVisualStyleBackColor = false;
        btnAjouter.Click += btnAjouter_Click;
        btnAjouter.TabIndex = 10;

        // btnModifier
        btnModifier.Name = "btnModifier";
        btnModifier.BackColor = Color.FromArgb(2, 132, 199);
        btnModifier.Cursor = Cursors.Hand;
        btnModifier.FlatAppearance.BorderSize = 0;
        btnModifier.FlatStyle = FlatStyle.Flat;
        btnModifier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnModifier.ForeColor = Color.White;
        btnModifier.Location = new Point(160, 163);
        btnModifier.Size = new Size(115, 36);
        btnModifier.Text = "Modifier";
        btnModifier.UseVisualStyleBackColor = false;
        btnModifier.Click += btnModifier_Click;
        btnModifier.TabIndex = 11;

        // btnSupprimer
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.BackColor = Color.FromArgb(220, 38, 38);
        btnSupprimer.Cursor = Cursors.Hand;
        btnSupprimer.FlatAppearance.BorderSize = 0;
        btnSupprimer.FlatStyle = FlatStyle.Flat;
        btnSupprimer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSupprimer.ForeColor = Color.White;
        btnSupprimer.Location = new Point(290, 163);
        btnSupprimer.Size = new Size(115, 36);
        btnSupprimer.Text = "Supprimer";
        btnSupprimer.UseVisualStyleBackColor = false;
        btnSupprimer.Click += btnSupprimer_Click;
        btnSupprimer.TabIndex = 12;

        // btnVider
        btnVider.Name = "btnVider";
        btnVider.BackColor = Color.FromArgb(100, 116, 139);
        btnVider.Cursor = Cursors.Hand;
        btnVider.FlatAppearance.BorderSize = 0;
        btnVider.FlatStyle = FlatStyle.Flat;
        btnVider.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnVider.ForeColor = Color.White;
        btnVider.Location = new Point(420, 163);
        btnVider.Size = new Size(115, 36);
        btnVider.Text = "Vider";
        btnVider.UseVisualStyleBackColor = false;
        btnVider.Click += btnVider_Click;
        btnVider.TabIndex = 13;

        // btnFermer
        btnFermer.Name = "btnFermer";
        btnFermer.BackColor = Color.FromArgb(71, 85, 105);
        btnFermer.Cursor = Cursors.Hand;
        btnFermer.FlatAppearance.BorderSize = 0;
        btnFermer.FlatStyle = FlatStyle.Flat;
        btnFermer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFermer.ForeColor = Color.White;
        btnFermer.Location = new Point(550, 163);
        btnFermer.Size = new Size(115, 36);
        btnFermer.Text = "Fermer";
        btnFermer.UseVisualStyleBackColor = false;
        btnFermer.DialogResult = DialogResult.Cancel;
        btnFermer.TabIndex = 14;

        // lblRecherche
        lblRecherche.Name = "lblRecherche";
        lblRecherche.AutoSize = true;
        lblRecherche.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRecherche.ForeColor = Color.FromArgb(45, 55, 72);
        lblRecherche.Location = new Point(30, 218);
        lblRecherche.Text = "Recherche :";
        lblRecherche.TabIndex = 15;

        // txtRecherche
        txtRecherche.Name = "txtRecherche";
        txtRecherche.BackColor = Color.White;
        txtRecherche.Font = new Font("Segoe UI", 9.5F);
        txtRecherche.Location = new Point(130, 215);
        txtRecherche.PlaceholderText = "Nom, prénom ou téléphone...";
        txtRecherche.Size = new Size(300, 24);
        txtRecherche.TextChanged += txtRecherche_TextChanged;
        txtRecherche.TabIndex = 16;

        // lblCompteur
        lblCompteur.Name = "lblCompteur";
        lblCompteur.AutoSize = true;
        lblCompteur.Font = new Font("Segoe UI", 9.5F);
        lblCompteur.ForeColor = Color.FromArgb(100, 116, 139);
        lblCompteur.Location = new Point(460, 218);
        lblCompteur.Text = "0 patient(s)";
        lblCompteur.TabIndex = 17;

        // dgvPatients
        dgvPatients.Name = "dgvPatients";
        dgvPatients.AllowUserToAddRows = false;
        dgvPatients.AllowUserToDeleteRows = false;
        dgvPatients.AllowUserToResizeRows = false;
        dgvPatients.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPatients.BackgroundColor = Color.White;
        dgvPatients.BorderStyle = BorderStyle.None;
        dgvPatients.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvPatients.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 138);
        dgvPatients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvPatients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvPatients.ColumnHeadersHeight = 34;
        dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvPatients.DefaultCellStyle.BackColor = Color.White;
        dgvPatients.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvPatients.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvPatients.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvPatients.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvPatients.EnableHeadersVisualStyles = false;
        dgvPatients.GridColor = Color.FromArgb(226, 232, 240);
        dgvPatients.Location = new Point(30, 250);
        dgvPatients.MultiSelect = false;
        dgvPatients.ReadOnly = true;
        dgvPatients.RowHeadersVisible = false;
        dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPatients.Size = new Size(760, 305);
        dgvPatients.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPatients.CellClick += dgvPatients_CellClick;
        dgvPatients.TabIndex = 18;

        // FormPatients
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnAjouter;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = btnFermer;
        ClientSize = new Size(820, 575);
        Controls.Add(pnlHeader);
        pnlHeader.Controls.Add(lblTitre);
        Controls.Add(lblNom);
        Controls.Add(txtNom);
        Controls.Add(lblPrenom);
        Controls.Add(txtPrenom);
        Controls.Add(lblTelephone);
        Controls.Add(txtTelephone);
        Controls.Add(lblAssurance);
        Controls.Add(txtAssurance);
        Controls.Add(btnAjouter);
        Controls.Add(btnModifier);
        Controls.Add(btnSupprimer);
        Controls.Add(btnVider);
        Controls.Add(btnFermer);
        Controls.Add(lblRecherche);
        Controls.Add(txtRecherche);
        Controls.Add(lblCompteur);
        Controls.Add(dgvPatients);
        MinimumSize = new Size(820, 500);
        Name = "FormPatients";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestion des Patients";
        Load += FormPatients_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}