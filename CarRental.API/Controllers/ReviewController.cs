using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Review;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarRental.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _reviewService.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var review = await _reviewService.GetByIdAsync(id);

            if (review == null)
                return NotFound();

            return Ok(review);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateReviewDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            await _reviewService.CreateAsync(dto, userId!);

            return Ok("Review Added Successfully.");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateReviewDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            await _reviewService.UpdateAsync(dto);

            return Ok("Review Updated Successfully.");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _reviewService.DeleteAsync(id);
            return Ok("Review Deleted Successfully.");
        }

        [HttpGet("car/{carId}")]
        public async Task<IActionResult> GetByCar(int carId)
        {
            return Ok(await _reviewService.GetReviewsByCarIdAsync(carId));
        }

        [HttpGet("average/{carId}")]
        public async Task<IActionResult> GetAverageRating(int carId)
        {
            return Ok(await _reviewService.GetAverageRatingAsync(carId));
        }
    }
}