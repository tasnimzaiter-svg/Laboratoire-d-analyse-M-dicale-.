using System.ComponentModel.DataAnnotations;

namespace GestionLaboratoire;

public class Medecin
{
    [Key]
    public int idMedecin { get; private set; }
    public string nom { get; set; } = string.Empty;
    public string specialite { get; set; } = string.Empty;

    public List<Analyse> analysesPrescrites { get; private set; } = new();

    public void prescrireAnalyse(Analyse a)
    {
        a.medecin = this;
        analysesPrescrites.Add(a);
        Console.WriteLine($"Dr. {nom} ({specialite}) a prescrit l'analyse : {a.libelle}.");
    }

    public void consulterResultats(Analyse a)
    {
        if (a.valide)
            Console.WriteLine($"[Dr. {nom}] Consultation résultat {a.libelle} : {a.valeur}");
        else
            Console.WriteLine($"[Dr. {nom}] Résultat non encore validé.");
    }

    public void suivreStatutEchantillon(Echantillon e)
    {
        Console.WriteLine($"[Dr. {nom}] Statut échantillon {e.codeBarres} : {e.statut}");
    }
}