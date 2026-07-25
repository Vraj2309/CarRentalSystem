using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.Responses
{
    public class ApiResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public Object? Data { get; set; }

    }
}
