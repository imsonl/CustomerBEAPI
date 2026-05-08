using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerBEAPI.Domain.Entities
{
    [Table("TimeSlots")]
    public class TimeSlot
    {
        [Key]
        public int Id { get; set; }
        public string StoreName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
