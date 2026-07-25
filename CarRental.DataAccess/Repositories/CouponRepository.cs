using CarRental.DataAccess.Data;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarRental.DataAccess.Repositories
{
    public class CouponRepository : Repository<Coupon>, ICouponRepository
    {
        private readonly ApplicationDbContext _context;

        public CouponRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Coupon?> GetByCodeAsync(string code)
        {
            return await _context.Coupons
                .FirstOrDefaultAsync(c => c.Code == code);
        }
    }
}