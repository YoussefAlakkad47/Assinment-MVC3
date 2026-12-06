using Assinment_MVC3.Models;
using Assinment_MVC3.Repositories;

namespace Assinment_MVC3.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _memberships;
        private readonly IMemberRepository _members;
        private readonly IPlanRepository _plans;

        public MembershipService(
            IMembershipRepository memberships,
            IMemberRepository members,
            IPlanRepository plans)
        {
            _memberships = memberships;
            _members = members;
            _plans = plans;
        }

        public async Task<IReadOnlyList<MembershipRowViewModel>> GetAllAsync()
        {
            var rows = await _memberships.GetAllWithDetailsAsync();
            var now = DateTime.Now;
            return rows.Select(membership => ToRow(membership, now)).ToList();
        }

        public async Task<IReadOnlyList<LookupItem>> GetAvailableMembersAsync()
        {
            var members = await _members.GetAllAsync();
            var busy = await _memberships.GetMemberIdsWithOpenMembershipAsync();
            return members
                .Where(member => !busy.Contains(member.Id))
                .Select(member => new LookupItem { Id = member.Id, Name = member.Name })
                .ToList();
        }

        public async Task<IReadOnlyList<LookupItem>> GetActivePlansAsync()
        {
            var plans = await _plans.GetAllAsync();
            return plans
                .Where(plan => plan.IsActive)
                .Select(plan => new LookupItem { Id = plan.Id, Name = plan.Name })
                .ToList();
        }

        public async Task<MembershipCommandResult> CreateAsync(CreateMembershipViewModel model)
        {
            var member = await _members.GetByIdAsync(model.MemberId!.Value);
            if (member is null)
            {
                return MembershipCommandResult.Fail("Can't create a membership for an unknown member.");
            }

            var plan = await _plans.GetByIdAsync(model.PlanId!.Value);
            if (plan is null || !plan.IsActive)
            {
                return MembershipCommandResult.Fail("A deactivated plan can't be sold.");
            }

            var latestEnd = await _memberships.GetLatestOpenEndAsync(member.Id);
            DateTime start;
            if (latestEnd is not null)
            {
                start = latestEnd.Value;
            }
            else
            {
                start = model.StartDate?.Date ?? DateTime.Today;
                if (start.Date < DateTime.Today)
                {
                    return MembershipCommandResult.Fail("Start date can't be in the past.");
                }
            }

            var now = DateTime.Now;
            var membership = new Membership
            {
                MemberId = member.Id,
                PlanId = plan.Id,
                StartDate = start,
                EndDate = start.AddDays(plan.DurationDays),
                CreatedAt = now,
                UpdatedAt = now
            };

            _memberships.Add(membership);
            await _memberships.SaveChangesAsync();
            return MembershipCommandResult.Ok("Membership created.");
        }

        public async Task<MembershipCommandResult> CancelAsync(int id)
        {
            var membership = await _memberships.GetTrackedAsync(id);
            if (membership is null)
            {
                return MembershipCommandResult.Missing();
            }

            var now = DateTime.Now;
            if (membership.EndDate <= now)
            {
                return MembershipCommandResult.Fail("This membership has already ended.");
            }

            if (membership.StartDate > now)
            {
                _memberships.Remove(membership);
                await _memberships.SaveChangesAsync();
                return MembershipCommandResult.Ok("Membership removed.");
            }

            membership.EndDate = now;
            membership.UpdatedAt = now;
            await _memberships.SaveChangesAsync();
            return MembershipCommandResult.Ok("Membership cancelled.");
        }

        private static MembershipRowViewModel ToRow(Membership membership, DateTime now)
        {
            string status;
            if (membership.EndDate <= now)
            {
                status = "Expired";
            }
            else if (membership.StartDate > now)
            {
                status = "Upcoming";
            }
            else
            {
                status = "Active";
            }

            var daysLeft = status == "Expired"
                ? 0
                : Math.Max(0, (membership.EndDate.Date - now.Date).Days);

            var progress = 0;
            if (status == "Expired")
            {
                progress = 100;
            }
            else if (status == "Active")
            {
                var total = (membership.EndDate - membership.StartDate).TotalSeconds;
                var elapsed = (now - membership.StartDate).TotalSeconds;
                progress = total <= 0 ? 100 : (int)Math.Clamp(elapsed / total * 100, 0, 100);
            }

            return new MembershipRowViewModel
            {
                Id = membership.Id,
                MemberName = membership.Member.Name,
                MemberPhoto = membership.Member.Photo,
                PlanName = membership.Plan.Name,
                StartDate = membership.StartDate,
                EndDate = membership.EndDate,
                Status = status,
                DaysLeft = daysLeft,
                Progress = progress,
                CanCancel = status != "Expired"
            };
        }
    }
}
