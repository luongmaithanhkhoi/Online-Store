namespace WebBanDoDienTu.Models
{
    public class Comment
    {
        public int IdComment { get; set; }
        public string NoiDung { get; set; }
        public int NoiDungId { get; set; }
        public DateTime NgayDang { get; set; }
        public string UserName { get; set; }
        public NguoiDung NguoiDung { get; set; }
        public string MaChiTietSanPham { get; set; }
        public ChiTietSanPham ChiTietSanPham { get; set; }
    }
}
