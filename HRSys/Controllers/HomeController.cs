using HRSys.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace HRSys.Controllers
{
    [Authorize]
    [OutputCache(Duration = 0)]
    public class HomeController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        private dtappsc1_PresentEntities dbAttend = new dtappsc1_PresentEntities();
        [Authorize]
        public ActionResult Index()
        {
            try
            {
                var EmpId = int.Parse(User.GetEmpId());
                var Emp = db.Employes.Where(x => x.Employe_Id == EmpId).FirstOrDefault();
                var LoginData = db.UserLogs.Where(x => x.Employe_Id == EmpId).Any();
                if (LoginData)
                {
                    if (Emp.HRPolicy != null)
                    {

                        //if (Request.IsAuthenticated || User.IsInRole("Admin") || (User.IsInRole("ReportManager") || User.IsInRole("HRAdmin")))
                        //{

                        //    return RedirectToAction("Index", "Dashboard");
                        //}
                        //else
                        return RedirectToAction("MyDetails", "Emp");
                        //return RedirectToAction("MyDashboard", "Dashboard");
                    }
                    else
                        return RedirectToAction("Policy", "Account");

                }
                else
                    return RedirectToAction("ResetPassword", "Account");
            }
            catch (Exception ex)
            {
                return RedirectToAction("Login", "Account");
            }
    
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