using System;
using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models
{
    public class Promotion
    {
        public int PromotionId { get; set; }

        [Required(ErrorMessage = "Campaign Name is required.")]
        [StringLength(255)]
        [Display(Name = "Campaign Name")]
        public string CampaignName { get; set; }

        [StringLength(50)]
        [Display(Name = "Promotion Code")]
        public string PromotionCode { get; set; } // Can be null if not using a specific code

        [Required(ErrorMessage = "Discount Type is required.")]
        [StringLength(50)]
        [Display(Name = "Discount Type")]
        // Recommended values: "Percentage", "FixedAmount", "FreeService"
        public string DiscountType { get; set; }

        [Required(ErrorMessage = "Discount Value is required.")]
        [Range(0.01, 100000.00, ErrorMessage = "Discount Value must be positive.")]
        [Display(Name = "Discount Value")]
        public decimal DiscountValue { get; set; }

        [Display(Name = "Applicable Service ID (Optional)")]
        public int? ApplicableServiceId { get; set; } // Nullable, if discount is not tied to a single service

        [Display(Name = "Minimum Amount")]
        public decimal? MinimumAmount { get; set; } // Nullable, if no minimum purchase is required

        [Required(ErrorMessage = "Start Date is required.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Overall Usage Limit")]
        [Range(1, int.MaxValue, ErrorMessage = "Must be a positive number for overall limit.")]
        public int? UsageLimit { get; set; } // Nullable, for unlimited overall usage

        [Display(Name = "Per Customer Usage Limit")]
        [Range(1, int.MaxValue, ErrorMessage = "Must be a positive number for per customer limit.")]
        public int? PerCustomerLimit { get; set; } // Nullable, for unlimited per customer usage

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "Notes")]
        public string Notes { get; set; }

        // Optional: Navigation property to Service if you display service name in views
        // public virtual Service ApplicableService { get; set; }
    }
}