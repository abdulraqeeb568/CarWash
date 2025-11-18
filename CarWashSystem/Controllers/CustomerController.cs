using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using CarWashSystem.Models;
using CarWashSystem.Models.DAL;

namespace CarWashSystem.Controllers
{
    public class CustomerController : Controller
    {
        private CustomerDAL customerDAL = new CustomerDAL();

        // GET: Customer - List all customers
        public ActionResult Index()
        {
            List<Customer> customers = customerDAL.GetAllCustomers();
            return View(customers);
        }

        // GET: Customer/Details/5 - View customer profile and history
        public ActionResult Details(int id)
        {
            Customer customer = customerDAL.GetCustomerById(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // GET: Customer/Create - Display form to create a new customer
        public ActionResult Create()
        {
            return View(new Customer { RegistrationDate = DateTime.Today, IsActive = true });
        }

        // POST: Customer/Create - Handle form submission for new customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                if (customerDAL.InsertCustomer(customer))
                {
                    TempData["Message"] = "Customer added successfully!";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Error adding customer. Check email for uniqueness.");
            }
            return View(customer);
        }

        // GET: Customer/Edit/5 - Display form to edit customer
        public ActionResult Edit(int id)
        {
            Customer customer = customerDAL.GetCustomerById(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // POST: Customer/Edit - Handle form submission for editing customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                if (customerDAL.UpdateCustomer(customer))
                {
                    TempData["Message"] = "Customer updated successfully!";
                    return RedirectToAction("Details", new { id = customer.Id });
                }
                ModelState.AddModelError("", "Error updating customer.");
            }
            return View(customer);
        }

        // GET: Customer/Delete/5 - Display confirmation for deleting customer
        public ActionResult Delete(int id)
        {
            Customer customer = customerDAL.GetCustomerById(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // POST: Customer/Delete/5 - Handle deletion confirmation
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (customerDAL.DeleteCustomer(id))
            {
                TempData["Message"] = "Customer deleted successfully!";
                return RedirectToAction("Index");
            }
            TempData["ErrorMessage"] = "Error deleting customer.";
            return RedirectToAction("Details", new { id = id });
        }

        // GET: Customer/SendNotification/5 - Display form to send a notification to a specific customer
        public ActionResult SendNotification(int id)
        {
            Customer customer = customerDAL.GetCustomerById(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            ViewBag.Customer = customer; // Pass customer details to the view
            return View(); // This view will contain the form for sending messages/emails
        }

        // POST: Customer/SendNotification - Handle notification submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendNotification(int customerId, string subject, string message)
        {
            Customer customer = customerDAL.GetCustomerById(customerId);
            if (customer == null)
            {
                ModelState.AddModelError("", "Customer not found.");
                return View();
            }

            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(message))
            {
                ModelState.AddModelError("", "Subject and Message cannot be empty.");
                ViewBag.Customer = customer;
                return View();
            }

            // In a real application, you would integrate with an email/SMS sending service here.
            // For now, we'll just simulate it and set a success message.

            // Example of sending an email (conceptual, requires an email sending library/service setup)
            // try
            // {
            //     EmailService.SendEmail(customer.Email, subject, message);
            //     TempData["Message"] = $"Notification sent to {customer.FullName} (Email: {customer.Email})";
            // }
            // catch (Exception ex)
            // {
            //     // Log the error
            //     TempData["ErrorMessage"] = "Failed to send notification: " + ex.Message;
            // }

            TempData["Message"] = $"Notification simulated successfully for {customer.FullName} to {customer.Email}. Subject: '{subject}', Message: '{message}'";
            return RedirectToAction("Details", new { id = customerId });
        }

        public SqlConnection GetConnection()
        {
            string cnstr = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
            SqlConnection cn = new SqlConnection(cnstr);
            return cn;
        }

        public ActionResult CustomersList()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection conn = GetConnection())
            {
                string query = @"
            SELECT Email, Id, FullName, PasswordHash
            FROM Users";

                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    customers.Add(new Customer
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["FullName"].ToString(),
                        Email = reader["Email"].ToString(),
                        PasswordHash = reader["PasswordHash"].ToString()
                    });
                }
            }

            return View(customers);
        }

    }
}