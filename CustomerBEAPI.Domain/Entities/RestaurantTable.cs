using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerBEAPI.Domain.Entities
{
    public class RestaurantTable
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int SeatingCapacity { get; set; }
        public string? Location { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

