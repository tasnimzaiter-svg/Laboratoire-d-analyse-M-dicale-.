namespace GestionLaboratoire;

// Garde en mémoire l'utilisateur connecté et ses droits d'accès.
public static class SessionUtilisateur
{
    public static Utilisateur? Courant { get; set; }

    // Devient true quand l'utilisateur clique sur "Déconnexion"
    public static bool DeconnexionDemandee { get; set; } = false;

    public static string Role
    {
        get
        {
            if (Courant is Administrateur) return "Administrateur";
            if (Courant is Secretaire) return "Secrétaire";
            if (Courant is TechnicienLabo) return "Technicien de laboratoire";
            if (Courant is Comptable) return "Comptable";
            return "Inconnu";
        }
    }

    public static string NomComplet
    {
        get { return Courant == null ? "" : Courant.prenom + " " + Courant.nom; }
    }

    // ---- Droits d'accès selon le rôle ----
    public static bool EstAdmin { get { return Courant is Administrateur; } }

    // Patients + demandes d'analyses : administrateur et secrétaire
    public static bool PeutGererPatients { get { return EstAdmin || Courant is Secretaire; } }
    public static bool PeutGererDemandes { get { return EstAdmin || Courant is Secretaire; } }

    // Saisie / validation des résultats : administrateur et technicien
    public static bool PeutSaisirResultats { get { return EstAdmin || Courant is TechnicienLabo; } }

    // Voir le formulaire des analyses : admin, secrétaire, technicien
    public static bool PeutVoirAnalyses { get { return EstAdmin || Courant is Secretaire || Courant is TechnicienLabo; } }

    // Facturation et paiements : admin, secrétaire, comptable
    public static bool PeutFacturer { get { return EstAdmin || Courant is Secretaire || Courant is Comptable; } }

    // Référentiels (médecins, assurances, utilisateurs) : administrateur seulement
    public static bool PeutAdministrer { get { return EstAdmin; } }

    public static void Vider()
    {
        Courant = null;
    }
}
