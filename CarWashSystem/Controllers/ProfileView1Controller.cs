using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CarWashSystem.Controllers
{
    public class ProfileView1Controller : Controller
    {
        // GET: ProfileView1
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ProfileView1()
        {
           

            return View(); // Pass to View
        }
    }
}