namespace MyAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class ResultAppUserDto
    {
        public string AppUserId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string ProfileImageUrl { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; }

        public string Country { get; set; }

        public int ReservationCount { get; set; }

        public decimal TotalSpent { get; set; }

        public DateTime? LastStayDate { get; set; }

        public bool IsVip { get; set; }
    }
}
