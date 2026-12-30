using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyAcademy_AirbnbProject.Dtos.HouseDtos;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Services.Concrete;

namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HouseController : Controller
    {
        private readonly IHouseService _HouseService;
        private readonly ICategoryService _categoryService;
        private readonly ICityService _cityService;
        private readonly IDistrictService _districtService;
        private readonly IAmenityService _amenityService;
        public HouseController(IHouseService HouseService, ICategoryService categoryService, ICityService cityService, IDistrictService districtService, IAmenityService amenityService)
        {
            _HouseService = HouseService;
            _categoryService = categoryService;
            _cityService = cityService;
            _districtService = districtService;
            _amenityService = amenityService;
        }

        public async Task< IActionResult> CreateHouse()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var districts = await _districtService.GetAllDistrictsAsync();
            var amenities = await _amenityService.GetAllAmenitiesAsync();

            ViewBag.Categories = new SelectList(categories.Where(x => x.IsActive),"CategoryId", "CategoryName");

            ViewBag.Districts = new SelectList(districts.Where(x => x.IsActive),"DistrictId", "DistrictName");

            ViewBag.Amenities = amenities.Where(x => x.IsActive).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            var cities = await _cityService.GetAllCitiesAsync();

            var city = cities.FirstOrDefault(x => x.CityName == "Luzern" && x.IsActive);

            createHouseDto.CityId = city.CityId;

            await _HouseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction("HouseList");
        }

        public async Task<IActionResult> HouseList()
        {
            var values = await _HouseService.GetAllHousesAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var districts = await _districtService.GetAllDistrictsAsync();
            var amenities = await _amenityService.GetAllAmenitiesAsync();

            foreach (var item in values)
            {
                item.CategoryName = categories.FirstOrDefault(x => x.CategoryId == item.CategoryId)?.CategoryName;

                item.DistrictName = districts.FirstOrDefault(x => x.DistrictId == item.DistrictId)?.DistrictName;
                item.AmenityNames = amenities.Where(x => item.AmenityIds != null &&item.AmenityIds.Contains(x.AmenityId)).Select(x =>x.AmenityName).ToList();
            }

            return View(values);
        }

        public async Task<IActionResult> DeleteHouse(string id)
        {
            await _HouseService.DeleteHouseAsync(id);
            return RedirectToAction("HouseList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            var values = await _HouseService.GetByIdHouseAsync(id);

            var categories = await _categoryService.GetAllCategoriesAsync();
            var districts = await _districtService.GetAllDistrictsAsync();
            var amenities = await _amenityService.GetAllAmenitiesAsync();


            ViewBag.Categories = new SelectList( categories.Where(x => x.IsActive || x.CategoryId == values.CategoryId), "CategoryId", "CategoryName", values.CategoryId);

            ViewBag.Districts = new SelectList( districts.Where(x => x.IsActive || x.DistrictId == values.DistrictId),"DistrictId", "DistrictName", values.DistrictId);

            ViewBag.Amenities = amenities .Where(x => x.IsActive || (values.AmenityIds != null && values.AmenityIds.Contains(x.AmenityId))).ToList();
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            var values = await _HouseService.GetByIdHouseAsync(updateHouseDto.HouseId);

            updateHouseDto.CityId = values.CityId;
            updateHouseDto.CreatedDate = values.CreatedDate;

            await _HouseService.UpdateHouseAsync(updateHouseDto);

            return RedirectToAction("HouseList");
        }
    }
}
