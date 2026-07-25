using CarRental.Business.Interfaces;
using CarRental.Models.Common;
using CarRental.Models.DTOs.Car;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarController(ICarService carService)
        {
            _carService = carService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CarQueryParams queryParams)
        {
            var cars = await _carService.GetAllAsync(queryParams);
            return Ok(cars);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var car = await _carService.GetByIdAsync(id);

            if (car == null)
                return NotFound();

            return Ok(car);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] CarFilterDto filter)
        {
            var cars = await _carService.SearchAsync(filter);
            return Ok(cars);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] CreateCarDto dto)
        {
            await _carService.CreateAsync(dto);
            return Ok("Car Created Successfully");
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateCarDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            await _carService.UpdateAsync(dto);
            return Ok("Car Updated Successfully");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _carService.DeleteAsync(id);
            return Ok("Car Deleted Successfully");
        }
    }
}
