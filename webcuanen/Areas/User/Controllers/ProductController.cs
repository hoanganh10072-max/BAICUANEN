using Microsoft.AspNetCore.Mvc;
using webcuanen.Models;

namespace webcuanen.Areas.User.Controllers
{
    [Area("User")]
    public class ProductController : Controller
    {
        public ActionResult Index(int? loai)
        {
            ViewBag.LoaiSPs = LoaiSP.GetAll();
            ViewBag.MaLoai = loai;
            var list = loai.HasValue ? SanPham.GetByLoai(loai.Value) : SanPham.GetAll();
            if (loai.HasValue)
            {
                var l = LoaiSP.GetById(loai.Value);
                ViewBag.TenLoai = l?.TenLoai;
            }
            return View(list);
        }

        public ActionResult Details(int id)
        {
            var sp = SanPham.GetById(id);
            if (sp == null) return NotFound();
            ViewBag.LoaiSPs = LoaiSP.GetAll();
            ViewBag.LienQuan = SanPham.GetByLoai(sp.MaLoai);
            return View(sp);
        }

        public ActionResult Search(string keyword)
        {
            ViewBag.LoaiSPs = LoaiSP.GetAll();
            ViewBag.Keyword = keyword;
            var list = SanPham.Search(keyword);
            return View(list);
        }
    }
}
