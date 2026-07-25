using CarRental.Models.DTOs.Brand;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Interfaces
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandDto>> GetAllAsync();
        Task<BrandDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateBrandDto dto);
        Task UpdateAsync(UpdateBrandDto dto);
        Task DeleteAsync(int id);
    }
}
