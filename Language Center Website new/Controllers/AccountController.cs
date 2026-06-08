using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Language_Center_Website_new.Models;

namespace Language_Center_Website_new.Controllers
{
    public class AccountController : Controller
    {
        LanguageCenterWebsiteDataContext db = new LanguageCenterWebsiteDataContext();

        // ================= REGISTER =================
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(FormCollection collection)
        {
            var fullName = collection["fullName"];
            var email = collection["email"];
            var password = collection["password"];
            var confirmPassword = collection["confirmPassword"];

            bool hasError = false;

            Dictionary<string, string> errors = new Dictionary<string, string>();

            // FULL NAME
            if (string.IsNullOrWhiteSpace(fullName))
            {
                errors["fullName"] = "Full Name is required";
                hasError = true;
            }

            // EMAIL
            if (string.IsNullOrWhiteSpace(email))
            {
                errors["email"] = "Email is required";
                hasError = true;
            }
            else
            {
                var exist = db.UserAccounts.FirstOrDefault(x => x.Email == email);
                if (exist != null)
                {
                    errors["email"] = "Email already exists";
                    hasError = true;
                }
            }

            // PASSWORD FORMAT
            string pattern = @"^(?=.*[A-Z])(?=.*[\W_]).{8,}$";

            if (string.IsNullOrWhiteSpace(password))
            {
                errors["password"] = "Password is required";
                hasError = true;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(password, pattern))
            {
                errors["password"] = "Password must have ^(?=.*[A-Z])(?=.*[\\W_]).{8,}$";
                hasError = true;
            }

            // CONFIRM PASSWORD
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                errors["confirmPassword"] = "Confirm Password is required";
                hasError = true;
            }
            else if (password != confirmPassword)
            {
                errors["confirmPassword"] = "Passwords do not match";
                hasError = true;
            }

            // IMPORTANT: STOP HERE
            if (hasError)
            {
                ViewBag.Errors = errors;
                return View();
            }

            // INSERT ONLY WHEN VALID
            UserAccount u = new UserAccount
            {
                Email = email,
                PasswordHash = password,
                Role = "Student",
                IsActive = true
            };

            db.UserAccounts.InsertOnSubmit(u);
            db.SubmitChanges();

            Student s = new Student
            {
                FullName = fullName,
                UserID = u.UserID
            };

            db.Students.InsertOnSubmit(s);
            db.SubmitChanges();

            return RedirectToAction("Login");
        }

        // ================= LOGIN =================
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(FormCollection collection, string returnUrl)
        {
            var email = collection["email"];
            var password = collection["password"];

            Dictionary<string, string> errors = new Dictionary<string, string>();
            bool hasError = false;

            // EMAIL
            if (string.IsNullOrWhiteSpace(email))
            {
                errors["email"] = "Email is required!";
                hasError = true;
            }

            // PASSWORD
            if (string.IsNullOrWhiteSpace(password))
            {
                errors["password"] = "Password is required!";
                hasError = true;
            }

            // STOP IF INPUT ERROR
            if (hasError)
            {
                ViewBag.Errors = errors;
                return View();
            }

            // CHECK USER
            var user = db.UserAccounts
                .FirstOrDefault(x => x.Email == email && x.PasswordHash == password);

            if (user == null)
            {
                errors["login"] = "Email or password is incorrect!";
                ViewBag.Errors = errors;
                return View();
            }

            // SUCCESS LOGIN
            Session["UserID"] = user.UserID;
            Session["Role"] = user.Role;

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Homepage", "Home");
        }

        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string email)
        {
            var user = db.UserAccounts.FirstOrDefault(x => x.Email == email);

            if (user == null)
            {
                ViewBag.Error = "Email not found!";
                return View();
            }

            // lưu email tạm để reset
            Session["ResetEmail"] = email;

            return RedirectToAction("ResetPassword");
        }

        [HttpGet]
        public ActionResult ResetPassword()
        {
            if (Session["ResetEmail"] == null)
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(string newPassword, string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Password not match!";
                return View();
            }

            string email = Session["ResetEmail"].ToString();

            var user = db.UserAccounts.FirstOrDefault(x => x.Email == email);

            if (user == null)
                return RedirectToAction("Login");

            user.PasswordHash = newPassword;

            db.SubmitChanges();

            Session.Remove("ResetEmail");

            return RedirectToAction("Login");
        }

        // ================= LOGOUT =================
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

    }
}