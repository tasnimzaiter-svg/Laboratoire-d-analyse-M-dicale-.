using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace GestionLaboratoire;

public class Analyse
{
    [Key]
    public int idAnalyse { get; private set; }
    public string libelle { get; set; } = string.Empty;
    public decimal tarif { get; set; }
    public DateTime dateDemande { get; set; } = DateTime.Now;
    public string statut { get; private set; } = "En attente";
    public string? valeur { get; private set; }
    public DateTime? dateSaisie { get; private set; }
    public string? modeSaisie { get; private set; }
    public bool valide { get; private set; } = false;

    public Patient? patient { get; set; }
    public Medecin? medecin { get; set; }
    public Echantillon? echantillon { get; set; }
    public Facture? facture { get; set; }

    public void changerStatut(string nouveauStatut)
    {
        if (!string.IsNullOrWhiteSpace(nouveauStatut))
            statut = nouveauStatut;
    }

    public void enregistrerResultat(string resultat, string mode)
    {
        valeur = resultat;
        modeSaisie = mode;
        dateSaisie = DateTime.Now;
        statut = "Analysé";
    }

    public void valider()
    {
        if (string.IsNullOrEmpty(valeur))
            throw new InvalidOperationException("Impossible de valider une analyse sans résultat.");
        valide = true;
        statut = "Validé";
    }
}