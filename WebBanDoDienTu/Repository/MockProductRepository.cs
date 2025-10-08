using System.Collections.Generic;
using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Resposity
{
    public class MockProductRepository : IProductRepository
    {
        private List<DanhMucSanPham> _mucSanPhamList;
        public MockProductRepository() {
            _mucSanPhamList = new List<DanhMucSanPham>()
            {
                new DanhMucSanPham() { MaSP = "1", TenSP = "Test1", MaChatLieu ="M1" }
            };
        }
        public IEnumerable<DanhMucSanPham> GetAllProduct()
        {
            return _mucSanPhamList;
        }
    }
}
