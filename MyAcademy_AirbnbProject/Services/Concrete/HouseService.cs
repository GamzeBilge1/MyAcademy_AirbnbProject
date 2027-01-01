using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.CategoryDtos;
using MyAcademy_AirbnbProject.Dtos.HouseDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class HouseService : IHouseService
    {
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMapper _mapper;
        public HouseService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);

            _mapper = mapper;
        }

        public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            var values = _mapper.Map<House>(createHouseDto);
            await _houseCollection.InsertOneAsync(values);
        }

        public async Task DeleteHouseAsync(string id)
        {
            await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        }

        public async Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            var values = await _houseCollection.Find(x => true).ToListAsync();

            var houses = _mapper.Map<List<ResultHouseDto>>(values);

            var reviews = await _reviewCollection.Find(x => x.IsActive && x.Status == "Approved").ToListAsync();

            foreach (var item in houses)
            {
                var houseReviews = reviews.Where(x => x.HouseId == item.HouseId).ToList();

                item.ReviewCount = houseReviews.Count;

                item.AverageRating = houseReviews.Any() ? Math.Round(houseReviews.Average(x => x.Rating), 1) : 0;
            }

            return houses;
        }

        public async Task<GetByIdHouseDto> GetByIdHouseAsync(string id)
        {
            var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdHouseDto>(value);
        }

        public async Task<List<ResultHouseDto>> GetFilteredHousesAsync(FilterHouseDto filterHouseDto)
        {
            var values = await GetAllHousesAsync();

            var houses = values.Where(x => x.IsActive);

            if (!string.IsNullOrEmpty(filterHouseDto.DistrictId))
                houses = houses.Where(x => x.DistrictId == filterHouseDto.DistrictId);

            if (!string.IsNullOrEmpty(filterHouseDto.CategoryId))
                houses = houses.Where(x => x.CategoryId == filterHouseDto.CategoryId);

            if (filterHouseDto.MinPrice.HasValue)
                houses = houses.Where(x => x.PricePerNight >= filterHouseDto.MinPrice.Value);

            if (filterHouseDto.MaxPrice.HasValue)
                houses = houses.Where(x => x.PricePerNight <= filterHouseDto.MaxPrice.Value);

            if (filterHouseDto.GuestCount.HasValue)
                houses = houses.Where(x => x.GuestCapacity >= filterHouseDto.GuestCount.Value);

            if (filterHouseDto.AmenityIds.Any())
                houses = houses.Where(x => x.AmenityIds != null && filterHouseDto.AmenityIds.All(id => x.AmenityIds.Contains(id)));

            if (filterHouseDto.CheckInDate.HasValue && filterHouseDto.CheckOutDate.HasValue)
            {
                var checkIn = filterHouseDto.CheckInDate.Value.Date;
                var checkOut = filterHouseDto.CheckOutDate.Value.Date;

                if (checkOut <= checkIn)
                    return new List<ResultHouseDto>();

                var reservations = await _reservationCollection.Find(x => x.ReservationStatus != "Cancelled" && x.CheckInDate < checkOut && x.CheckOutDate > checkIn).ToListAsync();

                var reservedHouseIds = reservations.Select(x => x.HouseId).Distinct().ToList();

                houses = houses.Where(x => !reservedHouseIds.Contains(x.HouseId));
            }
            if (filterHouseDto.MinRating.HasValue)
                houses = houses.Where(x => x.AverageRating >= filterHouseDto.MinRating.Value);

            switch (filterHouseDto.SortBy)
            {
                case "priceAsc":
                    houses = houses.OrderBy(x => x.PricePerNight);
                    break;

                case "priceDesc":
                    houses = houses.OrderByDescending(x => x.PricePerNight);
                    break;

                case "rating":
                    houses = houses.OrderByDescending(x => x.AverageRating);
                    break;

                case "newest":
                    houses = houses.OrderByDescending(x => x.CreatedDate);
                    break;
            }

            return houses.ToList();
        }

        public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            var value = _mapper.Map<House>(updateHouseDto);
            await _houseCollection.ReplaceOneAsync(x => x.HouseId == updateHouseDto.HouseId, value);
        }
    }
}
