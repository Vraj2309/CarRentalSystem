using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Car
{
    public class CarDto
    {
        public int Id { get; set; }

        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public decimal PricePerDay { get; set; }

        public string FuelType { get; set; } = string.Empty;

        public string Transmission { get; set; } = string.Empty;

        public int Seats { get; set; }

        public int Mileage { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; }

        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public int LocationId { get; set; }
        public string LocationCity { get; set; } = string.Empty;
    }
}
