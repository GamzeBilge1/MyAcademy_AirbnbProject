using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.AdminDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class AdminService : IAdminService
    {

        private readonly IMongoCollection<Admin> _adminCollection;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<Admin> _passwordHasher;

        public AdminService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper, IPasswordHasher<Admin> passwordHasher)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _adminCollection = mongoDatabase.GetCollection<Admin>(mongoDbSettings.Value.AdminCollectionName);

            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<ResultAdminDto?> GetByIdAdminAsync(string id)
        {
            var value = await _adminCollection.Find(x => x.AdminId == id).FirstOrDefaultAsync();

            return _mapper.Map<ResultAdminDto>(value);
        }

        public async Task<ResultAdminDto?> LoginAsync(LoginAdminDto loginAdminDto)
        {
            var admin = await _adminCollection.Find(x => x.Email == loginAdminDto.Email && x.IsActive).FirstOrDefaultAsync();
            if (admin == null) return null;

            var passwordResult = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, loginAdminDto.Password);
            if (passwordResult == PasswordVerificationResult.Failed) return null;

            admin.LastLoginDate = DateTime.UtcNow;

            var update = Builders<Admin>.Update.Set(x => x.LastLoginDate, admin.LastLoginDate);

            await _adminCollection.UpdateOneAsync(x => x.AdminId == admin.AdminId, update);

            return _mapper.Map<ResultAdminDto>(admin);

        }
    }
}
