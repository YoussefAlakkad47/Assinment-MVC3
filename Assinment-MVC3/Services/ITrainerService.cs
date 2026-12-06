using Assinment_MVC3.Models;

namespace Assinment_MVC3.Services
{
    public interface ITrainerService
    {
        Task<IReadOnlyList<TrainerViewModel>> GetAllAsync();

        Task<TrainerDetailsViewModel?> GetDetailsAsync(int id);

        Task<UpdateTrainerViewModel?> GetForEditAsync(int id);

        Task<DeleteTrainerViewModel?> GetForDeleteAsync(int id);

        Task<TrainerCommandResult> CreateAsync(CreateTrainerViewModel model);

        Task<TrainerCommandResult> UpdateAsync(int id, UpdateTrainerViewModel model);

        Task<TrainerCommandResult> DeleteAsync(int id);
    }
}
