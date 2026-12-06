using Assinment_MVC3.Models;

namespace Assinment_MVC3.Services
{
    public interface ISessionService
    {
        Task<IReadOnlyList<SessionItemViewModel>> GetAllAsync();

        Task<SessionItemViewModel?> GetDetailsAsync(int id);

        Task<SessionFormViewModel?> GetForEditAsync(int id);

        Task<SessionCommandResult> CreateAsync(SessionFormViewModel model);

        Task<SessionCommandResult> UpdateAsync(int id, SessionFormViewModel model);

        Task<SessionCommandResult> DeleteAsync(int id);
    }
}
