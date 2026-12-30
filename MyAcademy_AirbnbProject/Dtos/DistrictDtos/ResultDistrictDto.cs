namespace MyAcademy_AirbnbProject.Dtos.District
{
    public class ResultDistrictDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } 
        public bool IsFeatured { get; set; }
        public int HouseCount { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
