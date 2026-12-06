using Assinment_MVC3.Models;

namespace Assinment_MVC3.Services
{
    public interface IMemberService
    {
        Task<IReadOnlyList<MemberViewModel>> GetAllAsync();

        Task<MemberDetailsViewModel?> GetDetailsAsync(int id);

        Task<UpdateMemberViewModel?> GetForEditAsync(int id);

        Task<DeleteMemberViewModel?> GetForDeleteAsync(int id);

        Task<MemberCommandResult> CreateAsync(CreateMemberViewModel model);

        Task<MemberCommandResult> UpdateAsync(int id, UpdateMemberViewModel model);

        Task<MemberCommandResult> DeleteAsync(int id);
    }
}
