namespace GestionLaboratoire;

public partial class FormInscription : Form
{
    // Permet de récupérer le login créé pour le pré-remplir dans FormConnexion
    public string LoginCree { get; private set; } = "";

    public FormInscription()
    {
        InitializeComponent();
    }

    private void FormInscription_Load(object? sender, EventArgs e)
    {
        cmbRole.SelectedIndex = 0; // "Secrétaire" par défaut
        MettreAJourChampSpecialite();
    }

    private void cmbRole_SelectedIndexChanged(object? sender, EventArgs e)
    {
        MettreAJourChampSpecialite();
    }

    // Active la spécialité uniquement pour Technicien Labo et Médecin
    private void MettreAJourChampSpecialite()
    {
        string role = cmbRole.SelectedItem?.ToString() ?? "";
        bool besoinSpecialite = (role == "Technicien Labo" || role == "Médecin");
        txtSpecialite.Enabled = besoinSpecialite;
        if (!besoinSpecialite)
        {
            txtSpecialite.Clear();
        }
    }

    private bool SaisieValide()
    {
        if (string.IsNullOrWhiteSpace(txtNom.Text) ||
            string.IsNullOrWhiteSpace(txtPrenom.Text) ||
            string.IsNullOrWhiteSpace(txtMatricule.Text) ||
            string.IsNullOrWhiteSpace(txtLogin.Text) ||
            string.IsNullOrWhiteSpace(txtMotDePasse.Text))
        {
            MessageBox.Show("Veuillez remplir tous les champs obligatoires.",
                "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (txtMotDePasse.Text.Length < 4)
        {
            MessageBox.Show("Le mot de passe doit contenir au moins 4 caractères.",
                "Sécurité", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMotDePasse.Focus();
            return false;
        }

        if (txtMotDePasse.Text != txtConfirmation.Text)
        {
            MessageBox.Show("Les deux mots de passe ne correspondent pas.",
                "Erreur de confirmation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtConfirmation.Clear();
            txtConfirmation.Focus();
            return false;
        }

        return true;
    }

    private void btnCreer_Click(object? sender, EventArgs e)
    {
        if (!SaisieValide()) return;

        try
        {
            using var db = new LaboContext();

            string role = cmbRole.SelectedItem?.ToString() ?? "Secrétaire";
            string nom = txtNom.Text.Trim();
            string prenom = txtPrenom.Text.Trim();
            string matricule = txtMatricule.Text.Trim().ToUpper();
            string login = txtLogin.Text.Trim();
            string specialite = txtSpecialite.Text.Trim();

            // Vérifier que le login n'est pas déjà utilisé
            if (db.Utilisateurs.Any(u => u.login.ToLower() == login.ToLower()))
            {
                MessageBox.Show("Ce login est déjà utilisé. Choisissez un autre identifiant.",
                    "Login existant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return;
            }

            // Vérifier que le matricule n'est pas déjà utilisé
            if (db.Utilisateurs.Any(u => u.matricule.ToLower() == matricule.ToLower()))
            {
                MessageBox.Show("Ce matricule existe déjà.",
                    "Matricule existant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatricule.Focus();
                return;
            }

            Utilisateur nouvelUtilisateur;

            switch (role)
            {
                case "Administrateur":
                    nouvelUtilisateur = new Administrateur
                    {
                        nom = nom,
                        prenom = prenom,
                        matricule = matricule,
                        login = login
                    };
                    break;

                case "Technicien Labo":
                    nouvelUtilisateur = new TechnicienLabo
                    {
                        nom = nom,
                        prenom = prenom,
                        matricule = matricule,
                        login = login,
                        specialite = string.IsNullOrEmpty(specialite) ? "Polyvalent" : specialite
                    };
                    break;

                case "Comptable":
                    nouvelUtilisateur = new Comptable
                    {
                        nom = nom,
                        prenom = prenom,
                        matricule = matricule,
                        login = login
                    };
                    break;

                case "Médecin":
                    // Garantit la reconnaissance automatique du rôle Médecin dans la session
                    if (!matricule.StartsWith("MED"))
                    {
                        matricule = "MED-" + matricule;
                    }
                    if (!prenom.StartsWith("Dr", StringComparison.OrdinalIgnoreCase))
                    {
                        prenom = "Dr " + prenom;
                    }

                    nouvelUtilisateur = new Secretaire
                    {
                        nom = nom,
                        prenom = prenom,
                        matricule = matricule,
                        login = login
                    };

                    // Ajouter aussi dans la table Medecins s'il n'y figure pas encore
                    string nomMedecin = "Dr " + nom;
                    if (!db.Medecins.Any(m => m.nom.ToLower() == nomMedecin.ToLower()))
                    {
                        db.Medecins.Add(new Medecin
                        {
                            nom = nomMedecin,
                            specialite = string.IsNullOrEmpty(specialite) ? "Médecine générale" : specialite
                        });
                    }
                    break;

                default: // Secrétaire
                    nouvelUtilisateur = new Secretaire
                    {
                        nom = nom,
                        prenom = prenom,
                        matricule = matricule,
                        login = login
                    };
                    break;
            }

            nouvelUtilisateur.definirMotDePasse(txtMotDePasse.Text);
            db.Utilisateurs.Add(nouvelUtilisateur);
            db.SaveChanges();

            LoginCree = login;
            MessageBox.Show($"Compte créé avec succès !\nVous pouvez maintenant vous connecter avec le login : {login}",
                "Compte créé", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la création du compte : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}