using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Language_Center_Website_new.Models
{
    public class PaymentVM
    {
        LanguageCenterWebsiteDataContext db = new LanguageCenterWebsiteDataContext();

        public int PaymentID { get; set; }

        public decimal Amount { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; }

        public int ClassID { get; set; }

        public string ClassName { get; set; }
    }
}