namespace MyAcademy_AirbnbProject.Dtos.AdminDtos
{
    public class ResultAdminDto
    {
        public string AdminId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string? ProfileImageUrl { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? LastLoginDate { get; set; }
    }
}