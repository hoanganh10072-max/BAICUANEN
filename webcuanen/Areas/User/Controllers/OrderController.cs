using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using webcuanen.Infrastructure;
using webcuanen.Models;

namespace webcuanen.Areas.User.Controllers
{
    [Area("User")]
    public class OrderController : Controller
    {
        private const string CART_KEY = "GioHang";
        private readonly IWebHostEnvironment _environment;

        public OrderController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        private KhachHang CurrentUser => HttpContext.Session.GetObject<KhachHang>("KhachHang");

        public ActionResult Checkout()
        {
            if (CurrentUser == null)
            {
                TempData["Msg"] = "Vui lòng đăng nhập để đặt hàng!";
                return RedirectToAction("Login", "Account");
            }
            var cart = HttpContext.Session.GetObject<GioHang>(CART_KEY);
            if (cart == null || cart.Items.Count == 0)
            {
                TempData["Msg"] = "Giỏ hàng đang trống!";
                return RedirectToAction("Index", "Cart");
            }
            ViewBag.Cart = cart;
            return View(CurrentUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(string hoTenNhan, string sdtNhan, string diaChiGiao, string ghiChu)
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Account");
            var cart = HttpContext.Session.GetObject<GioHang>(CART_KEY);
            if (cart == null || cart.Items.Count == 0) return RedirectToAction("Index", "Cart");

            if (string.IsNullOrWhiteSpace(hoTenNhan) || string.IsNullOrWhiteSpace(sdtNhan) || string.IsNullOrWhiteSpace(diaChiGiao))
            {
                ViewBag.Cart = cart;
                ViewBag.Error = "Vui lòng nhập đủ họ tên, SĐT và địa chỉ giao hàng!";
                return View(CurrentUser);
            }

            var dh = new DonHang
            {
                MaKH = CurrentUser.MaKH,
                HoTenNhan = hoTenNhan,
                SDTNhan = sdtNhan,
                DiaChiGiao = diaChiGiao,
                GhiChu = ghiChu,
                TongTien = cart.TongTien,
                TrangThai = "Chờ xử lý"
            };

            var chiTiet = new List<ChiTietDonHang>();
            foreach (var it in cart.Items)
            {
                chiTiet.Add(new ChiTietDonHang
                {
                    MaSP = it.MaSP,
                    SoLuong = it.SoLuong,
                    DonGia = it.DonGia
                });
            }

            int maDH = DonHang.Insert(dh, chiTiet);
            cart.XoaTatCa();
            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction("Payment", new { id = maDH });
        }

        public ActionResult Payment(int id)
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Account");
            var dh = DonHang.GetById(id);
            if (dh == null || dh.MaKH != CurrentUser.MaKH) return NotFound();
            return View(dh);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadBill(int id, IFormFile billFile)
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Account");
            var dh = DonHang.GetById(id);
            if (dh == null || dh.MaKH != CurrentUser.MaKH) return NotFound();

            if (billFile == null || billFile.Length == 0)
            {
                TempData["Msg"] = "Vui lòng chọn ảnh bill chuyển khoản!";
                return RedirectToAction("Payment", new { id });
            }

            string folder = Path.Combine(_environment.ContentRootPath, "Content", "bills");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string fileName = "bill-" + id + "-" + System.Guid.NewGuid().ToString("N").Substring(0, 8) + Path.GetExtension(billFile.FileName);
            using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            {
                billFile.CopyTo(stream);
            }

            DonHang.UpdateAnhBill(id, fileName);
            return RedirectToAction("Success", new { id });
        }

        public ActionResult Success(int id)
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Account");
            var dh = DonHang.GetById(id);
            if (dh == null || dh.MaKH != CurrentUser.MaKH) return NotFound();
            return View(dh);
        }

        public ActionResult History()
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Account");
            var list = DonHang.GetByKhachHang(CurrentUser.MaKH);
            return View(list);
        }

        public ActionResult Detail(int id)
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Account");
            var dh = DonHang.GetById(id);
            if (dh == null || dh.MaKH != CurrentUser.MaKH) return NotFound();
            return View(dh);
        }

        public ActionResult Invoice(int id)
        {
            if (CurrentUser == null) return RedirectToAction("Login", "Account");
            var dh = DonHang.GetById(id);
            if (dh == null || dh.MaKH != CurrentUser.MaKH) return NotFound();
            ViewBag.KhachHang = CurrentUser;
            return View(dh);
        }
    }
}
