namespace CarRental.Models.DTOs.Dashboard
{
    public class MonthlyBookingDto
    {
        public string Month { get; set; } = string.Empty;

        public int TotalBookings { get; set; }
    }
}