using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_AirbnbProject.ViewComponents.CategoryLayoutViewComponents
{
    public class _CreateCategoryStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
