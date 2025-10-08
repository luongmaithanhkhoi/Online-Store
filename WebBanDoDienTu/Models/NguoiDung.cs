using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class NguoiDung
	{
        [Display(Name = "Tên Tài Khoản")]
        public string UserName { get; set; }
        [Display(Name = "Mật Khẩu")]
        public string Password { get; set; }
        [Display(Name = "Loại Khách Hàng")]
        public int LoaiUser { get; set; }
		public ICollection<KhachHang> KhachHangs { get; set; }
		public ICollection<NhanVien> NhanViens { get; set; }

		public ICollection<Comment> Comments { get; set; }
	}
}
