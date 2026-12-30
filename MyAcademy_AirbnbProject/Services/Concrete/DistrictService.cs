using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Settings;
using MyAcademy_AirbnbProject.Dtos.District;
using MyAcademy_AirbnbProject.Services.Abstract;


namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _DistrictCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMapper _mapper;
        public DistrictService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            _mapper = mapper;

            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _DistrictCollection = mongoDatabase.GetCollection<District>( mongoDbSettings.Value.DistrictCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
        }
        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            var District = _mapper.Map<District>(createDistrictDto);
            await _DistrictCollection.InsertOneAsync(District);
        }

        public async Task DeleteDistrictAsync(string id)
        {
            await _DistrictCollection.DeleteOneAsync(x => x.DistrictId == id);
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _DistrictCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultDistrictDto>>(values);
        }

        public async Task<GetByIdDistrictDto> GetByIdDistrictAsync(string id)
        {
            var value = await _DistrictCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdDistrictDto>(value);
        }

        public async Task<List<ResultDistrictDto>> GetDistrictsWithStatisticsAsync()
        {
            var values = await GetAllDistrictsAsync();

            var houses = await _houseCollection.Find(x => true).ToListAsync();

            var reservations = await _reservationCollection.Find(x => x.ReservationStatus != "Cancelled" && x.PaymentStatus == "Paid").ToListAsync();

            foreach (var item in values)
            {
                var districtHouses = houses.Where(x => x.DistrictId == item.DistrictId).ToList();

                item.HouseCount = districtHouses.Count;

                item.AveragePrice = districtHouses.Any() ? districtHouses.Average(x => x.PricePerNight) : 0;

                var houseIds = districtHouses.Select(x => x.HouseId).ToList();

                item.TotalRevenue = reservations.Where(x => houseIds.Contains(x.HouseId)).Sum(x => x.TotalPrice);
            }

            return values;
        }

        public async Task UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            var value = _mapper.Map<District>(updateDistrictDto);
            await _DistrictCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, value);
        }
    }
}
