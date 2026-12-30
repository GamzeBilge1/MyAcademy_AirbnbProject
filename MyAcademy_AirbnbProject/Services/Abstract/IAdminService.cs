using MyAcademy_AirbnbProject.Dtos.AdminDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IAdminService
    {
        Task<ResultAdminDto?> LoginAsync(LoginAdminDto loginAdminDto);

        Task<ResultAdminDto?> GetByIdAdminAsync(string id);
    }
}