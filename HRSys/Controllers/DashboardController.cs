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
            var model = db.Pr_Get_Department_Count().Select(x=> new { name = x.DEPT_NAME, y = x.countEmp,id=x.ID }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EmpNationalities()
        {
            var model = db.PrGetEmpNationalities().Select(x => new { name = x.Nationality_Name, y = x.NationalityCount, Nationality_Id=x.Nationality_Id }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public PartialViewResult _EmpNationalDetail(int Nationality_Id)
        {
            var model = db.PrGetEmpNationaleDetail(Nationality_Id).ToList();
            ViewBag.EmpNatonal = model;
            return PartialView();
        }
        public JsonResult DepSalarys()
        {
            var model = db.PrTotalSalaryByDep().Select(x => new { name = x.Department_Name_Eng, y = x.Pers, Privilege_AMOUNT= x.Privilege_AMOUNT,id=x.id, DEPT_ID=x.DEPT_ID  }).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);
        }
        public PartialViewResult _EmpSalary(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_current__Salary_sumary(System.DateTime.Now.Month, System.DateTime.Now.Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            ViewBag.SalaryDetail = model;
            return PartialView();

        }
        public JsonResult Ages()
        {
            var model = db.PrAgePer().Select(x => new { name = x.AgeRange, y = x.pers,count=x.CountAge }).ToList();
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
            public int id { get; set; }
            public string Name { get; set; }
            public List<int> data { get; set; }

        }
    }
}
