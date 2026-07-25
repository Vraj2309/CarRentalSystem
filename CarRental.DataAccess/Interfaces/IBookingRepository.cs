using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.DataAccess.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        void Update(Booking booking);

        Task<bool> IsCarAvailableAsync(int carId,DateTime pickupDate,DateTime returnDate);

        Task<List<Booking>> GetBookingsByUserAsync(string userId);

        Task<Booking?> GetBookingByIdAsync(int id);
    }
}
