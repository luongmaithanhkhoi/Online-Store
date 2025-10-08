using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
	public class LoaiSanPham
	{
        [Display(Name = "Mã Loại Sản Phẩm")]
        public string MaLoaiSp { get; set; }
        [Display(Name = "Loại Sản Phẩm")]
        public string LoaiSp { get; set; }
		public ICollection<DanhMucSanPham> DanhMucSanPhams { get; set; }
	}
}
