using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.WishList
{
    public class WishlistDto
    {
        public int Id { get; set; }

        public int CarId { get; set; }

        public string CarModel { get; set; } = string.Empty;

        public string BrandName { get; set; } = string.Empty;

        public decimal PricePerDay { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
