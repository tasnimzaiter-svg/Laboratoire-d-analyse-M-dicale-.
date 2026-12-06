namespace GestionLaboratoire;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // 1) Préparer la base de données (migrations + données de test)
        try
        {
            DbInitializer.Initialiser();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Impossible d'initialiser la base de données : " +
                            (ex.InnerException?.Message ?? ex.Message),
                            "Erreur critique", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return; // on quitte l'application
        }

        // 2) Boucle : Connexion -> Menu -> (Déconnexion -> retour à la Connexion)
        while (true)
        {
            SessionUtilisateur.DeconnexionDemandee = false;

            using (var frmConnexion = new FormConnexion())
            {
                // Si l'utilisateur ferme ou annule la connexion, on quitte l'application
                if (frmConnexion.ShowDialog() != DialogResult.OK)
                    break;
            }

            // Connexion réussie : on ouvre le menu principal
            Application.Run(new FormMenuPrincipal());

            // Si le menu a été fermé sans cliquer sur "Déconnexion", on arrête tout
            if (!SessionUtilisateur.DeconnexionDemandee)
                break;

            SessionUtilisateur.Vider();
        }
    }
}
