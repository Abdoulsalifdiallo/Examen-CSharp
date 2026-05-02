using GRH_Examen.Models;

namespace GRH_Examen.Repositories
{
    public interface IEmployeRepository : IRepository<Employe>
    {
        Task<Employe> GetByMatriculeAsync(string matricule);
        Task<IEnumerable<Employe>> GetByDepartementAsync(int departementId);
        Task<Contrat> GetContratActifAsync(int employeId);
    }

    public class EmployeRepository : Repository<Employe>, IEmployeRepository
    {
        public EmployeRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Employe> GetByMatriculeAsync(string matricule)
        {
            return await _context.Employes.FirstOrDefaultAsync(e => e.Matricule == matricule);
        }

        public async Task<IEnumerable<Employe>> GetByDepartementAsync(int departementId)
        {
            return await _context.Employes.Where(e => e.DepartementId == departementId).ToListAsync();
        }

        public async Task<Contrat> GetContratActifAsync(int employeId)
        {
            return await _context.Contrats
                .Where(c => c.EmployeId == employeId && (c.DateFin == null || c.DateFin > DateTime.Now))
                .OrderByDescending(c => c.DateDebut)
                .FirstOrDefaultAsync();
        }
    }
}