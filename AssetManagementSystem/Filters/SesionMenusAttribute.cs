using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AssetManagementSystem.Filters
{
    public class SesionMenusAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext context = HttpContext.Current;
            if (context.Session["MenusList"] != null)
            {
                context.Session["MenusList"] = null;
            }
        }
    }
}