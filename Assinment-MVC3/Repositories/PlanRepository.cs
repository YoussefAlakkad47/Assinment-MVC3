using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Plan>> GetAllAsync()
        {
            return _dbContext.Plans
                .AsNoTracking()
                .OrderBy(plan => plan.Id)
                .ToListAsync();
        }

        public Task<Plan?> GetByIdAsync(int id)
        {
            return _dbContext.Plans.FirstOrDefaultAsync(plan => plan.Id == id);
        }

        public Task<bool> HasActiveOrUpcomingMembershipAsync(int planId)
        {
            return _dbContext.Memberships.AnyAsync(membership =>
                membership.PlanId == planId && membership.EndDate > DateTime.Now);
        }

        public void Update(Plan plan)
        {
            _dbContext.Plans.Update(plan);
        }

        public Task SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }
    }
}
