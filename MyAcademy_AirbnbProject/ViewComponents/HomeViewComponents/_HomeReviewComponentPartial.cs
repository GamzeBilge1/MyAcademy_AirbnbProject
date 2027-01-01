using Microsoft.AspNetCore.Mvc;
using MyAcademy_AirbnbProject.Services.Abstract;

namespace MyAcademy_AirbnbProject.ViewComponents.HomeViewComponents
{
    public class _HomeReviewComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _HomeReviewComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _reviewService.GetAllReviewsWithAppUserAsync();

            return View(values.Where(x => x.IsActive && x.Status == "Approved").OrderByDescending(x => x.CreatedDate).ToList());
        }
    }
}
