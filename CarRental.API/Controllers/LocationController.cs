using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Location;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var locations = await _locationService.GetAllAsync();
            return Ok(locations);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var location = await _locationService.GetByIdAsync(id);

            if (location == null)
                return NotFound();

            return Ok(location);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLocationDto dto)
        {
            await _locationService.CreateAsync(dto);
            return Ok("Location Created Successfully");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateLocationDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            await _locationService.UpdateAsync(dto);
            return Ok("Location Updated Successfully");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _locationService.DeleteAsync(id);
            return Ok("Location Deleted Successfully");
        }
    }
}