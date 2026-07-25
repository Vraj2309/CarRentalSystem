using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Dashboard
{
    public class RecentBookingDto
    {
        public int BookingId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CarName { get; set; } = string.Empty;

        public DateTime PickupDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
