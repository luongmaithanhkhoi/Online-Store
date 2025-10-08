using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class AnhSanPham
	{
	
		public string IDFileAnh { get; set; }
		public string ViTriLuu { get; set; }
		public string MaSP { get; set; }
		public DanhMucSanPham DanhMucSanPham { get; set; }
	}
}
