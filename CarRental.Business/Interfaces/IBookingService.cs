using CarRental.Models.DTOs.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingDto>> GetAllAsync();
        Task<BookingDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateBookingDto dto, string userId);
        Task UpdateAsync(UpdateBookingDto dto);
        Task DeleteAsync(int id);

        Task<BookingAvailabilityDto> CheckAvailabilityAsync(int carId,DateTime pickupDate,DateTime returnDate);

        Task<List<UserBookingDto>> GetUserBookingsAsync(string userId);

        Task UpdateBookingStatusAsync(UpdateBookingStatusDto dto);
    }
}
