using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using CarWashSystem.Models;

namespace CarWashSystem.Models.DAL
{
    public class FinancialDAL
    {
        private readonly string connectionString;

        public FinancialDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        }

        // -------------------- INVOICE --------------------
        public List<Invoice> GetAllInvoices()
        {
            var invoices = new List<Invoice>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT i.InvoiceId, i.BookingId, i.CustomerId, i.InvoiceDate,
                                        i.TotalAmount, i.AmountPaid, i.BalanceDue, i.Status, i.PaymentDueDate, i.Notes,
                                        (c.FirstName + ' ' + c.LastName) AS CustomerName
                                 FROM Invoices i
                                 INNER JOIN Customers c ON i.CustomerId = c.Id
                                 ORDER BY i.InvoiceDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    invoices.Add(new Invoice
                    {
                        InvoiceId = Convert.ToInt32(reader["InvoiceId"]),
                        BookingId = Convert.ToInt32(reader["BookingId"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        CustomerName = reader["CustomerName"].ToString(),
                        InvoiceDate = Convert.ToDateTime(reader["InvoiceDate"]),
                        TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                        AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                        BalanceDue = Convert.ToDecimal(reader["BalanceDue"]),
                        Status = reader["Status"].ToString(),
                        PaymentDueDate = reader["PaymentDueDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(reader["PaymentDueDate"]),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString()
                    });
                }

                reader.Close();
            }
            return invoices;
        }

        public Invoice GetInvoiceById(int invoiceId)
        {
            Invoice invoice = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT i.InvoiceId, i.BookingId, i.CustomerId, i.InvoiceDate,
                                        i.TotalAmount, i.AmountPaid, i.BalanceDue, i.Status, i.PaymentDueDate, i.Notes,
                                        (c.FirstName + ' ' + c.LastName) AS CustomerName
                                 FROM Invoices i
                                 INNER JOIN Customers c ON i.CustomerId = c.Id
                                 WHERE i.InvoiceId = @InvoiceId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    invoice = new Invoice
                    {
                        InvoiceId = Convert.ToInt32(reader["InvoiceId"]),
                        BookingId = Convert.ToInt32(reader["BookingId"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        CustomerName = reader["CustomerName"].ToString(),
                        InvoiceDate = Convert.ToDateTime(reader["InvoiceDate"]),
                        TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                        AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                        BalanceDue = Convert.ToDecimal(reader["BalanceDue"]),
                        Status = reader["Status"].ToString(),
                        PaymentDueDate = reader["PaymentDueDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(reader["PaymentDueDate"]),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString()
                    };
                }

                reader.Close();
            }

            if (invoice != null)
                invoice.Payments = GetPaymentsForInvoice(invoiceId);

            return invoice;
        }

        public bool InsertInvoice(Invoice invoice)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Invoices 
                                (BookingId, CustomerId, InvoiceDate, TotalAmount, AmountPaid, BalanceDue, Status, PaymentDueDate, Notes)
                                VALUES 
                                (@BookingId, @CustomerId, @InvoiceDate, @TotalAmount, @AmountPaid, @BalanceDue, @Status, @PaymentDueDate, @Notes)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@BookingId", invoice.BookingId);
                cmd.Parameters.AddWithValue("@CustomerId", invoice.CustomerId);
                cmd.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate);
                cmd.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount);
                cmd.Parameters.AddWithValue("@AmountPaid", invoice.AmountPaid);
                cmd.Parameters.AddWithValue("@BalanceDue", invoice.BalanceDue);
                cmd.Parameters.AddWithValue("@Status", invoice.Status);
                cmd.Parameters.AddWithValue("@PaymentDueDate", (object)invoice.PaymentDueDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", (object)invoice.Notes ?? DBNull.Value);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // -------------------- PAYMENT --------------------
        public List<Payment> GetPaymentsForInvoice(int invoiceId)
        {
            var payments = new List<Payment>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT PaymentId, InvoiceId, PaymentDate, Amount, PaymentMethod, TransactionRef, Notes
                                 FROM Payments WHERE InvoiceId = @InvoiceId ORDER BY PaymentDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    payments.Add(new Payment
                    {
                        PaymentId = Convert.ToInt32(reader["PaymentId"]),
                        InvoiceId = Convert.ToInt32(reader["InvoiceId"]),
                        PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                        Amount = Convert.ToDecimal(reader["Amount"]),
                        PaymentMethod = reader["PaymentMethod"].ToString(),
                        TransactionRef = reader["TransactionRef"] == DBNull.Value ? null : reader["TransactionRef"].ToString(),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString()
                    });
                }

                reader.Close();
            }

            return payments;
        }

        internal dynamic GetTotalSales()
        {
            throw new NotImplementedException();
        }

        internal dynamic GetTotalPending()
        {
            throw new NotImplementedException();
        }

        internal dynamic GetTotalPaid()
        {
            throw new NotImplementedException();
        }

        internal decimal GetTotalSalesRevenue()
        {
            throw new NotImplementedException();
        }

        internal decimal GetTotalOutstandingBalance()
        {
            throw new NotImplementedException();
        }
    }
}
