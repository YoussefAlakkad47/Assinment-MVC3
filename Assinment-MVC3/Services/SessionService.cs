using Assinment_MVC3.Models;
using Assinment_MVC3.Repositories;

namespace Assinment_MVC3.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessions;
        private readonly ITrainerRepository _trainers;

        public SessionService(ISessionRepository sessions, ITrainerRepository trainers)
        {
            _sessions = sessions;
            _trainers = trainers;
        }

        public async Task<IReadOnlyList<SessionItemViewModel>> GetAllAsync()
        {
            var sessions = await _sessions.GetAllWithTrainerAsync();
            var now = DateTime.Now;
            return sessions.Select(session => ToItem(session, now)).ToList();
        }

        public async Task<SessionItemViewModel?> GetDetailsAsync(int id)
        {
            var session = await _sessions.GetWithTrainerAsync(id);
            return session is null ? null : ToItem(session, DateTime.Now);
        }

        public async Task<SessionFormViewModel?> GetForEditAsync(int id)
        {
            var session = await _sessions.GetByIdAsync(id);
            if (session is null || !IsUpcoming(session, DateTime.Now))
            {
                return null;
            }

            return new SessionFormViewModel
            {
                Description = session.Description,
                TrainerId = session.TrainerId,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                Capacity = session.Capacity
            };
        }

        public async Task<SessionCommandResult> CreateAsync(SessionFormViewModel model)
        {
            var shape = ShapeError(model);
            if (shape is not null)
            {
                return SessionCommandResult.Fail(shape);
            }

            var trainer = await _trainers.GetByIdAsync(model.TrainerId!.Value);
            if (trainer is null)
            {
                return SessionCommandResult.Fail("Choose a trainer that exists.");
            }

            var start = model.StartDate!.Value;
            var end = model.EndDate!.Value;
            if (await _sessions.HasOverlapAsync(trainer.Id, start, end, null))
            {
                return SessionCommandResult.Fail("A trainer can't run two sessions at the same time.");
            }

            var now = DateTime.Now;
            _sessions.Add(new Session
            {
                Description = model.Description.Trim(),
                TrainerId = trainer.Id,
                StartDate = start,
                EndDate = end,
                Capacity = model.Capacity,
                CreatedAt = now,
                UpdatedAt = now
            });
            await _sessions.SaveChangesAsync();
            return SessionCommandResult.Ok("Session scheduled.");
        }

        public async Task<SessionCommandResult> UpdateAsync(int id, SessionFormViewModel model)
        {
            var session = await _sessions.GetByIdAsync(id);
            if (session is null)
            {
                return SessionCommandResult.Missing();
            }

            if (!IsUpcoming(session, DateTime.Now))
            {
                return SessionCommandResult.Fail("Only sessions that haven't started yet can be changed.");
            }

            var shape = ShapeError(model);
            if (shape is not null)
            {
                return SessionCommandResult.Fail(shape);
            }

            var trainer = await _trainers.GetByIdAsync(model.TrainerId!.Value);
            if (trainer is null)
            {
                return SessionCommandResult.Fail("Choose a trainer that exists.");
            }

            var start = model.StartDate!.Value;
            var end = model.EndDate!.Value;
            if (await _sessions.HasOverlapAsync(trainer.Id, start, end, session.Id))
            {
                return SessionCommandResult.Fail("A trainer can't run two sessions at the same time.");
            }

            session.Description = model.Description.Trim();
            session.TrainerId = trainer.Id;
            session.StartDate = start;
            session.EndDate = end;
            session.Capacity = model.Capacity;
            session.UpdatedAt = DateTime.Now;
            await _sessions.SaveChangesAsync();
            return SessionCommandResult.Ok("Session updated.");
        }

        public async Task<SessionCommandResult> DeleteAsync(int id)
        {
            var session = await _sessions.GetByIdAsync(id);
            if (session is null)
            {
                return SessionCommandResult.Missing();
            }

            if (IsOngoing(session, DateTime.Now))
            {
                return SessionCommandResult.Fail("An ongoing session can't be deleted.");
            }

            _sessions.Remove(session);
            await _sessions.SaveChangesAsync();
            return SessionCommandResult.Ok("Session removed.");
        }

        private static string? ShapeError(SessionFormViewModel model)
        {
            if (model.StartDate is null || model.StartDate <= DateTime.Now)
            {
                return "Start date must be in the future.";
            }

            if (model.EndDate is null || model.EndDate <= model.StartDate)
            {
                return "End date must be after the start date.";
            }

            if (model.Capacity is < 1 or > 25)
            {
                return "Capacity must be between 1 and 25.";
            }

            return null;
        }

        private static bool IsUpcoming(Session session, DateTime now)
        {
            return session.StartDate > now;
        }

        private static bool IsOngoing(Session session, DateTime now)
        {
            return session.StartDate <= now && session.EndDate > now;
        }

        private static SessionItemViewModel ToItem(Session session, DateTime now)
        {
            var status = session.EndDate <= now
                ? "Completed"
                : session.StartDate > now
                    ? "Upcoming"
                    : "Ongoing";

            return new SessionItemViewModel
            {
                Id = session.Id,
                Description = session.Description,
                TrainerName = session.Trainer.Name,
                StartDate = session.StartDate,
                EndDate = session.EndDate,
                Capacity = session.Capacity,
                Status = status
            };
        }
    }
}
