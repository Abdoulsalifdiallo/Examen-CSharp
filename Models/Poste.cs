using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRH_Examen.Models
{
    [Table("poste")]
    public class Poste
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("intitule")]
        public string Intitule { get; set; }

        [Required]
        [Range(1, 5)]
        [Column("niveau_hierarchique")]
        public int NiveauHierarchique { get; set; }

        [Required]
        [Column("salaire_min")]
        [Range(0, double.MaxValue)]
        public decimal SalaireMin { get; set; }

        [Required]
        [Column("salaire_max")]
        [Range(0, double.MaxValue)]
        public decimal SalaireMax { get; set; }

        [Column("departement_id")]
        public int DepartementId { get; set; }

        // Navigation properties
        [ForeignKey("DepartementId")]
        public Departement Departement { get; set; }
        public ICollection<Employe> Employes { get; set; }
        public ICollection<Contrat> Contrats { get; set; }
    }
}