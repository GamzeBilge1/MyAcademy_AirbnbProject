using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MyAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class ResultHouseDto
    {
        public string HouseId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string CityId { get; set; }

        public string CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string Address { get; set; }

        public string DistrictId { get; set; }

        public string DistrictName { get; set; }

        public decimal PricePerNight { get; set; }

        public int GuestCapacity { get; set; }

        public int BedroomCount { get; set; }

        public int BedCount { get; set; }

        public int BathroomCount { get; set; }

        public int SquareMeters { get; set; }

        public string ImageUrl { get; set; }

        public List<string> Images { get; set; } = new();

        public List<string> AmenityIds { get; set; } = new();

        public List<string> AmenityNames { get; set; } = new();

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        public bool IsFeatured { get; set; }

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }
    }
}
