using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Coupon
{
    public class CouponDto
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public decimal DiscountPercentage { get; set; }

        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; }
    }
}
