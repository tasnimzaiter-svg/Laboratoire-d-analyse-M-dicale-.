namespace GestionLaboratoire;

partial class FormAnalyses
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private Label lblLibelle;
    private TextBox txtLibelle;
    private Label lblTarif;
    private TextBox txtTarif;
    private Label lblStatut;
    private ComboBox cmbStatut;
    private Label lblPatient;
    private ComboBox cmbPatient;
    private Label lblMedecin;
    private ComboBox cmbMedecin;
    private Label lblEchantillon;
    private ComboBox cmbEchantillon;
    private Label lblNouvelEch;
    private TextBox txtCodeBarres;
    private ComboBox cmbTypeEch;
    private Button btnCreerEch;
    private Button btnAjouter;
    private Button btnModifier;
    private Button btnSupprimer;
    private Button btnVider;
    private Button btnFermer;
    private GroupBox grpResultat;
    private Label lblValeur;
    private TextBox txtValeur;
    private Label lblMode;
    private ComboBox cmbMode;
    private Button btnEnregistrer;
    private Button btnValider;
    private Label lblMotif;
    private TextBox txtMotifRejet;
    private Button btnRejeter;
    private Label lblRecherche;
    private TextBox txtRecherche;
    private Label lblFiltre;
    private ComboBox cmbFiltreStatut;
    private Label lblCompteur;
    private DataGridView dgvAnalyses;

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
        lblLibelle = new Label();
        txtLibelle = new TextBox();
        lblTarif = new Label();
        txtTarif = new TextBox();
        lblStatut = new Label();
        cmbStatut = new ComboBox();
        lblPatient = new Label();
        cmbPatient = new ComboBox();
        lblMedecin = new Label();
        cmbMedecin = new ComboBox();
        lblEchantillon = new Label();
        cmbEchantillon = new ComboBox();
        lblNouvelEch = new Label();
        txtCodeBarres = new TextBox();
        cmbTypeEch = new ComboBox();
        btnCreerEch = new Button();
        btnAjouter = new Button();
        btnModifier = new Button();
        btnSupprimer = new Button();
        btnVider = new Button();
        btnFermer = new Button();
        grpResultat = new GroupBox();
        lblValeur = new Label();
        txtValeur = new TextBox();
        lblMode = new Label();
        cmbMode = new ComboBox();
        btnEnregistrer = new Button();
        btnValider = new Button();
        lblMotif = new Label();
        txtMotifRejet = new TextBox();
        btnRejeter = new Button();
        lblRecherche = new Label();
        txtRecherche = new TextBox();
        lblFiltre = new Label();
        cmbFiltreStatut = new ComboBox();
        lblCompteur = new Label();
        dgvAnalyses = new DataGridView();
        pnlHeader.SuspendLayout();
        grpResultat.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAnalyses).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Name = "pnlHeader";
        pnlHeader.BackColor = Color.FromArgb(13, 110, 138);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Size = new Size(1000, 52);
        pnlHeader.TabIndex = 0;

        // lblTitre
        lblTitre.Name = "lblTitre";
        lblTitre.AutoSize = true;
        lblTitre.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(25, 13);
        lblTitre.Text = "Gestion des Analyses Médicales";
        lblTitre.TabIndex = 1;

        // lblLibelle
        lblLibelle.Name = "lblLibelle";
        lblLibelle.AutoSize = true;
        lblLibelle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblLibelle.ForeColor = Color.FromArgb(45, 55, 72);
        lblLibelle.Location = new Point(25, 73);
        lblLibelle.Text = "Libellé :";
        lblLibelle.TabIndex = 2;

        // txtLibelle
        txtLibelle.Name = "txtLibelle";
        txtLibelle.BackColor = Color.White;
        txtLibelle.Font = new Font("Segoe UI", 9.5F);
        txtLibelle.Location = new Point(105, 70);
        txtLibelle.PlaceholderText = "Ex : NFS, Glycémie...";
        txtLibelle.Size = new Size(200, 24);
        txtLibelle.TabIndex = 3;

        // lblTarif
        lblTarif.Name = "lblTarif";
        lblTarif.AutoSize = true;
        lblTarif.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTarif.ForeColor = Color.FromArgb(45, 55, 72);
        lblTarif.Location = new Point(330, 73);
        lblTarif.Text = "Tarif (DT) :";
        lblTarif.TabIndex = 4;

        // txtTarif
        txtTarif.Name = "txtTarif";
        txtTarif.BackColor = Color.White;
        txtTarif.Font = new Font("Segoe UI", 9.5F);
        txtTarif.Location = new Point(415, 70);
        txtTarif.PlaceholderText = "Ex : 35.5";
        txtTarif.Size = new Size(180, 24);
        txtTarif.TabIndex = 5;

        // lblStatut
        lblStatut.Name = "lblStatut";
        lblStatut.AutoSize = true;
        lblStatut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblStatut.ForeColor = Color.FromArgb(45, 55, 72);
        lblStatut.Location = new Point(620, 73);
        lblStatut.Text = "Statut :";
        lblStatut.TabIndex = 6;

        // cmbStatut
        cmbStatut.Name = "cmbStatut";
        cmbStatut.BackColor = Color.White;
        cmbStatut.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatut.Font = new Font("Segoe UI", 9.5F);
        cmbStatut.Location = new Point(705, 70);
        cmbStatut.Size = new Size(200, 25);
        cmbStatut.TabIndex = 7;

        // lblPatient
        lblPatient.Name = "lblPatient";
        lblPatient.AutoSize = true;
        lblPatient.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPatient.ForeColor = Color.FromArgb(45, 55, 72);
        lblPatient.Location = new Point(25, 113);
        lblPatient.Text = "Patient :";
        lblPatient.TabIndex = 8;

        // cmbPatient
        cmbPatient.Name = "cmbPatient";
        cmbPatient.BackColor = Color.White;
        cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPatient.Font = new Font("Segoe UI", 9.5F);
        cmbPatient.Location = new Point(105, 110);
        cmbPatient.Size = new Size(200, 25);
        cmbPatient.TabIndex = 9;

        // lblMedecin
        lblMedecin.Name = "lblMedecin";
        lblMedecin.AutoSize = true;
        lblMedecin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMedecin.ForeColor = Color.FromArgb(45, 55, 72);
        lblMedecin.Location = new Point(330, 113);
        lblMedecin.Text = "Médecin :";
        lblMedecin.TabIndex = 10;

        // cmbMedecin
        cmbMedecin.Name = "cmbMedecin";
        cmbMedecin.BackColor = Color.White;
        cmbMedecin.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMedecin.Font = new Font("Segoe UI", 9.5F);
        cmbMedecin.Location = new Point(415, 110);
        cmbMedecin.Size = new Size(180, 25);
        cmbMedecin.TabIndex = 11;

        // lblEchantillon
        lblEchantillon.Name = "lblEchantillon";
        lblEchantillon.AutoSize = true;
        lblEchantillon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblEchantillon.ForeColor = Color.FromArgb(45, 55, 72);
        lblEchantillon.Location = new Point(620, 113);
        lblEchantillon.Text = "Échantillon :";
        lblEchantillon.TabIndex = 12;

        // cmbEchantillon
        cmbEchantillon.Name = "cmbEchantillon";
        cmbEchantillon.BackColor = Color.White;
        cmbEchantillon.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEchantillon.Font = new Font("Segoe UI", 9.5F);
        cmbEchantillon.Location = new Point(705, 110);
        cmbEchantillon.Size = new Size(200, 25);
        cmbEchantillon.TabIndex = 13;

        // lblNouvelEch
        lblNouvelEch.Name = "lblNouvelEch";
        lblNouvelEch.AutoSize = true;
        lblNouvelEch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNouvelEch.ForeColor = Color.FromArgb(45, 55, 72);
        lblNouvelEch.Location = new Point(25, 153);
        lblNouvelEch.Text = "Nouvel échantillon :";
        lblNouvelEch.TabIndex = 14;

        // txtCodeBarres
        txtCodeBarres.Name = "txtCodeBarres";
        txtCodeBarres.BackColor = Color.White;
        txtCodeBarres.Font = new Font("Segoe UI", 9.5F);
        txtCodeBarres.Location = new Point(170, 150);
        txtCodeBarres.PlaceholderText = "Code-barres";
        txtCodeBarres.Size = new Size(140, 24);
        txtCodeBarres.TabIndex = 15;

        // cmbTypeEch
        cmbTypeEch.Name = "cmbTypeEch";
        cmbTypeEch.BackColor = Color.White;
        cmbTypeEch.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTypeEch.Font = new Font("Segoe UI", 9.5F);
        cmbTypeEch.Location = new Point(320, 149);
        cmbTypeEch.Size = new Size(120, 25);
        cmbTypeEch.TabIndex = 16;

        // btnCreerEch
        btnCreerEch.Name = "btnCreerEch";
        btnCreerEch.BackColor = Color.FromArgb(2, 132, 199);
        btnCreerEch.Cursor = Cursors.Hand;
        btnCreerEch.FlatAppearance.BorderSize = 0;
        btnCreerEch.FlatStyle = FlatStyle.Flat;
        btnCreerEch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCreerEch.ForeColor = Color.White;
        btnCreerEch.Location = new Point(450, 146);
        btnCreerEch.Size = new Size(160, 30);
        btnCreerEch.Text = "Créer l'échantillon";
        btnCreerEch.UseVisualStyleBackColor = false;
        btnCreerEch.Click += btnCreerEch_Click;
        btnCreerEch.TabIndex = 17;

        // btnAjouter
        btnAjouter.Name = "btnAjouter";
        btnAjouter.BackColor = Color.FromArgb(22, 163, 74);
        btnAjouter.Cursor = Cursors.Hand;
        btnAjouter.FlatAppearance.BorderSize = 0;
        btnAjouter.FlatStyle = FlatStyle.Flat;
        btnAjouter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAjouter.ForeColor = Color.White;
        btnAjouter.Location = new Point(25, 192);
        btnAjouter.Size = new Size(110, 36);
        btnAjouter.Text = "Ajouter";
        btnAjouter.UseVisualStyleBackColor = false;
        btnAjouter.Click += btnAjouter_Click;
        btnAjouter.TabIndex = 18;

        // btnModifier
        btnModifier.Name = "btnModifier";
        btnModifier.BackColor = Color.FromArgb(2, 132, 199);
        btnModifier.Cursor = Cursors.Hand;
        btnModifier.FlatAppearance.BorderSize = 0;
        btnModifier.FlatStyle = FlatStyle.Flat;
        btnModifier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnModifier.ForeColor = Color.White;
        btnModifier.Location = new Point(145, 192);
        btnModifier.Size = new Size(110, 36);
        btnModifier.Text = "Modifier";
        btnModifier.UseVisualStyleBackColor = false;
        btnModifier.Click += btnModifier_Click;
        btnModifier.TabIndex = 19;

        // btnSupprimer
        btnSupprimer.Name = "btnSupprimer";
        btnSupprimer.BackColor = Color.FromArgb(220, 38, 38);
        btnSupprimer.Cursor = Cursors.Hand;
        btnSupprimer.FlatAppearance.BorderSize = 0;
        btnSupprimer.FlatStyle = FlatStyle.Flat;
        btnSupprimer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSupprimer.ForeColor = Color.White;
        btnSupprimer.Location = new Point(265, 192);
        btnSupprimer.Size = new Size(110, 36);
        btnSupprimer.Text = "Supprimer";
        btnSupprimer.UseVisualStyleBackColor = false;
        btnSupprimer.Click += btnSupprimer_Click;
        btnSupprimer.TabIndex = 20;

        // btnVider
        btnVider.Name = "btnVider";
        btnVider.BackColor = Color.FromArgb(100, 116, 139);
        btnVider.Cursor = Cursors.Hand;
        btnVider.FlatAppearance.BorderSize = 0;
        btnVider.FlatStyle = FlatStyle.Flat;
        btnVider.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnVider.ForeColor = Color.White;
        btnVider.Location = new Point(385, 192);
        btnVider.Size = new Size(110, 36);
        btnVider.Text = "Vider";
        btnVider.UseVisualStyleBackColor = false;
        btnVider.Click += btnVider_Click;
        btnVider.TabIndex = 21;

        // btnFermer
        btnFermer.Name = "btnFermer";
        btnFermer.BackColor = Color.FromArgb(71, 85, 105);
        btnFermer.Cursor = Cursors.Hand;
        btnFermer.FlatAppearance.BorderSize = 0;
        btnFermer.FlatStyle = FlatStyle.Flat;
        btnFermer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFermer.ForeColor = Color.White;
        btnFermer.Location = new Point(505, 192);
        btnFermer.Size = new Size(110, 36);
        btnFermer.Text = "Fermer";
        btnFermer.UseVisualStyleBackColor = false;
        btnFermer.DialogResult = DialogResult.Cancel;
        btnFermer.TabIndex = 22;

        // grpResultat
        grpResultat.Name = "grpResultat";
        grpResultat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpResultat.ForeColor = Color.FromArgb(13, 110, 138);
        grpResultat.Location = new Point(25, 240);
        grpResultat.Size = new Size(950, 108);
        grpResultat.Text = "Résultat et validation";
        grpResultat.TabStop = false;
        grpResultat.TabIndex = 23;

        // lblValeur
        lblValeur.Name = "lblValeur";
        lblValeur.AutoSize = true;
        lblValeur.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblValeur.ForeColor = Color.FromArgb(45, 55, 72);
        lblValeur.Location = new Point(15, 32);
        lblValeur.Text = "Résultat :";
        lblValeur.TabIndex = 24;

        // txtValeur
        txtValeur.Name = "txtValeur";
        txtValeur.BackColor = Color.White;
        txtValeur.Font = new Font("Segoe UI", 9.5F);
        txtValeur.Location = new Point(85, 29);
        txtValeur.PlaceholderText = "Ex : 5.2 g/L";
        txtValeur.Size = new Size(230, 24);
        txtValeur.TabIndex = 25;

        // lblMode
        lblMode.Name = "lblMode";
        lblMode.AutoSize = true;
        lblMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMode.ForeColor = Color.FromArgb(45, 55, 72);
        lblMode.Location = new Point(335, 32);
        lblMode.Text = "Mode :";
        lblMode.TabIndex = 26;

        // cmbMode
        cmbMode.Name = "cmbMode";
        cmbMode.BackColor = Color.White;
        cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMode.Font = new Font("Segoe UI", 9.5F);
        cmbMode.Location = new Point(390, 29);
        cmbMode.Size = new Size(120, 25);
        cmbMode.TabIndex = 27;

        // btnEnregistrer
        btnEnregistrer.Name = "btnEnregistrer";
        btnEnregistrer.BackColor = Color.FromArgb(2, 132, 199);
        btnEnregistrer.Cursor = Cursors.Hand;
        btnEnregistrer.FlatAppearance.BorderSize = 0;
        btnEnregistrer.FlatStyle = FlatStyle.Flat;
        btnEnregistrer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnEnregistrer.ForeColor = Color.White;
        btnEnregistrer.Location = new Point(530, 24);
        btnEnregistrer.Size = new Size(170, 32);
        btnEnregistrer.Text = "Enregistrer résultat";
        btnEnregistrer.UseVisualStyleBackColor = false;
        btnEnregistrer.Click += btnEnregistrer_Click;
        btnEnregistrer.TabIndex = 28;

        // btnValider
        btnValider.Name = "btnValider";
        btnValider.BackColor = Color.FromArgb(22, 163, 74);
        btnValider.Cursor = Cursors.Hand;
        btnValider.FlatAppearance.BorderSize = 0;
        btnValider.FlatStyle = FlatStyle.Flat;
        btnValider.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnValider.ForeColor = Color.White;
        btnValider.Location = new Point(710, 24);
        btnValider.Size = new Size(150, 32);
        btnValider.Text = "Valider l'analyse";
        btnValider.UseVisualStyleBackColor = false;
        btnValider.Click += btnValider_Click;
        btnValider.TabIndex = 29;

        // lblMotif
        lblMotif.Name = "lblMotif";
        lblMotif.AutoSize = true;
        lblMotif.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMotif.ForeColor = Color.FromArgb(45, 55, 72);
        lblMotif.Location = new Point(15, 72);
        lblMotif.Text = "Motif rejet :";
        lblMotif.TabIndex = 30;

        // txtMotifRejet
        txtMotifRejet.Name = "txtMotifRejet";
        txtMotifRejet.BackColor = Color.White;
        txtMotifRejet.Font = new Font("Segoe UI", 9.5F);
        txtMotifRejet.Location = new Point(100, 69);
        txtMotifRejet.PlaceholderText = "Obligatoire pour rejeter l'échantillon";
        txtMotifRejet.Size = new Size(410, 24);
        txtMotifRejet.TabIndex = 31;

        // btnRejeter
        btnRejeter.Name = "btnRejeter";
        btnRejeter.BackColor = Color.FromArgb(220, 38, 38);
        btnRejeter.Cursor = Cursors.Hand;
        btnRejeter.FlatAppearance.BorderSize = 0;
        btnRejeter.FlatStyle = FlatStyle.Flat;
        btnRejeter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRejeter.ForeColor = Color.White;
        btnRejeter.Location = new Point(530, 64);
        btnRejeter.Size = new Size(170, 32);
        btnRejeter.Text = "Rejeter l'échantillon";
        btnRejeter.UseVisualStyleBackColor = false;
        btnRejeter.Click += btnRejeter_Click;
        btnRejeter.TabIndex = 32;

        // lblRecherche
        lblRecherche.Name = "lblRecherche";
        lblRecherche.AutoSize = true;
        lblRecherche.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRecherche.ForeColor = Color.FromArgb(45, 55, 72);
        lblRecherche.Location = new Point(25, 366);
        lblRecherche.Text = "Recherche :";
        lblRecherche.TabIndex = 33;

        // txtRecherche
        txtRecherche.Name = "txtRecherche";
        txtRecherche.BackColor = Color.White;
        txtRecherche.Font = new Font("Segoe UI", 9.5F);
        txtRecherche.Location = new Point(110, 363);
        txtRecherche.PlaceholderText = "Libellé ou patient...";
        txtRecherche.Size = new Size(250, 24);
        txtRecherche.TextChanged += txtRecherche_TextChanged;
        txtRecherche.TabIndex = 34;

        // lblFiltre
        lblFiltre.Name = "lblFiltre";
        lblFiltre.AutoSize = true;
        lblFiltre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblFiltre.ForeColor = Color.FromArgb(45, 55, 72);
        lblFiltre.Location = new Point(385, 366);
        lblFiltre.Text = "Statut :";
        lblFiltre.TabIndex = 35;

        // cmbFiltreStatut
        cmbFiltreStatut.Name = "cmbFiltreStatut";
        cmbFiltreStatut.BackColor = Color.White;
        cmbFiltreStatut.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFiltreStatut.Font = new Font("Segoe UI", 9.5F);
        cmbFiltreStatut.Location = new Point(445, 363);
        cmbFiltreStatut.Size = new Size(160, 25);
        cmbFiltreStatut.SelectedIndexChanged += cmbFiltreStatut_SelectedIndexChanged;
        cmbFiltreStatut.TabIndex = 36;

        // lblCompteur
        lblCompteur.Name = "lblCompteur";
        lblCompteur.AutoSize = true;
        lblCompteur.Font = new Font("Segoe UI", 9.5F);
        lblCompteur.ForeColor = Color.FromArgb(100, 116, 139);
        lblCompteur.Location = new Point(630, 366);
        lblCompteur.Text = "0 analyse(s)";
        lblCompteur.TabIndex = 37;

        // dgvAnalyses
        dgvAnalyses.Name = "dgvAnalyses";
        dgvAnalyses.AllowUserToAddRows = false;
        dgvAnalyses.AllowUserToDeleteRows = false;
        dgvAnalyses.AllowUserToResizeRows = false;
        dgvAnalyses.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvAnalyses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAnalyses.BackgroundColor = Color.White;
        dgvAnalyses.BorderStyle = BorderStyle.None;
        dgvAnalyses.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvAnalyses.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 138);
        dgvAnalyses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvAnalyses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvAnalyses.ColumnHeadersHeight = 34;
        dgvAnalyses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvAnalyses.DefaultCellStyle.BackColor = Color.White;
        dgvAnalyses.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvAnalyses.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvAnalyses.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvAnalyses.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvAnalyses.EnableHeadersVisualStyles = false;
        dgvAnalyses.GridColor = Color.FromArgb(226, 232, 240);
        dgvAnalyses.Location = new Point(25, 398);
        dgvAnalyses.MultiSelect = false;
        dgvAnalyses.ReadOnly = true;
        dgvAnalyses.RowHeadersVisible = false;
        dgvAnalyses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAnalyses.Size = new Size(950, 295);
        dgvAnalyses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAnalyses.CellClick += dgvAnalyses_CellClick;
        dgvAnalyses.TabIndex = 38;

        // FormAnalyses
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnAjouter;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = btnFermer;
        ClientSize = new Size(1000, 710);
        Controls.Add(pnlHeader);
        pnlHeader.Controls.Add(lblTitre);
        Controls.Add(lblLibelle);
        Controls.Add(txtLibelle);
        Controls.Add(lblTarif);
        Controls.Add(txtTarif);
        Controls.Add(lblStatut);
        Controls.Add(cmbStatut);
        Controls.Add(lblPatient);
        Controls.Add(cmbPatient);
        Controls.Add(lblMedecin);
        Controls.Add(cmbMedecin);
        Controls.Add(lblEchantillon);
        Controls.Add(cmbEchantillon);
        Controls.Add(lblNouvelEch);
        Controls.Add(txtCodeBarres);
        Controls.Add(cmbTypeEch);
        Controls.Add(btnCreerEch);
        Controls.Add(btnAjouter);
        Controls.Add(btnModifier);
        Controls.Add(btnSupprimer);
        Controls.Add(btnVider);
        Controls.Add(btnFermer);
        Controls.Add(grpResultat);
        grpResultat.Controls.Add(lblValeur);
        grpResultat.Controls.Add(txtValeur);
        grpResultat.Controls.Add(lblMode);
        grpResultat.Controls.Add(cmbMode);
        grpResultat.Controls.Add(btnEnregistrer);
        grpResultat.Controls.Add(btnValider);
        grpResultat.Controls.Add(lblMotif);
        grpResultat.Controls.Add(txtMotifRejet);
        grpResultat.Controls.Add(btnRejeter);
        Controls.Add(lblRecherche);
        Controls.Add(txtRecherche);
        Controls.Add(lblFiltre);
        Controls.Add(cmbFiltreStatut);
        Controls.Add(lblCompteur);
        Controls.Add(dgvAnalyses);
        MinimumSize = new Size(1000, 640);
        Name = "FormAnalyses";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestion des Analyses";
        Load += FormAnalyses_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpResultat.ResumeLayout(false);
        grpResultat.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAnalyses).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
