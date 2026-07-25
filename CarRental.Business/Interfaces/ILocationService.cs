using CarRental.Models.DTOs.Location;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationDto>> GetAllAsync();
        Task<LocationDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateLocationDto dto);
        Task UpdateAsync(UpdateLocationDto dto);
        Task DeleteAsync(int id);
    }
}
