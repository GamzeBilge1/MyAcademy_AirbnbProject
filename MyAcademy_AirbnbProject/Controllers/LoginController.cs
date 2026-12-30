using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.AdminDtos;
using MyAcademy_AirbnbProject.Services.Abstract;
using System.Security.Claims;

namespace MyAcademy_AirbnbProject.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAdminService _adminService;

        public LoginController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginAdminDto loginAdminDto)
        {
            if (!ModelState.IsValid) return View(loginAdminDto);


            var admin = await _adminService.LoginAsync(loginAdminDto);

            if (admin == null)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(loginAdminDto);
            }

            var claims = new List<Claim>
            {
               new Claim(ClaimTypes.NameIdentifier, admin.AdminId),
               new Claim(ClaimTypes.Name, admin.FirstName + " " + admin.LastName),
               new Claim(ClaimTypes.Email, admin.Email),
               new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties{ IsPersistent = loginAdminDto.RememberMe};

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

            return RedirectToAction("Index", "Dashboard");

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index");
        }
    }
}
