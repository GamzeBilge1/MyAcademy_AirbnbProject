namespace MyAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class FilterHouseDto
    {
        public string? DistrictId { get; set; }

        public string? CategoryId { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public int? GuestCount { get; set; }

        public DateTime? CheckInDate { get; set; }

        public DateTime? CheckOutDate { get; set; }

        public double? MinRating { get; set; }

        public List<string> AmenityIds { get; set; } = new();

        public string? SortBy { get; set; }


    }
}