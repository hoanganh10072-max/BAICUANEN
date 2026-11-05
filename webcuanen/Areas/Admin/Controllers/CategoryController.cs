using Microsoft.AspNetCore.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : AdminBaseController
    {
        public ActionResult Index()
        {
            return View(LoaiSP.GetAll());
        }

        public ActionResult Create()
        {
            return View(new LoaiSP());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LoaiSP l)
        {
            if (string.IsNullOrWhiteSpace(l.TenLoai))
            {
                ViewBag.Error = "Vui lòng nhập tên loại!";
                return View(l);
            }
            LoaiSP.Insert(l);
            TempData["Msg"] = "Đã thêm loại sản phẩm!";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var l = LoaiSP.GetById(id);
            if (l == null) return NotFound();
            return View(l);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LoaiSP l)
        {
            if (string.IsNullOrWhiteSpace(l.TenLoai))
            {
                ViewBag.Error = "Vui lòng nhập tên loại!";
                return View(l);
            }
            LoaiSP.Update(l);
            TempData["Msg"] = "Đã cập nhật loại sản phẩm!";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            try
            {
                LoaiSP.Delete(id);
                TempData["Msg"] = "Đã xóa loại sản phẩm!";
            }
            catch
            {
                TempData["Msg"] = "Không thể xóa - loại đang có sản phẩm!";
            }
            return RedirectToAction("Index");
        }
    }
}
