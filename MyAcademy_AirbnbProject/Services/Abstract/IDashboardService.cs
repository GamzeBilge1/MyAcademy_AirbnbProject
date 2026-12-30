using MyAcademy_AirbnbProject.Dtos.DashboardDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IDashboardService
    {
        Task<ResultDashboardDto> GetDashboardAsync();
    }
}
