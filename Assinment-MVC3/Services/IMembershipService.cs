using Assinment_MVC3.Models;

namespace Assinment_MVC3.Services
{
    public interface IMembershipService
    {
        Task<IReadOnlyList<MembershipRowViewModel>> GetAllAsync();

        Task<IReadOnlyList<LookupItem>> GetAvailableMembersAsync();

        Task<IReadOnlyList<LookupItem>> GetActivePlansAsync();

        Task<MembershipCommandResult> CreateAsync(CreateMembershipViewModel model);

        Task<MembershipCommandResult> CancelAsync(int id);
    }
}
