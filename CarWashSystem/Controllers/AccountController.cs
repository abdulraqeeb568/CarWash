using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using CarWashSystem.Models;

public class AccountController : Controller
{
    public SqlConnection GetConnection()
    {
        string cnstr = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        SqlConnection cn = new SqlConnection(cnstr);
        return cn;
    }

    [HttpGet]
    public ActionResult Register() => View();

    
    [HttpPost]
    public ActionResult Register(UserModel model)
    {
        if (ModelState.IsValid)
        {
            
            using (SqlConnection conn = GetConnection())
            {
                string query = "INSERT INTO Users (FullName, Email, PasswordHash) VALUES (@FullName, @Email, @Password)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", model.FullName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Password", model.Password); // ⚠️ Consider hashing for security

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
            }

            TempData["SuccessMessage"] = "Registration successful! You can now log in.";
            return RedirectToAction("Login");
        }

        return View(model);
    }


    [HttpGet]
    public ActionResult Login(string returnType)
    {
        ViewBag.ReturnType = returnType;
        return View();
    } 

    [HttpPost]
    public ActionResult Login(string email, string password, string returnType)
    {
        using (SqlConnection conn = GetConnection())
        {
            string query = "SELECT Id, FullName FROM Users WHERE Email = @Email AND PasswordHash = @Password";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password); // In production, use hashed password check

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int userId = Convert.ToInt32(reader["Id"]);
                    string fullName = reader["FullName"].ToString();

                    // Set session variables
                    Session["UserId"] = userId;
                    Session["FullName"] = fullName;

                    TempData["SuccessMessage"] = "Login successful!";
                    conn.Close();
                    if(returnType == "Cart")
                    {
                        return RedirectToAction("Cart", "Booking");
                    }
                    else if (returnType == "Booking")
                    {
                        return RedirectToAction("BookingHistory", "Booking");
                    }
                    else
                    {
                        return RedirectToAction("Index", "LocalUser");
                    }
                    
                }
                else
                {
                    TempData["ErrorMessage"] = "Login Fail!";
                    conn.Close();
                    return RedirectToAction("Login", "Account");
                }

                   
            }
        }

        ModelState.AddModelError("", "Invalid email or password.");
        return View();
    }

    public ActionResult Logout()
    {
        Session.Clear();      // Remove all keys and values
        Session.Abandon();    // End the session

        TempData["SuccessMessage"] = "You have been logged out.";
        return RedirectToAction("Index", "LocalUser"); // Adjust controller/action as needed
    }

}