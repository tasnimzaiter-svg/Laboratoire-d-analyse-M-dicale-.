using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace GestionLaboratoire;

public partial class FormPatients : Form
{
    // Identifiant du patient sélectionné dans le tableau (null = aucun)
    private int? idPatientSelectionne = null;

    public FormPatients()
    {
        InitializeComponent();
    }

    private void FormPatients_Load(object? sender, EventArgs e)
    {
        ChargerPatients();
    }

    // Charge les patients dans le tableau (en tenant compte de la recherche)
    private void ChargerPatients()
    {
        try
        {
            using var db = new LaboContext();
            string recherche = txtRecherche.Text.Trim().ToLower();

            var requete = db.Patients.AsQueryable();
            if (recherche != "")
            {
                requete = requete.Where(p => p.nom.ToLower().Contains(recherche)
                                          || p.prenom.ToLower().Contains(recherche)
                                          || p.telephone.Contains(recherche)
                                          || (p.assurance != null && p.assurance.nomAssurance.ToLower().Contains(recherche)));
            }

            var liste = requete
                .OrderBy(p => p.nom)
                .ThenBy(p => p.prenom)
                .Select(p => new
                {
                    p.idPatient,
                    p.nom,
                    p.prenom,
                    p.telephone,
                    p.idAssurance,
                    Assurance = p.assurance != null ? p.assurance.nomAssurance : "Aucune"
                })
                .ToList();

            dgvPatients.DataSource = liste;
            lblCompteur.Text = liste.Count + " patient(s)";

            // Colonnes techniques masquées + titres propres
            if (dgvPatients.Columns["idPatient"] != null) dgvPatients.Columns["idPatient"].Visible = false;
            if (dgvPatients.Columns["idAssurance"] != null) dgvPatients.Columns["idAssurance"].Visible = false;
            if (dgvPatients.Columns["nom"] != null) dgvPatients.Columns["nom"].HeaderText = "Nom";
            if (dgvPatients.Columns["prenom"] != null) dgvPatients.Columns["prenom"].HeaderText = "Prénom";
            if (dgvPatients.Columns["telephone"] != null) dgvPatients.Columns["telephone"].HeaderText = "Téléphone";
            dgvPatients.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des patients : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Recherche instantanée : on recharge le tableau à chaque lettre tapée
    private void txtRecherche_TextChanged(object? sender, EventArgs e)
    {
        ChargerPatients();
    }

    // Vérifie les champs avant l'ajout ou la modification
    private bool SaisieValide()
    {
        if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text))
        {
            MessageBox.Show("Veuillez saisir au minimum le nom et le prénom du patient.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // Le téléphone est facultatif, mais s'il est saisi il doit être correct
        string tel = txtTelephone.Text.Trim();
        if (tel != "" && !Regex.IsMatch(tel, @"^[0-9 +]{8,15}$"))
        {
            MessageBox.Show("Le téléphone doit contenir entre 8 et 15 chiffres (ex : 98123456).",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    // Retourne l'id de l'assurance saisie à la main (la crée si elle n'existe pas encore, ou null si vide)
    private int? LireOuCreerIdAssurance(LaboContext db)
    {
        string nomAssurance = txtAssurance.Text.Trim();
        if (nomAssurance == "" || nomAssurance.Equals("Aucune", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var existante = db.Assurances
            .FirstOrDefault(a => a.nomAssurance.ToLower() == nomAssurance.ToLower());

        if (existante != null)
        {
            return existante.idAssurance;
        }

        var nouvelle = new Assurance
        {
            nomAssurance = nomAssurance,
            tauxPriseEnCharge = 0m
        };

        db.Assurances.Add(nouvelle);
        db.SaveChanges();
        return nouvelle.idAssurance;
    }

    // CREATE
    private void btnAjouter_Click(object? sender, EventArgs e)
    {
        // Si l'utilisateur appuie sur Entrée dans la zone de recherche, on n'ajoute rien
        if (txtRecherche.Focused) return;
        if (!SaisieValide()) return;

        try
        {
            using var db = new LaboContext();
            string nom = txtNom.Text.Trim();
            string prenom = txtPrenom.Text.Trim();
            string tel = txtTelephone.Text.Trim();

            // Éviter les doublons exacts
            bool existe = db.Patients.Any(p => p.nom.ToLower() == nom.ToLower()
                                            && p.prenom.ToLower() == prenom.ToLower()
                                            && p.telephone == tel);
            if (existe)
            {
                MessageBox.Show("Ce patient existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var patient = new Patient
            {
                nom = nom,
                prenom = prenom,
                telephone = tel,
                idAssurance = LireOuCreerIdAssurance(db)
            };

            db.Patients.Add(patient);
            db.SaveChanges();

            MessageBox.Show("Patient ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerPatients();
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
        if (idPatientSelectionne == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner un patient dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!SaisieValide()) return;

        try
        {
            using var db = new LaboContext();
            var patient = db.Patients.Find(idPatientSelectionne.Value);
            if (patient == null)
            {
                MessageBox.Show("Ce patient n'existe plus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ViderChamps();
                ChargerPatients();
                return;
            }

            patient.nom = txtNom.Text.Trim();
            patient.prenom = txtPrenom.Text.Trim();
            patient.telephone = txtTelephone.Text.Trim();
            patient.idAssurance = LireOuCreerIdAssurance(db);

            db.SaveChanges();

            MessageBox.Show("Patient modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerPatients();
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
        if (idPatientSelectionne == null)
        {
            MessageBox.Show("Veuillez d'abord sélectionner un patient dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show("Voulez-vous vraiment supprimer ce patient ?",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var db = new LaboContext();
            int id = idPatientSelectionne.Value;

            // Un patient qui a des analyses ne peut pas être supprimé (clé étrangère)
            bool aDesAnalyses = db.Analyses.Any(a => a.patient != null && a.patient.idPatient == id);
            if (aDesAnalyses)
            {
                MessageBox.Show("Impossible de supprimer ce patient : il possède des analyses.\n" +
                                "Supprimez d'abord ses analyses.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var patient = db.Patients.Find(id);
            if (patient != null)
            {
                db.Patients.Remove(patient);
                db.SaveChanges();
            }

            MessageBox.Show("Patient supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerPatients();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible de supprimer ce patient : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnVider_Click(object? sender, EventArgs e)
    {
        ViderChamps();
    }

    // Remet le formulaire à zéro
    private void ViderChamps()
    {
        idPatientSelectionne = null;
        txtNom.Clear();
        txtPrenom.Clear();
        txtTelephone.Clear();
        txtAssurance.Clear();
        dgvPatients.ClearSelection();
        txtNom.Focus();
    }

    // Clic sur une ligne : on remplit les champs pour pouvoir modifier
    private void dgvPatients_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow ligne = dgvPatients.Rows[e.RowIndex];
        idPatientSelectionne = Convert.ToInt32(ligne.Cells["idPatient"].Value);
        txtNom.Text = ligne.Cells["nom"].Value?.ToString() ?? "";
        txtPrenom.Text = ligne.Cells["prenom"].Value?.ToString() ?? "";
        txtTelephone.Text = ligne.Cells["telephone"].Value?.ToString() ?? "";

        string assuranceTexte = ligne.Cells["Assurance"].Value?.ToString() ?? "";
        txtAssurance.Text = assuranceTexte == "Aucune" ? "" : assuranceTexte;
    }
}