namespace CarRental.Models.Common
{
    public class CarQueryParams : PaginationParams
    {
        public int? BrandId { get; set; }

        public int? CategoryId { get; set; }

        public int? LocationId { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public string? Model { get; set; }

        public bool? IsAvailable { get; set; }

        public string? SortBy { get; set; } = "Model";

        public bool Descending { get; set; } = false;
    }
}