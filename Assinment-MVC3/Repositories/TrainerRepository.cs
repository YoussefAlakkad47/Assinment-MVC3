using Assinment_MVC3.Data;
using Assinment_MVC3.Models;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Repositories
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<Trainer>> GetAllAsync()
        {
            return _dbContext.Trainers
                .AsNoTracking()
                .OrderBy(trainer => trainer.Name)
                .ToListAsync();
        }

        public Task<Trainer?> GetByIdAsync(int id)
        {
            return _dbContext.Trainers.FirstOrDefaultAsync(trainer => trainer.Id == id);
        }

        public Task<Trainer?> GetReadOnlyAsync(int id)
        {
            return _dbContext.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(trainer => trainer.Id == id);
        }

        public Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return _dbContext.Trainers.AnyAsync(trainer =>
                trainer.Email == email && (excludeId == null || trainer.Id != excludeId));
        }

        public Task<bool> PhoneExistsAsync(string phone, int? excludeId = null)
        {
            return _dbContext.Trainers.AnyAsync(trainer =>
                trainer.Phone == phone && (excludeId == null || trainer.Id != excludeId));
        }

        public Task<bool> HasSessionsAsync(int trainerId)
        {
            return _dbContext.Sessions.AnyAsync(session => session.TrainerId == trainerId);
        }

        public void Add(Trainer trainer)
        {
            _dbContext.Trainers.Add(trainer);
        }

        public void Remove(Trainer trainer)
        {
            _dbContext.Trainers.Remove(trainer);
        }

        public Task SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }
    }
}
