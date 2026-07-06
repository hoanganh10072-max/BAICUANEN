using System.Web.Mvc;

namespace webcuanen.Controllers
{
    public class HomeController : Controller
    {
        // Trang gốc "/" -> chuyển sang Area User
        public ActionResult Index()
        {
            return RedirectToAction("Index", "Home", new { area = "User" });
        }
    }
}
