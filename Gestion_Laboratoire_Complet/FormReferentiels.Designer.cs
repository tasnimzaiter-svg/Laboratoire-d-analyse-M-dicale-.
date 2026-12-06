namespace GestionLaboratoire;

partial class FormReferentiels
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private TabControl tabReferentiels;
    private TabPage tabMedecins;
    private TabPage tabAssurances;
    private TabPage tabUtilisateurs;
    private Label lblMedNom;
    private TextBox txtMedNom;
    private Label lblMedSpec;
    private TextBox txtMedSpec;
    private Button btnMedAjouter;
    private Button btnMedModifier;
    private Button btnMedSupprimer;
    private Button btnMedVider;
    private DataGridView dgvMedecins;
    private Label lblAssNom;
    private TextBox txtAssNom;
    private Label lblAssTaux;
    private TextBox txtAssTaux;
    private Button btnAssAjouter;
    private Button btnAssModifier;
    private Button btnAssSupprimer;
    private Button btnAssVider;
    private DataGridView dgvAssurances;
    private Label lblUsrRole;
    private ComboBox cmbUsrRole;
    private Label lblUsrNom;
    private TextBox txtUsrNom;
    private Label lblUsrPrenom;
    private TextBox txtUsrPrenom;
    private Label lblUsrMatricule;
    private TextBox txtUsrMatricule;
    private Label lblUsrLogin;
    private TextBox txtUsrLogin;
    private Label lblUsrMdp;
    private TextBox txtUsrMdp;
    private Label lblUsrSpec;
    private TextBox txtUsrSpec;
    private Label lblUsrAide;
    private Button btnUsrAjouter;
    private Button btnUsrModifier;
    private Button btnUsrSupprimer;
    private Button btnUsrVider;
    private DataGridView dgvUtilisateurs;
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
        tabReferentiels = new TabControl();
        tabMedecins = new TabPage();
        tabAssurances = new TabPage();
        tabUtilisateurs = new TabPage();
        lblMedNom = new Label();
        txtMedNom = new TextBox();
        lblMedSpec = new Label();
        txtMedSpec = new TextBox();
        btnMedAjouter = new Button();
        btnMedModifier = new Button();
        btnMedSupprimer = new Button();
        btnMedVider = new Button();
        dgvMedecins = new DataGridView();
        lblAssNom = new Label();
        txtAssNom = new TextBox();
        lblAssTaux = new Label();
        txtAssTaux = new TextBox();
        btnAssAjouter = new Button();
        btnAssModifier = new Button();
        btnAssSupprimer = new Button();
        btnAssVider = new Button();
        dgvAssurances = new DataGridView();
        lblUsrRole = new Label();
        cmbUsrRole = new ComboBox();
        lblUsrNom = new Label();
        txtUsrNom = new TextBox();
        lblUsrPrenom = new Label();
        txtUsrPrenom = new TextBox();
        lblUsrMatricule = new Label();
        txtUsrMatricule = new TextBox();
        lblUsrLogin = new Label();
        txtUsrLogin = new TextBox();
        lblUsrMdp = new Label();
        txtUsrMdp = new TextBox();
        lblUsrSpec = new Label();
        txtUsrSpec = new TextBox();
        lblUsrAide = new Label();
        btnUsrAjouter = new Button();
        btnUsrModifier = new Button();
        btnUsrSupprimer = new Button();
        btnUsrVider = new Button();
        dgvUtilisateurs = new DataGridView();
        btnFermer = new Button();
        pnlHeader.SuspendLayout();
        tabReferentiels.SuspendLayout();
        tabMedecins.SuspendLayout();
        tabAssurances.SuspendLayout();
        tabUtilisateurs.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMedecins).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvAssurances).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvUtilisateurs).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.Name = "pnlHeader";
        pnlHeader.BackColor = Color.FromArgb(13, 110, 138);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Size = new Size(900, 52);
        pnlHeader.TabIndex = 0;

        // lblTitre
        lblTitre.Name = "lblTitre";
        lblTitre.AutoSize = true;
        lblTitre.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblTitre.ForeColor = Color.White;
        lblTitre.Location = new Point(25, 13);
        lblTitre.Text = "Gestion des Référentiels";
        lblTitre.TabIndex = 1;

        // tabReferentiels
        tabReferentiels.Name = "tabReferentiels";
        tabReferentiels.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabReferentiels.Location = new Point(20, 65);
        tabReferentiels.SelectedIndex = 0;
        tabReferentiels.Size = new Size(860, 475);
        tabReferentiels.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabReferentiels.TabIndex = 2;

        // tabMedecins
        tabMedecins.Name = "tabMedecins";
        tabMedecins.BackColor = Color.FromArgb(244, 247, 250);
        tabMedecins.Padding = new Padding(3);
        tabMedecins.Text = "Médecins";
        tabMedecins.UseVisualStyleBackColor = false;
        tabMedecins.TabIndex = 3;

        // tabAssurances
        tabAssurances.Name = "tabAssurances";
        tabAssurances.BackColor = Color.FromArgb(244, 247, 250);
        tabAssurances.Padding = new Padding(3);
        tabAssurances.Text = "Assurances";
        tabAssurances.UseVisualStyleBackColor = false;
        tabAssurances.TabIndex = 4;

        // tabUtilisateurs
        tabUtilisateurs.Name = "tabUtilisateurs";
        tabUtilisateurs.BackColor = Color.FromArgb(244, 247, 250);
        tabUtilisateurs.Padding = new Padding(3);
        tabUtilisateurs.Text = "Utilisateurs";
        tabUtilisateurs.UseVisualStyleBackColor = false;
        tabUtilisateurs.TabIndex = 5;

        // lblMedNom
        lblMedNom.Name = "lblMedNom";
        lblMedNom.AutoSize = true;
        lblMedNom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMedNom.ForeColor = Color.FromArgb(45, 55, 72);
        lblMedNom.Location = new Point(15, 23);
        lblMedNom.Text = "Nom :";
        lblMedNom.TabIndex = 6;

        // txtMedNom
        txtMedNom.Name = "txtMedNom";
        txtMedNom.BackColor = Color.White;
        txtMedNom.Font = new Font("Segoe UI", 9.5F);
        txtMedNom.Location = new Point(110, 20);
        txtMedNom.PlaceholderText = "Ex : Dr Hammami";
        txtMedNom.Size = new Size(220, 24);
        txtMedNom.TabIndex = 7;

        // lblMedSpec
        lblMedSpec.Name = "lblMedSpec";
        lblMedSpec.AutoSize = true;
        lblMedSpec.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMedSpec.ForeColor = Color.FromArgb(45, 55, 72);
        lblMedSpec.Location = new Point(360, 23);
        lblMedSpec.Text = "Spécialité :";
        lblMedSpec.TabIndex = 8;

        // txtMedSpec
        txtMedSpec.Name = "txtMedSpec";
        txtMedSpec.BackColor = Color.White;
        txtMedSpec.Font = new Font("Segoe UI", 9.5F);
        txtMedSpec.Location = new Point(460, 20);
        txtMedSpec.PlaceholderText = "Ex : Cardiologie";
        txtMedSpec.Size = new Size(220, 24);
        txtMedSpec.TabIndex = 9;

        // btnMedAjouter
        btnMedAjouter.Name = "btnMedAjouter";
        btnMedAjouter.BackColor = Color.FromArgb(22, 163, 74);
        btnMedAjouter.Cursor = Cursors.Hand;
        btnMedAjouter.FlatAppearance.BorderSize = 0;
        btnMedAjouter.FlatStyle = FlatStyle.Flat;
        btnMedAjouter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnMedAjouter.ForeColor = Color.White;
        btnMedAjouter.Location = new Point(15, 65);
        btnMedAjouter.Size = new Size(110, 34);
        btnMedAjouter.Text = "Ajouter";
        btnMedAjouter.UseVisualStyleBackColor = false;
        btnMedAjouter.Click += btnMedAjouter_Click;
        btnMedAjouter.TabIndex = 10;

        // btnMedModifier
        btnMedModifier.Name = "btnMedModifier";
        btnMedModifier.BackColor = Color.FromArgb(2, 132, 199);
        btnMedModifier.Cursor = Cursors.Hand;
        btnMedModifier.FlatAppearance.BorderSize = 0;
        btnMedModifier.FlatStyle = FlatStyle.Flat;
        btnMedModifier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnMedModifier.ForeColor = Color.White;
        btnMedModifier.Location = new Point(135, 65);
        btnMedModifier.Size = new Size(110, 34);
        btnMedModifier.Text = "Modifier";
        btnMedModifier.UseVisualStyleBackColor = false;
        btnMedModifier.Click += btnMedModifier_Click;
        btnMedModifier.TabIndex = 11;

        // btnMedSupprimer
        btnMedSupprimer.Name = "btnMedSupprimer";
        btnMedSupprimer.BackColor = Color.FromArgb(220, 38, 38);
        btnMedSupprimer.Cursor = Cursors.Hand;
        btnMedSupprimer.FlatAppearance.BorderSize = 0;
        btnMedSupprimer.FlatStyle = FlatStyle.Flat;
        btnMedSupprimer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnMedSupprimer.ForeColor = Color.White;
        btnMedSupprimer.Location = new Point(255, 65);
        btnMedSupprimer.Size = new Size(110, 34);
        btnMedSupprimer.Text = "Supprimer";
        btnMedSupprimer.UseVisualStyleBackColor = false;
        btnMedSupprimer.Click += btnMedSupprimer_Click;
        btnMedSupprimer.TabIndex = 12;

        // btnMedVider
        btnMedVider.Name = "btnMedVider";
        btnMedVider.BackColor = Color.FromArgb(100, 116, 139);
        btnMedVider.Cursor = Cursors.Hand;
        btnMedVider.FlatAppearance.BorderSize = 0;
        btnMedVider.FlatStyle = FlatStyle.Flat;
        btnMedVider.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnMedVider.ForeColor = Color.White;
        btnMedVider.Location = new Point(375, 65);
        btnMedVider.Size = new Size(110, 34);
        btnMedVider.Text = "Vider";
        btnMedVider.UseVisualStyleBackColor = false;
        btnMedVider.Click += btnMedVider_Click;
        btnMedVider.TabIndex = 13;

        // dgvMedecins
        dgvMedecins.Name = "dgvMedecins";
        dgvMedecins.AllowUserToAddRows = false;
        dgvMedecins.AllowUserToDeleteRows = false;
        dgvMedecins.AllowUserToResizeRows = false;
        dgvMedecins.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvMedecins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMedecins.BackgroundColor = Color.White;
        dgvMedecins.BorderStyle = BorderStyle.None;
        dgvMedecins.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvMedecins.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 138);
        dgvMedecins.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvMedecins.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvMedecins.ColumnHeadersHeight = 34;
        dgvMedecins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvMedecins.DefaultCellStyle.BackColor = Color.White;
        dgvMedecins.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvMedecins.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvMedecins.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvMedecins.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvMedecins.EnableHeadersVisualStyles = false;
        dgvMedecins.GridColor = Color.FromArgb(226, 232, 240);
        dgvMedecins.Location = new Point(15, 115);
        dgvMedecins.MultiSelect = false;
        dgvMedecins.ReadOnly = true;
        dgvMedecins.RowHeadersVisible = false;
        dgvMedecins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMedecins.Size = new Size(820, 315);
        dgvMedecins.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvMedecins.CellClick += dgvMedecins_CellClick;
        dgvMedecins.TabIndex = 14;

        // lblAssNom
        lblAssNom.Name = "lblAssNom";
        lblAssNom.AutoSize = true;
        lblAssNom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAssNom.ForeColor = Color.FromArgb(45, 55, 72);
        lblAssNom.Location = new Point(15, 23);
        lblAssNom.Text = "Nom :";
        lblAssNom.TabIndex = 15;

        // txtAssNom
        txtAssNom.Name = "txtAssNom";
        txtAssNom.BackColor = Color.White;
        txtAssNom.Font = new Font("Segoe UI", 9.5F);
        txtAssNom.Location = new Point(110, 20);
        txtAssNom.PlaceholderText = "Ex : CNAM";
        txtAssNom.Size = new Size(220, 24);
        txtAssNom.TabIndex = 16;

        // lblAssTaux
        lblAssTaux.Name = "lblAssTaux";
        lblAssTaux.AutoSize = true;
        lblAssTaux.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAssTaux.ForeColor = Color.FromArgb(45, 55, 72);
        lblAssTaux.Location = new Point(360, 23);
        lblAssTaux.Text = "Taux (%) :";
        lblAssTaux.TabIndex = 17;

        // txtAssTaux
        txtAssTaux.Name = "txtAssTaux";
        txtAssTaux.BackColor = Color.White;
        txtAssTaux.Font = new Font("Segoe UI", 9.5F);
        txtAssTaux.Location = new Point(460, 20);
        txtAssTaux.PlaceholderText = "Ex : 70";
        txtAssTaux.Size = new Size(120, 24);
        txtAssTaux.TabIndex = 18;

        // btnAssAjouter
        btnAssAjouter.Name = "btnAssAjouter";
        btnAssAjouter.BackColor = Color.FromArgb(22, 163, 74);
        btnAssAjouter.Cursor = Cursors.Hand;
        btnAssAjouter.FlatAppearance.BorderSize = 0;
        btnAssAjouter.FlatStyle = FlatStyle.Flat;
        btnAssAjouter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAssAjouter.ForeColor = Color.White;
        btnAssAjouter.Location = new Point(15, 65);
        btnAssAjouter.Size = new Size(110, 34);
        btnAssAjouter.Text = "Ajouter";
        btnAssAjouter.UseVisualStyleBackColor = false;
        btnAssAjouter.Click += btnAssAjouter_Click;
        btnAssAjouter.TabIndex = 19;

        // btnAssModifier
        btnAssModifier.Name = "btnAssModifier";
        btnAssModifier.BackColor = Color.FromArgb(2, 132, 199);
        btnAssModifier.Cursor = Cursors.Hand;
        btnAssModifier.FlatAppearance.BorderSize = 0;
        btnAssModifier.FlatStyle = FlatStyle.Flat;
        btnAssModifier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAssModifier.ForeColor = Color.White;
        btnAssModifier.Location = new Point(135, 65);
        btnAssModifier.Size = new Size(110, 34);
        btnAssModifier.Text = "Modifier";
        btnAssModifier.UseVisualStyleBackColor = false;
        btnAssModifier.Click += btnAssModifier_Click;
        btnAssModifier.TabIndex = 20;

        // btnAssSupprimer
        btnAssSupprimer.Name = "btnAssSupprimer";
        btnAssSupprimer.BackColor = Color.FromArgb(220, 38, 38);
        btnAssSupprimer.Cursor = Cursors.Hand;
        btnAssSupprimer.FlatAppearance.BorderSize = 0;
        btnAssSupprimer.FlatStyle = FlatStyle.Flat;
        btnAssSupprimer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAssSupprimer.ForeColor = Color.White;
        btnAssSupprimer.Location = new Point(255, 65);
        btnAssSupprimer.Size = new Size(110, 34);
        btnAssSupprimer.Text = "Supprimer";
        btnAssSupprimer.UseVisualStyleBackColor = false;
        btnAssSupprimer.Click += btnAssSupprimer_Click;
        btnAssSupprimer.TabIndex = 21;

        // btnAssVider
        btnAssVider.Name = "btnAssVider";
        btnAssVider.BackColor = Color.FromArgb(100, 116, 139);
        btnAssVider.Cursor = Cursors.Hand;
        btnAssVider.FlatAppearance.BorderSize = 0;
        btnAssVider.FlatStyle = FlatStyle.Flat;
        btnAssVider.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAssVider.ForeColor = Color.White;
        btnAssVider.Location = new Point(375, 65);
        btnAssVider.Size = new Size(110, 34);
        btnAssVider.Text = "Vider";
        btnAssVider.UseVisualStyleBackColor = false;
        btnAssVider.Click += btnAssVider_Click;
        btnAssVider.TabIndex = 22;

        // dgvAssurances
        dgvAssurances.Name = "dgvAssurances";
        dgvAssurances.AllowUserToAddRows = false;
        dgvAssurances.AllowUserToDeleteRows = false;
        dgvAssurances.AllowUserToResizeRows = false;
        dgvAssurances.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvAssurances.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAssurances.BackgroundColor = Color.White;
        dgvAssurances.BorderStyle = BorderStyle.None;
        dgvAssurances.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvAssurances.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 138);
        dgvAssurances.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvAssurances.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvAssurances.ColumnHeadersHeight = 34;
        dgvAssurances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvAssurances.DefaultCellStyle.BackColor = Color.White;
        dgvAssurances.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvAssurances.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvAssurances.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvAssurances.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvAssurances.EnableHeadersVisualStyles = false;
        dgvAssurances.GridColor = Color.FromArgb(226, 232, 240);
        dgvAssurances.Location = new Point(15, 115);
        dgvAssurances.MultiSelect = false;
        dgvAssurances.ReadOnly = true;
        dgvAssurances.RowHeadersVisible = false;
        dgvAssurances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAssurances.Size = new Size(820, 315);
        dgvAssurances.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAssurances.CellClick += dgvAssurances_CellClick;
        dgvAssurances.TabIndex = 23;

        // lblUsrRole
        lblUsrRole.Name = "lblUsrRole";
        lblUsrRole.AutoSize = true;
        lblUsrRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsrRole.ForeColor = Color.FromArgb(45, 55, 72);
        lblUsrRole.Location = new Point(15, 23);
        lblUsrRole.Text = "Rôle :";
        lblUsrRole.TabIndex = 24;

        // cmbUsrRole
        cmbUsrRole.Name = "cmbUsrRole";
        cmbUsrRole.BackColor = Color.White;
        cmbUsrRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUsrRole.Font = new Font("Segoe UI", 9.5F);
        cmbUsrRole.Location = new Point(100, 20);
        cmbUsrRole.Size = new Size(170, 25);
        cmbUsrRole.TabIndex = 25;

        // lblUsrNom
        lblUsrNom.Name = "lblUsrNom";
        lblUsrNom.AutoSize = true;
        lblUsrNom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsrNom.ForeColor = Color.FromArgb(45, 55, 72);
        lblUsrNom.Location = new Point(300, 23);
        lblUsrNom.Text = "Nom :";
        lblUsrNom.TabIndex = 26;

        // txtUsrNom
        txtUsrNom.Name = "txtUsrNom";
        txtUsrNom.BackColor = Color.White;
        txtUsrNom.Font = new Font("Segoe UI", 9.5F);
        txtUsrNom.Location = new Point(370, 20);
        txtUsrNom.Size = new Size(170, 24);
        txtUsrNom.TabIndex = 27;

        // lblUsrPrenom
        lblUsrPrenom.Name = "lblUsrPrenom";
        lblUsrPrenom.AutoSize = true;
        lblUsrPrenom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsrPrenom.ForeColor = Color.FromArgb(45, 55, 72);
        lblUsrPrenom.Location = new Point(570, 23);
        lblUsrPrenom.Text = "Prénom :";
        lblUsrPrenom.TabIndex = 28;

        // txtUsrPrenom
        txtUsrPrenom.Name = "txtUsrPrenom";
        txtUsrPrenom.BackColor = Color.White;
        txtUsrPrenom.Font = new Font("Segoe UI", 9.5F);
        txtUsrPrenom.Location = new Point(640, 20);
        txtUsrPrenom.Size = new Size(170, 24);
        txtUsrPrenom.TabIndex = 29;

        // lblUsrMatricule
        lblUsrMatricule.Name = "lblUsrMatricule";
        lblUsrMatricule.AutoSize = true;
        lblUsrMatricule.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsrMatricule.ForeColor = Color.FromArgb(45, 55, 72);
        lblUsrMatricule.Location = new Point(15, 63);
        lblUsrMatricule.Text = "Matricule :";
        lblUsrMatricule.TabIndex = 30;

        // txtUsrMatricule
        txtUsrMatricule.Name = "txtUsrMatricule";
        txtUsrMatricule.BackColor = Color.White;
        txtUsrMatricule.Font = new Font("Segoe UI", 9.5F);
        txtUsrMatricule.Location = new Point(100, 60);
        txtUsrMatricule.PlaceholderText = "Ex : SEC002";
        txtUsrMatricule.Size = new Size(170, 24);
        txtUsrMatricule.TabIndex = 31;

        // lblUsrLogin
        lblUsrLogin.Name = "lblUsrLogin";
        lblUsrLogin.AutoSize = true;
        lblUsrLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsrLogin.ForeColor = Color.FromArgb(45, 55, 72);
        lblUsrLogin.Location = new Point(300, 63);
        lblUsrLogin.Text = "Login :";
        lblUsrLogin.TabIndex = 32;

        // txtUsrLogin
        txtUsrLogin.Name = "txtUsrLogin";
        txtUsrLogin.BackColor = Color.White;
        txtUsrLogin.Font = new Font("Segoe UI", 9.5F);
        txtUsrLogin.Location = new Point(370, 60);
        txtUsrLogin.Size = new Size(170, 24);
        txtUsrLogin.TabIndex = 33;

        // lblUsrMdp
        lblUsrMdp.Name = "lblUsrMdp";
        lblUsrMdp.AutoSize = true;
        lblUsrMdp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsrMdp.ForeColor = Color.FromArgb(45, 55, 72);
        lblUsrMdp.Location = new Point(570, 63);
        lblUsrMdp.Text = "Mot de passe :";
        lblUsrMdp.TabIndex = 34;

        // txtUsrMdp
        txtUsrMdp.Name = "txtUsrMdp";
        txtUsrMdp.BackColor = Color.White;
        txtUsrMdp.Font = new Font("Segoe UI", 9.5F);
        txtUsrMdp.Location = new Point(670, 60);
        txtUsrMdp.Size = new Size(140, 24);
        txtUsrMdp.UseSystemPasswordChar = true;
        txtUsrMdp.TabIndex = 35;

        // lblUsrSpec
        lblUsrSpec.Name = "lblUsrSpec";
        lblUsrSpec.AutoSize = true;
        lblUsrSpec.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUsrSpec.ForeColor = Color.FromArgb(45, 55, 72);
        lblUsrSpec.Location = new Point(15, 103);
        lblUsrSpec.Text = "Spécialité :";
        lblUsrSpec.TabIndex = 36;

        // txtUsrSpec
        txtUsrSpec.Name = "txtUsrSpec";
        txtUsrSpec.BackColor = Color.White;
        txtUsrSpec.Font = new Font("Segoe UI", 9.5F);
        txtUsrSpec.Location = new Point(100, 100);
        txtUsrSpec.PlaceholderText = "Techniciens seulement";
        txtUsrSpec.Size = new Size(170, 24);
        txtUsrSpec.TabIndex = 37;

        // lblUsrAide
        lblUsrAide.Name = "lblUsrAide";
        lblUsrAide.AutoSize = true;
        lblUsrAide.Font = new Font("Segoe UI", 8.5F);
        lblUsrAide.ForeColor = Color.FromArgb(100, 116, 139);
        lblUsrAide.Location = new Point(300, 103);
        lblUsrAide.Text = "(Modification : laissez le mot de passe vide pour le conserver)";
        lblUsrAide.TabIndex = 38;

        // btnUsrAjouter
        btnUsrAjouter.Name = "btnUsrAjouter";
        btnUsrAjouter.BackColor = Color.FromArgb(22, 163, 74);
        btnUsrAjouter.Cursor = Cursors.Hand;
        btnUsrAjouter.FlatAppearance.BorderSize = 0;
        btnUsrAjouter.FlatStyle = FlatStyle.Flat;
        btnUsrAjouter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnUsrAjouter.ForeColor = Color.White;
        btnUsrAjouter.Location = new Point(15, 140);
        btnUsrAjouter.Size = new Size(110, 34);
        btnUsrAjouter.Text = "Ajouter";
        btnUsrAjouter.UseVisualStyleBackColor = false;
        btnUsrAjouter.Click += btnUsrAjouter_Click;
        btnUsrAjouter.TabIndex = 39;

        // btnUsrModifier
        btnUsrModifier.Name = "btnUsrModifier";
        btnUsrModifier.BackColor = Color.FromArgb(2, 132, 199);
        btnUsrModifier.Cursor = Cursors.Hand;
        btnUsrModifier.FlatAppearance.BorderSize = 0;
        btnUsrModifier.FlatStyle = FlatStyle.Flat;
        btnUsrModifier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnUsrModifier.ForeColor = Color.White;
        btnUsrModifier.Location = new Point(135, 140);
        btnUsrModifier.Size = new Size(110, 34);
        btnUsrModifier.Text = "Modifier";
        btnUsrModifier.UseVisualStyleBackColor = false;
        btnUsrModifier.Click += btnUsrModifier_Click;
        btnUsrModifier.TabIndex = 40;

        // btnUsrSupprimer
        btnUsrSupprimer.Name = "btnUsrSupprimer";
        btnUsrSupprimer.BackColor = Color.FromArgb(220, 38, 38);
        btnUsrSupprimer.Cursor = Cursors.Hand;
        btnUsrSupprimer.FlatAppearance.BorderSize = 0;
        btnUsrSupprimer.FlatStyle = FlatStyle.Flat;
        btnUsrSupprimer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnUsrSupprimer.ForeColor = Color.White;
        btnUsrSupprimer.Location = new Point(255, 140);
        btnUsrSupprimer.Size = new Size(110, 34);
        btnUsrSupprimer.Text = "Supprimer";
        btnUsrSupprimer.UseVisualStyleBackColor = false;
        btnUsrSupprimer.Click += btnUsrSupprimer_Click;
        btnUsrSupprimer.TabIndex = 41;

        // btnUsrVider
        btnUsrVider.Name = "btnUsrVider";
        btnUsrVider.BackColor = Color.FromArgb(100, 116, 139);
        btnUsrVider.Cursor = Cursors.Hand;
        btnUsrVider.FlatAppearance.BorderSize = 0;
        btnUsrVider.FlatStyle = FlatStyle.Flat;
        btnUsrVider.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnUsrVider.ForeColor = Color.White;
        btnUsrVider.Location = new Point(375, 140);
        btnUsrVider.Size = new Size(110, 34);
        btnUsrVider.Text = "Vider";
        btnUsrVider.UseVisualStyleBackColor = false;
        btnUsrVider.Click += btnUsrVider_Click;
        btnUsrVider.TabIndex = 42;

        // dgvUtilisateurs
        dgvUtilisateurs.Name = "dgvUtilisateurs";
        dgvUtilisateurs.AllowUserToAddRows = false;
        dgvUtilisateurs.AllowUserToDeleteRows = false;
        dgvUtilisateurs.AllowUserToResizeRows = false;
        dgvUtilisateurs.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvUtilisateurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUtilisateurs.BackgroundColor = Color.White;
        dgvUtilisateurs.BorderStyle = BorderStyle.None;
        dgvUtilisateurs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvUtilisateurs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 138);
        dgvUtilisateurs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvUtilisateurs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvUtilisateurs.ColumnHeadersHeight = 34;
        dgvUtilisateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvUtilisateurs.DefaultCellStyle.BackColor = Color.White;
        dgvUtilisateurs.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvUtilisateurs.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvUtilisateurs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvUtilisateurs.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvUtilisateurs.EnableHeadersVisualStyles = false;
        dgvUtilisateurs.GridColor = Color.FromArgb(226, 232, 240);
        dgvUtilisateurs.Location = new Point(15, 190);
        dgvUtilisateurs.MultiSelect = false;
        dgvUtilisateurs.ReadOnly = true;
        dgvUtilisateurs.RowHeadersVisible = false;
        dgvUtilisateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUtilisateurs.Size = new Size(820, 240);
        dgvUtilisateurs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvUtilisateurs.CellClick += dgvUtilisateurs_CellClick;
        dgvUtilisateurs.TabIndex = 43;

        // btnFermer
        btnFermer.Name = "btnFermer";
        btnFermer.BackColor = Color.FromArgb(71, 85, 105);
        btnFermer.Cursor = Cursors.Hand;
        btnFermer.FlatAppearance.BorderSize = 0;
        btnFermer.FlatStyle = FlatStyle.Flat;
        btnFermer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFermer.ForeColor = Color.White;
        btnFermer.Location = new Point(770, 550);
        btnFermer.Size = new Size(110, 36);
        btnFermer.Text = "Fermer";
        btnFermer.UseVisualStyleBackColor = false;
        btnFermer.DialogResult = DialogResult.Cancel;
        btnFermer.TabIndex = 44;
        btnFermer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        // FormReferentiels
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = btnFermer;
        ClientSize = new Size(900, 600);
        Controls.Add(pnlHeader);
        pnlHeader.Controls.Add(lblTitre);
        Controls.Add(tabReferentiels);
        tabReferentiels.Controls.Add(tabMedecins);
        tabReferentiels.Controls.Add(tabAssurances);
        tabReferentiels.Controls.Add(tabUtilisateurs);
        tabMedecins.Controls.Add(lblMedNom);
        tabMedecins.Controls.Add(txtMedNom);
        tabMedecins.Controls.Add(lblMedSpec);
        tabMedecins.Controls.Add(txtMedSpec);
        tabMedecins.Controls.Add(btnMedAjouter);
        tabMedecins.Controls.Add(btnMedModifier);
        tabMedecins.Controls.Add(btnMedSupprimer);
        tabMedecins.Controls.Add(btnMedVider);
        tabMedecins.Controls.Add(dgvMedecins);
        tabAssurances.Controls.Add(lblAssNom);
        tabAssurances.Controls.Add(txtAssNom);
        tabAssurances.Controls.Add(lblAssTaux);
        tabAssurances.Controls.Add(txtAssTaux);
        tabAssurances.Controls.Add(btnAssAjouter);
        tabAssurances.Controls.Add(btnAssModifier);
        tabAssurances.Controls.Add(btnAssSupprimer);
        tabAssurances.Controls.Add(btnAssVider);
        tabAssurances.Controls.Add(dgvAssurances);
        tabUtilisateurs.Controls.Add(lblUsrRole);
        tabUtilisateurs.Controls.Add(cmbUsrRole);
        tabUtilisateurs.Controls.Add(lblUsrNom);
        tabUtilisateurs.Controls.Add(txtUsrNom);
        tabUtilisateurs.Controls.Add(lblUsrPrenom);
        tabUtilisateurs.Controls.Add(txtUsrPrenom);
        tabUtilisateurs.Controls.Add(lblUsrMatricule);
        tabUtilisateurs.Controls.Add(txtUsrMatricule);
        tabUtilisateurs.Controls.Add(lblUsrLogin);
        tabUtilisateurs.Controls.Add(txtUsrLogin);
        tabUtilisateurs.Controls.Add(lblUsrMdp);
        tabUtilisateurs.Controls.Add(txtUsrMdp);
        tabUtilisateurs.Controls.Add(lblUsrSpec);
        tabUtilisateurs.Controls.Add(txtUsrSpec);
        tabUtilisateurs.Controls.Add(lblUsrAide);
        tabUtilisateurs.Controls.Add(btnUsrAjouter);
        tabUtilisateurs.Controls.Add(btnUsrModifier);
        tabUtilisateurs.Controls.Add(btnUsrSupprimer);
        tabUtilisateurs.Controls.Add(btnUsrVider);
        tabUtilisateurs.Controls.Add(dgvUtilisateurs);
        Controls.Add(btnFermer);
        MinimumSize = new Size(900, 600);
        Name = "FormReferentiels";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestion des Référentiels";
        Load += FormReferentiels_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tabReferentiels.ResumeLayout(false);
        tabReferentiels.PerformLayout();
        tabMedecins.ResumeLayout(false);
        tabMedecins.PerformLayout();
        tabAssurances.ResumeLayout(false);
        tabAssurances.PerformLayout();
        tabUtilisateurs.ResumeLayout(false);
        tabUtilisateurs.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMedecins).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvAssurances).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvUtilisateurs).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
