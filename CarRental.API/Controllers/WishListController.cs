using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.WishList;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarRental.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        // Get wishlist by user
        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var wishlist = await _wishlistService.GetWishlistByUserIdAsync(userId!);

            return Ok(wishlist);
        }

        // Add to wishlist
        [HttpPost]
        public async Task<IActionResult> Add(CreateWishlistDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            await _wishlistService.AddToWishlistAsync(dto, userId!);

            return Ok("Car added to wishlist successfully.");
        }

        // Remove from wishlist
        [HttpDelete("{carId}")]
        public async Task<IActionResult> Remove(int carId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            await _wishlistService.RemoveFromWishlistAsync(userId!, carId);

            return Ok("Car removed from wishlist successfully.");
        }
    }
}