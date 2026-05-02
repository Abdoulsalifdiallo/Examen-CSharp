using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRH_Examen.Models
{
    [Table("contrat")]
    public class Contrat
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("type_contrat")]
        public TypeContrat TypeContrat { get; set; }

        [Required]
        [Column("date_debut")]
        public DateTime DateDebut { get; set; }

        [Column("date_fin")]
        public DateTime? DateFin { get; set; }

        [Required]
        [Column("salaire_base")]
        [Range(0, double.MaxValue)]
        public decimal SalaireBase { get; set; }

        [Required]
        [Column("periode_essai")]
        public bool PeriodeEssai { get; set; }

        [Column("employe_id")]
        public int EmployeId { get; set; }

        [Column("poste_id")]
        public int PosteId { get; set; }

        // Navigation properties
        [ForeignKey("EmployeId")]
        public Employe Employe { get; set; }

        [ForeignKey("PosteId")]
        public Poste Poste { get; set; }
    }
}