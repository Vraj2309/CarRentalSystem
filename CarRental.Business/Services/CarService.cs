using CarRental.Business.Interfaces;
using CarRental.DataAccess.Interfaces;
using CarRental.DataAccess.Repositories;
using CarRental.Models.Common;
using CarRental.Models.DTOs.Car;
using CarRental.Models.Entities;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public CarService(ICarRepository carRepository,IWebHostEnvironment webHostEnvironment)
        {
            _carRepository = carRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<PagedResult<CarDto>> GetAllAsync(CarQueryParams queryParams)
        {
            var result = await _carRepository.GetPagedAsync(queryParams);

            return new PagedResult<CarDto>
            {
                Items = result.Items.Select(car => new CarDto
                {
                    Id = car.Id,
                    Model = car.Model,
                    Year = car.Year,
                    PricePerDay = car.PricePerDay,
                    FuelType = car.FuelType,
                    Transmission = car.Transmission,
                    Seats = car.Seats,
                    Mileage = car.Mileage,
                    Description = car.Description,
                    ImageUrl = car.ImageUrl,
                    IsAvailable = car.IsAvailable,

                    BrandId = car.BrandId,
                    BrandName = car.Brand.Name,

                    CategoryId = car.CategoryId,
                    CategoryName = car.Category.Name,

                    LocationId = car.LocationId,
                    LocationCity = car.Location.City
                }).ToList(),

                TotalCount = result.TotalCount,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }

        public async Task<IEnumerable<CarDto>> SearchAsync(CarFilterDto filter)
        {
            var cars = await _carRepository.SearchAsync(filter);

            return cars.Select(x => new CarDto
            {
                Id = x.Id,
                Model = x.Model,
                Year = x.Year,
                PricePerDay = x.PricePerDay,
                FuelType = x.FuelType,
                Transmission = x.Transmission,
                Seats = x.Seats,
                Mileage = x.Mileage,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                IsAvailable = x.IsAvailable,

                BrandId = x.BrandId,
                BrandName = x.Brand.Name,

                CategoryId = x.CategoryId,
                CategoryName = x.Category.Name,

                LocationId = x.LocationId,
                LocationCity = x.Location.City
            });
        }
        public async Task<CarDto?> GetByIdAsync(int id)
        {
            var car = await _carRepository.GetAsync(
                x => x.Id == id,
                includeProperties: "Brand,Category,Location");

            if (car == null)
            {
                return null;
            }

            return new CarDto
            {
                Id = car.Id,
                Model = car.Model,
                Year = car.Year,
                PricePerDay = car.PricePerDay,
                FuelType = car.FuelType,
                Transmission = car.Transmission,
                Seats = car.Seats,
                Mileage = car.Mileage,
                Description = car.Description,
                ImageUrl = car.ImageUrl,
                IsAvailable = car.IsAvailable,

                BrandId = car.BrandId,
                BrandName = car.Brand.Name,

                CategoryId = car.CategoryId,
                CategoryName = car.Category.Name,

                LocationId = car.LocationId,
                LocationCity = car.Location.City
            };
        }



        public async Task CreateAsync(CreateCarDto dto)
        {
            string? imageUrl = null;

            if (dto.Image != null)
            {
                string uploadsFolder = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "images",
                    "cars");

                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(dto.Image.FileName);

                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(fileStream);
                }

                imageUrl = "/images/cars/" + uniqueFileName;
            }
            Car car = new()
            {
                Model = dto.Model,
                Year = dto.Year,
                PricePerDay = dto.PricePerDay,
                FuelType = dto.FuelType,
                Transmission = dto.Transmission,
                Seats = dto.Seats,
                Mileage = dto.Mileage,
                Description = dto.Description,
                IsAvailable = dto.IsAvailable,

                BrandId = dto.BrandId,
                CategoryId = dto.CategoryId,
                ImageUrl = imageUrl,
                LocationId = dto.LocationId
            };

            await _carRepository.AddAsync(car);
            await _carRepository.SaveAsync();
        }

        public async Task UpdateAsync(UpdateCarDto dto)
        {
            var car = await _carRepository.GetAsync(x => x.Id == dto.Id);

            if (car == null)
            {
                return;
            }

            car.Model = dto.Model;
            car.Year = dto.Year;
            car.PricePerDay = dto.PricePerDay;
            car.FuelType = dto.FuelType;
            car.Transmission = dto.Transmission;
            car.Seats = dto.Seats;
            car.Mileage = dto.Mileage;
            car.Description = dto.Description;
            if (dto.Image != null)
            {
                // Delete old image
                if (!string.IsNullOrEmpty(car.ImageUrl))
                {
                    string oldImagePath = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        car.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                    if (File.Exists(oldImagePath))
                    {
                        File.Delete(oldImagePath);
                    }
                }

                // Save new image
                string uploadsFolder = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    "images",
                    "cars");

                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(dto.Image.FileName);

                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(fileStream);
                }

                car.ImageUrl = "/images/cars/" + uniqueFileName;
            }
            car.IsAvailable = dto.IsAvailable;

            car.BrandId = dto.BrandId;
            car.CategoryId = dto.CategoryId;
            car.LocationId = dto.LocationId;

            _carRepository.Update(car);
            await _carRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var car = await _carRepository.GetAsync(x => x.Id == id);

            if (car == null)
            {
                return;
            }

            // Delete image from wwwroot
            if (!string.IsNullOrEmpty(car.ImageUrl))
            {
                string imagePath = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    car.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }

            _carRepository.Remove(car);
            await _carRepository.SaveAsync();
        }
    }
}
