using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MongoDB.Bson;
using MyAcademy_AirbnbProject.Dtos.HouseDtos;
using MyAcademy_AirbnbProject.Dtos.ReservationDtos;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class AccommodationController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly IDistrictService _districtService;
        private readonly ICategoryService _categoryService;
        private readonly IAmenityService _amenityService;
        private readonly IReservationService _reservationService;

        public AccommodationController(IHouseService houseService, IDistrictService districtService, ICategoryService categoryService, IAmenityService amenityService, IReservationService reservationService)
        {
            _houseService = houseService;
            _districtService = districtService;
            _categoryService = categoryService;
            _amenityService = amenityService;
            _reservationService = reservationService;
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

        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var value = await _houseService.GetHouseDetailAsync(id);
            return View(value);
        }

        [HttpPost]
      
        public async Task<IActionResult> CreateReservationRequest(CreateReservationRequestDto createReservationRequestDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReservationError"] = "Lütfen bilgileri eksiksiz ve doğru giriniz.";
                return RedirectToAction("Detail", new { id = createReservationRequestDto.HouseId });
            }

            var result = await _reservationService.CreateReservationRequestAsync(createReservationRequestDto);

            if (result == null)
                TempData["ReservationSuccess"] = "Rezervasyon talebiniz başarıyla oluşturuldu. Onay bekleniyor.";
            else
                TempData["ReservationError"] = result;

            return RedirectToAction("Detail", new { id = createReservationRequestDto.HouseId });
        }

    }
}