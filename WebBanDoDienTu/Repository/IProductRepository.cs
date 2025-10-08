using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Resposity
{
    public interface IProductRepository
    {
      
        IEnumerable<DanhMucSanPham> GetAllProduct();
    }
}
