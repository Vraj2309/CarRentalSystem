using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Review
{
    public class ReviewDto
    {
        public int Id { get; set; }

        public int CarId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
