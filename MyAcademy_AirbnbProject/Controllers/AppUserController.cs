using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Dtos.AppUserDtos;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AppUserController : Controller
    {
        private readonly IAppUserService _appUserService;
        private readonly IReservationService _reservationService;

        public AppUserController(IAppUserService appUserService, IReservationService reservationService)
        {
            _appUserService = appUserService;
            _reservationService = reservationService;
        }

        public async Task<IActionResult> AppUserList()
        {
            var values = await _appUserService.GetAllAppUsersAsync();
            var reservations = await _reservationService.GetAllReservationsAsync();

            foreach (var item in values)
            {
                item.ReservationCount = reservations.Count(x => x.AppUserId == item.AppUserId && x.ReservationStatus != "Cancelled");

                item.TotalSpent = reservations.Where(x => x.AppUserId == item.AppUserId && x.ReservationStatus != "Cancelled" && x.PaymentStatus == "Paid").Sum(x => x.TotalPrice);

                item.LastStayDate = reservations.Where(x => x.AppUserId == item.AppUserId && x.ReservationStatus == "Completed").OrderByDescending(x => x.CheckOutDate).FirstOrDefault()?.CheckOutDate;

                item.IsVip = reservations.Count(x => x.AppUserId == item.AppUserId && x.ReservationStatus == "Completed") >= 3 || item.TotalSpent >= 1500;
            }
            return View(values);
        }

        [HttpGet]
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

        public async Task<IActionResult> DeleteAppUser(string id)
        {
            await _appUserService.DeleteAppUserAsync(id);
            return RedirectToAction("AppUserList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAppUser(string id)
        {
            var values = await _appUserService.GetByIdAppUserAsync(id);
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppUser(UpdateAppUserDto updateAppUserDto)
        {
            await _appUserService.UpdateAppUserAsync(updateAppUserDto);
            return RedirectToAction("AppUserList");
        }
    }
}
