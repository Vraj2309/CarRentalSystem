using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {       
        public int TotalCars { get; set; }

        public int AvailableCars { get; set; }

        public int TotalBookings { get; set; }

        public int TotalCustomers { get; set; }

        public int TotalBrands { get; set; }

        public int TotalLocations { get; set; }
    }
}
