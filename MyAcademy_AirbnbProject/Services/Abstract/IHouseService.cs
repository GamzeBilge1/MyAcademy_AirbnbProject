using MyAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task<GetByIdHouseDto> GetByIdHouseAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);
        Task DeleteHouseAsync(string id);
        Task<ResultHouseDetailDto?> GetHouseDetailAsync(string id);
        Task<List<ResultHouseDto>> GetFilteredHousesAsync(FilterHouseDto filterHouseDto);
    }
}
