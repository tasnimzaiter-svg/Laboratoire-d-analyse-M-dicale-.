using System.ComponentModel.DataAnnotations;

namespace GestionLaboratoire;

public class Assurance
{
    [Key]
    public int idAssurance { get; private set; }
    public string nomAssurance { get; set; } = string.Empty;
    public decimal tauxPriseEnCharge { get; set; }

    public decimal calculerPartAssurance(decimal montantTotal)
    {
        return montantTotal * tauxPriseEnCharge;
    }
}