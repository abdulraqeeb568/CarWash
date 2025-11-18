using CarWashSystem.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System;
using System.Web.Mvc;

public class BookingController : Controller
{
    //BookingDAL db = new BookingDAL();

    public SqlConnection GetConnection()
    {
        string cnstr = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        SqlConnection cn = new SqlConnection(cnstr);
        return cn;
    }

    public ActionResult Index()
    {
        List<Booking> data = new List<Booking>();

        using (SqlConnection con = GetConnection())
        {
            string query = "SELECT Id, CustomerId, ServiceId, Status, BookingDate FROM Bookings";

            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Booking booking = new Booking
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    CustomerId = Convert.ToInt32(reader["CustomerId"]),
                    ServiceId = Convert.ToInt32(reader["ServiceId"]),
                    Status = reader["Status"].ToString(),
                    BookingDate = (DateTime)(reader["BookingDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["BookingDate"]))
                };

                data.Add(booking);
            }

            reader.Close();
        }

        return View(data);
    }


    public ActionResult Create()
    {
        return View();
    }

    //[HttpPost]
    //public ActionResult Create(Booking booking)
    //{
    //    db.AddBooking(booking);
    //    return RedirectToAction("Index");
    //}

    //public ActionResult Confirm(int id)
    //{
    //    db.UpdateStatus(id, "Confirmed");
    //    return RedirectToAction("Index");
    //}

    //public ActionResult Cancel(int id)
    //{
    //    db.UpdateStatus(id, "Cancelled");
    //    return RedirectToAction("Index");
    //}

    //public ActionResult Reschedule(int id)
    //{
    //    Booking booking = db.GetAllBookings().FirstOrDefault(b => b.BookingId == id);
    //    return View(booking);
    //}

    //[HttpPost]
    //public ActionResult Reschedule(Booking booking)
    //{
    //    db.UpdateStatus(booking.BookingId, "Rescheduled");
    //    return RedirectToAction("Index");
    //}

    //public ActionResult History(string email)
    //{
    //    var data = db.GetBookingHistory(email);
    //    return View(data);
    //}

  
    // Get SQL connection
   
    // Fetch a service by ID from DB
    private Service GetServiceById(int serviceId)
    {
        Service service = null;

        using (SqlConnection conn = GetConnection())
        {
            string query = "SELECT Id, Name, Description, Price, DurationMinutes FROM Services WHERE Id = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", serviceId);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                service = new Service
                {
                    Id = (int)reader["Id"],
                    Name = reader["Name"].ToString(),
                    Description = reader["Description"].ToString(),
                    Price = Convert.ToDecimal(reader["Price"]),
                    DurationMinutes = (int)reader["DurationMinutes"]
                };
            }

