using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Repositories
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public Task<List<Membership>> GetAllWithDetailsAsync()
        {
            return _dbContext.Memberships
                .AsNoTracking()
                .Include(membership => membership.Member)
                .Include(membership => membership.Plan)
                .OrderByDescending(membership => membership.StartDate)
                .ToListAsync();
        }

        public Task<Membership?> GetTrackedAsync(int id)
        {
            return _dbContext.Memberships.FirstOrDefaultAsync(membership => membership.Id == id);
        }

        public Task<DateTime?> GetLatestOpenEndAsync(int memberId)
        {
            var now = DateTime.Now;
            return _dbContext.Memberships
                .Where(membership => membership.MemberId == memberId && membership.EndDate > now)
                .OrderByDescending(membership => membership.EndDate)
                .Select(membership => (DateTime?)membership.EndDate)
                .FirstOrDefaultAsync();
        }

        public Task<List<int>> GetMemberIdsWithOpenMembershipAsync()
        {
            var now = DateTime.Now;
            return _dbContext.Memberships
                .Where(membership => membership.EndDate > now)
                .Select(membership => membership.MemberId)
                .Distinct()
                .ToListAsync();
        }
    }
}
