using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.District;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class DistrictController : Controller
    {
        private readonly IDistrictService _DistrictService;

        public DistrictController(IDistrictService DistrictService)
        {
            _DistrictService = DistrictService;
        }

        public IActionResult CreateDistrict()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
        {
            await _DistrictService.CreateDistrictAsync(createDistrictDto);
            return RedirectToAction("DistrictList");
        }

        public async Task<IActionResult> DistrictList()
        {
            var values = await _DistrictService.GetAllDistrictsAsync();
            return View(values);
        }

        public async Task<IActionResult> DeleteDistrict(string id)
        {
            await _DistrictService.DeleteDistrictAsync(id);
            return RedirectToAction("DistrictList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDistrict(string id)
        {
            var values = await _DistrictService.GetByIdDistrictAsync(id);
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
        {
            await _DistrictService.UpdateDistrictAsync(updateDistrictDto);
            return RedirectToAction("DistrictList");
        }
    }
}
