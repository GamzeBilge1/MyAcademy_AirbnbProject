using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly IAppUserService _appUserService;

        public DashboardController(IDashboardService dashboardService, IAppUserService appUserService)
        {
            _dashboardService = dashboardService;
            _appUserService = appUserService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _dashboardService.GetDashboardAsync();
            ViewBag.AppUserDetails = await _appUserService.GetAllAppUsersAsync();
            return View(values);
        }
    }
}
