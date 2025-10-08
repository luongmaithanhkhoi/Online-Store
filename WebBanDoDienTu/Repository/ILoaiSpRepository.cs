using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Resposity
{
    public interface ILoaiSpRepository
    {
        LoaiSanPham Add(LoaiSanPham loaiSp);
        LoaiSanPham Update(LoaiSanPham loaiSp);
        LoaiSanPham Delete(string maLoaiSp);
        LoaiSanPham GetLoaiSp(string maLoaiSp);
        IEnumerable<LoaiSanPham> GetAllLoaiSp();
       
    }
}
