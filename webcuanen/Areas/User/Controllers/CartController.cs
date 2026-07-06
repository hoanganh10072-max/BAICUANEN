using System.Web.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.User.Controllers
{
    public class CartController : Controller
    {
        private const string CART_KEY = "GioHang";

        private GioHang GetCart()
        {
            var cart = Session[CART_KEY] as GioHang;
            if (cart == null)
            {
                cart = new GioHang();
                Session[CART_KEY] = cart;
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
            if (sp == null) return HttpNotFound();
            if (soLuong < 1) soLuong = 1;
            var cart = GetCart();
            cart.Them(sp, soLuong);
            TempData["Msg"] = "Đã thêm \"" + sp.TenSP + "\" vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        public ActionResult AddQuick(int id)
        {
            var sp = SanPham.GetById(id);
            if (sp == null) return HttpNotFound();
            var cart = GetCart();
            cart.Them(sp, 1);
            TempData["Msg"] = "Đã thêm \"" + sp.TenSP + "\" vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Update(int maSP, int soLuong)
        {
            GetCart().CapNhat(maSP, soLuong);
            return RedirectToAction("Index");
        }

        public ActionResult Remove(int id)
        {
            GetCart().Xoa(id);
            return RedirectToAction("Index");
        }

        public ActionResult Clear()
        {
            GetCart().XoaTatCa();
            return RedirectToAction("Index");
        }
    }
}
