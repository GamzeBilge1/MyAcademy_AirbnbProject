namespace MyAcademy_AirbnbProject.Dtos.District
{
    public class UpdateDistrictDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } 
        public bool IsFeatured { get; set; } 
    }
}
