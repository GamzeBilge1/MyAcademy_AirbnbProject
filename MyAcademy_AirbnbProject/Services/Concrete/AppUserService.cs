using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.AppUserDtos;
using MyAcademy_AirbnbProject.Dtos.CityDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMapper _mapper;

        public AppUserService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _appUserCollection = mongoDatabase.GetCollection<AppUser>(
                mongoDbSettings.Value.AppUserCollectionName);

            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var value = _mapper.Map<AppUser>(createAppUserDto);
            await _appUserCollection.InsertOneAsync(value);
        }

        public async Task DeleteAppUserAsync(string id)
        {
            await _appUserCollection.DeleteOneAsync(x => x.AppUserId == id);
        }

        public async Task<GetByIdAppUserDto> GetByIdAppUserAsync(string id)
        {
            var value = await _appUserCollection.Find(x => x.AppUserId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdAppUserDto>(value);
        }

        public async Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            var existingUser = await _appUserCollection.Find(x => x.AppUserId == updateAppUserDto.AppUserId).FirstOrDefaultAsync();

            var value = _mapper.Map<AppUser>(updateAppUserDto);
            value.CreatedDate = existingUser.CreatedDate;

            await _appUserCollection.ReplaceOneAsync(x => x.AppUserId == updateAppUserDto.AppUserId, value);
        }
        public async Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            var values = await _appUserCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAppUserDto>>(values);
        }

       
            public async Task<string> GetOrCreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var email = createAppUserDto.Email.Trim().ToLowerInvariant();

            var users = await _appUserCollection.Find(x => true).ToListAsync();

            var user = users.FirstOrDefault(x => x.Email != null && x.Email.Trim().ToLowerInvariant() == email);

            if (user != null) return user.AppUserId;

            var value = _mapper.Map<AppUser>(createAppUserDto);

            value.Email = email;
            value.IsActive = true;

            await _appUserCollection.InsertOneAsync(value);

            return value.AppUserId;
        }
    
    }
}
