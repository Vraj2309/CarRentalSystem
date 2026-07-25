using CarRental.Models.Common;
using CarRental.Models.DTOs.Car;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface ICarService
    {
        Task<PagedResult<CarDto>> GetAllAsync(CarQueryParams queryParams);

        Task<CarDto?> GetByIdAsync(int id);

        Task<IEnumerable<CarDto>> SearchAsync(CarFilterDto filter);

        Task CreateAsync(CreateCarDto dto);

        Task UpdateAsync(UpdateCarDto dto);

        Task DeleteAsync(int id);
    }
}
