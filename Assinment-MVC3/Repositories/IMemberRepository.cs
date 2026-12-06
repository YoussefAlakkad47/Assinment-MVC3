using Assinment_MVC3.Models;

namespace Assinment_MVC3.Repositories
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetDetailsAsync(int id);

        Task<bool> EmailExistsAsync(string email, int? excludeId = null);

        Task<bool> PhoneExistsAsync(string phone, int? excludeId = null);

        Task<bool> HasActiveMembershipAsync(int memberId);
    }
}
