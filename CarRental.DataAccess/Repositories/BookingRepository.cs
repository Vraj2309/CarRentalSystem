using CarRental.DataAccess.Data;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.DataAccess.Repositories
{
    public class BookingRepository : Repository<Booking>,IBookingRepository
    {
        private readonly ApplicationDbContext _db;

        public BookingRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Booking booking)
        {
            _db.Bookings.Update(booking);
        }

        public async Task<bool> IsCarAvailableAsync(int carId,DateTime pickupDate,DateTime returnDate)
        {
            return !await _db.Bookings.AnyAsync(b =>
                b.CarId == carId &&
                b.Status != "Cancelled" &&
                pickupDate < b.ReturnDate &&
                returnDate > b.PickupDate);
        }

        public async Task<List<Booking>> GetBookingsByUserAsync(string userId)
        {
            return await _db.Bookings
                .Include(b => b.Car)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.PickupDate)
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