            reader.Close();
        }

        return service;
    }

    public ActionResult Book(int serviceId)
    {
        var service = GetServiceById(serviceId);

        if (service == null)
        {
            return Json(new { success = false, message = "Service not found." }, JsonRequestBehavior.AllowGet);
        }

        if (Session["cart"] == null)
        {
            Session["cart"] = new List<Service>();
        }

        var cart = (List<Service>)Session["cart"];
        cart.Add(service);
        Session["cart"] = cart;

        return Json(new { success = true, message = "Service added to cart." }, JsonRequestBehavior.AllowGet);
    }

    public ActionResult Cart()
    {
        var cart = (List<Service>)Session["cart"] ?? new List<Service>();
        return View(cart);
    }

    // Save booking to database
    private void SaveBooking(Booking booking)
    {
        using (SqlConnection conn = GetConnection())
        {
            string query = @"INSERT INTO Bookings (CustomerId, ServiceId, Status, BookingDate, BookingDateTime) 
                             VALUES (@CustomerId, @ServiceId, @Status, @BookingDate, @BookingDateTime)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerId", booking.CustomerId);
            cmd.Parameters.AddWithValue("@ServiceId", booking.ServiceId);
            cmd.Parameters.AddWithValue("@Status", booking.Status);
            cmd.Parameters.AddWithValue("@BookingDate", booking.BookingDate);
            cmd.Parameters.AddWithValue("@BookingDateTime", booking.BookingDateTime);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Confirm all services in cart as bookings
    [HttpPost]
    public JsonResult ConfirmBooking(DateTime preferredDateTime, List<int> serviceIds)
    {
        var userId = Session["UserId"] as int?;
        if (!userId.HasValue)
        {
            string redirectUrl = Url.Action("Login", "Account", new { returnType = "Cart" });
            return Json(new { success = false, message = "You need to be logged in.", redirecturl = redirectUrl }, JsonRequestBehavior.AllowGet);
        }

        if (serviceIds == null || serviceIds.Count == 0)
            return Json(new { success = false, message = "Your cart is empty." });

        try
        {
            foreach (var serviceId in serviceIds)
            {
                var booking = new Booking
                {
                    CustomerId = userId.Value,
                    ServiceId = serviceId,
                    BookingDateTime = preferredDateTime,
                    Status = "Pending",
                    BookingDate = DateTime.Now
                };

                SaveBooking(booking);
            }

            Session["cart"] = null;
            return Json(new { success = true, message = "Booking confirmed successfully." });
        }
        catch
        {
            return Json(new { success = false, message = "Error occurred while confirming booking." });
        }
    }

    // View all bookings (admin or dashboard)
    public ActionResult AllBookings()
    {
        List<Booking> bookings = new List<Booking>();

        using (SqlConnection conn = GetConnection())
        {
            string query = @"SELECT b.Id, b.CustomerId, b.ServiceId, b.BookingDateTime, b.BookingDate, b.Status,
                             s.Name AS ServiceName,
                             u.Name AS CustomerName
                          FROM Booking b
                             JOIN Service s ON b.ServiceId = s.Id
                             JOIN[User] u ON b.CustomerId = u.Id";

            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                bookings.Add(new Booking
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    CustomerId = Convert.ToInt32(reader["CustomerId"]),
                    ServiceId = Convert.ToInt32(reader["ServiceId"]),
                    BookingDateTime = Convert.ToDateTime(reader["BookingDateTime"]),
                    BookingDate = Convert.ToDateTime(reader["BookingDate"]),
                    Status = reader["Status"].ToString(),
                    Service = new Service
                    {
                        Name = reader["ServiceName"].ToString()
                    },
                    //Customer = new User
                    //{
                    //    Name = reader["CustomerName"].ToString()
                    //}
                });
            }
        }

        return View(bookings);
    }

    // Cancel a booking
    [HttpPost]
    public JsonResult CancelBooking(int id)
    {
        using (SqlConnection conn = GetConnection())
        {
            string query = "UPDATE Booking SET Status = 'Cancelled' WHERE Id = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            return Json(new { success = rows > 0 });
        }
    }

    // Reschedule a booking
    [HttpPost]
    public JsonResult RescheduleBooking(int id, DateTime newDateTime)
    {
        using (SqlConnection conn = GetConnection())
        {
            string query = "UPDATE Booking SET BookingDateTime = @NewTime, Status = 'Rescheduled' WHERE Id = @Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@NewTime", newDateTime);
            cmd.Parameters.AddWithValue("@Id", id);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            return Json(new { success = rows > 0 });
        }
    }

    // View user's booking history
    public ActionResult BookingHistory()
    {
        var userId = Session["UserId"] as int?;
        if (!userId.HasValue)
            return RedirectToAction("Login", "Account", new { returnType = "Booking"});

        List<Booking> bookings = new List<Booking>();

        using (SqlConnection conn = GetConnection())
        {
            string query = @"SELECT b.Id, b.ServiceId, b.BookingDateTime, b.BookingDate, b.Status,
                             s.Name AS ServiceName
                             FROM Bookings b
                             JOIN Services s ON b.ServiceId = s.Id
                             WHERE b.CustomerId = @CustomerId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerId", userId.Value);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                bookings.Add(new Booking
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    ServiceId = Convert.ToInt32(reader["ServiceId"]),
                    BookingDateTime = Convert.ToDateTime(reader["BookingDateTime"]),
                    BookingDate = Convert.ToDateTime(reader["BookingDate"]),
                    Status = reader["Status"].ToString(),
                    Service = new Service
                    {
                        Name = reader["ServiceName"].ToString()
                    }
                });
            }
        }

        return View(bookings);
    }
}



