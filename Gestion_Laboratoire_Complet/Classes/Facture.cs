using System.ComponentModel.DataAnnotations;

namespace GestionLaboratoire;

public class Facture
{
    [Key]
    public int numFacture { get; private set; }
    public DateTime dateFacture { get; set; } = DateTime.Now;
    public decimal montantTotal { get; private set; }
    public decimal partAssurance { get; private set; }
    public decimal partPatient { get; private set; }
    public string statut { get; set; } = "Non payée";

    public Assurance? assurance { get; set; }
    public List<Analyse> analyses { get; private set; } = new();
    public List<Paiement> paiements { get; private set; } = new();

    public void calculerMontants()
    {
        montantTotal = analyses.Sum(a => a.tarif);
        partAssurance = assurance != null ? assurance.calculerPartAssurance(montantTotal) : 0m;
        partPatient = montantTotal - partAssurance;
    }

    public void ajouterPaiement(Paiement p)
    {
        paiements.Add(p);
        decimal totalPaye = paiements.Sum(x => x.montant);
        statut = totalPaye >= partPatient ? "Payée" : "Partiellement payée";
    }

    public decimal resteAPayer()
    {
        decimal totalPaye = paiements.Sum(x => x.montant);
        return Math.Max(0m, partPatient - totalPaye);
    }
}