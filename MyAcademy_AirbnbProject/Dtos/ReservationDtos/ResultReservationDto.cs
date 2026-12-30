namespace MyAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ResultReservationDto
    {
        public string ReservationId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }

        public decimal PricePerNight { get; set; }

        public decimal TotalPrice { get; set; }

        public string PaymentStatus { get; set; }

        public string ReservationStatus { get; set; }

        public DateTime CreatedDate { get; set; }

        public string HouseTitle { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int NightCount { get; set; }
    }
}