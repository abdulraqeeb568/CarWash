using System.ComponentModel.DataAnnotations;

namespace CarWashSystem.Models.Reports
{
    public class FinancialSummaryReport
    {
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}")]
        [Display(Name = "Total Sales Revenue")]
        public decimal TotalSalesRevenue { get; set; }

        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "{0:C}")]
        [Display(Name = "Total Outstanding Balance")]
        public decimal TotalOutstandingBalance { get; set; }

        [Display(Name = "Number of Paid Invoices")]
        public int PaidInvoicesCount { get; set; }

        [Display(Name = "Number of Pending Invoices")]
        public int PendingInvoicesCount { get; set; }

        [Display(Name = "Average Invoice Value")]
        public decimal AverageInvoiceValue { get; set; }
    }
}