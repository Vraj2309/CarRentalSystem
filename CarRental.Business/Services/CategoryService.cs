using CarRental.Business.Interfaces;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.Category;
using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            return categories.Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name
            });
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetAsync(x => x.Id == id);

            if (category == null)
            {
                return null;
            }

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public async Task CreateAsync(CreateCategoryDto dto)
        {
            Category category = new()
            {
                Name = dto.Name
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveAsync();
        }

        public async Task UpdateAsync(UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetAsync(x => x.Id == dto.Id);

            if (category == null)
            {
                return;
            }

            category.Name = dto.Name;

            _categoryRepository.Update(category);
            await _categoryRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _categoryRepository.GetAsync(x => x.Id == id);

            if (category == null)
            {
                return;
            }

            _categoryRepository.Remove(category);
            await _categoryRepository.SaveAsync();
        }
    }
}
