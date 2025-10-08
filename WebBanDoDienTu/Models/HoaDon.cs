using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class HoaDon
	{
        [Display(Name = "Mã Hoá Đơn")]
        public string MaHoaDon { get; set; }
        [Display(Name = "Ngày Tạo Hoá Đơn")]
        public DateTime NgayTaoHoaDon { get; set; }
        [Display(Name = "Tổng Tiền")]
        public float TongTien { get; set; }
        [Display(Name = "Giảm Giá")]
        public float GiamGia { get; set; }
        [Display(Name = "Phương Thức Thanh Toán")]
        public int PhuongThucThanhToan { get; set; }
       
        public string MaSoThue { get; set; }

		public string ThongTinThue { get; set; }
		public string GhiChu { get; set; }
        [Display(Name = "Khác Hàng")]
        public string MaKhachHang { get; set; }
		public KhachHang KhachHangs { get; set; }
		public string MaNhanVien { get; set; }
		public NhanVien NhanViens { get; set; }
		public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }

	}
}
