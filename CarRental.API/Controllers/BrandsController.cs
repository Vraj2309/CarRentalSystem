using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Brand;
using CarRental.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _brandService.GetAllAsync();
            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Brands Retrieved Successfully.",
                Data = brands
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult>Get(int id)
        {
            var brand = await _brandService.GetByIdAsync(id);
            if (brand == null)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Brand Not Found."
                });
            }
            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Brand Retrieved Successfully.",
                Data = brand
            });
        }

        [HttpPost]
        public async Task<IActionResult>Create(CreateBrandDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Validation Failed.",
                    Data = ModelState
                });
            }
            await _brandService.CreateAsync(dto);
            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Brand Created Successfully.",
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult>update(int id,UpdateBrandDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Id Mismatch"
                });
            }
            await _brandService.UpdateAsync(dto);
            return Ok(new ApiResponse
            {
                Success=true,
                Message="Brand Updated Successfully.",
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult>Delete(int id)
        {
            await _brandService.DeleteAsync(id);
            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Brand Deleted Successfully."
            });
        }
        }
}
