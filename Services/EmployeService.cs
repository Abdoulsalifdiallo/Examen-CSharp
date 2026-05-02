using GRH_Examen.Models;
using GRH_Examen.Repositories;

namespace GRH_Examen.Services
{
    public interface IEmployeService
    {
        Task<ServiceResult<Employe>> CreateEmployeAsync(Employe employe);
        Task<ServiceResult<Employe>> UpdateEmployeAsync(Employe employe);
        Task<ServiceResult<bool>> DeleteEmployeAsync(int id);
        Task<ServiceResult<Contrat>> AjouterContratAsync(int employeId, Contrat contrat);
        Task<ServiceResult<bool>> TransfertEmployeAsync(int employeId, int nouveauDepartementId, int nouveauPosteId, decimal nouveauSalaire);
        Task<IEnumerable<Employe>> GetAllEmployesAsync();
        Task<Employe> GetEmployeByIdAsync(int id);
    }

    public class EmployeService : IEmployeService
    {
        private readonly IEmployeRepository _employeRepository;
        private readonly IContratRepository _contratRepository;
        private readonly ApplicationDbContext _context;

        public EmployeService(IEmployeRepository employeRepository, IContratRepository contratRepository, ApplicationDbContext context)
        {
            _employeRepository = employeRepository;
            _contratRepository = contratRepository;
            _context = context;
        }

        public async Task<ServiceResult<Employe>> CreateEmployeAsync(Employe employe)
        {
            try
            {
                // RG05: Un employé doit avoir au moins 18 ans
                if ((DateTime.Now.Year - employe.DateNaissance.Year) < 18)
                    return ServiceResult<Employe>.ErrorResult("L'employé doit avoir au moins 18 ans.");

                // Vérifier unicité matricule et email
                var existingMatricule = await _employeRepository.FindAsync(e => e.Matricule == employe.Matricule);
                if (existingMatricule.Any())
                    return ServiceResult<Employe>.ErrorResult("Le matricule existe déjà.");

                var existingEmail = await _employeRepository.FindAsync(e => e.Email == employe.Email);
                if (existingEmail.Any())
                    return ServiceResult<Employe>.ErrorResult("L'email existe déjà.");

                await _employeRepository.AddAsync(employe);
                return ServiceResult<Employe>.SuccessResult(employe);
            }
            catch (Exception ex)
            {
                return ServiceResult<Employe>.ErrorResult($"Erreur lors de la création: {ex.Message}");
            }
        }

