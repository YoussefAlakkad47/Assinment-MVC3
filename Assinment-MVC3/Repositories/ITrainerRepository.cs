using Assinment_MVC3.Models;

namespace Assinment_MVC3.Repositories
{
    public interface ITrainerRepository
    {
        Task<List<Trainer>> GetAllAsync();

        Task<Trainer?> GetByIdAsync(int id);

        Task<Trainer?> GetReadOnlyAsync(int id);

        Task<bool> EmailExistsAsync(string email, int? excludeId = null);

        Task<bool> PhoneExistsAsync(string phone, int? excludeId = null);

        Task<bool> HasSessionsAsync(int trainerId);

        void Add(Trainer trainer);

        void Remove(Trainer trainer);

        Task SaveChangesAsync();
    }
}
