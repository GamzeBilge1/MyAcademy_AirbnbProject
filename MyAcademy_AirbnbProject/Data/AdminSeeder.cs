using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Data
{
    public class AdminSeeder
    {
        public static async Task SeedAsync(IConfiguration configuration, MongoDbSettings settings, IPasswordHasher<Admin> passwordHasher)
        {
            var mongoClient = new MongoClient(settings.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.DatabaseName);

            var adminCollection = mongoDatabase.GetCollection<Admin>(settings.AdminCollectionName);

            var existingAdmin = await adminCollection.Find(x => true).FirstOrDefaultAsync();

            if (existingAdmin != null) return;

            var password = configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(password)) return;

            var admin = new Admin
            {
                FirstName = configuration["AdminSeed:FirstName"]!,
                LastName = configuration["AdminSeed:LastName"]!,
                Email = configuration["AdminSeed:Email"]!,
                IsActive = true
            };

            admin.PasswordHash = passwordHasher.HashPassword(admin, password);

            await adminCollection.InsertOneAsync(admin);
        }
    }
}