using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;
using WebBanDoDienTu.Models.Authentication;
using X.PagedList;

namespace WebBanDoDienTu.Controllers
{
    public class HoaDonController : Controller
    {
        private readonly WebDbContext _context;

        public HoaDonController(WebDbContext context)
        {

            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [Authentication]
        public IActionResult DanhSachHoaDon(int? page) {
            var user = HttpContext.Session.GetString("UserName");
            int pageSize = 12;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var us = _context.NguoiDungs.AsNoTracking().Where(x=>x.UserName == user).FirstOrDefault();
            var kh = _context.KhachHangs.AsNoTracking().Where(x=>x.UserName == us.UserName).FirstOrDefault();
            var lsHoaDon = _context.HoaDons.AsNoTracking().Where(s=>s.MaKhachHang == kh.MaKhachHang).OrderByDescending(x => x.MaHoaDon);
            PagedList<HoaDon> lst = new PagedList<HoaDon>(lsHoaDon, pageNumber, pageSize);
            return View(lst);
        }
        [Authentication]
        public IActionResult ChiTietHoaDon( string maHoaDon)
        {
            var  cthd = _context.ChiTietHoaDons.AsNoTracking().Where(x=>x.MaHoaDon == maHoaDon);
            return View(cthd);
        }
        
    }
}
