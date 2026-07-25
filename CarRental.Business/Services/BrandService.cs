using CarRental.Business.Interfaces;
using CarRental.DataAccess.Data;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.Brand;
using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Services
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;

        public BrandService(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task<IEnumerable<BrandDto>> GetAllAsync()
        {
            var brands = await _brandRepository.GetAllAsync();

            return brands.Select(X => new BrandDto
            {
                Id = X.Id,
                Name = X.Name
            });
        }

        public async Task<BrandDto?> GetByIdAsync(int id)
        {
            var brand = await _brandRepository.GetAsync(X => X.Id == id);
            if (brand == null)
            {
                return null;
            }
            return new BrandDto
            {
                Id = brand.Id,
                Name = brand.Name
            };
        }

        public async Task CreateAsync(CreateBrandDto dto)
        {
            Brand brand = new()
            {
                Name = dto.Name
            };
            await _brandRepository.AddAsync(brand);
            await _brandRepository.SaveAsync();
        }

        public async Task UpdateAsync(UpdateBrandDto dto)
        {
            var brand = await _brandRepository.GetAsync(x => x.Id == dto.Id);
            if (brand == null)
            {
                return;
            }
            brand.Name = dto.Name;
            _brandRepository.Update(brand);
            await _brandRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var brand = await _brandRepository.GetAsync(x => x.Id == id);
            if (brand == null)
            {
                return;
            }
            _brandRepository.Remove(brand);
            await _brandRepository.SaveAsync();
        }
    }
}
