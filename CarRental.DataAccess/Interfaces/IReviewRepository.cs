using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.DataAccess.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetAllAsync();

        Task<Review?> GetByIdAsync(int id);

        Task<List<Review>> GetReviewsByCarIdAsync(int carId);

        Task AddAsync(Review review);

        Task UpdateAsync(Review review);

        Task DeleteAsync(Review review);

        Task<double> GetAverageRatingAsync(int carId);

        Task SaveAsync();
    }
}
