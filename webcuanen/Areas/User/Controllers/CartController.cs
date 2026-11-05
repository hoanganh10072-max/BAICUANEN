using Microsoft.AspNetCore.Mvc;
using webcuanen.Infrastructure;
using webcuanen.Models;

namespace webcuanen.Areas.User.Controllers
{
    [Area("User")]
    public class CartController : Controller
    {
        private const string CART_KEY = "GioHang";

        private GioHang GetCart()
        {
            var cart = HttpContext.Session.GetObject<GioHang>(CART_KEY);
            if (cart == null)
            {
                cart = new GioHang();
                HttpContext.Session.SetObject(CART_KEY, cart);
            }
            return cart;
        }

        public ActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int maSP, int soLuong = 1)
        {
            var sp = SanPham.GetById(maSP);
            if (sp == null) return NotFound();
            if (soLuong < 1) soLuong = 1;
            var cart = GetCart();
            cart.Them(sp, soLuong);
            HttpContext.Session.SetObject(CART_KEY, cart);
            TempData["Msg"] = "Đã thêm \"" + sp.TenSP + "\" vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        public ActionResult AddQuick(int id)
        {
            var sp = SanPham.GetById(id);
            if (sp == null) return NotFound();
            var cart = GetCart();
            cart.Them(sp, 1);
            HttpContext.Session.SetObject(CART_KEY, cart);
            TempData["Msg"] = "Đã thêm \"" + sp.TenSP + "\" vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Update(int maSP, int soLuong)
        {
            var cart = GetCart();
            cart.CapNhat(maSP, soLuong);
            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.Xoa(id);
            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        public ActionResult Clear()
        {
            var cart = GetCart();
            cart.XoaTatCa();
            HttpContext.Session.SetObject(CART_KEY, cart);
            return RedirectToAction("Index");
        }
    }
}
