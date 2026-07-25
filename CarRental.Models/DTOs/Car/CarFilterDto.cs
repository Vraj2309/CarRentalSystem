using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Car
{
    public class CarFilterDto
    {
        public string? Model { get; set; }

        public int? BrandId { get; set; }

        public int? CategoryId { get; set; }

        public int? LocationId { get; set; }

        public string? FuelType { get; set; }

        public string? Transmission { get; set; }

        public int? Seats { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public bool? IsAvailable { get; set; }
    }
}
