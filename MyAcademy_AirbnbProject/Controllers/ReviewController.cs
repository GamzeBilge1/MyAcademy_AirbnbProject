using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyAcademy_AirbnbProject.Dtos.ReviewDtos;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;

        public ReviewController(IReviewService reviewService, IHouseService houseService, IAppUserService appUserService)
        {
            _reviewService = reviewService;
            _houseService = houseService;
            _appUserService = appUserService;
        }

        [HttpGet]
        public async Task<IActionResult> CreateReview()
        {
            var houses = await _houseService.GetAllHousesAsync();
            var appUsers = await _appUserService.GetAllAppUsersAsync();

            ViewBag.Houses = new SelectList(houses.Where(x => x.IsActive), "HouseId", "Title");

            ViewBag.AppUsers = new SelectList(appUsers.Where(x => x.IsActive).Select(x => new { x.AppUserId, FullName = x.FirstName + " " + x.LastName }), "AppUserId", "FullName");

            ViewBag.AppUserDetails = appUsers.Where(x => x.IsActive).ToList();
            ViewBag.HouseDetails = houses.Where(x => x.IsActive).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            await _reviewService.CreateReviewAsync(createReviewDto);
            return RedirectToAction("ReviewList");
        }
        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewsWithAppUserAsync();
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveReview(string id)
        {
            await _reviewService.ApproveReviewAsync(id);
            return RedirectToAction("ReviewList");
        }

        [HttpPost]
        public async Task<IActionResult> ChangeReviewVisibility(string id, bool isActive)
        {
            await _reviewService.ChangeReviewVisibilityAsync(id, isActive);
            return RedirectToAction("ReviewList");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateReview(string id)
        {
            var values = await _reviewService.GetByIdReviewAsync(id);


            var houses = await _houseService.GetAllHousesAsync();
            var appUsers = await _appUserService.GetAllAppUsersAsync();

            ViewBag.Houses = new SelectList(houses.Where(x => x.IsActive || x.HouseId == values.HouseId), "HouseId", "Title", values.HouseId);

            ViewBag.AppUsers = new SelectList(appUsers.Where(x => x.IsActive || x.AppUserId == values.AppUserId).Select(x => new { x.AppUserId, FullName = x.FirstName + " " + x.LastName }), "AppUserId", "FullName", values.AppUserId);

            ViewBag.HouseDetails = houses.Where(x => x.IsActive || x.HouseId == values.HouseId).ToList();

            ViewBag.AppUserDetails = appUsers.Where(x => x.IsActive || x.AppUserId == values.AppUserId).ToList();

            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReview(UpdateReviewDto updateReviewDto)
        {
            await _reviewService.UpdateReviewAsync(updateReviewDto);
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction("ReviewList");
        }
    }
}
