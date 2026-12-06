using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Repositories
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public override Task<List<Member>> GetAllAsync()
        {
            return _dbContext.Members
                .AsNoTracking()
                .OrderBy(member => member.Name)
                .ToListAsync();
        }

        public Task<Member?> GetDetailsAsync(int id)
        {
            return _dbContext.Members
                .AsNoTracking()
                .Include(member => member.Memberships)
                .ThenInclude(membership => membership.Plan)
                .FirstOrDefaultAsync(member => member.Id == id);
        }

        public Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return _dbContext.Members.AnyAsync(member =>
                member.Email == email && (excludeId == null || member.Id != excludeId));
        }

        public Task<bool> PhoneExistsAsync(string phone, int? excludeId = null)
        {
            return _dbContext.Members.AnyAsync(member =>
                member.Phone == phone && (excludeId == null || member.Id != excludeId));
        }

        public Task<bool> HasActiveMembershipAsync(int memberId)
        {
            var now = DateTime.Now;
            return _dbContext.Memberships.AnyAsync(membership =>
                membership.MemberId == memberId &&
                membership.StartDate <= now &&
                membership.EndDate > now);
        }
    }
}
