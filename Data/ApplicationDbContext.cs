using Microsoft.EntityFrameworkCore;
using GRH_Examen.Models;

namespace GRH_Examen.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Departement> Departements { get; set; }
        public DbSet<Poste> Postes { get; set; }
        public DbSet<Employe> Employes { get; set; }
        public DbSet<Contrat> Contrats { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<Conge> Conges { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Snake case naming convention
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.GetTableName().ToSnakeCase());
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.GetColumnName().ToSnakeCase());
                }
            }

            // Relations
            modelBuilder.Entity<Poste>()
                .HasOne(p => p.Departement)
                .WithMany(d => d.Postes)
                .HasForeignKey(p => p.DepartementId);

            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Departement)
                .WithMany(d => d.Employes)
                .HasForeignKey(e => e.DepartementId);

            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Poste)
                .WithMany(p => p.Employes)
                .HasForeignKey(e => e.PosteId);

            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Employe)
                .WithMany(e => e.Contrats)
                .HasForeignKey(c => c.EmployeId);

            modelBuilder.Entity<Contrat>()
                .HasOne(c => c.Poste)
                .WithMany(p => p.Contrats)
                .HasForeignKey(c => c.PosteId);

            modelBuilder.Entity<Evaluation>()
                .HasOne(ev => ev.Employe)
                .WithMany(e => e.Evaluations)
                .HasForeignKey(ev => ev.EmployeId);

            modelBuilder.Entity<Conge>()
                .HasOne(co => co.Employe)
                .WithMany(e => e.Conges)
                .HasForeignKey(co => co.EmployeId);

            // Indexes
            modelBuilder.Entity<Departement>()
                .HasIndex(d => d.Code)
                .IsUnique();

            modelBuilder.Entity<Employe>()
                .HasIndex(e => e.Matricule)
                .IsUnique();

            modelBuilder.Entity<Employe>()
                .HasIndex(e => e.Email);

            // Seed data
            modelBuilder.Entity<Departement>().HasData(
                new Departement { Id = 1, Nom = "Informatique", Code = "INFO", Budget = 100000 },
                new Departement { Id = 2, Nom = "Ressources Humaines", Code = "RH", Budget = 50000 },
                new Departement { Id = 3, Nom = "Finance", Code = "FIN", Budget = 75000 }
            );

            modelBuilder.Entity<Poste>().HasData(
                new Poste { Id = 1, Intitule = "Développeur", NiveauHierarchique = 2, SalaireMin = 30000, SalaireMax = 50000, DepartementId = 1 },
                new Poste { Id = 2, Intitule = "Chef de Projet", NiveauHierarchique = 3, SalaireMin = 40000, SalaireMax = 60000, DepartementId = 1 },
                new Poste { Id = 3, Intitule = "RH Manager", NiveauHierarchique = 4, SalaireMin = 35000, SalaireMax = 55000, DepartementId = 2 },
                new Poste { Id = 4, Intitule = "Comptable", NiveauHierarchique = 2, SalaireMin = 25000, SalaireMax = 40000, DepartementId = 3 },
                new Poste { Id = 5, Intitule = "Analyste", NiveauHierarchique = 3, SalaireMin = 35000, SalaireMax = 50000, DepartementId = 3 }
            );

            // Seed 10 employés
            modelBuilder.Entity<Employe>().HasData(
                new Employe { Id = 1, Matricule = "EMP001", Nom = "Dupont", Prenom = "Jean", Email = "jean.dupont@example.com", DateNaissance = new DateTime(1990, 1, 1), Genre = "M", DepartementId = 1, PosteId = 1 },
                new Employe { Id = 2, Matricule = "EMP002", Nom = "Martin", Prenom = "Marie", Email = "marie.martin@example.com", DateNaissance = new DateTime(1985, 5, 15), Genre = "F", DepartementId = 1, PosteId = 2 },
                new Employe { Id = 3, Matricule = "EMP003", Nom = "Durand", Prenom = "Pierre", Email = "pierre.durand@example.com", DateNaissance = new DateTime(1992, 3, 20), Genre = "M", DepartementId = 2, PosteId = 3 },
                new Employe { Id = 4, Matricule = "EMP004", Nom = "Leroy", Prenom = "Sophie", Email = "sophie.leroy@example.com", DateNaissance = new DateTime(1988, 7, 10), Genre = "F", DepartementId = 3, PosteId = 4 },
                new Employe { Id = 5, Matricule = "EMP005", Nom = "Moreau", Prenom = "Luc", Email = "luc.moreau@example.com", DateNaissance = new DateTime(1995, 9, 5), Genre = "M", DepartementId = 3, PosteId = 5 },
                new Employe { Id = 6, Matricule = "EMP006", Nom = "Simon", Prenom = "Alice", Email = "alice.simon@example.com", DateNaissance = new DateTime(1991, 11, 12), Genre = "F", DepartementId = 1, PosteId = 1 },
                new Employe { Id = 7, Matricule = "EMP007", Nom = "Michel", Prenom = "Paul", Email = "paul.michel@example.com", DateNaissance = new DateTime(1987, 2, 28), Genre = "M", DepartementId = 2, PosteId = 3 },
                new Employe { Id = 8, Matricule = "EMP008", Nom = "Thomas", Prenom = "Emma", Email = "emma.thomas@example.com", DateNaissance = new DateTime(1993, 6, 18), Genre = "F", DepartementId = 3, PosteId = 4 },
                new Employe { Id = 9, Matricule = "EMP009", Nom = "Robert", Prenom = "Hugo", Email = "hugo.robert@example.com", DateNaissance = new DateTime(1989, 4, 22), Genre = "M", DepartementId = 1, PosteId = 2 },
                new Employe { Id = 10, Matricule = "EMP010", Nom = "Petit", Prenom = "Chloé", Email = "chloe.petit@example.com", DateNaissance = new DateTime(1994, 8, 30), Genre = "F", DepartementId = 2, PosteId = 3 }
            );
        }
    }

    public static class StringExtensions
    {
        public static string ToSnakeCase(this string str)
        {
            return string.Concat(str.Select((x, i) => i > 0 && char.IsUpper(x) ? "_" + x.ToString() : x.ToString())).ToLower();
        }
    }
}