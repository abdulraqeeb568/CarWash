using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarWashSystem.Models
{
    public class CustomerSegmentCustomer
    {
        [Key, Column(Order = 0)] // Composite primary key part 1
        [Display(Name = "Segment ID")]
        public int SegmentId { get; set; }

        [Key, Column(Order = 1)] // Composite primary key part 2
        [Display(Name = "Customer ID")]
        public int CustomerId { get; set; }

        [Display(Name = "Assigned Date")]
        public DateTime AssignedDate { get; set; }

        // Optional: Navigation properties to link to actual objects if using Entity Framework
        // public virtual CustomerSegment CustomerSegment { get; set; }
        // public virtual Customer Customer { get; set; }
    }
}