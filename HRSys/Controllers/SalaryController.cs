using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HRSys.Models;

namespace HRSys.Controllers
{
    [OutputCache(Duration = 0)]
    [Authorize]
    public class SalaryController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: Salary
        public ActionResult Index()
        {
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.DEPT_ID = new SelectList(db.Departments, "Department_Id", "Department_Name_Eng");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
           //var sALARY_PROCESS = db.SALARY_PROCESS.Include(s => s.SALARY_PROCESS_TYPE);
            return View();
        }
        public JsonResult SearchJson(string Name, string MINISTRYCARDNO, string Employe_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID, int? GENDER_ID, int? COMPID, int? DIVISIONID, int? EMPSTATUSID)
        {
            var model = db.Pr_Get_current__Salary_sumary(System.DateTime.Now.Month, System.DateTime.Now.Year, Name, MINISTRYCARDNO, Employe_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID, DIVISIONID, EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        // GET: Salary/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            if (sALARY_PROCESS == null)
            {
                return HttpNotFound();
            }
            return View(sALARY_PROCESS);
        }

        // GET: Salary/Create
        public ActionResult Create()
        {
            ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME");
            return View();
        }

        public ActionResult SalaryType()
        {

            return View();
        }

        // POST: Salary/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "SALARY_PROCESS_ID,SALARY_PROCESS_TYPE_ID,DEBIT,MONTHLE,FOR_MONTH,FOR_YEAR,CREATED_DATE,CREATED_USERID,UPDATE_DATE,UPDATE_USERID,CREDIT,IS_ACTIVE,DESCRIPTION")] SALARY_PROCESS sALARY_PROCESS)
        {
            if (ModelState.IsValid)
            {
                db.SALARY_PROCESS.Add(sALARY_PROCESS);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            //ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME", sALARY_PROCESS.SALARY_PROCESS_TYPE_ID);
            return View(sALARY_PROCESS);
        }

        // GET: Salary/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            if (sALARY_PROCESS == null)
            {
                return HttpNotFound();
            }
            //ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME", sALARY_PROCESS.SALARY_PROCESS_TYPE_ID);
            return View(sALARY_PROCESS);
        }

        // POST: Salary/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "SALARY_PROCESS_ID,SALARY_PROCESS_TYPE_ID,DEBIT,MONTHLE,FOR_MONTH,FOR_YEAR,CREATED_DATE,CREATED_USERID,UPDATE_DATE,UPDATE_USERID,CREDIT,IS_ACTIVE,DESCRIPTION")] SALARY_PROCESS sALARY_PROCESS)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sALARY_PROCESS).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            //ViewBag.SALARY_PROCESS_TYPE_ID = new SelectList(db.SALARY_PROCESS_TYPE, "SALARY_PROCESS_TYPE_ID", "SALARY_PROCESS_NAME", sALARY_PROCESS.SALARY_PROCESS_TYPE_ID);
            return View(sALARY_PROCESS);
        }

        // GET: Salary/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            if (sALARY_PROCESS == null)
            {
                return HttpNotFound();
            }
            return View(sALARY_PROCESS);
        }

        // POST: Salary/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SALARY_PROCESS sALARY_PROCESS = db.SALARY_PROCESS.Find(id);
            db.SALARY_PROCESS.Remove(sALARY_PROCESS);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
