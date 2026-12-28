using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MyAcademy_AirbnbProject.Entities
{
    public class District
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } = false;
    }
}
