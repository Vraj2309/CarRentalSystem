using CarRental.Business.Interfaces;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.WishList;
using CarRental.Models.Entities;

namespace CarRental.Business.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;

        public WishlistService(IWishlistRepository wishlistRepository)
        {
            _wishlistRepository = wishlistRepository;
        }

        public async Task<List<WishlistDto>> GetWishlistByUserIdAsync(string userId)
        {
            var wishlist = await _wishlistRepository.GetWishlistByUserIdAsync(userId);

            return wishlist.Select(w => new WishlistDto
            {
                Id = w.Id,
                CarId = w.CarId,
                CarModel = w.Car.Model,
                BrandName = w.Car.Brand.Name,
                PricePerDay = w.Car.PricePerDay,
                ImageUrl = w.Car.ImageUrl
            }).ToList();
        }

        public async Task AddToWishlistAsync(CreateWishlistDto dto, string userId)
        {
            Wishlist wishlist = new()
            {
                UserId = userId,
                CarId = dto.CarId
            };

            await _wishlistRepository.AddAsync(wishlist);
            await _wishlistRepository.SaveAsync();
        }

        public async Task RemoveFromWishlistAsync(string userId, int carId)
        {
            var wishlist = await _wishlistRepository
                .GetByUserAndCarAsync(userId, carId);

            if (wishlist == null)
                throw new Exception("Wishlist item not found.");

            _wishlistRepository.Remove(wishlist);
            await _wishlistRepository.SaveAsync();
        }
    }
}