using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class MauSac
	{
		public string MaMauSac { get; set; }
		public string TenMauSac { get; set; }
		public ICollection<ChiTietSanPham> ChiTietSanPhams { get; set; }
	}
}
