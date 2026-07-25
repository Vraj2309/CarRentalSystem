using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CarRental.Models.Entities
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        [Required]
        public decimal PricePerDay { get; set; }

        [Required]
        [MaxLength(30)]
        public string FuelType { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Transmission { get; set; } = string.Empty;

        [Required]
        public int Seats { get; set; }

        public int Mileage { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; } = true;

        //Foreign Keys
        public int BrandId { get; set; }

        public int CategoryId { get; set; }

        public int LocationId { get; set; }

        //Navigation Property
        [ForeignKey(nameof(BrandId))]
        public Brand Brand { get; set; } = null!;

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        [ForeignKey(nameof(LocationId))]
        public Location Location { get; set; } = null!;

    }
}
