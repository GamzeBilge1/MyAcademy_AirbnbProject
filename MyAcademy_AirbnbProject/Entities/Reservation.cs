using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MyAcademy_AirbnbProject.Entities
{
    public class Reservation
    {

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReservationId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }
        public decimal PricePerNight { get; set; }

        public decimal TotalPrice { get; set; }

        public string PaymentStatus { get; set; } = "Unpaid";

        public string ReservationStatus { get; set; } = "Pending";

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    }
}
