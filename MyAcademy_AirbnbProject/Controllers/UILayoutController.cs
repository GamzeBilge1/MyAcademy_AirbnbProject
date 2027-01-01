using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class UILayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
