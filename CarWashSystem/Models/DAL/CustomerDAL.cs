using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using CarWashSystem.Models;

namespace CarWashSystem.Models.DAL
{
    public class CustomerDAL
    {
        private string connectionString;

        public CustomerDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        }

        // --- Customer Operations ---

        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, FirstName, LastName, Email, PhoneNumber, Address, City, Province, PostalCode, RegistrationDate, LastActivityDate, Notes, IsActive FROM Customers ORDER BY LastName, FirstName";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    customers.Add(new Customer
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Email = reader["Email"].ToString(),
                        PhoneNumber = reader["PhoneNumber"] == DBNull.Value ? null : reader["PhoneNumber"].ToString(),
                        Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString(),
                        City = reader["City"] == DBNull.Value ? null : reader["City"].ToString(),
                        Province = reader["Province"] == DBNull.Value ? null : reader["Province"].ToString(),
                        PostalCode = reader["PostalCode"] == DBNull.Value ? null : reader["PostalCode"].ToString(),
                        RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"]),
                        LastActivityDate = reader["LastActivityDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["LastActivityDate"]),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    });
                }
                reader.Close();
            }
            return customers;
        }

        public Customer GetCustomerById(int customerId)
        {
            Customer customer = null;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, FirstName, LastName, Email, PhoneNumber, Address, City, Province, PostalCode, RegistrationDate, LastActivityDate, Notes, IsActive FROM Customers WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", customerId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    customer = new Customer
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Email = reader["Email"].ToString(),
                        PhoneNumber = reader["PhoneNumber"] == DBNull.Value ? null : reader["PhoneNumber"].ToString(),
                        Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString(),
                        City = reader["City"] == DBNull.Value ? null : reader["City"].ToString(),
                        Province = reader["Province"] == DBNull.Value ? null : reader["Province"].ToString(),
                        PostalCode = reader["PostalCode"] == DBNull.Value ? null : reader["PostalCode"].ToString(),
                        RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"]),
                        LastActivityDate = reader["LastActivityDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["LastActivityDate"]),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    };
                }
                reader.Close();
            }
            // Populate customer history
            if (customer != null)
            {
                customer.CustomerHistory = GetCustomerHistory(customerId);
            }
            return customer;
        }

        public bool InsertCustomer(Customer customer)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Customers (FirstName, LastName, Email, PhoneNumber, Address, City, Province, PostalCode, RegistrationDate, Notes, IsActive)
                                 VALUES (@FirstName, @LastName, @Email, @PhoneNumber, @Address, @City, @Province, @PostalCode, @RegistrationDate, @Notes, @IsActive)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", (object)customer.PhoneNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", (object)customer.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@City", (object)customer.City ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Province", (object)customer.Province ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PostalCode", (object)customer.PostalCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RegistrationDate", customer.RegistrationDate);
                cmd.Parameters.AddWithValue("@Notes", (object)customer.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", customer.IsActive);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool UpdateCustomer(Customer customer)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Customers SET FirstName = @FirstName, LastName = @LastName, Email = @Email,
                                 PhoneNumber = @PhoneNumber, Address = @Address, City = @City, Province = @Province,
                                 PostalCode = @PostalCode, LastActivityDate = GETDATE(), Notes = @Notes, IsActive = @IsActive
                                 WHERE Id = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", customer.Id);
                cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                cmd.Parameters.AddWithValue("@LastName", customer.LastName);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", (object)customer.PhoneNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", (object)customer.Address ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@City", (object)customer.City ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Province", (object)customer.Province ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PostalCode", (object)customer.PostalCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", (object)customer.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", customer.IsActive);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool DeleteCustomer(int customerId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // First, delete associated history records to maintain referential integrity
                string deleteHistoryQuery = "DELETE FROM CustomerHistory WHERE CustomerId = @CustomerId";
                SqlCommand cmdHistory = new SqlCommand(deleteHistoryQuery, con);
                cmdHistory.Parameters.AddWithValue("@CustomerId", customerId);
                con.Open();
                cmdHistory.ExecuteNonQuery();

                // Then delete the customer
                string deleteCustomerQuery = "DELETE FROM Customers WHERE Id = @Id";
                SqlCommand cmdCustomer = new SqlCommand(deleteCustomerQuery, con);
                cmdCustomer.Parameters.AddWithValue("@Id", customerId);
                int rowsAffected = cmdCustomer.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // --- Customer History Operations (Helper for GetCustomerById) ---

        public List<CustomerHistory> GetCustomerHistory(int customerId)
        {
            List<CustomerHistory> history = new List<CustomerHistory>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // This query assumes you have a 'Bookings' table that you can join with to get more details
                // If not, simplify the SELECT statement to just CustomerHistory columns
                string query = @"SELECT ch.HistoryId, ch.CustomerId, ch.BookingId, ch.ServiceDate, ch.ServiceDetails,
                                 ch.TotalAmount, ch.PaymentStatus, ch.Notes
                                 FROM CustomerHistory ch
                                 WHERE ch.CustomerId = @CustomerId
                                 ORDER BY ch.ServiceDate DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    history.Add(new CustomerHistory
                    {
                        HistoryId = Convert.ToInt32(reader["HistoryId"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        BookingId = Convert.ToInt32(reader["BookingId"]),
                        ServiceDate = Convert.ToDateTime(reader["ServiceDate"]),
                        ServiceDetails = reader["ServiceDetails"] == DBNull.Value ? null : reader["ServiceDetails"].ToString(),
                        TotalAmount = reader["TotalAmount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["TotalAmount"]),
                        PaymentStatus = reader["PaymentStatus"] == DBNull.Value ? null : reader["PaymentStatus"].ToString(),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString()
                    });
                }
                reader.Close();
            }
            return history;
        }

        // You might add a method to log new history entries, e.g., when a booking is completed
        public bool AddCustomerHistoryEntry(CustomerHistory entry)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO CustomerHistory (CustomerId, BookingId, ServiceDate, ServiceDetails, TotalAmount, PaymentStatus, Notes)
                                 VALUES (@CustomerId, @BookingId, @ServiceDate, @ServiceDetails, @TotalAmount, @PaymentStatus, @Notes)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerId", entry.CustomerId);
                cmd.Parameters.AddWithValue("@BookingId", entry.BookingId);
                cmd.Parameters.AddWithValue("@ServiceDate", entry.ServiceDate);
                cmd.Parameters.AddWithValue("@ServiceDetails", (object)entry.ServiceDetails ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TotalAmount", (object)entry.TotalAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentStatus", (object)entry.PaymentStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", (object)entry.Notes ?? DBNull.Value);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}