using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using Language_Center_Website_new.Models;

namespace Language_Center_Website_new.Controllers
{
    public class HomeController : Controller
    {
        LanguageCenterWebsiteDataContext db = new LanguageCenterWebsiteDataContext();

        //--HOME--//
        public ActionResult Homepage()
        {
            var all_programs = (from p in db.Programs select p).OrderBy(p => p.ProgramID).Take(5);

            var all_classes = (from c in db.Classes select c).OrderBy(c => c.ClassID).Take(5);

            var all_teachers = (from t in db.Teachers select t).OrderBy(t => t.TeacherID).Take(5);

            ViewBag.Programs = all_programs;
            ViewBag.Classes = all_classes;
            ViewBag.Teachers = all_teachers;

            return View();
        }

        //--PROGRAM LIST--//
        public ActionResult ProgramList(int? page, string searchString, string level)
        {
            ViewBag.Keyword = searchString;
            ViewBag.Level = level;

            var all_programs = db.Programs.AsQueryable();

            // SEARCH
            if (!string.IsNullOrEmpty(searchString))
            {
                all_programs = all_programs.Where(p => p.ProgramName.Contains(searchString));
            }

            // FILTER LEVEL
            if (!string.IsNullOrEmpty(level))
            {
                all_programs = all_programs.Where(p => p.Level == level);
            }

            all_programs = all_programs.OrderBy(p => p.ProgramID);

            int pageSize = 6;
            int pageNumber = page ?? 1;

            return View(all_programs.ToPagedList(pageNumber, pageSize));
        }

        //--PROGRAM DETAIL--//
        public ActionResult ProgramDetail(int id)
        {
            var P_program = db.Programs.FirstOrDefault(p => p.ProgramID == id);

            if (P_program == null)
            {
                return HttpNotFound();
            }

            // Related classes
            var relatedClasses = db.Classes.Where(c => c.ProgramID == id).Take(5).ToList();

            ViewBag.RelatedClasses = relatedClasses;

            return View(P_program);
        }
    }
}