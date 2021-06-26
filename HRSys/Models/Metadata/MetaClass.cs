using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRSys.Models
{
    [MetadataType(typeof(MachineMetaData))]
    public partial class Machine
    {


    }
    public class MachineMetaData
    {



        [Display(Name = "Machin eNumber")]
        public int MachineNumber { get; set; }
        [Display(Name = "Machine Name")]
        public string MachineName { get; set; }
        [Display(Name = "عنوان الشبكة")]
        public string MachineIP { get; set; }
        [Display(Name = "رقم المنفذ")]
        public int Port { get; set; }
        [Display(Name = "موقع الجهاز")]
        public string Location { get; set; }
        [Display(Name = "حالة عمل الجهاز")]
        public bool MachineActive { get; set; }
    }

    [MetadataType(typeof(EmployeesMetaData))]
    public partial class EMPINFO
    {


    }
    public class EmployeesMetaData
    {

        [Display(Name = "Emp Id")]
        public int EMPID { get; set; }
        [Display(Name = "First Name")]
        public string FIRSTNAME { get; set; }
        [Display(Name = "Middle Name")]
        public string MIDDLENAME { get; set; }
        [Display(Name = "Last Name")]
        public string LASTNAME { get; set; }
        [Display(Name = "Address")]
        public string ADDRESS { get; set; }
        [Display(Name = "Mobile No.")]
        public string TELEPHONE { get; set; }
        [Display(Name = "Email Address")]
        public string EMAILADDRESS { get; set; }
        [Display(Name = "Birth Date")]
        public Nullable<System.DateTime> BIRTHDATE { get; set; }
        public Nullable<System.DateTime> CRDATE { get; set; }
        public Nullable<int> UserId { get; set; }
        [Display(Name = "Blood Type")]
        public Nullable<int> BLOODTYPEID { get; set; }
        [Display(Name = "Photo")]
        public string PHOTO { get; set; }
        [Display(Name = "Id/Iqama")]
        public string MINISTRYCARDNO { get; set; }
        [Display(Name = "Id Type")]
        public Nullable<int> MINISTRYCARDTYPE_Id { get; set; }
        [Display(Name = "Emp No.")]
        public string EMPLOYEE_NO { get; set; }
        [Display(Name = "Company")]
        public Nullable<int> CompId { get; set; }
        [Display(Name = "Id Expired Date")]
        public Nullable<System.DateTime> MINISTRYCARDNO_Expire { get; set; }
        [Display(Name = "Nationality")]
        public Nullable<int> Nationality_Id { get; set; }
        [Display(Name = "Id From")]
        public string MINISTRYCARDNO_From { get; set; }
        [Display(Name = "Relative Person one")]
        public string Relative_Person_One_Name { get; set; }
        [Display(Name = "Relative Person two ")]
        public string Relative_Person_Two_Name { get; set; }
        [Display(Name = "Relative Person one Mobile ")]
        public string Relative_Person_One_Tel { get; set; }
        [Display(Name = "Relative Person two Mobile  ")]
        public string Relative_Person_Two_Tel { get; set; }
        [Display(Name = "Gender")]
        public Nullable<int> GENDER_ID { get; set; }



    }

    [MetadataType(typeof(GENDERMeta))]
    public partial class GENDER
    {


    }
    public class GENDERMeta
    {
        [Display(Name = "GENDER")]
        public int GENDER_ID { get; set; }
        [Display(Name = "GENDER")]
        public string GENDER_Name_ar { get; set; }
                [Display(Name = "GENDER")]
        public string GENDER_Name { get; set; }
    }
    [MetadataType(typeof(NationalityMeta))]
    public partial class Nationality
    {


    }
    public class NationalityMeta
    {
        [Display(Name = "Nationality")]
        public string Nationality_Name { get; set; }
    }
    [MetadataType(typeof(Pr_Search_EmpData))]
    public partial class Pr_Search_Emp_Result
    {


    }
    public class Pr_Search_EmpData
    {
        [Display(Name = "Emp Id")]
        public int EMPID { get; set; }
        [Display(Name = "First Name")]
        public string FIRSTNAME { get; set; }
        [Display(Name = "Middle Name")]
        public string MIDDLENAME { get; set; }
        [Display(Name = "Last Name")]
        public string LASTNAME { get; set; }
        [Display(Name = "Address")]
        public string ADDRESS { get; set; }
        [Display(Name = "Mobile No.")]
        public string TELEPHONE { get; set; }
        [Display(Name = "Email Address")]
        public string EMAILADDRESS { get; set; }
        [Display(Name = "Birth Date")]
        public Nullable<System.DateTime> BIRTHDATE { get; set; }
        public Nullable<System.DateTime> CRDATE { get; set; }
        public Nullable<int> UserId { get; set; }
        [Display(Name = "Blood Type")]
        public Nullable<int> BLOODTYPEID { get; set; }
        [Display(Name = "Photo")]
        public string PHOTO { get; set; }
        [Display(Name = "Id/Iqama")]
        public string MINISTRYCARDNO { get; set; }
        [Display(Name = "Id Type")]
        public Nullable<int> MINISTRYCARDTYPE_Id { get; set; }
        [Display(Name = "Emp No.")]
        public string EMPLOYEE_NO { get; set; }
        [Display(Name = "Company")]
        public Nullable<int> CompId { get; set; }
        [Display(Name = "Id Expired Date")]
        public Nullable<System.DateTime> MINISTRYCARDNO_Expire { get; set; }
        [Display(Name = "Nationality")]
        public Nullable<int> Nationality_Id { get; set; }
        [Display(Name = "Id From")]
        public string MINISTRYCARDNO_From { get; set; }
        [Display(Name = "Relative Person one")]
        public string Relative_Person_One_Name { get; set; }
        [Display(Name = "Relative Person two ")]
        public string Relative_Person_Two_Name { get; set; }
        [Display(Name = "Relative Person one Mobile ")]
        public string Relative_Person_One_Tel { get; set; }
        [Display(Name = "Relative Person two Mobile  ")]
        public string Relative_Person_Two_Tel { get; set; }
        [Display(Name = "Gender")]
        public Nullable<int> GENDER_ID { get; set; }
        [Display(Name = "EMPLOYEMENT ID")]
        public Nullable<int> EMPLOYEMENT_ID { get; set; }
        [Display(Name = "Aco")]
        public Nullable<int> ACNO { get; set; }
        [Display(Name = "Status")]
        public Nullable<bool> IS_USED { get; set; }
        [Display(Name = "EMPLOYMENT STATUS")]
        public Nullable<int> EMPLOYMENT_STATUS_ID { get; set; }
        [Display(Name = "JOB DESCRIPTION ID")]
        public Nullable<int> JOB_DESCRIPTION_ID { get; set; }
        [Display(Name = "EMPLOYMENT DATE")]
        public Nullable<System.DateTime> EMPLOYMENT_DATE { get; set; }
        [Display(Name = "DEPT_ID")]
        public Nullable<int> DEPT_ID { get; set; }
        [Display(Name = "DIVISIONID")]
        public Nullable<int> DIVISIONID { get; set; }
        [Display(Name = "Department")]
        public string DEPT_NAME { get; set; }
        [Display(Name = "Blood")]
        public string BLOODTYPE { get; set; }
        [Display(Name = "Gender")]
        public string GENDER_Name_ar { get; set; }
        [Display(Name = "Gender")]
        public string GENDER_Name { get; set; }
        [Display(Name = "Status")]
        public string EMPSTATUSNAME { get; set; }
        [Display(Name = "Nationality")]
        public string Nationality_Name { get; set; }
        [Display(Name = "ID Type")]
        public string MINISTRYCARDTYPE_Name { get; set; }
        [Display(Name = "Job Title")]
        public string JOB_TITLE { get; set; }
        [Display(Name = "Job description")]
        public string JOB_DESCRIPTION { get; set; }
        [Display(Name = "Head of Office")]
        public Nullable<bool> HEAD_OF_OFFICE { get; set; }
        [Display(Name = "Age")]
        public Nullable<decimal> age { get; set; }




    }

    [MetadataType(typeof(ShiftMetaData))]
    public partial class Shift
    {


    }
    public class ShiftMetaData
    {
        [Display(Name = "الدوام")]
        public string Shift_Name { get; set; }
        [Display(Name = "خروج في اليوم التالي")]
        public Nullable<bool> NextDayLogout { get; set; }
        [Display(Name = "بيان")]
        public string Shift_Note { get; set; }
        [Display(Name = "حالة الدوام")]
        public bool Shift_InUse { get; set; }
        [Display(Name = "تاريخ الادخال")]
        public System.DateTime Shift_Cr_Date { get; set; }




    }

    [MetadataType(typeof(Pr_New_Shift_DetailsMetaData))]
    public partial class Pr_New_Shift_Details_Result
    {


    }
    public class Pr_New_Shift_DetailsMetaData
    {

        [Display(Name = "اليوم ")]
        public string DayNameAr { get; set; }
        [Display(Name = " عدد الساعات")]
        public Nullable<int> Shift_hours { get; set; }
        [Display(Name = " رقم الفترة")]
        public Nullable<int> Shift_Parts { get; set; }
        [Display(Name = "بداية زمن السماح")]
        public Nullable<System.TimeSpan> Start_Allow_Time { get; set; }
        [Display(Name = "ناية زمن السماح")]
        public Nullable<System.TimeSpan> End_Allow_Time { get; set; }
        [Display(Name = "بداية زمن الرسمي")]
        public Nullable<System.TimeSpan> Start_Shift_Time { get; set; }
        [Display(Name = "نهاية زمن الرسمي")]
        public Nullable<System.TimeSpan> End_Shift_Time { get; set; }
        [Display(Name = "اليوم عطلة")]
        public Nullable<bool> Day_Off { get; set; }

    }



    [MetadataType(typeof(Pr_Report_TotalMetaData))]
    public partial class Pr_Report_Total_Result
    {


    }
    public class Pr_Report_TotalMetaData
    {

        [Display(Name = "No.")]
        public int id { get; set; }
        [Display(Name = "الاسم")]
        public string Employee_Name { get; set; }
        [Display(Name = "رقم")]
        public Nullable<long> Employee_Number { get; set; }
        [Display(Name = "جوال")]
        public string mobile { get; set; }
        [Display(Name = "بريد")]
        public string Email { get; set; }
        [Display(Name = "مجموع الفعلي")]
        public Nullable<decimal> Percent_Active { get; set; }
        [Display(Name = " الرسمي")]
        public Nullable<decimal> Percent_OnShift { get; set; }
        [Display(Name = "مجموع الدقائق")]
        public Nullable<int> SumMinute { get; set; }
        [Display(Name = " الرسمي دقائق")]
        public Nullable<int> onshift { get; set; }
        [Display(Name = "صافي الزمن")]
        public Nullable<decimal> Totalonshift { get; set; }
        [Display(Name = "عدد الايام")]
        public Nullable<int> CountDays { get; set; }
        [Display(Name = "غياب ايام")]
        public Nullable<int> CountAbsence { get; set; }
        [Display(Name = "تاخير صباحي")]
        public Nullable<int> Morning_Delay { get; set; }
        [Display(Name = "الدوام المفترض")]
        public Nullable<int> ShiftHours { get; set; }
        [Display(Name = "صافي الساعات")]
        public Nullable<decimal> Percent_Total { get; set; }

    }
    [MetadataType(typeof(SearchTotalReportMetaData))]
    public partial class SearchTotalReport
    {
        [Display(Name = "الاسم")]
        public string EmpName { get; set; }
        [Display(Name = "رقم")]
        public int? EmpNumber { get; set; }
        [Display(Name = "الادارة")]
        public int Department_Id { get; set; }
        [Display(Name = "من تاريخ")]
        public DateTime? Fdate { get; set; }
        [Display(Name = "الي تاريخ")]
        public DateTime? Tdate { get; set; }
    }
    public class SearchTotalReportMetaData
    {

    }
    [MetadataType(typeof(TotalSheetMetaData))]
    public partial class TotalSheet
    {

    }
    public class TotalSheetMetaData
    {
        [Display(Name = "تاريخ")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> AttendDate { get; set; }
        [Display(Name = "دخول")]
        public Nullable<System.TimeSpan> LoginTime { get; set; }
        [Display(Name = "خروج")]
        public Nullable<System.TimeSpan> Logout { get; set; }
        [Display(Name = "يوم")]
        public string DayNameAr { get; set; }
        [Display(Name = "الفعلي")]
        public Nullable<decimal> Percent_Active { get; set; }
        [Display(Name = "الرسمي")]
        public Nullable<decimal> Percent_OnShift { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<int> Totalonshift { get; set; }
        [Display(Name = "غياب")]
        public Nullable<bool> IsAbsence { get; set; }
        [Display(Name = "ساعات الدوام")]
        public Nullable<int> ShiftHours { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<decimal> Percent_TotalOnShift { get; set; }
        [Display(Name = "صافي الساعات")]
        public Nullable<decimal> Percent_Total { get; set; }
    }

    [MetadataType(typeof(Pr_Report_DetailsMetaData))]
    public partial class Pr_Report_Details_Result
    {

    }
    public class Pr_Report_DetailsMetaData
    {
        [Display(Name = "تاريخ")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> AttendDate { get; set; }
        [Display(Name = " هجري")]
        public Nullable<System.DateTime> AttendDateH { get; set; }
        [Display(Name = "دخول")]
        public Nullable<System.TimeSpan> LoginTime { get; set; }
        [Display(Name = "خروج")]
        public Nullable<System.TimeSpan> Logout { get; set; }
        [Display(Name = "يوم")]
        public string DayNameAr { get; set; }
        [Display(Name = "الفعلي")]
        public Nullable<decimal> Percent_Active { get; set; }
        [Display(Name = "الرسمي")]
        public Nullable<decimal> Percent_OnShift { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<int> Totalonshift { get; set; }
        [Display(Name = "غياب")]
        public Nullable<bool> IsAbsence { get; set; }
        [Display(Name = "ساعات الدوام")]
        public Nullable<int> ShiftHours { get; set; }
        [Display(Name = "مجموع الرسمي")]
        public Nullable<decimal> Percent_TotalOnShift { get; set; }
        [Display(Name = "صافي الساعات")]
        public Nullable<decimal> Percent_Total { get; set; }
    }



    [MetadataType(typeof(AreaMetaData))]
    public partial class Area
    {

    }
    public class AreaMetaData
    {
        [Display(Name = "المنطقة")]
        public int Area_Id { get; set; }
        [Display(Name = "المنطقة")]
        public string Area_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Area_InUse { get; set; }
    }



    [MetadataType(typeof(DepartmentMetaData))]
    public partial class Department
    {

    }
    public class DepartmentMetaData
    {
        [Display(Name = "الادارة")]
        public int Branch_Id { get; set; }
        [Display(Name = "الادارة")]
        public string Department_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Department_InUse { get; set; }

    }



    [MetadataType(typeof(BranchMetaData))]
    public partial class Branch
    {

    }
    public class BranchMetaData
    {
        [Display(Name = "الفرع")]
        public int Branch_Id { get; set; }
        [Display(Name = "الفرع")]
        public string Branch_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Branch_InUse { get; set; }

    }

    [MetadataType(typeof(GovernorateMetaData))]
    public partial class Governorate
    {

    }
    public class GovernorateMetaData
    {


        [Display(Name = "المحافظة")]
        public int Governorate_Id { get; set; }
        [Display(Name = "المحافظة")]
        public string Governorate_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Governorate_Use { get; set; }


    }

    [MetadataType(typeof(Emp_TypeMetaData))]
    public partial class Emp_Type
    {

    }
    public class Emp_TypeMetaData
    {

        [Display(Name = "مسمى وظيفي")]
        public int Emp_Type_Id { get; set; }
        [Display(Name = "مسمى وظيفي")]
        public string EmpTypeName { get; set; }

    }
    [MetadataType(typeof(MilitaryRankMetaData))]
    public partial class MilitaryRank
    {

    }

    public class MilitaryRankMetaData
    {
        [Display(Name = "رتبة عسكرية")]
        public int MilitaryRank_Id { get; set; }
        [Display(Name = "رتبة عسكرية")]
        public string Military_Rank_Name { get; set; }
    }


    [MetadataType(typeof(SectionMetaData))]
    public partial class Section
    {

    }

    public class SectionMetaData
    {
     
        [Display(Name = "الشعبة")]
        public int Section_Id { get; set; }
        [Display(Name = "الشعبة")]
        public string Section_Name { get; set; }
        [Display(Name = "الحالة")]
        public bool Section_InUse { get; set; }
    }


    [MetadataType(typeof(GroupMetaData))]
    public partial class Group
    { 

    }

    public class GroupMetaData
{
    [Display(Name = "اسم المجموعة")]
    public int Group_ID { get; set; }
    [Display(Name = "اسم المجموعة")]
    public string Group_Name { get; set; }
    [Display(Name = "الحالة")]
    public bool Group_In_Use { get; set; }
    [Display(Name = "تاريخ ")]
    public Nullable<System.DateTime> Cr_Date { get; set; }
    [Display(Name = "اسم المجموعة")]
    public Nullable<bool> Is_Default_Group { get; set; }
    [Display(Name = "ملحظات")]
    public string Group_Note { get; set; }


    
    }

    [MetadataType(typeof(RequestMetaData))]
    public partial class Request
    {

    }

    public class RequestMetaData
    {
  
        [Display(Name = "رقم الطلب")]
        public int Request_Id { get; set; }
     
        [Display(Name = "الموظف")]
        public int EmployeeID { get; set; }
        [Display(Name = "تاريخ الطلب")]
        public System.DateTime Request_Date { get; set; }
        [Display(Name = "من الساعة")]
        public Nullable<System.TimeSpan> From_Time { get; set; }
        [Display(Name = "الي الساعة")]
        public Nullable<System.TimeSpan> To_Time { get; set; }
        [Display(Name = "التوضيح")]
        public string Request_Note { get; set; }
        [Display(Name = "ملف مرفق")]
        public int Attachment_Id { get; set; }
        [Display(Name = "طلب جديد")]
        public bool Is_Request_New { get; set; }
        [Display(Name = "من يوم")]
        public Nullable<System.DateTime> From_Date { get; set; }
        [Display(Name = "الي يوم")]
        public Nullable<System.DateTime> To_Date { get; set; }
        [Display(Name = "منهي")]
        public Nullable<bool> Is_Request_End { get; set; }
        [Display(Name = "تاريخ انهاء")]
        public Nullable<System.DateTime> Request_Process_End_Date { get; set; }
     



    }
    [MetadataType(typeof(Request_TypeMetaData))]
    public partial class Request_Type
    {

    }

    public class Request_TypeMetaData
    {

        [Display(Name = "نوع الطلب")]
        public int Request_Type_Id { get; set; }
        [Display(Name = "نوع الطلب")]
        public string Request_Type_Name { get; set; }
    }

    [MetadataType(typeof(EmpDataMetaData))]
    public partial class EmpData
    {
       
            [Display(Name = "رقم الموظف")]
            public int EmployeeID { get; set; }
            [Display(Name = "اسم الموظف")]
            public string Employee_Name { get; set; }
            public long Employee_Number { get; set; }
            public string NT_User { get; set; }
            public string Email { get; set; }
            public string mobile { get; set; }
            public Nullable<bool> Employee_Active { get; set; }
            public string Employee_Photo { get; set; }
            public Nullable<int> Def_MachineID { get; set; }
            public string EmpTypeName { get; set; }
            public string MilitaryRank_Name { get; set; }
            public string Department_Name { get; set; }


        

    }

    public class EmpDataMetaData
    {

        [Display(Name = "نوع الطلب")]
        public int Request_Type_Id { get; set; }
        [Display(Name = "نوع الطلب")]
        public string Request_Type_Name { get; set; }
    }

    [MetadataType(typeof(Fn_Get_EmployeesMetaData))]
    public partial class Fn_Get_Employees_Result
    {

    }
    public class Fn_Get_EmployeesMetaData
    {
        [Display(Name = "رقم الموظف")]
        public int EmployeeID { get; set; }
        [Display(Name = "اسم الموظف")]
        public string Employee_Name { get; set; }
    }


    [MetadataType(typeof(Fn_Get_leaveMetaData))]
    public partial class Fn_Get_leave_Requests_Result
    {

    }
    public class Fn_Get_leaveMetaData
    {
        [Display(Name = "رقم الموظف")]
        public int EmployeeID { get; set; }
        [Display(Name = "اسم الموظف")]
        public string Employee_Name { get; set; }
        [Display(Name = "رقم الطلب")]
        public int Request_Id { get; set; }


        [Display(Name = "تاريخ الطلب")]
        public System.DateTime Request_Date { get; set; }
        [Display(Name = "من الساعة")]
        public Nullable<System.TimeSpan> From_Time { get; set; }
        [Display(Name = "الي الساعة")]
        public Nullable<System.TimeSpan> To_Time { get; set; }
        [Display(Name = "التوضيح")]
        public string Request_Note { get; set; }
        [Display(Name = "ملف مرفق")]
        public int Attachment_Id { get; set; }
        [Display(Name = "طلب جديد")]
        public bool Is_Request_New { get; set; }
        [Display(Name = "من يوم")]
        public Nullable<System.DateTime> From_Date { get; set; }
        [Display(Name = "الي يوم")]
        public Nullable<System.DateTime> To_Date { get; set; }
        [Display(Name = "منهي")]
        public Nullable<bool> Is_Request_End { get; set; }
        [Display(Name = "تاريخ انهاء")]
        public Nullable<System.DateTime> Request_Process_End_Date { get; set; }

        public int id { get; set; }
  
        public Nullable<int> Request_Type_Id { get; set; }

        public string NT_User { get; set; }
        public string Email { get; set; }
        public string mobile { get; set; }
        public Nullable<int> MilitaryRank_Id { get; set; }
        public Nullable<int> Branch_Id { get; set; }
        public Nullable<int> Department_Id { get; set; }
        public Nullable<int> Section_Id { get; set; }
        public Nullable<int> Emp_Type_ID { get; set; }
        [Display(Name = "مسمي وظيفي")]
        public string EmpTypeName { get; set; }
        [Display(Name = "رتبة عسكرية")]
        public string Military_Rank_Name { get; set; }
        [Display(Name = "الادارة")]
        public string Department_Name { get; set; }
        [Display(Name = "شعبة")]
        public string Section_Name { get; set; }
    }




    ///arabic
    ///
    //[MetadataType(typeof(MachineMetaData))]
    //public partial class Machine
    //{


    //}
    //public class MachineMetaData
    //{



    //    [Display(Name = "رقم الجهاز")]
    //    public int MachineNumber { get; set; }
    //    [Display(Name = "اسم الجهاز")]
    //    public string MachineName { get; set; }
    //    [Display(Name = "عنوان الشبكة")]
    //    public string MachineIP { get; set; }
    //    [Display(Name = "رقم المنفذ")]
    //    public int Port { get; set; }
    //    [Display(Name = "موقع الجهاز")]
    //    public string Location { get; set; }
    //    [Display(Name = "حالة عمل الجهاز")]
    //    public bool MachineActive { get; set; }
    //}

    //[MetadataType(typeof(EmployeesMetaData))]
    //public partial class EMPINFO
    //{


    //}
    //public class EmployeesMetaData
    //{

    //    [Display(Name = "رقم وظيفي")]
    //    public int EMPID { get; set; }
    //    [Display(Name = "الأسم الاول")]
    //    public string FIRSTNAME { get; set; }
    //    [Display(Name = "الأسم الأوسط")]
    //    public string MIDDLENAME { get; set; }
    //    [Display(Name = "الأسم الأخير")]
    //    public string LASTNAME { get; set; }
    //    [Display(Name = "العنوان")]
    //    public string ADDRESS { get; set; }
    //    [Display(Name = "الجوال")]
    //    public string TELEPHONE { get; set; }
    //    [Display(Name = "البريد الألكتروني")]
    //    public string EMAILADDRESS { get; set; }
    //    [Display(Name = "تاريخ الميلاد")]
    //    public Nullable<System.DateTime> BIRTHDATE { get; set; }
    //    public Nullable<System.DateTime> CRDATE { get; set; }
    //    public Nullable<int> UserId { get; set; }
    //    [Display(Name = "فصيلة الدم")]
    //    public Nullable<int> BLOODTYPEID { get; set; }
    //    [Display(Name = "صورة")]
    //    public string PHOTO { get; set; }
    //    [Display(Name = "بطاقة الاحوال/اقامة")]
    //    public string MINISTRYCARDNO { get; set; }
    //    [Display(Name = "نوع الاثبات")]
    //    public Nullable<int> MINISTRYCARDTYPE_Id { get; set; }
    //    [Display(Name = "الرقم الوظيفي")]
    //    public string EMPLOYEE_NO { get; set; }
    //    [Display(Name = "الشركة")]
    //    public Nullable<int> CompId { get; set; }
    //    [Display(Name = "تاريخ انتهاء الاثبات")]
    //    public Nullable<System.DateTime> MINISTRYCARDNO_Expire { get; set; }
    //    [Display(Name = "الجنسية")]
    //    public Nullable<int> Nationality_Id { get; set; }
    //    [Display(Name = "مكان الاصدار ")]
    //    public string MINISTRYCARDNO_From { get; set; }
    //    [Display(Name = "شخص مقرب اول ")]
    //    public string Relative_Person_One_Name { get; set; }
    //    [Display(Name = "شخص مقرب ثاني ")]
    //    public string Relative_Person_Two_Name { get; set; }
    //    [Display(Name = "شخص مقرب اول جوال ")]
    //    public string Relative_Person_One_Tel { get; set; }
    //    [Display(Name = "شخص مقرب ثاني جوال ")]
    //    public string Relative_Person_Two_Tel { get; set; }
    //    [Display(Name = "الجنس")]
    //    public Nullable<int> GENDER_ID { get; set; }



    //}

    //[MetadataType(typeof(ShiftMetaData))]
    //public partial class Shift
    //{


    //}
    //public class ShiftMetaData
    //{
    //    [Display(Name = "الدوام")]
    //    public string Shift_Name { get; set; }
    //    [Display(Name = "خروج في اليوم التالي")]
    //    public Nullable<bool> NextDayLogout { get; set; }
    //    [Display(Name = "بيان")]
    //    public string Shift_Note { get; set; }
    //    [Display(Name = "حالة الدوام")]
    //    public bool Shift_InUse { get; set; }
    //    [Display(Name = "تاريخ الادخال")]
    //    public System.DateTime Shift_Cr_Date { get; set; }




    //}

    //[MetadataType(typeof(Pr_New_Shift_DetailsMetaData))]
    //public partial class Pr_New_Shift_Details_Result
    //{


    //}
    //public class Pr_New_Shift_DetailsMetaData
    //{

    //    [Display(Name = "اليوم ")]
    //    public string DayNameAr { get; set; }
    //    [Display(Name = " عدد الساعات")]
    //    public Nullable<int> Shift_hours { get; set; }
    //    [Display(Name = " رقم الفترة")]
    //    public Nullable<int> Shift_Parts { get; set; }
    //    [Display(Name = "بداية زمن السماح")]
    //    public Nullable<System.TimeSpan> Start_Allow_Time { get; set; }
    //    [Display(Name = "ناية زمن السماح")]
    //    public Nullable<System.TimeSpan> End_Allow_Time { get; set; }
    //    [Display(Name = "بداية زمن الرسمي")]
    //    public Nullable<System.TimeSpan> Start_Shift_Time { get; set; }
    //    [Display(Name = "نهاية زمن الرسمي")]
    //    public Nullable<System.TimeSpan> End_Shift_Time { get; set; }
    //    [Display(Name = "اليوم عطلة")]
    //    public Nullable<bool> Day_Off { get; set; }

    //}



    //[MetadataType(typeof(Pr_Report_TotalMetaData))]
    //public partial class Pr_Report_Total_Result
    //{


    //}
    //public class Pr_Report_TotalMetaData
    //{

    //    [Display(Name = "No.")]
    //    public int id { get; set; }
    //    [Display(Name = "الاسم")]
    //    public string Employee_Name { get; set; }
    //    [Display(Name = "رقم")]
    //    public Nullable<long> Employee_Number { get; set; }
    //    [Display(Name = "جوال")]
    //    public string mobile { get; set; }
    //    [Display(Name = "بريد")]
    //    public string Email { get; set; }
    //    [Display(Name = "مجموع الفعلي")]
    //    public Nullable<decimal> Percent_Active { get; set; }
    //    [Display(Name = " الرسمي")]
    //    public Nullable<decimal> Percent_OnShift { get; set; }
    //    [Display(Name = "مجموع الدقائق")]
    //    public Nullable<int> SumMinute { get; set; }
    //    [Display(Name = " الرسمي دقائق")]
    //    public Nullable<int> onshift { get; set; }
    //    [Display(Name = "صافي الزمن")]
    //    public Nullable<decimal> Totalonshift { get; set; }
    //    [Display(Name = "عدد الايام")]
    //    public Nullable<int> CountDays { get; set; }
    //    [Display(Name = "غياب ايام")]
    //    public Nullable<int> CountAbsence { get; set; }
    //    [Display(Name = "تاخير صباحي")]
    //    public Nullable<int> Morning_Delay { get; set; }
    //    [Display(Name = "الدوام المفترض")]
    //    public Nullable<int> ShiftHours { get; set; }
    //    [Display(Name = "صافي الساعات")]
    //    public Nullable<decimal> Percent_Total { get; set; }

    //}
    //[MetadataType(typeof(SearchTotalReportMetaData))]
    //public partial class SearchTotalReport
    //{
    //    [Display(Name = "الاسم")]
    //    public string EmpName { get; set; }
    //    [Display(Name = "رقم")]
    //    public int? EmpNumber { get; set; }
    //    [Display(Name = "الادارة")]
    //    public int Department_Id { get; set; }
    //    [Display(Name = "من تاريخ")]
    //    public DateTime? Fdate { get; set; }
    //    [Display(Name = "الي تاريخ")]
    //    public DateTime? Tdate { get; set; }
    //}
    //public class SearchTotalReportMetaData
    //{

    //}
    //[MetadataType(typeof(TotalSheetMetaData))]
    //public partial class TotalSheet
    //{

    //}
    //public class TotalSheetMetaData
    //{
    //    [Display(Name = "تاريخ")]
    //    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
    //    public Nullable<System.DateTime> AttendDate { get; set; }
    //    [Display(Name = "دخول")]
    //    public Nullable<System.TimeSpan> LoginTime { get; set; }
    //    [Display(Name = "خروج")]
    //    public Nullable<System.TimeSpan> Logout { get; set; }
    //    [Display(Name = "يوم")]
    //    public string DayNameAr { get; set; }
    //    [Display(Name = "الفعلي")]
    //    public Nullable<decimal> Percent_Active { get; set; }
    //    [Display(Name = "الرسمي")]
    //    public Nullable<decimal> Percent_OnShift { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<int> Totalonshift { get; set; }
    //    [Display(Name = "غياب")]
    //    public Nullable<bool> IsAbsence { get; set; }
    //    [Display(Name = "ساعات الدوام")]
    //    public Nullable<int> ShiftHours { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<decimal> Percent_TotalOnShift { get; set; }
    //    [Display(Name = "صافي الساعات")]
    //    public Nullable<decimal> Percent_Total { get; set; }
    //}

    //[MetadataType(typeof(Pr_Report_DetailsMetaData))]
    //public partial class Pr_Report_Details_Result
    //{

    //}
    //public class Pr_Report_DetailsMetaData
    //{
    //    [Display(Name = "تاريخ")]
    //    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
    //    public Nullable<System.DateTime> AttendDate { get; set; }
    //    [Display(Name = " هجري")]
    //    public Nullable<System.DateTime> AttendDateH { get; set; }
    //    [Display(Name = "دخول")]
    //    public Nullable<System.TimeSpan> LoginTime { get; set; }
    //    [Display(Name = "خروج")]
    //    public Nullable<System.TimeSpan> Logout { get; set; }
    //    [Display(Name = "يوم")]
    //    public string DayNameAr { get; set; }
    //    [Display(Name = "الفعلي")]
    //    public Nullable<decimal> Percent_Active { get; set; }
    //    [Display(Name = "الرسمي")]
    //    public Nullable<decimal> Percent_OnShift { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<int> Totalonshift { get; set; }
    //    [Display(Name = "غياب")]
    //    public Nullable<bool> IsAbsence { get; set; }
    //    [Display(Name = "ساعات الدوام")]
    //    public Nullable<int> ShiftHours { get; set; }
    //    [Display(Name = "مجموع الرسمي")]
    //    public Nullable<decimal> Percent_TotalOnShift { get; set; }
    //    [Display(Name = "صافي الساعات")]
    //    public Nullable<decimal> Percent_Total { get; set; }
    //}



    //[MetadataType(typeof(AreaMetaData))]
    //public partial class Area
    //{

    //}
    //public class AreaMetaData
    //{
    //    [Display(Name = "المنطقة")]
    //    public int Area_Id { get; set; }
    //    [Display(Name = "المنطقة")]
    //    public string Area_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Area_InUse { get; set; }
    //}



    //[MetadataType(typeof(DepartmentMetaData))]
    //public partial class Department
    //{

    //}
    //public class DepartmentMetaData
    //{
    //    [Display(Name = "الادارة")]
    //    public int Branch_Id { get; set; }
    //    [Display(Name = "الادارة")]
    //    public string Department_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Department_InUse { get; set; }

    //}



    //[MetadataType(typeof(BranchMetaData))]
    //public partial class Branch
    //{

    //}
    //public class BranchMetaData
    //{
    //    [Display(Name = "الفرع")]
    //    public int Branch_Id { get; set; }
    //    [Display(Name = "الفرع")]
    //    public string Branch_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Branch_InUse { get; set; }

    //}

    //[MetadataType(typeof(GovernorateMetaData))]
    //public partial class Governorate
    //{

    //}
    //public class GovernorateMetaData
    //{


    //    [Display(Name = "المحافظة")]
    //    public int Governorate_Id { get; set; }
    //    [Display(Name = "المحافظة")]
    //    public string Governorate_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Governorate_Use { get; set; }


    //}

    //[MetadataType(typeof(Emp_TypeMetaData))]
    //public partial class Emp_Type
    //{

    //}
    //public class Emp_TypeMetaData
    //{

    //    [Display(Name = "مسمى وظيفي")]
    //    public int Emp_Type_Id { get; set; }
    //    [Display(Name = "مسمى وظيفي")]
    //    public string EmpTypeName { get; set; }

    //}
    //[MetadataType(typeof(MilitaryRankMetaData))]
    //public partial class MilitaryRank
    //{

    //}

    //public class MilitaryRankMetaData
    //{
    //    [Display(Name = "رتبة عسكرية")]
    //    public int MilitaryRank_Id { get; set; }
    //    [Display(Name = "رتبة عسكرية")]
    //    public string Military_Rank_Name { get; set; }
    //}


    //[MetadataType(typeof(SectionMetaData))]
    //public partial class Section
    //{

    //}

    //public class SectionMetaData
    //{

    //    [Display(Name = "الشعبة")]
    //    public int Section_Id { get; set; }
    //    [Display(Name = "الشعبة")]
    //    public string Section_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Section_InUse { get; set; }
    //}


    //[MetadataType(typeof(GroupMetaData))]
    //public partial class Group
    //{

    //}

    //public class GroupMetaData
    //{
    //    [Display(Name = "اسم المجموعة")]
    //    public int Group_ID { get; set; }
    //    [Display(Name = "اسم المجموعة")]
    //    public string Group_Name { get; set; }
    //    [Display(Name = "الحالة")]
    //    public bool Group_In_Use { get; set; }
    //    [Display(Name = "تاريخ ")]
    //    public Nullable<System.DateTime> Cr_Date { get; set; }
    //    [Display(Name = "اسم المجموعة")]
    //    public Nullable<bool> Is_Default_Group { get; set; }
    //    [Display(Name = "ملحظات")]
    //    public string Group_Note { get; set; }



    //}

    //[MetadataType(typeof(RequestMetaData))]
    //public partial class Request
    //{

    //}

    //public class RequestMetaData
    //{

    //    [Display(Name = "رقم الطلب")]
    //    public int Request_Id { get; set; }

    //    [Display(Name = "الموظف")]
    //    public int EmployeeID { get; set; }
    //    [Display(Name = "تاريخ الطلب")]
    //    public System.DateTime Request_Date { get; set; }
    //    [Display(Name = "من الساعة")]
    //    public Nullable<System.TimeSpan> From_Time { get; set; }
    //    [Display(Name = "الي الساعة")]
    //    public Nullable<System.TimeSpan> To_Time { get; set; }
    //    [Display(Name = "التوضيح")]
    //    public string Request_Note { get; set; }
    //    [Display(Name = "ملف مرفق")]
    //    public int Attachment_Id { get; set; }
    //    [Display(Name = "طلب جديد")]
    //    public bool Is_Request_New { get; set; }
    //    [Display(Name = "من يوم")]
    //    public Nullable<System.DateTime> From_Date { get; set; }
    //    [Display(Name = "الي يوم")]
    //    public Nullable<System.DateTime> To_Date { get; set; }
    //    [Display(Name = "منهي")]
    //    public Nullable<bool> Is_Request_End { get; set; }
    //    [Display(Name = "تاريخ انهاء")]
    //    public Nullable<System.DateTime> Request_Process_End_Date { get; set; }




    //}
    //[MetadataType(typeof(Request_TypeMetaData))]
    //public partial class Request_Type
    //{

    //}

    //public class Request_TypeMetaData
    //{

    //    [Display(Name = "نوع الطلب")]
    //    public int Request_Type_Id { get; set; }
    //    [Display(Name = "نوع الطلب")]
    //    public string Request_Type_Name { get; set; }
    //}

    //[MetadataType(typeof(EmpDataMetaData))]
    //public partial class EmpData
    //{

    //    [Display(Name = "رقم الموظف")]
    //    public int EmployeeID { get; set; }
    //    [Display(Name = "اسم الموظف")]
    //    public string Employee_Name { get; set; }
    //    public long Employee_Number { get; set; }
    //    public string NT_User { get; set; }
    //    public string Email { get; set; }
    //    public string mobile { get; set; }
    //    public Nullable<bool> Employee_Active { get; set; }
    //    public string Employee_Photo { get; set; }
    //    public Nullable<int> Def_MachineID { get; set; }
    //    public string EmpTypeName { get; set; }
    //    public string MilitaryRank_Name { get; set; }
    //    public string Department_Name { get; set; }




    //}

    //public class EmpDataMetaData
    //{

    //    [Display(Name = "نوع الطلب")]
    //    public int Request_Type_Id { get; set; }
    //    [Display(Name = "نوع الطلب")]
    //    public string Request_Type_Name { get; set; }
    //}

    //[MetadataType(typeof(Fn_Get_EmployeesMetaData))]
    //public partial class Fn_Get_Employees_Result
    //{

    //}
    //public class Fn_Get_EmployeesMetaData
    //{
    //    [Display(Name = "رقم الموظف")]
    //    public int EmployeeID { get; set; }
    //    [Display(Name = "اسم الموظف")]
    //    public string Employee_Name { get; set; }
    //}


    //[MetadataType(typeof(Fn_Get_leaveMetaData))]
    //public partial class Fn_Get_leave_Requests_Result
    //{

    //}
    //public class Fn_Get_leaveMetaData
    //{
    //    [Display(Name = "رقم الموظف")]
    //    public int EmployeeID { get; set; }
    //    [Display(Name = "اسم الموظف")]
    //    public string Employee_Name { get; set; }
    //    [Display(Name = "رقم الطلب")]
    //    public int Request_Id { get; set; }


    //    [Display(Name = "تاريخ الطلب")]
    //    public System.DateTime Request_Date { get; set; }
    //    [Display(Name = "من الساعة")]
    //    public Nullable<System.TimeSpan> From_Time { get; set; }
    //    [Display(Name = "الي الساعة")]
    //    public Nullable<System.TimeSpan> To_Time { get; set; }
    //    [Display(Name = "التوضيح")]
    //    public string Request_Note { get; set; }
    //    [Display(Name = "ملف مرفق")]
    //    public int Attachment_Id { get; set; }
    //    [Display(Name = "طلب جديد")]
    //    public bool Is_Request_New { get; set; }
    //    [Display(Name = "من يوم")]
    //    public Nullable<System.DateTime> From_Date { get; set; }
    //    [Display(Name = "الي يوم")]
    //    public Nullable<System.DateTime> To_Date { get; set; }
    //    [Display(Name = "منهي")]
    //    public Nullable<bool> Is_Request_End { get; set; }
    //    [Display(Name = "تاريخ انهاء")]
    //    public Nullable<System.DateTime> Request_Process_End_Date { get; set; }

    //    public int id { get; set; }

    //    public Nullable<int> Request_Type_Id { get; set; }

    //    public string NT_User { get; set; }
    //    public string Email { get; set; }
    //    public string mobile { get; set; }
    //    public Nullable<int> MilitaryRank_Id { get; set; }
    //    public Nullable<int> Branch_Id { get; set; }
    //    public Nullable<int> Department_Id { get; set; }
    //    public Nullable<int> Section_Id { get; set; }
    //    public Nullable<int> Emp_Type_ID { get; set; }
    //    [Display(Name = "مسمي وظيفي")]
    //    public string EmpTypeName { get; set; }
    //    [Display(Name = "رتبة عسكرية")]
    //    public string Military_Rank_Name { get; set; }
    //    [Display(Name = "الادارة")]
    //    public string Department_Name { get; set; }
    //    [Display(Name = "شعبة")]
    //    public string Section_Name { get; set; }
    //}


}








