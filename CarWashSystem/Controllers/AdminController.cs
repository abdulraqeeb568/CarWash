using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CarWashSystem.Models;

namespace CarWashSystem.Controllers
{
    public class AdminController : Controller
    {
        public SqlConnection GetConnection()
        {
            string cnstr = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
            SqlConnection cn = new SqlConnection(cnstr);
            return cn;
        }
        public ActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AdminLoginSubmit(string username, string password)
        {
            if (username == "admin" && password == "abcd@1234")
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else
            {
                return RedirectToAction("AdminLogin", "Admin");
            }
        }

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult AllBookingsAdmin()
        {
            List<Booking> bookings = new List<Booking>();

            using (SqlConnection conn = GetConnection()) // Replace with your actual connection method
            {
                string query = @"
            SELECT 
                b.Id, 
                b.CustomerId,
                c.FullName AS CustomerName,
c.Email As CustomerEmail,
                b.ServiceId,
                s.Name AS ServiceName,
                b.BookingDateTime,
                b.BookingDate,
                b.Status
            FROM Bookings b
            JOIN Users c ON b.CustomerId = c.ID
            JOIN Services s ON b.ServiceId = s.Id
            ORDER BY b.BookingDateTime DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    bookings.Add(new Booking
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        CustomerId = Convert.ToInt32(reader["CustomerId"]),
                        BookingDateTime = Convert.ToDateTime(reader["BookingDateTime"]),
                        BookingDate = Convert.ToDateTime(reader["BookingDate"]),
                        Status = reader["Status"].ToString(),
                        CustomerName = reader["CustomerName"].ToString(),
                        CustomerEmail = reader["CustomerEmail"].ToString(),
                        ServiceName = reader["ServiceName"].ToString()
                       
                    });
                }
            }

            return View(bookings);
        }

        public void SendBookingEmail(string toEmail, string subject, string body)
        {
            using (MailMessage mail = new MailMessage())
            {
                // Set the sender's email address
                mail.From = new MailAddress("syedamaheenbukhari22@gmail.com");

                // Set the recipient
                mail.To.Add(toEmail);

                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                // Configure SMTP client manually
                using (SmtpClient smtp = new SmtpClient())
                {
                    smtp.Host = "smtp.gmail.com"; // e.g., smtp.gmail.com
                    smtp.Port = 587; // Common ports: 587 (TLS), 465 (SSL), 25 (non-secure)
                    smtp.EnableSsl = true;

                    smtp.Credentials = new NetworkCredential("syedamaheenbukhari22@gmai.com", "abc*12345ABC");
                }
            }
        }


        public ActionResult ConfirmBookingAdmin(int id)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"SELECT b.Id, b.BookingDateTime, b.BookingDate, b.Status,
                         c.FullName AS CustomerName, c.Email,
                         s.Name AS ServiceName
                         FROM Bookings b
                         JOIN Users c ON b.CustomerId = c.ID
                         JOIN Services s ON b.ServiceId = s.Id
                         WHERE b.Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string email = reader["Email"].ToString();
                    string service = reader["ServiceName"].ToString();
                    string dateTime = Convert.ToDateTime(reader["BookingDateTime"]).ToString("f");
                    string status = "Confirmed";

                    // Update status
                    reader.Close();
                    SqlCommand updateCmd = new SqlCommand("UPDATE Bookings SET Status = @Status WHERE Id = @Id", conn);
                    updateCmd.Parameters.AddWithValue("@Status", status);
                    updateCmd.Parameters.AddWithValue("@Id", id);
                    updateCmd.ExecuteNonQuery();

                    // Send email
                    string subject = "Your Booking is Confirmed";
                    string body = $"<p>Dear Customer,</p><p>Your booking for <strong>{service}</strong> on <strong>{dateTime}</strong> has been <strong>confirmed</strong>.</p><p>Thank you!</p>";
                    SendBookingEmail(email, subject, body);
                    TempData["Message"] = "Email sent successfully.";
                }
            }
           
            return RedirectToAction("AllBookingsAdmin");
        }

        public ActionResult CancelBookingAdmin(int id)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"SELECT b.Id, b.BookingDateTime, b.BookingDate, b.Status,
                         c.FullName AS CustomerName, c.Email,
                         s.Name AS ServiceName
                         FROM Bookings b
                         JOIN Users c ON b.CustomerId = c.ID
                         JOIN Services s ON b.ServiceId = s.Id
                         WHERE b.Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string email = reader["Email"].ToString();
                    string service = reader["ServiceName"].ToString();
                    string dateTime = Convert.ToDateTime(reader["BookingDateTime"]).ToString("f");
                    string status = "Cancelled";

                    // Update status
                    reader.Close();
                    SqlCommand updateCmd = new SqlCommand("UPDATE Bookings SET Status = @Status WHERE Id = @Id", conn);
                    updateCmd.Parameters.AddWithValue("@Status", status);
                    updateCmd.Parameters.AddWithValue("@Id", id);
                    updateCmd.ExecuteNonQuery();

                    // Send email
                    string subject = "Your Booking is Cancelled";
                    string body = $"<p>Dear Customer,</p><p>Your booking for <strong>{service}</strong> on <strong>{dateTime}</strong> has been <strong>cancelled</strong>.</p><p>If this is a mistake, please contact support.</p>";
                    SendBookingEmail(email, subject, body);
                    TempData["Message"] = "Email sent successfully.";
                }
            }

            return RedirectToAction("AllBookingsAdmin");
        }

        public ActionResult RescheduleBookingAdmin(int id)
        {
            using (SqlConnection conn = GetConnection())
            {
                string query = @"SELECT b.Id, b.BookingDateTime, b.BookingDate, b.Status,
                         c.FullName AS CustomerName, c.Email,
                         s.Name AS ServiceName
                         FROM Bookings b
                         JOIN Users c ON b.CustomerId = c.ID
                         JOIN Services s ON b.ServiceId = s.Id
                         WHERE b.Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string email = reader["Email"].ToString();
                    string service = reader["ServiceName"].ToString();
                    DateTime originalDateTime = Convert.ToDateTime(reader["BookingDateTime"]);
                    DateTime newDateTime = originalDateTime.AddDays(1); // Example reschedule logic

                    // Update datetime and status
                    reader.Close();
                    SqlCommand updateCmd = new SqlCommand("UPDATE Bookings SET BookingDateTime = @NewTime, Status = @Status WHERE Id = @Id", conn);
                    updateCmd.Parameters.AddWithValue("@NewTime", newDateTime);
                    updateCmd.Parameters.AddWithValue("@Status", "Rescheduled");
                    updateCmd.Parameters.AddWithValue("@Id", id);
                    updateCmd.ExecuteNonQuery();

                    // Send email
                    string subject = "Your Booking is Rescheduled";
                    string body = $"<p>Dear Customer,</p><p>Your booking for <strong>{service}</strong> has been <strong>rescheduled</strong> to <strong>{newDateTime:f}</strong>.</p><p>Thank you!</p>";
                    SendBookingEmail(email, subject, body);
                    TempData["Message"] = "Email sent successfully.";
                }
            }

            return RedirectToAction("AllBookingsAdmin");
        }

    }

}