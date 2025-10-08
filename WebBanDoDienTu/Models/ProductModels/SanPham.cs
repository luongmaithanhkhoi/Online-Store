using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models.ProductModels
{
    public class SanPham
    {
        public string MaSP { get; set; }

        [Display(Name = "Tên Sản Phẩm")]
        public string TenSP { get; set; }

        public string MaLoaiSp { get; set; }
        public string AnhDaiDien { get; set; }
        [Display(Name = "Giá Lớn Nhất")]
        public float GiaLonNhat { get; set; }
        [Display(Name = "Giá Nhỏ Nhất")]
        public float GiaNhoNhat { get; set; }
    }
}
