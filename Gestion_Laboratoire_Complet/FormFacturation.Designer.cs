namespace GestionLaboratoire;

partial class FormFacturation
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader;
    private Label lblTitre;
    private Label lblPatient;
    private ComboBox cmbPatient;
    private Label lblAssuranceInfo;
    private Label lblAnalysesTitre;
    private DataGridView dgvAnalyses;
    private Panel pnlResume;
    private Label lblTotalTexte;
    private Label lblTotalVal;
    private Label lblPartAssTexte;
    private Label lblPartAssVal;
    private Label lblPartPatTexte;
    private Label lblPartPatVal;
    private Button btnCreerFacture;
    private Label lblFactures;
    private DataGridView dgvFactures;
    private Panel pnlPaiement;
    private Label lblFactureSel;
    private Label lblReste;
    private Label lblMontant;
    private TextBox txtMontant;
    private Label lblMode;
    private ComboBox cmbMode;
    private Button btnToutPayer;
    private Button btnPayer;
    private Button btnFermer;
    private DataGridViewCheckBoxColumn colChoix;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colLibelle;
    private DataGridViewTextBoxColumn colTarif;
    private DataGridViewTextBoxColumn colStatut;
    private DataGridViewTextBoxColumn colValide;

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
        lblPatient = new Label();
        cmbPatient = new ComboBox();
        lblAssuranceInfo = new Label();
        lblAnalysesTitre = new Label();
        dgvAnalyses = new DataGridView();
        pnlResume = new Panel();
        lblTotalTexte = new Label();
        lblTotalVal = new Label();
        lblPartAssTexte = new Label();
        lblPartAssVal = new Label();
        lblPartPatTexte = new Label();
        lblPartPatVal = new Label();
        btnCreerFacture = new Button();
        lblFactures = new Label();
        dgvFactures = new DataGridView();
        pnlPaiement = new Panel();
        lblFactureSel = new Label();
        lblReste = new Label();
        lblMontant = new Label();
        txtMontant = new TextBox();
        lblMode = new Label();
        cmbMode = new ComboBox();
        btnToutPayer = new Button();
        btnPayer = new Button();
        btnFermer = new Button();
        colChoix = new DataGridViewCheckBoxColumn();
        colId = new DataGridViewTextBoxColumn();
        colLibelle = new DataGridViewTextBoxColumn();
        colTarif = new DataGridViewTextBoxColumn();
        colStatut = new DataGridViewTextBoxColumn();
        colValide = new DataGridViewTextBoxColumn();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAnalyses).BeginInit();
        pnlResume.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFactures).BeginInit();
        pnlPaiement.SuspendLayout();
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
        lblTitre.Text = "Facturation et Paiements";
        lblTitre.TabIndex = 1;

        // lblPatient
        lblPatient.Name = "lblPatient";
        lblPatient.AutoSize = true;
        lblPatient.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPatient.ForeColor = Color.FromArgb(45, 55, 72);
        lblPatient.Location = new Point(25, 73);
        lblPatient.Text = "Patient :";
        lblPatient.TabIndex = 2;

        // cmbPatient
        cmbPatient.Name = "cmbPatient";
        cmbPatient.BackColor = Color.White;
        cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPatient.Font = new Font("Segoe UI", 9.5F);
        cmbPatient.Location = new Point(95, 70);
        cmbPatient.Size = new Size(260, 25);
        cmbPatient.SelectedIndexChanged += cmbPatient_SelectedIndexChanged;
        cmbPatient.TabIndex = 3;

        // lblAssuranceInfo
        lblAssuranceInfo.Name = "lblAssuranceInfo";
        lblAssuranceInfo.AutoSize = true;
        lblAssuranceInfo.Font = new Font("Segoe UI", 9.5F);
        lblAssuranceInfo.ForeColor = Color.FromArgb(100, 116, 139);
        lblAssuranceInfo.Location = new Point(385, 73);
        lblAssuranceInfo.Text = "Assurance : -";
        lblAssuranceInfo.TabIndex = 4;

        // lblAnalysesTitre
        lblAnalysesTitre.Name = "lblAnalysesTitre";
        lblAnalysesTitre.AutoSize = true;
        lblAnalysesTitre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAnalysesTitre.ForeColor = Color.FromArgb(45, 55, 72);
        lblAnalysesTitre.Location = new Point(25, 108);
        lblAnalysesTitre.Text = "Analyses non facturées (cochez celles à facturer) :";
        lblAnalysesTitre.TabIndex = 5;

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
        dgvAnalyses.Location = new Point(25, 130);
        dgvAnalyses.MultiSelect = false;
        dgvAnalyses.ReadOnly = false;
        dgvAnalyses.RowHeadersVisible = false;
        dgvAnalyses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAnalyses.Size = new Size(600, 170);
        dgvAnalyses.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        dgvAnalyses.Columns.AddRange(new DataGridViewColumn[] { colChoix, colId, colLibelle, colTarif, colStatut, colValide });
        dgvAnalyses.CurrentCellDirtyStateChanged += dgvAnalyses_CurrentCellDirtyStateChanged;
        dgvAnalyses.CellValueChanged += dgvAnalyses_CellValueChanged;
        dgvAnalyses.TabIndex = 6;

        // pnlResume
        pnlResume.Name = "pnlResume";
        pnlResume.BackColor = Color.White;
        pnlResume.BorderStyle = BorderStyle.FixedSingle;
        pnlResume.Location = new Point(645, 130);
        pnlResume.Size = new Size(330, 170);
        pnlResume.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        pnlResume.TabIndex = 7;

        // lblTotalTexte
        lblTotalTexte.Name = "lblTotalTexte";
        lblTotalTexte.AutoSize = true;
        lblTotalTexte.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTotalTexte.ForeColor = Color.FromArgb(100, 116, 139);
        lblTotalTexte.Location = new Point(15, 6);
        lblTotalTexte.Text = "Montant total :";
        lblTotalTexte.TabIndex = 8;

        // lblTotalVal
        lblTotalVal.Name = "lblTotalVal";
        lblTotalVal.AutoSize = true;
        lblTotalVal.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblTotalVal.ForeColor = Color.FromArgb(13, 110, 138);
        lblTotalVal.Location = new Point(15, 22);
        lblTotalVal.Text = "0.00 DT";
        lblTotalVal.TabIndex = 9;

        // lblPartAssTexte
        lblPartAssTexte.Name = "lblPartAssTexte";
        lblPartAssTexte.AutoSize = true;
        lblPartAssTexte.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPartAssTexte.ForeColor = Color.FromArgb(100, 116, 139);
        lblPartAssTexte.Location = new Point(15, 50);
        lblPartAssTexte.Text = "Part assurance :";
        lblPartAssTexte.TabIndex = 10;

        // lblPartAssVal
        lblPartAssVal.Name = "lblPartAssVal";
        lblPartAssVal.AutoSize = true;
        lblPartAssVal.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblPartAssVal.ForeColor = Color.FromArgb(22, 163, 74);
        lblPartAssVal.Location = new Point(15, 66);
        lblPartAssVal.Text = "0.00 DT";
        lblPartAssVal.TabIndex = 11;

        // lblPartPatTexte
        lblPartPatTexte.Name = "lblPartPatTexte";
        lblPartPatTexte.AutoSize = true;
        lblPartPatTexte.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPartPatTexte.ForeColor = Color.FromArgb(100, 116, 139);
        lblPartPatTexte.Location = new Point(15, 94);
        lblPartPatTexte.Text = "Part patient :";
        lblPartPatTexte.TabIndex = 12;

        // lblPartPatVal
        lblPartPatVal.Name = "lblPartPatVal";
        lblPartPatVal.AutoSize = true;
        lblPartPatVal.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblPartPatVal.ForeColor = Color.FromArgb(217, 119, 6);
        lblPartPatVal.Location = new Point(15, 110);
        lblPartPatVal.Text = "0.00 DT";
        lblPartPatVal.TabIndex = 13;

        // btnCreerFacture
        btnCreerFacture.Name = "btnCreerFacture";
        btnCreerFacture.BackColor = Color.FromArgb(22, 163, 74);
        btnCreerFacture.Cursor = Cursors.Hand;
        btnCreerFacture.FlatAppearance.BorderSize = 0;
        btnCreerFacture.FlatStyle = FlatStyle.Flat;
        btnCreerFacture.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCreerFacture.ForeColor = Color.White;
        btnCreerFacture.Location = new Point(175, 124);
        btnCreerFacture.Size = new Size(140, 36);
        btnCreerFacture.Text = "Créer la facture";
        btnCreerFacture.UseVisualStyleBackColor = false;
        btnCreerFacture.Click += btnCreerFacture_Click;
        btnCreerFacture.TabIndex = 14;

        // lblFactures
        lblFactures.Name = "lblFactures";
        lblFactures.AutoSize = true;
        lblFactures.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblFactures.ForeColor = Color.FromArgb(45, 55, 72);
        lblFactures.Location = new Point(25, 315);
        lblFactures.Text = "Factures du patient (cliquez sur une facture pour l'encaisser) :";
        lblFactures.TabIndex = 15;

        // dgvFactures
        dgvFactures.Name = "dgvFactures";
        dgvFactures.AllowUserToAddRows = false;
        dgvFactures.AllowUserToDeleteRows = false;
        dgvFactures.AllowUserToResizeRows = false;
        dgvFactures.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
        dgvFactures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvFactures.BackgroundColor = Color.White;
        dgvFactures.BorderStyle = BorderStyle.None;
        dgvFactures.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvFactures.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 110, 138);
        dgvFactures.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dgvFactures.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvFactures.ColumnHeadersHeight = 34;
        dgvFactures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvFactures.DefaultCellStyle.BackColor = Color.White;
        dgvFactures.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        dgvFactures.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
        dgvFactures.DefaultCellStyle.SelectionBackColor = Color.FromArgb(186, 230, 253);
        dgvFactures.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
        dgvFactures.EnableHeadersVisualStyles = false;
        dgvFactures.GridColor = Color.FromArgb(226, 232, 240);
        dgvFactures.Location = new Point(25, 337);
        dgvFactures.MultiSelect = false;
        dgvFactures.ReadOnly = true;
        dgvFactures.RowHeadersVisible = false;
        dgvFactures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFactures.Size = new Size(950, 140);
        dgvFactures.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvFactures.CellClick += dgvFactures_CellClick;
        dgvFactures.TabIndex = 16;

        // pnlPaiement
        pnlPaiement.Name = "pnlPaiement";
        pnlPaiement.BackColor = Color.White;
        pnlPaiement.BorderStyle = BorderStyle.FixedSingle;
        pnlPaiement.Location = new Point(25, 490);
        pnlPaiement.Size = new Size(950, 110);
        pnlPaiement.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        pnlPaiement.TabIndex = 17;

        // lblFactureSel
        lblFactureSel.Name = "lblFactureSel";
        lblFactureSel.AutoSize = true;
        lblFactureSel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFactureSel.ForeColor = Color.FromArgb(13, 110, 138);
        lblFactureSel.Location = new Point(15, 12);
        lblFactureSel.Text = "Facture sélectionnée : aucune";
        lblFactureSel.TabIndex = 18;

        // lblReste
        lblReste.Name = "lblReste";
        lblReste.AutoSize = true;
        lblReste.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblReste.ForeColor = Color.FromArgb(220, 38, 38);
        lblReste.Location = new Point(400, 12);
        lblReste.Text = "Reste à payer : 0.00 DT";
        lblReste.TabIndex = 19;

        // lblMontant
        lblMontant.Name = "lblMontant";
        lblMontant.AutoSize = true;
        lblMontant.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMontant.ForeColor = Color.FromArgb(45, 55, 72);
        lblMontant.Location = new Point(15, 66);
        lblMontant.Text = "Montant (DT) :";
        lblMontant.TabIndex = 20;

        // txtMontant
        txtMontant.Name = "txtMontant";
        txtMontant.BackColor = Color.White;
        txtMontant.Font = new Font("Segoe UI", 9.5F);
        txtMontant.Location = new Point(115, 63);
        txtMontant.PlaceholderText = "Ex : 20.5";
        txtMontant.Size = new Size(110, 24);
        txtMontant.TabIndex = 21;

        // lblMode
        lblMode.Name = "lblMode";
        lblMode.AutoSize = true;
        lblMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMode.ForeColor = Color.FromArgb(45, 55, 72);
        lblMode.Location = new Point(245, 66);
        lblMode.Text = "Mode :";
        lblMode.TabIndex = 22;

        // cmbMode
        cmbMode.Name = "cmbMode";
        cmbMode.BackColor = Color.White;
        cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMode.Font = new Font("Segoe UI", 9.5F);
        cmbMode.Location = new Point(295, 63);
        cmbMode.Size = new Size(150, 25);
        cmbMode.TabIndex = 23;

        // btnToutPayer
        btnToutPayer.Name = "btnToutPayer";
        btnToutPayer.BackColor = Color.FromArgb(100, 116, 139);
        btnToutPayer.Cursor = Cursors.Hand;
        btnToutPayer.FlatAppearance.BorderSize = 0;
        btnToutPayer.FlatStyle = FlatStyle.Flat;
        btnToutPayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnToutPayer.ForeColor = Color.White;
        btnToutPayer.Location = new Point(465, 58);
        btnToutPayer.Size = new Size(120, 34);
        btnToutPayer.Text = "Tout le reste";
        btnToutPayer.UseVisualStyleBackColor = false;
        btnToutPayer.Click += btnToutPayer_Click;
        btnToutPayer.TabIndex = 24;

        // btnPayer
        btnPayer.Name = "btnPayer";
        btnPayer.BackColor = Color.FromArgb(22, 163, 74);
        btnPayer.Cursor = Cursors.Hand;
        btnPayer.FlatAppearance.BorderSize = 0;
        btnPayer.FlatStyle = FlatStyle.Flat;
        btnPayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPayer.ForeColor = Color.White;
        btnPayer.Location = new Point(595, 58);
        btnPayer.Size = new Size(140, 34);
        btnPayer.Text = "Encaisser";
        btnPayer.UseVisualStyleBackColor = false;
        btnPayer.Click += btnPayer_Click;
        btnPayer.TabIndex = 25;

        // btnFermer
        btnFermer.Name = "btnFermer";
        btnFermer.BackColor = Color.FromArgb(71, 85, 105);
        btnFermer.Cursor = Cursors.Hand;
        btnFermer.FlatAppearance.BorderSize = 0;
        btnFermer.FlatStyle = FlatStyle.Flat;
        btnFermer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFermer.ForeColor = Color.White;
        btnFermer.Location = new Point(865, 615);
        btnFermer.Size = new Size(110, 36);
        btnFermer.Text = "Fermer";
        btnFermer.UseVisualStyleBackColor = false;
        btnFermer.DialogResult = DialogResult.Cancel;
        btnFermer.TabIndex = 26;

        // colChoix
        colChoix.HeaderText = "Facturer";
        colChoix.Name = "colChoix";
        colChoix.ReadOnly = false;
        colChoix.FillWeight = 30F;

        // colId
        colId.HeaderText = "N°";
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.FillWeight = 30F;

        // colLibelle
        colLibelle.HeaderText = "Analyse";
        colLibelle.Name = "colLibelle";
        colLibelle.ReadOnly = true;
        colLibelle.FillWeight = 100F;

        // colTarif
        colTarif.HeaderText = "Tarif";
        colTarif.Name = "colTarif";
        colTarif.ReadOnly = true;
        colTarif.FillWeight = 50F;

        // colStatut
        colStatut.HeaderText = "Statut";
        colStatut.Name = "colStatut";
        colStatut.ReadOnly = true;
        colStatut.FillWeight = 50F;

        // colValide
        colValide.HeaderText = "Validée";
        colValide.Name = "colValide";
        colValide.ReadOnly = true;
        colValide.FillWeight = 40F;

        // FormFacturation
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnPayer;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = btnFermer;
        ClientSize = new Size(1000, 670);
        Controls.Add(pnlHeader);
        pnlHeader.Controls.Add(lblTitre);
        Controls.Add(lblPatient);
        Controls.Add(cmbPatient);
        Controls.Add(lblAssuranceInfo);
        Controls.Add(lblAnalysesTitre);
        Controls.Add(dgvAnalyses);
        Controls.Add(pnlResume);
        pnlResume.Controls.Add(lblTotalTexte);
        pnlResume.Controls.Add(lblTotalVal);
        pnlResume.Controls.Add(lblPartAssTexte);
        pnlResume.Controls.Add(lblPartAssVal);
        pnlResume.Controls.Add(lblPartPatTexte);
        pnlResume.Controls.Add(lblPartPatVal);
        pnlResume.Controls.Add(btnCreerFacture);
        Controls.Add(lblFactures);
        Controls.Add(dgvFactures);
        Controls.Add(pnlPaiement);
        pnlPaiement.Controls.Add(lblFactureSel);
        pnlPaiement.Controls.Add(lblReste);
        pnlPaiement.Controls.Add(lblMontant);
        pnlPaiement.Controls.Add(txtMontant);
        pnlPaiement.Controls.Add(lblMode);
        pnlPaiement.Controls.Add(cmbMode);
        pnlPaiement.Controls.Add(btnToutPayer);
        pnlPaiement.Controls.Add(btnPayer);
        Controls.Add(btnFermer);
        MinimumSize = new Size(1000, 670);
        Name = "FormFacturation";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Facturation et Paiements";
        Load += FormFacturation_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAnalyses).EndInit();
        pnlResume.ResumeLayout(false);
        pnlResume.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFactures).EndInit();
        pnlPaiement.ResumeLayout(false);
        pnlPaiement.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
