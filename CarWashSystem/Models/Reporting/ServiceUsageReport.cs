using System;
using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models.Reports
{
    public class ServiceUsageReport
    {
        [Display(Name = "Service Name")]
        public string ServiceName { get; set; }

        [Display(Name = "Number of Bookings")]
        public int NumberOfBookings { get; set; }

        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}")]
        [Display(Name = "Total Revenue")]
        public decimal TotalRevenue { get; set; }

        [DataType(DataType.Duration)] // Custom attribute or just display as decimal/time
        [Display(Name = "Avg. Duration (Minutes)")]
        public decimal AverageDurationMinutes { get; set; } // If you track service duration
    }
}