using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Location
{
    public class LocationDto
    {
        public int Id { get; set; }

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;
    }
}
