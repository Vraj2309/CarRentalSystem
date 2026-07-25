using CarRental.Models.DTOs.Review;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface IReviewService
    {
        Task<List<ReviewDto>> GetAllAsync();

        Task<ReviewDto?> GetByIdAsync(int id);

        Task<List<ReviewDto>> GetReviewsByCarIdAsync(int carId);

        Task<double> GetAverageRatingAsync(int carId);

        Task CreateAsync(CreateReviewDto dto, string userId);

        Task UpdateAsync(UpdateReviewDto dto);

        Task DeleteAsync(int id);
    }
}
