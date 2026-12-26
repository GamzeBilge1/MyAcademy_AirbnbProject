using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.CategoryDtos;
using MyAcademy_AirbnbProject.Dtos.CityDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class CityService : ICityService
    {
        private readonly IMongoCollection<City> _cityCollection;
        private readonly IMapper _mapper;
        public CityService(IMapper mapper, IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _cityCollection = mongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName);
            _mapper = mapper;
        }
        async Task ICityService.CreateCityAsync(CreateCityDto createCityDto)
        {
            var value = _mapper.Map<City>(createCityDto);
            await _cityCollection.InsertOneAsync(value);
        }

       async Task ICityService.DeleteCityAsync(string id)
        {
            await _cityCollection.DeleteOneAsync(x => x.CityId == id);
        }

        async Task<List<ResultCityDto>> ICityService.GetAllCitiesAsync()
        {
            var values = await _cityCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultCityDto>>(values);
        }

        async Task<GetByIdCityDto> ICityService.GetByIdCityAsync(string id)
        {
            var value = await _cityCollection.Find(x => x.CityId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdCityDto>(value);
        }

        async Task ICityService.UpdateCityAsync(UpdateCityDto updateCityDto)
        {
            var value = _mapper.Map<City>(updateCityDto);
            await _cityCollection.ReplaceOneAsync(x => x.CityId == updateCityDto.CityId, value);

        }
    }
}
