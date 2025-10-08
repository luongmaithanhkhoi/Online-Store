using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class HangSanXuat
	{
		
		public string MaHangSX { get; set; }
		public string TenHangSX { get; set; }
		public string MaNuocThuongHieu { get; set; }

		public ICollection<DanhMucSanPham>DanhMucSanPhams {  get; set; }
	}
}
