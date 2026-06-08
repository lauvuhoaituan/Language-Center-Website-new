using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Language_Center_Website.Filters;
using Language_Center_Website_new.Models;

namespace Language_Center_Website.Controllers
{
    public class StudentController : Controller
    {
        LanguageCenterWebsiteDataContext db = new LanguageCenterWebsiteDataContext();

        // =========================
        // DASHBOARD
        // =========================
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult Dashboard()
        {
            return View();
        }

        // =========================
        // VIEW PROFILE
        // =========================
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult Profile()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var student = db.Students.FirstOrDefault(x => x.UserID == userId);

            if (student == null)
                return RedirectToAction("Login", "Account");

            return View(student);
        }

        // =========================
        // UPDATE PROFILE
        // =========================
        [HttpPost]
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult EditProfile(string fullName, string phone, string address, string gender)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var student = db.Students.FirstOrDefault(x => x.UserID == userId);

            if (student == null)
                return Content("Student Not Found");

            if (string.IsNullOrEmpty(fullName))
                return Content("Full Name is required");

            student.FullName = fullName;
            student.Phone = phone;
            student.Address = address;
            student.Gender = gender;

            db.SubmitChanges();

            return Content("Profile Updated Successfully");
        }

        // =========================
        // CHANGE PASSWORD
        // =========================
        [HttpGet]
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult ChangePassword()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var user = db.UserAccounts.FirstOrDefault(x => x.UserID == userId);

            if (user == null)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
                return Content("All fields are required");

            if (user.PasswordHash != oldPassword)
                return Content("Old password is incorrect");

            if (newPassword != confirmPassword)
                return Content("Confirm password does not match");

            user.PasswordHash = newPassword;

            db.SubmitChanges();

            return Content("Password changed successfully");
        }

        // =========================
        // UPLOAD AVATAR
        // =========================
        [HttpPost]
        [RoleAuthorize(RoleName = "Student")]
        public ActionResult UploadAvatar(HttpPostedFileBase avatar)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var student = db.Students.FirstOrDefault(x => x.UserID == userId);

            if (student == null)
                return Content("Student Not Found");

            if (avatar == null)
                return Content("No File Selected");

            string fileName = Path.GetFileName(avatar.FileName);
            string ext = Path.GetExtension(fileName).ToLower();

            if (ext != ".jpg" && ext != ".png" && ext != ".jpeg")
                return Content("Invalid file type");

            string folder = Server.MapPath("~/Uploads");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string path = Path.Combine(folder, fileName);

            avatar.SaveAs(path);

            student.Avatar = "/Uploads/" + fileName;

            db.SubmitChanges();

            return Content("Avatar Updated Successfully");
        }
    }
}