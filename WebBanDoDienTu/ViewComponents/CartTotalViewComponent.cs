using Microsoft.AspNetCore.Mvc;
using WebBanDoDienTu.Infrastructure;
using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.ViewComponents
{
    public class CartTotalViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(HttpContext.Session.GetJson<Cart>("cart"));
        }
    }
}
