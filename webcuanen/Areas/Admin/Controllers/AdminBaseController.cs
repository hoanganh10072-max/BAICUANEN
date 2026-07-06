using System.Web.Mvc;
using AdminModel = webcuanen.Models.Admin;

namespace webcuanen.Areas.Admin.Controllers
{
    public abstract class AdminBaseController : Controller
    {
        protected AdminModel CurrentAdmin => Session["Admin"] as AdminModel;

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (CurrentAdmin == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(new
                    {
                        area = "Admin",
                        controller = "Account",
                        action = "Login"
                    }));
                return;
            }
            ViewBag.CurrentAdmin = CurrentAdmin;
            base.OnActionExecuting(filterContext);
        }
    }
}
