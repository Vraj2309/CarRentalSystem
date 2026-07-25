using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Coupon;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private readonly ICouponService _couponService;

        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var coupons = await _couponService.GetAllAsync();
            return Ok(coupons);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var coupon = await _couponService.GetByIdAsync(id);

            if (coupon == null)
                return NotFound();

            return Ok(coupon);
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var coupon = await _couponService.GetByCodeAsync(code);

            if (coupon == null)
                return NotFound();

            return Ok(coupon);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCouponDto dto)
        {
            await _couponService.CreateAsync(dto);
            return Ok("Coupon created successfully.");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCouponDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            await _couponService.UpdateAsync(dto);
            return Ok("Coupon updated successfully.");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _couponService.DeleteAsync(id);
            return Ok("Coupon deleted successfully.");
        }
    }
}