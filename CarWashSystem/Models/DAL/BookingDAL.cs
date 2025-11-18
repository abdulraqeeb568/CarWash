using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using CarWashSystem.Models;

namespace CarWashSystem.Models.DAL
{
    public class BookingDAL
    {
        private string connectionString;

        public BookingDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        }

        public List<Booking> GetAllBookings()
        {
            List<Booking> bookings = new List<Booking>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT BookingId, CustomerId, BookingDate, ServiceType FROM Bookings ORDER BY BookingDate DESC";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    bookings.Add(new Booking
                    {
                        BookingId = Convert.ToInt32(reader["BookingId"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        BookingDate = Convert.ToDateTime(reader["BookingDate"]),
                        ServiceType = reader["ServiceType"].ToString()
                    });
                }
                reader.Close();
            }

            return bookings;
        }
    }
}
