using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CarWashSystem.Models; // For Promotion, CustomerSegment
using CarWashSystem.Models.DAL; // For MarketingDAL, CustomerDAL
using CarWashSystem.Models.ViewModels; // For NewsletterViewModel

namespace CarWashSystem.Controllers
{
    // You might want to add an [Authorize] attribute here to restrict access to admin users
    public class MarketingController : Controller
    {
        private MarketingDAL marketingDAL = new MarketingDAL();
        private CustomerDAL customerDAL = new CustomerDAL(); // Assuming you have this DAL to fetch Customer details

        // GET: Marketing - Dashboard for Marketing Tools
        public ActionResult Index()
        {
            // Populate dashboard summary data
            ViewBag.ActivePromotions = marketingDAL.GetAllPromotions()
                                                   .Where(p => p.IsActive && p.EndDate >= DateTime.Today)
                                                   .Count();
            ViewBag.TotalSegments = marketingDAL.GetAllCustomerSegments().Count();
            return View();
        }

        // --- Promotions Management ---

        // GET: Marketing/Promotions (List all promotions)
        public ActionResult Promotions()
        {
            List<Promotion> promotions = marketingDAL.GetAllPromotions();
            return View(promotions);
        }

        // GET: Marketing/CreatePromotion (Display form to create a new promotion)
        public ActionResult CreatePromotion()
        {
            // Optional: If you need to select ApplicableServiceId from a dropdown,
            // you would fetch services here and pass them via ViewBag or the model.
            // Example: ViewBag.Services = new SelectList(new ServiceDAL().GetAllServices(), "ServiceId", "ServiceName");
            return View(new Promotion { StartDate = DateTime.Today, EndDate = DateTime.Today.AddMonths(1), IsActive = true });
        }

