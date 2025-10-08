using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class ChiTietSanPham
	{
	
		public string MaChiTietSanPham { get; set; }
		public string AnhDaiDien { get; set; }
		public string Video { get; set; }
		public float GiaBan { get; set; }
		public float GiamGia { get; set; }
		public int soLuongTon { get; set; }
		public string MaMauSac { get; set; }
		public MauSac MauSacs{ get; set; }
		public string MaKhichThuoc { get; set; }
		public KichThuoc KichThuoc{ get; set; }
		public string MaSP { get; set; }
		public DanhMucSanPham DanhMucSanPham { get; set; }
		public ICollection<AnhChiTietSanPham> AnhChiTietSanPhams { get; set; }
		public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
		public ICollection<Comment> Comments { get; set; }
	}
}
