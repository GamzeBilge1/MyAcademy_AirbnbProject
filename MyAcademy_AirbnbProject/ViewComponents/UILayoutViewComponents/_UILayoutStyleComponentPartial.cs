using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_AirbnbProject.ViewComponents.UILayoutViewComponents
{
    public class _UILayoutStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
