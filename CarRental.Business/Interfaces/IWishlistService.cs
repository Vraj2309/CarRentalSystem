using CarRental.Models.DTOs.WishList;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface IWishlistService
    {
        Task<List<WishlistDto>> GetWishlistByUserIdAsync(string userId);

        Task AddToWishlistAsync(CreateWishlistDto dto, string userId);

        Task RemoveFromWishlistAsync(string userId, int carId);
    }
}
