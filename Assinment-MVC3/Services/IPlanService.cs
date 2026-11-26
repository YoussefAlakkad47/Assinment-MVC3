using Assinment_MVC3.Models;

namespace Assinment_MVC3.Services
{
    public interface IPlanService
    {
        Task<IReadOnlyList<Plan>> GetAllAsync();

        Task<PlanEditResult> GetForEditAsync(int id);

        Task<PlanCommandResult> UpdateAsync(int id, UpdatePlanViewModel model);

        Task<PlanCommandResult> ToggleStatusAsync(int id);
    }
}
