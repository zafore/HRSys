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
        public JsonResult EmpNationalities()
        {
            var model = db.PrGetEmpNationalities().Select(x => new { name = x.Nationality_Name, y = x.NationalityCount }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DepSalarys()
        {
            var model = db.PrTotalSalaryByDep().Select(x => new { name = x.Department_Name_Eng, y = x.Privilege_AMOUNT }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Ages()
        {
            var model = db.PrAgePer().Select(x => new { name = x.AgeRange, y = x.CountAge }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ReportDeparmentDashboard()

        {
            var modelData = db.PrGetDeparmentDashboard().ToList();
            var ModelGreadonli = modelData.Select(o => new { Name = o.TypeName }).Distinct();
            var ModelGread = modelData.Select(o => new { Name = o.TypeName, Ndate = o.Department_Name_Eng }).Distinct();
            var Modeldate = modelData.Select(o => new { o.Department_Name_Eng }).Distinct();

            var Datalist = new Data
            {
                Y = Modeldate.Select(r => r.Department_Name_Eng).ToList()
                ,
                Datalists = ModelGreadonli.Select(i => new Datalists
                {

                    Name = i.Name,


                    data = modelData.Where(m => m.TypeName == i.Name).Select(y => y.DepCount.Value).ToList()




                }).ToList()
            };
            return Json(Datalist, JsonRequestBehavior.AllowGet);
        }
        public class Data
        {

            public List<string> Y { get; set; }
            public List<Datalists> Datalists { get; set; }

        }
        public class Datalists
        {
            public string Name { get; set; }
            public List<int> data { get; set; }

        }
    }
}
