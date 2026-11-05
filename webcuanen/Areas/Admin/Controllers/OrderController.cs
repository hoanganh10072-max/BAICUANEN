using Microsoft.AspNetCore.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : AdminBaseController
    {
        public ActionResult Index(string trangThai)
        {
            var list = string.IsNullOrEmpty(trangThai)
                ? DonHang.GetAll()
                : DonHang.GetByTrangThai(trangThai);

            ViewBag.CurrentStatus = trangThai;
            ViewBag.CountAll = DonHang.DemDonHang();
            ViewBag.CountChoXuLy = DonHang.DemTheoTrangThai("Chờ xử lý");
            ViewBag.CountDaXacNhan = DonHang.DemTheoTrangThai("Đã xác nhận");
            ViewBag.CountDangGiao = DonHang.DemTheoTrangThai("Đang giao");
            ViewBag.CountHoanThanh = DonHang.DemTheoTrangThai("Hoàn thành");
            ViewBag.CountDaHuy = DonHang.DemTheoTrangThai("Đã hủy");
            ViewBag.DoanhThu = DonHang.TongDoanhThu();
            return View(list);
        }

        public ActionResult Sold()
        {
            return RedirectToAction("Index", new { trangThai = "Hoàn thành" });
        }

        public ActionResult Detail(int id)
        {
            var dh = DonHang.GetById(id);
            if (dh == null) return NotFound();
            ViewBag.KhachHang = KhachHang.GetById(dh.MaKH);
            return View(dh);
        }

        public ActionResult Invoice(int id)
        {
            var dh = DonHang.GetById(id);
            if (dh == null) return NotFound();
            ViewBag.KhachHang = KhachHang.GetById(dh.MaKH);
            return View(dh);
        }

        [HttpPost]
        public ActionResult UpdateStatus(int id, string trangThai)
        {
            DonHang.UpdateTrangThai(id, trangThai);
            TempData["Msg"] = "Đã cập nhật trạng thái đơn hàng!";
            return RedirectToAction("Detail", new { id });
        }

        public ActionResult Delete(int id)
        {
            DonHang.Delete(id);
            TempData["Msg"] = "Đã xóa đơn hàng!";
            return RedirectToAction("Index");
        }
    }
}
