using CustomerBEAPI.Application.DTOs;
using CustomerBEAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CustomerBEAPI.Application.Interfaces
{
    public interface IRestaurantService
    {
        Task<RestaurantTable> CreateTableAsync(CreateTableDto dto);
        Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(DateTime date);
        Task<ReservationDto> BookTableAsync(BookTableDto dto);
        Task<ReservationDto> GetReservationAsync(int reservationId);
        Task<bool> CancelReservationAsync(int reservationId);
    }
}
