using System.ComponentModel.DataAnnotations;

namespace MyAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class CreateReservationRequestDto
    {
        [Required]
        public string HouseId { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public DateTime? CheckInDate { get; set; }

        [Required]
        public DateTime? CheckOutDate { get; set; }

        [Range(1, int.MaxValue)]
        public int GuestCount { get; set; }
    }
}