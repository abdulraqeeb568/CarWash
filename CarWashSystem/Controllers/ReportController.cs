using System;
using System.Collections.Generic;
using System.Web.Mvc;
using CarWashSystem.Models.Reports; // Reference your report models
using CarWashSystem.Models.DAL; // Reference your DALs

namespace CarWashSystem.Controllers
{
    public class ReportController : Controller
    {
        private ReportingDAL reportingDAL = new ReportingDAL();
        private FinancialDAL financialDAL = new FinancialDAL(); // Assuming you have FinancialDAL for overall financials

        // GET: Report - Main Reporting Dashboard/Index
        public ActionResult Index()
        {
            // Fetch some default/summary data for the dashboard
            var model = new FinancialSummaryReport
            {
                TotalSalesRevenue = financialDAL.GetTotalSalesRevenue(),
                TotalOutstandingBalance = financialDAL.GetTotalOutstandingBalance(),
                // Add more summary data if available from your DALs
                // E.g., Count of paid/pending invoices can be added to FinancialDAL
            };

            return View(model);
        }

        // GET: Report/ServiceUsage
        public ActionResult ServiceUsage(DateTime? startDate, DateTime? endDate)
        {
            // Set default dates if not provided (e.g., last 30 days)
            if (!startDate.HasValue)
            {
                startDate = DateTime.Today.AddDays(-30);
            }
            if (!endDate.HasValue)
            {
                endDate = DateTime.Today;
            }

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            List<ServiceUsageReport> reportData = reportingDAL.GetServiceUsage(startDate, endDate);
            return View(reportData);
        }

        // GET: Report/EmployeePerformance
        public ActionResult EmployeePerformance(DateTime? startDate, DateTime? endDate)
        {
            // Set default dates
            if (!startDate.HasValue)
            {
                startDate = DateTime.Today.AddDays(-90);
            }
            if (!endDate.HasValue)
            {
                endDate = DateTime.Today;
            }

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            List<EmployeePerformanceReport> reportData = reportingDAL.GetEmployeePerformance(startDate, endDate);
            return View(reportData);
        }

        // GET: Report/DailySales
        public ActionResult DailySales(DateTime? startDate, DateTime? endDate)
        {
            // Set default dates
            if (!startDate.HasValue)
            {
                startDate = DateTime.Today.AddMonths(-1);
            }
            if (!endDate.HasValue)
            {
                endDate = DateTime.Today;
            }

            ViewBag.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate.Value.ToString("yyyy-MM-dd");

            List<SalesSummaryReport> reportData = reportingDAL.GetDailySalesSummary(startDate, endDate);
            return View(reportData);
        }

        // You can add more specific financial reports here, e.g., OutstandingInvoices, PaymentsByMethod etc.
    }
}