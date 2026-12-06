using Assinment_MVC3.Models;

namespace Assinment_MVC3.Repositories
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        Task<Trainer?> GetReadOnlyAsync(int id);

        Task<bool> EmailExistsAsync(string email, int? excludeId = null);

        Task<bool> PhoneExistsAsync(string phone, int? excludeId = null);

        Task<bool> HasSessionsAsync(int trainerId);
    }
}
