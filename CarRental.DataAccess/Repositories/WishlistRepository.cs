using CarRental.DataAccess.Data;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.DataAccess.Repositories
{
    public class WishlistRepository : Repository<Wishlist>, IWishlistRepository
    {
        private readonly ApplicationDbContext _context;

        public WishlistRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Wishlist>> GetWishlistByUserIdAsync(string userId)
        {
            return await _context.Wishlists
                .Include(w => w.Car)
                    .ThenInclude(c => c.Brand)
                .Where(w => w.UserId == userId)
                .ToListAsync();
        }

        public async Task<Wishlist?> GetByUserAndCarAsync(string userId, int carId)
        {
            return await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId && w.CarId == carId);
        }   
    }
}
