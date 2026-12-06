using Microsoft.EntityFrameworkCore;

namespace GestionLaboratoire;

public partial class FormMedecins : Form
{
    // Identifiant du médecin sélectionné dans le tableau (null = aucun)
    private int? idMedecinSelectionne = null;

    public FormMedecins()
    {
        InitializeComponent();
    }

    private void FormMedecins_Load(object? sender, EventArgs e)
    {
        ChargerMedecins();
    }

    // Charge la liste des médecins en tenant compte de la barre de recherche
    private void ChargerMedecins()
    {
        try
        {
            using var db = new LaboContext();
            string recherche = txtRecherche.Text.Trim().ToLower();

            var requete = db.Medecins.AsQueryable();
            if (recherche != "")
            {
                requete = requete.Where(m => m.nom.ToLower().Contains(recherche)
                                          || m.specialite.ToLower().Contains(recherche));
            }

            var liste = requete
                .OrderBy(m => m.nom)
                .Select(m => new
                {
                    m.idMedecin,
                    m.nom,
                    m.specialite
                })
                .ToList();

            dgvMedecins.DataSource = liste;
            lblCompteur.Text = liste.Count + " médecin(s)";

            if (dgvMedecins.Columns["idMedecin"] != null) dgvMedecins.Columns["idMedecin"].Visible = false;
            if (dgvMedecins.Columns["nom"] != null) dgvMedecins.Columns["nom"].HeaderText = "Nom du Médecin";
            if (dgvMedecins.Columns["specialite"] != null) dgvMedecins.Columns["specialite"].HeaderText = "Spécialité";
            dgvMedecins.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des médecins : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Affiche les résultats et le statut des échantillons pour le médecin sélectionné
    // (correspond aux méthodes consulterResultats() et suivreStatutEchantillon() du diagramme)
    private void ChargerSuiviMedecin(int idMedecin, string nomMedecin)
    {
        try
        {
            using var db = new LaboContext();

            var prescriptions = db.Analyses
                .Include(a => a.patient)
                .Include(a => a.echantillon)
                .Include(a => a.medecin)
                .Where(a => a.medecin != null && a.medecin.idMedecin == idMedecin)
                .OrderByDescending(a => a.dateDemande)
                .Select(a => new
                {
                    Patient = a.patient != null ? a.patient.nom + " " + a.patient.prenom : "Inconnu",
                    Analyse = a.libelle,
                    StatutAnalyse = a.statut,
                    Resultat = string.IsNullOrWhiteSpace(a.valeur) ? "En attente" : a.valeur,
                    Validation = a.valide ? "Validé" : "Non validé",
                    CodeEchantillon = a.echantillon != null ? a.echantillon.codeBarres : "-",
                    StatutEchantillon = a.echantillon != null ? a.echantillon.statut : "-"
                })
                .ToList();

            dgvSuivi.DataSource = prescriptions;
            lblSuiviTitre.Text = $"Prescriptions de {nomMedecin} ({prescriptions.Count}) — Résultats & Suivi Échantillons :";

            if (dgvSuivi.Columns["StatutAnalyse"] != null) dgvSuivi.Columns["StatutAnalyse"].HeaderText = "Statut Analyse";
            if (dgvSuivi.Columns["Resultat"] != null) dgvSuivi.Columns["Resultat"].HeaderText = "Résultat";
            if (dgvSuivi.Columns["CodeEchantillon"] != null) dgvSuivi.Columns["CodeEchantillon"].HeaderText = "Échantillon";
            if (dgvSuivi.Columns["StatutEchantillon"] != null) dgvSuivi.Columns["StatutEchantillon"].HeaderText = "Statut Échantillon";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement du suivi : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void txtRecherche_TextChanged(object? sender, EventArgs e)
    {
        ChargerMedecins();
    }

    private bool SaisieValide()
    {
        if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtSpecialite.Text))
        {
            MessageBox.Show("Veuillez saisir le nom et la spécialité du médecin.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        return true;
    }

    // CREATE
    private void btnAjouter_Click(object? sender, EventArgs e)
    {
        if (txtRecherche.Focused) return;
        if (!SaisieValide()) return;

        try
        {
            using var db = new LaboContext();
            string nom = txtNom.Text.Trim();
            string specialite = txtSpecialite.Text.Trim();

            bool existe = db.Medecins.Any(m => m.nom.ToLower() == nom.ToLower()
                                            && m.specialite.ToLower() == specialite.ToLower());
            if (existe)
            {
                MessageBox.Show("Ce médecin existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var medecin = new Medecin
            {
                nom = nom,
                specialite = specialite
            };

            db.Medecins.Add(medecin);
            db.SaveChanges();

            MessageBox.Show("Médecin ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerMedecins();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'ajout : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // UPDATE
    private void btnModifier_Click(object? sender, EventArgs e)
    {
        if (idMedecinSelectionne == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner un médecin dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!SaisieValide()) return;

        try
        {
            using var db = new LaboContext();
            var medecin = db.Medecins.Find(idMedecinSelectionne.Value);
            if (medecin == null)
            {
                MessageBox.Show("Ce médecin n'existe plus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ViderChamps();
                ChargerMedecins();
                return;
            }

            medecin.nom = txtNom.Text.Trim();
            medecin.specialite = txtSpecialite.Text.Trim();

            db.SaveChanges();

            MessageBox.Show("Médecin modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerMedecins();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la modification : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // DELETE
    private void btnSupprimer_Click(object? sender, EventArgs e)
    {
        if (idMedecinSelectionne == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner un médecin dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show("Voulez-vous vraiment supprimer ce médecin ?",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var db = new LaboContext();
            int id = idMedecinSelectionne.Value;

            // Vérifier si ce médecin a déjà prescrit des analyses (clé étrangère)
            bool aDesAnalyses = db.Analyses.Any(a => a.medecin != null && a.medecin.idMedecin == id);
            if (aDesAnalyses)
            {
                MessageBox.Show("Impossible de supprimer ce médecin : il est lié à des analyses prescrites.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var medecin = db.Medecins.Find(id);
            if (medecin != null)
            {
                db.Medecins.Remove(medecin);
                db.SaveChanges();
            }

            MessageBox.Show("Médecin supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerMedecins();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible de supprimer ce médecin : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Ouvre le formulaire des analyses pour prescrire une analyse (prescrireAnalyse())
    private void btnPrescrire_Click(object? sender, EventArgs e)
    {
        using var f = new FormAnalyses();
        f.ShowDialog();

        // Rafraîchit le suivi si un médecin était sélectionné
        if (idMedecinSelectionne != null)
        {
            ChargerSuiviMedecin(idMedecinSelectionne.Value, txtNom.Text);
        }
    }

    private void btnVider_Click(object? sender, EventArgs e)
    {
        ViderChamps();
    }

    private void ViderChamps()
    {
        idMedecinSelectionne = null;
        txtNom.Clear();
        txtSpecialite.Clear();
        dgvMedecins.ClearSelection();
        dgvSuivi.DataSource = null;
        lblSuiviTitre.Text = "Résultats et statut des échantillons des analyses prescrites (cliquez sur un médecin) :";
        txtNom.Focus();
    }

    private void dgvMedecins_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow ligne = dgvMedecins.Rows[e.RowIndex];
        idMedecinSelectionne = Convert.ToInt32(ligne.Cells["idMedecin"].Value);
        txtNom.Text = ligne.Cells["nom"].Value?.ToString() ?? "";
        txtSpecialite.Text = ligne.Cells["specialite"].Value?.ToString() ?? "";

        ChargerSuiviMedecin(idMedecinSelectionne.Value, txtNom.Text);
    }
}