using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeFeaturedHouseComponentPartial : ViewComponent
    {
        private readonly IHouseService _houseService;

        public _HomeFeaturedHouseComponentPartial(IHouseService houseService)
        {
            _houseService = houseService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _houseService.GetAllHousesAsync();
            return View(values.Where(x => x.IsActive && x.IsFeatured).ToList());
        }
    }
}
