using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarRental.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bookings = await _bookingService.GetAllAsync();
            return Ok(bookings);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            return Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            await _bookingService.CreateAsync(dto, userId!);
            return Ok("Booking Created Successfully.");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateBookingDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            await _bookingService.UpdateAsync(dto);
            return Ok("Booking Updated Successfully.");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookingService.DeleteAsync(id);
            return Ok("Booking Deleted Successfully.");
        }

        [HttpGet("check-availability")]
        public async Task<IActionResult> CheckAvailability(
    int carId,
    DateTime pickupDate,
    DateTime returnDate)
        {
            if (pickupDate == default || returnDate == default)
                return BadRequest("PickupDate and ReturnDate are required.");

            if (pickupDate >= returnDate)
                return BadRequest("ReturnDate must be after PickupDate.");

            var result = await _bookingService.CheckAvailabilityAsync(
                carId,
                pickupDate,
                returnDate);

            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserBookings(string userId)
        {
            var bookings = await _bookingService.GetUserBookingsAsync(userId);
            return Ok(bookings);
        }

        [HttpPatch("status")]
        public async Task<IActionResult> UpdateStatus(UpdateBookingStatusDto dto)
        {
            await _bookingService.UpdateBookingStatusAsync(dto);
            return Ok("Booking status updated successfully.");
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                Email = User.FindFirst(ClaimTypes.Email)?.Value,
                UserName = User.Identity?.Name
            });
        }
    }
}   