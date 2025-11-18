
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWashSystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ServiceType { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Id { get; internal set; }
        public int ServiceId { get; internal set; }
        public DateTime BookingDateTime { get; internal set; }
        public Service Service { get; internal set; }
        public int CustomerId { get; internal set; }
        public UserModel Customer { get; internal set; }
        public string ServiceName { get; internal set; }
        public string CustomerEmail { get; internal set; }
    }



}


