using System.IO;
using System.Web;
using System.Web.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.Admin.Controllers
{
    public class ProductController : AdminBaseController
    {
        public ActionResult Index()
        {
            return View(SanPham.GetAll());
        }

        public ActionResult Create()
        {
            ViewBag.LoaiSPs = LoaiSP.GetAll();
            return View(new SanPham());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SanPham sp, HttpPostedFileBase hinhFile)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP) || sp.MaLoai == 0)
            {
                ViewBag.LoaiSPs = LoaiSP.GetAll();
                ViewBag.Error = "Vui lòng nhập đủ tên và loại!";
                return View(sp);
            }
            if (hinhFile != null && hinhFile.ContentLength > 0)
            {
                sp.HinhAnh = SaveImage(hinhFile);
            }
            SanPham.Insert(sp);
            TempData["Msg"] = "Đã thêm sản phẩm!";
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var sp = SanPham.GetById(id);
            if (sp == null) return HttpNotFound();
            ViewBag.LoaiSPs = LoaiSP.GetAll();
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SanPham sp, HttpPostedFileBase hinhFile)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP) || sp.MaLoai == 0)
            {
                ViewBag.LoaiSPs = LoaiSP.GetAll();
                ViewBag.Error = "Vui lòng nhập đủ tên và loại!";
                return View(sp);
            }
            if (hinhFile != null && hinhFile.ContentLength > 0)
            {
                sp.HinhAnh = SaveImage(hinhFile);
            }
            SanPham.Update(sp);
            TempData["Msg"] = "Đã cập nhật sản phẩm!";
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            try
            {
                SanPham.Delete(id);
                TempData["Msg"] = "Đã xóa sản phẩm!";
            }
            catch
            {
                TempData["Msg"] = "Không thể xóa - sản phẩm đã có trong đơn hàng!";
            }
            return RedirectToAction("Index");
        }

        private string SaveImage(HttpPostedFileBase file)
        {
            string folder = Server.MapPath("~/Content/images");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string fileName = System.Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
            file.SaveAs(Path.Combine(folder, fileName));
            return fileName;
        }
    }
}
