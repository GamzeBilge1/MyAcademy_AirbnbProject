using AutoMapper;
using MyAcademy_AirbnbProject.Dtos.AdminDtos;
using MyAcademy_AirbnbProject.Dtos.AmenityDtos;
using MyAcademy_AirbnbProject.Dtos.AppUserDtos;
using MyAcademy_AirbnbProject.Dtos.CategoryDtos;
using MyAcademy_AirbnbProject.Dtos.CityDtos;
using MyAcademy_AirbnbProject.Dtos.District;
using MyAcademy_AirbnbProject.Dtos.HouseDtos;
using MyAcademy_AirbnbProject.Dtos.ReservationDtos;
using MyAcademy_AirbnbProject.Dtos.ReviewDtos;
using MyAcademy_AirbnbProject.Entities;

namespace MyAcademy_AirbnbProject.Mapping
{
    public class GeneralMapping: Profile
    {
        public GeneralMapping()
        {
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, GetByIdCategoryDto>().ReverseMap();

            CreateMap<City, CreateCityDto>().ReverseMap();
            CreateMap<City, UpdateCityDto>().ReverseMap();
            CreateMap<City, ResultCityDto>().ReverseMap();
            CreateMap<City, GetByIdCityDto>().ReverseMap();


            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, GetByIdReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewWithAppUsersDto>().ForMember(x => x.FirstName, opt => opt.Ignore()).ForMember(x => x.LastName, opt => opt.Ignore()).ForMember(x => x.HouseTitle, opt => opt.Ignore()).ForMember(x => x.ProfileImageUrl, opt => opt.Ignore());

            CreateMap<AppUser, CreateAppUserDto>().ReverseMap();
            CreateMap<AppUser, UpdateAppUserDto>().ReverseMap();
            CreateMap<AppUser, GetByIdAppUserDto>().ReverseMap();
            CreateMap<AppUser, ResultAppUserDto>().ForMember(x => x.ReservationCount, opt => opt.Ignore()).ForMember(x => x.TotalSpent, opt => opt.Ignore()).ForMember(x => x.LastStayDate, opt => opt.Ignore()).ForMember(x => x.IsVip, opt => opt.Ignore()).ReverseMap();

            CreateMap<District, ResultDistrictDto>().ForMember(x => x.HouseCount, opt => opt.Ignore()).ForMember(x => x.AveragePrice, opt => opt.Ignore()).ForMember(x => x.TotalRevenue, opt => opt.Ignore()).ReverseMap();
            CreateMap<District, CreateDistrictDto>().ReverseMap();
            CreateMap<District, UpdateDistrictDto>().ReverseMap();
            CreateMap<District, GetByIdDistrictDto>().ReverseMap();

            CreateMap<House, ResultHouseDto>().ForMember(x => x.CategoryName, opt => opt.Ignore()).ForMember(x => x.DistrictName, opt => opt.Ignore()).ForMember(x => x.AmenityNames, opt => opt.Ignore()).ForMember(x => x.AverageRating, opt => opt.Ignore()).ForMember(x => x.ReviewCount, opt => opt.Ignore()).ReverseMap();

            CreateMap<House, CreateHouseDto>().ReverseMap();
            CreateMap<House, UpdateHouseDto>().ReverseMap();
            CreateMap<House, GetByIdHouseDto>().ReverseMap();

            CreateMap<Amenity, CreateAmenityDto>().ReverseMap();
            CreateMap<Amenity, UpdateAmenityDto>().ReverseMap();
            CreateMap<Amenity, ResultAmenityDto>().ReverseMap();
            CreateMap<Amenity, GetByIdAmenityDto>().ReverseMap();

            CreateMap<Reservation, CreateReservationDto>().ReverseMap();
            CreateMap<Reservation, UpdateReservationDto>().ReverseMap();
            CreateMap<Reservation, GetByIdReservationDto>().ReverseMap();
            CreateMap<Reservation, ResultReservationDto>().ForMember(x => x.HouseTitle, opt => opt.Ignore()).ForMember(x => x.FirstName, opt => opt.Ignore()).ForMember(x => x.LastName, opt => opt.Ignore()).ForMember(x => x.NightCount, opt => opt.Ignore()).ReverseMap();

            CreateMap<Admin, ResultAdminDto>();
        }
    }
}
