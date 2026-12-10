using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly GymDbContext _dbContext;

        public AnalyticsService(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DashboardViewModel> GetAsync()
        {
            var now = DateTime.Now;

            return new DashboardViewModel
            {
                TotalMembers = await _dbContext.Members.CountAsync(),
                ActiveMembers = await _dbContext.Memberships
                    .Where(membership => membership.StartDate <= now && membership.EndDate > now)
                    .Select(membership => membership.MemberId)
                    .Distinct()
                    .CountAsync(),
                Trainers = await _dbContext.Trainers.CountAsync(),
                UpcomingSessions = await _dbContext.Sessions.CountAsync(session => session.StartDate > now),
                OngoingSessions = await _dbContext.Sessions.CountAsync(session => session.StartDate <= now && session.EndDate > now),
                CompletedSessions = await _dbContext.Sessions.CountAsync(session => session.EndDate <= now),
                ActivePlans = await _dbContext.Plans.CountAsync(plan => plan.IsActive)
            };
        }
    }
}
