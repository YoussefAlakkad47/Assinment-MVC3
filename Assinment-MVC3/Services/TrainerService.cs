using Assinment_MVC3.Models;
using Assinment_MVC3.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Assinment_MVC3.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainers;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainers, IMapper mapper)
        {
            _trainers = trainers;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<TrainerViewModel>> GetAllAsync()
        {
            var trainers = await _trainers.GetAllAsync();
            return _mapper.Map<List<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetDetailsAsync(int id)
        {
            var trainer = await _trainers.GetReadOnlyAsync(id);
            if (trainer is null)
            {
                return null;
            }

            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetForEditAsync(int id)
        {
            var trainer = await _trainers.GetByIdAsync(id);
            if (trainer is null)
            {
                return null;
            }

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<DeleteTrainerViewModel?> GetForDeleteAsync(int id)
        {
            var trainer = await _trainers.GetReadOnlyAsync(id);
            if (trainer is null)
            {
                return null;
            }

            var viewModel = _mapper.Map<TrainerViewModel>(trainer);
            return new DeleteTrainerViewModel
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Email = viewModel.Email,
                Specialty = viewModel.Specialty,
                Initials = viewModel.Initials
            };
        }

        public async Task<TrainerCommandResult> CreateAsync(CreateTrainerViewModel model)
        {
            Trim(model);

            if (await _trainers.EmailExistsAsync(model.Email))
            {
                return TrainerCommandResult.Fail("This email is already used.");
            }

            if (await _trainers.PhoneExistsAsync(model.Phone))
            {
                return TrainerCommandResult.Fail("This phone is already used.");
            }

            var trainer = _mapper.Map<Trainer>(model);
            var now = DateTime.Now;
            trainer.HireDate = now;
            trainer.CreatedAt = now;
            trainer.UpdatedAt = now;

            _trainers.Add(trainer);
            return await SaveAsync("Trainer added.");
        }

        public async Task<TrainerCommandResult> UpdateAsync(int id, UpdateTrainerViewModel model)
        {
            Trim(model);

            var trainer = await _trainers.GetByIdAsync(id);
            if (trainer is null)
            {
                return TrainerCommandResult.Missing();
            }

            if (await _trainers.EmailExistsAsync(model.Email, id))
            {
                return TrainerCommandResult.Fail("This email is already used.");
            }

            if (await _trainers.PhoneExistsAsync(model.Phone, id))
            {
                return TrainerCommandResult.Fail("This phone is already used.");
            }

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;
            return await SaveAsync("Trainer updated.");
        }

        public async Task<TrainerCommandResult> DeleteAsync(int id)
        {
            var trainer = await _trainers.GetByIdAsync(id);
            if (trainer is null)
            {
                return TrainerCommandResult.Missing();
            }

            if (await _trainers.HasSessionsAsync(id))
            {
                return TrainerCommandResult.Fail("Trainers who have any sessions on record can't be deleted.");
            }

            _trainers.Remove(trainer);
            return await SaveAsync("Trainer removed.");
        }

        private async Task<TrainerCommandResult> SaveAsync(string success)
        {
            try
            {
                await _trainers.SaveChangesAsync();
                return TrainerCommandResult.Ok(success);
            }
            catch (DbUpdateException)
            {
                return TrainerCommandResult.Fail("This trainer can't be saved. Email, phone, or an existing session is blocking the change.");
            }
        }

        private static void Trim(CreateTrainerViewModel model)
        {
            model.Name = model.Name.Trim();
            model.Email = model.Email.Trim();
            model.Phone = model.Phone.Trim();
            model.BuildingNumber = model.BuildingNumber.Trim();
            model.Street = model.Street.Trim();
            model.City = model.City.Trim();
        }

        private static void Trim(UpdateTrainerViewModel model)
        {
            model.Email = model.Email.Trim();
            model.Phone = model.Phone.Trim();
            model.BuildingNumber = model.BuildingNumber.Trim();
            model.Street = model.Street.Trim();
            model.City = model.City.Trim();
        }
    }
}
