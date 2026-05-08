using System;
using System.Collections.Generic;

namespace CustomerBEAPI.Application.DTOs
{
    public class CreateTableDto
    {
        public int TableNumber { get; set; }
        public int SeatingCapacity { get; set; }
        public string Location { get; set; } // Indoor/Outdoor
    }

    public class BookTableDto
    {
        public int CustomerId { get; set; }
        public DateTime ReservationDate { get; set; }
        public int TimeSlotId { get; set; }
        public int GuestCount { get; set; }
        public string? SpecificRequest { get; set; }
    }

    public class ReservationDto
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime ReservationDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int GuestCount { get; set; }
        public string Status { get; set; }
    }

    public class AvailableSlotDto
    {
        public int TimeSlotId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public List<int> AvailableTableNumbers { get; set; } = new List<int>();
    }
}
