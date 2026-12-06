using Microsoft.EntityFrameworkCore;

namespace GestionLaboratoire;

public partial class FormReferentiels : Form
{
    // Éléments sélectionnés dans chaque onglet (null = aucun)
    private int? idMedecinSelectionne = null;
    private int? idAssuranceSelectionnee = null;
    private int? idUtilisateurSelectionne = null;

    public FormReferentiels()
    {
        InitializeComponent();
    }

    private void FormReferentiels_Load(object? sender, EventArgs e)
    {
        cmbUsrRole.Items.Clear();
        cmbUsrRole.Items.AddRange(new object[] { "Administrateur", "Secrétaire", "Technicien", "Comptable" });
        cmbUsrRole.SelectedIndex = 1;

        ChargerMedecins();
        ChargerAssurances();
        ChargerUtilisateurs();
    }

    private void MessageErreur(string action, Exception ex)
    {
        MessageBox.Show($"Erreur lors de {action} : {ex.InnerException?.Message ?? ex.Message}",
            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void MessageAvertissement(string texte)
    {
        MessageBox.Show(texte, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // =====================================================================
    //                              MÉDECINS
    // =====================================================================
    private void ChargerMedecins()
    {
        try
        {
            using var db = new LaboContext();
            var liste = db.Medecins
                .OrderBy(m => m.nom)
                .Select(m => new { m.idMedecin, m.nom, m.specialite })
                .ToList();

            dgvMedecins.DataSource = liste;
            if (dgvMedecins.Columns["idMedecin"] != null) dgvMedecins.Columns["idMedecin"].Visible = false;
            if (dgvMedecins.Columns["nom"] != null) dgvMedecins.Columns["nom"].HeaderText = "Nom";
            if (dgvMedecins.Columns["specialite"] != null) dgvMedecins.Columns["specialite"].HeaderText = "Spécialité";
            dgvMedecins.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageErreur("du chargement des médecins", ex);
        }
    }

    private bool MedecinValide()
    {
        if (string.IsNullOrWhiteSpace(txtMedNom.Text) || string.IsNullOrWhiteSpace(txtMedSpec.Text))
        {
            MessageAvertissement("Veuillez saisir le nom et la spécialité du médecin.");
            return false;
        }
        return true;
    }

    private void btnMedAjouter_Click(object? sender, EventArgs e)
    {
        if (!MedecinValide()) return;

        try
        {
            using var db = new LaboContext();
            string nom = txtMedNom.Text.Trim();
            string spec = txtMedSpec.Text.Trim();

            if (db.Medecins.Any(m => m.nom.ToLower() == nom.ToLower() && m.specialite.ToLower() == spec.ToLower()))
            {
                MessageAvertissement("Ce médecin existe déjà.");
                return;
            }

            db.Medecins.Add(new Medecin { nom = nom, specialite = spec });
            db.SaveChanges();

            MessageBox.Show("Médecin ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderMedecin();
            ChargerMedecins();
        }
        catch (Exception ex)
        {
            MessageErreur("de l'ajout du médecin", ex);
        }
    }

    private void btnMedModifier_Click(object? sender, EventArgs e)
    {
        if (idMedecinSelectionne == null)
        {
            MessageBox.Show("Cliquez d'abord sur un médecin dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!MedecinValide()) return;

        try
        {
            using var db = new LaboContext();
            var medecin = db.Medecins.Find(idMedecinSelectionne.Value);
            if (medecin == null)
            {
                MessageAvertissement("Ce médecin n'existe plus.");
                ViderMedecin();
                ChargerMedecins();
                return;
            }

            medecin.nom = txtMedNom.Text.Trim();
            medecin.specialite = txtMedSpec.Text.Trim();
            db.SaveChanges();

            MessageBox.Show("Médecin modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderMedecin();
            ChargerMedecins();
        }
        catch (Exception ex)
        {
            MessageErreur("de la modification du médecin", ex);
        }
    }

    private void btnMedSupprimer_Click(object? sender, EventArgs e)
    {
        if (idMedecinSelectionne == null)
        {
            MessageBox.Show("Cliquez d'abord sur un médecin dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show("Supprimer ce médecin ? (ses analyses resteront, sans médecin prescripteur)",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var db = new LaboContext();
            var medecin = db.Medecins.Find(idMedecinSelectionne.Value);
            if (medecin != null)
            {
                db.Medecins.Remove(medecin);
                db.SaveChanges();
            }

            MessageBox.Show("Médecin supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderMedecin();
            ChargerMedecins();
        }
        catch (Exception ex)
        {
            MessageErreur("de la suppression du médecin", ex);
        }
    }

    private void btnMedVider_Click(object? sender, EventArgs e)
    {
        ViderMedecin();
    }

    private void ViderMedecin()
    {
        idMedecinSelectionne = null;
        txtMedNom.Clear();
        txtMedSpec.Clear();
        dgvMedecins.ClearSelection();
    }

    private void dgvMedecins_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow ligne = dgvMedecins.Rows[e.RowIndex];
        idMedecinSelectionne = Convert.ToInt32(ligne.Cells["idMedecin"].Value);
        txtMedNom.Text = ligne.Cells["nom"].Value?.ToString() ?? "";
        txtMedSpec.Text = ligne.Cells["specialite"].Value?.ToString() ?? "";
    }

    // =====================================================================
    //                             ASSURANCES
    // =====================================================================
    private void ChargerAssurances()
    {
        try
        {
            using var db = new LaboContext();
            var assurances = db.Assurances.OrderBy(a => a.nomAssurance).ToList();

            // On affiche le taux en pourcentage (ex : 70 %)
            var liste = assurances.Select(a => new
            {
                a.idAssurance,
                a.nomAssurance,
                Taux = Outils.TauxVersPourcent(a.tauxPriseEnCharge).ToString("0.##") + " %",
                TauxValeur = Outils.TauxVersPourcent(a.tauxPriseEnCharge)
            }).ToList();

            dgvAssurances.DataSource = liste;
            if (dgvAssurances.Columns["idAssurance"] != null) dgvAssurances.Columns["idAssurance"].Visible = false;
            if (dgvAssurances.Columns["TauxValeur"] != null) dgvAssurances.Columns["TauxValeur"].Visible = false;
            if (dgvAssurances.Columns["nomAssurance"] != null) dgvAssurances.Columns["nomAssurance"].HeaderText = "Assurance";
            if (dgvAssurances.Columns["Taux"] != null) dgvAssurances.Columns["Taux"].HeaderText = "Taux de prise en charge";
            dgvAssurances.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageErreur("du chargement des assurances", ex);
        }
    }

    // Vérifie le nom et le taux (entre 0 et 100)
    private bool AssuranceValide(out decimal pourcent)
    {
        pourcent = 0m;
        if (string.IsNullOrWhiteSpace(txtAssNom.Text))
        {
            MessageAvertissement("Veuillez saisir le nom de l'assurance.");
            return false;
        }

        if (!Outils.EssayerLireDecimal(txtAssTaux.Text, out pourcent) || pourcent < 0 || pourcent > 100)
        {
            MessageAvertissement("Le taux doit être un nombre entre 0 et 100 (ex : 70).");
            return false;
        }
        return true;
    }

    private void btnAssAjouter_Click(object? sender, EventArgs e)
    {
        if (!AssuranceValide(out decimal pourcent)) return;

        try
        {
            using var db = new LaboContext();
            string nom = txtAssNom.Text.Trim();

            if (db.Assurances.Any(a => a.nomAssurance.ToLower() == nom.ToLower()))
            {
                MessageAvertissement("Cette assurance existe déjà.");
                return;
            }

            db.Assurances.Add(new Assurance { nomAssurance = nom, tauxPriseEnCharge = Outils.PourcentVersTaux(pourcent) });
            db.SaveChanges();

            MessageBox.Show("Assurance ajoutée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderAssurance();
            ChargerAssurances();
        }
        catch (Exception ex)
        {
            MessageErreur("de l'ajout de l'assurance", ex);
        }
    }

    private void btnAssModifier_Click(object? sender, EventArgs e)
    {
        if (idAssuranceSelectionnee == null)
        {
            MessageBox.Show("Cliquez d'abord sur une assurance dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!AssuranceValide(out decimal pourcent)) return;

        try
        {
            using var db = new LaboContext();
            var assurance = db.Assurances.Find(idAssuranceSelectionnee.Value);
            if (assurance == null)
            {
                MessageAvertissement("Cette assurance n'existe plus.");
                ViderAssurance();
                ChargerAssurances();
                return;
            }

            string nom = txtAssNom.Text.Trim();
            int id = assurance.idAssurance;
            if (db.Assurances.Any(a => a.idAssurance != id && a.nomAssurance.ToLower() == nom.ToLower()))
            {
                MessageAvertissement("Une autre assurance porte déjà ce nom.");
                return;
            }

            assurance.nomAssurance = nom;
            assurance.tauxPriseEnCharge = Outils.PourcentVersTaux(pourcent);
            db.SaveChanges();

            MessageBox.Show("Assurance modifiée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderAssurance();
            ChargerAssurances();
        }
        catch (Exception ex)
        {
            MessageErreur("de la modification de l'assurance", ex);
        }
    }

    private void btnAssSupprimer_Click(object? sender, EventArgs e)
    {
        if (idAssuranceSelectionnee == null)
        {
            MessageBox.Show("Cliquez d'abord sur une assurance dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show("Supprimer cette assurance ? (les patients concernés n'auront plus d'assurance)",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var db = new LaboContext();
            int id = idAssuranceSelectionnee.Value;

            // Une assurance utilisée par une facture ne peut pas être supprimée (clé étrangère)
            bool utiliseeParFacture = db.Factures.Any(f => f.assurance != null && f.assurance.idAssurance == id);
            if (utiliseeParFacture)
            {
                MessageBox.Show("Impossible de supprimer cette assurance : elle est utilisée par des factures.",
                    "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var assurance = db.Assurances.Find(id);
            if (assurance != null)
            {
                db.Assurances.Remove(assurance);
                db.SaveChanges();
            }

            MessageBox.Show("Assurance supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderAssurance();
            ChargerAssurances();
        }
        catch (Exception ex)
        {
            MessageErreur("de la suppression de l'assurance", ex);
        }
    }

    private void btnAssVider_Click(object? sender, EventArgs e)
    {
        ViderAssurance();
    }

    private void ViderAssurance()
    {
        idAssuranceSelectionnee = null;
        txtAssNom.Clear();
        txtAssTaux.Clear();
        dgvAssurances.ClearSelection();
    }

    private void dgvAssurances_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow ligne = dgvAssurances.Rows[e.RowIndex];
        idAssuranceSelectionnee = Convert.ToInt32(ligne.Cells["idAssurance"].Value);
        txtAssNom.Text = ligne.Cells["nomAssurance"].Value?.ToString() ?? "";

        decimal pourcent = Convert.ToDecimal(ligne.Cells["TauxValeur"].Value);
        txtAssTaux.Text = pourcent.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
    }

    // =====================================================================
    //                            UTILISATEURS
    // =====================================================================
    private static string NomRole(Utilisateur u)
    {
        if (u is Administrateur) return "Administrateur";
        if (u is Secretaire) return "Secrétaire";
        if (u is TechnicienLabo) return "Technicien";
        if (u is Comptable) return "Comptable";
        return "Inconnu";
    }

    private void ChargerUtilisateurs()
    {
        try
        {
            using var db = new LaboContext();
            var utilisateurs = db.Utilisateurs.OrderBy(u => u.nom).ToList();

            // On ne montre jamais le mot de passe
            var liste = utilisateurs.Select(u => new
            {
                u.idUtilisateur,
                u.nom,
                u.prenom,
                u.matricule,
                u.login,
                Role = NomRole(u),
                Specialite = (u as TechnicienLabo)?.specialite ?? ""
            }).ToList();

            dgvUtilisateurs.DataSource = liste;
            if (dgvUtilisateurs.Columns["idUtilisateur"] != null) dgvUtilisateurs.Columns["idUtilisateur"].Visible = false;
            if (dgvUtilisateurs.Columns["nom"] != null) dgvUtilisateurs.Columns["nom"].HeaderText = "Nom";
            if (dgvUtilisateurs.Columns["prenom"] != null) dgvUtilisateurs.Columns["prenom"].HeaderText = "Prénom";
            if (dgvUtilisateurs.Columns["matricule"] != null) dgvUtilisateurs.Columns["matricule"].HeaderText = "Matricule";
            if (dgvUtilisateurs.Columns["login"] != null) dgvUtilisateurs.Columns["login"].HeaderText = "Login";
            if (dgvUtilisateurs.Columns["Role"] != null) dgvUtilisateurs.Columns["Role"].HeaderText = "Rôle";
            if (dgvUtilisateurs.Columns["Specialite"] != null) dgvUtilisateurs.Columns["Specialite"].HeaderText = "Spécialité";
            dgvUtilisateurs.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageErreur("du chargement des utilisateurs", ex);
        }
    }

    // Vérifie les champs communs (l'ajout exige un mot de passe)
    private bool UtilisateurValide(bool estAjout)
    {
        if (string.IsNullOrWhiteSpace(txtUsrNom.Text) || string.IsNullOrWhiteSpace(txtUsrPrenom.Text))
        {
            MessageAvertissement("Veuillez saisir le nom et le prénom.");
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtUsrMatricule.Text))
        {
            MessageAvertissement("Veuillez saisir le matricule.");
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtUsrLogin.Text))
        {
            MessageAvertissement("Veuillez saisir le login.");
            return false;
        }
        if (txtUsrLogin.Text.Trim().Contains(' '))
        {
            MessageAvertissement("Le login ne doit pas contenir d'espace.");
            return false;
        }
        if (estAjout && txtUsrMdp.Text.Length < 4)
        {
            MessageAvertissement("Le mot de passe doit contenir au moins 4 caractères.");
            return false;
        }
        if (!estAjout && txtUsrMdp.Text != "" && txtUsrMdp.Text.Length < 4)
        {
            MessageAvertissement("Le nouveau mot de passe doit contenir au moins 4 caractères.");
            return false;
        }
        if (cmbUsrRole.SelectedIndex < 0)
        {
            MessageAvertissement("Veuillez choisir un rôle.");
            return false;
        }
        return true;
    }

    private void btnUsrAjouter_Click(object? sender, EventArgs e)
    {
        if (!UtilisateurValide(true)) return;

        try
        {
            using var db = new LaboContext();
            string login = txtUsrLogin.Text.Trim();
            string matricule = txtUsrMatricule.Text.Trim();

            if (db.Utilisateurs.Any(u => u.login == login))
            {
                MessageAvertissement("Ce login est déjà utilisé.");
                return;
            }
            if (db.Utilisateurs.Any(u => u.matricule == matricule))
            {
                MessageAvertissement("Ce matricule est déjà utilisé.");
                return;
            }

            // On crée le bon type d'utilisateur selon le rôle choisi
            Utilisateur nouveau;
            switch (cmbUsrRole.SelectedItem?.ToString())
            {
                case "Administrateur":
                    nouveau = new Administrateur();
                    break;
                case "Technicien":
                    nouveau = new TechnicienLabo
                    {
                        specialite = string.IsNullOrWhiteSpace(txtUsrSpec.Text) ? "Général" : txtUsrSpec.Text.Trim()
                    };
                    break;
                case "Comptable":
                    nouveau = new Comptable();
                    break;
                default:
                    nouveau = new Secretaire();
                    break;
            }

            nouveau.nom = txtUsrNom.Text.Trim();
            nouveau.prenom = txtUsrPrenom.Text.Trim();
            nouveau.matricule = matricule;
            nouveau.login = login;
            nouveau.definirMotDePasse(txtUsrMdp.Text);

            db.Utilisateurs.Add(nouveau);
            db.SaveChanges();

            MessageBox.Show("Utilisateur ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderUtilisateur();
            ChargerUtilisateurs();
        }
        catch (Exception ex)
        {
            MessageErreur("de l'ajout de l'utilisateur", ex);
        }
    }

    private void btnUsrModifier_Click(object? sender, EventArgs e)
    {
        if (idUtilisateurSelectionne == null)
        {
            MessageBox.Show("Cliquez d'abord sur un utilisateur dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (!UtilisateurValide(false)) return;

        try
        {
            using var db = new LaboContext();
            var utilisateur = db.Utilisateurs.Find(idUtilisateurSelectionne.Value);
            if (utilisateur == null)
            {
                MessageAvertissement("Cet utilisateur n'existe plus.");
                ViderUtilisateur();
                ChargerUtilisateurs();
                return;
            }

            string login = txtUsrLogin.Text.Trim();
            string matricule = txtUsrMatricule.Text.Trim();
            int id = utilisateur.idUtilisateur;

            if (db.Utilisateurs.Any(u => u.idUtilisateur != id && u.login == login))
            {
                MessageAvertissement("Ce login est déjà utilisé par un autre utilisateur.");
                return;
            }
            if (db.Utilisateurs.Any(u => u.idUtilisateur != id && u.matricule == matricule))
            {
                MessageAvertissement("Ce matricule est déjà utilisé par un autre utilisateur.");
                return;
            }

            utilisateur.nom = txtUsrNom.Text.Trim();
            utilisateur.prenom = txtUsrPrenom.Text.Trim();
            utilisateur.matricule = matricule;
            utilisateur.login = login;

            // Mot de passe vide = on garde l'ancien
            if (txtUsrMdp.Text != "")
                utilisateur.definirMotDePasse(txtUsrMdp.Text);

            if (utilisateur is TechnicienLabo technicien)
                technicien.specialite = string.IsNullOrWhiteSpace(txtUsrSpec.Text) ? "Général" : txtUsrSpec.Text.Trim();

            db.SaveChanges();

            MessageBox.Show("Utilisateur modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderUtilisateur();
            ChargerUtilisateurs();
        }
        catch (Exception ex)
        {
            MessageErreur("de la modification de l'utilisateur", ex);
        }
    }

    private void btnUsrSupprimer_Click(object? sender, EventArgs e)
    {
        if (idUtilisateurSelectionne == null)
        {
            MessageBox.Show("Cliquez d'abord sur un utilisateur dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // On ne peut pas supprimer son propre compte
        if (SessionUtilisateur.Courant != null && SessionUtilisateur.Courant.idUtilisateur == idUtilisateurSelectionne.Value)
        {
            MessageBox.Show("Vous ne pouvez pas supprimer le compte avec lequel vous êtes connecté.",
                "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show("Voulez-vous vraiment supprimer cet utilisateur ?",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var db = new LaboContext();
            var utilisateur = db.Utilisateurs.Find(idUtilisateurSelectionne.Value);
            if (utilisateur != null)
            {
                // Toujours garder au moins un administrateur
                if (utilisateur is Administrateur && db.Utilisateurs.OfType<Administrateur>().Count() <= 1)
                {
                    MessageBox.Show("Impossible de supprimer le dernier administrateur.",
                        "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                db.Utilisateurs.Remove(utilisateur);
                db.SaveChanges();
            }

            MessageBox.Show("Utilisateur supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ViderUtilisateur();
            ChargerUtilisateurs();
        }
        catch (Exception ex)
        {
            MessageErreur("de la suppression de l'utilisateur", ex);
        }
    }

    private void btnUsrVider_Click(object? sender, EventArgs e)
    {
        ViderUtilisateur();
    }

    private void ViderUtilisateur()
    {
        idUtilisateurSelectionne = null;
        txtUsrNom.Clear();
        txtUsrPrenom.Clear();
        txtUsrMatricule.Clear();
        txtUsrLogin.Clear();
        txtUsrMdp.Clear();
        txtUsrSpec.Clear();
        cmbUsrRole.Enabled = true;   // le rôle n'est modifiable qu'à la création
        cmbUsrRole.SelectedIndex = 1;
        dgvUtilisateurs.ClearSelection();
    }

    private void dgvUtilisateurs_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow ligne = dgvUtilisateurs.Rows[e.RowIndex];
        idUtilisateurSelectionne = Convert.ToInt32(ligne.Cells["idUtilisateur"].Value);
        txtUsrNom.Text = ligne.Cells["nom"].Value?.ToString() ?? "";
        txtUsrPrenom.Text = ligne.Cells["prenom"].Value?.ToString() ?? "";
        txtUsrMatricule.Text = ligne.Cells["matricule"].Value?.ToString() ?? "";
        txtUsrLogin.Text = ligne.Cells["login"].Value?.ToString() ?? "";
        txtUsrSpec.Text = ligne.Cells["Specialite"].Value?.ToString() ?? "";
        txtUsrMdp.Clear();

        // Le rôle ne peut pas changer pour un utilisateur existant (héritage)
        int indexRole = cmbUsrRole.Items.IndexOf(ligne.Cells["Role"].Value?.ToString() ?? "");
        cmbUsrRole.SelectedIndex = indexRole;
        cmbUsrRole.Enabled = false;
    }
}
