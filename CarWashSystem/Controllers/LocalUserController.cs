using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CarWashSystem.Controllers
{
    public class LocalUserController : Controller
    {
        // GET: LocalUser
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult SignIn()
        {  
            return View();
        }
    }
}