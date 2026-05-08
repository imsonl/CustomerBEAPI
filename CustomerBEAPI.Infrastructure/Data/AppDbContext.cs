using CustomerBEAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CustomerBEAPI.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<RestaurantTable> RestaurantTable { get; set; }
        public DbSet<RestauntCustomer> RestauntCustomers { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }
        public DbSet<TableReservation> TableReservations { get; set; }

    }
}
