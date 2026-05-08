using CustomerBEAPI.Domain.Entities;
using CustomerBEAPI.Domain.Interfaces;
using CustomerBEAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CustomerBEAPI.Infrastructure.Repositories
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly AppDbContext _context;

        public RestaurantRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RestaurantTable> AddTableAsync(RestaurantTable table)
        {
            _context.RestaurantTable.Add(table);
            await _context.SaveChangesAsync();
            return table;
        }

        public async Task<IEnumerable<RestaurantTable>> GetAllTablesAsync()
        {
            return await _context.RestaurantTable.Where(t => t.IsActive).ToListAsync();
        }

        public async Task<IEnumerable<TimeSlot>> GetAllTimeSlotsAsync()
        {
            return await _context.TimeSlots.ToListAsync();
        }

        public async Task<IEnumerable<TableReservation>> GetReservationsByDateAsync(DateTime date)
        {
            return await _context.TableReservations
                .Include(r => r.RestaurantTable)
                .Include(r => r.TimeSlot)
                .Include(r => r.Customer)
                .Where(r => r.ReservationDate.Date == date.Date && r.ReservationStatus != "Cancelled")
                .ToListAsync();
        }

        public async Task<TableReservation?> GetReservationByIdAsync(int id)
        {
            return await _context.TableReservations
                .Include(r => r.RestaurantTable)
                .Include(r => r.TimeSlot)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<TableReservation> AddReservationAsync(TableReservation reservation)
        {
            _context.TableReservations.Add(reservation);
            await _context.SaveChangesAsync();
            return reservation;
        }

        public async Task UpdateReservationAsync(TableReservation reservation)
        {
            _context.TableReservations.Update(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task<RestauntCustomer?> GetCustomerByIdAsync(int id)
        {
            return await _context.RestauntCustomers.FindAsync(id);
        }

        public async Task<TimeSlot?> GetTimeSlotByIdAsync(int id)
        {
            return await _context.TimeSlots.FindAsync(id);
        }
    }
}
