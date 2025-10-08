using WebBanDoDienTu.Models;
namespace WebBanDoDienTu.ViewModels
{
    public class HomeProductDetailViewModel
    {
        public DanhMucSanPham danhMucSanPham { get; set; }

        public List<ThongTinChiTietSp> thongTinChiTietSp { get; set; }
        public List<AnhSanPham> anhSp {  get; set; }

        
    }
}
