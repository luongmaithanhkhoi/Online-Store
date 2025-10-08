using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class AnhChiTietSanPham
	{
	
		public string TenFileAnh { get; set; }
		public string ViTri { get; set; }
		public string MaChiTietSanPham { get; set; }
		public ChiTietSanPham ChiTietSanPham { get; set; }
		
	}
}