        // POST: Marketing/CreatePromotion (Handle form submission for new promotion)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePromotion(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                // Set creation date
                promotion.CreatedDate = DateTime.Now;
                if (marketingDAL.InsertPromotion(promotion))
                {
                    TempData["Message"] = "Promotion created successfully!";
                    return RedirectToAction("Promotions");
                }
                ModelState.AddModelError("", "Error creating promotion. Ensure unique promotion code if applicable.");
            }
            // If model state is invalid, re-populate dropdowns if any
            // ViewBag.Services = new SelectList(new ServiceDAL().GetAllServices(), "ServiceId", "ServiceName", promotion.ApplicableServiceId);
            return View(promotion);
        }

        // GET: Marketing/EditPromotion/5 (Display form to edit an existing promotion)
        public ActionResult EditPromotion(int id)
        {
            Promotion promotion = marketingDAL.GetPromotionById(id);
            if (promotion == null)
            {
                return HttpNotFound();
            }
            // Optional: If you need to select ApplicableServiceId from a dropdown
            // ViewBag.Services = new SelectList(new ServiceDAL().GetAllServices(), "ServiceId", "ServiceName", promotion.ApplicableServiceId);
            return View(promotion);
        }

        // POST: Marketing/EditPromotion (Handle form submission for editing promotion)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPromotion(Promotion promotion)
        {
            if (ModelState.IsValid)
            {
                // Preserve the original creation date if it's not being edited
                Promotion originalPromotion = marketingDAL.GetPromotionById(promotion.PromotionId);
                if (originalPromotion != null)
                {
                    promotion.CreatedDate = originalPromotion.CreatedDate;
                }

                if (marketingDAL.UpdatePromotion(promotion))
                {
                    TempData["Message"] = "Promotion updated successfully!";
                    return RedirectToAction("Promotions");
                }
                ModelState.AddModelError("", "Error updating promotion.");
            }
            // If model state is invalid, re-populate dropdowns if any
            // ViewBag.Services = new SelectList(new ServiceDAL().GetAllServices(), "ServiceId", "ServiceName", promotion.ApplicableServiceId);
            return View(promotion);
        }

        // GET: Marketing/DeletePromotion/5 (Display confirmation for deleting a promotion)
        public ActionResult DeletePromotion(int id)
        {
            Promotion promotion = marketingDAL.GetPromotionById(id);
            if (promotion == null)
            {
                return HttpNotFound();
            }
            return View(promotion);
        }

        // POST: Marketing/DeletePromotion/5 (Handle deletion confirmation)
        [HttpPost, ActionName("DeletePromotion")]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePromotionConfirmed(int id)
        {
            if (marketingDAL.DeletePromotion(id))
            {
                TempData["Message"] = "Promotion deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Error deleting promotion.";
            }
            return RedirectToAction("Promotions");
        }

        // --- Customer Segments Management ---

        // GET: Marketing/CustomerSegments (List all customer segments)
        public ActionResult CustomerSegments()
        {
            List<CustomerSegment> segments = marketingDAL.GetAllCustomerSegments();
            return View(segments);
        }

        // GET: Marketing/CreateSegment (Display form to create a new segment)
        public ActionResult CreateSegment()
        {
            return View();
        }

        // POST: Marketing/CreateSegment (Handle form submission for new segment)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSegment(CustomerSegment segment)
        {
            if (ModelState.IsValid)
            {
                segment.CreatedDate = DateTime.Now; // Set creation date
                if (marketingDAL.InsertCustomerSegment(segment))
                {
                    TempData["Message"] = "Customer Segment created successfully!";
                    return RedirectToAction("CustomerSegments");
                }
                ModelState.AddModelError("", "Error creating segment. Segment name might not be unique.");
            }
            return View(segment);
        }

        // GET: Marketing/EditSegment/5 (Display form to edit an existing segment)
        public ActionResult EditSegment(int id)
        {
            CustomerSegment segment = marketingDAL.GetCustomerSegmentById(id);
            if (segment == null)
            {
                return HttpNotFound();
            }
            return View(segment);
        }

        // POST: Marketing/EditSegment (Handle form submission for editing segment)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditSegment(CustomerSegment segment)
        {
            if (ModelState.IsValid)
            {
                // Preserve the original creation date
                CustomerSegment originalSegment = marketingDAL.GetCustomerSegmentById(segment.SegmentId);
                if (originalSegment != null)
                {
                    segment.CreatedDate = originalSegment.CreatedDate;
                }

                if (marketingDAL.UpdateCustomerSegment(segment))
                {
                    TempData["Message"] = "Customer Segment updated successfully!";
                    return RedirectToAction("CustomerSegments");
                }
                ModelState.AddModelError("", "Error updating segment.");
            }
            return View(segment);
        }

        // GET: Marketing/DeleteSegment/5 (Display confirmation for deleting a segment)
        public ActionResult DeleteSegment(int id)
        {
            CustomerSegment segment = marketingDAL.GetCustomerSegmentById(id);
            if (segment == null)
            {
                return HttpNotFound();
            }
            return View(segment);
        }

        // POST: Marketing/DeleteSegment/5 (Handle deletion confirmation)
        [HttpPost, ActionName("DeleteSegment")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteSegmentConfirmed(int id)
        {
            if (marketingDAL.DeleteCustomerSegment(id))
            {
                TempData["Message"] = "Customer Segment deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Error deleting segment.";
            }
            return RedirectToAction("CustomerSegments");
        }

        // GET: Marketing/ManageSegmentCustomers/5 (Display lists of customers in/not in segment)
        public ActionResult ManageSegmentCustomers(int id)
        {
            CustomerSegment segment = marketingDAL.GetCustomerSegmentById(id);
            if (segment == null)
            {
                return HttpNotFound();
            }

            ViewBag.Segment = segment; // Pass the segment object
            // CustomersInSegment is already populated by GetCustomerSegmentById
            ViewBag.CustomersNotInSegment = marketingDAL.GetCustomersNotInSegment(id);

            return View(segment); // Pass segment model for its details, customers are in segment.SegmentCustomers
        }

        // POST: Marketing/AddCustomerToSegment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCustomerToSegment(int segmentId, int customerId)
        {
            if (marketingDAL.AddCustomerToSegment(segmentId, customerId))
            {
                TempData["Message"] = "Customer added to segment.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to add customer to segment (customer might already be in this segment).";
            }
            return RedirectToAction("ManageSegmentCustomers", new { id = segmentId });
        }

        // POST: Marketing/RemoveCustomerFromSegment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveCustomerFromSegment(int segmentId, int customerId)
        {
            if (marketingDAL.RemoveCustomerFromSegment(segmentId, customerId))
            {
                TempData["Message"] = "Customer removed from segment.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to remove customer from segment.";
            }
            return RedirectToAction("ManageSegmentCustomers", new { id = segmentId });
        }

        // --- Newsletter/Offers Sending ---

        // GET: Marketing/SendNewsletter (Display the form for sending newsletters)
        public ActionResult SendNewsletter()
        {
            var model = new NewsletterViewModel();
            // Populate the dropdown with existing customer segments
            model.CustomerSegments = new SelectList(marketingDAL.GetAllCustomerSegments(), "SegmentId", "SegmentName");
            return View(model);
        }

        // POST: Marketing/SendNewsletter (Handle newsletter sending)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SendNewsletter(NewsletterViewModel model)
        {
            if (ModelState.IsValid)
            {
                List<string> recipientEmails = new List<string>();

                if (model.SendToAllCustomers)
                {
                    recipientEmails = marketingDAL.GetCustomerEmailsForNewsletter(true, null);
                }
                else if (model.SelectedSegmentIds != null && model.SelectedSegmentIds.Any())
                {
                    recipientEmails = marketingDAL.GetCustomerEmailsForNewsletter(false, model.SelectedSegmentIds);
                }
                else
                {
                    ModelState.AddModelError("", "Please select 'Send to All Customers' or at least one customer segment.");
                    // Re-populate dropdown on error
                    model.CustomerSegments = new SelectList(marketingDAL.GetAllCustomerSegments(), "SegmentId", "SegmentName", model.SelectedSegmentIds);
                    return View(model);
                }

                if (!recipientEmails.Any())
                {
                    ModelState.AddModelError("", "No eligible customers found for the selected criteria. No email will be sent.");
                    // Re-populate dropdown on error
                    model.CustomerSegments = new SelectList(marketingDAL.GetAllCustomerSegments(), "SegmentId", "SegmentName", model.SelectedSegmentIds);
                    return View(model);
                }

                // --- IMPORTANT: This is where you would integrate with a real email sending service ---
                // For demonstration purposes, we'll just simulate the sending and show recipients.
                // In a production app, you would use a library like MailKit, SendGrid, Mailgun, etc.
                /* Example of a basic SmtpClient usage (requires configuration in Web.config):
                try
                {
                    System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
                    mail.From = new System.Net.Mail.MailAddress("your_carwash_email@example.com", "Car Wash Management"); // Your sender email
                    foreach (string email in recipientEmails)
                    {
                        mail.To.Add(email);
                    }
                    mail.Subject = model.Subject;
                    mail.Body = model.MessageBody;
                    mail.IsBodyHtml = true; // If your message body is HTML

                    System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
                    smtp.Send(mail); // This sends the email(s)

                    TempData["Message"] = $"Newsletter sent to {recipientEmails.Count} recipients!";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Failed to send newsletter: {ex.Message}";
                    // Log the exception (e.g., using a logging framework)
                    // You might want to remove this for production if it exposes sensitive details
                }
                */

                // Simulation: Store recipients in TempData to display on confirmation page
                TempData["Message"] = $"Newsletter simulated successfully to {recipientEmails.Count} recipients!";
                TempData["SimulatedRecipients"] = string.Join(", ", recipientEmails.Take(5)) + (recipientEmails.Count > 5 ? ", ..." : ""); // Show first few recipients

                return RedirectToAction("MarketingConfirmation");
            }

            // If ModelState is not valid, re-populate segments for the view
            model.CustomerSegments = new SelectList(marketingDAL.GetAllCustomerSegments(), "SegmentId", "SegmentName", model.SelectedSegmentIds);
            return View(model);
        }

        // GET: Marketing/MarketingConfirmation (A simple confirmation page after sending newsletter)
        public ActionResult MarketingConfirmation()
        {
            return View();
        }
    }
}