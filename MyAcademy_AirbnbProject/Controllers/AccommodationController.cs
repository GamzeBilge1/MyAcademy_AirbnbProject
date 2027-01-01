using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyAcademy_AirbnbProject.Dtos.HouseDtos;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class AccommodationController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly IDistrictService _districtService;
        private readonly ICategoryService _categoryService;
        private readonly IAmenityService _amenityService;

        public AccommodationController(IHouseService houseService, IDistrictService districtService, ICategoryService categoryService, IAmenityService amenityService)
        {
            _houseService = houseService;
            _districtService = districtService;
            _categoryService = categoryService;
            _amenityService = amenityService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(FilterHouseDto filterHouseDto)
        {
            var values = await _houseService.GetFilteredHousesAsync(filterHouseDto);

            var districts = await _districtService.GetAllDistrictsAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var amenities = await _amenityService.GetAllAmenitiesAsync();

            ViewBag.Districts = new SelectList(districts.Where(x => x.IsActive), "DistrictId", "DistrictName");

            ViewBag.Categories = new SelectList(categories.Where(x => x.IsActive), "CategoryId", "CategoryName");

            ViewBag.Amenities = new SelectList(amenities.Where(x => x.IsActive), "AmenityId", "AmenityName");

            ViewBag.Filter = filterHouseDto;

            return View(values);
        }
    }
}