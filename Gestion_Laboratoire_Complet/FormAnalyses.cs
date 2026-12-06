using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace GestionLaboratoire;

public partial class FormAnalyses : Form
{
    // Identifiant de l'analyse sélectionnée (null = aucune)
    private int? idAnalyseSelectionnee = null;

    // Évite de recharger le tableau pendant l'initialisation des listes
    private bool chargementEnCours = false;

    public FormAnalyses()
    {
        InitializeComponent();
    }

    private void FormAnalyses_Load(object? sender, EventArgs e)
    {
        chargementEnCours = true;
        InitialiserListes();
        ChargerPatients();
        ChargerMedecins();
        ChargerEchantillons(null);
        chargementEnCours = false;

        // Droits d'accès : demandes (admin, secrétaire) / résultats (admin, technicien)
        bool peutDemander = SessionUtilisateur.PeutGererDemandes;
        btnAjouter.Enabled = peutDemander;
        btnModifier.Enabled = peutDemander;
        btnSupprimer.Enabled = peutDemander;
        btnCreerEch.Enabled = peutDemander;
        grpResultat.Enabled = SessionUtilisateur.PeutSaisirResultats;

        ChargerAnalyses();
    }

    // Remplit les listes fixes (statuts, modes, types d'échantillon, filtre)
    private void InitialiserListes()
    {
        cmbStatut.Items.Clear();
        cmbStatut.Items.AddRange(new object[] { "En attente", "En cours" });
        cmbStatut.SelectedIndex = 0;

        cmbMode.Items.Clear();
        cmbMode.Items.AddRange(new object[] { "Manuel", "Automate" });
        cmbMode.SelectedIndex = 0;

        cmbTypeEch.Items.Clear();
        cmbTypeEch.Items.AddRange(new object[] { "Sang", "Urine", "Selles", "Salive", "Autre" });
        cmbTypeEch.SelectedIndex = 0;

        cmbFiltreStatut.Items.Clear();
        cmbFiltreStatut.Items.AddRange(new object[] { "Tous", "En attente", "En cours", "Analysé", "Validé" });
        cmbFiltreStatut.SelectedIndex = 0;
    }

