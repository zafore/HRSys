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
using Microsoft.AspNet.Identity.Owin;
using System.Threading.Tasks;
using System.IO;

namespace HRSys.Controllers
{
    public class EmpController : Controller
    {
        private saudicor_HREntities db = new saudicor_HREntities();
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;
        // GET: EMPINFOes
        public ActionResult Index()
        {

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.DEPT_ID = new SelectList(db.DEPARTMENTs, "DEPT_ID", "DEPT_NAME");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.Religion_Id= new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
            ViewBag.Employeeslist = db.EMPINFOes.Where(x=> DbFunctions.TruncateTime(x.Cr_Date)== DbFunctions.TruncateTime(System.DateTime.Now)).Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            return View();
        }
        public ActionResult SearhEmp()
        {

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar");
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name");
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name");
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            ViewBag.DEPT_ID = new SelectList(db.DEPARTMENTs, "DEPT_ID", "DEPT_NAME");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name");
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name");
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME");
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME");
            ViewBag.Employeeslist = db.EMPINFOes.Include(e => e.GENDER).Include(e => e.MINISTRYCARDTYPE).ToList();
            return View();
        }
  
        public JsonResult SearchJson(string Name, string MINISTRYCARDNO, string EMPLOYEE_NO, int? DEPT_ID, int? JOB_DESCRIPTION_ID, int? Nationality_Id, DateTime? FMINISTRYCARDNO_Expire, DateTime? TMINISTRYCARDNO_Expire, int? MINISTRYCARDTYPE_Id, string UserId, DateTime? FEMPLOYMENT_DATE, DateTime? TEMPLOYMENT_DATE, int? EMPID,int? GENDER_ID,int? COMPID,int? DIVISIONID,int? EMPSTATUSID)
        {
            var model = db.Pr_Search_Emp(Name, MINISTRYCARDNO, EMPLOYEE_NO, DEPT_ID, JOB_DESCRIPTION_ID, Nationality_Id, FMINISTRYCARDNO_Expire, TMINISTRYCARDNO_Expire, MINISTRYCARDTYPE_Id, UserId, FEMPLOYMENT_DATE, TEMPLOYMENT_DATE, EMPID, GENDER_ID, COMPID,  DIVISIONID,  EMPSTATUSID).ToList();
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        public JsonResult AddJobDescription()
        {

            return Json("", JsonRequestBehavior.AllowGet);
        }

        public ActionResult EmpDetails(int id)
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
            ViewBag.eMPLOYEMENTs = db.EMPLOYEMENTs.Where(x => x.EMPID == id).Include(e => e.DEPARTMENT).Include(e => e.EMPINFO).Include(e => e.GRADE_LEVEL).Include(e => e.GRADE_LEVEL1).Include(e => e.JOB_DESCRIPTION).ToList();
            ViewBag.DEPT_ID = new SelectList(db.DEPARTMENTs, "DEPT_ID", "DEPT_NAME");
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE");
            ViewBag.PRIVILEGE_ID = new SelectList(db.LEVEL_PRIVILEGES, "PRIVILEGE_ID", "PRIVILEGE_NAME");
            ViewBag.DEDUCTION_MAST_Id = new SelectList(db.DEDUCTION_MAST, "DEDUCTION_MAST_Id", "DEDUCTION_MAST_NAME");
            return View(eMPINFO);
          
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EmpDetails([Bind(Include = "EMPID,FIRSTNAME,MIDDLENAME,LASTNAME,ADDRESS,TELEPHONE,EMAILADDRESS,BIRTHDATE,CRDATE,UserId,BLOODTYPEID,PHOTO,MINISTRYCARDNO,MINISTRYCARDTYPE_Id,EMPLOYEE_NO,CompId,MINISTRYCARDNO_Expire,Nationality_Id,MINISTRYCARDNO_From,Relative_Person_One_Name,Relative_Person_Two_Name,Relative_Person_One_Tel,Relative_Person_Two_Tel,GENDER_ID")] EMPINFO eMPINFO)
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
            ViewBag.eMPLOYEMENTs = db.EMPLOYEMENTs.Where(x => x.EMPID == eMPINFO.EMPID).Include(e => e.DEPARTMENT).Include(e => e.EMPINFO).Include(e => e.GRADE_LEVEL).Include(e => e.GRADE_LEVEL1).Include(e => e.JOB_DESCRIPTION).ToList();
            return  View(eMPINFO);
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
        public ActionResult CreateUsers()
        {
            var model = db.EMPINFOes.Where(x=>x.UserId ==null && x.EMPLOYEE_NO !=null).ToList();
            foreach (var eMPINFO in model)
            {
                var user = new ApplicationUser { UserName = eMPINFO.EMPLOYEE_NO,FullName=eMPINFO.FIRSTNAME, Email = eMPINFO.EMPLOYEE_NO + "@Dt.com" };
                var result =   UserManager.Create(user, eMPINFO.EMPLOYEE_NO);
                if (result.Succeeded)
                {
                    SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                    eMPINFO.UserId = user.Id;
                    db.SaveChanges();
                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");

                    // return RedirectToAction("Index", "Home");
                }
            }
            return View();
        }

        // POST: EMPINFOes/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EMPINFO eMPINFO,int? JOB_DESCRIPTION_ID,int? DEPT_ID,DateTime? EMPLOYMENT_DATE,int? COMPID,int? DIVISIONID)
        {
            if (ModelState.IsValid)
            {
                
                eMPINFO.Cr_UserId= User.Identity.GetUserId();
                eMPINFO.Cr_Date = System.DateTime.Now;
                db.EMPINFOes.Add(eMPINFO);
                db.SaveChanges();
                if (DEPT_ID != null)
                {
                    EMPLOYEMENT model = new EMPLOYEMENT();
                    model.DEPT_ID = DEPT_ID;
                    if (JOB_DESCRIPTION_ID != null)
                    model.JOB_DESCRIPTION_ID = JOB_DESCRIPTION_ID;
                    model.EMPLOYMENT_DATE = EMPLOYMENT_DATE;
                    model.EMPID = eMPINFO.EMPID;
                    model.IS_USED = true;
                    model.EMPLOYMENT_STATUS_ID = 1;
                    db.EMPLOYEMENTs.Add(model);
                    db.SaveChanges();
                 


                }

                if (ModelState.IsValid)
                {
                    var user = new ApplicationUser { UserName = eMPINFO.EMPLOYEE_NO, FullName = eMPINFO.FIRSTNAME, Email = eMPINFO.EMPLOYEE_NO+"@Dt.com" };
                    var result =  UserManager.Create(user, eMPINFO.EMPLOYEE_NO);
                    if (result.Succeeded)
                    {
                         SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        eMPINFO.UserId = user.Id;
                        db.SaveChanges();
                        // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                        // Send an email with this link
                        // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                        // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                        // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");

                        // return RedirectToAction("Index", "Home");
                    }
                    //AddErrors(result);
                }



                return RedirectToAction("Index");
            }

            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", eMPINFO.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", eMPINFO.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", eMPINFO.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1");
            return View(eMPINFO);
        }
        public class DIVISIONInfo
        {
            public int? COMPID { get; set; }
            public int? DIVISIONID { get; set; }
            public string DIVISION_NAME { get; set; }
            public List<DEPARTMENTInfo> DEPARTMENT { get; set; }
        }
        public class DEPARTMENTInfo
        {
            public int? DEPT_ID { get; set; }
            public string DEPT_NAME { get; set; }
            

        }
        public JsonResult GetDIVISIONByCompId(int COMPID)
        {
            try
            {
                var model = db.DIVISIONs.Where(x => x.COMPID == COMPID).Select(x => new DIVISIONInfo
                {
                   COMPID= x.COMPID,
                    DIVISIONID=x.DIVISIONID,
                    DIVISION_NAME=x.DIVISION_NAME,
                    DEPARTMENT=db.DEPARTMENTs.Where(m=>m.DIVISIONID== x.DIVISIONID).Select(r=>new DEPARTMENTInfo { DEPT_ID =r.DEPT_ID , DEPT_NAME =r.DEPT_NAME }).ToList()

                }).ToList();

                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetDepartment(int DIVISIONID)
        {
            try
            {
                var model = db.DEPARTMENTs.Where(x => x.DIVISIONID == DIVISIONID).Select(x=> new {x.DIVISIONID,x.DEPT_NAME,x.DEPT_ID }).ToList();
                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch(Exception ex)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }

        }
        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }
        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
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
            var Deparment = eMPINFO.EMPLOYEMENTs.Where(x => x.EMPID == eMPINFO.EMPID && x.IS_USED == true).FirstOrDefault();
            var Divition = db.DEPARTMENTs.Where(x => x.DEPT_ID == Deparment.DEPT_ID).FirstOrDefault();
            var Copany = db.DIVISIONs.Where(x => x.DIVISIONID == Divition.DIVISIONID).FirstOrDefault();
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", eMPINFO.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", eMPINFO.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", eMPINFO.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1", eMPINFO.BLOODTYPEID);
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name", eMPINFO.Religion_Id);
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name", eMPINFO.Social_status_Id);
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME", Copany.COMPID);
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME", Divition.DIVISIONID);
            ViewBag.DEPT_ID = new SelectList(db.DEPARTMENTs, "DEPT_ID", "DEPT_NAME", Deparment.DEPT_ID);
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", Deparment.JOB_DESCRIPTION_ID);
            return View(eMPINFO);
        }

