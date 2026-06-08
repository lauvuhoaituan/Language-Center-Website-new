using System;
using System.Web;
using System.Web.Mvc;

namespace Language_Center_Website.Filters
{
    public class RoleAuthorize : AuthorizeAttribute
    {
        public string RoleName { get; set; }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            var role = httpContext.Session["Role"] as string;

            if (string.IsNullOrEmpty(role))
                return false;

            if (!string.IsNullOrEmpty(RoleName))
            {
                return role == RoleName;
            }

            return true;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectResult("~/Account/Login");
        }
    }
}