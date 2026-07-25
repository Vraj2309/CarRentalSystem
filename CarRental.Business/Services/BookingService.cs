using CarRental.Business.Interfaces;
using CarRental.DataAccess.Interfaces;
using CarRental.Models.DTOs.Booking;
using CarRental.Models.Entities;

namespace CarRental.Business.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ICarRepository _carRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            ICarRepository carRepository)
        {
            _bookingRepository = bookingRepository;
            _carRepository = carRepository;
        }

        public async Task<IEnumerable<BookingDto>> GetAllAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync(
                includeProperties: "User,Car");

            return bookings.Select(x => new BookingDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = $"{x.User.FirstName} {x.User.LastName}",
                CarId = x.CarId,
                CarModel = x.Car.Model,
                PickupDate = x.PickupDate,
                ReturnDate = x.ReturnDate,
                TotalPrice = x.TotalPrice,
                Status = x.Status
            });
        }

        public async Task<BookingDto?> GetByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetAsync(
                x => x.Id == id,
                includeProperties: "User,Car");

            if (booking == null)
                return null;

            return new BookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                UserName = $"{booking.User.FirstName} {booking.User.LastName}",
                CarId = booking.CarId,
                CarModel = booking.Car.Model,
                PickupDate = booking.PickupDate,
                ReturnDate = booking.ReturnDate,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status
            };
        }

        public async Task CreateAsync(CreateBookingDto dto, string userId)
        {
            var car = await _carRepository.GetAsync(x => x.Id == dto.CarId);

            if (car == null)
                throw new Exception("Car not found.");

            if (dto.PickupDate >= dto.ReturnDate)
                throw new Exception("Return date must be after pickup date.");

            bool available = await _bookingRepository.IsCarAvailableAsync(
                dto.CarId,
                dto.PickupDate,
                dto.ReturnDate);

            if (!available)
                throw new Exception("Car is already booked for the selected dates.");

            int days = (dto.ReturnDate - dto.PickupDate).Days;

            if (days <= 0)
                days = 1;

            decimal totalPrice = days * car.PricePerDay;

            Booking booking = new()
            {
                UserId = userId,
                CarId = dto.CarId,
                PickupDate = dto.PickupDate,
                ReturnDate = dto.ReturnDate,
                TotalPrice = totalPrice,
                Status = "Pending"
            };

            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveAsync();
        }

        public async Task UpdateAsync(UpdateBookingDto dto)
        {
            var booking = await _bookingRepository.GetAsync(x => x.Id == dto.Id);

            if (booking == null)
                throw new Exception("Booking not found.");

            var car = await _carRepository.GetAsync(x => x.Id == dto.CarId);

            if (car == null)
                throw new Exception("Car not found.");

            if (dto.PickupDate >= dto.ReturnDate)
                throw new Exception("Return date must be after pickup date.");

            bool available = await _bookingRepository.IsCarAvailableAsync(
                dto.CarId,
                dto.PickupDate,
                dto.ReturnDate);

            if (!available && booking.CarId != dto.CarId)
                throw new Exception("Car is already booked for the selected dates.");

            int days = (dto.ReturnDate - dto.PickupDate).Days;

            if (days <= 0)
                days = 1;

            booking.UserId = dto.UserId;
            booking.CarId = dto.CarId;
            booking.PickupDate = dto.PickupDate;
            booking.ReturnDate = dto.ReturnDate;
            booking.TotalPrice = days * car.PricePerDay;
            booking.Status = dto.Status;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var booking = await _bookingRepository.GetAsync(x => x.Id == id);

            if (booking == null)
                throw new Exception("Booking not found.");

            _bookingRepository.Remove(booking);
            await _bookingRepository.SaveAsync();
        }

        public async Task<BookingAvailabilityDto> CheckAvailabilityAsync(
            int carId,
            DateTime pickupDate,
            DateTime returnDate)
        {
            bool available = await _bookingRepository.IsCarAvailableAsync(
                carId,
                pickupDate,
                returnDate);

            return new BookingAvailabilityDto
            {
                CarId = carId,
                PickupDate = pickupDate,
                ReturnDate = returnDate,
                IsAvailable = available,
                Message = available
                    ? "Car is available."
                    : "Car is already booked for the selected dates."
            };
        }

        public async Task<List<UserBookingDto>> GetUserBookingsAsync(string userId)
        {
            var bookings = await _bookingRepository.GetBookingsByUserAsync(userId);

            return bookings.Select(b => new UserBookingDto
            {
                BookingId = b.Id,
                CarId = b.CarId,
                CarModel = b.Car.Model,
                CarImage = b.Car.ImageUrl,
                PickupDate = b.PickupDate,
                ReturnDate = b.ReturnDate,
                TotalPrice = b.TotalPrice,
                Status = b.Status
            }).ToList();
        }

        public async Task UpdateBookingStatusAsync(UpdateBookingStatusDto dto)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(dto.BookingId);

            if (booking == null)
                throw new Exception("Booking not found.");

            booking.Status = dto.Status;

            _bookingRepository.Update(booking);
            await _bookingRepository.SaveAsync();
        }
    }
}