using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionLaboratoire;

public class Patient
{
    [Key]
    public int idPatient { get; private set; }
    public string nom { get; set; } = string.Empty;
    public string prenom { get; set; } = string.Empty;
    public string telephone { get; set; } = string.Empty;

    public int? idAssurance { get; set; }
    [ForeignKey(nameof(idAssurance))]
    public Assurance? assurance { get; set; }

    public List<Analyse> analyses { get; private set; } = new();

    public void consulterResultats(Analyse a)
    {
        if (a.valide)
            Console.WriteLine($"[Patient {nom}] Résultat de {a.libelle} : {a.valeur}");
        else
            Console.WriteLine($"[Patient {nom}] Résultat en cours...");
    }

    public void suivreStatutEchantillon(Echantillon e)
    {
        Console.WriteLine($"[Patient {nom}] État de votre prélèvement ({e.typeEchantillon}) : {e.statut}");
    }
}