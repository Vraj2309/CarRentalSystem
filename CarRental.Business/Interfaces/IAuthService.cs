using System;
using System.Collections.Generic;
using System.Text;
using CarRental.Models.DTOs.Auth;
namespace CarRental.Business.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);

    }
}
