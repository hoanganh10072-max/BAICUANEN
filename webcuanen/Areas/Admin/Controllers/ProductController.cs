using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using webcuanen.Models;

namespace webcuanen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : AdminBaseController
    {
        private readonly IWebHostEnvironment _environment;

        public ProductController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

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
        public ActionResult Create(SanPham sp, IFormFile hinhFile)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP) || sp.MaLoai == 0)
            {
                ViewBag.LoaiSPs = LoaiSP.GetAll();
                ViewBag.Error = "Vui lòng nhập đủ tên và loại!";
                return View(sp);
            }
            if (hinhFile != null && hinhFile.Length > 0)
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
            if (sp == null) return NotFound();
            ViewBag.LoaiSPs = LoaiSP.GetAll();
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SanPham sp, IFormFile hinhFile)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP) || sp.MaLoai == 0)
            {
                ViewBag.LoaiSPs = LoaiSP.GetAll();
                ViewBag.Error = "Vui lòng nhập đủ tên và loại!";
                return View(sp);
            }
            if (hinhFile != null && hinhFile.Length > 0)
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

        private string SaveImage(IFormFile file)
        {
            string folder = Path.Combine(_environment.ContentRootPath, "Content", "images");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string fileName = System.Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
            using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            {
                file.CopyTo(stream);
            }
            return fileName;
        }
    }
}
