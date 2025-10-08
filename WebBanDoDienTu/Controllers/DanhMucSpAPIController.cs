using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;
using WebBanDoDienTu.Models.ProductModels;

namespace WebBanDoDienTu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanhMucSanPhamAPIController : Controller
    {
        private readonly WebDbContext _context;
        public DanhMucSanPhamAPIController(WebDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IEnumerable<SanPham> GetAllSp()
        {
            var sp = (from p in _context.DanhMucSanPhams
                      select
                      new SanPham
                      {
                          MaSP = p.MaSP,
                          TenSP = p.TenSP,
                          MaLoaiSp = p.MaLoaiSp,
                          AnhDaiDien = p.AnhDaiDien,
                          GiaLonNhat = p.GiaLonNhat,
                          GiaNhoNhat = p.GiaNhoNhat,
                      }).ToList();
            //return _context.DanhMucSanPhams.ToList();
            return sp;
        }
    }
}
