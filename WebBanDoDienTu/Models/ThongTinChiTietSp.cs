namespace WebBanDoDienTu.Models
{
    public class ThongTinChiTietSp
    {
        public string MaThongTin {  get; set; }
        public string? TenTT { get; set; }
        public string? NoiDUngTT { get; set; }
        public string MaSP { get; set; }
        public DanhMucSanPham DanhMucSanPham { get; set; }
    }
}
