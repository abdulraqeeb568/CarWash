using System;
using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models.Reports
{
    public class SalesSummaryReport
    {
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        [Display(Name = "Date")]
        public DateTime ReportDate { get; set; }

        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}")]
        [Display(Name = "Daily Sales")]
        public decimal DailySales { get; set; }

        [Display(Name = "Bookings Count")]
        public int BookingsCount { get; set; }
    }
}