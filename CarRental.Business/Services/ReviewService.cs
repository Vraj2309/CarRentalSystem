using CarRental.Business.Interfaces;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.Review;
using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<List<ReviewDto>> GetAllAsync()
        {
            var reviews = await _reviewRepository.GetAllAsync();

            return reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                CarId = r.CarId,
                UserName = r.User.FirstName + " " + r.User.LastName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        public async Task<ReviewDto?> GetByIdAsync(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
                return null;

            return new ReviewDto
            {
                Id = review.Id,
                CarId = review.CarId,
                UserName = review.User.FirstName + " " + review.User.LastName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }

        public async Task<List<ReviewDto>> GetReviewsByCarIdAsync(int carId)
        {
            var reviews = await _reviewRepository.GetReviewsByCarIdAsync(carId);

            return reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                CarId = r.CarId,
                UserName = r.User.FirstName + " " + r.User.LastName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            }).ToList();
        }

        public async Task<double> GetAverageRatingAsync(int carId)
        {
            return await _reviewRepository.GetAverageRatingAsync(carId);
        }

        public async Task CreateAsync(CreateReviewDto dto, string userId)
        {
            Review review = new()
            {
                UserId = userId,
                CarId = dto.CarId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveAsync();
        }

        public async Task UpdateAsync(UpdateReviewDto dto)
        {
            var review = await _reviewRepository.GetByIdAsync(dto.Id);

            if (review == null)
                throw new Exception("Review not found.");

            review.Rating = dto.Rating;
            review.Comment = dto.Comment;

            await _reviewRepository.UpdateAsync(review);
            await _reviewRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);

            if (review == null)
                throw new Exception("Review not found.");

            await _reviewRepository.DeleteAsync(review);
            await _reviewRepository.SaveAsync();
        }
    }
}
