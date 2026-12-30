using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.District;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;
        private readonly IHouseService _houseService;
        private readonly IReservationService _reservationService;

        public DistrictController(IDistrictService DistrictService)
        {
            _districtService = DistrictService;
        }

        public IActionResult CreateDistrict()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
        {
            await _districtService.CreateDistrictAsync(createDistrictDto);
            return RedirectToAction("DistrictList");
        }

        public async Task<IActionResult> DistrictList()
        {
            var values = await _districtService.GetDistrictsWithStatisticsAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteDistrict(string id)
        {
            await _districtService.DeleteDistrictAsync(id);
            return RedirectToAction("DistrictList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var values = await _districtService.GetByIdDistrictAsync(id);
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            await _districtService.UpdateDistrictAsync(updateDistrictDto);
            return RedirectToAction("DistrictList");
        }
    }
}
