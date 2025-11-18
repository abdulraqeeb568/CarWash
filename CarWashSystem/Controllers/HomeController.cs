using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CarWashSystem.Models;

namespace CarWashSystem.Controllers
{
    public class HomeController : Controller
    {
        //public ActionResult Index()
        //{
        //    var allItems = dal.GetAllInventory(); // You need to implement this method in InventoryDAL
        //    return View(allItems);
        //}

        // GET: Inventory/Add
        public ActionResult Add()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult Add(Inventory inventory)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        bool isInserted = dal.InsertInventory(inventory);
        //        if (isInserted)
        //        {
        //            ViewBag.Message = "Inventory item added successfully!";
        //            ModelState.Clear(); // Clear form
        //        }
        //        else
        //        {
        //            ViewBag.Message = "Error while adding item.";
        //        }
        //    }
        //    return View();
        //}


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}