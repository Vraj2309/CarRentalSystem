namespace CarRental.Models.DTOs.Booking
{
    public class BookingAvailabilityDto
    {
        public int CarId { get; set; }

        public DateTime PickupDate { get; set; }

        public DateTime ReturnDate { get; set; }

        public bool IsAvailable { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}