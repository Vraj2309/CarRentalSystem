using System.ComponentModel.DataAnnotations;

namespace CarRental.Models.DTOs.Booking
{
    public class UpdateBookingStatusDto
    {
        public int BookingId { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;
    }
}