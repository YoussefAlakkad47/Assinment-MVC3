using Assinment_MVC3.Models;
using Assinment_MVC3.Repositories;

namespace Assinment_MVC3.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _plans;

        public PlanService(IPlanRepository plans)
        {
            _plans = plans;
        }

        public async Task<IReadOnlyList<Plan>> GetAllAsync()
        {
            return await _plans.GetAllAsync();
        }

        public async Task<PlanEditResult> GetForEditAsync(int id)
        {
            var plan = await _plans.GetByIdAsync(id);
            if (plan is null)
            {
                return PlanEditResult.Missing();
            }

            var blocked = await BlockedReasonAsync(plan);
            if (blocked is not null)
            {
                return PlanEditResult.Fail(blocked);
            }

            return PlanEditResult.Ok(ToForm(plan));
        }

        public async Task<PlanCommandResult> UpdateAsync(int id, UpdatePlanViewModel model)
        {
            var plan = await _plans.GetByIdAsync(id);
            if (plan is null)
            {
                return PlanCommandResult.Missing();
            }

            var blocked = await BlockedReasonAsync(plan);
            if (blocked is not null)
            {
                return PlanCommandResult.Fail(blocked);
            }

            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.UpdatedAt = DateTime.Now;

            _plans.Update(plan);
            await _plans.SaveChangesAsync();
            return PlanCommandResult.Ok("Plan updated.");
        }

        public async Task<PlanCommandResult> ToggleStatusAsync(int id)
        {
            var plan = await _plans.GetByIdAsync(id);
            if (plan is null)
            {
                return PlanCommandResult.Missing();
            }

            if (plan.IsActive && await _plans.HasActiveOrUpcomingMembershipAsync(plan.Id))
            {
                return PlanCommandResult.Fail("A plan with active or upcoming memberships is locked.");
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            _plans.Update(plan);
            await _plans.SaveChangesAsync();

            return PlanCommandResult.Ok(plan.IsActive ? "Plan activated." : "Plan deactivated.");
        }

        private async Task<string?> BlockedReasonAsync(Plan plan)
        {
            if (!plan.IsActive)
            {
                return "Inactive plans can't be edited.";
            }

            if (await _plans.HasActiveOrUpcomingMembershipAsync(plan.Id))
            {
                return "A plan with active or upcoming memberships is locked.";
            }

            return null;
        }

        private static UpdatePlanViewModel ToForm(Plan plan)
        {
            return new UpdatePlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }
    }
}
