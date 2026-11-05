using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using webcuanen.Infrastructure;
using AdminModel = webcuanen.Models.Admin;

namespace webcuanen.Areas.Admin.Controllers
{
    public abstract class AdminBaseController : Controller
    {
        protected AdminModel CurrentAdmin => HttpContext.Session.GetObject<AdminModel>("Admin");

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (CurrentAdmin == null)
            {
                filterContext.Result = RedirectToAction("Login", "Account", new { area = "Admin" });
                return;
            }
            ViewBag.CurrentAdmin = CurrentAdmin;
            base.OnActionExecuting(filterContext);
        }
    }
}
