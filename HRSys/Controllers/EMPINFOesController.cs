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
    public class EMPINFOesController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();

        // GET: EMPINFOes
        public ActionResult Index()
        {

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.Employeeslist = db.EMPINFOes.Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).Include(e => e.Nationality).ToList();
            return View();
        }

        // GET: EMPINFOes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMPINFO eMPINFO = db.EMPINFOes.Find(id);
            if (eMPINFO == null)
            {
                return HttpNotFound();
            }
            return View(eMPINFO);
        }

        // GET: EMPINFOes/Create
        public ActionResult Create()
        {
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            return View();
        }

        // POST: EMPINFOes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EMPINFO eMPINFO)
        {
            if (ModelState.IsValid)
            {
                db.EMPINFOes.Add(eMPINFO);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", eMPINFO.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", eMPINFO.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", eMPINFO.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            return View(eMPINFO);
        }

        // GET: EMPINFOes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMPINFO eMPINFO = db.EMPINFOes.Find(id);
            if (eMPINFO == null)
            {
                return HttpNotFound();
            }
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", eMPINFO.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", eMPINFO.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", eMPINFO.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            return View(eMPINFO);
        }

        // POST: EMPINFOes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "EMPID,FIRSTNAME,MIDDLENAME,LASTNAME,ADDRESS,TELEPHONE,EMAILADDRESS,BIRTHDATE,CRDATE,UserId,BLOODTYPEID,PHOTO,MINISTRYCARDNO,MINISTRYCARDTYPE_Id,EMPLOYEE_NO,CompId,MINISTRYCARDNO_Expire,Nationality_Id,MINISTRYCARDNO_From,Relative_Person_One_Name,Relative_Person_Two_Name,Relative_Person_One_Tel,Relative_Person_Two_Tel,GENDER_ID")] EMPINFO eMPINFO)
        {
            if (ModelState.IsValid)
            {
                db.Entry(eMPINFO).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", eMPINFO.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", eMPINFO.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", eMPINFO.Nationality_Id);
            return View(eMPINFO);
        }

        // GET: EMPINFOes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EMPINFO eMPINFO = db.EMPINFOes.Find(id);
            if (eMPINFO == null)
            {
                return HttpNotFound();
            }
            return View(eMPINFO);
        }

        // POST: EMPINFOes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            EMPINFO eMPINFO = db.EMPINFOes.Find(id);
            db.EMPINFOes.Remove(eMPINFO);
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
