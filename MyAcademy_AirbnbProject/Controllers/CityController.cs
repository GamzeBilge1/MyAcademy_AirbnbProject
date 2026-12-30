using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.CityDtos;
using MyAcademy_AirbnbProject.Services.Abstract;
using MyAcademy_AirbnbProject.Services.Concrete;

namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CityController : Controller
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
          _cityService = cityService;
        }

        public IActionResult CreateCity()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCity(CreateCityDto createCityDto)
        {
            await _cityService.CreateCityAsync(createCityDto);
            return RedirectToAction("CityList");
        }
        public async Task<IActionResult> CityList()
        {
            var values = await _cityService.GetAllCitiesAsync();
            return View(values);
        }
        public async Task<IActionResult> DeleteCity(string id)
        {
            await _cityService.DeleteCityAsync(id);
            return RedirectToAction("CityList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCity(string id)
        {
            var values = await _cityService.GetByIdCityAsync(id);
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto)
        {
            await _cityService.UpdateCityAsync(updateCityDto);
            return RedirectToAction("CityList");
        }

    }
}
