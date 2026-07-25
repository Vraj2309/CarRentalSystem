using CarRental.Models.Entities;

namespace CarRental.DataAccess.Interfaces
{
    public interface ICouponRepository : IRepository<Coupon>
    {
        Task<Coupon?> GetByCodeAsync(string code);
    }
}