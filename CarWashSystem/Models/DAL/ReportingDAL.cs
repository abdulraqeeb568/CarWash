using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using CarWashSystem.Models.Reports; // Reference your new report models

namespace CarWashSystem.Models.DAL
{
    public class ReportingDAL
    {
        private string connectionString;

        public ReportingDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        }

        // --- Service Usage Reports ---
        public List<ServiceUsageReport> GetServiceUsage(DateTime? startDate, DateTime? endDate)
        {
            List<ServiceUsageReport> report = new List<ServiceUsageReport>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // This query assumes:
                // - A 'Bookings' table with BookingDate, ServiceId, TotalPrice (for revenue)
                // - A 'Services' table with ServiceId, ServiceName
                string query = @"
                    SELECT
                        s.ServiceName,
                        COUNT(b.BookingId) AS NumberOfBookings,
                        ISNULL(SUM(b.TotalPrice), 0) AS TotalRevenue,
                        ISNULL(AVG(DATEDIFF(minute, b.ServiceStartTime, b.ServiceEndTime)), 0) AS AverageDurationMinutes -- Assuming you have start/end times
                    FROM Services s
                    LEFT JOIN Bookings b ON s.ServiceId = b.ServiceId
                    WHERE (@StartDate IS NULL OR b.BookingDate >= @StartDate)
                      AND (@EndDate IS NULL OR b.BookingDate <= @EndDate)
                      AND b.Status = 'Completed' -- Only count completed services
                    GROUP BY s.ServiceName
                    ORDER BY NumberOfBookings DESC;";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StartDate", startDate.HasValue ? (object)startDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", endDate.HasValue ? (object)endDate.Value : DBNull.Value);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    report.Add(new ServiceUsageReport
                    {
                        ServiceName = reader["ServiceName"].ToString(),
                        NumberOfBookings = Convert.ToInt32(reader["NumberOfBookings"]),
                        TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"]),
                        AverageDurationMinutes = Convert.ToDecimal(reader["AverageDurationMinutes"]) 
                    });
                }
                reader.Close();
            }
            return report;
        }

        // --- Employee Performance Reports ---
        public List<EmployeePerformanceReport> GetEmployeePerformance(DateTime? startDate, DateTime? endDate)
        {
            List<EmployeePerformanceReport> report = new List<EmployeePerformanceReport>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // This query assumes:
                // - A 'Bookings' table with BookingId, EmployeeId, TotalPrice, Status
                // - An 'Employees' table with EmployeeId, FirstName, LastName
                string query = @"
                    SELECT
                        e.FirstName + ' ' + e.LastName AS EmployeeName,
                        COUNT(b.BookingId) AS TotalBookingsCompleted,
                        ISNULL(SUM(b.TotalPrice), 0) AS RevenueGenerated,
                        ISNULL(AVG(cr.Rating), 0) AS AverageRating -- Assuming a CustomerRatings table
                    FROM Employees e
                    LEFT JOIN Bookings b ON e.EmployeeId = b.EmployeeId
                    LEFT JOIN CustomerRatings cr ON b.BookingId = cr.BookingId -- If you have a separate ratings table
                    WHERE (@StartDate IS NULL OR b.BookingDate >= @StartDate)
                      AND (@EndDate IS NULL OR b.BookingDate <= @EndDate)
                      AND b.Status = 'Completed' -- Only count completed bookings
                    GROUP BY e.FirstName, e.LastName
                    ORDER BY TotalBookingsCompleted DESC;";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StartDate", startDate.HasValue ? (object)startDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", endDate.HasValue ? (object)endDate.Value : DBNull.Value);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    report.Add(new EmployeePerformanceReport
                    {
                        EmployeeName = reader["EmployeeName"].ToString(),
                        TotalBookingsCompleted = Convert.ToInt32(reader["TotalBookingsCompleted"]),
                        RevenueGenerated = Convert.ToDecimal(reader["RevenueGenerated"]),
                        AverageRating = Convert.ToDecimal(reader["AverageRating"]) // Adjust if column type is different
                    });
                }
                reader.Close();
            }
            return report;
        }

        // --- Financial Reports (Sales Summary by Date) ---
        public List<SalesSummaryReport> GetDailySalesSummary(DateTime? startDate, DateTime? endDate)
        {
            List<SalesSummaryReport> report = new List<SalesSummaryReport>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // This query assumes:
                // - An 'Invoices' table with InvoiceDate, TotalAmount, Status
                string query = @"
                    SELECT
                        CAST(InvoiceDate AS DATE) AS ReportDate,
                        ISNULL(SUM(AmountPaid), 0) AS DailySales, -- Sum of amounts paid, not total invoice amount
                        COUNT(InvoiceId) AS BookingsCount -- Count of invoices
                    FROM Invoices
                    WHERE (@StartDate IS NULL OR InvoiceDate >= @StartDate)
                      AND (@EndDate IS NULL OR InvoiceDate <= @EndDate)
                      AND (Status = 'Paid' OR Status = 'Partially Paid')
                    GROUP BY CAST(InvoiceDate AS DATE)
                    ORDER BY ReportDate ASC;";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StartDate", startDate.HasValue ? (object)startDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@EndDate", endDate.HasValue ? (object)endDate.Value : DBNull.Value);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    report.Add(new SalesSummaryReport
                    {
                        ReportDate = Convert.ToDateTime(reader["ReportDate"]),
                        DailySales = Convert.ToDecimal(reader["DailySales"]),
                        BookingsCount = Convert.ToInt32(reader["BookingsCount"])
                    });
                }
                reader.Close();
            }
            return report;
        }

        // You can also use FinancialDAL methods for summary financial figures if you implemented them
        // E.g., GetTotalSalesRevenue and GetTotalOutstandingBalance from FinancialDAL
    }
}