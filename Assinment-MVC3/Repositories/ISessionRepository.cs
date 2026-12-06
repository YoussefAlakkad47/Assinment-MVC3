using Assinment_MVC3.Models;

namespace Assinment_MVC3.Repositories
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<List<Session>> GetAllWithTrainerAsync();

        Task<Session?> GetWithTrainerAsync(int id);

        Task<bool> HasOverlapAsync(int trainerId, DateTime start, DateTime end, int? excludeId);
    }
}
