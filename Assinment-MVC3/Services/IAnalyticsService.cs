using Assinment_MVC3.Models;

namespace Assinment_MVC3.Services
{
    public interface IAnalyticsService
    {
        Task<DashboardViewModel> GetAsync();
    }
}
