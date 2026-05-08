using CustomerBEAPI.Application.DTOs;
using CustomerBEAPI.Application.Services;
using CustomerBEAPI.Domain.Entities;
using CustomerBEAPI.Domain.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace CustomerBEAPI.Tests
{
    public class RestaurantServiceTests
    {
        private readonly Mock<IRestaurantRepository> _mockRepository;
        private readonly RestaurantService _service;

        public RestaurantServiceTests()
        {
            _mockRepository = new Mock<IRestaurantRepository>();
            _service = new RestaurantService(_mockRepository.Object);
        }

        [Fact]
        public async Task BookTableAsync_SmartAssignment_AssignsSmallestAvailableTable()
        {
            // Arrange
            var customerId = 1;
            var timeSlotId = 1;
            var guestCount = 3; // Party of 3

            var customer = new RestauntCustomer { Id = customerId, FullName = "John Doe" };
            var timeSlot = new TimeSlot { Id = timeSlotId, StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(19, 0, 0) };

            var tables = new List<RestaurantTable>
            {
                new RestaurantTable { Id = 1, TableNumber = 101, SeatingCapacity = 2 }, // Too small
                new RestaurantTable { Id = 2, TableNumber = 102, SeatingCapacity = 4 }, // Best fit
                new RestaurantTable { Id = 3, TableNumber = 103, SeatingCapacity = 6 }  // Big
            };

            var existingReservations = new List<TableReservation>(); // No reservations yet

            _mockRepository.Setup(r => r.GetCustomerByIdAsync(customerId)).ReturnsAsync(customer);
            _mockRepository.Setup(r => r.GetTimeSlotByIdAsync(timeSlotId)).ReturnsAsync(timeSlot);
            _mockRepository.Setup(r => r.GetReservationsByDateAsync(It.IsAny<DateTime>())).ReturnsAsync(existingReservations);
            _mockRepository.Setup(r => r.GetAllTablesAsync()).ReturnsAsync(tables);
            _mockRepository.Setup(r => r.AddReservationAsync(It.IsAny<TableReservation>())).ReturnsAsync((TableReservation r) => r);

            var dto = new BookTableDto
            {
                CustomerId = customerId,
                ReservationDate = DateTime.Now.Date,
                TimeSlotId = timeSlotId,
                GuestCount = guestCount,
            };

            // Act
            var result = await _service.BookTableAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(102, result.TableNumber); // Must have selected Table 102 (capacity 4)
        }

        [Fact]
        public async Task BookTableAsync_SmartAssignment_IgnoresBookedTables()
        {
            // Arrange
            var customerId = 1;
            var timeSlotId = 1;
            var guestCount = 3; 

            var customer = new RestauntCustomer { Id = customerId, FullName = "John Doe" };
            var timeSlot = new TimeSlot { Id = timeSlotId, StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(19, 0, 0) };

            var tables = new List<RestaurantTable>
            {
                new RestaurantTable { Id = 1, TableNumber = 101, SeatingCapacity = 4 }, // Best fit but booked
                new RestaurantTable { Id = 2, TableNumber = 102, SeatingCapacity = 6 }  // Next best fit
            };

            var existingReservations = new List<TableReservation>
            {
                new TableReservation { TableId = 1, TimeSlotId = timeSlotId, ReservationStatus = "Booked" } // Table 1 is booked
            };

            _mockRepository.Setup(r => r.GetCustomerByIdAsync(customerId)).ReturnsAsync(customer);
            _mockRepository.Setup(r => r.GetTimeSlotByIdAsync(timeSlotId)).ReturnsAsync(timeSlot);
            _mockRepository.Setup(r => r.GetReservationsByDateAsync(It.IsAny<DateTime>())).ReturnsAsync(existingReservations);
            _mockRepository.Setup(r => r.GetAllTablesAsync()).ReturnsAsync(tables);
            _mockRepository.Setup(r => r.AddReservationAsync(It.IsAny<TableReservation>())).ReturnsAsync((TableReservation r) => r);

            var dto = new BookTableDto
            {
                CustomerId = customerId,
                ReservationDate = DateTime.Now.Date,
                TimeSlotId = timeSlotId,
                GuestCount = guestCount,
            };

            // Act
            var result = await _service.BookTableAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(102, result.TableNumber); // Must have selected Table 102 (capacity 6) because Table 101 is booked
        }
    }
}
