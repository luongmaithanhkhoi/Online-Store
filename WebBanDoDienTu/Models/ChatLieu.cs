using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class ChatLieu
	{
	
		public string MaChatLieu { get; set; }
		public string TenChatLieu { get; set; }
		public ICollection<DanhMucSanPham> DanhMucSanPhams { get; set; }
	}
}
