using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Language_Center_Website_new.Models
{
    public class MyClassVM
    {
        LanguageCenterWebsiteDataContext db = new LanguageCenterWebsiteDataContext();
        public int ClassID { get; set; }
        public string ClassName { get; set; }

        public string ProgramName { get; set; }

        public string TeacherName { get; set; }

        public string Room { get; set; }

        public string Schedule { get; set; }

        public string Status { get; set; }
    }
}