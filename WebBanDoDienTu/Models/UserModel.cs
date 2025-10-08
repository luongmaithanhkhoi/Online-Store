using Microsoft.AspNetCore.Identity;
namespace WebBanDoDienTu.Models
{
    public class UserModel : IdentityUser
    {
        public string Occupation { get; set; }
    }
}
