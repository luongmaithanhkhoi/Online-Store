using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Repository
{
    public interface IProductCategoryRepository
    {
        DanhMucSanPham GetLoaiSp(string MaHangSX);
        IEnumerable<DanhMucSanPham> GetAllProduct();
    }
}
