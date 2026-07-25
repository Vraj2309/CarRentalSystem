using CarRental.Models.Entities;

namespace CarRental.DataAccess.Interfaces
{
    public interface IWishlistRepository : IRepository<Wishlist>
    {
        Task<List<Wishlist>> GetWishlistByUserIdAsync(string userId);

        Task<Wishlist?> GetByUserAndCarAsync(string userId, int carId);
    }
}