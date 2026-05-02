using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRH_Examen.Models
{
    [Table("departement")]
    public class Departement
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        [Column("nom")]
        public string Nom { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 3)]
        [Column("code")]
        [Index(IsUnique = true)]
        public string Code { get; set; }

        [Required]
        [Column("budget")]
        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }

        // Navigation properties
        public ICollection<Poste> Postes { get; set; }
        public ICollection<Employe> Employes { get; set; }
    }
}