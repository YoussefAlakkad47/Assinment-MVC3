using Assinment_MVC3.Models;

namespace Assinment_MVC3.Repositories
{
    public interface IPlanRepository
    {
        Task<List<Plan>> GetAllAsync();

        Task<Plan?> GetByIdAsync(int id);

        Task<bool> HasActiveOrUpcomingMembershipAsync(int planId);

        void Update(Plan plan);

        Task SaveChangesAsync();
    }
}
