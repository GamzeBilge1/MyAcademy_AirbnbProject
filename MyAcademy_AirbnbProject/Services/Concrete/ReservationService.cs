using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.AppUserDtos;
using MyAcademy_AirbnbProject.Dtos.ReservationDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class ReservationService : IReservationService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _environment;
        private readonly IMapper _mapper;

        public ReservationService(IMapper mapper, IOptions<MongoDbSettings> mongoDbSettings, IHouseService houseService, IAppUserService appUserService, IEmailService emailService, IWebHostEnvironment environment)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _mapper = mapper;
            _houseService = houseService;
            _appUserService = appUserService;
            _emailService = emailService;
            _environment = environment;
        }

        public async Task<string> ApproveReservationAsync(string id)
        {
            var reservation = await _reservationCollection.Find(x => x.ReservationId == id && x.ReservationStatus == "Pending").FirstOrDefaultAsync();

            var update = Builders<Reservation>.Update.Set(x => x.ReservationStatus, "Confirmed");

            var result = await _reservationCollection.UpdateOneAsync(x => x.ReservationId == id && x.ReservationStatus == "Pending", update);

            return await SendReservationApprovalEmailAsync(reservation);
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

        public async Task<string?> CreateReservationRequestAsync(CreateReservationRequestDto createReservationRequestDto)
        {

            var house = await _houseService.GetByIdHouseAsync(createReservationRequestDto.HouseId);

            if (house == null || !house.IsActive)
                return "Konaklama bulunamadı veya aktif değil.";

            if (!createReservationRequestDto.CheckInDate.HasValue || !createReservationRequestDto.CheckOutDate.HasValue)
                return "Giriş ve çıkış tarihlerini seçiniz.";

            var checkIn = createReservationRequestDto.CheckInDate.Value.Date;

            var checkOut = createReservationRequestDto.CheckOutDate.Value.Date;

            if (checkIn < DateTime.Today)
                return "Geçmiş tarihli rezervasyon talebi oluşturulamaz.";

            if (checkOut <= checkIn)
                return "Çıkış tarihi giriş tarihinden sonra olmalıdır.";

            if (createReservationRequestDto.GuestCount <= 0 || createReservationRequestDto.GuestCount > house.GuestCapacity)
                return "Misafir sayısı konaklama kapasitesine uygun değil.";

            var overlappingReservation = await _reservationCollection.Find(x => x.HouseId == house.HouseId && x.ReservationStatus != "Cancelled" && x.CheckInDate < checkOut && x.CheckOutDate > checkIn).FirstOrDefaultAsync();

            if (overlappingReservation != null)
                return "Seçilen tarihler arasında konaklama doludur.";

            var customer = new CreateAppUserDto
            {
                FirstName = createReservationRequestDto.FirstName,
                LastName = createReservationRequestDto.LastName,
                Email = createReservationRequestDto.Email,
                PhoneNumber = createReservationRequestDto.PhoneNumber,
                Country = createReservationRequestDto.Country,
                ProfileImageUrl = "",
                IsActive = true
            };

            var appUserId = await _appUserService.GetOrCreateAppUserAsync(customer);

            var appUser = await _appUserService.GetByIdAppUserAsync(appUserId);

            if (appUser == null || !appUser.IsActive)
                return "Rezervasyon talebi oluşturulamadı.";

            var reservation = new CreateReservationDto
            {
                HouseId = house.HouseId,
                AppUserId = appUserId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                GuestCount = createReservationRequestDto.GuestCount,
                PaymentStatus = "Unpaid",
                ReservationStatus = "Pending"
            };

            await CreateReservationAsync(reservation);

            return null;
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

        public async Task<List<ResultReservationDto>> GetPendingReservationsAsync()
        {
            var values = await GetAllReservationsAsync();

            return values.Where(x => x.ReservationStatus == "Pending").OrderByDescending(x => x.CreatedDate).ToList();
        }
        public async Task RejectReservationAsync(string id)
        {
            var update = Builders<Reservation>.Update.Set(x => x.ReservationStatus, "Cancelled");

            await _reservationCollection.UpdateOneAsync(x => x.ReservationId == id && x.ReservationStatus == "Pending", update);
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

        private async Task<string> SendReservationApprovalEmailAsync(Reservation reservation)
        {
            var appUser = await _appUserService.GetByIdAppUserAsync(reservation.AppUserId);

            var house = await _houseService.GetByIdHouseAsync(reservation.HouseId);

            if (appUser == null || house == null || string.IsNullOrWhiteSpace(appUser.Email))
                return "Rezervasyon onaylandı ancak e-posta gönderilemedi.";

            var name = System.Net.WebUtility.HtmlEncode(appUser.FirstName);

            var title = System.Net.WebUtility.HtmlEncode(house.Title);

            var subject = "Stayora - Rezervasyon Onayı";

            var path = Path.Combine(_environment.ContentRootPath, "EmailTemplates", "ReservationApproved.html");

            var body = await File.ReadAllTextAsync(path);

            var nightCount = (reservation.CheckOutDate.Date - reservation.CheckInDate.Date).Days;

            body = body.Replace("{{CustomerName}}", name)
                       .Replace("{{HouseTitle}}", title)
                       .Replace("{{CheckIn}}", reservation.CheckInDate.ToString("dd.MM.yyyy"))
                       .Replace("{{CheckOut}}", reservation.CheckOutDate.ToString("dd.MM.yyyy"))
                       .Replace("{{GuestCount}}", reservation.GuestCount.ToString())
                       .Replace("{{NightCount}}", nightCount.ToString())
                       .Replace("{{TotalPrice}}", reservation.TotalPrice.ToString("N2"));

            await _emailService.SendEmailAsync(appUser.Email, subject, body);

            return "Rezervasyon onaylandı ve e-posta gönderildi.";
        }
    }
}
