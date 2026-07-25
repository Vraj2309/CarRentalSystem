using CarRental.Models.DTOs.Coupon;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface ICouponService
    {
        Task<List<CouponDto>> GetAllAsync();

        Task<CouponDto?> GetByIdAsync(int id);

        Task CreateAsync(CreateCouponDto dto);

        Task UpdateAsync(UpdateCouponDto dto);

        Task DeleteAsync(int id);

        Task<CouponDto?> GetByCodeAsync(string code);
    }
}
