    using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;
using X.PagedList;
using WebBanDoDienTu.Models.Authentication;
namespace WebBanDoDienTu.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin")]
    [Route("admin/homeadmin")]
    public class HomeAdminController : Controller
    {
        private readonly WebDbContext _context;

        public HomeAdminController(WebDbContext context)
        {
            _context = context;
        }
        [Route("")]
        [Route("index")]
        [Authentication]
        public IActionResult Index()
        {

            return View();
        }
        [Authentication]
        [Route("danhmucsanpham")]
        public IActionResult DanhMucSanPham(int? page)
        {
            int pageSize = 12;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lsSanPham = _context.DanhMucSanPhams.AsNoTracking().OrderBy(x => x.TenSP);
            PagedList<DanhMucSanPham> lst = new PagedList<DanhMucSanPham>(lsSanPham, pageNumber, pageSize);
            return View(lst);
        }
        [Route("ThemSanPham")]
        [HttpGet]
        public IActionResult ThemSanPham()
        {
            ViewBag.MaChatLieu = new SelectList(_context.ChatLieus.ToList(), "MaChatLieu", "TenChatLieu");
            ViewBag.MaLoaiSp = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSp", "LoaiSp");
            ViewBag.MaDT = new SelectList(_context.LoaiDacTinhs.ToList(), "MaDT", "TenLoaiDT");
            ViewBag.MaHangSX = new SelectList(_context.HangSanXuats.ToList(), "MaHangSX", "TenHangSX");
            return View();
        }
        [Route("ThemSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemSanPham(DanhMucSanPham newSP)
        {

            _context.DanhMucSanPhams.Add(newSP);
            _context.SaveChanges();
            string message = "";
            //if (ModelState.IsValid)
            //{
            //    _context.DanhMucSanPhams.Add(newSP);
            //    _context.SaveChanges();
            //    message = "product " + newSP.TenSP + " created successfully";
            //    return RedirectToAction("DanhMucSanPham");
            //}
            //else
            //{
            //    message = "product " + newSP.TenSP + " created not successfully";
            //    //return RedirectToAction("Index");
            //}
            //return Content(message);
            ////return RedirectToAction("DanhMucSanPham");
            return RedirectToAction("DanhMucSanPham");
        }

        [Authentication]
        [Route("SuaSanPham")]
        [HttpGet]
        public IActionResult SuaSanPham(string maSp)
        {
            ViewBag.MaChatLieu = new SelectList(_context.ChatLieus.ToList(), "MaChatLieu", "TenChatLieu");
            ViewBag.MaLoaiSp = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSp", "LoaiSp");
            ViewBag.MaDT = new SelectList(_context.LoaiDacTinhs.ToList(), "MaDT", "TenLoaiDT");
            ViewBag.MaHangSX = new SelectList(_context.HangSanXuats.ToList(), "MaHangSX", "TenHangSX");
            var sp = _context.DanhMucSanPhams.Find(maSp);
            return View(sp);
        }
        [Authentication]
        [Route("SuaSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SuaSanPham(DanhMucSanPham sp)
        {

            _context.Entry(sp).State = EntityState.Modified;
            _context.SaveChanges();
            return RedirectToAction("DanhMucSanPham", "HomeAdmin");
        }
        [Authentication]
        [Route("XoaSanPham")]
        [HttpGet]
        public IActionResult XoaSanPham(string maSp)
        {
            TempData["Message"] = "";
            var sp = _context.ChiTietSanPhams.Where(x => x.MaSP == maSp).ToList();
            if (sp.Count() > 0)
            {
                TempData["Message"] = "Không xoá được";
                return RedirectToAction("DanhMucSanPham", "HomeAdmin");
            }
            var anhSp = _context.AnhSanPhams.Where(x => x.MaSP == maSp);
            if (anhSp.Any())
            {
                _context.RemoveRange(anhSp);
            }
            _context.Remove(_context.DanhMucSanPhams.Find(maSp));
            _context.SaveChanges();
            TempData["Message"] = "Đã xoá";
            return RedirectToAction("DanhMucSanPham", "HomeAdmin");
        }
        [Authentication]
        [Route("danhmucnguoidung")]
        public IActionResult DanhMucNguoiDung(int? page)
        {
            int pageSize = 12;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lsNguoiDung = _context.NguoiDungs.AsNoTracking().OrderByDescending(x => x.UserName);
            PagedList<NguoiDung> lst = new PagedList<NguoiDung>(lsNguoiDung, pageNumber, pageSize);
            return View(lst);
        }
        [Authentication]
        [Route("ThemNguoiDung")]
        [HttpGet]
        public IActionResult ThemKhachHang()
        {

            return View();
        }
        [Authentication]
        [Route("ThemNguoiDung")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemKhachHang(NguoiDung newUser)
        {

            _context.NguoiDungs.Add(newUser);
            _context.SaveChanges();
            string message = "";
            return RedirectToAction("DanhMucNguoiDung");
        }

        [Authentication]
        [Route("SuaKhachHang")]
        [HttpGet]
        public IActionResult SuaKhachHang(string user)
        {
            var sp = _context.NguoiDungs.Find(user);
            return View(sp);
        }
        [Authentication]
        [Route("SuaKhachHang")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SuaKhachHang(NguoiDung us)
        {

            _context.Entry(us).State = EntityState.Modified;
            _context.SaveChanges();
            return RedirectToAction("DanhMucNguoiDung", "HomeAdmin");
        }
        [Authentication]
        [Route("XoaKhachHang")]
        [HttpGet]
        public IActionResult XoaKhachHang(string user)
        {
            TempData["Message"] = "";
            var sp = _context.NhanViens.Where(x => x.UserName == user).ToList();
            if (sp.Count() > 0)
            {
                TempData["Message"] = "Không xoá được";
                return RedirectToAction("DanhMucSanPham", "HomeAdmin");
            }
            var anhSp = _context.KhachHangs.Where(x => x.UserName == user);
            if (anhSp.Any())
            {
                _context.RemoveRange(anhSp);
            }
            _context.Remove(_context.NguoiDungs.Find(user));
            _context.SaveChanges();
            TempData["Message"] = "Đã Xoá";
            return RedirectToAction("DanhMucNguoiDung", "HomeAdmin");
        }
        [Authentication]
        [Route("danhmuchoadon")]
        public IActionResult DanhMucHoaDon(int? page)
        {
            int pageSize = 12;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lsHoaDon = _context.HoaDons.AsNoTracking().OrderByDescending(x => x.MaHoaDon);
            PagedList<HoaDon> lst = new PagedList<HoaDon>(lsHoaDon, pageNumber, pageSize);
            return View(lst);
        }
        [Authentication]
        [Route("chitiethoadon")]

        public IActionResult ChiTietHoaDon(int? page, string maHoaDon)
        {
            var cthd = _context.ChiTietHoaDons.AsNoTracking().Where(x => x.MaHoaDon == maHoaDon).OrderByDescending(x => x.MaChiTietSanPham);
            return View(cthd);
        }
        [Authentication]
        [Route("suachitiethoadon")]
        [HttpGet]
        public IActionResult SuaChiTietHoaDon(string maHoaDon)
        {
            var sp = _context.ChiTietHoaDons.AsNoTracking().Where(x => x.MaHoaDon == maHoaDon).FirstOrDefault();
            return View(sp);
        }
        [Authentication]
        [Route("suachitiethoadon")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SuaChiTietHoaDon(ChiTietHoaDon us)
        {

            _context.Entry(us).State = EntityState.Modified;
            _context.SaveChanges();
            return RedirectToAction("DanhMucHoaDon", "HomeAdmin");
        }
        [Authentication]
        [Route("loaisanpham")]
        public IActionResult LoaiSanPham(int? page)
        {
            int pageSize = 12;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lsSp = _context.LoaiSanPhams.AsNoTracking().OrderByDescending(x => x.MaLoaiSp);
            PagedList<LoaiSanPham> lst = new PagedList<LoaiSanPham>(lsSp, pageNumber, pageSize);
            return View(lst);
        }
        [Authentication]
        [Route("ThemLoaiSanPham")]
        [HttpGet]
        public IActionResult ThemLoaiSanPham()
        {

            return View();
        }
        [Authentication]
        [Route("ThemLoaiSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemLoaiSanPham(LoaiSanPham sp)
        {
            var find = _context.LoaiSanPhams.AsNoTracking().Where(x=>x.MaLoaiSp == sp.MaLoaiSp).FirstOrDefault();
            if (find != null)
            {
                ViewBag.error = "Trùng Mã Sản Phẩm";
                return View();
            }
            _context.LoaiSanPhams.Add(sp);
            _context.SaveChanges();
      
            return RedirectToAction("LoaiSanPham");
        }
        [Authentication]
        [Route("SuaLoaiSanPham")]
        [HttpGet]
        public IActionResult SuaLoaiSanPham(string sp)
        {
            var lsp = _context.LoaiSanPhams.Find(sp);
            return View(lsp);
        }
        [Authentication]
        [Route("SuaLoaiSanPham")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SuaLoaiSanPham(LoaiSanPham sp)
        {

            _context.Entry(sp).State = EntityState.Modified;
            _context.SaveChanges();
            return RedirectToAction("LoaiSanPham", "HomeAdmin");
        }
        [Authentication]
        [Route("XoaLoaiSanPham")]
        [HttpGet]
        public IActionResult XoaLoaiSanPham(string sp)
        {
            TempData["Message"] = "";
            var lsp = _context.DanhMucSanPhams.Where(x => x.MaLoaiSp == sp).ToList();
            if (lsp.Count() > 0)
            {
                TempData["Message"] = "Không xoá được";
                return RedirectToAction("LoaiSanPham", "HomeAdmin");
            }
            
            _context.Remove(_context.LoaiSanPhams.Find(sp));
            _context.SaveChanges();
            TempData["Message"] = "Đã Xoá";
            return RedirectToAction("LoaiSanPham", "HomeAdmin");
        }

    }
}
