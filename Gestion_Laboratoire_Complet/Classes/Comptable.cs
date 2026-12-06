using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace GestionLaboratoire;

public class Comptable : Utilisateur
{
    [NotMapped] public List<Facture> facturesEtablies { get; private set; } = new();
    [NotMapped] public List<Paiement> paiementsEnregistres { get; private set; } = new();
    [NotMapped] public List<Assurance> assurancesGerees { get; private set; } = new();

    public void etablirFacture(Facture f)
    {
        f.calculerMontants();
        if (f.assurance != null && !assurancesGerees.Contains(f.assurance))
        {
            assurancesGerees.Add(f.assurance);
        }
        facturesEtablies.Add(f);
        Console.WriteLine($"Comptable {nom} a établi la facture N°{f.numFacture}.");
    }

    public void enregistrerPaiement(Paiement p, Facture f)
    {
        paiementsEnregistres.Add(p);
        f.ajouterPaiement(p);
        Console.WriteLine($"Comptable {nom} a enregistré un paiement de {p.montant} DT pour la facture N°{f.numFacture}.");
    }

    public void suivreImpayes()
    {
        Console.WriteLine("--- Liste des factures impayées ---");
        foreach (Facture f in facturesEtablies)
        {
            if (f.statut != "Payée")
                Console.WriteLine($"Facture N°{f.numFacture} - Reste à payer : {f.resteAPayer()} DT");
        }
    }
}