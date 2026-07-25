namespace CarRental.Models.DTOs.Dashboard
{
    public class MostBookedCarDto
    {
        public int CarId { get; set; }

        public string CarModel { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int TotalBookings { get; set; }
    }
}