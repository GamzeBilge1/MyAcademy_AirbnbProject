using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_AirbnbProject.ViewComponents.ReviewViewComponents
{
    public class _ReviewStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
