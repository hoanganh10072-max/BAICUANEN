using Microsoft.AspNetCore.Mvc;
using webcuanen.Infrastructure;
using AdminModel = webcuanen.Models.Admin;

namespace webcuanen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            if (HttpContext.Session.GetObject<AdminModel>("Admin") != null)
                return RedirectToAction("Index", "Dashboard");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string tenDangNhap, string matKhau)
        {
            var ad = AdminModel.Login(tenDangNhap, matKhau);
            if (ad == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                return View();
            }
            HttpContext.Session.SetObject("Admin", ad);
            return RedirectToAction("Index", "Dashboard");
        }

        public ActionResult Logout()
        {
            HttpContext.Session.Remove("Admin");
            return RedirectToAction("Login");
        }
    }
}
