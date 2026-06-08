using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Language_Center_Website.Filters;
using Language_Center_Website_new.Models;

namespace Language_Center_Website.Controllers
{
    public class PaymentController : Controller
    {
        LanguageCenterWebsiteDataContext db =
            new LanguageCenterWebsiteDataContext();

        // =========================
        // 4. PAYMENT LIST (Student)
        // =========================
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult MyPayments()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var student = db.Students.FirstOrDefault(x => x.UserID == userId);

            if (student == null)
                return Content("Student not found");

            var payments =
                (from r in db.Registrations
                 join p in db.Payments on r.RegistrationID equals p.RegistrationID
                 join c in db.Classes on r.ClassID equals c.ClassID
                 where r.StudentID == student.StudentID
                 select new PaymentVM
                 {
                     PaymentID = p.PaymentID,
                     Amount = c.Program != null ? (decimal)c.Program.Fee : 0,
                     PaymentDate = p.PaymentDate,
                     PaymentMethod = p.PaymentMethod,
                     PaymentStatus = p.PaymentStatus,
                     ClassName = c.ClassName
                 }).ToList();

            return View(payments);
        }

        // =========================
        // DETAIL (optional)
        // =========================
        public ActionResult Details(int id)
        {
            var payment = db.Payments.FirstOrDefault(x => x.PaymentID == id);

            if (payment == null)
                return HttpNotFound();

            return Json(payment, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Checkout(int registrationId)
        {
            var reg = db.Registrations
                .FirstOrDefault(x => x.RegistrationID == registrationId);

            if (reg == null)
                return HttpNotFound();

            var model = (from r in db.Registrations
                         join c in db.Classes on r.ClassID equals c.ClassID
                         where r.RegistrationID == registrationId
                         select new PaymentVM
                         {
                             ClassID = c.ClassID,
                             ClassName = c.ClassName,
                             Amount = c.Program != null ? (decimal)c.Program.Fee : 0,
                             PaymentStatus = "Pending"
                         }).FirstOrDefault();

            return View(model);
        }

        [HttpPost]
        public ActionResult Pay(int registrationId)
        {
            var reg = db.Registrations.FirstOrDefault(x => x.RegistrationID == registrationId);

            if (reg == null)
                return HttpNotFound();

            // Try to determine amount from class/program if possible
            decimal amount = 0;
            var cls = db.Classes.FirstOrDefault(x => x.ClassID == reg.ClassID);
            if (cls != null && cls.Program != null)
            {
                amount = cls.Program.Fee ?? 0;
            }
            if (amount == 0)
            {
                // fallback to a default amount (kept as original 5000000 if needed)
                amount = 5000000;
            }

            var payment = new Payment
            {
                RegistrationID = registrationId,
                Amount = amount,
                PaymentDate = DateTime.Now,
                PaymentMethod = "Cash",
                PaymentStatus = "Paid"
            };

            try
            {
                // Attach payment to the registration's Payments collection so relationship is tracked
                reg.Payments.Add(payment);
                db.SubmitChanges();

                // read back to confirm saved values
                var saved = db.Payments.FirstOrDefault(p => p.PaymentID == payment.PaymentID);
                if (saved == null)
                {
                    TempData["Toast"] = "Payment created but could not be verified.";
                    TempData["ToastType"] = "warning";
                }
                else
                {
                    TempData["Toast"] = "Payment completed.";
                    TempData["ToastType"] = "success";
                }
            }
            catch (Exception ex)
            {
                // log or surface the error
                TempData["Toast"] = "Payment failed: " + ex.Message;
                TempData["ToastType"] = "danger";
            }

            return RedirectToAction("MyPayments");
        }

    }
}