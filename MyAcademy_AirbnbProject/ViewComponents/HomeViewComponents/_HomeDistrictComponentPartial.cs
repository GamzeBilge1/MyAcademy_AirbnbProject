using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeDistrictComponentPartial : ViewComponent
    {
        private readonly IDistrictService _districtService;

        public _HomeDistrictComponentPartial(IDistrictService districtService)
        {
            _districtService = districtService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _districtService.GetDistrictsWithStatisticsAsync();
            return View(values.Where(x => x.IsActive && x.IsFeatured).ToList());
        }
    }
}
