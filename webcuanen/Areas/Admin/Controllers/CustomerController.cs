using System.Web.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.Admin.Controllers
{
    public class CustomerController : AdminBaseController
    {
        public ActionResult Index()
        {
            return View(KhachHang.GetAll());
        }

        public ActionResult Detail(int id)
        {
            var kh = KhachHang.GetById(id);
            if (kh == null) return HttpNotFound();
            ViewBag.DonHangs = DonHang.GetByKhachHang(id);
            return View(kh);
        }

        public ActionResult Delete(int id)
        {
            try
            {
                KhachHang.Delete(id);
                TempData["Msg"] = "Đã xóa khách hàng!";
            }
            catch
            {
                TempData["Msg"] = "Không thể xóa - khách hàng đã có đơn hàng!";
            }
            return RedirectToAction("Index");
        }
    }
}
