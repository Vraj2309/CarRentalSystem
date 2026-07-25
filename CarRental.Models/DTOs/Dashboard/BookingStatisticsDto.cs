namespace CarRental.Models.DTOs.Dashboard
{
    public class BookingStatisticsDto
    {
        public int Pending { get; set; }

        public int Confirmed { get; set; }

        public int Completed { get; set; }

        public int Cancelled { get; set; }
    }
}