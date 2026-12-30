using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.AmenityDtos;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Services.Concrete;

namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AmenityController : Controller
    {
        private readonly IAmenityService _AmenityService;

        public AmenityController(IAmenityService AmenityService)
        {
            _AmenityService = AmenityService;
        }

        public IActionResult CreateAmenity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
        {
            await _AmenityService.CreateAmenityAsync(createAmenityDto);
            return RedirectToAction("AmenityList");
        }
        public async Task<IActionResult> AmenityList()
        {
            var values = await _AmenityService.GetAllAmenitiesAsync();
            return View(values);
        }
        public async Task<IActionResult> DeleteAmenity(string id)
        {
            await _AmenityService.DeleteAmenityAsync(id);
            return RedirectToAction("AmenityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            var values = await _AmenityService.GetByIdAmenityAsync(id);
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            await _AmenityService.UpdateAmenityAsync(updateAmenityDto);
            return RedirectToAction("AmenityList");
        }

    }
}
