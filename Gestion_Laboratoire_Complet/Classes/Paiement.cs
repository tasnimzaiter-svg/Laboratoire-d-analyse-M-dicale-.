using System.ComponentModel.DataAnnotations;

namespace GestionLaboratoire;

public class Paiement
{
    [Key]
    public int idPaiement { get; private set; }
    public DateTime datePaiement { get; set; } = DateTime.Now;
    public decimal montant { get; set; }
    public string modePaiement { get; set; } = string.Empty;
}