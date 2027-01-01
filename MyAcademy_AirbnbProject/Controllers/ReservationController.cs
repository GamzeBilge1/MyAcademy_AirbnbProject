using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyAcademy_AirbnbProject.Dtos.ReservationDtos;
using MyAcademy_AirbnbProject.Services.Abstract;


namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;

        public ReservationController(IReservationService reservationService, IHouseService houseService, IAppUserService appUserService)
        {
            _reservationService = reservationService;
            _houseService = houseService;
            _appUserService = appUserService;
        }

        public async Task<IActionResult> ReservationList()
        {
            var values = await _reservationService.GetAllReservationsAsync();

            ViewBag.AppUserDetails = await _appUserService.GetAllAppUsersAsync();

            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateReservation()
        {
            var houses = await _houseService.GetAllHousesAsync();
            var appUsers = await _appUserService.GetAllAppUsersAsync();

            ViewBag.HouseDetails = houses.Where(x => x.IsActive).ToList();

            ViewBag.AppUserDetails = appUsers.Where(x => x.IsActive).ToList();

            ViewBag.Houses = new SelectList(houses.Where(x => x.IsActive), "HouseId", "Title");

            ViewBag.AppUsers = new SelectList(appUsers.Where(x => x.IsActive).Select(x => new { x.AppUserId, FullName = x.FirstName + " " + x.LastName }), "AppUserId", "FullName");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            await _reservationService.CreateReservationAsync(createReservationDto);
            return RedirectToAction("ReservationList");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReservation(string id)
        {
            var values = await _reservationService.GetByIdReservationAsync(id);
            var houses = await _houseService.GetAllHousesAsync();
            var appUsers = await _appUserService.GetAllAppUsersAsync();

            ViewBag.HouseDetails = houses.Where(x => x.IsActive || x.HouseId == values.HouseId).ToList();

            ViewBag.AppUserDetails = appUsers.Where(x => x.IsActive || x.AppUserId == values.AppUserId).ToList();

            ViewBag.Houses = new SelectList(houses.Where(x => x.IsActive || x.HouseId == values.HouseId), "HouseId", "Title", values.HouseId);

            ViewBag.AppUsers = new SelectList(appUsers.Where(x => x.IsActive || x.AppUserId == values.AppUserId).Select(x => new { x.AppUserId, FullName = x.FirstName + " " + x.LastName }), "AppUserId", "FullName", values.AppUserId);

            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReservation(UpdateReservationDto updateReservationDto)
        {
            await _reservationService.UpdateReservationAsync(updateReservationDto);
            return RedirectToAction("ReservationList");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReservation(string id)
        {
            await _reservationService.DeleteReservationAsync(id);
            return RedirectToAction("ReservationList");
        }

        [HttpGet]
        public async Task<IActionResult> ReservationCalendar()
        {
            var values = await _reservationService.GetAllReservationsAsync();
            ViewBag.Houses = await _houseService.GetAllHousesAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> PendingReservations()
        {
            var values = await _reservationService.GetPendingReservationsAsync();

            ViewBag.AppUserDetails = await _appUserService.GetAllAppUsersAsync();

            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveReservation(string id)
        {
            var result =await _reservationService.ApproveReservationAsync(id);

            TempData["ReservationMessage"] = result;

            return RedirectToAction("PendingReservations");
        }

        [HttpPost]
        public async Task<IActionResult> RejectReservation(string id)
        {
            await _reservationService.RejectReservationAsync(id);

            return RedirectToAction("PendingReservations");
        }
    }
}
