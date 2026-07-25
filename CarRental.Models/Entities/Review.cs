using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.Entities
{
    public class Review
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int CarId { get; set; }

        public int Rating { get; set; }      // 1-5

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; } = null!;

        public Car Car { get; set; } = null!;
    }
}
