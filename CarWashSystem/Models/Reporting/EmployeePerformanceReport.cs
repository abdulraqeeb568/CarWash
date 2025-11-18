using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models.Reports
{
    public class EmployeePerformanceReport
    {
        [Display(Name = "Employee Name")]
        public string EmployeeName { get; set; }

        [Display(Name = "Total Bookings Completed")]
        public int TotalBookingsCompleted { get; set; }

        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}")]
        [Display(Name = "Revenue Generated")]
        public decimal RevenueGenerated { get; set; }

        [Display(Name = "Average Rating")] // If you implement employee ratings
        public decimal AverageRating { get; set; } = 0; // Default to 0 if no rating system
    }
}