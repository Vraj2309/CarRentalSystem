using CarRental.Models.Common;
using CarRental.Models.DTOs.Car;
using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.DataAccess.Interfaces
{
    public interface ICarRepository : IRepository<Car>
    {
        void Update(Car car);
        Task<IEnumerable<Car>> SearchAsync(CarFilterDto filter);

        Task<PagedResult<Car>> GetPagedAsync(CarQueryParams queryParams);
    }
}
