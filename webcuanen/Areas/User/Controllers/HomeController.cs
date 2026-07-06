using System.Web.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.User.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.LoaiSPs = LoaiSP.GetAll();
            ViewBag.SanPhamNoiBat = SanPham.GetNoiBat(8);
            return View();
        }

        public ActionResult LienHe()
        {
            return View();
        }

        public ActionResult GioiThieu()
        {
            return View();
        }
    }
}
