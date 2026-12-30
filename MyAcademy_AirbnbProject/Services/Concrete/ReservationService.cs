using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.ReservationDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;

        public ReservationService(IMapper mapper, IOptions<MongoDbSettings> mongoDbSettings, IHouseService houseService, IAppUserService appUserService)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _mapper = mapper;
            _houseService = houseService;
            _appUserService = appUserService;
        }


        public async Task CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var house = await _houseService.GetByIdHouseAsync(createReservationDto.HouseId);

            var appUser = await _appUserService.GetByIdAppUserAsync(createReservationDto.AppUserId);

            var checkIn = createReservationDto.CheckInDate.Date;
            var checkOut = createReservationDto.CheckOutDate.Date;

            if (house == null || !house.IsActive)
                throw new Exception("Konaklama bulunamadı veya aktif değil.");

            if (appUser == null || !appUser.IsActive)
                throw new Exception("Müşteri bulunamadı veya aktif değil.");

            if (checkOut <= checkIn)
                throw new Exception("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            if (createReservationDto.GuestCount <= 0 || createReservationDto.GuestCount > house.GuestCapacity)
                throw new Exception("Misafir sayısı konaklama kapasitesine uygun değil.");

            var overlappingReservation = await _reservationCollection.Find(x => x.HouseId == createReservationDto.HouseId && x.ReservationStatus != "Cancelled" && x.CheckInDate < checkOut && x.CheckOutDate > checkIn).FirstOrDefaultAsync();

            if (overlappingReservation != null && createReservationDto.ReservationStatus != "Cancelled")
                throw new Exception("Seçilen tarihler arasında konaklama doludur.");

            var nightCount = (checkOut - checkIn).Days;

            var value = _mapper.Map<Reservation>(createReservationDto);

            value.CheckInDate = checkIn;
            value.CheckOutDate = checkOut;
            value.PricePerNight = house.PricePerNight;
            value.TotalPrice = nightCount * house.PricePerNight;

            await _reservationCollection.InsertOneAsync(value);
        }

        public async Task DeleteReservationAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(x => x.ReservationId == id);
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var values = await _reservationCollection.Find(x => true).ToListAsync();
            var reservations = _mapper.Map<List<ResultReservationDto>>(values);

            var houses = await _houseService.GetAllHousesAsync();
            var appUsers = await _appUserService.GetAllAppUsersAsync();

            foreach (var item in reservations)
            {
                item.HouseTitle = houses.FirstOrDefault(x => x.HouseId == item.HouseId)?.Title ?? "Konaklama bulunamadı";

                var appUser = appUsers.FirstOrDefault(x => x.AppUserId == item.AppUserId);

                item.FirstName = appUser?.FirstName ?? "Müşteri bulunamadı";
                item.LastName = appUser?.LastName ?? "";

                item.NightCount = (item.CheckOutDate.Date - item.CheckInDate.Date).Days;
            }

            return reservations;
        }

        public async Task<GetByIdReservationDto> GetByIdReservationAsync(string id)
        {
            var value = await _reservationCollection.Find(x => x.ReservationId == id).FirstOrDefaultAsync();

            return _mapper.Map<GetByIdReservationDto>(value);
        }

        public async Task UpdateReservationAsync(UpdateReservationDto updateReservationDto)
        {
            var existingReservation = await _reservationCollection.Find(x => x.ReservationId == updateReservationDto.ReservationId).FirstOrDefaultAsync();

            var house = await _houseService.GetByIdHouseAsync(updateReservationDto.HouseId);
            var appUser = await _appUserService.GetByIdAppUserAsync(updateReservationDto.AppUserId);

            var checkIn = updateReservationDto.CheckInDate.Date;
            var checkOut = updateReservationDto.CheckOutDate.Date;

            if (house == null || (!house.IsActive && house.HouseId != existingReservation.HouseId))
                throw new Exception("Konaklama bulunamadı veya aktif değil.");

            if (appUser == null || (!appUser.IsActive && appUser.AppUserId != existingReservation.AppUserId))
                throw new Exception("Müşteri bulunamadı veya aktif değil.");
         

            if (checkOut <= checkIn)
                throw new Exception("Çıkış tarihi giriş tarihinden sonra olmalıdır.");

            if (updateReservationDto.GuestCount <= 0 || updateReservationDto.GuestCount > house.GuestCapacity)
                throw new Exception("Misafir sayısı konaklama kapasitesine uygun değil.");

            var overlappingReservation = await _reservationCollection.Find(x => x.ReservationId != updateReservationDto.ReservationId && x.HouseId == updateReservationDto.HouseId && x.ReservationStatus != "Cancelled" && x.CheckInDate < checkOut && x.CheckOutDate > checkIn).FirstOrDefaultAsync();

            if (overlappingReservation != null && updateReservationDto.ReservationStatus != "Cancelled")
                throw new Exception("Seçilen tarihler arasında konaklama doludur.");

            var nightCount = (checkOut - checkIn).Days;

            var value = _mapper.Map<Reservation>(updateReservationDto);

            value.CheckInDate = checkIn;
            value.CheckOutDate = checkOut;

            value.PricePerNight = existingReservation.HouseId == updateReservationDto.HouseId ? existingReservation.PricePerNight : house.PricePerNight;

            value.TotalPrice = nightCount * value.PricePerNight;
            value.CreatedDate = existingReservation.CreatedDate;

            await _reservationCollection.ReplaceOneAsync(x => x.ReservationId == updateReservationDto.ReservationId, value);
        }
    }
}
