using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Repositories
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public Task<List<Session>> GetAllWithTrainerAsync()
        {
            return _dbContext.Sessions
                .AsNoTracking()
                .Include(session => session.Trainer)
                .OrderBy(session => session.StartDate)
                .ToListAsync();
        }

        public Task<Session?> GetWithTrainerAsync(int id)
        {
            return _dbContext.Sessions
                .AsNoTracking()
                .Include(session => session.Trainer)
                .FirstOrDefaultAsync(session => session.Id == id);
        }

        public Task<bool> HasOverlapAsync(int trainerId, DateTime start, DateTime end, int? excludeId)
        {
            return _dbContext.Sessions.AnyAsync(session =>
                session.TrainerId == trainerId &&
                (excludeId == null || session.Id != excludeId) &&
                session.StartDate < end &&
                session.EndDate > start);
        }
    }
}
