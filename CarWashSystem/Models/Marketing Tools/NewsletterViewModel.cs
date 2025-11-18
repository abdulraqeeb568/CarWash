using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc; // For SelectListItem

namespace CarWashSystem.Models.ViewModels
{
    public class NewsletterViewModel
    {
        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(255)]
        [Display(Name = "Subject")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Message content is required.")]
        [DataType(DataType.Html)] // Use Html for rich text content if you plan to use an editor
        [AllowHtml] // Required if you use a rich text editor and allow HTML content
        [Display(Name = "Message Body")]
        public string MessageBody { get; set; }

        [Display(Name = "Send to All Customers")]
        public bool SendToAllCustomers { get; set; }

        [Display(Name = "Select Customer Segments")]
        // This list will hold the IDs of the selected segments from the multi-select dropdown
        public List<int> SelectedSegmentIds { get; set; } = new List<int>();

        // This will be populated by the controller with options for the dropdown
        public IEnumerable<SelectListItem> CustomerSegments { get; set; }
    }
}