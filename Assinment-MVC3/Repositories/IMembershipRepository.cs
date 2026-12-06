using Assinment_MVC3.Models;

namespace Assinment_MVC3.Repositories
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllWithDetailsAsync();

        Task<Membership?> GetTrackedAsync(int id);

        Task<DateTime?> GetLatestOpenEndAsync(int memberId);

        Task<List<int>> GetMemberIdsWithOpenMembershipAsync();
    }
}
