using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
    public class ProductImage
    {
        public string MaSP { get; set; }

        [Display(Name = "Tên Sản Phẩm")]
        public string ViTriLuu { get; set; }
        public IFormFile AnhDaiDien { get; set; }
    }
}
