using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRH_Examen.Models
{
    [Table("evaluation")]
    public class Evaluation
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("periode")]
        public string Periode { get; set; }

        [Required]
        [Range(0, 20)]
        [Column("note")]
        public decimal Note { get; set; }

        [Column("commentaire")]
        public string Commentaire { get; set; }

        [Required]
        [Column("date_evaluation")]
        public DateTime DateEvaluation { get; set; }

        [Column("employe_id")]
        public int EmployeId { get; set; }

        // Navigation property
        [ForeignKey("EmployeId")]
        public Employe Employe { get; set; }
    }
}