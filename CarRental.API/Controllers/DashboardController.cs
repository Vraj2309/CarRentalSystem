using CarRental.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var dashboard = await _dashboardService.GetDashboardSummaryAsync();

            return Ok(dashboard);
        }

        [HttpGet("revenue")]
        public async Task<IActionResult> GetRevenue()
        {
            var revenue = await _dashboardService.GetRevenueAsync();

            return Ok(revenue);
        }

        [HttpGet("recent-bookings")]
        public async Task<IActionResult> GetRecentBookings()
        {
            var bookings = await _dashboardService.GetRecentBookingsAsync();

            return Ok(bookings);
        }

        [HttpGet("booking-statistics")]
        public async Task<IActionResult> GetBookingStatistics()
        {
            var statistics = await _dashboardService.GetBookingStatisticsAsync();

            return Ok(statistics);
        }

        [HttpGet("top-rated-cars")]
        public async Task<IActionResult> GetTopRatedCars()
        {
            var result = await _dashboardService.GetTopRatedCarsAsync();
            return Ok(result);
        }

        [HttpGet("most-booked-cars")]
        public async Task<IActionResult> GetMostBookedCars()
        {
            var result = await _dashboardService.GetMostBookedCarsAsync();
            return Ok(result);
        }

        [HttpGet("monthly-revenue")]
        public async Task<IActionResult> GetMonthlyRevenue()
        {
            var result = await _dashboardService.GetMonthlyRevenueAsync();
            return Ok(result);
        }

        [HttpGet("monthly-bookings")]
        public async Task<IActionResult> GetMonthlyBookings()
        {
            var result = await _dashboardService.GetMonthlyBookingsAsync();
            return Ok(result);
        }
    }
}