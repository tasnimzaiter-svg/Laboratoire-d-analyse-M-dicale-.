using System.ComponentModel.DataAnnotations;

namespace GestionLaboratoire;

public class Echantillon
{
    [Key]
    public string codeBarres { get; set; } = string.Empty;
    public string typeEchantillon { get; set; } = string.Empty;
    public DateTime dateReception { get; set; } = DateTime.Now;
    public string statut { get; set; } = "Reçu";
    public string? motifRejet { get; private set; }

    public List<Analyse> analyses { get; private set; } = new();

    public void rejeter(string motif)
    {
        statut = "Rejeté";
        motifRejet = motif;
    }

    public void genererEtiquette()
    {
        Console.WriteLine($"[Code-barres généré] {codeBarres} ({typeEchantillon})");
    }
}