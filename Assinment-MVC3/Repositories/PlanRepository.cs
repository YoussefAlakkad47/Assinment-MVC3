using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Repositories
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        public PlanRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public override Task<List<Plan>> GetAllAsync()
        {
            return _dbContext.Plans
                .AsNoTracking()
                .OrderBy(plan => plan.Id)
                .ToListAsync();
        }

        public Task<bool> HasActiveOrUpcomingMembershipAsync(int planId)
        {
            return _dbContext.Memberships.AnyAsync(membership =>
                membership.PlanId == planId && membership.EndDate > DateTime.Now);
        }
    }
}
