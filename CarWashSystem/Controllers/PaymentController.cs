//using System;
//using System.Web.Mvc;
//using CarWashSystem.Models;
//using CarWashSystem.Models.DAL;

//namespace CarWashSystem.Controllers
//{
//    public class PaymentController : Controller
//    {
//        PaymentDAL dal = new PaymentDAL();
//        InvoiceDAL invoiceDAL = new InvoiceDAL();

//        public ActionResult Add(int invoiceId)
//        {
//            ViewBag.Invoice = invoiceDAL.GetInvoiceById(invoiceId);
//            return View();
//        }

//        [HttpPost]
//        public ActionResult Add(Payment payment)
//        {
//            payment.PaymentDate = DateTime.Now;

//            if (dal.InsertPayment(payment))
//                return RedirectToAction("Details", "Invoice", new { id = payment.InvoiceId });

//            ViewBag.Msg = "Error recording payment";
//            return View(payment);
//        }

//        public ActionResult List(int invoiceId)
//        {
//            ViewBag.Invoice = invoiceDAL.GetInvoiceById(invoiceId);
//            return View(dal.GetPaymentsByInvoice(invoiceId));
//        }
//    }
//}
