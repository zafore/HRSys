using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HRSys.Models;
using Microsoft.AspNet.Identity;

namespace HRSys.Controllers
{
    public class DashboardController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        public ActionResult Index()
        {

            return View();
        }
        // GET: EMPLOYEMENTs
        public JsonResult DepCount()
        {
            var model = db.Pr_Get_Department_Count().Select(x=> new { name = x.DEPT_NAME, y = x.countEmp }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
    }
}
