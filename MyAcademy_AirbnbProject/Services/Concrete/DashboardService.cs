using MyAcademy_AirbnbProject.Dtos.DashboardDtos;
using MyAcademy_AirbnbProject.Services.Abstract;
using System.Globalization;

namespace MyAcademy_AirbnbProject.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly IReservationService _reservationService;
        private readonly IHouseService _houseService;
        private readonly IAppUserService _appUserService;
        private readonly IReviewService _reviewService;

        public DashboardService(IReservationService reservationService, IHouseService houseService, IAppUserService appUserService, IReviewService reviewService)
        {
            _reservationService = reservationService;
            _houseService = houseService;
            _appUserService = appUserService;
            _reviewService = reviewService;
        }
        public async Task<ResultDashboardDto> GetDashboardAsync()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();

            var houses = await _houseService.GetAllHousesAsync();

            var appUsers = await _appUserService.GetAllAppUsersAsync();

            var averageRating = await _reviewService.GetAverageRatingAsync();

            var validReservations = reservations.Where(x => x.ReservationStatus != "Cancelled").ToList();

            var value = new ResultDashboardDto();

            value.TotalReservationCount = reservations.Count;

            value.ActiveHouseCount = houses.Count(x => x.IsActive);

            value.TotalCustomerCount = appUsers.Count;

            value.AverageRating = averageRating;

            value.TotalRevenue = validReservations.Where(x => x.PaymentStatus == "Paid").Sum(x => x.TotalPrice);


            var today = DateTime.Today;

            var monthStart = new DateTime(today.Year, today.Month, 1);

            var monthEnd = monthStart.AddMonths(1);

            var activeHouseIds = houses.Where(x => x.IsActive).Select(x => x.HouseId).ToList();

            var totalAvailableNights = activeHouseIds.Count * (monthEnd - monthStart).Days;

            var occupiedNights = 0;

            var monthlyReservations = validReservations.Where(x => activeHouseIds.Contains(x.HouseId) && x.CheckInDate.Date < monthEnd && x.CheckOutDate.Date > monthStart).ToList();

            foreach (var item in monthlyReservations)
            {
                var start = item.CheckInDate.Date < monthStart ? monthStart : item.CheckInDate.Date;

                var end = item.CheckOutDate.Date > monthEnd ? monthEnd : item.CheckOutDate.Date;

                occupiedNights += (end - start).Days;
            }

            value.OccupancyRate = totalAvailableNights > 0 ? Math.Round(occupiedNights * 100.0 / totalAvailableNights, 1) : 0;

            value.PendingReservationCount = reservations.Count(x => x.ReservationStatus == "Pending");

            value.ConfirmedReservationCount = reservations.Count(x => x.ReservationStatus == "Confirmed");

            value.CompletedReservationCount = reservations.Count(x => x.ReservationStatus == "Completed");

            value.CancelledReservationCount = reservations.Count(x => x.ReservationStatus == "Cancelled");

            value.TodayCheckInCount = validReservations.Count(x => x.CheckInDate.Date == today);

            value.TodayCheckOutCount = validReservations.Count(x => x.CheckOutDate.Date == today);

            for (int i = 5; i >= 0; i--)
            {
                var month = monthStart.AddMonths(-i);

                var nextMonth = month.AddMonths(1);

                var revenue = validReservations.Where(x => x.PaymentStatus == "Paid" && x.CreatedDate >= month && x.CreatedDate < nextMonth).Sum(x => x.TotalPrice);

                value.MonthLabels.Add(month.ToString("MMM", new CultureInfo("tr-TR")));

                value.MonthlyRevenues.Add(revenue);
            }

            value.UpcomingReservations = reservations.Where(x => (x.ReservationStatus == "Confirmed" || x.ReservationStatus == "Pending") && x.CheckInDate.Date >= today && x.CheckInDate.Date < today.AddDays(7)).OrderBy(x => x.CheckInDate).ToList();

            return value;
        }
    }
}
