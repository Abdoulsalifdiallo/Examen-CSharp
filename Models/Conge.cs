using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRH_Examen.Models
{
    [Table("conge")]
    public class Conge
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("type_conge")]
        public TypeConge TypeConge { get; set; }

        [Required]
        [Column("date_debut")]
        public DateTime DateDebut { get; set; }

        [Required]
        [Column("date_fin")]
        public DateTime DateFin { get; set; }

        [Required]
        [Column("statut")]
        public StatutConge Statut { get; set; }

        [Column("motif")]
        public string Motif { get; set; }

        [Column("employe_id")]
        public int EmployeId { get; set; }

        // Navigation property
        [ForeignKey("EmployeId")]
        public Employe Employe { get; set; }
    }
}