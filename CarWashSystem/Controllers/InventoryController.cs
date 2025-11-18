using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;
using CarWashSystem.Models;
using CarWashSystem.Models.DAL;

namespace CarWashSystem.Controllers

{
    public class InventoryController : Controller

    {
        public SqlConnection GetConnection()
        {
            string cnstr = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
            SqlConnection cn = new SqlConnection(cnstr);
            return cn;
        }

        public ActionResult Index()
        {
            List<Inventory> inventoryList = new List<Inventory>();

            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT Id, ItemName, Quantity, ReorderLevel FROM Inventory";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Inventory item = new Inventory
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        ItemName = reader["ItemName"].ToString(),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        ReorderLevel = Convert.ToInt32(reader["ReorderLevel"])
                    };

                    inventoryList.Add(item);
                }
            }

            return View(inventoryList);
        }

        public ActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Add(Inventory model)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = GetConnection())
                {
                    string query = @"INSERT INTO Inventory (ItemName, Quantity, ReorderLevel) 
                             VALUES (@ItemName, @Quantity, @ReorderLevel)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ItemName", model.ItemName ?? "");
                    cmd.Parameters.AddWithValue("@Quantity", model.Quantity);
                    cmd.Parameters.AddWithValue("@ReorderLevel", model.ReorderLevel);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                return RedirectToAction("Index");
            }

            return View(model);
        }

        public JsonResult GetAllInventoryAjax()
        {
            List<Inventory> inventoryList = new List<Inventory>();

            using (SqlConnection conn = GetConnection())
            {
                string query = "SELECT * FROM Inventory ORDER BY Id DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    inventoryList.Add(new Inventory
                    {
                        Id = (int)reader["Id"],
                        ItemName = reader["ItemName"].ToString(),
                        Quantity = Convert.ToInt32(reader["Quantity"]),
                        ReorderLevel = Convert.ToInt32(reader["ReorderLevel"]),
                    });
                }

                reader.Close(); // It's good practice to explicitly close the reader
                conn.Close();
            }


            return Json(inventoryList, JsonRequestBehavior.AllowGet);
        }

    }
}