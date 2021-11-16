using HRSys.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace HRSys.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        private dtappsc1_PresentEntities dbAttend = new dtappsc1_PresentEntities();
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
   
        public ActionResult AttendDashboard()
        {
            ViewData["Department"] = dbAttend.Pr_Report_Department().ToList();
            ViewData["Header"] = dbAttend.Pr_Report_Header().First();
            return View();

        }
        [HttpPost]
        public async Task<ActionResult> ReportMonth()
        {
            var model = dbAttend.Pr_Report_Month().Select(x => new  { name = x.MONTH_Name, y = x.TotalPer }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public async Task<ActionResult> ReportArea()
        {
            var model = dbAttend.Pr_Report_Department().Select(x => new  { name = x.Department_Name, y = x.TotalPer }).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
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