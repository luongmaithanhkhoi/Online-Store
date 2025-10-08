using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class NhanVien
	{
		public string MaNhanVien { get; set; }
		public string TenNhanVien { get; set; }
		public DateTime NgaySinh { get; set; }
		public string SoDienThoai1 { get; set; }
		public string SoDienThoai2 { get; set; }
		public string DiaChi { get; set; }
		public string ChucVu { get; set; }
		public string AnhDaiDien { get; set; }
		public string? GhiChu { get; set; }
		public string UserName { get; set; }
		public NguoiDung NguoiDung {  get; set; }
		public ICollection<HoaDon> HoaDons { get; set; }
	}
}
