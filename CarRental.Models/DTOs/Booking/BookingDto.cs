using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Booking
{
    public class BookingDto
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public int CarId { get; set; }

        public string CarModel { get; set; } = string.Empty;

        public DateTime PickupDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
