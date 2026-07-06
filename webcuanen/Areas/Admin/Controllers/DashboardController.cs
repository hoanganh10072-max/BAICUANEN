using System.Web.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        public ActionResult Index()
        {
            ViewBag.TongSanPham = SanPham.GetAll().Count;
            ViewBag.TongKhachHang = KhachHang.GetAll().Count;
            ViewBag.TongDonHang = DonHang.DemDonHang();
            ViewBag.DonChoXuLy = DonHang.DemDonChoXuLy();
            ViewBag.TongDoanhThu = DonHang.TongDoanhThu();
            ViewBag.DonHangMoi = DonHang.GetAll();
            return View();
        }
    }
}
