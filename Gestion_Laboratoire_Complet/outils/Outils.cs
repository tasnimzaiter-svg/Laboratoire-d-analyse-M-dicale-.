using System.Globalization;

namespace GestionLaboratoire;

// Petites fonctions utilitaires partagées par tous les formulaires.
public static class Outils
{
    // Affiche un montant proprement : 12.5 -> "12.50 DT"
    public static string FormatDT(decimal montant)
    {
        return montant.ToString("0.00", CultureInfo.InvariantCulture) + " DT";
    }

    // Lit un nombre décimal saisi par l'utilisateur ("12,5" ou "12.5").
    // Retourne false si le texte n'est pas un nombre valide.
    public static bool EssayerLireDecimal(string texte, out decimal valeur)
    {
        string propre = texte.Trim().Replace(',', '.');
        return decimal.TryParse(propre, NumberStyles.Number, CultureInfo.InvariantCulture, out valeur);
    }

    // ---- Conversion du taux de prise en charge ----
    // Dans la base, on stocke le taux sous forme de fraction (0.70 = 70 %).
    // Si ta classe Assurance utilise plutôt 70 (pourcentage), change SEULEMENT ces 2 lignes :
    public static decimal PourcentVersTaux(decimal pourcent) { return pourcent / 100m; }
    public static decimal TauxVersPourcent(decimal taux) { return taux * 100m; }
}

// Petite classe pour remplir facilement les ComboBox (identifiant + texte affiché).
public class ElementListe
{
    public int Id { get; set; }
    public string Code { get; set; } = "";   // utilisé pour les clés texte (code-barres)
    public string Texte { get; set; } = "";
}
