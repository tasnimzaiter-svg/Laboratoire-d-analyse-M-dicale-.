using System.ComponentModel.DataAnnotations;

namespace GestionLaboratoire;

public class Utilisateur
{
    [Key]
    public int idUtilisateur { get; private set; }
    public string nom { get; set; } = string.Empty;
    public string prenom { get; set; } = string.Empty;
    public string matricule { get; set; } = string.Empty;
    public string login { get; set; } = string.Empty;
    public string motDePasse { get; private set; } = string.Empty;

    public void definirMotDePasse(string nouveauMdp)
    {
        if (string.IsNullOrWhiteSpace(nouveauMdp))
            throw new ArgumentException("Le mot de passe ne peut pas être vide.");
        motDePasse = nouveauMdp;
    }

    public bool sAuthentifier(string loginSaisi, string mdpSaisi)
    {
        if (login == loginSaisi && motDePasse == mdpSaisi)
        {
            Console.WriteLine($"[Connexion OK] Bienvenue {prenom} {nom}");
            return true;
        }
        Console.WriteLine("[Erreur] Identifiants incorrects.");
        return false;
    }

    public void seDeconnecter()
    {
        Console.WriteLine($"{prenom} {nom} s'est déconnecté.");
    }
}