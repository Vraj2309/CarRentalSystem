using CarRental.Business.Interfaces;
using CarRental.DataAccess.Data;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.Dashboard;
using CarRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            DashboardSummaryDto dashboard = new()
            {
                TotalCars = await _context.Cars.CountAsync(),

                AvailableCars = await _context.Cars
                    .CountAsync(x => x.IsAvailable),

                TotalBookings = await _context.Bookings.CountAsync(),

                TotalCustomers = await _context.Users.CountAsync(),

                TotalBrands = await _context.Brands.CountAsync(),

                TotalLocations = await _context.Locations.CountAsync()
            };

            return dashboard;
        }

        public async Task<RevenueDto> GetRevenueAsync()
        {
            var today = DateTime.Today;

            RevenueDto revenue = new()
            {
                TotalRevenue = await _context.Bookings
                    .SumAsync(x => (decimal?)x.TotalPrice) ?? 0,

                TodayRevenue = await _context.Bookings
                    .Where(x => x.CreatedAt.Date == today)
                    .SumAsync(x => (decimal?)x.TotalPrice) ?? 0
            };

            return revenue;
        }

        public async Task<List<RecentBookingDto>> GetRecentBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Car)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .Select(b => new RecentBookingDto
                {
                    BookingId = b.Id,
                    CustomerName = b.User.FirstName + " " + b.User.LastName,
                    CarName = b.Car.Model,
                    PickupDate = b.PickupDate,
                    ReturnDate = b.ReturnDate,
                    TotalPrice = b.TotalPrice,
                    Status = b.Status
                })
                .ToListAsync();
        }



        public async Task<BookingStatisticsDto> GetBookingStatisticsAsync()
        {
            return new BookingStatisticsDto
            {
                Pending = await _context.Bookings.CountAsync(b => b.Status == "Pending"),

                Confirmed = await _context.Bookings.CountAsync(b => b.Status == "Confirmed"),

                Completed = await _context.Bookings.CountAsync(b => b.Status == "Completed"),

                Cancelled = await _context.Bookings.CountAsync(b => b.Status == "Cancelled")
            };
        }

        public async Task<List<TopRatedCarDto>> GetTopRatedCarsAsync()
        {
            return await _context.Reviews
                .Include(r => r.Car)
                .GroupBy(r => new
                {
                    r.CarId,
                    r.Car.Model,
                    r.Car.ImageUrl
                })
                .Select(g => new TopRatedCarDto
                {
                    CarId = g.Key.CarId,
                    CarModel = g.Key.Model,
                    ImageUrl = g.Key.ImageUrl,
                    AverageRating = Math.Round(g.Average(x => x.Rating), 1),
                    TotalReviews = g.Count()
                })
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.TotalReviews)
                .Take(5)
                .ToListAsync();
        }

        public async Task<List<MostBookedCarDto>> GetMostBookedCarsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Car)
                .GroupBy(b => new
                {
                    b.CarId,
                    b.Car.Model,
                    b.Car.ImageUrl
                })
                .Select(g => new MostBookedCarDto
                {
                    CarId = g.Key.CarId,
                    CarModel = g.Key.Model,
                    ImageUrl = g.Key.ImageUrl,
                    TotalBookings = g.Count()
                })
                .OrderByDescending(x => x.TotalBookings)
                .Take(5)
                .ToListAsync();
        }

        public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync()
        {
            return await _context.Bookings
                .GroupBy(b => new
                {
                    b.CreatedAt.Year,
                    b.CreatedAt.Month
                })
                .Select(g => new MonthlyRevenueDto
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1)
                                .ToString("MMM yyyy"),

                    Revenue = g.Sum(x => x.TotalPrice)
                })
                .OrderBy(x => DateTime.ParseExact(
                    x.Month,
                    "MMM yyyy",
                    null))
                .ToListAsync();
        }

        public async Task<List<MonthlyBookingDto>> GetMonthlyBookingsAsync()
        {
            return await _context.Bookings
                .GroupBy(b => new
                {
                    b.CreatedAt.Year,
                    b.CreatedAt.Month
                })
                .Select(g => new MonthlyBookingDto
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1)
                        .ToString("MMM yyyy"),

                    TotalBookings = g.Count()
                })
                .OrderBy(x => DateTime.ParseExact(
                    x.Month,
                    "MMM yyyy",
                    null))
                .ToListAsync();
        }
    }
}
