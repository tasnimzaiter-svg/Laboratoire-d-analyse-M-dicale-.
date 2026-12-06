using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace GestionLaboratoire;

public class Secretaire : Utilisateur
{
    [NotMapped] public List<Patient> patientsEnregistres { get; private set; } = new();
    [NotMapped] public List<Echantillon> echantillonsEnregistres { get; private set; } = new();
    [NotMapped] public List<Analyse> analysesEnregistrees { get; private set; } = new();
    [NotMapped] public List<Paiement> paiementsEnregistres { get; private set; } = new();

    public void enregistrerPatient(Patient p)
    {
        patientsEnregistres.Add(p);
        Console.WriteLine($"Secrétaire {nom} a enregistré le patient {p.prenom} {p.nom}.");
    }

    public void enregistrerDemandeAnalyse(Analyse a)
    {
        analysesEnregistrees.Add(a);
        Console.WriteLine($"Secrétaire {nom} a enregistré la demande : {a.libelle}.");
    }

    public void enregistrerEchantillon(Echantillon e)
    {
        echantillonsEnregistres.Add(e);
        e.genererEtiquette();
        Console.WriteLine($"Secrétaire {nom} a enregistré l'échantillon {e.codeBarres}.");
    }

    public void enregistrerPaiement(Paiement p, Facture f)
    {
        paiementsEnregistres.Add(p);
        f.ajouterPaiement(p);
        Console.WriteLine($"Secrétaire {nom} a encaissé {p.montant} DT.");
    }
}