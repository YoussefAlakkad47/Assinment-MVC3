using Assinment_MVC3.Models;

namespace Assinment_MVC3.Repositories
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<bool> HasActiveOrUpcomingMembershipAsync(int planId);
    }
}
