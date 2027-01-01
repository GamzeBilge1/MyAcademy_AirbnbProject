using MyAcademy_AirbnbProject.Dtos.AppUserDtos;
using MyAcademy_AirbnbProject.Dtos.CityDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);
        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);
        Task DeleteAppUserAsync(string id);
        Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id);
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();
        Task<string> GetOrCreateAppUserAsync(CreateAppUserDto createAppUserDto);

    }
}
