using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class ChiTietHoaDon
	{
        [Display(Name = "Số Lượng Bán")]
        public int SoLuongBan { get; set; }
        [Display(Name = "Giá Bán")]
        public float GiaBan { get; set; }
        [Display(Name = "Giảm Giá")]
        public float GiamGia { get; set; }
        [Display(Name = "Ghi Chú")]
        public string GhiChu { get; set; }
		public string MaHoaDon { get; set; }
		public string MaChiTietSanPham { get; set; }
		public HoaDon HoaDon { get; set; }
		public ChiTietSanPham ChiTietSanPham { get; set; }
	}
}
