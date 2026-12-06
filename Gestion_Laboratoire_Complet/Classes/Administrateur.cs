using System.ComponentModel.DataAnnotations.Schema;

namespace GestionLaboratoire;

public class Administrateur : Utilisateur
{
    [NotMapped] public List<Utilisateur> utilisateursGeres { get; private set; } = new();

    public void gererUtilisateurs(Utilisateur u)
    {
        if (!utilisateursGeres.Contains(u))
            utilisateursGeres.Add(u);
        Console.WriteLine($"Admin {nom} a ajouté/modifié l'utilisateur : {u.prenom} {u.nom}.");
    }

    public void gererDroits(Utilisateur u, string nouveauRole)
    {
        Console.WriteLine($"Admin {nom} a mis à jour les droits de {u.nom} vers : {nouveauRole}.");
    }

    public void gererCatalogue(string nomAnalyse, decimal nouveauTarif)
    {
        Console.WriteLine($"Admin {nom} a mis à jour le catalogue : {nomAnalyse} = {nouveauTarif} DT.");
    }

    public void genererStatistiques()
    {
        Console.WriteLine($"Admin {nom} génère les statistiques globales ({utilisateursGeres.Count} utilisateurs actifs).");
    }
}