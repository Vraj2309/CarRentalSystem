namespace CarRental.Models.DTOs.Dashboard
{
    public class TopRatedCarDto
    {
        public int CarId { get; set; }

        public string CarModel { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public double AverageRating { get; set; }

        public int TotalReviews { get; set; }
    }
}