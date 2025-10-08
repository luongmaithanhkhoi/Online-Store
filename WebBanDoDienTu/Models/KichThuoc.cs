using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class KichThuoc
	{
		public string MaKichThuocSP { get; set; }
		public string KichThuocSP { get; set; }
		public ICollection<ChiTietSanPham> ChiTietSanPhams { get; set; }
	}
}
