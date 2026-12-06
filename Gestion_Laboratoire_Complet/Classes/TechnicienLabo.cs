using System.ComponentModel.DataAnnotations.Schema;

namespace GestionLaboratoire;

public class TechnicienLabo : Utilisateur
{
    public string specialite { get; set; } = string.Empty;

    [NotMapped] public List<Echantillon> echantillonsSuivis { get; private set; } = new();
    [NotMapped] public List<Analyse> analysesTraitees { get; private set; } = new();

    public void suivreStatutEchantillon(Echantillon e)
    {
        Console.WriteLine($"[Technicien {nom}] Statut de l'échantillon {e.codeBarres} : {e.statut}");
    }

    public void rejeterEchantillon(Echantillon e, string motif)
    {
        e.rejeter(motif);
        echantillonsSuivis.Add(e);
        Console.WriteLine($"[ALERTE] Échantillon {e.codeBarres} rejeté par {nom}. Motif : {motif}");
    }

    public void saisirResultats(Analyse a, string resultat)
    {
        a.enregistrerResultat(resultat, "Manuel");
        analysesTraitees.Add(a);
        Console.WriteLine($"Technicien {nom} a saisi le résultat ({resultat}) pour {a.libelle}.");
    }

    public void importerResultatsAutomate(Analyse a, string resultatAutomate)
    {
        a.enregistrerResultat(resultatAutomate, "Automate");
        analysesTraitees.Add(a);
        Console.WriteLine($"Résultat importé depuis l'automate ({resultatAutomate}) pour {a.libelle}.");
    }

    public void validerResultats(Analyse a)
    {
        a.valider();
        Console.WriteLine($"Analyse '{a.libelle}' VALIDÉE par {nom}.");
    }

    public void editerRapport(Analyse a)
    {
        if (a.valide)
        {
            string nomPatient = a.patient != null ? $"{a.patient.prenom} {a.patient.nom}" : "Inconnu";
            Console.WriteLine($"=== RAPPORT D'ANALYSE ===\nPatient : {nomPatient} | Analyse : {a.libelle} | Résultat : {a.valeur}\n=========================");
        }
        else
        {
            Console.WriteLine("Impossible d'éditer le rapport : résultat non validé.");
        }
    }
}