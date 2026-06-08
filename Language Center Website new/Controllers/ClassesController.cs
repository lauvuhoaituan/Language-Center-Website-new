using System;
using System.Linq;
using System.Web.Mvc;
using Language_Center_Website.Filters;
using Language_Center_Website_new.Models;

namespace Language_Center_Website.Controllers
{
    public class ClassController : Controller
    {
        LanguageCenterWebsiteDataContext db = new LanguageCenterWebsiteDataContext();

        // =========================
        // CLASS LIST (PUBLIC - ai cũng xem được)
        // =========================
        public ActionResult Index()
        {
            return Json(db.Classes.ToList(), JsonRequestBehavior.AllowGet);
        }

        // =========================
        // CLASS DETAILS (PUBLIC)
        // =========================
        public ActionResult Details(int id)
        {
            var c = db.Classes.FirstOrDefault(x => x.ClassID == id);

            if (c == null)
                return HttpNotFound();

            return Json(c, JsonRequestBehavior.AllowGet);
        }

        // =========================
        // REGISTER CLASS (LOGIN REQUIRED + ROLE STUDENT)
        // =========================
        [HttpGet]
        public ActionResult RegisterClass()
        {
            var classes = db.Classes.ToList();
            return View(classes);
        }

        [HttpPost]
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult RegisterClass(int classId)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var student = db.Students.FirstOrDefault(x => x.UserID == userId);

            if (student == null)
                return Content("Student not found");

            var existed = db.Registrations
                .FirstOrDefault(x =>
                    x.StudentID == student.StudentID &&
                    x.ClassID == classId
                );

            if (existed != null)
            {
                TempData["Toast"] = "You already registered this class!";
                TempData["ToastType"] = "warning";

                return RedirectToAction("RegisterClass");
            }

            Registration r = new Registration
            {
                StudentID = student.StudentID,
                ClassID = classId,
                Status = "Pending"
            };

            db.Registrations.InsertOnSubmit(r);
            db.SubmitChanges();

            // CHUYỂN SANG PAYMENT FLOW
            TempData["Toast"] = "Register success! Please complete payment.";

            return RedirectToAction("Checkout", "Payment", new
            {
                registrationId = r.RegistrationID
            });
        }

        [HttpGet]
        public ActionResult RegisterClassForm(int classId)
        {
            var c = db.Classes.FirstOrDefault(x => x.ClassID == classId);

            if (c == null)
                return HttpNotFound();

            return View(c);
        }


        // =========================
        // MY CLASSES (STUDENT ONLY)
        // =========================
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult MyClasses()
        {
            int? userId = Session["UserID"] as int?;

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var student = db.Students.FirstOrDefault(x => x.UserID == userId);

            if (student == null)
                return Content("Student not found");

            var myClasses =
                (from r in db.Registrations
                 join c in db.Classes on r.ClassID equals c.ClassID
                 join p in db.Programs on c.ProgramID equals p.ProgramID
                 join t in db.Teachers on c.TeacherID equals t.TeacherID
                 join s in db.ClassSchedules on c.ClassID equals s.ClassID into scheduleGroup
                 where r.StudentID == student.StudentID
                 select new MyClassVM
                 {
                     ClassID = c.ClassID,
                     ClassName = c.ClassName,
                     ProgramName = p.ProgramName,
                     TeacherName = t.FullName,
                     Room = c.Room,
                     Status = r.Status,

                     Schedule = string.Join(", ",
                         scheduleGroup.Select(x =>
                             x.DayOfWeek + " " + x.StartTime + "-" + x.EndTime
                         ))
                 }).ToList();

            return View(myClasses);
        }
    }
}