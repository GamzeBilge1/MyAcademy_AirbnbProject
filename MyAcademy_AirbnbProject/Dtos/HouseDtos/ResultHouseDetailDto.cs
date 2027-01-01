using MyAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MyAcademy_AirbnbProject.Dtos.HouseDtos
{
    public class ResultHouseDetailDto
    {
        public GetByIdHouseDto House { get; set; }

        public string CategoryName { get; set; }

        public string DistrictName { get; set; }

        public List<string> AmenityNames { get; set; } = new();

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }

        public List<ResultReviewWithAppUsersDto> Reviews { get; set; } = new();

        public List<ResultHouseDto> SimilarHouses { get; set; } = new();
    }
}
