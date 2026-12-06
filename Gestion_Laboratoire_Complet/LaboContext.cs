using System.Reflection.Emit;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace GestionLaboratoire;

public class LaboContext : DbContext
{
    // ----- Tables des utilisateurs (héritage) -----
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<Secretaire> Secretaires { get; set; }
    public DbSet<TechnicienLabo> TechniciensLabo { get; set; }
    public DbSet<Comptable> Comptables { get; set; }
    public DbSet<Administrateur> Administrateurs { get; set; }

    // ----- Autres tables -----
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Medecin> Medecins { get; set; }
    public DbSet<Echantillon> Echantillons { get; set; }
    public DbSet<Analyse> Analyses { get; set; }
    public DbSet<Assurance> Assurances { get; set; }
    public DbSet<Facture> Factures { get; set; }
    public DbSet<Paiement> Paiements { get; set; }

    // Configure SQLite : le fichier laboratoire.db est placé à la racine du projet
    // (aucun chemin absolu, donc l'application marche sur n'importe quel PC)
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string dir = AppContext.BaseDirectory;
            string? dossierProjet = null;

            // On remonte dans les dossiers parents jusqu'à trouver le fichier .csproj
            for (int i = 0; i < 5; i++)
            {
                var parent = Directory.GetParent(dir);
                if (parent == null) break;
                dir = parent.FullName;

                if (Directory.GetFiles(dir, "*.csproj").Length > 0)
                {
                    dossierProjet = dir;
                    break;
                }
            }

            string cheminDb = Path.Combine(dossierProjet ?? AppContext.BaseDirectory, "laboratoire.db");
            optionsBuilder.UseSqlite($"Data Source={cheminDb}");
        }
    }

    // Règles des relations entre les tables
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Supprimer une assurance : les patients gardent leur fiche (assurance = null)
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.assurance)
            .WithMany()
            .HasForeignKey(p => p.idAssurance)
            .OnDelete(DeleteBehavior.SetNull);

        // Un patient qui a des analyses ne peut pas être supprimé
        modelBuilder.Entity<Analyse>()
            .HasOne(a => a.patient)
            .WithMany(p => p.analyses)
            .OnDelete(DeleteBehavior.Restrict);

        // Supprimer un médecin / échantillon / facture : l'analyse reste (lien = null)
        modelBuilder.Entity<Analyse>()
            .HasOne(a => a.medecin)
            .WithMany(m => m.analysesPrescrites)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Analyse>()
            .HasOne(a => a.echantillon)
            .WithMany(e => e.analyses)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Analyse>()
            .HasOne(a => a.facture)
            .WithMany(f => f.analyses)
            .OnDelete(DeleteBehavior.SetNull);
    }
}