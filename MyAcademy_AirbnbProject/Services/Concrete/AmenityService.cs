using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

using MyAcademy_AirbnbProject.Dtos.AmenityDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _AmenityCollection;
        private readonly IMapper _mapper;
        public AmenityService(IMapper mapper, IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _AmenityCollection = mongoDatabase.GetCollection<Amenity>(mongoDbSettings.Value.AmenityCollectionName);
            _mapper = mapper;
        }
        async Task IAmenityService.CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var value = _mapper.Map<Amenity>(createAmenityDto);
            await _AmenityCollection.InsertOneAsync(value);
        }

        async Task IAmenityService.DeleteAmenityAsync(string id)
        {
            await _AmenityCollection.DeleteOneAsync(x => x.AmenityId == id);
        }

        async Task<List<ResultAmenityDto>> IAmenityService.GetAllAmenitiesAsync()
        {
            var values = await _AmenityCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAmenityDto>>(values);
        }

        async Task<GetByIdAmenityDto> IAmenityService.GetByIdAmenityAsync(string id)
        {
            var value = await _AmenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAmenityDto>(value);
        }

        async Task IAmenityService.UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            var value = _mapper.Map<Amenity>(updateAmenityDto);
            await _AmenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, value);

        }
    }
}
