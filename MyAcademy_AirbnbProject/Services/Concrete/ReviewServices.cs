using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MyAcademy_AirbnbProject.Dtos.ReviewDtos;
using MyAcademy_AirbnbProject.Entities;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Settings;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewServices : IReviewService 
    {
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public ReviewServices(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            _mapper = mapper;

            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _reviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
        }

        public async Task ApproveReviewAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();

            if (value == null) return;

            value.Status = "Approved";
            await _reviewCollection.ReplaceOneAsync(x => x.ReviewId == id, value);
        }

        public async Task ChangeReviewVisibilityAsync(string id, bool isActive)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();

            if (value == null) return;

            value.IsActive = isActive;

            await _reviewCollection.ReplaceOneAsync(x => x.ReviewId == id, value);
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUserAsync()
        {
            var reviews = await _reviewCollection.Find(x => true).ToListAsync();

            var userIds = reviews.Select(x => x.AppUserId).Where(x => ObjectId.TryParse(x, out _)).Distinct().ToList();
            var houseIds = reviews.Select(x => x.HouseId).Where(x => ObjectId.TryParse(x, out _)).Distinct().ToList();

            var users = await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync();

            var houses = await _houseCollection.Find(x => houseIds.Contains(x.HouseId)).ToListAsync();


            var values = _mapper.Map<List<ResultReviewWithAppUsersDto>>(reviews);

            foreach (var item in values)
            {
                var user = users.FirstOrDefault(x => x.AppUserId == item.AppUserId);
                var house = houses.FirstOrDefault(x => x.HouseId == item.HouseId);

                item.FirstName = user?.FirstName ?? "Müşteri bulunamadı" ;
                item.LastName = user?.LastName ?? "";
                item.ProfileImageUrl = user?.ProfileImageUrl ?? "";
                item.HouseTitle = house?.Title ?? "Konaklama bulunamadı";
            }

            return values;


        }

        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _reviewCollection.Find(x => x.IsActive == true && x.Status == "Approved") .ToListAsync();

            return Math.Round(values.Average(x => x.Rating), 1);
        }
        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }
        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days = DateTime.UtcNow.AddDays(-30);
            return await _reviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == "Approved");
        }
        public async Task<long> GetTotalReviewCountAsync()
        {
            return await _reviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var existingReview = await _reviewCollection.Find(x => x.ReviewId == updateReviewDto.ReviewId).FirstOrDefaultAsync();

            if (existingReview == null) return;

            var value = _mapper.Map<Review>(updateReviewDto);

            value.CreatedDate = existingReview.CreatedDate;

            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }

    
    }
}
