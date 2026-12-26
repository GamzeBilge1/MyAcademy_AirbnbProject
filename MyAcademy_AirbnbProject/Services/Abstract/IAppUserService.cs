using MyAcademy_AirbnbProject.Dtos.AppUserDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);

    }
}
