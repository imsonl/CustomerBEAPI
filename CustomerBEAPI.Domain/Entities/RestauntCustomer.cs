using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CustomerBEAPI.Domain.Entities
{
    [Table("RestauntCustomers")]
    public class RestauntCustomer
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
