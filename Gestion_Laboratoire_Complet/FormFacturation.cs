using Microsoft.EntityFrameworkCore;

namespace GestionLaboratoire;

public partial class FormFacturation : Form
{
    // Numéro de la facture sélectionnée dans le tableau (null = aucune)
    private int? numFactureSelectionnee = null;

    // Évite les calculs inutiles quand on remplit le tableau par code
    private bool chargementEnCours = false;

    public FormFacturation()
    {
        InitializeComponent();
    }

    private void FormFacturation_Load(object? sender, EventArgs e)
    {
        chargementEnCours = true;
        cmbMode.Items.Clear();
        cmbMode.Items.AddRange(new object[] { "Espèces", "Chèque", "Carte bancaire", "Virement" });
        cmbMode.SelectedIndex = 0;
        chargementEnCours = false;

        ChargerPatients();
        AfficherMontants(0m, 0m, 0m);
        AfficherPaiement();
    }

    // ---------------------------------------------------------------
    // PATIENT
    // ---------------------------------------------------------------
    private void ChargerPatients()
    {
        try
        {
            chargementEnCours = true;
            using var db = new LaboContext();
            var liste = new List<ElementListe>();
            foreach (var p in db.Patients.OrderBy(p => p.nom).ThenBy(p => p.prenom).ToList())
            {
                liste.Add(new ElementListe { Id = p.idPatient, Texte = p.prenom + " " + p.nom });
            }

            cmbPatient.DataSource = liste;
            cmbPatient.DisplayMember = "Texte";
            cmbPatient.ValueMember = "Id";
            cmbPatient.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des patients : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            chargementEnCours = false;
        }
    }

    // Retourne l'id du patient choisi (0 si aucun)
    private int LireIdPatient()
    {
        if (cmbPatient.SelectedIndex < 0 || cmbPatient.SelectedValue == null) return 0;
        return Convert.ToInt32(cmbPatient.SelectedValue);
    }

    // Quand on change de patient : on recharge ses analyses et ses factures
    private void cmbPatient_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (chargementEnCours) return;

