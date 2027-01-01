using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeCategoryComponentPartial : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        public _HomeCategoryComponentPartial(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _categoryService.GetAllCategoriesAsync();
            return View(values.Where(x => x.IsActive).ToList());
        }
    }
}
