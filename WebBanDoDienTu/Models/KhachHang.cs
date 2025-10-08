namespace WebBanDoDienTu.Models
{
	public class KhachHang
	{
		public string MaKhachHang { get; set; }
		public string TenKhachHang { get; set; }
		public DateTime NgaySinh { get; set; }
		public string SoDienThoai { get; set; }
		public string DiaChi { get; set; }
		public string LoaiKhachHang { get; set; }
		public string AnhDaiDien { get; set; }
		public string GhiChu { get; set; }

		
		public NguoiDung NguoiDungs { get; set; }
		public string UserName { get; set; }
		public ICollection<HoaDon> HoaDons { get; set; }

	}
}
