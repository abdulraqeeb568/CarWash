using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using CarWashSystem.Models;



namespace CarWashSystem.Models.DAL

{

    public class InventoryDAL

    {

        string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;



        public bool InsertInventory(Inventory inventory)

        {

            using (SqlConnection con = new SqlConnection(connectionString))

            {

                string query = "INSERT INTO Inventory (ItemName, Quantity, ReorderLevel) VALUES (@ItemName, @Quantity, @ReorderLevel)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ItemName", inventory.ItemName);
                cmd.Parameters.AddWithValue("@Quantity", inventory.Quantity);
                cmd.Parameters.AddWithValue("@ReorderLevel", inventory.ReorderLevel);

                con.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
        public List<Inventory> GetAllInventory()
        {
            List<Inventory> inventoryList = new List<Inventory>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, ItemName, Quantity, ReorderLevel FROM Inventory";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        Inventory inventory = new Inventory
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            ItemName = reader["ItemName"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            ReorderLevel = Convert.ToInt32(reader["ReorderLevel"])
                        };
                        inventoryList.Add(inventory);
                    }
                }
                reader.Close();
            }
            return inventoryList;

        }
    }
}
