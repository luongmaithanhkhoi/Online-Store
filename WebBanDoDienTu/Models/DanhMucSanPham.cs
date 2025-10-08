using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class DanhMucSanPham
	{
		
		public string MaSP { get; set; }

        [Display(Name = "Tên Sản Phẩm")]
        public string TenSP { get; set; }
		public string Model { get; set; }
		[Display(Name ="Cân Nặng")]
		public float CanNang { get; set; }
		public string MaDacTinh { get; set; }
		public string? WebSite { get; set; }
		[Display(Name ="Ngày Đăng")]
		public DateTime NgayDang {  get; set; }
        [Display(Name = "Ngày Chỉnh Sữa")]
        public DateTime NgayChinhSua { get; set; }
        [Display(Name = "Thời Gian Bảo Hành")]
        public int ThoiGianBaoHanh { get; set; }
		public string GioiThieuSanPham { get; set; }
		public float ChieuKhau { get; set; }
		public string AnhDaiDien { get; set; }
        [Display(Name = "Giá Lớn Nhất")]
        public float GiaLonNhat { get; set; }
        [Display(Name = "Giá Nhỏ Nhất")]
        public float GiaNhoNhat { get; set; }
		public string MaChatLieu { get; set; }
		public ChatLieu ChatLieu { get; set; }
		public string MaLoaiSp { get; set; }
		public LoaiSanPham LoaiSanPham { get; set; }
		public string MaDT { get; set; }
		public LoaiDacTinh LoaiDacTinh { get; set; }
		public string MaHangSX { get; set; }
		public HangSanXuat HangSanXuat { get; set; }
		public ICollection<AnhSanPham> AnhSanPhams { get; set; }
		public ICollection<ChiTietSanPham> ChiTietSanPhams { get; set; }
		public ICollection<ThongTinChiTietSp> ThongTinChiTietSps { get; set; }
	
	}
}
