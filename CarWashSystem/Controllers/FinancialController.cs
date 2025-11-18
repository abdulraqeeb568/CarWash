using System;
using System.Web.Mvc;
using CarWashSystem.Models.DAL;

namespace CarWashSystem.Controllers
{
    public class FinancialController : Controller
    {
        FinancialDAL dal = new FinancialDAL();

        public ActionResult Index()
        {
            ViewBag.TotalSales = dal.GetTotalSales();
            ViewBag.TotalPending = dal.GetTotalPending();
            return View();
        }

        public ActionResult Reports()
        {
            ViewBag.TotalSales = dal.GetTotalSales();
            ViewBag.TotalPending = dal.GetTotalPending();
            ViewBag.TotalPaid = dal.GetTotalPaid();
            return View();
        }
    }
}
