using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class LoaiDacTinh
	{
	
		public string MaDT { get; set; }
		public string TenLoaiDT { get; set; }
		public ICollection<DanhMucSanPham> DanhMucSanPhams { get; set; }
	}
}
