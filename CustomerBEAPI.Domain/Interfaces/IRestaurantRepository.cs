using CustomerBEAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CustomerBEAPI.Domain.Interfaces
{
    public interface IRestaurantRepository
    {
        Task<RestaurantTable> AddTableAsync(RestaurantTable table);
        Task<IEnumerable<RestaurantTable>> GetAllTablesAsync();
        Task<IEnumerable<TimeSlot>> GetAllTimeSlotsAsync();
        Task<IEnumerable<TableReservation>> GetReservationsByDateAsync(DateTime date);
        Task<TableReservation?> GetReservationByIdAsync(int id);
        Task<TableReservation> AddReservationAsync(TableReservation reservation);
        Task UpdateReservationAsync(TableReservation reservation);
        Task<RestauntCustomer?> GetCustomerByIdAsync(int id);
        Task<TimeSlot?> GetTimeSlotByIdAsync(int id);
    }
}
