namespace GestionLaboratoire;

public partial class FormMenuPrincipal : Form
{
    public FormMenuPrincipal()
    {
        InitializeComponent();
    }

    private void FormMenuPrincipal_Load(object? sender, EventArgs e)
    {
        // Détecter si le compte connecté est le médecin
        bool estMedecin = SessionUtilisateur.Role.Equals("Médecin", StringComparison.OrdinalIgnoreCase)
                       || SessionUtilisateur.NomComplet.StartsWith("Dr ", StringComparison.OrdinalIgnoreCase);

        // Afficher l'utilisateur connecté et le bon rôle
        string roleAffiche = estMedecin ? "Médecin" : SessionUtilisateur.Role;
        lblUtilisateur.Text = SessionUtilisateur.NomComplet + "  |  " + roleAffiche;

        // Le médecin n'a accès qu'à l'Espace Médecin
        btnPatients.Enabled = !estMedecin && SessionUtilisateur.PeutGererPatients;
        btnAnalyses.Enabled = !estMedecin && SessionUtilisateur.PeutVoirAnalyses;
        btnMedecins.Enabled = estMedecin || SessionUtilisateur.PeutGererPatients || SessionUtilisateur.PeutAdministrer;
        btnFacturation.Enabled = !estMedecin && SessionUtilisateur.PeutFacturer;
        btnReferentiels.Enabled = !estMedecin && SessionUtilisateur.PeutAdministrer;

        // Griser visuellement les boutons désactivés
        AppliquerStyleBouton(btnPatients);
        AppliquerStyleBouton(btnAnalyses);
        AppliquerStyleBouton(btnMedecins);
        AppliquerStyleBouton(btnFacturation);
        AppliquerStyleBouton(btnReferentiels);

        ChargerStatistiques();
    }

    private void AppliquerStyleBouton(Button btn)
    {
        if (!btn.Enabled)
        {
            btn.BackColor = Color.FromArgb(203, 213, 225);
            btn.ForeColor = Color.FromArgb(100, 116, 139);
        }
    }

    // Chaque fois que le menu redevient actif (retour d'un formulaire), on recalcule les compteurs
    private void FormMenuPrincipal_Activated(object? sender, EventArgs e)
    {
        ChargerStatistiques();
    }

    // Calcule les 4 compteurs du tableau de bord
    private void ChargerStatistiques()
    {
        try
        {
            using var db = new LaboContext();

            lblNbPatients.Text = db.Patients.Count().ToString();
            lblNbAttente.Text = db.Analyses.Count(a => a.statut == "En attente").ToString();
            lblNbValidees.Text = db.Analyses.Count(a => a.valide || a.statut == "Validé").ToString();
            lblNbImpayees.Text = db.Factures.Count(f => f.statut != "Payée").ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des statistiques : {ex.InnerException?.Message ?? ex.Message}",
                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Ouvre un formulaire enfant en cachant le menu, puis réaffiche le menu
    private void OuvrirFormulaire(Form formulaire)
    {
        using (formulaire)
        {
            Hide();
            formulaire.ShowDialog();
            Show();
        }
        ChargerStatistiques();
    }

    private void btnPatients_Click(object? sender, EventArgs e)
    {
        OuvrirFormulaire(new FormPatients());
    }

    private void btnAnalyses_Click(object? sender, EventArgs e)
    {
        OuvrirFormulaire(new FormAnalyses());
    }

    private void btnMedecins_Click(object? sender, EventArgs e)
    {
        OuvrirFormulaire(new FormMedecins());
    }

    private void btnFacturation_Click(object? sender, EventArgs e)
    {
        OuvrirFormulaire(new FormFacturation());
    }

    private void btnReferentiels_Click(object? sender, EventArgs e)
    {
        OuvrirFormulaire(new FormReferentiels());
    }

    // Déconnexion : on ferme le menu, Program.cs réaffiche l'écran de connexion
    private void btnDeconnexion_Click(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show("Voulez-vous vous déconnecter ?", "Déconnexion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        SessionUtilisateur.DeconnexionDemandee = true;
        Close();
    }

    private void btnFermer_Click(object? sender, EventArgs e)
    {
        SessionUtilisateur.DeconnexionDemandee = false;
        Close();
    }
}