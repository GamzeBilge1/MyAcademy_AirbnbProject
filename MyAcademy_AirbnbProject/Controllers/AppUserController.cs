using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.AppUserDtos;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;

        public AppUserController(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public IActionResult CreateAppUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppUser(CreateAppUserDto createAppUserDto)
        {
            await _appUserService.CreateAppUserAsync(createAppUserDto);
            return RedirectToAction("AppUserList");
        }
    }
}
