using Microsoft.AspNetCore.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MenuController : AdminBaseController
    {
        public ActionResult Index()
        {
            return View(Menu.GetAll());
        }

        public ActionResult Create()
        {
            return View(new Menu { HienThi = true, ThuTu = 0 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Menu m)
        {
            if (string.IsNullOrWhiteSpace(m.TenMenu) || string.IsNullOrWhiteSpace(m.Url))
            {
                ViewBag.Error = "Vui lòng nhập đủ tên menu và đường dẫn!";
                return View(m);
            }
            Menu.Insert(m);
            TempData["Msg"] = "Đã thêm menu!";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var m = Menu.GetById(id);
            if (m == null) return NotFound();
            return View(m);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Menu m)
        {
            if (string.IsNullOrWhiteSpace(m.TenMenu) || string.IsNullOrWhiteSpace(m.Url))
            {
                ViewBag.Error = "Vui lòng nhập đủ tên menu và đường dẫn!";
                return View(m);
            }
            Menu.Update(m);
            TempData["Msg"] = "Đã cập nhật menu!";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            Menu.Delete(id);
            TempData["Msg"] = "Đã xóa menu!";
            return RedirectToAction("Index");
        }
    }
}
