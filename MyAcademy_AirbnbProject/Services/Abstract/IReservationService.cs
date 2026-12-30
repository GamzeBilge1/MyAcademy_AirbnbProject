using MyAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {
        Task CreateReservationAsync(CreateReservationDto createReservationDto);

        Task UpdateReservationAsync(UpdateReservationDto updateReservationDto);

        Task DeleteReservationAsync(string id);

        Task<List<ResultReservationDto>> GetAllReservationsAsync();

        Task<GetByIdReservationDto> GetByIdReservationAsync(string id);
    }
}
