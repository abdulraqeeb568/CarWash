using System;
using System.Collections.Generic;

namespace CarWashSystem.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int BookingId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal BalanceDue { get; set; }
        public string Status { get; set; }
        public DateTime? PaymentDueDate { get; set; }
        public string Notes { get; set; }

        // List of payments related to this invoice
        public List<Payment> Payments { get; set; } = new List<Payment>();
    }
}
