using CarRental.DataAccess.Data;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.Common;
using CarRental.Models.DTOs.Car;
using CarRental.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;   
using System.Collections.Generic;
using System.Text;
namespace CarRental.DataAccess.Repositories
{
    public class CarRepository : Repository<Car>,ICarRepository
    {
        private readonly ApplicationDbContext _db;

        public CarRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Car car)
        {
            _db.Cars.Update(car);
        }

        public async Task<IEnumerable<Car>> SearchAsync(CarFilterDto filter)
        {
            IQueryable<Car> query = _db.Cars
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.Location);

            // Search by Model
            if (!string.IsNullOrWhiteSpace(filter.Model))
            {
                query = query.Where(c => c.Model.Contains(filter.Model));
            }

            // Filter by Brand
            if (filter.BrandId.HasValue)
            {
                query = query.Where(c => c.BrandId == filter.BrandId.Value);
            }

            // Filter by Category
            if (filter.CategoryId.HasValue)
            {
                query = query.Where(c => c.CategoryId == filter.CategoryId.Value);
            }

            // Filter by Location
            if (filter.LocationId.HasValue)
            {
                query = query.Where(c => c.LocationId == filter.LocationId.Value);
            }

            // Filter by Fuel Type
            if (!string.IsNullOrWhiteSpace(filter.FuelType))
            {
                query = query.Where(c => c.FuelType == filter.FuelType);
            }

            // Filter by Transmission
            if (!string.IsNullOrWhiteSpace(filter.Transmission))
            {
                query = query.Where(c => c.Transmission == filter.Transmission);
            }

            // Filter by Seats
            if (filter.Seats.HasValue)
            {
                query = query.Where(c => c.Seats == filter.Seats.Value);
            }

            // Minimum Price
            if (filter.MinPrice.HasValue)
            {
                query = query.Where(c => c.PricePerDay >= filter.MinPrice.Value);
            }

            // Maximum Price
            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(c => c.PricePerDay <= filter.MaxPrice.Value);
            }

            // Available Cars
            if (filter.IsAvailable.HasValue)
            {
                query = query.Where(c => c.IsAvailable == filter.IsAvailable.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<PagedResult<Car>> GetPagedAsync(CarQueryParams queryParams)
        {
            var query = _db.Cars
                .Include(c => c.Brand)
                .Include(c => c.Category)
                .Include(c => c.Location)
                .AsQueryable();

            // Filtering
            if (queryParams.BrandId.HasValue)
                query = query.Where(c => c.BrandId == queryParams.BrandId);

            if (queryParams.CategoryId.HasValue)
                query = query.Where(c => c.CategoryId == queryParams.CategoryId);

            if (queryParams.LocationId.HasValue)
                query = query.Where(c => c.LocationId == queryParams.LocationId);

            if (queryParams.IsAvailable.HasValue)
                query = query.Where(c => c.IsAvailable == queryParams.IsAvailable);

            if (!string.IsNullOrWhiteSpace(queryParams.Model))
                query = query.Where(c => c.Model.Contains(queryParams.Model));

            if (queryParams.MinPrice.HasValue)
                query = query.Where(c => c.PricePerDay >= queryParams.MinPrice);

            if (queryParams.MaxPrice.HasValue)
                query = query.Where(c => c.PricePerDay <= queryParams.MaxPrice);

            // Sorting
            query = queryParams.SortBy?.ToLower() switch
            {
                "price" or "priceperday" =>
                    queryParams.Descending
                        ? query.OrderByDescending(c => c.PricePerDay)
                        : query.OrderBy(c => c.PricePerDay),

                "year" =>
                    queryParams.Descending
                        ? query.OrderByDescending(c => c.Year)
                        : query.OrderBy(c => c.Year),

                _ =>
                    queryParams.Descending
                        ? query.OrderByDescending(c => c.Model)
                        : query.OrderBy(c => c.Model)
            };

            var totalCount = await query.CountAsync();

            var cars = await query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToListAsync();

            return new PagedResult<Car>
            {
                Items = cars,
                TotalCount = totalCount,
                CurrentPage = queryParams.PageNumber,
                PageSize = queryParams.PageSize
            };
        }
    }
}
