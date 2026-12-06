using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Member>> GetAllAsync()
        {
            return _dbContext.Members
                .AsNoTracking()
                .OrderBy(member => member.Name)
                .ToListAsync();
        }

        public Task<Member?> GetByIdAsync(int id)
        {
            return _dbContext.Members.FirstOrDefaultAsync(member => member.Id == id);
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

        public void Add(Member member)
        {
            _dbContext.Members.Add(member);
        }

        public void Remove(Member member)
        {
            _dbContext.Members.Remove(member);
        }

        public Task SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }
    }
}
