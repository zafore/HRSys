using HRSys.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HRSys.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        public ActionResult Index()
        {
            if (Request.IsAuthenticated || User.IsInRole("Admin") || (User.IsInRole("ReportManager") || User.IsInRole("HRAdmin")))
            {
                var model = db.PrDashboardHeader().FirstOrDefault();
                return View(model);
            }
            else
                return RedirectToAction("MyDetails", "Emp");
            
        }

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