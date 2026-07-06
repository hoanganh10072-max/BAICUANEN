using System.Web.Mvc;
using AdminModel = webcuanen.Models.Admin;

namespace webcuanen.Areas.Admin.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Login()
        {
            if (Session["Admin"] != null)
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
            Session["Admin"] = ad;
            return RedirectToAction("Index", "Dashboard");
        }

        public ActionResult Logout()
        {
            Session.Remove("Admin");
            return RedirectToAction("Login");
        }
    }
}
