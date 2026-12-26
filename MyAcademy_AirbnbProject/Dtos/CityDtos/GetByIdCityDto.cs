using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MyAcademy_AirbnbProject.Dtos.CityDtos
{
    public class GetByIdCityDto
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string CityId { get; set; }

        public string CityName { get; set; }

        public string CountryName { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive { get; set; } 

    }
}
