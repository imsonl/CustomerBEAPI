using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerBEAPI.Domain.Entities
{
    [Table("TableReservations")]
    public class TableReservation
    {
        [Key]
        public int Id { get; set; }
        public int TableId { get; set; }
        public int CustomerId { get; set; }
        public DateTime ReservationDate { get; set; }
        public int TimeSlotId { get; set; }
        public int GuestCount { get; set; }
        public string? SpecificRequest { get; set; }
        public string ReservationStatus { get; set; } = "Booked"; // Booked, Cancelled, Completed, NoShow
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("TableId")]
        public virtual RestaurantTable RestaurantTable { get; set; }

        [ForeignKey("CustomerId")]
        public virtual RestauntCustomer Customer { get; set; }

        [ForeignKey("TimeSlotId")]
        public virtual TimeSlot TimeSlot { get; set; }
    }
}
