using System;
using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models
{
    public class CustomerHistory
    {
        public int HistoryId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int BookingId { get; set; } // Link to the booking ID

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Service Date")]
        public DateTime ServiceDate { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "Service Details")]
        public string ServiceDetails { get; set; }

        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        [Display(Name = "Total Amount")]
        public decimal? TotalAmount { get; set; } // Nullable

        [StringLength(50)]
        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; }

        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }
    }
}