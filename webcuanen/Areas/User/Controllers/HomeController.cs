using Microsoft.AspNetCore.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.User.Controllers
{
    [Area("User")]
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
