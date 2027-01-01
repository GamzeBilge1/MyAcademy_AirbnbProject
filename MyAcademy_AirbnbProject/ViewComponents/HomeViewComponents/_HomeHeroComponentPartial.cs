using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeHeroComponentPartial : ViewComponent
    {
        private readonly IDistrictService _districtService;

        public _HomeHeroComponentPartial(IDistrictService districtService)
        {
            _districtService = districtService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _districtService.GetAllDistrictsAsync();
            return View(values.Where(x => x.IsActive).ToList());
        }
    }
}
