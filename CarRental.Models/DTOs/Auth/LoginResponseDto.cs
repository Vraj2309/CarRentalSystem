using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Models.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }
}