        public async Task<ServiceResult<Employe>> UpdateEmployeAsync(Employe employe)
        {
            try
            {
                var existing = await _employeRepository.GetByIdAsync(employe.Id);
                if (existing == null)
                    return ServiceResult<Employe>.ErrorResult("Employé non trouvé.");

                // Vérifier unicité email si changé
                if (existing.Email != employe.Email)
                {
                    var existingEmail = await _employeRepository.FindAsync(e => e.Email == employe.Email && e.Id != employe.Id);
                    if (existingEmail.Any())
                        return ServiceResult<Employe>.ErrorResult("L'email existe déjà.");
                }

                await _employeRepository.UpdateAsync(employe);
                return ServiceResult<Employe>.SuccessResult(employe);
            }
            catch (Exception ex)
            {
                return ServiceResult<Employe>.ErrorResult($"Erreur lors de la mise à jour: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> DeleteEmployeAsync(int id)
        {
            try
            {
                var employe = await _employeRepository.GetByIdAsync(id);
                if (employe == null)
                    return ServiceResult<bool>.ErrorResult("Employé non trouvé.");

                // RG03: Un employé ne peut être supprimé s'il a un contrat CDI actif ou des congés en attente
                var contratActif = await _employeRepository.GetContratActifAsync(id);
                if (contratActif != null && contratActif.TypeContrat == TypeContrat.CDI)
                    return ServiceResult<bool>.ErrorResult("Impossible de supprimer un employé avec un contrat CDI actif.");

                var congesEnAttente = await _context.Conges.Where(c => c.EmployeId == id && c.Statut == StatutConge.EnAttente).ToListAsync();
                if (congesEnAttente.Any())
                    return ServiceResult<bool>.ErrorResult("Impossible de supprimer un employé avec des congés en attente.");

                await _employeRepository.DeleteAsync(employe);
                return ServiceResult<bool>.SuccessResult(true);
            }
            catch (Exception ex)
            {
                return ServiceResult<bool>.ErrorResult($"Erreur lors de la suppression: {ex.Message}");
            }
        }

        public async Task<ServiceResult<Contrat>> AjouterContratAsync(int employeId, Contrat contrat)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var employe = await _employeRepository.GetByIdAsync(employeId);
                if (employe == null)
                    return ServiceResult<Contrat>.ErrorResult("Employé non trouvé.");

                // RG01: Un employé ne peut avoir qu'un seul contrat actif simultanément
                var contratActif = await _employeRepository.GetContratActifAsync(employeId);
                if (contratActif != null)
                    return ServiceResult<Contrat>.ErrorResult("L'employé a déjà un contrat actif.");

                // RG02: Le salaire doit être entre SalaireMin et SalaireMax du poste
                var poste = await _context.Postes.FindAsync(contrat.PosteId);
                if (poste == null)
                    return ServiceResult<Contrat>.ErrorResult("Poste non trouvé.");

                if (contrat.SalaireBase < poste.SalaireMin || contrat.SalaireBase > poste.SalaireMax)
                    return ServiceResult<Contrat>.ErrorResult($"Le salaire doit être entre {poste.SalaireMin} et {poste.SalaireMax}.");

                contrat.EmployeId = employeId;
                await _contratRepository.AddAsync(contrat);

                await transaction.CommitAsync();
                return ServiceResult<Contrat>.SuccessResult(contrat);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ServiceResult<Contrat>.ErrorResult($"Erreur lors de l'ajout du contrat: {ex.Message}");
            }
        }

        public async Task<ServiceResult<bool>> TransfertEmployeAsync(int employeId, int nouveauDepartementId, int nouveauPosteId, decimal nouveauSalaire)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var employe = await _employeRepository.GetByIdAsync(employeId);
                if (employe == null)
                    return ServiceResult<bool>.ErrorResult("Employé non trouvé.");

                var contratActif = await _employeRepository.GetContratActifAsync(employeId);
                if (contratActif == null)
                    return ServiceResult<bool>.ErrorResult("Aucun contrat actif trouvé.");

                // Clôturer l'ancien contrat
                contratActif.DateFin = DateTime.Now;
                await _contratRepository.UpdateAsync(contratActif);

                // Créer un nouveau contrat
                var nouveauContrat = new Contrat
                {
                    EmployeId = employeId,
                    PosteId = nouveauPosteId,
                    TypeContrat = contratActif.TypeContrat,
                    DateDebut = DateTime.Now,
                    DateFin = contratActif.DateFin,
                    SalaireBase = nouveauSalaire,
                    PeriodeEssai = false
                };

                // Vérifier salaire
                var nouveauPoste = await _context.Postes.FindAsync(nouveauPosteId);
                if (nouveauPoste == null)
                    return ServiceResult<bool>.ErrorResult("Nouveau poste non trouvé.");

                if (nouveauSalaire < nouveauPoste.SalaireMin || nouveauSalaire > nouveauPoste.SalaireMax)
                    return ServiceResult<bool>.ErrorResult($"Le salaire doit être entre {nouveauPoste.SalaireMin} et {nouveauPoste.SalaireMax}.");

                // Vérifier budget du nouveau département
                var nouveauDepartement = await _context.Departements.FindAsync(nouveauDepartementId);
                if (nouveauDepartement == null)
                    return ServiceResult<bool>.ErrorResult("Nouveau département non trouvé.");

                var salairesActifs = await _context.Contrats
                    .Where(c => c.Poste.DepartementId == nouveauDepartementId && (c.DateFin == null || c.DateFin > DateTime.Now))
                    .SumAsync(c => c.SalaireBase);

                if (salairesActifs + nouveauSalaire > nouveauDepartement.Budget)
                    return ServiceResult<bool>.ErrorResult("Le budget du département ne permet pas ce transfert.");

                employe.DepartementId = nouveauDepartementId;
                employe.PosteId = nouveauPosteId;
                await _employeRepository.UpdateAsync(employe);

                await _contratRepository.AddAsync(nouveauContrat);

                await transaction.CommitAsync();
                return ServiceResult<bool>.SuccessResult(true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return ServiceResult<bool>.ErrorResult($"Erreur lors du transfert: {ex.Message}");
            }
        }

        public async Task<IEnumerable<Employe>> GetAllEmployesAsync()
        {
            return await _employeRepository.GetAllAsync();
        }

        public async Task<Employe> GetEmployeByIdAsync(int id)
        {
            return await _employeRepository.GetByIdAsync(id);
        }
    }
}