using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarRental.Models.DTOs.Coupon
{
    public class UpdateCouponDto
    {
        public int Id { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Range(1, 100)]
        public decimal DiscountPercentage { get; set; }

        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; }
    }
}