        // POST: EMPINFOes/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EMPINFO eMPINFO, int? JOB_DESCRIPTION_ID, int? DEPT_ID, DateTime? EMPLOYMENT_DATE, int? COMPID, int? DIVISIONID)
        {
            if (eMPINFO.files != null)
            {
                foreach (var file in eMPINFO.files)
                {
                    if (file != null)
                    {
                        if (file.ContentLength > 0)
                        {
                            var fileName = Path.GetFileName(file.FileName);
                            string time = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Millisecond.ToString();

                            FileInfo fileInfo = new FileInfo(file.FileName);
                            var FileName = time + fileInfo;
                            var path = Path.Combine(Server.MapPath("~/Files"), FileName);
                            file.SaveAs(path);
                            eMPINFO.PHOTO = "~/Files/"+ FileName;


                        }
                    }
                }
            }
            if (ModelState.IsValid)
            {
                db.Entry(eMPINFO).State = EntityState.Modified;
                db.SaveChanges();
               
            }
         
            var Deparment = db.EMPLOYEMENTs.Where(x => x.EMPID == eMPINFO.EMPID && x.IS_USED == true).FirstOrDefault();
            if(Deparment ==null|| Deparment.DEPT_ID != DEPT_ID || Deparment.JOB_DESCRIPTION_ID!= JOB_DESCRIPTION_ID)
            {
                db.Pr_Add_EMPLOYEMENT(JOB_DESCRIPTION_ID, DEPT_ID, eMPINFO.EMPLOYMENT_DATE, eMPINFO.EMPID, User.Identity.GetUserId());

            }
            var Divition = db.DEPARTMENTs.Where(x => x.DEPT_ID == Deparment.DEPT_ID).FirstOrDefault();
            var Copany = db.DIVISIONs.Where(x => x.DIVISIONID == Divition.DIVISIONID).FirstOrDefault();
            ViewBag.GENDER_ID = new SelectList(db.GENDERs, "GENDER_ID", "GENDER_Name_ar", eMPINFO.GENDER_ID);
            ViewBag.MINISTRYCARDTYPE_Id = new SelectList(db.MINISTRYCARDTYPEs, "MINISTRYCARDTYPE_Id", "MINISTRYCARDTYPE_Name", eMPINFO.MINISTRYCARDTYPE_Id);
            ViewBag.Nationality_Id = new SelectList(db.Nationalities, "Nationality_Id", "Nationality_Name", eMPINFO.Nationality_Id);
            ViewBag.BLOODTYPEID = new SelectList(db.BLOODTYPEs, "BLOODTYPEID", "BLOODTYPE1", eMPINFO.BLOODTYPEID);
            ViewBag.Religion_Id = new SelectList(db.Religions, "Religion_Id", "Religion_Name", eMPINFO.Religion_Id);
            ViewBag.Social_status_Id = new SelectList(db.Social_status, "Social_status_Id", "Social_status_Name", eMPINFO.Social_status_Id);
            ViewBag.CompId = new SelectList(db.COMPANYPROFILEs, "COMPID", "COMPNAME", Copany.COMPID);
            ViewBag.DIVISIONID = new SelectList(db.DIVISIONs, "DIVISIONID", "DIVISION_NAME", Divition.DIVISIONID);
            ViewBag.DEPT_ID = new SelectList(db.DEPARTMENTs, "DEPT_ID", "DEPT_NAME", Deparment.DEPT_ID);
            ViewBag.JOB_DESCRIPTION_ID = new SelectList(db.JOB_DESCRIPTION, "JOB_DESCRIPTION_ID", "JOB_TITLE", Deparment.JOB_DESCRIPTION_ID);
            EMPINFO Model = db.EMPINFOes.Find(eMPINFO.EMPID);
            return PartialView("Edit", Model);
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
