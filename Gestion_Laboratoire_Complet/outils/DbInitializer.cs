using Microsoft.EntityFrameworkCore;

namespace GestionLaboratoire;

public static class DbInitializer
{
    public static void Initialiser()
    {
        using var db = new LaboContext();

        // 1) Crée / met à jour la base
        db.Database.Migrate();

        // 2) Données de démonstration
        CreerUtilisateurs(db);
        CreerAssurances(db);
        CreerMedecins(db);
        CreerPatients(db);
        CreerEchantillons(db);
        CreerAnalyses(db);
        CreerFactureDemo(db);
    }

    // ---------------- UTILISATEURS (mot de passe : 1234) ----------------
    private static void CreerUtilisateurs(LaboContext db)
    {
        if (!db.Utilisateurs.Any(u => u.login == "admin"))
        {
            var admin = new Administrateur { nom = "Ben Ali", prenom = "Admin", matricule = "ADM001", login = "admin" };
            admin.definirMotDePasse("1234");
            db.Utilisateurs.Add(admin);
        }

        if (!db.Utilisateurs.Any(u => u.login == "sec"))
        {
            var sec = new Secretaire { nom = "Trabelsi", prenom = "Salma", matricule = "SEC001", login = "sec" };
            sec.definirMotDePasse("1234");
            db.Utilisateurs.Add(sec);
        }

        if (!db.Utilisateurs.Any(u => u.login == "tech"))
        {
            var tech = new TechnicienLabo { nom = "Gharbi", prenom = "Karim", matricule = "TEC001", login = "tech", specialite = "Hématologie" };
            tech.definirMotDePasse("1234");
            db.Utilisateurs.Add(tech);
        }

        if (!db.Utilisateurs.Any(u => u.login == "compta"))
        {
            var compta = new Comptable { nom = "Mansouri", prenom = "Nadia", matricule = "CPT001", login = "compta" };
            compta.definirMotDePasse("1234");
            db.Utilisateurs.Add(compta);
        }

        if (!db.Utilisateurs.Any(u => u.login == "medecin"))
        {
            var med = new Secretaire { nom = "Hammami", prenom = "Dr", matricule = "MED001", login = "medecin" };
            med.definirMotDePasse("1234");
            db.Utilisateurs.Add(med);
        }

        db.SaveChanges();
    }

    // ---------------- ASSURANCES : CNAM 70 %, Maghrebia 80 % ----------------
    private static void CreerAssurances(LaboContext db)
    {
        var cnam = db.Assurances.FirstOrDefault(a => a.nomAssurance == "CNAM");
        if (cnam == null)
        {
            db.Assurances.Add(new Assurance { nomAssurance = "CNAM", tauxPriseEnCharge = Outils.PourcentVersTaux(70m) });
        }
        else if (cnam.tauxPriseEnCharge <= 0)
        {
            cnam.tauxPriseEnCharge = Outils.PourcentVersTaux(70m); // l'ancienne base avait un taux de 0
        }

        if (!db.Assurances.Any(a => a.nomAssurance == "Maghrebia"))
        {
            db.Assurances.Add(new Assurance { nomAssurance = "Maghrebia", tauxPriseEnCharge = Outils.PourcentVersTaux(80m) });
        }

        db.SaveChanges();
    }

    // ---------------- MÉDECINS ----------------
    private static void CreerMedecins(LaboContext db)
    {
        if (db.Medecins.Any()) return;

        db.Medecins.Add(new Medecin { nom = "Dr Hammami", specialite = "Cardiologie" });
        db.Medecins.Add(new Medecin { nom = "Dr Bouazizi", specialite = "Médecine générale" });
        db.Medecins.Add(new Medecin { nom = "Dr Jebali", specialite = "Endocrinologie" });

        db.SaveChanges();
    }

    // ---------------- PATIENTS (ceux qui existent déjà sont conservés) ----------------
    private static void CreerPatients(LaboContext db)
    {
        var cnam = db.Assurances.FirstOrDefault(a => a.nomAssurance == "CNAM");
        var maghrebia = db.Assurances.FirstOrDefault(a => a.nomAssurance == "Maghrebia");

        AjouterPatientSiAbsent(db, "Bouzid", "Ahmed", "98123456", cnam?.idAssurance);
        AjouterPatientSiAbsent(db, "Khelifi", "Mariem", "22456789", maghrebia?.idAssurance);
        AjouterPatientSiAbsent(db, "Saidi", "Youssef", "55987654", null);

        db.SaveChanges();
    }

