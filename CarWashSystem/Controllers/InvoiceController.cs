//using System;
//using System.Web.Mvc;
//using CarWashSystem.Models;
//using CarWashSystem.Models.DAL;

//namespace CarWashSystem.Controllers
//{
//    public class InvoiceController : Controller
//    {
//        InvoiceDAL dal = new InvoiceDAL();

//        public ActionResult List()
//        {
//            return View(dal.GetAllInvoices());
//        }

//        public ActionResult Create()
//        {
//            return View();
//        }

//        [HttpPost]
//        public ActionResult Create(Invoice invoice)
//        {
//            invoice.InvoiceDate = DateTime.Now;
//            invoice.BalanceDue = invoice.TotalAmount - invoice.AmountPaid;

//            if (dal.InsertInvoice(invoice))
//                return RedirectToAction("List");

//            ViewBag.Msg = "Error saving invoice";
//            return View(invoice);
//        }

//        public ActionResult Details(int id)
//        {
//            return View(dal.GetInvoiceById(id));
//        }
//    }
//}
