using System.ComponentModel.DataAnnotations;
using GRH_Examen.Models;

namespace GRH_Examen.ViewModels
{
    public class EmployeViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Matricule { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        public string Prenom { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }

        [Required]
        public string Genre { get; set; }

        [Required]
        public int DepartementId { get; set; }

        public string DepartementNom { get; set; }

        [Required]
        public int PosteId { get; set; }

        public string PosteIntitule { get; set; }

        public string ContratStatut { get; set; }

        public static EmployeViewModel FromEntity(Employe employe)
        {
            return new EmployeViewModel
            {
                Id = employe.Id,
                Matricule = employe.Matricule,
                Nom = employe.Nom,
                Prenom = employe.Prenom,
                Email = employe.Email,
                DateNaissance = employe.DateNaissance,
                Genre = employe.Genre,
                DepartementId = employe.DepartementId,
                DepartementNom = employe.Departement?.Nom,
                PosteId = employe.PosteId,
                PosteIntitule = employe.Poste?.Intitule,
                ContratStatut = employe.Contrats?.Any(c => c.DateFin == null || c.DateFin > DateTime.Now) == true ? "Actif" : "Inactif"
            };
        }

        public Employe ToEntity()
        {
            return new Employe
            {
                Id = Id,
                Matricule = Matricule,
                Nom = Nom,
                Prenom = Prenom,
                Email = Email,
                DateNaissance = DateNaissance,
                Genre = Genre,
                DepartementId = DepartementId,
                PosteId = PosteId
            };
        }
    }
}