    private static void AjouterPatientSiAbsent(LaboContext db, string nom, string prenom, string tel, int? idAssurance)
    {
        if (db.Patients.Any(p => p.nom == nom && p.prenom == prenom)) return;

        db.Patients.Add(new Patient { nom = nom, prenom = prenom, telephone = tel, idAssurance = idAssurance });
    }

    // ---------------- ÉCHANTILLONS ----------------
    private static void CreerEchantillons(LaboContext db)
    {
        if (db.Echantillons.Any()) return;

        db.Echantillons.Add(new Echantillon { codeBarres = "ECH-0001", typeEchantillon = "Sang", dateReception = DateTime.Now, statut = "Reçu" });
        db.Echantillons.Add(new Echantillon { codeBarres = "ECH-0002", typeEchantillon = "Urine", dateReception = DateTime.Now, statut = "Reçu" });
        db.Echantillons.Add(new Echantillon { codeBarres = "ECH-0003", typeEchantillon = "Sang", dateReception = DateTime.Now, statut = "Reçu" });

        db.SaveChanges();
    }

    // ---------------- ANALYSES (seulement si la table est vide) ----------------
    private static void CreerAnalyses(LaboContext db)
    {
        if (db.Analyses.Any()) return;

        var patients = db.Patients.OrderBy(p => p.idPatient).ToList();
        var medecins = db.Medecins.OrderBy(m => m.idMedecin).ToList();
        var echantillons = db.Echantillons.OrderBy(e => e.codeBarres).ToList();
        if (patients.Count == 0 || medecins.Count == 0) return;

        // Analyse 1 : en attente
        var a1 = new Analyse
        {
            libelle = "NFS (Numération Formule Sanguine)",
            tarif = 25.0m,
            dateDemande = DateTime.Now,
            patient = patients[0],
            medecin = medecins[0],
            echantillon = echantillons.Count > 0 ? echantillons[0] : null
        };
        a1.changerStatut("En attente");

        // Analyse 2 : en cours
        var a2 = new Analyse
        {
            libelle = "Glycémie à jeun",
            tarif = 10.5m,
            dateDemande = DateTime.Now,
            patient = patients[patients.Count > 1 ? 1 : 0],
            medecin = medecins[medecins.Count > 1 ? 1 : 0],
            echantillon = echantillons.Count > 1 ? echantillons[1] : null
        };
        a2.changerStatut("En cours");

        // Analyse 3 : résultat saisi puis validée (on utilise les méthodes métier)
        var a3 = new Analyse
        {
            libelle = "Bilan lipidique",
            tarif = 40.0m,
            dateDemande = DateTime.Now,
            patient = patients[0],
            medecin = medecins[medecins.Count > 2 ? 2 : 0],
            echantillon = echantillons.Count > 2 ? echantillons[2] : null
        };
        a3.changerStatut("En attente");
        a3.enregistrerResultat("Cholestérol total : 1.9 g/L", "Manuel");
        a3.valider();

        db.Analyses.Add(a1);
        db.Analyses.Add(a2);
        db.Analyses.Add(a3);
        db.SaveChanges();
    }

    // ---------------- FACTURE DE DÉMONSTRATION (1 facture impayée) ----------------
    private static void CreerFactureDemo(LaboContext db)
    {
        if (db.Factures.Any()) return;

        // On facture la première analyse non facturée trouvée
        var analyse = db.Analyses
            .Include(a => a.patient)
            .FirstOrDefault(a => a.patient != null && a.facture == null);
        if (analyse == null || analyse.patient == null) return;

        var assurance = db.Assurances.FirstOrDefault(a => a.idAssurance == analyse.patient.idAssurance);

        var facture = new Facture
        {
            dateFacture = DateTime.Now,
            assurance = assurance,
            statut = "Impayée"
        };
        facture.analyses.Add(analyse);
        facture.calculerMontants();

        db.Factures.Add(facture);
        db.SaveChanges();
    }
}