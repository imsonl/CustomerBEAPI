using CustomerBEAPI.Application.DTOs;
using CustomerBEAPI.Application.Interfaces;
using CustomerBEAPI.Domain.Entities;
using CustomerBEAPI.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerBEAPI.Application.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository _repository;

        public RestaurantService(IRestaurantRepository repository)
        {
            _repository = repository;
        }

        public async Task<RestaurantTable> CreateTableAsync(CreateTableDto dto)
        {
            var table = new RestaurantTable
            {
                TableNumber = dto.TableNumber,
                SeatingCapacity = dto.SeatingCapacity,
                Location = dto.Location,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            return await _repository.AddTableAsync(table);
        }

        public async Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(DateTime date)
        {
            var allTables = await _repository.GetAllTablesAsync();
            var allTimeSlots = await _repository.GetAllTimeSlotsAsync();
            var existingReservations = await _repository.GetReservationsByDateAsync(date);

            var availableSlots = new List<AvailableSlotDto>();

            foreach (var slot in allTimeSlots)
            {
                var bookedTableIds = existingReservations
                    .Where(r => r.TimeSlotId == slot.Id)
                    .Select(r => r.TableId)
                    .ToHashSet();

                var availableTables = allTables
                    .Where(t => !bookedTableIds.Contains(t.Id))
                    .Select(t => t.TableNumber)
                    .ToList();

                availableSlots.Add(new AvailableSlotDto
                {
                    TimeSlotId = slot.Id,
                    StartTime = slot.StartTime,
                    EndTime = slot.EndTime,
                    AvailableTableNumbers = availableTables
                });
            }

            return availableSlots;
        }

        public async Task<ReservationDto> BookTableAsync(BookTableDto dto)
        {
            var customer = await _repository.GetCustomerByIdAsync(dto.CustomerId);
            if (customer == null) throw new Exception("Customer not found.");

            var timeSlot = await _repository.GetTimeSlotByIdAsync(dto.TimeSlotId);
            if (timeSlot == null) throw new Exception("TimeSlot not found.");

            var existingReservations = await _repository.GetReservationsByDateAsync(dto.ReservationDate);

            var bookedTableIds = existingReservations
                .Where(r => r.TimeSlotId == dto.TimeSlotId)
                .Select(r => r.TableId)
                .ToHashSet();

            var allTables = await _repository.GetAllTablesAsync();

            // Smart Assignment Logic
            var suitableTable = allTables
                .Where(t => !bookedTableIds.Contains(t.Id))
                .Where(t => t.SeatingCapacity >= dto.GuestCount)
                .OrderBy(t => t.SeatingCapacity)
                .FirstOrDefault();

            if (suitableTable == null)
            {
                throw new Exception("No available tables for the requested party size and time slot.");
            }

            var reservation = new TableReservation
            {
                TableId = suitableTable.Id,
                CustomerId = dto.CustomerId,
                ReservationDate = dto.ReservationDate,
                TimeSlotId = dto.TimeSlotId,
                GuestCount = dto.GuestCount,
                SpecificRequest = dto.SpecificRequest,
                ReservationStatus = "Booked",
                CreatedDate = DateTime.Now
            };

            await _repository.AddReservationAsync(reservation);

            return new ReservationDto
            {
                Id = reservation.Id,
                TableNumber = suitableTable.TableNumber,
                CustomerName = customer.FullName,
                ReservationDate = reservation.ReservationDate,
                StartTime = timeSlot.StartTime,
                EndTime = timeSlot.EndTime,
                GuestCount = reservation.GuestCount,
                Status = reservation.ReservationStatus
            };
        }

        public async Task<ReservationDto> GetReservationAsync(int reservationId)
        {
            var reservation = await _repository.GetReservationByIdAsync(reservationId);
            if (reservation == null) throw new Exception("Reservation not found.");

            return new ReservationDto
            {
                Id = reservation.Id,
                TableNumber = reservation.RestaurantTable.TableNumber,
                CustomerName = reservation.Customer.FullName,
                ReservationDate = reservation.ReservationDate,
                StartTime = reservation.TimeSlot.StartTime,
                EndTime = reservation.TimeSlot.EndTime,
                GuestCount = reservation.GuestCount,
                Status = reservation.ReservationStatus
            };
        }

        public async Task<bool> CancelReservationAsync(int reservationId)
        {
            var reservation = await _repository.GetReservationByIdAsync(reservationId);
            if (reservation == null) return false;

            if (reservation.ReservationStatus == "Cancelled" || reservation.ReservationStatus == "Completed")
            {
                throw new Exception("Reservation cannot be cancelled because its current status is: " + reservation.ReservationStatus);
            }

            reservation.ReservationStatus = "Cancelled";
            await _repository.UpdateReservationAsync(reservation);
            return true;
        }
    }
}
