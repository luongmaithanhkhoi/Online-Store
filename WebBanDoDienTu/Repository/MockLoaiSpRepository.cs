using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Resposity
{
    public class MockLoaiSpRepository : ILoaiSpRepository
    {
        private readonly WebDbContext _context;

        public MockLoaiSpRepository(WebDbContext context)
        {
            _context = context;
        }
        public LoaiSanPham Add(LoaiSanPham loaiSp)
        {
            _context.LoaiSanPhams.Add(loaiSp);
            _context.SaveChanges();
            return loaiSp;
        }

        public LoaiSanPham Delete(string maLoaiSp)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<LoaiSanPham> GetAllLoaiSp()
        {
            return _context.LoaiSanPhams;
        }

        public LoaiSanPham GetLoaiSp(string maLoaiSp)
        {
            return _context.LoaiSanPhams.Find(maLoaiSp);
        }

       

        public LoaiSanPham Update(LoaiSanPham loaiSp)
        {
            _context.Update(loaiSp);
            _context.SaveChanges();
            return loaiSp;
        }
    }
}
