using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRH_Examen.Models
{
    [Table("employe")]
    public class Employe
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("matricule")]
        [Index(IsUnique = true)]
        public string Matricule { get; set; }

        [Required]
        [Column("nom")]
        public string Nom { get; set; }

        [Required]
        [Column("prenom")]
        public string Prenom { get; set; }

        [Required]
        [EmailAddress]
        [Column("email")]
        [Index]
        public string Email { get; set; }

        [Required]
        [Column("date_naissance")]
        public DateTime DateNaissance { get; set; }

        [Required]
        [Column("genre")]
        public string Genre { get; set; }

        [Column("departement_id")]
        public int DepartementId { get; set; }

        [Column("poste_id")]
        public int PosteId { get; set; }

        // Navigation properties
        [ForeignKey("DepartementId")]
        public Departement Departement { get; set; }

        [ForeignKey("PosteId")]
        public Poste Poste { get; set; }

        public ICollection<Contrat> Contrats { get; set; }
        public ICollection<Evaluation> Evaluations { get; set; }
        public ICollection<Conge> Conges { get; set; }
    }
}