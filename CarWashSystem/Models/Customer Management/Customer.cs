using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic; // For linking history

namespace CarWashSystem.Models
{
    public class Customer
    {
        public int Id { get; set; } // Matches the Id column in SQL

        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(255)]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid Phone Number.")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string Province { get; set; }

        [StringLength(20)]
        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Registration Date")]
        public DateTime RegistrationDate { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Last Activity Date")]
        public DateTime? LastActivityDate { get; set; } // Nullable

        [DataType(DataType.MultilineText)]
        public string Notes { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }

        // Full Name property for display convenience
        [Display(Name = "Customer Name")]
        public string FullName => $"{FirstName} {LastName}";

        // Navigation property for history (not directly mapped to DB column)
        public List<CustomerHistory> CustomerHistory { get; set; }
        public string Name { get; set; }
        public string PasswordHash { get; internal set; }
    }
}