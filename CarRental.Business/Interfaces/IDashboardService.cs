using CarRental.Models.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();

        Task<RevenueDto> GetRevenueAsync();

        Task<List<RecentBookingDto>> GetRecentBookingsAsync();

        Task<BookingStatisticsDto> GetBookingStatisticsAsync();

        Task<List<TopRatedCarDto>> GetTopRatedCarsAsync();

        Task<List<MostBookedCarDto>> GetMostBookedCarsAsync();

        Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync();

        Task<List<MonthlyBookingDto>> GetMonthlyBookingsAsync();
    }
}
