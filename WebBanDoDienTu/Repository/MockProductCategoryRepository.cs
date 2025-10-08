using WebBanDoDienTu.Data;
using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Repository
{
    public class MockProductCategoryRepository : IProductCategoryRepository
    {
        private readonly WebDbContext _context;

        public MockProductCategoryRepository(WebDbContext context)
        {
            _context = context;
        }
        
        public IEnumerable<DanhMucSanPham> GetAllProduct()
        {
            return _context.DanhMucSanPhams;
        }

        public DanhMucSanPham GetLoaiSp(string MaHangSX)
        {
            return _context.DanhMucSanPhams.Find(MaHangSX);
        }
    }
}
