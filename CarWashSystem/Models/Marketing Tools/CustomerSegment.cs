using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; // For List<Customer>

namespace CarWashSystem.Models
{
    public class CustomerSegment
    {
        public int SegmentId { get; set; }

        [Required(ErrorMessage = "Segment Name is required.")]
        [StringLength(255)]
        [Display(Name = "Segment Name")]
        public string SegmentName { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }

        // Navigation property to hold customers currently in this segment (for UI display)
        public List<Customer> SegmentCustomers { get; set; }
    }
}