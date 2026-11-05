using Microsoft.AspNetCore.Mvc;
using webcuanen.Infrastructure;
using webcuanen.Models;

namespace webcuanen.Areas.User.Controllers
{
    [Area("User")]
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string tenDangNhap, string matKhau)
        {
            var kh = KhachHang.Login(tenDangNhap, matKhau);
            if (kh == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
                return View();
            }
            HttpContext.Session.SetObject("KhachHang", kh);
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(KhachHang kh, string xacNhanMK)
        {
            if (string.IsNullOrWhiteSpace(kh.TenDangNhap) ||
                string.IsNullOrWhiteSpace(kh.MatKhau) ||
                string.IsNullOrWhiteSpace(kh.HoTen))
            {
                ViewBag.Error = "Vui lòng nhập đủ thông tin bắt buộc!";
                return View(kh);
            }
            if (kh.MatKhau != xacNhanMK)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View(kh);
            }
            if (KhachHang.IsUsernameTaken(kh.TenDangNhap))
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                return View(kh);
            }
            KhachHang.Register(kh);
            TempData["Msg"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Remove("KhachHang");
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Profile()
        {
            var kh = HttpContext.Session.GetObject<KhachHang>("KhachHang");
            if (kh == null) return RedirectToAction("Login");
            return View(kh);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Profile(KhachHang model)
        {
            var kh = HttpContext.Session.GetObject<KhachHang>("KhachHang");
            if (kh == null) return RedirectToAction("Login");
            model.MaKH = kh.MaKH;
            KhachHang.Update(model);
            var updated = KhachHang.GetById(kh.MaKH);
            HttpContext.Session.SetObject("KhachHang", updated);
            TempData["Msg"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("Profile");
        }

        public ActionResult ChangePassword()
        {
            var kh = HttpContext.Session.GetObject<KhachHang>("KhachHang");
            if (kh == null) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string matKhauCu, string matKhauMoi, string xacNhanMK)
        {
            var kh = HttpContext.Session.GetObject<KhachHang>("KhachHang");
            if (kh == null) return RedirectToAction("Login");
            if (kh.MatKhau != matKhauCu)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng!";
                return View();
            }
            if (matKhauMoi != xacNhanMK)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View();
            }
            KhachHang.ChangePassword(kh.MaKH, matKhauMoi);
            HttpContext.Session.SetObject("KhachHang", KhachHang.GetById(kh.MaKH));
            TempData["Msg"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }
    }
}
