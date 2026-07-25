using CarRental.Business.Interfaces;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.Location;
using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Business.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<IEnumerable<LocationDto>> GetAllAsync()
        {
            var locations = await _locationRepository.GetAllAsync();

            return locations.Select(x => new LocationDto
            {
                Id = x.Id,
                City = x.City,
                State = x.State,
                Country = x.Country
            });
        }

        public async Task<LocationDto?> GetByIdAsync(int id)
        {
            var location = await _locationRepository.GetAsync(x => x.Id == id);

            if (location == null)
                return null;

            return new LocationDto
            {
                Id = location.Id,
                City = location.City,
                State = location.State,
                Country = location.Country
            };
        }

        public async Task CreateAsync(CreateLocationDto dto)
        {
            Location location = new()
            {
                City = dto.City,
                State = dto.State,
                Country = dto.Country
            };

            await _locationRepository.AddAsync(location);
            await _locationRepository.SaveAsync();
        }

        public async Task UpdateAsync(UpdateLocationDto dto)
        {
            var location = await _locationRepository.GetAsync(x => x.Id == dto.Id);

            if (location == null)
                return;

            location.City = dto.City;
            location.State = dto.State;
            location.Country = dto.Country;

            _locationRepository.Update(location);
            await _locationRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var location = await _locationRepository.GetAsync(x => x.Id == id);

            if (location == null)
                return;

            _locationRepository.Remove(location);
            await _locationRepository.SaveAsync();
        }
    }
}
