using CarRental.Business.Interfaces;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.Coupon;
using CarRental.Models.Entities;

namespace CarRental.Business.Services
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepository _couponRepository;

        public CouponService(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }

        public async Task<List<CouponDto>> GetAllAsync()
        {
            var coupons = await _couponRepository.GetAllAsync();

            return coupons.Select(c => new CouponDto
            {
                Id = c.Id,
                Code = c.Code,
                DiscountPercentage = c.DiscountPercentage,
                ExpiryDate = c.ExpiryDate,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<CouponDto?> GetByIdAsync(int id)
        {
            var coupon = await _couponRepository.GetAsync(c => c.Id == id);

            if (coupon == null)
                return null;

            return new CouponDto
            {
                Id = coupon.Id,
                Code = coupon.Code,
                DiscountPercentage = coupon.DiscountPercentage,
                ExpiryDate = coupon.ExpiryDate,
                IsActive = coupon.IsActive
            };
        }

        public async Task<CouponDto?> GetByCodeAsync(string code)
        {
            var coupon = await _couponRepository.GetByCodeAsync(code);

            if (coupon == null)
                return null;

            return new CouponDto
            {
                Id = coupon.Id,
                Code = coupon.Code,
                DiscountPercentage = coupon.DiscountPercentage,
                ExpiryDate = coupon.ExpiryDate,
                IsActive = coupon.IsActive
            };
        }

        public async Task CreateAsync(CreateCouponDto dto)
        {
            var exists = await _couponRepository.GetByCodeAsync(dto.Code);

            if (exists != null)
                throw new Exception("Coupon already exists.");

            Coupon coupon = new()
            {
                Code = dto.Code,
                DiscountPercentage = dto.DiscountPercentage,
                ExpiryDate = dto.ExpiryDate,
                IsActive = true
            };

            await _couponRepository.AddAsync(coupon);
            await _couponRepository.SaveAsync();
        }

        public async Task UpdateAsync(UpdateCouponDto dto)
        {
            var coupon = await _couponRepository.GetAsync(c => c.Id == dto.Id);

            if (coupon == null)
                throw new Exception("Coupon not found.");

            coupon.Code = dto.Code;
            coupon.DiscountPercentage = dto.DiscountPercentage;
            coupon.ExpiryDate = dto.ExpiryDate;
            coupon.IsActive = dto.IsActive;

            await _couponRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var coupon = await _couponRepository.GetAsync(c => c.Id == id);

            if (coupon == null)
                throw new Exception("Coupon not found.");

            _couponRepository.Remove(coupon);
            await _couponRepository.SaveAsync();
        }
    }
}