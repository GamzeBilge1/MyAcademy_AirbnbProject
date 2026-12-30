namespace MyAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class UpdateReservationDto
    {
        public string ReservationId { get; set; }

        public string HouseId { get; set; }

        public string AppUserId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }

        public string PaymentStatus { get; set; }

        public string ReservationStatus { get; set; }
    }
}