namespace MyAcademy_AirbnbProject.Dtos.District
{
    public class CreateDistrictDto
    {
        public string DistrictName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } = false;
    }
}
