using System.ComponentModel.DataAnnotations;

namespace WebBanDoDienTu.Models
{
    public class ChangePassword
    {
        
        public string UserName { get; set; }
        public string Password { get; set; }
        
        public string Password1 { get; set; }

        public string Password2 { get; set; }
        public int LoaiUser { get; set; }
    }
}
