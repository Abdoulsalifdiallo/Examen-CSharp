using GRH_Examen.Models;

namespace GRH_Examen.Repositories
{
    public interface IContratRepository : IRepository<Contrat>
    {
        Task<IEnumerable<Contrat>> GetByEmployeAsync(int employeId);
        Task<Contrat> GetActifByEmployeAsync(int employeId);
    }

    public class ContratRepository : Repository<Contrat>, IContratRepository
    {
        public ContratRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Contrat>> GetByEmployeAsync(int employeId)
        {
            return await _context.Contrats.Where(c => c.EmployeId == employeId).ToListAsync();
        }

        public async Task<Contrat> GetActifByEmployeAsync(int employeId)
        {
            return await _context.Contrats
                .Where(c => c.EmployeId == employeId && (c.DateFin == null || c.DateFin > DateTime.Now))
                .OrderByDescending(c => c.DateDebut)
                .FirstOrDefaultAsync();
        }
    }
}