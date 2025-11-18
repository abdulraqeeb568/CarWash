using System.Collections.Generic;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using CarWashSystem.Models; // Assuming your models are in this namespace

namespace CarWashSystem.Controllers
{
    public class ServiceController : Controller
    {

        public SqlConnection GetConnection()
        {
            string cnstr = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
            SqlConnection cn = new SqlConnection(cnstr);
            return cn;
        }

        // GET: Service
        public ActionResult ManageServices()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Add(Service model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = GetConnection())
                {
                    string query = @"INSERT INTO Services (Name, Description, Price, DurationMinutes, IsActive) 
                             VALUES (@Name, @Description, @Price, @DurationMinutes, @IsActive)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", model.Name);
                    cmd.Parameters.AddWithValue("@Description", model.Description ?? "");
                    cmd.Parameters.AddWithValue("@Price", model.Price);
                    cmd.Parameters.AddWithValue("@DurationMinutes", model.DurationMinutes);
                    cmd.Parameters.AddWithValue("@IsActive", model.IsActive);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                return Json(new { success = true });
            }

            return Json(new { success = false, error = "Invalid input." });
        }


        public JsonResult GetAllServicesAjax()
        {
            List<Service> services = new List<Service>();

            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT * FROM Services ORDER BY Id DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    services.Add(new Service
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        DurationMinutes = Convert.ToInt32(reader["DurationMinutes"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    });
                }

                conn.Close();
            }

            return Json(services, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UserSideServicesView()
        {
            List<Service> services = new List<Service>();

            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT * FROM Services WHERE IsActive = 1 ORDER BY Id DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    services.Add(new Service
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Price = Convert.ToDecimal(reader["Price"]),
                        DurationMinutes = Convert.ToInt32(reader["DurationMinutes"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    });
                }

                conn.Close();
            }

            return View(services); // Pass to View
        }


    }
}