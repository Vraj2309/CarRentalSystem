namespace CarRental.Models.DTOs.Booking
{
    public class UserBookingDto
    {
        public int BookingId { get; set; }

        public int CarId { get; set; }

        public string CarModel { get; set; } = string.Empty;

        public string? CarImage { get; set; }

        public DateTime PickupDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}