    private void ChargerPatients()
    {
        try
        {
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
    }

    private void ChargerMedecins()
    {
        try
        {
            using var db = new LaboContext();
            var liste = new List<ElementListe>();
            liste.Add(new ElementListe { Id = 0, Texte = "Aucun" });
            foreach (var m in db.Medecins.OrderBy(m => m.nom).ToList())
            {
                liste.Add(new ElementListe { Id = m.idMedecin, Texte = m.nom + " (" + m.specialite + ")" });
            }

            cmbMedecin.DataSource = liste;
            cmbMedecin.DisplayMember = "Texte";
            cmbMedecin.ValueMember = "Id";
            cmbMedecin.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des médecins : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Remplit la liste des échantillons (code-barres + type). codeASelectionner = échantillon à présélectionner
    private void ChargerEchantillons(string? codeASelectionner)
    {
        try
        {
            using var db = new LaboContext();
            var liste = new List<ElementListe>();
            liste.Add(new ElementListe { Id = 0, Code = "", Texte = "Aucun" });
            foreach (var ech in db.Echantillons.OrderBy(x => x.codeBarres).ToList())
            {
                string texte = ech.codeBarres + " - " + ech.typeEchantillon;
                if (EstRejete(ech)) texte += " (REJETÉ)";
                liste.Add(new ElementListe { Id = 0, Code = ech.codeBarres, Texte = texte });
            }

            cmbEchantillon.DataSource = liste;
            cmbEchantillon.DisplayMember = "Texte";
            cmbEchantillon.ValueMember = "Code";
            cmbEchantillon.SelectedIndex = 0;

            if (!string.IsNullOrEmpty(codeASelectionner))
                cmbEchantillon.SelectedValue = codeASelectionner;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des échantillons : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Un échantillon est rejeté s'il possède un motif de rejet
    private static bool EstRejete(Echantillon? ech)
    {
        return ech != null && !string.IsNullOrWhiteSpace(ech.motifRejet);
    }

    // Charge le tableau des analyses (avec recherche + filtre par statut)
    private void ChargerAnalyses()
    {
        if (chargementEnCours) return;

        try
        {
            using var db = new LaboContext();
            string recherche = txtRecherche.Text.Trim().ToLower();
            string filtre = cmbFiltreStatut.SelectedItem?.ToString() ?? "Tous";

            var requete = db.Analyses.AsQueryable();

            if (filtre != "Tous")
            {
                requete = requete.Where(a => a.statut == filtre);
            }

            if (recherche != "")
            {
                requete = requete.Where(a => a.libelle.ToLower().Contains(recherche)
                    || (a.patient != null && (a.patient.nom.ToLower().Contains(recherche)
                                           || a.patient.prenom.ToLower().Contains(recherche))));
            }

            var liste = requete
                .OrderByDescending(a => a.idAnalyse)
                .Select(a => new
                {
                    a.idAnalyse,
                    a.libelle,
                    a.tarif,
                    a.statut,
                    a.dateDemande,
                    Patient = a.patient != null ? a.patient.prenom + " " + a.patient.nom : "Non assigné",
                    Medecin = a.medecin != null ? a.medecin.nom : "-",
                    Echantillon = a.echantillon != null ? a.echantillon.codeBarres + " (" + a.echantillon.typeEchantillon + ")" : "Aucun",
                    Resultat = a.valeur,
                    Validee = a.valide,
                    idPatient = a.patient != null ? a.patient.idPatient : (int?)null,
                    idMedecin = a.medecin != null ? a.medecin.idMedecin : (int?)null,
                    codeBarres = a.echantillon != null ? a.echantillon.codeBarres : null
                })
                .ToList();

            dgvAnalyses.DataSource = liste;
            lblCompteur.Text = liste.Count + " analyse(s)";

            // Colonnes techniques masquées
            string[] masquees = { "idPatient", "idMedecin", "codeBarres" };
            foreach (string nom in masquees)
            {
                if (dgvAnalyses.Columns[nom] != null) dgvAnalyses.Columns[nom].Visible = false;
            }

            // Titres propres et affichage des montants / dates
            if (dgvAnalyses.Columns["idAnalyse"] != null) dgvAnalyses.Columns["idAnalyse"].HeaderText = "N°";
            if (dgvAnalyses.Columns["libelle"] != null) dgvAnalyses.Columns["libelle"].HeaderText = "Analyse";
            if (dgvAnalyses.Columns["tarif"] != null)
            {
                dgvAnalyses.Columns["tarif"].HeaderText = "Tarif";
                dgvAnalyses.Columns["tarif"].DefaultCellStyle.Format = "0.00 \"DT\"";
            }
            if (dgvAnalyses.Columns["statut"] != null) dgvAnalyses.Columns["statut"].HeaderText = "Statut";
            if (dgvAnalyses.Columns["dateDemande"] != null)
            {
                dgvAnalyses.Columns["dateDemande"].HeaderText = "Date";
                dgvAnalyses.Columns["dateDemande"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvAnalyses.Columns["Resultat"] != null) dgvAnalyses.Columns["Resultat"].HeaderText = "Résultat";
            if (dgvAnalyses.Columns["Validee"] != null) dgvAnalyses.Columns["Validee"].HeaderText = "Validée";
            dgvAnalyses.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des analyses : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void txtRecherche_TextChanged(object? sender, EventArgs e)
    {
        ChargerAnalyses();
    }

    private void cmbFiltreStatut_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ChargerAnalyses();
    }

    // Lit le tarif saisi (accepte 45.5 ou 45,5)
    private bool EssayerLireTarif(out decimal tarif)
    {
        if (!Outils.EssayerLireDecimal(txtTarif.Text, out tarif) || tarif < 0)
        {
            MessageBox.Show("Veuillez saisir un tarif valide, positif ou nul (ex : 45.5).",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tarif = 0m;
            return false;
        }
        return true;
    }

    // Création rapide d'un échantillon (code-barres + type)
    private void btnCreerEch_Click(object? sender, EventArgs e)
    {
        string code = txtCodeBarres.Text.Trim();
        if (code == "")
        {
            MessageBox.Show("Veuillez saisir le code-barres de l'échantillon.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cmbTypeEch.SelectedItem == null)
        {
            MessageBox.Show("Veuillez choisir le type d'échantillon.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();
            if (db.Echantillons.Any(x => x.codeBarres == code))
            {
                MessageBox.Show("Ce code-barres existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nouveau = new Echantillon
            {
                codeBarres = code,
                typeEchantillon = cmbTypeEch.SelectedItem.ToString() ?? "Autre",
                dateReception = DateTime.Now,
                statut = "Reçu"
            };
            db.Echantillons.Add(nouveau);
            db.SaveChanges();

            txtCodeBarres.Clear();
            ChargerEchantillons(code); // on sélectionne directement le nouvel échantillon
            MessageBox.Show("Échantillon créé et sélectionné.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la création de l'échantillon : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // CREATE
    private void btnAjouter_Click(object? sender, EventArgs e)
    {
        // Entrée dans la zone de recherche : on n'ajoute rien
        if (txtRecherche.Focused || txtValeur.Focused || txtMotifRejet.Focused) return;

        if (string.IsNullOrWhiteSpace(txtLibelle.Text))
        {
            MessageBox.Show("Veuillez saisir le libellé de l'analyse.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!EssayerLireTarif(out decimal tarif)) return;

        if (cmbPatient.SelectedIndex < 0 || cmbPatient.SelectedValue == null)
        {
            MessageBox.Show("Veuillez sélectionner un patient.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();

            int idPatient = Convert.ToInt32(cmbPatient.SelectedValue);
            Patient? patient = db.Patients.Find(idPatient);
            if (patient == null)
            {
                MessageBox.Show("Ce patient n'existe plus.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Médecin (facultatif)
            Medecin? medecin = null;
            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue ?? 0);
            if (idMedecin != 0) medecin = db.Medecins.Find(idMedecin);

            // Échantillon (facultatif)
            Echantillon? echantillon = null;
            string code = cmbEchantillon.SelectedValue?.ToString() ?? "";
            if (code != "") echantillon = db.Echantillons.Find(code);

            var nouvelle = new Analyse
            {
                libelle = txtLibelle.Text.Trim(),
                tarif = tarif,
                dateDemande = DateTime.Now,
                patient = patient,
                medecin = medecin,
                echantillon = echantillon
            };
            nouvelle.changerStatut(cmbStatut.SelectedItem?.ToString() ?? "En attente");

            db.Analyses.Add(nouvelle);
            db.SaveChanges();

            MessageBox.Show("Analyse ajoutée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerAnalyses();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'ajout : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Clic sur une ligne : on remplit le formulaire
    private void dgvAnalyses_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow ligne = dgvAnalyses.Rows[e.RowIndex];
        idAnalyseSelectionnee = Convert.ToInt32(ligne.Cells["idAnalyse"].Value);

        txtLibelle.Text = ligne.Cells["libelle"].Value?.ToString() ?? "";

        decimal tarif = Convert.ToDecimal(ligne.Cells["tarif"].Value);
        txtTarif.Text = tarif.ToString("0.00", CultureInfo.InvariantCulture);

        // Le statut "Analysé" ou "Validé" n'est pas dans la liste modifiable : on désélectionne
        string statut = ligne.Cells["statut"].Value?.ToString() ?? "";
        int index = cmbStatut.Items.IndexOf(statut);
        cmbStatut.SelectedIndex = index;

        var valPatient = ligne.Cells["idPatient"].Value;
        if (valPatient != null && valPatient != DBNull.Value)
            cmbPatient.SelectedValue = Convert.ToInt32(valPatient);
        else
            cmbPatient.SelectedIndex = -1;

        var valMedecin = ligne.Cells["idMedecin"].Value;
        if (valMedecin != null && valMedecin != DBNull.Value)
            cmbMedecin.SelectedValue = Convert.ToInt32(valMedecin);
        else
            cmbMedecin.SelectedIndex = 0;

        var valCode = ligne.Cells["codeBarres"].Value;
        if (valCode != null && valCode != DBNull.Value)
            cmbEchantillon.SelectedValue = valCode.ToString() ?? "";
        else
            cmbEchantillon.SelectedIndex = 0;

        // Résultat déjà saisi (lu dans la base)
        txtValeur.Text = ligne.Cells["Resultat"].Value?.ToString() ?? "";
        txtMotifRejet.Clear();
        cmbMode.SelectedIndex = 0;
        try
        {
            using var db = new LaboContext();
            var analyse = db.Analyses.Find(idAnalyseSelectionnee.Value);
            if (analyse != null && !string.IsNullOrEmpty(analyse.modeSaisie))
            {
                int indexMode = cmbMode.Items.IndexOf(analyse.modeSaisie);
                if (indexMode >= 0) cmbMode.SelectedIndex = indexMode;
            }
        }
        catch
        {
            // Pas grave : on garde le mode par défaut
        }
    }

    // UPDATE
    private void btnModifier_Click(object? sender, EventArgs e)
    {
        if (idAnalyseSelectionnee == null)
        {
            MessageBox.Show("Cliquez d'abord sur une analyse dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtLibelle.Text))
        {
            MessageBox.Show("Veuillez saisir le libellé de l'analyse.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!EssayerLireTarif(out decimal tarif)) return;

        if (cmbPatient.SelectedIndex < 0 || cmbPatient.SelectedValue == null)
        {
            MessageBox.Show("Veuillez sélectionner un patient.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var analyse = db.Analyses.Find(idAnalyseSelectionnee.Value);
            if (analyse == null)
            {
                MessageBox.Show("Cette analyse n'existe plus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ViderChamps();
                ChargerAnalyses();
                return;
            }

            if (analyse.valide)
            {
                MessageBox.Show("Une analyse validée ne peut plus être modifiée.",
                    "Modification impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            analyse.libelle = txtLibelle.Text.Trim();
            analyse.tarif = tarif;

            // On ne change le statut que si un statut modifiable est choisi
            if (cmbStatut.SelectedIndex >= 0)
                analyse.changerStatut(cmbStatut.SelectedItem?.ToString() ?? analyse.statut);

            analyse.patient = db.Patients.Find(Convert.ToInt32(cmbPatient.SelectedValue));

            int idMedecin = Convert.ToInt32(cmbMedecin.SelectedValue ?? 0);
            analyse.medecin = idMedecin == 0 ? null : db.Medecins.Find(idMedecin);

            string code = cmbEchantillon.SelectedValue?.ToString() ?? "";
            analyse.echantillon = code == "" ? null : db.Echantillons.Find(code);

            db.SaveChanges();

            MessageBox.Show("Analyse modifiée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerAnalyses();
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
        if (idAnalyseSelectionnee == null)
        {
            MessageBox.Show("Cliquez d'abord sur une analyse dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show("Voulez-vous vraiment supprimer cette analyse ?",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var db = new LaboContext();
            var analyse = db.Analyses.Include(a => a.facture).FirstOrDefault(a => a.idAnalyse == idAnalyseSelectionnee.Value);
            if (analyse == null)
            {
                ViderChamps();
                ChargerAnalyses();
                return;
            }

            if (analyse.facture != null)
            {
                MessageBox.Show("Impossible de supprimer cette analyse : elle est déjà facturée.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (analyse.valide)
            {
                MessageBox.Show("Impossible de supprimer une analyse validée.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.Analyses.Remove(analyse);
            db.SaveChanges();

            MessageBox.Show("Analyse supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerAnalyses();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la suppression : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ENREGISTRER LE RÉSULTAT (manuel ou automate)
    private void btnEnregistrer_Click(object? sender, EventArgs e)
    {
        if (idAnalyseSelectionnee == null)
        {
            MessageBox.Show("Cliquez d'abord sur une analyse dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string valeur = txtValeur.Text.Trim();
        if (valeur == "")
        {
            MessageBox.Show("Veuillez saisir le résultat de l'analyse.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbMode.SelectedItem == null)
        {
            MessageBox.Show("Veuillez choisir le mode de saisie.",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var analyse = db.Analyses.Include(a => a.echantillon).FirstOrDefault(a => a.idAnalyse == idAnalyseSelectionnee.Value);
            if (analyse == null)
            {
                MessageBox.Show("Cette analyse n'existe plus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ViderChamps();
                ChargerAnalyses();
                return;
            }

            if (analyse.valide)
            {
                MessageBox.Show("Cette analyse est déjà validée : son résultat ne peut plus changer.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (EstRejete(analyse.echantillon))
            {
                MessageBox.Show("L'échantillon de cette analyse a été rejeté : impossible d'enregistrer un résultat.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // On utilise la méthode métier de la classe Analyse
            analyse.enregistrerResultat(valeur, cmbMode.SelectedItem.ToString() ?? "Manuel");

            // Le résultat est saisi : l'analyse passe au statut "Analysé"
            if (analyse.statut == "En attente" || analyse.statut == "En cours")
                analyse.changerStatut("Analysé");

            db.SaveChanges();

            MessageBox.Show("Résultat enregistré avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerAnalyses();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de l'enregistrement du résultat : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // VALIDER L'ANALYSE
    private void btnValider_Click(object? sender, EventArgs e)
    {
        if (idAnalyseSelectionnee == null)
        {
            MessageBox.Show("Cliquez d'abord sur une analyse dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var analyse = db.Analyses.Include(a => a.echantillon).FirstOrDefault(a => a.idAnalyse == idAnalyseSelectionnee.Value);
            if (analyse == null)
            {
                MessageBox.Show("Cette analyse n'existe plus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ViderChamps();
                ChargerAnalyses();
                return;
            }

            if (analyse.valide)
            {
                MessageBox.Show("Cette analyse est déjà validée.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Impossible de valider sans résultat
            if (string.IsNullOrWhiteSpace(analyse.valeur))
            {
                MessageBox.Show("Impossible de valider : aucun résultat n'a été enregistré pour cette analyse.",
                    "Validation impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (EstRejete(analyse.echantillon))
            {
                MessageBox.Show("Impossible de valider : l'échantillon a été rejeté.",
                    "Validation impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Valider définitivement cette analyse ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // On utilise la méthode métier de la classe Analyse
            analyse.valider();
            if (analyse.statut != "Validé") analyse.changerStatut("Validé");

            db.SaveChanges();

            MessageBox.Show("Analyse validée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerAnalyses();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la validation : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // REJETER L'ÉCHANTILLON de l'analyse sélectionnée
    private void btnRejeter_Click(object? sender, EventArgs e)
    {
        if (idAnalyseSelectionnee == null)
        {
            MessageBox.Show("Cliquez d'abord sur une analyse dans le tableau.",
                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string motif = txtMotifRejet.Text.Trim();
        if (motif == "")
        {
            MessageBox.Show("Veuillez saisir le motif du rejet (ex : échantillon hémolysé).",
                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = new LaboContext();
            var analyse = db.Analyses.Include(a => a.echantillon).FirstOrDefault(a => a.idAnalyse == idAnalyseSelectionnee.Value);
            if (analyse == null)
            {
                MessageBox.Show("Cette analyse n'existe plus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ViderChamps();
                ChargerAnalyses();
                return;
            }

            if (analyse.echantillon == null)
            {
                MessageBox.Show("Cette analyse n'a pas d'échantillon à rejeter.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (EstRejete(analyse.echantillon))
            {
                MessageBox.Show("Cet échantillon est déjà rejeté.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (analyse.valide)
            {
                MessageBox.Show("Impossible de rejeter l'échantillon d'une analyse déjà validée.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Rejeter l'échantillon " + analyse.echantillon.codeBarres + " ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // On utilise la méthode métier de la classe Echantillon
            analyse.echantillon.rejeter(motif);
            db.SaveChanges();

            MessageBox.Show("Échantillon rejeté.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderChamps();
            ChargerEchantillons(null);
            ChargerAnalyses();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du rejet : {ex.InnerException?.Message ?? ex.Message}",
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
        idAnalyseSelectionnee = null;
        txtLibelle.Clear();
        txtTarif.Clear();
        txtValeur.Clear();
        txtMotifRejet.Clear();
        txtCodeBarres.Clear();
        if (cmbStatut.Items.Count > 0) cmbStatut.SelectedIndex = 0;
        if (cmbMode.Items.Count > 0) cmbMode.SelectedIndex = 0;
        if (cmbTypeEch.Items.Count > 0) cmbTypeEch.SelectedIndex = 0;
        cmbPatient.SelectedIndex = -1;
        if (cmbMedecin.Items.Count > 0) cmbMedecin.SelectedIndex = 0;
        if (cmbEchantillon.Items.Count > 0) cmbEchantillon.SelectedIndex = 0;
        dgvAnalyses.ClearSelection();
        txtLibelle.Focus();
    }
}
