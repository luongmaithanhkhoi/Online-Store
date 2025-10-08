using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models.ProductModels;

namespace WebBanDoDienTu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAPIController : ControllerBase
    {
        private readonly WebDbContext _context;
        public ProductAPIController(WebDbContext context)
        {
            _context = context;
        }
        [HttpGet("{maLoaiSp}")]
        public IEnumerable<SanPham> GetAllSp(string maLoaiSp)
        {
            
            var sp = (from p in _context.DanhMucSanPhams
                      where p.MaLoaiSp == maLoaiSp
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
