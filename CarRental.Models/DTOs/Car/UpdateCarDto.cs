using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace CarRental.Models.DTOs.Car
{
    public class UpdateCarDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        [Required]
        public decimal PricePerDay { get; set; }

        [Required]
        public string FuelType { get; set; } = string.Empty;

        [Required]
        public string Transmission { get; set; } = string.Empty;

        [Required]
        public int Seats { get; set; }

        public int Mileage { get; set; }

        public string? Description { get; set; }

        public bool IsAvailable { get; set; }

        [Required]
        public int BrandId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int LocationId { get; set; }

        public IFormFile? Image { get; set; }
    }
}