        numFactureSelectionnee = null;
        ChargerAssuranceInfo();
        ChargerAnalysesNonFacturees();
        ChargerFactures();
        AfficherMontants(0m, 0m, 0m);
        AfficherPaiement();
    }

    private void ChargerAssuranceInfo()
    {
        int idPatient = LireIdPatient();
        if (idPatient == 0)
        {
            lblAssuranceInfo.Text = "Assurance : -";
            return;
        }

        try
        {
            using var db = new LaboContext();
            var patient = db.Patients.Include(p => p.assurance).FirstOrDefault(p => p.idPatient == idPatient);
            if (patient != null && patient.assurance != null)
            {
                decimal pourcent = Outils.TauxVersPourcent(patient.assurance.tauxPriseEnCharge);
                lblAssuranceInfo.Text = "Assurance : " + patient.assurance.nomAssurance + " (" + pourcent.ToString("0.##") + " %)";
            }
            else
            {
                lblAssuranceInfo.Text = "Assurance : aucune (le patient paie 100 %)";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement de l'assurance : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------------------------------------------------------------
    // ANALYSES NON FACTURÉES (avec cases à cocher)
    // ---------------------------------------------------------------
    private void ChargerAnalysesNonFacturees()
    {
        chargementEnCours = true;
        try
        {
            dgvAnalyses.Rows.Clear();
            int idPatient = LireIdPatient();
            if (idPatient == 0) return;

            using var db = new LaboContext();
            var liste = db.Analyses
                .Where(a => a.patient != null && a.patient.idPatient == idPatient && a.facture == null)
                .OrderBy(a => a.idAnalyse)
                .ToList();

            foreach (var a in liste)
            {
                dgvAnalyses.Rows.Add(false, a.idAnalyse, a.libelle, Outils.FormatDT(a.tarif), a.statut, a.valide ? "Oui" : "Non");
            }
            dgvAnalyses.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des analyses : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            chargementEnCours = false;
        }
    }

    // Quand on coche une case, on valide tout de suite la modification de la cellule
    private void dgvAnalyses_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvAnalyses.IsCurrentCellDirty)
            dgvAnalyses.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    // ... puis on recalcule l'aperçu des montants
    private void dgvAnalyses_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (chargementEnCours || e.RowIndex < 0) return;
        CalculerApercu();
    }

    // Liste des numéros d'analyses cochées
    private List<int> LireIdsCoches()
    {
        var ids = new List<int>();
        foreach (DataGridViewRow ligne in dgvAnalyses.Rows)
        {
            bool coche = ligne.Cells["colChoix"].Value is bool b && b;
            if (coche)
            {
                ids.Add(Convert.ToInt32(ligne.Cells["colId"].Value));
            }
        }
        return ids;
    }

    // Calcule les montants avec la méthode calculerMontants() d'une facture temporaire (non enregistrée)
    private void CalculerApercu()
    {
        List<int> ids = LireIdsCoches();
        int idPatient = LireIdPatient();
        if (ids.Count == 0 || idPatient == 0)
        {
            AfficherMontants(0m, 0m, 0m);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var patient = db.Patients.AsNoTracking().Include(p => p.assurance).FirstOrDefault(p => p.idPatient == idPatient);
            var analyses = db.Analyses.AsNoTracking().Where(a => ids.Contains(a.idAnalyse)).ToList();

            var facture = new Facture { assurance = patient?.assurance };
            foreach (var a in analyses)
            {
                facture.analyses.Add(a);
            }
            facture.calculerMontants();

            AfficherMontants(facture.montantTotal, facture.partAssurance, facture.partPatient);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du calcul des montants : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AfficherMontants(decimal total, decimal partAssurance, decimal partPatient)
    {
        lblTotalVal.Text = Outils.FormatDT(total);
        lblPartAssVal.Text = Outils.FormatDT(partAssurance);
        lblPartPatVal.Text = Outils.FormatDT(partPatient);
    }

    // ---------------------------------------------------------------
    // CRÉATION DE LA FACTURE
    // ---------------------------------------------------------------
    private void btnCreerFacture_Click(object? sender, EventArgs e)
    {
        int idPatient = LireIdPatient();
        if (idPatient == 0)
        {
            MessageBox.Show("Veuillez d'abord sélectionner un patient.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        List<int> ids = LireIdsCoches();
        if (ids.Count == 0)
        {
            MessageBox.Show("Veuillez cocher au moins une analyse à facturer.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var patient = db.Patients.Include(p => p.assurance).FirstOrDefault(p => p.idPatient == idPatient);
            if (patient == null)
            {
                MessageBox.Show("Ce patient n'existe plus.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var analyses = db.Analyses.Where(a => ids.Contains(a.idAnalyse) && a.facture == null).ToList();
            if (analyses.Count != ids.Count)
            {
                MessageBox.Show("Certaines analyses sont déjà facturées. La liste va être rafraîchie.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ChargerAnalysesNonFacturees();
                AfficherMontants(0m, 0m, 0m);
                return;
            }

            var facture = new Facture
            {
                dateFacture = DateTime.Now,
                assurance = patient.assurance,
                statut = "Impayée"
            };
            foreach (var a in analyses)
            {
                facture.analyses.Add(a);
            }

            // On utilise la méthode métier de la classe Facture
            facture.calculerMontants();

            db.Factures.Add(facture);
            db.SaveChanges();

            MessageBox.Show("Facture n° " + facture.numFacture + " créée.\nTotal : " + Outils.FormatDT(facture.montantTotal) +
                            "\nPart patient : " + Outils.FormatDT(facture.partPatient),
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ChargerAnalysesNonFacturees();
            ChargerFactures();
            AfficherMontants(0m, 0m, 0m);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la création de la facture : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------------------------------------------------------------
    // FACTURES DU PATIENT
    // ---------------------------------------------------------------
    private void ChargerFactures()
    {
        try
        {
            int idPatient = LireIdPatient();
            if (idPatient == 0)
            {
                dgvFactures.DataSource = null;
                return;
            }

            using var db = new LaboContext();
            var factures = db.Factures
                .Include(f => f.paiements)
                .Include(f => f.analyses)
                .Where(f => f.analyses.Any(a => a.patient != null && a.patient.idPatient == idPatient))
                .OrderByDescending(f => f.numFacture)
                .ToList();

            // Calcul du reste à payer avec la méthode métier resteAPayer()
            var affichage = factures.Select(f => new
            {
                f.numFacture,
                Date = f.dateFacture.ToString("dd/MM/yyyy"),
                Total = Outils.FormatDT(f.montantTotal),
                PartAssurance = Outils.FormatDT(f.partAssurance),
                PartPatient = Outils.FormatDT(f.partPatient),
                Reste = Outils.FormatDT(f.resteAPayer()),
                Statut = f.statut
            }).ToList();

            dgvFactures.DataSource = affichage;
            if (dgvFactures.Columns["numFacture"] != null) dgvFactures.Columns["numFacture"].HeaderText = "N° Facture";
            if (dgvFactures.Columns["PartAssurance"] != null) dgvFactures.Columns["PartAssurance"].HeaderText = "Part assurance";
            if (dgvFactures.Columns["PartPatient"] != null) dgvFactures.Columns["PartPatient"].HeaderText = "Part patient";
            if (dgvFactures.Columns["Reste"] != null) dgvFactures.Columns["Reste"].HeaderText = "Reste à payer";
            dgvFactures.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des factures : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvFactures_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        numFactureSelectionnee = Convert.ToInt32(dgvFactures.Rows[e.RowIndex].Cells["numFacture"].Value);
        txtMontant.Clear();
        AfficherPaiement();
    }

    // Affiche la facture sélectionnée et son reste à payer
    private void AfficherPaiement()
    {
        if (numFactureSelectionnee == null)
        {
            lblFactureSel.Text = "Facture sélectionnée : aucune";
            lblReste.Text = "Reste à payer : " + Outils.FormatDT(0m);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var facture = db.Factures.Include(f => f.paiements).FirstOrDefault(f => f.numFacture == numFactureSelectionnee.Value);
            if (facture == null)
            {
                numFactureSelectionnee = null;
                lblFactureSel.Text = "Facture sélectionnée : aucune";
                lblReste.Text = "Reste à payer : " + Outils.FormatDT(0m);
                return;
            }

            lblFactureSel.Text = "Facture sélectionnée : n° " + facture.numFacture;
            lblReste.Text = "Reste à payer : " + Outils.FormatDT(facture.resteAPayer());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement de la facture : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Remplit le montant avec tout le reste à payer
    private void btnToutPayer_Click(object? sender, EventArgs e)
    {
        if (numFactureSelectionnee == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner une facture dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var facture = db.Factures.Include(f => f.paiements).FirstOrDefault(f => f.numFacture == numFactureSelectionnee.Value);
            if (facture == null) return;

            decimal reste = facture.resteAPayer();
            txtMontant.Text = reste.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------------------------------------------------------------
    // ENCAISSEMENT D'UN PAIEMENT (partiel ou total)
    // ---------------------------------------------------------------
    private void btnPayer_Click(object? sender, EventArgs e)
    {
        if (numFactureSelectionnee == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner une facture dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!Outils.EssayerLireDecimal(txtMontant.Text, out decimal montant) || montant <= 0)
        {
            MessageBox.Show("Veuillez saisir un montant valide, supérieur à 0 (ex : 20.5).",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbMode.SelectedItem == null)
        {
            MessageBox.Show("Veuillez choisir le mode de paiement.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var facture = db.Factures.Include(f => f.paiements).FirstOrDefault(f => f.numFacture == numFactureSelectionnee.Value);
            if (facture == null)
            {
                MessageBox.Show("Cette facture n'existe plus.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                numFactureSelectionnee = null;
                ChargerFactures();
                AfficherPaiement();
                return;
            }

            decimal reste = facture.resteAPayer();
            if (reste <= 0)
            {
                MessageBox.Show("Cette facture est déjà entièrement payée.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (montant > reste)
            {
                MessageBox.Show("Le paiement (" + Outils.FormatDT(montant) + ") dépasse le reste à payer (" +
                                Outils.FormatDT(reste) + ").",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var paiement = new Paiement
            {
                datePaiement = DateTime.Now,
                montant = montant,
                modePaiement = cmbMode.SelectedItem.ToString() ?? "Espèces"
            };

            // On utilise la méthode métier de la classe Facture
            facture.ajouterPaiement(paiement);

            // Mise à jour du statut de la facture
            if (facture.resteAPayer() <= 0)
                facture.statut = "Payée";
            else
                facture.statut = "Partiellement payée";

            db.SaveChanges();

            MessageBox.Show("Paiement de " + Outils.FormatDT(montant) + " enregistré.\nReste à payer : " +
                            Outils.FormatDT(facture.resteAPayer()),
                "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtMontant.Clear();
            ChargerFactures();
            AfficherPaiement();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'encaissement : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
