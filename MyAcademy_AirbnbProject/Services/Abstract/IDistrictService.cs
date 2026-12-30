using MyAcademy_AirbnbProject.Dtos.District;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();
        Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id);
        Task CreateDistrictAsync(CreateDistrictDto createDistrictDto);
        Task DeleteDistrictAsync(string id);
        Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto);
        Task<List<ResultDistrictDto>> GetDistrictsWithStatisticsAsync();
    }
}
