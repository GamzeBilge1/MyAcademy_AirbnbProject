using MyAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MyAcademy_AirbnbProject.Dtos.DashboardDtos
{
    public class ResultDashboardDto
    {
        public decimal TotalRevenue { get; set; }

        public int TotalReservationCount { get; set; }

        public double OccupancyRate { get; set; }

        public int ActiveHouseCount { get; set; }

        public int TotalCustomerCount { get; set; }

        public double AverageRating { get; set; }

        public int TodayCheckInCount { get; set; }

        public int TodayCheckOutCount { get; set; }

        public int PendingReservationCount { get; set; }

        public int ConfirmedReservationCount { get; set; }

        public int CompletedReservationCount { get; set; }

        public int CancelledReservationCount { get; set; }

        public List<string> MonthLabels { get; set; } = new();

        public List<decimal> MonthlyRevenues { get; set; } = new();

        public List<ResultReservationDto> UpcomingReservations { get; set; } = new();
    }
}